// What the interop rows assert, shared by the topologies (lan.interop.cjs, laptop.interop.cjs). Every check reads an app's
// own published state, never the driver's belief: Patterns' STATE and EYE over its wire, paired by proof; PlayMap's STATE and
// NODES over its wire, paired by proof; AGMessage's context, health and admin settings as its admin reads them from its own
// 127.0.0.1; the rig's own lines and frames. Each wait polls until its fact holds or its deadline passes (the contract's number × 1.5 + 2 s, as
// each row says), and nothing is retried: a fact that does not come in time fails the row with the last thing read.
'use strict';
const dgram = require('node:dgram');
const fs = require('node:fs');
const path = require('node:path');
const { until, fatal } = require('./inbox.cjs');
const { request, get } = require('./net.cjs');
const { hex } = require('./run.cjs');
const { sweep } = require('./sweep.cjs');

/** Whether text names addr as a whole address (10.99.0.2 is not named by 10.99.0.25, and is by a sentence that ends on it). */
function namesAddress(text, addr) {
  return new RegExp(`(^|[^0-9.])${addr.replace(/\./g, '\\.')}($|[^0-9.]|\\.(?![0-9]))`).test(String(text || ''));
}

/** A peer's addr as the list of addresses its hellos may come from (one on a LAN; a laptop's own two on one host). */
const addrsOf = (p) => [].concat(p.addr);
const said = (addrs) => addrs.join(' or ');

/**
 * Why Patterns draws the Stagewatch its link follows amber, when that link's 13.16.3 record alone makes it so (Show Bus 1.3
 * §13.16.4: an app's light is no better than its live link's record), and null otherwise: the record live and amber, the key
 * taken, the show not stuck, the link held off nothing and no conflict on the row, and then either `level0` (level 0 and
 * `legacy`: neither end proves itself) or `scope` (level 1, proof mutual, pinned by the proof or local, and flagged `scope` alone, the
 * verdict's scope `node`). Anything else that makes it amber is neither.
 */
function amberByRecord(st, app) {
  const sw = (st.bus && st.bus.stagewatch) || {};
  const rec = sw.link || {};
  const flags = rec.flags || [];
  if (app.conflict || sw.key !== 'key' || sw.stuck !== false || sw.held || rec.state !== 'live' || rec.light !== 'amber') return null;
  if (rec.level === 0 && flags.includes('legacy')) return 'level0';
  // Level 1, both ends proved, pinned by the proof (or on this machine's loopback), and the one flag Patterns' core raises because the rig's LINK verdict says its
  // key's scope as its own §7.1 word, `node`, where Patterns ranks 13.5.3's ladder. Stagewatch's verdict is the side that differs from its own kit and every
  // 1.3 core (docs/WHATS_NEXT.md, "The verdict's scope word"): this arm holds only until that is decided, and goes with the decision.
  if (rec.level === 1 && rec.proof === 'mutual' && (rec.tls === 'pinned' || rec.tls === 'local') && rec.scope === 'node' && flags.length === 1 && flags[0] === 'scope') return 'scope';
  return null;
}

/**
 * A Stagewatch's own light and headline as a row reads them from its context, and the links it accepted on /ws at level 0 that make
 * it amber, if any make it so. Show Bus 1.3 §6 P2 and 13.16.5 (Stagewatch 2.24): a link a bound node key proves and that runs no LINK
 * — PlayMap's and AGMessage's at these pins — is amber over green on the acceptor, its item `link:ws:<id>` saying "level 0"; the
 * headline leaves them out, so it stays the show's own. `acceptedLevel0` lists their ids only when every amber or red item is such a
 * link; otherwise it is null, and an amber context is the show's own.
 */
function ownLight(c) {
  const urgent = (c.items || []).filter((i) => i.light === 'amber' || i.light === 'red');
  const level0 = urgent.length > 0 && urgent.every((i) => i.light === 'amber' && /^link:ws:/.test(i.id) && /^level 0/.test(i.state || ''));
  return { light: c.light, headline: c.headline, acceptedLevel0: level0 ? urgent.map((i) => i.id.slice('link:ws:'.length)).sort() : null };
}

/** What each reason amberByRecord gives says, in a row's facts. */
const AMBER_BY = {
  level0: "its link's record at level 0 (Show Bus 1.3 §13.16.4); the app's own context neither amber nor red, with this headline — or, from Stagewatch 2.24, amber only by the links it accepted on /ws at level 0 (13.16.5, named in the row's own fact), which its headline leaves out",
  scope: "its link's record at level 1, flagged scope alone: the rig's verdict says scope node, which Patterns ranks below post (Stagewatch's verdict word, held until decided: docs/WHATS_NEXT.md); the app's own context neither amber nor red, with this headline",
};

/** Patterns hears each of peers ({ kind, id, addr, linked, own }, addr one address or a list of them): its STATE's bus.apps
 *  lists the id as live, and its EYE's card for the id names an address the hellos came from. The Stagewatch its link follows
 *  (`linked`) may be amber for its link's record alone (amberByRecord: at level 0, or at level 1 flagged scope alone): Patterns draws that row the worse
 *  of the app's own context light and the record (Show Bus 1.3 §13.16.4; red over amber over green over grey), so `own()`, read
 *  from that app itself and never from Patterns, must say neither amber nor red (green, or grey for a timer at rest) with the
 *  very headline Patterns' row carries — then nothing but the record is amber. The one amber of its own it may have is 13.16.5's
 *  for the links it accepted at level 0 (ownLight's acceptedLevel0: every one of its amber items such a link, its headline the
 *  show's own): never a fault of its show, and the read names them. The read says so. Resolves with what it read. */
async function patternsHears(pat, peers, ms) {
  return until(async () => {
    const st = await pat.state();
    const apps = (st.bus && st.bus.apps) || [];
    const eye = await pat.eyeJson();
    const read = {};
    for (const p of peers) {
      const app = apps.find((a) => a.kind === p.kind && a.id === p.id);
      if (!app) throw new Error(`Patterns' bus.apps has no ${p.kind} ${p.id}: ${JSON.stringify(apps.map((a) => `${a.kind}:${a.id}`))}`);
      let amberBy = null;
      let ownSaid = '';
      const byRecord = p.linked && p.own && app.light === 'amber' ? amberByRecord(st, app) : null;
      if (byRecord) {
        const own = await p.own();
        if (own.light === 'red' || (own.light === 'amber' && !(own.acceptedLevel0 && own.acceptedLevel0.length)) || own.headline !== app.headline) {
          throw new Error(`Patterns draws ${p.kind} ${p.id} amber "${app.headline}" while that app's own context says ${own.light} "${own.headline}": not its link's record alone`);
        }
        amberBy = byRecord;
        ownSaid = own.light === 'amber' ? `amber by the links it accepted at level 0: ${own.acceptedLevel0.join(', ')}` : own.light;
      }
      if (app.light === 'red' || (app.light === 'amber' && !amberBy)) throw new Error(`Patterns hears ${p.kind} ${p.id} but not live: ${app.light} "${app.headline}"`);
      const card = (eye.nodes || []).find((n) => n.id === `app:${p.id}`);
      if (!card) throw new Error(`Patterns' EYE has no card app:${p.id}`);
      const words = [card.sub, ...(card.words || [])].join(' · ');
      if (!addrsOf(p).some((a) => namesAddress(words, a))) throw new Error(`Patterns' EYE card for ${p.kind} ${p.id} names no ${said(addrsOf(p))}: "${card.sub}"`);
      read[p.kind] = { id: p.id, light: app.light, headline: app.headline, eye: card.sub, ...(amberBy ? { amberBy: AMBER_BY[amberBy], own: ownSaid } : {}) };
    }
    return read;
  }, ms, 'Patterns hearing ' + peers.map((p) => p.kind).join(' and '));
}

/**
 * PlayMap hears each of peers ({ t, id, addr, followed }, addr one address or a list of them): its NODES lists the id, of
 * that kind, live, and says where it heard it ("heard at <addr>": NODES has no address field of its own), an address the
 * hellos came from. The one exception is the Patterns it follows (`followed`): once PlayMap holds that Patterns' context,
 * NODES shows that context's own headline, which names no address, and the read says so (address null). Resolves with what
 * it read.
 */
async function playmapHears(pm, peers, ms) {
  return until(async () => {
    const nodes = await pm.nodes();
    const read = {};
    for (const p of peers) {
      const n = nodes.find((x) => x.t === p.t && x.id === p.id);
      if (!n) throw new Error(`PlayMap's NODES has no ${p.t} ${p.id}: ${JSON.stringify(nodes.map((x) => `${x.t}:${x.id}`))}`);
      if (n.live !== true) throw new Error(`PlayMap hears ${p.t} ${p.id} but not live`);
      const heard = /^heard at (\S+)$/.exec(n.headline || '');
      if (heard && !addrsOf(p).includes(heard[1])) throw new Error(`PlayMap heard ${p.t} ${p.id} at ${heard[1]}, not ${said(addrsOf(p))}`);
      if (!heard && !p.followed) throw new Error(`PlayMap's NODES entry for ${p.t} ${p.id} says "${n.headline}", not where it heard it`);
      read[p.t] = { id: n.id, light: n.light, headline: n.headline, address: heard ? heard[1] : null };
    }
    return read;
  }, ms, 'PlayMap hearing ' + peers.map((p) => p.t).join(' and '));
}

/** AGMessage hears each of peers ({ t, id, addr, own }, addr one address or a list of them): its context's peers list the id, of
 *  that kind, live (green), and its admin's settings list it live from an address its hellos came from (the context carries no
 *  address). An amber row is a peer it has stopped hearing, with one exception: the Stagewatch its key reads carries that app's own
 *  light and headline, and that light may be 13.16.5's amber for the links it accepted at level 0, AGMessage's own among them. So
 *  `own()`, read from that app itself and never from AGMessage, must then say that amber for those links alone, with the very
 *  headline the row carries, and the read names them. Resolves with what it read, and every peer its context lists. */
async function agmessageHears(agm, peers, ms) {
  return until(async () => {
    const ctx = await agm.context();
    const listed = ctx.peers || [];
    const heard = (await agm.settings()).peers || [];
    const read = {};
    for (const p of peers) {
      const n = listed.find((x) => x.t === p.t && x.id === p.id);
      if (!n) throw new Error(`AGMessage's context peers have no ${p.t} ${p.id}: ${JSON.stringify(listed.map((x) => `${x.t}:${x.id}`))}`);
      let ownSaid = null;
      if (n.light === 'amber' && p.own) {
        const own = await p.own();
        if (own.light === 'amber' && own.acceptedLevel0 && own.headline === n.headline) ownSaid = `amber by the links it accepted at level 0: ${own.acceptedLevel0.join(', ')}`;
      }
      if (n.light === 'red' || (n.light === 'amber' && !ownSaid)) throw new Error(`AGMessage hears ${p.t} ${p.id} but not live: ${n.light} "${n.headline}"`);
      const h = heard.find((x) => x.t === p.t && x.id === p.id);
      if (!h) throw new Error(`AGMessage's admin settings list no peer ${p.t} ${p.id}`);
      if (h.status !== 'live') throw new Error(`AGMessage's admin settings say ${p.t} ${p.id} is ${h.status}`);
      if (!addrsOf(p).includes(h.address)) throw new Error(`AGMessage heard ${p.t} ${p.id} from ${h.address}, not ${said(addrsOf(p))}`);
      read[p.t] = { id: n.id, light: n.light, headline: n.headline, address: h.address, status: h.status, ...(ownSaid ? { own: ownSaid } : {}) };
    }
    return { read, listed: listed.map((x) => `${x.t}:${x.id}`) };
  }, ms, 'AGMessage hearing ' + peers.map((p) => p.t).join(' and '));
}

/** The headline the rig's context gives a node it has only heard (Stagewatch's ShowNetwork.HelloOnly). */
const HELLO_ONLY = 'heard on the network — no context yet';

/** Show Bus §2: an address unheard this long is stale (SlidesBeacon.StaleAfter), so a hello heard more recently is live. */
const HELLO_STALE_S = 6;

/**
 * The rig hears each of peers ({ t, id, addr, helloOnly }, addr one address or a list of them) on the Show Bus (row S1.4), by
 * its hello: the rig's hello table (its `heard` line, hellos alone: a node link or a posted context adds no row there) lists
 * the id, of that kind, from an address its hellos came from, heard within §2's 6 s and with no conflict mark; and its context's
 * peers list the id, of that kind, live. A peer `helloOnly` (one that posts no context and holds no node link a credential
 * proves) is listed in the context with the words of a node only heard and no link. Resolves with what it read.
 */
async function rigHears(sw, peers, ms) {
  return until(async () => {
    const table = (await sw.heard()).peers;
    const listed = (await sw.context()).peers || [];
    const read = {};
    for (const p of peers) {
      const hello = table.find((x) => x.id === p.id);
      if (!hello) throw new Error(`the rig's hello table has no ${p.t} ${p.id}: ${JSON.stringify(table.map((x) => `${x.t}:${x.id}`))}`);
      if (hello.t !== p.t) throw new Error(`the rig heard ${p.id}'s hello as ${hello.t}, not ${p.t}`);
      if (hello.conflict) throw new Error(`the rig marks ${p.t} ${p.id} in conflict: ${hello.conflict}`);
      if (!addrsOf(p).includes(hello.address)) throw new Error(`the rig heard ${p.t} ${p.id}'s hello from ${hello.address}, not ${said(addrsOf(p))}`);
      if (!(hello.ageS < HELLO_STALE_S)) throw new Error(`the rig last heard ${p.t} ${p.id}'s hello ${hello.ageS} s ago`);
      const row = listed.find((x) => x.t === p.t && x.id === p.id);
      if (!row) throw new Error(`the rig's context peers have no ${p.t} ${p.id}: ${JSON.stringify(listed.map((x) => `${x.t}:${x.id}`))}`);
      if (row.heard !== 'live') throw new Error(`the rig hears ${p.t} ${p.id} as ${row.heard}`);
      if (p.helloOnly && (row.headline !== HELLO_ONLY || row.link !== '')) {
        throw new Error(`the rig's row for ${p.t} ${p.id} is not its hello's alone: "${row.headline}", link "${row.link}"`);
      }
      read[p.t] = {
        id: row.id,
        hello: { address: hello.address, addresses: hello.addresses, ageS: hello.ageS },
        context: { heard: row.heard, light: row.light, headline: row.headline, link: row.link, verified: row.verified },
      };
    }
    return read;
  }, ms, 'the rig hearing ' + peers.map((p) => p.t).join(', '));
}

/**
 * PlayMap's own reading of a peer's hello by Show Bus 1.3 §2 (row S1.6's PlayMap leg): its STATE's peers row for `p` ({ id,
 * addr }) is live and unmarked, said as heard at that one address (an id two machines say is amber, in the mark's words), or
 * the error that says how it is not. A row that is not there is the caller's to judge.
 */
function playmapUnmarked(peers, p) {
  const row = peers.find((x) => x.id === p.id);
  if (!row) return null;
  if (row.live !== true || row.light === 'amber' || row.headline !== `heard at ${p.addr}`) {
    return new Error(`PlayMap's STATE peers row for ${p.id} is ${row.live === true ? 'live' : 'not live'}, ${row.light} "${row.headline}", not live and unmarked at ${p.addr}`);
  }
  return null;
}

/**
 * The control that keeps PlayMap's "unmarked" reading honest (row S1.6): an id of the driver's own, said in hellos by two
 * senders in turn (inst A, B, A, …, two hosts' names) from the switch to PlayMap alone (unicast to `at` on the Show Bus port,
 * from a port of the driver's own: the driver never listens on the bus port, and no other app hears these), is marked by
 * PlayMap's reader within ms: its STATE's peers row for that id is amber in the mark's words, naming both senders at the
 * switch's address `from`, and its context lists no row for it; in the same reads `rig` ({ id, addr }) stays live and
 * unmarked and listed in its context. Resolves with what was read; the id is left to go stale and be forgotten (60 s after its
 * last hello), and until then it is one more peer of kind messenger in PlayMap's table: a reader after this picks PlayMap's
 * peers by id, never by kind.
 */
async function playmapMarksConflict(pm, { at, port, from, rig }, ms) {
  const id = `interop-ghost-${hex(4)}`;
  const senders = [{ host: 'ghost-a', inst: hex(4) }, { host: 'ghost-b', inst: hex(4) }];
  const hello = (s) => Buffer.from(JSON.stringify({ v: 1, t: 'messenger', proto: 3, id, name: 'Interop ghost', host: s.host, inst: s.inst, ports: { http: 9 } }));
  const socket = dgram.createSocket('udp4');
  await new Promise((resolve, reject) => { socket.once('error', reject); socket.bind(0, from, () => { socket.off('error', reject); resolve(); }); });
  let said = 0;
  const say = () => new Promise((resolve, reject) => socket.send(hello(senders[said++ % 2]), port, at, (e) => (e ? reject(e) : resolve())));
  try {
    const startedAt = Date.now();
    const marked = await until(async () => {
      // One hello more each read, the senders in turn: A, B, A is §2's two running nodes with one id.
      await say();
      const peers = (await pm.state()).peers || [];
      const rigWrong = playmapUnmarked(peers, rig);
      if (rigWrong) throw fatal(rigWrong.message);
      if (!peers.some((x) => x.id === rig.id)) throw fatal(`PlayMap's STATE peers lost ${rig.id} while the ghost was said`);
      const ghost = peers.find((x) => x.id === id);
      if (!ghost) throw new Error(`PlayMap's STATE peers have no ${id} after ${said} hellos`);
      const words = `two machines say they are ${id}: `;
      const both = senders.every((s) => (ghost.headline || '').includes(`${s.host} at ${from}`));
      if (ghost.light !== 'amber' || !(ghost.headline || '').startsWith(words) || !both) {
        throw new Error(`PlayMap's STATE peers row for ${id} is ${ghost.light} "${ghost.headline}", not marked`);
      }
      return { id, light: ghost.light, headline: ghost.headline, live: ghost.live };
    }, ms, `PlayMap marking ${id}, said by two senders in turn`);
    const markedMs = since(startedAt);
    const ctx = (await pm.context()).json;
    const listed = (ctx.peers || []).map((x) => x.id);
    if (listed.includes(id)) throw new Error(`PlayMap's context lists ${id}, an id it marks in conflict: ${JSON.stringify(listed)}`);
    if (!listed.includes(rig.id)) throw new Error(`PlayMap's context lists no ${rig.id}: ${JSON.stringify(listed)}`);
    return { ghost: marked, hellos: said, markedMs, contextPeers: listed };
  } finally {
    socket.close();
  }
}

/** The ids a list names more than once, each with its count. */
function twice(ids) {
  const counts = new Map();
  for (const id of ids) counts.set(id, (counts.get(id) || 0) + 1);
  return [...counts].filter(([, n]) => n > 1).map(([id, n]) => `${id} ×${n}`);
}

/**
 * One id is one peer (row S1.6): for `forMs`, each reader is read every `everyMs`, and each lists every id it names once and
 * each id of its `expect` exactly once. `readers` maps a reader's name to { read: () => ids it lists now, expect: ids }. Any
 * read naming an id twice, or missing an expected one, fails at once with the read. Resolves with the reads made and the most
 * entries each listed.
 */
async function oneIdOnePeer(readers, forMs, everyMs = 500) {
  const end = Date.now() + forMs;
  const facts = Object.fromEntries(Object.keys(readers).map((n) => [n, { reads: 0, most: 0 }]));
  for (;;) {
    for (const [name, r] of Object.entries(readers)) {
      const ids = await r.read();
      const doubled = twice(ids);
      if (doubled.length) throw new Error(`${name} lists one id more than once: ${doubled.join(', ')} (it lists ${JSON.stringify(ids)})`);
      const missing = r.expect.filter((id) => !ids.includes(id));
      if (missing.length) throw new Error(`${name} lists no ${missing.join(', ')} (it lists ${JSON.stringify(ids)})`);
      facts[name].reads++;
      facts[name].most = Math.max(facts[name].most, ids.length);
    }
    if (Date.now() >= end) return facts;
    await new Promise((res) => setTimeout(res, everyMs));
  }
}

/**
 * A show app's own context reaches the rig (rows S2.1, S2.3, S2.7): `own()` reads the app's own context ({ light, headline })
 * and the rig's context peers row for `id` must say the same light and headline, proved by the app's own key (verified "key")
 * on its node link (link "ws"). `onRead`, when given, sees every context of the rig's read on the way and may end the wait at
 * once (by throwing fatal()). Resolves with the pair once they agree, within ms.
 */
async function rigShowsContext(sw, id, own, ms, what, onRead = null) {
  return until(async () => {
    const mine = await own();
    const ctx = await sw.context();
    if (onRead) onRead(ctx);
    const row = (ctx.peers || []).find((x) => x.id === id);
    if (!row) throw new Error(`the rig's context has no peers row for ${id}`);
    if (row.verified !== 'key' || row.link !== 'ws') throw new Error(`the rig's row for ${id} is verified "${row.verified}", link "${row.link}"`);
    if (row.light !== mine.light || row.headline !== mine.headline) {
      throw new Error(`the rig says ${row.light} "${row.headline}", ${what} says ${mine.light} "${mine.headline}"`);
    }
    return { own: { light: mine.light, headline: mine.headline }, rig: { light: row.light, headline: row.headline, verified: row.verified, link: row.link } };
  }, ms, `${what}'s context in the rig's`);
}

/**
 * AGMessage's link to the rig speaking with the node key the rig made for it, read from both ends: AGMessage's own health (its link
 * connected, its key accepted, over TLS pinned at the certificate the rig serves, as the rig's ready line says it), its settings (the
 * https:// address that was typed, the key sealed in the file they are kept in) and the rig (one node link of that id, a messenger,
 * proved by that key, from one of `addrs`; and no mark that it saw that key in clear). The rig marks a key only when it comes in
 * clear from another machine, never at 127.0.0.1 or from an address of its own (WebServer.NoteClear), so the mark's absence says
 * something on the LAN alone: a row on one host does not claim it. Resolves with what was read, within ms.
 */
async function agmessageKeyed(agm, sw, id, addrs, ms) {
  const key = sw.keyFor('agmessage');
  return until(async () => {
    const h = await agm.hostHealth();
    const tls = (h.tls && h.tls.link) || {};
    const wrong = [];
    if (h.stage !== 'connected') wrong.push(`its link is "${h.stage}"`);
    if (!h.stageKey || h.stageKey.state !== 'accepted') wrong.push(`its key is ${JSON.stringify(h.stageKey)}`);
    if (tls.on !== true || tls.pinned !== true || tls.problem || hexOf(tls.fp) !== hexOf(sw.tls)) {
      wrong.push(`its link's TLS is ${JSON.stringify({ on: tls.on, pinned: tls.pinned, problem: tls.problem, fp: tls.fp })}, not pinned at the rig's ${sw.tls}`);
    }
    const set = await agm.settings();
    if (set.stagewatchUrl !== `https://${agm.url.replace(/^\w+:\/\//, '')}`) wrong.push(`a key is typed beside the address ${set.stagewatchUrl}, not an https:// one`);
    if (set.stagewatchKeySet !== true) wrong.push('its settings hold no key');
    const inClear = agm.keyInClear();
    if (inClear.settings) wrong.push('its settings file holds a secret in clear');
    const rows = (await sw.nodes()).filter((n) => n.id === id).map(({ t, verified, keyId, address, links }) => ({ t, verified, keyId, address, links }));
    if (rows.length !== 1 || rows[0].t !== 'messenger' || rows[0].verified !== 'key' || rows[0].keyId !== key.id || rows[0].links !== 1 || !addrs.includes(rows[0].address)) {
      wrong.push(`the rig's record of its node link is ${JSON.stringify(rows)}`);
    }
    const saved = sw.savedKeys().find((k) => k.id === key.id);
    if (!saved || saved.node !== id || saved.nodeKind !== 'messenger') wrong.push(`its key in --state is bound to ${JSON.stringify(saved || null)}`);
    else if (saved.clearFrom !== null) wrong.push(`the rig saw its key in clear from ${saved.clearFrom}`);
    if (wrong.length) throw new Error(`AGMessage does not speak with its own node key over the rig's TLS: ${wrong.join('; ')}`);
    return { link: { stage: h.stage, key: h.stageKey.state, url: set.stagewatchUrl, tls: { on: tls.on, pinned: tls.pinned } }, keyInClear: inClear, rig: rows[0] };
  }, ms, "AGMessage's link speaking with its own node key");
}

/** A certificate's fingerprint as its hex alone: no scheme word, no colons, lower case. */
const hexOf = (fp) => String(fp || '').toLowerCase().replace(/^sha256:/, '').replace(/[^0-9a-f]/g, '');

/**
 * Every app's view of its Stagewatch link, as each publishes it: PlayMap's STATE link (its state, the address it dials and
 * its timer), AGMessage's health (`stage`), Patterns' STATE bus.stagewatch (its state, the address it follows, its time).
 */
async function stagewatchLinks(apps) {
  const pm = (await apps.playmap.state()).links.stagewatch;
  const agm = (await apps.agmessage.hostHealth()).stage;
  const pat = (await apps.patterns.state()).bus.stagewatch;
  const rec = pat.link || {};
  return {
    playmap: { state: pm.state, host: pm.host, text: pm.timer && pm.timer.text, trusted: pm.timer && pm.timer.trusted },
    agmessage: { state: agm },
    // Its link's record beside the row: whom it names (peer), the level and proof it stands at, and the kid it proved with.
    patterns: { state: pat.state, name: pat.name, text: pat.text, stuck: pat.stuck,
      record: { state: rec.state, peer: rec.peer ? rec.peer.id : null, level: rec.level, proof: rec.proof, kid: rec.kid, tls: rec.tls } },
  };
}

/** Every link to the rig live: PlayMap's with a time it trusts, AGMessage's connected, Patterns' live. */
const allLive = (l) => l.playmap.state === 'live' && l.playmap.trusted === true && l.agmessage.state === 'connected' && l.patterns.state === 'live';

/** The links that still hold on to the rig (live, connected or stale), as [app, state] pairs; none once every link is gone. */
const stillHeld = (l) => [['PlayMap', l.playmap.state], ['AGMessage', l.agmessage.state], ['Patterns', l.patterns.state]]
  .filter(([, s]) => s === 'live' || s === 'connected' || s === 'stale');

/**
 * The rig's two lockout tables now, for the addresses in never: address → { pins, viewPasses }, and the words for each count
 * that is not 0.
 */
async function readLockout(sw, never) {
  const t = await sw.auth();
  const read = {};
  const counted = [];
  for (const a of never) {
    read[a] = { pins: t.pins[a] || 0, viewPasses: t.viewPasses[a] || 0 };
    if (read[a].pins) counted.push(`${a} (${read[a].pins} wrong PINs)`);
    if (read[a].viewPasses) counted.push(`${a} (${read[a].viewPasses} wrong view passes)`);
  }
  return { read, counted };
}

/** After a row: no address in never is counted in either of the rig's lockout tables; what was read goes in the row. */
async function lockoutAfter(sw, r, never) {
  const { read, counted } = await readLockout(sw, never);
  Object.assign(r.auth, read);
  if (counted.length) throw new Error(`the rig counted failures against ${counted.join(', ')}`);
}

/**
 * No address is ever counted (row S7.4): every row the matrix holds before `self` read the rig's lockout tables after it (its
 * `auth` names the addresses it read, each 0 in both tables, which lockoutAfter asserted as it read them), and neither of the
 * rig's tables counts any address now. Resolves with what was read.
 */
async function nobodyCounted(sw, matrix, self) {
  const rows = matrix.doc.rows.filter((x) => x.id !== self);
  const unread = rows.filter((x) => x.verdict !== 'pass' || Object.keys(x.auth).length === 0).map((x) => x.id);
  if (unread.length) throw new Error(`rows that did not pass with the lockout tables read after them: ${unread.join(', ')}`);
  const counted = rows.flatMap((x) => Object.entries(x.auth).filter(([, n]) => n.pins || n.viewPasses).map(([a]) => `${x.id} ${a}`));
  if (counted.length) throw new Error(`addresses counted after a row: ${counted.join(', ')}`);
  const t = await sw.auth();
  const now = [...Object.entries(t.pins).map(([a, n]) => [a, n, 'wrong PINs']), ...Object.entries(t.viewPasses).map(([a, n]) => [a, n, 'wrong view passes'])]
    .filter(([, n]) => n > 0);
  if (now.length) throw new Error(`the rig counts ${now.map(([a, n, what]) => `${a} (${n} ${what})`).join(', ')}`);
  return { rowsRead: rows.map((x) => x.id), addresses: [...new Set(rows.flatMap((x) => Object.keys(x.auth)))], tables: { pins: t.pins, viewPasses: t.viewPasses } };
}

/** The time since `from` (unix ms), for a row's measured facts. */
const since = (from) => Date.now() - from;

/** The ms left of a deadline counted from `from` (unix ms, the moment the contract's clock starts), at least 1. */
const left = (from, deadlineMs) => Math.max(1, from + deadlineMs - Date.now());

/**
 * A row's fact, just read true, counted from `from` (unix ms): the time since, which must be within deadlineMs. A row may start
 * after its deadline has passed (the rows before it took the time), and left() still gives its read a moment: a fact first
 * read true past the deadline was not seen within it, and the row fails saying so rather than claim it.
 */
function inTime(from, deadlineMs, what) {
  const ms = since(from);
  if (ms > deadlineMs) throw new Error(`${what} was first read ${ms} ms from its start, past ${deadlineMs}: not seen within the deadline`);
  return ms;
}

/**
 * PlayMap follows Patterns, paired by proof (row S4.5, and S1c.2 on one laptop): its link to Patterns at `patternsHost` is
 * live and paired; a clip on Patterns' air reaches PlayMap's link by its tag; Patterns' blackout reaches PlayMap's air
 * (air.blackout and air.patternsBlackout) and its end leaves it; each within ms of the step that caused it.
 */
async function playmapFollowsPatterns(pm, pat, patternsHost, ms) {
  const facts = {};
  let t = Date.now();
  const linked = await until(async () => {
    const l = (await pm.state()).links.patterns;
    if (l.state !== 'live' || l.paired !== true) throw new Error(`PlayMap's link to Patterns is ${l.state}, paired ${l.paired}: ${l.detail}`);
    if (l.host !== patternsHost) throw new Error(`PlayMap's link to Patterns is to ${l.host}, not ${patternsHost}`);
    return l;
  }, ms, "PlayMap's link to Patterns live and paired");
  facts.linkedMs = since(t);
  facts.link = { state: linked.state, host: linked.host, paired: linked.paired };

  // A clip on Patterns' air: Patterns' own STATE says it plays, and PlayMap's link names it by Patterns' tag with the time
  // it has left, within the clip's length.
  const clip = await pat.clip('vt.mp4', 120);
  t = Date.now();
  const named = await until(async () => {
    const v = (await pat.state()).video;
    if (!v || v.file !== 'vt.mp4' || v.playing !== true) throw new Error(`Patterns' STATE video is ${JSON.stringify(v && { file: v.file, playing: v.playing })}`);
    const label = v.tag || v.file;
    const l = (await pm.state()).links.patterns;
    const m = new RegExp(`^${label.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')} (\\d+):(\\d\\d)(?:\\.\\d+)?$`).exec(l.clip || '');
    if (!m) throw new Error(`PlayMap's link says "${l.clip}", not Patterns' ${label} and its time left`);
    const leftS = Number(m[1]) * 60 + Number(m[2]);
    if (leftS > 120) throw new Error(`PlayMap's link says ${leftS} s left of a 120 s clip`);
    return { clip: l.clip, tag: v.tag, file: v.file };
  }, ms, "PlayMap's link naming Patterns' clip");
  facts.clipMs = since(t);
  facts.clip = { ...named, lengthMs: clip.lengthMs };

  // Patterns' blackout, on and off, reaches PlayMap's air; PlayMap is not blacked out before.
  const before = (await pm.state()).air;
  if (before.blackout || before.patternsBlackout || !before.followPatternsBlackout) {
    throw new Error(`PlayMap's air before Patterns' blackout: ${JSON.stringify({ blackout: before.blackout, patternsBlackout: before.patternsBlackout, follow: before.followPatternsBlackout })}`);
  }
  const on = await pat.say('BLACKOUT ON');
  if (on !== 'OK') throw new Error(`Patterns answered BLACKOUT ON with ${JSON.stringify(on)}`);
  t = Date.now();
  await until(async () => {
    const a = (await pm.state()).air;
    return a.blackout === true && a.patternsBlackout === true;
  }, ms, "PlayMap's air blacked out by Patterns");
  facts.blackoutOnMs = since(t);
  const off = await pat.say('BLACKOUT OFF');
  if (off !== 'OK') throw new Error(`Patterns answered BLACKOUT OFF with ${JSON.stringify(off)}`);
  t = Date.now();
  await until(async () => {
    const a = (await pm.state()).air;
    return a.blackout === false && a.patternsBlackout === false;
  }, ms, "PlayMap's air back from Patterns' blackout");
  facts.blackoutOffMs = since(t);
  return facts;
}

/**
 * Unknown words are refused, never defaulted (row S7.3's first three): Patterns' wire and PlayMap's answer ERR naming the
 * word; the rig's command route answers 400 with ok:false and words naming it, to the operator's own PIN (so it is the
 * word that is refused, not the request).
 */
async function unknownWordsRefused(pat, pm, sw) {
  const facts = {};
  const pa = await pat.say('FROBNICATE');
  if (!/^ERR /.test(pa) || !/frobnicate/i.test(pa)) throw new Error(`Patterns answered FROBNICATE with ${JSON.stringify(pa)}`);
  facts.patterns = pa;
  const pma = await pm.say('FROBNICATE');
  if (!/^ERR /.test(pma) || !/frobnicate/i.test(pma)) throw new Error(`PlayMap answered FROBNICATE with ${JSON.stringify(pma)}`);
  facts.playmap = pma;
  const url = `http://${sw.address}/api/frobnicate`;
  const res = await request('POST', url, { headers: { 'X-Stagewatch-Pin': sw.pin, 'X-Request-Id': 'interop-s7-3' } });
  if (res.status !== 400 || !res.json || res.json.ok !== false || !/frobnicate/i.test(res.json.error || '')) {
    throw new Error(`the rig answered POST /api/frobnicate with ${res.status} ${res.text.slice(0, 160)}`);
  }
  facts.stagewatch = `${res.status} ${res.json.error}`;
  return facts;
}

/**
 * No secret anywhere (row S7.1). Before the apps stop, the driver reads each one's published state once more and keeps what
 * it read: the rig's context, operator frame, report and its CSV (with the PIN, as the operator's own pages read them),
 * Patterns' and PlayMap's CONTEXT over their wires (kept with every line those wires heard), and AGMessage's context,
 * health and admin settings (its admin helper's output, the settings' context token said by its place). Then the apps stop (in the reverse of their start, each as it is asked to), the files
 * each keeps a secret in by design are removed (named in the matrix), and every file the run kept is swept for every
 * secret in the register, with the matrix as written so far and builds.json. A control keeps the sweep honest: swept, the
 * register's own folder shows every secret held there. Resolves with what was swept; a finding fails the row, naming the
 * file and the secret's name.
 */
async function noSecretAnywhere({ run, matrix, apps }) {
  const sw = apps.stagewatch;
  const pin = { 'X-Stagewatch-Pin': sw.pin };
  const captured = [];
  for (const [name, route] of [['stagewatch.context.json', '/api/context'], ['stagewatch.state.json', '/api/state'],
    ['stagewatch.report.html', '/report'], ['stagewatch.report.csv', '/api/report.csv']]) {
    const res = await get(`http://${sw.address}${route}`, 5000, pin);
    if (res.status !== 200) throw new Error(`the rig answered GET ${route} with ${res.status}`);
    captured.push(run.rel(run.capture(name, res.text)));
  }
  for (const [name, app] of [['patterns', apps.patterns], ['playmap', apps.playmap]]) {
    const said = await app.say('CONTEXT');
    if (!/^OK [{]/.test(said)) throw new Error(`${name} answered CONTEXT with ${JSON.stringify(said.slice(0, 120))}`);
  }
  await apps.agmessage.context();
  await apps.agmessage.hostHealth();
  await apps.agmessage.settings();

  const removed = [];
  const exits = {};
  let keyInClear = null;   // where AGMessage's stopped server left its node key in clear, before the files it may be in are removed
  for (const [name, app] of Object.entries(apps).reverse()) {
    exits[name] = await app.stop();
    if (app === apps.agmessage) keyInClear = app.keyInClear();
    removed.push(...run.removeSecretFiles(app.secretFiles()));
  }
  const secretsDir = run.secrets.dir;
  const control = sweep(run.secrets, { roots: [secretsDir] });
  const held = fs.readdirSync(secretsDir).filter((f) => run.secrets.byName.has(f));
  const seen = new Set(control.found.flatMap((f) => f.names));
  const unseen = held.filter((n) => !seen.has(n));
  if (held.length === 0 || unseen.length) throw new Error(`the sweep's control: the register's own folder did not show ${unseen.join(', ') || 'any secret'}`);

  const result = sweep(run.secrets, {
    roots: [run.dir, path.join(run.out, '..', 'builds.json')],
    skip: [secretsDir],
    texts: { 'matrix (as written so far)': JSON.stringify(matrix.doc) },
  });
  if (result.found.length) {
    throw new Error(`a secret where none may be: ${result.found.map((f) => `${f.where.startsWith('/') ? run.rel(f.where) : f.where} holds ${f.names.join(', ')}`).join('; ')}`);
  }
  return { swept: { files: result.files, bytes: result.bytes }, secrets: run.secrets.names(), captured, removed, exits, agmessageKeyInClear: keyInClear };
}

module.exports = {
  ownLight,
  patternsHears, playmapHears, agmessageHears, rigHears, oneIdOnePeer, playmapUnmarked, playmapMarksConflict, rigShowsContext, agmessageKeyed,
  playmapFollowsPatterns, unknownWordsRefused, noSecretAnywhere,
  stagewatchLinks, allLive, stillHeld, readLockout, lockoutAfter, nobodyCounted, namesAddress, since, left, inTime, HELLO_ONLY,
};
