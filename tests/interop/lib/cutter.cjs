// A TCP relay on the switch, between the VT rows' rig and an app's plain line wire, that can lose the answer to one request and
// not the request. What it waits for is the answer itself: the app answers a line after it has run it, so once the answer's
// first bytes reach the relay the request has run; the relay forwards none of that line and nothing after it, and ends both
// sockets, and the rig is left with a request it wrote and never heard of. No clock decides it, so nothing races it. It serves a
// plain line wire only: inside TLS there is no line to see.
//
// From the rig to the app every byte is forwarded as it comes. A whole line that names a request of the rig's (`@s<n>-<inst>
// <verb …>`) is noted beside it: its connection, its id, its body. A line its maker names word for word (`counts`) is counted by
// connection, which is how a row sees what the link writes by itself go round. Nothing else is noted, kept or said, so a proof the rig
// writes (`@pa AUTH-PROOF …`) is in no fact. From the app to the rig a line is forwarded whole or not at all, armed or not, so
// arming can never find half of an answer already sent; the rest of a line is held until its end comes, at most maxRest bytes
// of it, and is forwarded as it is when the app ends the connection. A STATE the app pushes ahead of the answer passes: it is
// no answer.
'use strict';
const net = require('node:net');

/** The longest line held back before its end is seen: well over a STATE's. */
const MAX_REST = 4 * 1024 * 1024;
/** A request line of the rig's: `@<its id> <the line>`, the id as Stagewatch counts them (Show Bus §3). */
const REQUEST = /^@(s\d+-[A-Za-z0-9_-]+) (.*)$/;
/** An answer line: OK or ERR, the whole id it answers, then a space or the line's end. */
const ANSWER = /^(?:OK|ERR) @(\S+)(?: |$)/;
const NEWLINE = 0x0a;
const EMPTY = Buffer.alloc(0);

const text = (line) => line.toString('utf8').replace(/\r?\n$/, '');

/** What came, cut at its last newline: [the whole lines, each with its newline], the rest. */
function split(held) {
  const lines = [];
  let from = 0;
  for (let nl = held.indexOf(NEWLINE); nl >= 0; nl = held.indexOf(NEWLINE, from)) {
    lines.push(held.subarray(from, nl + 1));
    from = nl + 1;
  }
  return [lines, held.subarray(from)];
}

class Cutter {
  /**
   * Listen on `host` (a port of its own) and relay each connection to `to` ({ host, port }), counting the rig's lines that are one
   * of `counts` whole; resolves once it listens.
   */
  static listen(host, to, { maxRest = MAX_REST, counts = [] } = {}) {
    const c = new Cutter();
    c.to = to;
    c.maxRest = maxRest;
    /** How many connections were made to it. */
    c.connections = 0;
    /** The rig's requests in the order they were forwarded: { connection, id, body }. */
    c.requests = [];
    /** Each line it counts, and the connections it came on, one entry a line. */
    c.counted = new Map(counts.map((line) => [line, []]));
    c.open = new Set();
    c.armed = null;
    c.server = net.createServer({ allowHalfOpen: true }, (rig) => c.relay(rig));
    return new Promise((resolve, reject) => {
      c.server.once('error', reject);
      c.server.listen(0, host, () => {
        c.server.off('error', reject);
        c.address = `${host}:${c.server.address().port}`;
        resolve(c);
      });
    });
  }

  /**
   * Lose the answer to the next request whose body matches `pattern`: resolves, once both its sockets are ended, with { id, body,
   * answer (the line the app said, which the rig never got), connection }; rejects, with the reason, when that answer can no
   * longer come (its connection ended first, or the relay closed). One at a time, and for one answer only: after it everything
   * is relayed.
   */
  arm(pattern) {
    if (this.armed) throw new Error('the relay already waits for an answer to lose');
    if (this.closed) throw new Error('the relay is closed');
    const cut = new Promise((resolve, reject) => { this.armed = { pattern, resolve, reject, request: null }; });
    // A row that failed before it awaits the cut has said why; the cut's own end is then nobody's.
    cut.catch(() => {});
    return cut;
  }

  /** The wait for the armed answer ends in words. */
  fail(words) {
    const armed = this.armed;
    this.armed = null;
    if (armed) armed.reject(new Error(words));
  }

  relay(rig) {
    const conn = { n: ++this.connections, rig, app: net.connect({ ...this.to, allowHalfOpen: true }), asked: EMPTY, said: EMPTY, cut: false };
    this.open.add(conn);
    rig.setNoDelay(true);
    conn.app.setNoDelay(true);
    rig.on('data', (d) => { if (!conn.cut) this.fromRig(conn, d); });
    conn.app.on('data', (d) => { if (!conn.cut) this.fromApp(conn, d); });
    rig.on('end', () => conn.app.end());
    conn.app.on('end', () => { if (!conn.cut) rig.end(conn.said); conn.said = EMPTY; });
    // A socket's error is followed by its close, and one end's close is the other's.
    rig.on('error', () => conn.app.destroy());
    conn.app.on('error', () => rig.destroy());
    rig.on('close', () => { conn.app.destroy(); this.ended(conn); });
    conn.app.on('close', () => { if (!conn.cut) rig.end(); this.ended(conn); });
  }

  /** Both sockets of a connection are ended: an answer awaited on it can no longer come. */
  ended(conn) {
    if (!conn.rig.closed || !conn.app.closed || !this.open.delete(conn)) return;
    const r = this.armed && this.armed.request;
    if (r && r.connection === conn.n) this.fail(`connection ${conn.n} ended with no answer to @${r.id} ${r.body}`);
  }

  /** A slow reader holds its writer back: what waits here for it is one read's worth, and the rest of a line held before that. */
  static forward(from, to, data) {
    if (data.length === 0 || to.write(data)) return;
    from.pause();
    to.once('drain', () => from.resume());
  }

  fromRig(conn, data) {
    Cutter.forward(conn.rig, conn.app, data);
    const [lines, rest] = split(Buffer.concat([conn.asked, data]));
    conn.asked = rest;
    for (const line of lines) {
      const words = text(line);
      const counted = this.counted.get(words);
      if (counted) counted.push(conn.n);
      const m = REQUEST.exec(words);
      if (!m) continue;
      const request = { connection: conn.n, id: m[1], body: m[2] };
      this.requests.push(request);
      if (this.armed && !this.armed.request && this.armed.pattern.test(request.body)) this.armed.request = request;
    }
    this.bounded(conn, rest, 'the rig');
  }

  fromApp(conn, data) {
    const [lines, rest] = split(Buffer.concat([conn.said, data]));
    conn.said = rest;
    const r = this.armed && this.armed.request;
    const at = r && r.connection === conn.n ? lines.findIndex((l) => { const m = ANSWER.exec(text(l)); return m !== null && m[1] === r.id; }) : -1;
    if (at < 0) {
      Cutter.forward(conn.app, conn.rig, Buffer.concat(lines));
      this.bounded(conn, rest, 'the app');
      return;
    }
    const { resolve } = this.armed;
    this.armed = null;
    conn.cut = true;
    conn.app.destroy();
    // The lines ahead of the answer are the rig's; its socket ends once they are written, and nothing follows them.
    conn.rig.write(Buffer.concat(lines.slice(0, at)), () => {
      conn.rig.destroy();
      resolve({ ...r, answer: text(lines[at]) });
    });
  }

  /** A line longer than the relay holds ends its connection, and the wait for an answer with it. */
  bounded(conn, rest, who) {
    if (rest.length <= this.maxRest) return;
    conn.cut = true;
    conn.rig.destroy();
    conn.app.destroy();
    this.fail(`${who} said more than ${this.maxRest} bytes on connection ${conn.n} with no end of line`);
  }

  /** End every connection and stop listening; resolves once the port is free. */
  close() {
    if (this.closed) return this.closed;
    this.closed = new Promise((resolve) => this.server.close(() => resolve()));
    this.fail('the relay closed before an answer was lost');
    for (const c of this.open) { c.cut = true; c.rig.destroy(); c.app.destroy(); }
    return this.closed;
  }
}

module.exports = { Cutter };
