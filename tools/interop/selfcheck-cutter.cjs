#!/usr/bin/env node
// The interop lane's cutting relay (tests/interop/lib/cutter.cjs) checked on loopback sockets of this process's own before the
// lane runs (tools/test.sh interop): no app, no network, nothing on a clock but each wait's bound. What a scripted rig and a
// scripted app say is written byte for byte and what the other end got is compared byte for byte.
//
//   selfcheck-cutter.cjs     exit 0 every check passed; 1 a check failed (each said on standard error)
'use strict';
const net = require('node:net');
const path = require('node:path');
const lib = path.join(__dirname, '..', '..', 'tests', 'interop', 'lib');
const { Cutter } = require(path.join(lib, 'cutter.cjs'));
const { within } = require(path.join(lib, 'inbox.cjs'));

const MS = 5000;
const GO = /^PLAYLIST GO /;
const failures = [];
let passed = 0;
const check = (ok, words) => { if (ok) passed++; else failures.push(words); };

/** One end of a connection as its script holds it: what it got, whole, and its end. */
class End {
  constructor(socket) {
    this.socket = socket;
    this.parts = [];
    this.length = 0;
    this.waiting = new Set();
    const look = () => { for (const w of this.waiting) w(); };
    socket.setNoDelay(true);
    socket.on('data', (d) => { this.parts.push(d); this.length += d.length; look(); });
    // How a socket ends (its end or a reset) is the other end's doing and no check's failure: what it got is.
    socket.on('error', (e) => { this.error = e.code; });
    this.over = new Promise((resolve) => socket.on('close', () => { look(); resolve(); }));
  }

  /** All it got, as one. */
  get got() {
    if (this.parts.length !== 1) this.parts = [Buffer.concat(this.parts)];
    return this.parts[0];
  }

  /** Resolves once everything it was to get has come, byte for byte, or once its connection ended. */
  has(expected) {
    const done = () => this.length >= Buffer.byteLength(expected) || this.socket.closed;
    return new Promise((resolve) => {
      const w = () => { if (done()) { this.waiting.delete(w); resolve(); } };
      this.waiting.add(w);
      w();
    });
  }

  write(data) { return new Promise((resolve) => this.socket.write(data, resolve)); }
}

/** A scripted app, a relay before it, and connections made through the relay: { rig, app, conn } each. */
async function bench(options) {
  const arrivals = [];
  const waiting = [];
  const app = net.createServer((s) => { const e = new End(s); if (waiting.length) waiting.shift()(e); else arrivals.push(e); });
  await new Promise((resolve) => app.listen(0, '127.0.0.1', resolve));
  const relay = await Cutter.listen('127.0.0.1', { host: '127.0.0.1', port: app.address().port }, options);
  const ends = [];
  return {
    relay,
    connect: async () => {
      const [host, port] = relay.address.split(':');
      const rig = new End(net.connect({ host, port: Number(port) }));
      const it = { rig, app: await within(arrivals.length ? arrivals.shift() : new Promise((r) => waiting.push(r)), MS, 'connection at the app') };
      it.conn = [...relay.open].at(-1);
      ends.push(it.rig, it.app);
      return it;
    },
    end: async () => {
      await within(relay.close(), MS, 'end of the relay');
      for (const e of ends) e.socket.destroy();
      await within(new Promise((resolve) => app.close(resolve)), MS, 'end of the scripted app');
    },
  };
}

/** The app says `data` and the relay has read it, so what follows comes to the relay apart from it. */
async function saysApart(c, data) {
  const upTo = c.conn.app.bytesRead + Buffer.byteLength(data);
  await c.app.write(data);
  await within((async () => { while (c.conn.app.bytesRead < upTo && !c.conn.app.destroyed) await new Promise(setImmediate); })(), MS, 'sight of those bytes at the relay');
}

/** The rig's request reached the app; the app then answers in `pieces`, each read by the relay before the next is said. */
async function exchange(c, request, pieces) {
  const before = c.app.length;
  await c.rig.write(request);
  await within(c.app.has(Buffer.concat([c.app.got.subarray(0, before), Buffer.from(request)])), MS, 'request at the app');
  for (const p of pieces) await saysApart(c, p);
}

/** Unarmed, both ends get every byte the other wrote: lines cut over writes, bytes no text holds, and a rest with no newline. */
async function relays() {
  const b = await bench({ counts: ['@wh WHOAMI', '@ctx CONTEXT'] });
  const c = await b.connect();
  const bytes = Buffer.from([0x40, 0x73, 0x31, 0x00, 0xff, 0xfe, 0x0d, 0x0a, 0xc3]);
  const asked = [Buffer.from('HELLO Stagewatch\n@s1-abc PLAYLIST GO show EXP'), Buffer.from('ECT it1\r\n@pa AUTH-PROOF 0f0f\n@wh WHOAMI\n@wh WHO'), Buffer.from('AMI\n@wh WHOAMI 1\n'), bytes, Buffer.from(' end')];
  const said = [Buffer.from('NONCE 00\nOK @s1-'), Buffer.from('abc show: playing\r\nSTATE {"a"'), Buffer.from(':1}\n'), bytes, Buffer.from('a rest')];
  for (const p of asked) await c.rig.write(p);
  for (const p of said) await saysApart(c, p);
  c.app.socket.end();
  await within(c.rig.over, MS, "end of the rig's side once the app ended");
  c.rig.socket.destroy();
  await within(c.app.over, MS, "end of the app's side once the rig ended");
  check(c.app.got.equals(Buffer.concat(asked)), `unarmed, the app got ${JSON.stringify(c.app.got.toString('latin1'))}, not every byte the rig wrote`);
  check(c.rig.got.equals(Buffer.concat(said)), `unarmed, the rig got ${JSON.stringify(c.rig.got.toString('latin1'))}, not every byte the app wrote`);
  check(JSON.stringify(b.relay.requests) === JSON.stringify([{ connection: 1, id: 's1-abc', body: 'PLAYLIST GO show EXPECT it1' }]),
    `the requests noted are ${JSON.stringify(b.relay.requests)}, not the one, whole, and no other line (a proof least of all)`);
  check(JSON.stringify([...b.relay.counted]) === JSON.stringify([['@wh WHOAMI', [1, 1]], ['@ctx CONTEXT', []]]),
    `the lines counted are ${JSON.stringify([...b.relay.counted])}, not the two asked for whole, by connection`);
  await b.end();
}

/** A line far longer than a socket takes at once passes whole, each way. */
async function long() {
  const b = await bench();
  const c = await b.connect();
  const line = Buffer.concat([Buffer.alloc(3 * 1024 * 1024, 'x'), Buffer.from('\n')]);
  for (const [from, to] of [[c.app, c.rig], [c.rig, c.app]]) {
    from.write(line);
    await within(to.has(line), MS, 'whole long line').catch((e) => check(false, e.message));
    check(to.got.equals(line), `a line of ${line.length} bytes came as ${to.got.length}`);
  }
  await b.end();
}

/**
 * A reader that takes nothing holds its writer back, each way: the relay stops reading, never holding more for that reader than one
 * read and a line's rest, and once the reader takes again every byte comes. What is said is far more than the sockets between hold.
 */
async function holds() {
  const b = await bench();
  const c = await b.connect();
  const line = Buffer.concat([Buffer.alloc(64 * 1024 - 1, 'y'), Buffer.from('\n')]);
  const all = Buffer.concat(Array(512).fill(line));
  const most = 1024 * 1024;
  for (const [what, from, to, source, sink] of [["the app's", c.app, c.rig, c.conn.app, c.conn.rig], ["the rig's", c.rig, c.app, c.conn.rig, c.conn.app]]) {
    let waiting = 0;
    // Heard after the relay's own listener, so it reads what that read left waiting for the reader.
    source.on('data', () => { waiting = Math.max(waiting, sink.writableLength); });
    const upTo = source.bytesRead + all.length;
    const had = to.length;
    to.socket.pause();
    from.write(all);
    // A write the kernel takes whole pauses the source for a turn or two; one that waits for the reader pauses it until it reads.
    let turns = 0;
    await within((async () => {
      while (turns < 100 && source.bytesRead < upTo) {
        await new Promise(setImmediate);
        turns = source.isPaused() && sink.writableNeedDrain ? turns + 1 : 0;
      }
    })(), MS, `stop of the relay's reading of ${what} side`).catch((e) => check(false, e.message));
    check(source.bytesRead < upTo, `with nobody reading, the relay took all ${all.length} bytes of ${what} side`);
    to.socket.resume();
    await within(to.has(Buffer.concat([to.got.subarray(0, had), all])), MS, `end of the bytes of ${what} side once their reader takes them`).catch((e) => check(false, e.message));
    check(to.got.subarray(had).equals(all), `of ${all.length} bytes of ${what} side a slow reader got ${to.length - had}, or not the same`);
    check(waiting > 0 && waiting <= most, `the relay held ${waiting} bytes for a reader of ${what} side, not some and at most ${most}`);
  }
  await b.end();
}

/**
 * Armed, the answer to `id` never reaches the rig: `pieces` are what the app says after the request, `passes` all the rig may
 * get of it. Then a second connection is made, and the same request's answer passes on it.
 */
async function loses(what, pieces, answer, passes, id = 's1-ab') {
  const b = await bench();
  const c = await b.connect();
  const cut = b.relay.arm(GO);
  const before = `@s0-ab PLAYLIST CUE show it1\n`;
  await exchange(c, before, ['OK @s0-ab show: cued\n']);
  await exchange(c, `@${id} PLAYLIST GO show\n`, pieces);
  const lost = await within(cut, MS, `answer lost (${what})`).catch((e) => ({ failed: e.message }));
  await within(c.rig.over, MS, `end of the rig's side once its answer was lost (${what})`).catch((e) => { lost.failed = lost.failed || e.message; });
  const want = { connection: 1, id, body: 'PLAYLIST GO show', answer };
  check(JSON.stringify(lost) === JSON.stringify(want), `${what}: the cut says ${JSON.stringify(lost)}, not ${JSON.stringify(want)}`);
  const all = 'OK @s0-ab show: cued\n' + passes;
  check(c.rig.got.toString() === all, `${what}: the rig got ${JSON.stringify(c.rig.got.toString())}, not ${JSON.stringify(all)}`);
  await within(c.app.over, MS, `end of the app's side once its answer was lost (${what})`).catch((e) => check(false, e.message));
  const again = await b.connect();
  await exchange(again, `@s2-ab PLAYLIST GO show\n`, ['OK @s2-ab show: playing\n']);
  await within(again.rig.has('OK @s2-ab show: playing\n'), MS, `answer on the second connection (${what})`).catch((e) => check(false, e.message));
  check(again.rig.got.toString() === 'OK @s2-ab show: playing\n' && b.relay.connections === 2,
    `${what}: the second connection's rig got ${JSON.stringify(again.rig.got.toString())}, not its answer`);
  const noted = b.relay.requests.at(-1);
  const second = { connection: 2, id: 's2-ab', body: 'PLAYLIST GO show' };
  check(JSON.stringify(noted) === JSON.stringify(second), `${what}: the last request noted is ${JSON.stringify(noted)}, not ${JSON.stringify(second)}`);
  await b.end();
}

/** A wait that can no longer end well ends in words: `act` is what ends it, `words` what the rejection must say. */
async function ends(what, act, words, options) {
  const b = await bench(options);
  const c = await b.connect();
  const cut = b.relay.arm(GO);
  await exchange(c, '@s1-ab PLAYLIST GO show\n', []);
  await act(b, c);
  const said = await within(cut.then(() => 'a cut', (e) => e.message), MS, `end of the wait (${what})`).catch((e) => e.message);
  check(words.test(said), `${what}: the wait ended with ${JSON.stringify(said)}, not ${words}`);
  await b.end();
}

async function main() {
  await relays();
  await long();
  await holds();
  await loses('an answer in one write', ['OK @s1-ab show: playing\n'], 'OK @s1-ab show: playing', '');
  await loses('an answer that is a refusal', ['ERR @s1-ab no such item\r\n'], 'ERR @s1-ab no such item', '');
  await loses('an answer of its id alone', ['OK @s1-ab\n'], 'OK @s1-ab', '');
  await loses("an answer cut inside 'OK @'", ['OK', ' @', 's1-ab show: ', 'playing\n'], 'OK @s1-ab show: playing', '');
  await loses('an answer behind another line in one write', ['OK @pi 12\nOK @s1-ab show: playing\nSTATE {}\n'], 'OK @s1-ab show: playing', 'OK @pi 12\n');
  await loses('an answer behind a STATE that shows the item', ['STATE {"item":', '"it2"}\n', 'OK @s1-ab show: playing\n'], 'OK @s1-ab show: playing', 'STATE {"item":"it2"}\n');
  await loses("another id's answer, and one whose id only starts the same", ['OK @s9-ab x\n', 'OK @s1-abc y\nERR @s1-abcd z\n', 'OK @s1-ab show: playing\n'],
    'OK @s1-ab show: playing', 'OK @s9-ab x\nOK @s1-abc y\nERR @s1-abcd z\n');
  await ends('the app ends with no answer', (b, c) => { c.app.socket.destroy(); }, /^connection 1 ended with no answer to @s1-ab PLAYLIST GO show$/);
  await ends('the rig ends with no answer', (b, c) => { c.rig.socket.destroy(); }, /^connection 1 ended with no answer to @s1-ab PLAYLIST GO show$/);
  await ends('the relay closes', (b) => b.relay.close(), /^the relay closed before an answer was lost$/);
  await ends('a line longer than the relay holds', (b, c) => c.app.write('S'.repeat(65)), /^the app said more than 64 bytes on connection 1 with no end of line$/, { maxRest: 64 });
}

main().catch((e) => failures.push(`the self-check could not run: ${e.message}`)).then(() => {
  for (const f of failures) console.error(`interop self-check: ${f}`);
  if (failures.length) console.error(`interop self-check: ${failures.length} failed, ${passed} passed (cutter.cjs)`);
  else console.log(`interop self-check: ${passed} checks passed (cutter.cjs)`);
  process.exit(failures.length ? 1 : 0);
});
