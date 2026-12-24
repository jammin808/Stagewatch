# What's next — punch list before first release

The repo has the full architecture in place. To get a shippable build you need to do these things, in order. None require new design decisions; all are mechanical.

## P0 — required to build

- [x] **.NET 10 SDK** on the build machine (moved from .NET 8, which leaves support on 10 Nov 2026).
- [ ] `dotnet restore && dotnet build -c Release`
- [ ] **Open `Timer.sln` in Visual Studio 2022** with the "Office/SharePoint development" workload to compile `Timer.PowerPoint`. Sign the manifest the first time.
- [ ] Add a real `stagewatch.ico` at `src/Timer.App/Resources/stagewatch.ico`. WPF will refuse to load if missing.

## P0 — required to ship a real release

- [x] **Replace the build pepper** (done 2026-10-08).
- [x] **Real license signatures**: ECDSA P-256, private key in `%USERPROFILE%\.stagewatch\` (done 2026-10-08). **Back the key up offline.**
- [x] **New owner master serial**, signed; the public dev serial no longer works (done 2026-10-08).
- [ ] **Apply a commercial protector** (Themida, .NET Reactor, Eazfuscator, ConfuserEx successor) to the published `Stagewatch.exe`. The source-level licensing layer is **not** the protection; the protector is.
- [ ] **Code-sign** the exe and the installer with an EV cert.

## Selling (Production tier, added 2.1 — 2026-10-09)

- [x] Tiers and prices in code (`Pricing`): Standard £9, Pro £29, Production £79 (launch £59), event pass £15 / 30 days, updates £20/year; Help → License → Plans.
- [x] KeyGen: `license production <main>,<backup>`, `--updates`, `event-pass`.
- [ ] Decide when the early-adopter (lifetime updates) window closes; from then on issue Production with `--updates 1`.
- [ ] A shop / payment page (e.g. Lemon Squeezy or Paddle as merchant of record for UK VAT) that collects the hardware ID(s) with the order.
- [ ] A sales log: licence id, buyer, tier, discount (charity / church / education 30%, rental 5-pack 20%), event-pass credit, update end date.

## P1 — feature completeness

- [x] Run-of-show scheduler UI (Pro): running order panel, Next/Prev, auto-advance, ahead/behind, CSV/paste import. See REMOTE.md.
- [ ] Multi-output: open multiple `OutputWindow`s on different monitors, each with independent element flags. Engine and view-model already support this; need a small UI for it.
- [x] NDI: native runtime binding, verified end-to-end with an NDI receiver; missing runtime → clear install message.
- [ ] PowerPoint add-in: needs Visual Studio with the Office workload to build (VSTO). Not in the installer until then.

## Show safety (done 2026-10-08)

- [x] Licence hardware ID no longer includes network adapters (docking / venue Ethernet / VPN can't break it).
- [x] Keeps Windows and the displays awake while a show is live.
- [x] Crash / power-cut recovery: the live show is saved every 2 s and offered back on the next start.
- [x] Close guard while a show is live; single instance (a second launch brings the first to the front).
- [x] Sound alerts: choose the output device (not the PA), Test button, off by default on new installs.

## P1 — next

- [x] Show files: Open show / Save show (Ctrl+O / Ctrl+S), `.stagewatch` double-click opens, handed to a running copy.
- [x] 12-hour clock option (display + "2:30 pm" / "7pm" input everywhere).
- [x] Per-user install (no admin rights) or all users; 64-bit install mode. Tested: install, open by file, uninstall.
- [x] Settings → About → Copy diagnostics (never includes PIN or serial); crash log covers all threads.
- [ ] Code-sign the installer and exe (waiting on certificate).
- [ ] Online check-in for Pro: nightly POST to your license server with HWID + nonce; server can revoke.
- [ ] Auto-update channel: check a versioned `update.json` on your CDN once a day.

## 2.0 — shipped (2026-10-09)

- [x] Cue ladders, cue label + frame, colour-blind palette, calm / progress-only speaker clock, honest clock, stable layout, briefing preview, message placeholders, per-cue audio devices and spoken cues.
- [x] Acknowledged cues, department STANDBY/GO pages, green-room calls, pocket buzz (phone PWA), escalation.
- [x] Schedule recovery: kinds, fixed starts, buffers, minimum durations, curfews, delays, catch up, trims; time zones and dated (multi-day) times.
- [x] Overrun forecaster (Monte Carlo, learns from history), rule-based assistant + optional Claude, MCP endpoint.
- [x] PowerPoint slide awareness over COM (no add-in), rehearsal capture and ghost run, speech-to-script pacing (offline).
- [x] Showcaller/Producer page, moderator / backstage / department / interpreter / haptic / audience / rooms pages, Q&A with QR.
- [x] Multi-room beacon + dashboard, Art-Net / sACN / Hue cue lights, LTC out, SNTP clock check, outbound triggers.
- [x] Event journal + planned-vs-actual report (HTML / CSV).
- [x] Companion module 2.0: Showcaller page, layered timer ring, template department keys, value feedbacks, actions with results, action recording, HTTP pages.
- [x] `tools/release.ps1`: version bump + test + publish + module package + installer in one command.

## Next (not in 2.0)

- [ ] Smart-glasses output (Meta Ray-Ban Display / Even Realities) — waiting for a confirmed third-party SDK.
- [ ] Native watch app (the phone PWA covers Android vibration; iOS only flashes).
- [ ] LTC *input* (chase external timecode); USB busylight output.
- [ ] Custom cue-ladder editor in the UI (custom ladders can be added to settings.json today).
- [ ] Whisper engine behind `ISpeechTranscriber` for better recognition than Windows' dictation.
- [ ] Interview UK production companies before pricing a "Production" tier (multi-room, LTC/DMX, reports).

## P2 — polish

- [ ] Replace the placeholder `stagewatch.ico` with branded artwork.
- [ ] Add a small in-app changelog screen.
- [ ] Localise UI (Pro market is mostly English-speaking but corporate AV in DE/FR/ES is nontrivial).
- [ ] Telemetry (opt-in only): how often each preset is used, average session length — to inform what to add next.

## Owner quick path for testing

```pwsh
dotnet build Timer.slnf -c Debug
$env:STAGEWATCH_MASTER = (Get-Content "$env:USERPROFILE\.stagewatch\master-serial.txt" | Where-Object { $_ -like 'SWM2.*' })
dotnet run --project src/Timer.App -c Debug
```

## Windows (2.17) — what this round did not do

- **Not seen on Windows yet.** The Screens window's Windows tab and its right-click menu compile on Linux and have a
  smoke mode (`screens-windows`), but nobody has looked at them in the running app; the Windows job's screenshot is the
  first look. The browser side ran in headless Chromium only: a real TV browser, an OBS or vMix browser input and a
  signage player are untested.
- **No window feedbacks in Companion.** *Since then (2.22, SW22.5 and SW22.7):* the operator frame ends with a compact
  `windows` block, and the module lights keys from it (*Windows: A window is…*, *Windows: Holding page is up*,
  `windows_open`, `windows_attention`; docs/COMPANION.md).
- **No QR for a window's address.** Copy address is the way today; a QR on the Windows tab would suit phones and tablets.
- **Window content is a page path.** A saved setup is resolved when the command runs (editing the setup later doesn't
  move the window). Patterns and PlayMap could take a window address as a browser source; nothing there does yet.
  *Since then (2.22):* a window is granted to one show app's key-verified link, which alone hears its address (Patterns, from
  its Round 96, holds it and shows it from its air) or is told to draw it (PlayMap's `window-draw`, which PlayMap does not draw
  yet). A window still shows only its own Stagewatch's pages: a peer's page in a window (G46) is declined for now.
- **The fail-safe has no timer of its own on the server.** A window's link loss is seen by the window (6 s); Stagewatch
  shows the lost link in the context once the socket closes.

## Show apps on /ws (2.18) — upgrade notes, the release, and what this round did not do

### Upgrade notes

- **A node key two apps share.** 2.18 lets one node key speak for one app (one node id). No binding was saved before,
  so after the upgrade the first app to use a shared key keeps it. The second keeps following the timer, but its
  context, proposals and collects are refused (403, "this key speaks for patterns 9f8e7d6c — make a key for playmap
  5e6f7a8b"), and on a node link its verdict says the same. Its row in Producer → Show network says why and offers
  **Make a key for <app>**: one press makes a node key that speaks for it and shows the secret once ("Paste it into
  <app> in place of the shared key."). If the wrong app took the key first, **Let a key speak for this node…** on the
  right one's row (or Settings → Remote → API keys → **Let it speak for…**) moves it. One key never speaks for two apps;
  every binding is saved with its key and journalled.
- **The PIN or a control key no longer speaks for an app that has a key of its own** ("patterns 9f8e7d6c speaks with
  its own key"). An app posting with the PIN keeps working while no key speaks for its id.
- **Old keys no longer lock a PC out.** Unknown and revoked keys, and requests with no PIN, aren't counted toward the
  lockout any more; wrong PINs, viewing codes and window addresses still are. The lockout now reads "too many wrong PINs
  — wait a minute". *Since 2.19:* wrong viewing codes, window addresses and crew links are counted apart from wrong PINs,
  each locking a device out of its own kind (REMOTE.md, 2.19). *Since the lockout fix merged with 2.21's work:* a valid
  key's request no longer resets the wrong-PIN count. Until now every keyed poll from an app on the same address did, so
  five wrong PINs in a minute rarely added up on a PC that runs a keyed app; now they do. Five wrong PINs from a browser
  on the show PC (a mistyped or stale PIN) hold that PC's keyed apps off Stagewatch for the rest of the minute, Patterns,
  PlayMap and AGMessage among them when all four run on one laptop, and an app refused that way may hold its key back
  longer by its own link's rules. Only the right PIN or the minute's end clears the count (REMOTE.md, 2.10's API keys
  and 2.19's wrong passes).
- **Show apps that don't name their node yet.** Patterns, PlayMap and AGMessage still dial `/ws?cid=…` until each moves
  to its node link (NODES.md). With a node key in the header they already leave Screens and hear no screen command; with
  a control key, the PIN, a read key or no key they are still browser screens to Stagewatch, so `screen … all` reaches
  them.
- **Patterns desks.** A Patterns older than Show Bus 1.1 on another PC is no longer followed (amber: update Patterns),
  and a wrong token on this PC is red: the token never crosses the network.
- **Wire answers that changed:** a context refused for its binding is 403 (was 400), so is a proposal (was 400); a
  collect for something that isn't a node id is 400 (was 403); `POST /api/context` is 405; a body that repeats a key is
  400. REMOTE.md's 2.18 section has them all.

### The release (the maintainer's, on the PC)

```pwsh
pwsh tools\smoke.ps1                                           # the PC checks below
pwsh tools\release.ps1 -Version 2.18.0 -ModuleVersion 2.18.0   # app, module, installer and release date move together
```

2.17 goes first if it is released on its own (`pwsh tools\release.ps1 -Version 2.17.0 -ModuleVersion 2.17.0` on its last
commit, "Papers: windows on the wire and for operators…"); otherwise 2.18 carries it, and 2.17's sections stay as
written. Versions are never edited by hand. `-NoBump` only rebuilds a failed run: it keeps the old release date.

**The PC checks** (`pwsh tools\smoke.ps1`): nothing of the desk's 2.18 work has been seen in the running app yet. The
`panels` mode checks Producer → Show network and saves `producer-show-network` (a key-verified row ✓, a key shared by a
second install ○ with **Make a key for Patterns**, a node key that names no id ○, the headline's "2 unverified on
/ws", the right-click's four items); the `settings` mode checks Remote → API keys and saves `settings-remote-keys`
("speaks for patterns 9f8e7d6c", the buttons in step with the right-click menu, **Let it speak for…**). The Screens
window's line naming the show apps and a claim's "○ claims to be …" row are not in the smoke (its shot has nothing
connected): look at them in the running app with a show app linked.

### What this round did not do

- **Not seen on Windows yet.** The Show network's marks, link lines and right-click, and Settings' key lines and **Let
  it speak for…**, compile on Linux and have UiSmoke checks; the Screens window's show-app line and claim rows compile
  and have none. Nobody has looked at any of them in the running app.
- **The peers don't dial as nodes yet.** The node link is Stagewatch's side only; Patterns, PlayMap and AGMessage adopt
  it in their own rounds (and only then hear their verdict). Until then an app without a node key is a browser screen
  to Stagewatch.
- **A stuck show still has a confident context.** `/api/context`, MCP's `get_context` and the Eye are built on the show
  thread, so while it is stuck they keep its last light, though `/ws` already sends the stuck beat. The fix is a stuck
  overlay on the context (or the context built off the show thread), with a `stall.e2e.cjs` case for it.
- **A valid key still clears its address's wrong-PIN count.** A key holder can send four wrong PINs, one keyed request,
  and repeat. Counting per address and key closes it. *Since then (the default branch's lockout fix, merged with 2.21's
  work):* a valid key clears nothing. Only the right PIN, or the minute running out, resets the wrong-PIN count, so the
  guessing is closed without a count per key; five wrong PINs from a browser hold a keyed app on the same machine off
  for the minute too (REMOTE.md, 2.10's API keys and 2.19's wrong passes). The suite holds Stagewatch's side (a locked
  address refuses a valid key in the lockout's words). No interop row reads the other side yet: the lane's laptop sends
  one wrong PIN and clears it with the right one, and no row sends five from the laptop's address and reads each real
  app's keyed link refused in those words, held, and back by itself after the minute. It is a row for a later lane
  unit, run last in its topology, since nothing but the right PIN or the minute clears the count.
- **MCP reads JSON-RPC leniently.** A repeated key, or a method that isn't a string, drops the connection with no answer;
  the strict parse the node routes use is the fix.
- **A node key may still put any message on the stage.** It runs only `message` and `clearmessage`, but with any
  urgency and flash, so a show app's key can flash the speaker's screen. What a show app may say there is left to the
  stage-message work in 2.20 (message signals and acknowledgements on the rig). *Since then (SW20.10):* the rig keeps a
  message's acknowledgement as the app does, on the app's own signal board: the receipt's `refs.messageId`, the frame's
  `messageId`, `messageAck` and `messageAckBy` and its `signals`, `ack`, a newer message cancelling the old signal and
  `clearmessage` clearing it. The journal keeps the signal, the answer and an escalation; a cancel or a clear writes no
  row, in the app as on the rig. `tests/e2e/message.e2e.cjs` pins the bytes a show app sends and reads (the bytes
  Patterns' fake Stagewatch is to copy), and `docs/NODES.md` §4 says them for show apps. A message signal completes on
  its first answer, so a forwarded `ack … seen` reads `done`, never `seen`: Patterns' design for its Round 93 expects
  `seen`, and is to read `seen` or `done` as the speaker's answer. Who answered keeps the device's address whole: a long
  or made-up name is cut, never the address. An ACK that would change nothing is refused: with a 403 at the door once
  the cue has left the frame's `signals` (cancelled, or 30 s after its answer), and with a 409 receipt (Companion
  `ERROR @id`) while it is listed but already answered. The rig's half runs here; the app's half (before, its receipt
  said applied with no effect) is compiled here and not run, and its walk is the maintainer's (`pwsh tools\smoke.ps1`,
  whose review step ACKs twice and reads the refusal). Still open: what a show app may say there (its urgency and
  flash); a message the app puts up without its signal (a licence with no crew cues) is answered `applied` with no
  `refs.messageId`, which the papers now say means no answer follows, where the doctrine would refuse it or say so in
  the receipt; with crew links required, a show app's forwarded ACK is refused at the door (403, "This screen can't
  confirm cues for speaker…"), and the crew-key policy that would let it through is declined for now (the owner's call).
  The rig's escalation after 20 s is journalled, but no test waits for it; SignalBoard's own checks cover the rule.
- **The rig isn't the interop lane's yet.** Each run makes a new node id, it prints its PIN and the node keys it made
  in its ready line, it has no line to read the lockout and doesn't stop when its input closes. *Since then (2.19's lane
  track):* `--node-id`, `--journal` with `/report`, `--pin-file`, `--secrets-out`, `--exit-on-eof` and the `auth` and
  `exit` control lines (`docs/BUILD.md`, `tests/e2e/rig-faults.e2e.cjs`), and since SW19.13m the `nodes` line, the rig's own
  record of each node link and what speaks for it (`tests/e2e/nodes.e2e.cjs`). The lane that drives it against the real
  apps has its ground and its first cross-app rows since then too (`tools/test.sh interop`, below).
- **A resumed show's earlier journal rows can go missing on Windows.** The app starts the journal's writer before it
  reads the file back (`OpenJournal`); the writer's handle shares reading only, so on Windows the read can fail and the
  report and the context's recent lines lose the rows from before the restart. The rig reads first since 2.19's lane
  track; the app's fix is the same three lines (read the file, then make the journal, then seed it).
- **A stuck show answers `/report` with "no report".** The show thread builds the report, and when it doesn't answer
  within a receipt's wait, `/report` and `/api/report.csv` say 404 "no report", in the app and the rig alike. Telling a
  stuck show apart (503 with words) is the app's and the rig's change together, beside the stuck overlay on the context.
- **Settings' key list doesn't refresh while it is open.** A binding made in the background shows after the next key
  action, or when Settings is opened again.
- **What the Patterns link set aside isn't shown.** Lines a desk sent before pairing are counted, not published; the
  playout links' link record (2.20) is where that count goes.
- **No Show Bus text.** `docs/SHOWBUS.md` doesn't describe node links, the verdict or one key per node yet; those words
  go into Show Bus 1.3 (2.19). Until then REMOTE.md's 2.18 section is the reference, and `tests/e2e/nodes.e2e.cjs` and
  `stall.e2e.cjs` pin the bytes against the rig (`tools/test.sh e2e`; `SW_RIG_ARGS="--node-keys 2" tools/test.sh rig`
  runs a rig with node keys by hand). The interop rows that replay them against the real apps come with the interop
  lane. *Since then:* Show Bus 1.3 §7 and §7.1 have the words, and the lane's row S6.2a replays the stall against
  PlayMap's real link (below); the node-link rows wait for the rig's keys in the lane. *Since then (SW19.13):* the rig makes
  keys in the lane, and Patterns and PlayMap dial it as nodes with their own, over TLS; S2.1, S2.3 and S2.7 hold one key per
  node against the real apps (below), and S2.1 reads PlayMap's paired verdict at its pin. The verdict's own row (a key the
  rig refuses, held red) and S1.6's leg for PlayMap's Show Bus 1.3 reader are SW19.13m's, which waits on Mapper's PM-4 being
  pushed (rule R3). *Since then (SW19.13m):* PlayMap's pin holds PM-4 and PM-5; S2.1b reads the rig's verdict on PlayMap's node
  link both ways, from PlayMap's link and the rig's own record of it (the rig's `nodes` line), and S1.6 PlayMap's 1.3 reader
  (below).
- **The agent brief's doctrine line** still says keys lock a device out; it is the maintainer's to change (keys no
  longer count, wrong PINs, viewing codes and window addresses do). *Since then:* the brief says unknown and revoked keys
  never count; 2.19 splits the count in two, which its line does not say yet (2.19, below).

## Show Bus 1.3 (2.19) — upgrade notes, the release, and what this release did not do

2.19 carries Show Bus 1.3, final (`docs/SHOWBUS.md`). REMOTE.md's 2.19 section has every change on the wire, `NODES.md` is
Stagewatch's node page written from the code, and the contract's §8.1 says what 2.19 does not keep of 1.3 yet.

### Upgrade notes

- **The certificate is replaced once.** The first start of 2.19 replaces a certificate an older Stagewatch made (it spanned
  826 days; 1.3 and Apple devices allow 825). Presenter PCs and apps that pinned the old one say CERTIFICATE CHANGED once, and
  devices that trusted it warn: compare the first 8 hex with Settings → Remote and accept it on each. Upgrade off show day.
- **No hello while Remote is set to this PC.** A Stagewatch whose Remote keeps everything on this PC now says no hello at all
  (Show Bus §2): an app on this PC that found it by its hello links it by its typed address, `127.0.0.1` and the port (9924
  unless set otherwise), and a presenter PC on this PC types `127.0.0.1`. With other devices allowed, the hello names Companion
  and OSC only while they are bound to the network too, and no longer carries a stray `HttpPort` field, which no reader read.
- **A copied install shows itself.** Two Stagewatches with one id (a settings folder copied to a second PC) are amber on every
  other Stagewatch's Show network, naming both machines, and each says "another machine says it is this Stagewatch". No button
  gives an install a new id yet: close Stagewatch on one of the two, set `"nodeId"` to `""` in
  `%APPDATA%\Stagewatch\settings.json`, and start it; it makes a new id, and other apps hear it as a node they have not met.
- **Wrong passes count apart.** Five wrong viewing codes, window addresses or crew links in a minute lock that device out of
  view passes only; the PIN and keys still open its operator pages, and a right PIN or key no longer clears that count. The show
  PC is not exempt: a stale crew tab can turn away that PC's own window sources (vMix, OBS) for up to a minute. A crew link
  replaced by **New crew links** counts as a wrong one: reopen such pages from their new links.
- **The context's shape.** `/api/context` and MCP's `get_context` list panic, air and transport commands first, cut long fields
  with "…", and stay within §14's sizes; one that has to leave something out says what in a grey `context:trimmed` item. A
  reader that relied on the order of Stagewatch's commands sees a new one.

### The release (the maintainer's, on the PC)

```pwsh
pwsh tools\smoke.ps1                                           # the PC checks below
pwsh tools\release.ps1 -Version 2.19.0 -ModuleVersion 2.19.0   # app, module, installer and release date move together
```

One release per train (the owner's answer for 2.18 and 2.19): 2.18 is released first, on its own last commit, as its section
above says (and 2.17 before it, if it is released on its own); 2.19 is released from the commit that carries this section. The
Companion module has no change of its own in 2.19; it takes 2.19.0 with the app. The lane track's commits (the rig's options,
later the interop lane) need no release of their own. Versions are never edited by hand.

**The PC checks** (`pwsh tools\smoke.ps1`): no smoke check was added for 2.19's desk work, and none of it has been seen in the
running app. The smoke's shots are the first look, with nothing in them asserted: `panels` (Producer → Show network's hello line
and the counts line under it), `settings` (Settings → Remote, where the certificate's lines are, its fingerprint in groups of
four, when the smoke's Stagewatch has one) and `slides-agent` (the agent's target rows). An amber hello, a conflict row and the status line's certificate words need a
running app on a network: two copies of one install for the conflict, an old certificate for the replacement.

### What this release did not do

- **Not seen on Windows yet.** The Show network's hello line and its amber, the conflict rows and the counts line, the
  certificate's lines in Settings and on the status line, and the presenter PC window's words compile on Linux; nobody has looked
  at them in the running app.
- **Nothing speaks PeerLink yet.** Stagewatch's PeerLink core, the vectors and the scripted peer run in the suite only: `/ws` node
  links still prove a bearer key or the operator's credential, the Patterns link still pairs by `NONCE` and `AUTH-PROOF`, the
  hello carries no cap `peerlink`, and PeerLink's wrong proofs (13.5.6) count nowhere. The playout links and `/ws` take LINK in
  later releases (Show Bus §8.1). *Since then (SW20.4a, SW20.4b):* the Patterns link runs on the PeerLink core as a level-0
  connector (it still offers no LINK, SW23.1): request ids with the process's `inst`, 32 commands in flight, 13.12.3's outcomes,
  matched pongs, the jittered redial; each connection writes on a lane of its own, so the show thread and the link's checks never
  wait on the socket, and a command still on the lane when the link drops, or after 30 s, is not sent and never written; a refused
  proof's hold is kept with its end in `playout-links.json` beside the settings, for the token it held — the link holds it at once
  and a lane of the file's own writes it, off the show thread — so a restart keeps it (for a minute at most) and a token changed
  in Settings ends it (an older Stagewatch ignores the file); and the show log has a row when a command's outcome first settles,
  filed against the item it was asked for, one more when an unconfirmed one is answered after all, and one per change of the
  link's state with the desk's address, repeats — a redial going round, a flapping link — folded into a summary row a minute.
  `PatternsLink` is gone. SW20.4b closes nothing of G48: its Stagewatch half — the link's record in the Eye, the AI's context and
  the copilot's facts; the refusals by a clip's role and key, pausable and stoppable; the kind profiles (patterns, playmap) and
  the local refusals they carry (a sync follower); and the asks after pairing (`WHOAMI`, and `CONTEXT` at once) — is SW20.5's, and
  `INDEX` and `CUE LIST`, which give running-order cues their ids, SW20.7's. Left: *Link again now* (13.16.6), which would end a
  hold before its minute, is on no surface yet — the desk's buttons and menus are SW20.11's; the link's record, not yet its own
  light and words, reaches the Show network, the context's `link:patterns`, the AI's facts and Companion with SW20.5; the desk's
  new status and log words, and its close that runs its queue up to the links' last rows, compile here and are not walked on
  Windows (`pwsh tools\smoke.ps1`). *Since then (SW20.5):* that link is one of up to 8 playout links (Settings → Integrations), each to a
  Patterns desk or a PlayMap node, its kind heard from its STATE (or set; a peer that answers as another kind is amber and sent
  nothing), each running on its own as SW20.4 left the Patterns link, asked for its STATE and its `CONTEXT` at once once paired,
  and a PlayMap node for its `WHOAMI` (one that lets this PC only read is amber, with what its desk can do). `playout` and
  `patterns` lines run through one executor, `PlayoutDirector`, in the desk and the rig alike. It refuses from the peer's own
  facts, nothing sent — G48's Stagewatch half: Patterns' pause or stop of a playlist item or a stinger's clip, in Patterns' words,
  until its `video.pausable` / `video.stoppable` say otherwise; `VIDEO … ON <key>` only to a desk whose context lists that form;
  a PlayMap CUE only to a playlist seen idle or ended in a STATE at most 3 s old; never a sync follower's playlist; go and cue
  only once the kind is heard — and hands the rest to the link with a ticket that completes in the peer's own words (G07): the
  receipt is its first answer within the 3 s, and one that says accepted (or none by then) has one follow-up within 30 s of the
  send — the peer's final answer, never a later accepted, else Stagewatch's own "unconfirmed — … it may have run" — `"final":true`
  on a WebSocket and `OK @id final …` on Companion, with `refs.peerRequest`. An approved proposal (an AI's or a peer's playout
  line) settles on that final receipt: `done` only when the peer applied it, `failed` otherwise — an unconfirmed one with words that
  say it may have run, since §11 has no state between done and failed. The effect is looked for in a STATE read after the command
  went (after the peer's answer, when the STATE as it went already showed it) for the lead and 3 s more, one show-log row either way, at most 32 at once a link (`playout.seen.max`). The record's light
  reaches every reader: the context's `link:<name>` (amber at level 0, its flags in words) and `clock:<name>`, the Show network
  (each link's pulled context, a PlayMap node's only for the id its STATE gives), the AI's `playout_links`, the frame's `playout`
  row (`link`, `node`) and the config's `playoutLinks`; a peer that answers as another kind than set feeds none of them but its
  light; a clip's end moves the running order at most once an item, and an ended clip seen again after the link was stale is not a
  second end. The
  rig takes `--playout` (`tests/e2e/playout.e2e.cjs`, against fake PlayMap and Patterns peers). Not done: Patterns' `pausable`,
  `stoppable` and `ON <key>` land in its Round 94 (P93.2, P93.3), so today every pause or stop of a real Patterns playlist item is
  refused here and no real desk is sent `ON <key>` (*since then (SW20.13):* S4.1 pauses a real Patterns clip on its air through a
  playout link, at the lane's Patterns pin, round 91's 5a8ad8f then (below, "The VT rows"); since SW22.4p the pin is Patterns'
  pushed head d707925, where the same row reads `pausable` true; no lane row yet pauses a real playlist item or
  sends `ON <key>`); `together` is refused with words, and no help line or context row offers it
  (the timed GO, with `INDEX` and `CUE LIST`, is SW20.7's); a link set to `wss` was not started (SW20.6 starts it, below); an AI's playout line is still a desk proposal, not re-targeted to
  the peer's own approvals (that needs `proposal.collect.ms`, SW21.2); the module's playout actions are SW20.12's, and it sends
  its Patterns lines with no id, so it reads no receipt; neither Patterns nor PlayMap sends a follow-up today, so a real peer's
  accepted answer gets its `final` only if that peer answers the id again (the e2e fakes do). Show Bus §8.1's frozen row still
  says Stagewatch's receipts carry no `final`: true of every receipt but a playout line's, and the contract stays as it is. A
  context a level-0 link pulled still counts as `verified` `key` for its id, and for a proposal's risk, while no key speaks for
  that id — the 2.19 rule for link patterns, kept for every link by choice (§11 counts a table read over the desk's own link) and
  bounded as above; the peer proves nothing at level 0, so it rests on the typed address until a LINK verdict replaces it. The
  desk's side — its status and show-log words for several links, the *Last 10 s* button on the link feeding the VT, the clip's
  end moving the running order — compiles here and is not walked on Windows (`pwsh tools\smoke.ps1`). *Since then (SW20.6):* a
  playout link reaches a PlayMap node over TLS — `playmap.lines.v1` on the `https` door its hello names, a line a message — when
  its transport is `auto` (or always, when `wss`; never, when `tcp`). The hello is the node's by id, else a PlayMap node heard at
  the link's host (its address, its own name, or an address the host name resolves to), never one older than 6 s; one under §2's
  conflict mark holds the link (13.4.4). Its certificate is judged by fingerprint alone and, at level 0, pinned `first` for the
  node id its STATE gives (Show Bus 13.8.2); a person trusts it by one press beside its short form — on the Show network row of its
  node (button and right-click) or the status line's right-click — the press bound to the certificate it showed. Any pin, `first`
  included, decides the transport (13.4.2: the pin alone decides): the link is never dialled plain again — it dials the door a fresh
  hello names, else the door kept beside the pin, else nothing, amber, and says so. A pin a person made refuses a changed
  certificate: CERTIFICATE CHANGED, red, no HTTP request, line or proof until a person compares the new one on the node's own
  screen and types at least 8 hex of it into an entry never filled in. A STATE naming another node than the one set is amber, sent
  nothing and pinned nothing. Pins are kept per node id once one is set, and with none set, per the address the link dials (a move
  to another address starts without one). `playout <link> trust <hex>` is a parser verb with its help line and High risk only so
  that OSC, Companion, HTTP, WebSocket and MCP refuse it in words, whoever sends it, as the desk's and the rig's executors do; it is
  never among the context's commands, never a plan's step, and refused when proposed to this desk. A `429` at the door holds the
  token as a lockout (its `Retry-After` when longer than the minute); PlayMap's `ERR … wrong token` (and `… — closed` then `4401`),
  or a `4401` alone, holds it as a wrong token, one proof; an upgrade without `playmap.lines.v1` is sent nothing; a paired plain
  link off this PC moves to TLS between commands once its node's hello names the door. Left: Settings has no box for a link's
  `transport` or `node` yet (SW20.11), so they come from the settings file, and nothing on the desk forgets a pin yet — a node that
  turned its TLS off for good is dialled at its kept door and never plain, until the settings file sets the link to another node
  (or, with none set, another address); no interop row dials PlayMap's TLS door yet
  (the suite plays the node in process, its ERR-then-4401 and `Retry-After` legs as PlayMap's code reads); the Show network row's
  note and button, the status line's entries and the typed entry compile here and are not walked on Windows (`pwsh
  tools\smoke.ps1`). The plan's "pinned per node id" is read with the contract: a level-0 link pins `first` on sight — which decides
  the transport, never the trust — and a person's pin only by their choice (13.8.2–3), so a pin by first sight never refuses a
  changed certificate. *Since then (SW20.7):* `together` is carried. A GO asked together goes at an instant the operator's lead
  (300 ms) ahead on this PC's clock: a PlayMap node gets `AT <unix ms>` on its own clock only when the link's clock is fit for it
  (Show Bus 13.11.4–6: a sample at most 10 s old, its error within what a round trip as long as the lead gives) and was measured
  over TLS or on a link to this PC; any other GO of the same start is held here and sent untimed half its round trip before the
  instant, or at the instant by this PC's clock alone when its clock was measured over plain TCP off this PC (Patterns' 9697 until
  its Round 97, which the rows say); a member up with no clock sample at all makes nothing together, said, and one whose link is
  down takes no timing from the others. One GO per PlayMap sync group, a follower's row saying whether its leader's GO was sent;
  a held GO goes only on the link and connection it was held for, and only while the licence allows. The receipt's effect, the
  show log and the status line say which — "sent with AT for 20:00:01.250 (± 3 ms)" as it goes, "scheduled for …" only once the
  node's own answer took it, "held here, to be sent at …", "not timed: … — sent at once" — and a timed GO whose node's STATE shows
  it started later than its AT by more than half the round trip and 20 ms has a "started late by" row. The running
  order's cues (a running-order item's `playout`, up to 4) run through `PlayoutDirector`'s planner in the desk and the rig
  (`--cue`): standby off by default and, when set, sent at the end of the turn that loaded the item unless it started in it (a
  PlayMap CUE only on an idle playlist); each cue GOes when its item first starts, a Patterns cue by `CUE GO` alone; a cue whose
  link is missing, off or not running, whose peer answers as another kind or node, or that names what its peer does not list, is
  amber advice before its item — first in the desk's advice, whether or not its assistant is on — and skipped with a row that
  reaches the status line too. `INDEX` (PlayMap) and `CUE LIST` (Patterns) are asked once the kind is heard and again when the
  STATE's revision moves, and a peer answering as another node than its link's feeds none of its list; what they list and the
  running order's cues reach the copilot's facts, and the context offers `[together]` on a PlayMap node's GO. Left: the desk's
  cue editor, its pickers from those lists, the running-order row's menus and Help (SW20.11, the maintainer's PC work); the
  module's playout actions (SW20.12); no real PlayMap or Patterns has run a cue yet (the VT interop rows, SW20.13, drive both
  through playout links but run no `--cue`: a cue against the real apps is a row still to come); "seen" and
  "started late" are read from the node's STATE, never from its outputs (PlayMap's round-3 observer); a Patterns desk's GO is
  never timed until its wire offers TLS; `INDEX` and `CUE LIST` answers longer than a line (256 KB) are not read, so such a
  peer's cues go unchecked and the peer's own refusal is the word; the link's record carries no `unfit` flag, so a clock not fit
  for a timed GO shows only in the rows of a GO that asked for one; and the believed clock sample is 13.11.3's smallest round trip
  among the last 8, one a ping each 2 s, so it can be older than `clock.fresh.ms` (10 s) while fresher ones are kept — a timed GO
  then falls back, said (held, or at once). Pinging every 1.25 s (inside `ping.min.ms`–`ping.max.ms`) would keep the window
  within 10 s; it is not done without a measure of how often a GO falls back on a real network (the design's "smallest round trip
  among those at most 10 s old" differs from 13.11.3, which is followed).
  None of the desk's side (the advice, the turn's end, the show-clock times in the rows) has been walked on Windows (`pwsh
  tools\smoke.ps1`).
  *Since then (SW20.12):* the Companion module drives the playout links: *Playout: the clip on air* (play, pause, stop, restart,
  its last seconds, seek), *Playout: GO* (a PlayMap playlist's item — its next with none named — or a Patterns cue; `together`)
  and *Playout: cue*, each with a link from the config's `playoutLinks` or typed (none named: the only link switched on, else for
  the clip on air the one feeding the VT). They exist where the config carries `playoutLinks` (2.20 on; an empty list keeps them,
  so a press with every link off is refused in Stagewatch's words) and the licence carries playout, and stay until a first
  `CONFIG` says otherwise. A link name the grammar would read as an action, `trust` or another integration's is refused in the
  module, never sent. Every playout line, and every *Patterns* action's, goes with a request id: Stagewatch's answer — the gate's
  refusal from a PC not in May drive playout, the peer's own words, the `final` follow-up, or "no answer" when the link dropped
  first — is one line in the connection's log and the `playout_answer` variable, never a done the module did not hear; at most 64
  wait for an answer, none past 40 s (an `accepted` whose words begin `unconfirmed` waits for nothing), and a drop never reports a
  final answer as owed. The frame's `playout.link` and `source` are `vt_link` and `vt_source`; the *Playout: The VT comes from…*
  feedback lights a key while a link (any, or vMix) feeds the VT, and the *Playout links* presets give each link, and a press with
  no link named, its transport keys — lit by what the press reaches, never by vMix's clip — and an answer key.
  `companion-module/test/playout-lines.tsv` holds the module's lines to the grammar from both ends (the module's tests press every
  action against it; the suite reads every line as the Companion server does). Left: Companion itself has not loaded these
  definitions here — the module's tests and `companion-module-check` ran, a deck has not (the maintainer's PC); the module reads
  no `INDEX` or `CUE LIST`, so GO and cue take ids or names typed, not picked (the desk's cue editor picks them); and a press's
  answer reaches the log and one variable, not a feedback of its own button.
  *Since then (SW20.11):* the desk sets all of it up. **Settings → Integrations → Playout links** lists every link with its status
  (Find, Add, Edit, Remove, Trust its certificate…, the buttons and the list's right-click enabled together): Find listens for
  Patterns desks and PlayMap nodes and adds the one picked with its kind, address, port and node id — one a link already reaches
  (its node, or its address and port) is that link's, selected and never added beside it; Add and Edit set every field — name,
  peer, address, port, token (proved, kept encrypted), node, transport, VT, next on end — each refused in words by the rules a
  settings file keeps, never mended (`PlayoutRules.EditLink`); a renamed link's running-order cues move with it, in every running
  order of the show (cues that already named the new name go with them, and are said), and a hold its peer's refusal started
  follows its token to the new name (`PlayoutKeptStore.For`); Remove says how many cues still name it (kept, and skipped with
  advice). Trust its certificate… offers only the certificate a row showed waiting, bound to it: one that comes to wait after the
  list was drawn is offered once it is drawn again, and one changed since is drawn again at the press, nothing trusted. The lead
  of a GO at one instant has its box (100–2000 ms). The 2.17 *Patterns video* box is gone: it was link `patterns`, which the list
  shows. **Settings → Remote → May drive playout** takes addresses one a line; Save refuses one it can't keep and says which,
  never widening it. **Settings → Triggers** has a **Secret** column — the kind, a password box checked and protected — and Save
  offers to move a `?pin=` out of an address only where the rule would then be sent. **Edit running order → Playout** edits up to
  4 cues an item, each picked from what its peer lists (or typed by id), with standby's words for its kind and together's. The
  running order's rows show ▶ and how many cues, and right-click *Cue playout now* and *GO playout now* run the planner by hand
  (the running order left where it is) on the item the row drew, found again at the press by its place and id — refused, nothing
  sent, when the running order changed under the menu (another made live from the wire, an undo). The VT chip's right-click (and
  *Last 10 s*'s) has the clip's Play, Pause, Stop, Restart, Last 10 s and Seek to… on the link feeding the VT when the menu opened
  — the lines a deck sends for that link, Last 10 s's `playout <link> end 10` among them — each greyed with the words its press
  would be refused in (the plan's own, the licence, the link down) or the peer's WHOAMI (`PlayoutMenus`). Help says it all, a
  Patterns standby moving the desk's own standby and a PlayMap one showing on air among it; the suite holds the seams
  (`PlayoutDeskTests`) and UiSmoke has checks for the list, the editor, the rows and the chip. Left: none of it has been walked on
  Windows — the WPF compiles here, its walk is the maintainer's (`pwsh tools\smoke.ps1`); nothing on the desk forgets a pin yet,
  nor offers *Link again now* (13.16.6); a trigger target's certificate is trusted from the status line, not from Settings; a cue
  in a show file not open keeps a renamed link's old name. *Cue playout now* and *GO playout now* are presses of the desk alone:
  they run no line, so Companion's recorder does not take them, they have no receipt, and no deck, wire, MCP client or copilot can
  run or propose them — a grammar form for an item's cues (its parser verb, help line, `Copilot.Classify` risk and context row) is
  a later unit's, named for 2.20's papers (SW20.14). Settings' list is drawn when it opens and after each change made in it: a
  certificate that comes to wait while it is open is offered on the status line and the node's Show network row, and in the list
  once it is drawn again.
- **Find still listens on Patterns' beacon.** Drop UDP 9700 from Find once Patterns' 9928 walk (its OPEN row L47) is filled:
  the release after that walk row is filled takes it. Find already reads a hello's `ports.wire` (else the top-level `wire` older
  senders give) and hears PlayMap's hello as well as Patterns', so a desk that names its wire only in `ports` is listed; Settings'
  *Playout links* Find asks for Patterns desks and PlayMap nodes only. `NodesDocTests` holds this row here while Find listens on 9700.
- **No button gives an install a new id** (the upgrade notes say how by hand). The desk's conflict words tell the operator to.
- **A conflict reaches the desk, the advice and the AI's facts, not the context or Companion.** By §6, an id two machines say has
  no `peers` row in Stagewatch's context, so other apps reading it and MCP's `get_context` do not list it, and the Companion
  module reads no peers at all.
- **Stagewatch dials no link by hello.** §2's "dial 127.0.0.1 first" for a peer heard on this machine is not done: its one link,
  to Patterns, is a typed address. *Since then (SW20.5):* each of its playout links, up to 8, Patterns desks and PlayMap nodes, is a typed address still.
- **As a reader of contexts, Stagewatch keeps 2.18's limits**: a context's first 64 items and 64 commands, a verb cut at 80
  characters, no links read, and an over-long post closed unanswered rather than refused with 413 (§8.1, with what ends each).
  *Since then (SW20.9):* a body over 64 KiB, a context's or any other's, is answered `413` with the length it declared, before
  any route, credential, lockout count, Require HTTPS redirect or `/ws` upgrade sees the request. A body of up to 1 MiB is read
  and dropped first, for at most 10 s, so its sender reads the answer, not a reset; one declared longer, or one still coming
  when the 10 s are up, is answered at once and closed, and its sender may see the reset. Nothing of it is kept or logged. A
  `Content-Length` that is not one decimal number is answered `400` the same way, never read as no body. Uploads and a deck's
  script keep their own caps, and past them still close unanswered. The other three limits are SW21.1's, whose byte caps count
  on this 413. A poster reads it as 13.12.3's table has it, refused with the body's words; fitting PlayMap's posted context to
  64 KiB is PlayMap's own (its PM-8). Left as they are: a sender holds one of the 64 connection slots for up to 15 s per such
  request (5 s for its head, 10 s draining), with no cap on drains at once until a rig measures slots running out; a body sent
  chunked, with no `Content-Length`, is still read as none. 13.6.9's mark of a key seen in clear (2.22, SW22.1b) stands above
  both these answers and the Require HTTPS redirect: it is the first thing read of a request. The 413's words are
  ASCII, so the Slides agent's status, which matches the raw answer, shows them as sent; it still shows other words' em dash
  as its JSON escape, a fix of its own.
  *Since then (SW21.1):* PeerContexts keeps §14's numbers as a reader, and is the one home of them in code: a context's first
  200 items, its first 256 commands, each verb whole up to 512 characters (a longer or malformed one — empty, holding a
  control character, or opening a bracket it never closes — dropped and counted, never cut) with its words up to 512, and its
  first 400 links whose ends and kind §6 allows (an end `@<id>/<item>` with a §2 id of 6 to 40, at most 120 characters), the
  rest counted. A proposal's risk for another app is the most specific whole form of that app's verified table of its own kind
  (§6's notation, `Timer.Core/VerbSyntax.cs`): a line no form takes is high, an exact tie rates higher, a carried line raises
  the risk, four deep. A carried line no form takes is high, as on its own: PlayMap reads `VT`, `CLIP` and `TC` as `VIDEO` and
  `TIMECODE`, and names a verb by its first words alone, rules no table states, so `BIND ADD note 60 TO VT STOP` is high here
  as there; more than 256 carried lines at every depth together is high, as PlayMap counts them. A form is matched as a flat
  run of steps, each against each word once, and a rating past 200,000 steps is high (about 20 ms on the cloud bench; the
  review's row of 22 optional values, which took 11 s and over a gibibyte, now takes 995 steps, and one of 85, all a verb
  holds, 12,213); a proposal is rated before the approval desk's lock is taken. One selector, `PeerContexts.Chosen`, gives the
  Show network's row and a proposal's risk the same context: the one this desk's own playout link pulled while it proves
  something — while no key speaks for that id — else the one posted with proof; a pulled context speaks only as the kind its
  link reads, so a peer at the operator's address never rates another kind of node. A context posted too big to read is named
  on the Show network: on the row of the node its key is bound to, or the one row at its address, else a row of its own apart,
  and the headline counts it. On PlayMap's busy golden context (`tests/Stagewatch.Tests/fixtures/`), with each line value
  filled by a listed low line 502 of its 504 form examples rate as their row and 2 higher (JSON in a row that carries lines);
  with x1 in every value 496 and 8 higher (a binding's carried x1 names no form); none lower either way, where 2.20's matcher
  rated 114 of its 144 low and review rows wrong. Against PlayMap's own `RiskOf` (its Core built at 6d781bc, in a scratch
  harness outside the tree), 1,314,587 lines made from the golden's forms, PlayMap's aliases among their words, rated none
  lower. Left: until PlayMap's context lists its word-dependent risks as rows of their own (its integration pass's PM-0),
  `ASSISTANT SET enabled|provider …`, `DECODE POLICY … FORCE` and `MACHINE SET GPU-PRIORITY REALTIME` rate review here where
  PlayMap's own `RiskOf` says high (PlayMap's policy still holds them to the Approved role while armed); a binding whose
  carried words name no verb, such as `BIND FORGET note 60`, is high here where PlayMap says review, the price of failing
  closed; the verdict says when a line fills a secret placeholder, but the desk refuses such a line only with SW21.2's line
  fence; a context posted too big reaches the desk's Show network and the rig's view, not the context's peers rows or the AI's
  facts; the window placements that read the kept links are SW22.2's; and the desk's rows are compiled here, never seen: a
  walk-through of the Show network row is the maintainer's PC work, not run.
  *Since then (SW21.2):* the desk keeps §11's rules (REMOTE.md, "The desk's rules"). Ids are `p<n>-<run>`, the run four base-32
  characters drawn as Stagewatch starts, `p<n>` alone naming this run's; an earlier run's id is `404` on a read and `409` on a
  result, in words that say the desk restarted. A line is refused, never cut: over 2048 characters, a control character, an
  invisible format character (a direction override, a zero-width space, tag characters; the zero-width joiner and non-joiner pass),
  half of a surrogate pair (raw, or as a JSON escape, which the reader would otherwise throw on), a key (13.5.1's shape under any
  prefix, or a word `swk_`, `ptk_`, `pmk_` or `agn_` opens), a window's address or a token one of this desk's windows holds, or a
  secret placeholder filled with anything but `‹secret›` — of the target's verified table, or of any table held for its id that
  proves nothing, which refuses but never lowers a risk. A reason or a node's name keeps none of those characters, and a kind or id
  holding one names no node. A `from` of kind `main` or `mcp`, or the desk's own id, is `403`; so is a proposal sent with an MCP key
  ("an mcp key posts no proposal here", an upgrade note: a script that posted with an MCP key proposes through `/mcp`); a target
  naming the desk's own id under any kind is the desk; a `peer` or `desk` line proposed to this desk is refused. A target raises the
  risk of its own proposal under its bound key, never lowers it. The desk records each target's last collect and approves nothing
  for one silent 15 s: the proposal stays pending, and Copilot, the status line and the show log say why. The `201` appends `form`
  and `formWords`, a proposal `collected` and `form`. `ProposeApproved` makes a person's line (born approved, one of §11's four role
  words in `decidedBy`, a listed line of a collecting target), which the desk's Copilot list shows as sent and follows to its
  result, and `NextPending` names the oldest pending one. Stagewatch's own commands rows are §6's notation, each form a line its
  parser takes at a risk no lower than its own: `start | pause`, `patterns end [<seconds>]` and
  `message <phrase> [info|warn|crit [off|slow|fast [ack]]]` (a flash only after an urgency, an ack only after a flash, as the parser
  reads them). The lines the other apps document parse and rate as they say (`tests/Stagewatch.Tests/fixtures/peer-lines.json`, with
  Patterns' and AGMessage's contexts at the pins the interop lane holds): AGMessage's four stage lines are taken, its 0.4.0 line is
  refused by the parser and so rates high, Patterns' `APPLY` and AGMessage's `notice` rate review. Left: the verbs that send a
  person's line or decide one (`peer`, `desk`) and the journal row that names who sent it from where are SW21.4's, the rig hosts no
  desk until then, and the context's `peers[].collects` and the operator frame's desk block are SW21.5's; the desk's Approve is not
  greyed for a target that is not collecting — it is refused, in words, when pressed — until SW21.6 (PC work); an AI's playout line
  still goes to the desk, not to the peer's own approvals; the copilot still cuts its own steps at 400 characters (release B), and
  `operator (copilot)` as a person's line's decider waits for it, since §11 names four role words (*since then (SW22.9):* a
  copilot plan's step for an app goes decided by `operator`, the person who ran the plan, the plan named beside the desk's
  journal row only, so §11's four words stand); the desk's mirror of a person's
  line is compiled here and moves into SW21.3's `DeskService`, where its tests come; and the Copilot's words for a refused approval
  are compiled here, never seen: a walk-through is the maintainer's PC work, not run.
  *Since then (SW21.3):* the desk is one pure service, `DeskService` (Timer.Show), on an injected clock: the queue's node routes
  and their answers; how a line rates (this desk's own lines by `CommandRisk.Of`, Core's one risk table as a `LineRisk`, which
  `Copilot.Classify` now only maps; another app's by its verified table); which app a word names (a node id, a name one app has, or
  `playmap`, `patterns`, `agmessage`/`messenger` when one app of that kind is heard — never `stagewatch`, `main` or another
  Stagewatch); `Send`, a person's line (refused from an agent, the advisor, a copilot step or a proposal; refused for an app whose
  verbs are not verified or do not list it, or that is not collecting); `Decide` (refused from a trigger, an agent, the advisor, the
  copilot or a proposal; `next` the oldest and never a high one; a high one by its id and the word; nothing unticked; nothing for an
  app that is not collecting); `ResultOf` (sent, collected, done, refused, undelivered, in words that name the app); the apps, the
  summary and a row's quick verbs for the readers to come; and the show log's rows. `MainViewModel.Desk.cs` mirrors it. The rows
  are a journal kind of their own (`JournalKind.Desk`, appended), each opening with the desk's own word and the proposal's number
  (`Proposed p1: …`, `Sent p1 to …`, `Approved p1 (deck): …`, `Outcome p1: …`), so no note and no name a peer chose passes for
  one; their words name the role alone, and who and from where is the entry's `via` (appended, written only when set), which the
  context's `recent`, the report and the AI's facts never print. A refusal's row never quotes the line, and the same refusal again
  within a minute is counted and said once more when the minute ends (at most 16 held; the oldest gives way with its count) — a
  flood of *different* refusals is still a row each, which SW21.4's sender gate bounds, with its flood test there. `next` approves
  no high proposal even with the word; a host's run that throws fails the proposal instead of leaving it approved; a word that is
  one app's name and another's kind names neither. Approving a shared proposal honours its tick
  (G14's tick fix: 2.20 approved an unticked one). A receipted command that runs another inside itself keeps its own notes
  (`ReceiptStack`): the inner one's refusal, refs and peer are its own, and a wire's command is still a wire's after it. A receipt
  carries ids beside its numbers in `refs` (`RefIds`), and a refused receipt keeps the refs noted before it was refused. Every
  whole-line door reads a line into words by one function (`ShowCommandParser.Tokens`). The show report's AI section lists the
  desk's rows by their kind (proposed, sent, approved, not approved, rejected, the outcome) beside the copilot's notes; a
  rejected shared proposal is the desk's row, no longer "Copilot proposal discarded". A risk fence names every command kind
  that rates review: a kind appended later fails it until its risk is chosen. Left: nothing calls `Send` yet and `desk` has no
  verb — `peer` and `desk`, their gate, `refs.sharedProposal` on a wire and the rig's desk (it answers "no approval desk here"
  until then) are SW21.4's; Show Bus 1.3 §3 says `refs` names what was made "by number", and its text is final and hash-pinned,
  so the words for a string id are owed to the master before `refs.sharedProposal` goes on a wire (SW21.4, or 2.21's papers);
  the frame's desk block, config peers and the context's `collects` (the service's `Summary` and `Apps`) are SW21.5's; the row
  menu, the send dialog and the greyed Approve (its `QuickVerbs`) are SW21.6's; the journal's `Peer` kind, an entry's node and
  its own time, the report's show-network section and `network.csv` are SW21.7's. The brief's line that names
  `Copilot.Classify` as a new command's risk is the maintainer's to change: the table is `CommandRisk.Of` now. Compiled here,
  never seen: Copilot's words for an unticked or refused approval and for a line handed to a playout peer, the show log's
  order when an approval runs a line here, and the UI smoke's new unticked check (the maintainer's PC).
  *Since then (SW21.4):* the two verbs are on the wire (REMOTE.md, "A person's line to another app, and a person's decision").
  `peer <app> <line>` and `desk approve|reject <id>|next` are `ShowCommandKind.Peer` and `.Desk`, appended; the line is one
  argument, passed on whole, and a typed line whose own line holds quote marks is refused, never altered. No parser names a
  sender: the door that took the line stamps who sent it (`ShowCommand.By`, a `DeskOrigin`, now in Core), and a line nobody is
  named for sends and decides nothing. The sender gate (`PlayoutGate`) decides both over HTTP and a WebSocket by 2.20's rule —
  the PIN or a control key; with no PIN, this PC or a listed address — refuses both over MCP whatever key comes, and over
  Companion TCP and OSC in this release (release B's doors, SW22.8; *since then (SW22.8):* both pass there from this PC or a
  listed address, as the role `deck`). Its list is renamed **May drive other show apps** in
  Settings, Help, Diagnostics, the notes, the module's tips and the papers (the design wrote "May drive other show apps from";
  the trailing word is left off so a refusal reads "its address in Settings → Remote → May drive other show apps"). The
  receipt of a sent line waits for its app (`DeskReceipts`): applied or refused in the app's words within 3 s, else accepted
  with one `final` follow-up within 30 s; every receipt names the proposal in `refs.sharedProposal`, a string. `GET /api/help`
  serves the grammar people read (`PersonHelp`); the copilot, the advisor and MCP keep `Help`, which leaves both verbs out, and
  each refuses a line of either. The rig hosts the desk (`--desk-fresh`), and `tests/e2e/desk.e2e.cjs` runs it against three
  show apps on its node routes. A flood of *different* unlisted lines from one sender is one row and a count, since a refusal
  never quotes the line. The words beside a line are held to its fence too: a key or a window's address where the app is
  named, or in a rejection's reason, is refused unquoted ("a key rides in no line"), sends or rejects nothing, and is in no
  log line and no journal row; a line that opens with either verb is refused by MCP and dropped from a copilot plan by its
  verb alone, whether or not the rest parses, so no model is handed the verbs' grammar or its own line back. *What this did
  not do:* the operator frame's `desk` block, config `peers`, the context's `collects` and
  the producer page's panel are SW21.5's; the Show network row's menu, the send dialog and the greyed Approve are SW21.6's (PC
  work) — until then a line is sent only over HTTP, a WebSocket or by a Command trigger's `peer` line (the app has nowhere to
  type one, and no menu sends one yet); Companion TCP, OSC and the module's actions
  are SW22.8's, the copilot's steps for other apps SW22.9's, MCP's `target` SW22.10's. Show Bus 1.3 §3 still words `refs` as
  "by number": the string id is on the wire now, and the words are owed to the master with 2.21's papers. The brief's line
  that names `Copilot.Classify` (and would name `PersonHelp`) is still the maintainer's to change. Compiled here, never seen:
  the app's executors for both verbs (`DeskCommand`), an operator's `peer` or `desk` line kept from Companion's recorder (no
  menu sends one yet), a trigger's `peer` line, the renamed Settings label and its help tip (the maintainer's PC; UiSmoke
  compiles with the new name).
  *Since then (SW21.5):* the desk has its readers (REMOTE.md, "Every reader takes the desk"). The operator's frame ends with
  `desk{pending,next,apps}` — on HTTP with a credential, a control page's socket, Companion's `SNAPSHOT` and MCP's state, never
  in a public frame — and `network` (SW21.8) follows it, so the order is desk, then network. `next` names its two ends as the
  desk knows their ids (the Show network's name, else kind and id — `DeskService.Known`, never the name a proposal gave), with
  `fromId` and `targetId` beside them, and carries the line's first 120 characters with `cut` when there are more; the desk's
  journal rows, its receipts' words, the queue's refusals and outcomes (`ProposalDesk.Names`) and the app's Copilot list name
  them the same way. `/api/config` and Companion's `CONFIG` end with `peers` (id, name, kind), only from a host that keeps a
  desk; each `peers` row of the context ends with `collects`. What the readers are told is one rule for every host
  (`DeskService.Refresh`, which the app and the rig both call when a proposal changes and once a second, never per frame): the
  frame when the summary reads differently (`DeskSummary` is equal to another that says the same, its apps an
  `EquatableArray`), the config when the apps differ — and that at most once in 5 s (`PeersHold`), a change inside the hold
  told at its end. The cause is counted, not measured on a show: a hello is not authenticated, and one that renames itself
  each second would have every page and deck fetch the config each second; `DeskTests` holds the bound on an injected clock
  (twelve renames in twelve seconds: twelve frames, two configs). The rig counts a `configVersion` (its config was cached at
  version 0 for a whole run: a link's kind heard after the first fetch never reached a page). The copilot is given the frame
  without `desk` and the config without `peers` (`AiContext`): another app's words reach the model only inside `other_apps`.
  The Showcaller page draws the frame's desk: the oldest proposal, Approve and Reject by the id shown, a high one by a second
  press that sends `high`, Approve greyed with its reason while the proposal's app is not collecting. It takes no press on
  what it has just drawn — a new proposal, the armed Approve, a button just pressed, for 0.8 s — so a double-click neither
  confirms a high proposal nor decides the one behind; and it reads a `cut` line whole from `GET /api/proposals/<id>` before
  Approve takes a press, greying Approve with words when it cannot. `common.js` hands a page its receipts (`onReceipt`).
  Tests: `DeskTests` (frame, config and context bytes; equality; names; what the readers are told; the copilot's view),
  `DeskWireTests` over a loopback web server (HTTP, a control socket, a page with no PIN, the config's hold, Companion's
  `SNAPSHOT` and `CONFIG`, a first-protocol deck's lines), `tests/e2e/desk.e2e.cjs` (the readers on the rig; the page in a
  browser against three apps: decisions by id, the high double press, a double-click on a high proposal and on the first of
  two, the arm running out and not carrying to the next proposal, names, a long line read whole, one that cannot be read)
  and `pages.e2e.cjs` (the page with an idle desk). *What this did not do:* the frame carries one proposal, by the design, so
  the page shows the oldest and a count, not the queue — one whose app is not collecting stays in front of those behind it
  until it is rejected there or decided at the desk; a short pending list at the end of `desk` is the fix if a show asks for
  it. `desk` counts the shared queue only: this Stagewatch's own copilot's proposals wait in the desk's Copilot list, so the
  page says "Nothing from other apps waits" while the desk may hold its own. The copilot's `recent` rows still quote the
  journal's "Proposed …" rows, a proposal's line among them, as before this unit; release B's `other_apps` is where they
  belong. The config is behind the viewing code like the rest of it, so `peers` (ids hellos already say) is not the PIN's;
  the AI's facts still carry no `collects` (release B's `PeerFact`, SW22.9; *since then:* they do, beside each app's verbs); the module reads neither field yet (SW22.8; *since then:* it reads both); the
  Show network row's Collects mark and its menu are SW21.6's (PC work). Compiled here, never seen: the app's frame and config
  wiring (`RefreshDeskReaders`), its context rows and the Copilot list's names.
  *Since then (SW21.6):* the desk has its door (PC work). A Show network row's right-click and its … button open one menu,
  read from `DeskService.Door`: Send a line to <app>…, up to six quick verbs (AGMessage's `notice <text>…`, review, among
  them: G20's desk half), Its verbs…, Copy its headline, then the key entries; an entry that cannot work is grey and says
  why, in the words the send would refuse it in. The send dialog reads `DeskService.Preview` as the line is typed and once a
  second: the form that takes it, its words, its risk as a word on a chip (LOW, REVIEW, HIGH, or NOT LISTED only when no
  verified form takes the line; no chip for a line refused for anything else), whether the app collects, and the forms the
  typed words could still become. Send is live only while the send would take the line, and goes to `DeskService.Send`
  straight, never through the command box, so no deck recorder takes it; the box cuts nothing, so a line over 2048
  characters is refused whole. Preview and Send share one judgement (`Judge`, the queue's read-only `WhyNotSent`), and a desk
  full of lines counts only the lines not yet late, so the two agree at the same moment. The Copilot list's Run ticked steps
  is grey with the reason while the target app is not collecting (G14's grey), and each row says where its last sent line
  stands. Held by `DeskTests` (the door, previews agreeing with sends word for word over 56 cases, forms and leads, last
  sent, the greyed Approve's reason) and `DeskRulesTests` (a late line not counted). *What this did not do:* G20's fix also
  names the notice as a trigger action (on an item's start); there is no entry of that name — a Command trigger's
  `peer agmessage notice <text>` line already sends it through the wire's gate. A Copilot step showing → <app>, the
  Companion and OSC doors (SW22.8) and the copilot's steps for other apps (SW22.9) are release B's; REMOTE and FEATURES words
  for the door are 2.21's papers. Compiled here, never seen (the maintainer's PC): the row menu and … button, the send
  dialog, the greyed Approve, and the UI smoke's checks of them (`pwsh tools\smoke.ps1`, not run).
  *Since then (SW21.8):* one preflight (REMOTE.md, "One preflight: ready for doors"). `NetworkPreflight` (Timer.Show, pure,
  on the time it is given) judges the room once a second from the same join every other reader of the show network takes:
  ready while no row is red, a row per check — heard, context, own, key, link, clock, window. A node a person configured (a
  playout link's peer, the node a node key is bound to) is red when gone or never heard; one only seen is amber when it goes
  and is forgotten after 10 minutes (`SeenNodes`, 32 at most). Its doors: `GET /api/preflight` (read scope, no query, 404
  from a host with none), the operator frame's `network` after `desk`, MCP `get_preflight`, the copilot's `doors`, the
  module's `network_ready` / `network_red` / `network_amber`, its feedback and a preset key, the Showcaller page's chip with
  its reasons, the desk's Show network header with its tooltip and Copy the preflight (button and right-click), a help tip,
  and the rig, which judges and serves the same. Every door answers the stuck answer for a stuck show thread or a verdict
  older than 3 s (`PreflightWire.Served`, in Core beside the frame's `NetworkVerdict`, since the web server reads only
  Core). It is never an item of Stagewatch's own context. Held by `NetworkPreflightTests`, `WebV2Tests` (a real server: the
  route, the stuck hub, a stale verdict, MCP, the frame's last two fields), the module's test and `tests/e2e/preflight.e2e.cjs`
  (two scripted apps against the rig: amber at 6 s, the configured one red at 12 s and the seen one amber, every door, the
  page's chip in a browser, a stalled show thread). *What this did not do:* the design's `desk` check is not built — it
  reads "nodes whose hello says `approvals`" as nodes that should be collecting, but that cap names a node that keeps the
  queue (Show Bus §14), so the row would be red for every app that does not use this desk, against the rule that nothing a
  person did not configure blocks; whether an app collects stays where it is said today (the frame's `desk.apps`, the
  context's `collects`). `clock` is the amber `clock:<name>` item a playout link already raises while its clock is apart,
  so a clock within bounds has no green row. Window grants to peers are not a configured relationship yet (they come with
  windows for peers). A playout link whose peer has never said its id and whose settings name none configures no node: its
  own `link:<name>` row is red, and no `heard` row names a node. The page's rows are read again every 5 s while shown, so a
  row's seconds can lag that long. The frame carries the verdict from the first frame built after a judgement (within a
  tick), and the stuck one once that judgement is more than 3 s old. A keyed request refused is recorded under the id it
  named (`NodeBindings`), so the `key` check judges it beside what that node proves: red only for a node expected or heard
  with nothing of its own taken — which a holder of any node key can still cause for a node that is heard and has posted
  nothing yet, until that node's own post is taken. The show network's join keeps 32 rows by kind, then name, for every
  reader; a configured node past them is amber "not checked" here (the join was not given a keep-first set: its order is
  what the context's `peers` and the desk's rows show). Compiled here, never seen (the maintainer's PC): the Show network header's verdict, its tooltip, the Copy the
  preflight button and right-click entry, and the UI smoke's checks of them.
  *Asks of the other apps (SW21.2).* **Patterns** (Round 94 or after): its `APPLY` line keeps a look's title as typed, only
  shortened (`DeskProposals.Line`, at the pin `5a8ad8f8`), so a title holding a control character or an invisible format character
  is now refused `400` where 2.20 dropped the characters; and at the pin a refused proposal stays unsent and is posted again each
  cycle before the collect step, so Patterns stops collecting, and this desk then refuses every approval for it as not collecting,
  until Patterns restarts. The ask: leave those characters out of an `APPLY` title (the zero-width joiner and non-joiner may stay),
  and settle a proposal the desk refuses with `400` — say it and drop it — so the collect still runs. `fixtures/peer-lines.json`
  names the case (an `APPLY` title with a tab). **AGMessage** (its next unit): `stagelines.js` says this desk keeps 400 characters
  of a line (`LINE_MAX`); from 2.21 a line is up to 2048, refused rather than cut, so its limit may rise; and its `clean()` leaves
  out `\p{Cc}` only, so words holding an invisible format character (a right-to-left override) are refused `400`, which it shows its
  sender — the ask is to leave those out too, joiners kept (`fixtures/peer-lines.json` names it).
- **A non-English show fills its context sooner.** The context is written with the default JSON encoder, which writes each
  character outside ASCII as a six-byte escape, so such a show reaches 64 KiB with about a third of an English show's text. A
  relaxed encoder waits for every reader's parser to be measured with it.
- **The presenter PC's choice of certificate has no test of its own**: it needs a TLS Stagewatch on the bench.
- **LB-1's Windows rows are not run** (below): 1.3 names no carrier that finds apps on one machine with no network.
- **The interop lane is a track of its own.** The rig's options for it landed (2.18's list, above), and so has the
  lane's ground: `tools/test.sh interop` (not a default lane) builds Patterns' bench host, PlayMap's node and AGMessage
  at the pushed commits `tools/interop/siblings.json` pins, in clones of its own, and runs them with the rig on three
  topologies, each inside a user, network and PID namespace of its own that ends with its run: a one-kernel LAN, each
  app a host of its own on one switch; one show laptop, the four apps on one host with its Wi-Fi up, typed 127.0.0.1 as
  the maintainer types it; and, since 2.21, that laptop with no network at all, its loopback alone. Its rows, each added
  once it passed against the real apps, hold that each app is ready in its own namespace (S0.1); that, within 5 s of the
  last app ready, Patterns hears PlayMap and AGMessage, PlayMap hears Patterns and AGMessage, and AGMessage hears
  Patterns, each from the address its hellos came from wherever the app says one (PlayMap's NODES says none for the
  Patterns it follows once it holds that Patterns' context) (S1.1-S1.3, and S1c.1 on the laptop, where every hello comes
  from the laptop's own addresses, its Wi-Fi's by the broadcast or 127.0.0.1 where a loopback copy lands, and every link
  to the rig is live at 127.0.0.1); that PlayMap follows Patterns' clip and blackout, paired by proof, on the LAN and at
  127.0.0.1 (S4.5, S1c.2); that unknown words are refused by Patterns, PlayMap and the rig (S7.3's first three); that a
  stuck Stagewatch leaves PlayMap's link live and showing no time, for Stagewatch's own reason, and the rig's running
  time again once the show turns over (S6.2a); that the rig killed and restarted, or its cable pulled and put back, lets
  every link go, then gone, and brings every link back (S6.1, S6.1b); and that no secret of the run's register (the PIN,
  each app's token, AGMessage's admin token and the context token the lane learns from its admin) is in any log, frame,
  STATE, context, report or capture a run keeps (S7.1). After every row both of the rig's lockout tables (wrong PINs;
  wrong view passes) hold nothing against any address of the LAN, the switch's and every app's, nor, on the laptop,
  against 127.0.0.1 and the laptop's own address; a control from those addresses shows each table's reader sees them.
  Each topology's matrix (`artifacts/interop/<topology>`) says what each row read and how long it took. Where the kernel
  gives no such namespaces, a sibling is absent or a pin cannot be fetched, the lane says "not run", never passed. CI
  runs it at the pins, and nightly at the siblings' heads (below). `docs/BUILD.md` ("The interop lane") says how it
  runs: the four apps, its clones and pins, its topologies, its secrets, its rows and what a run leaves, and what it
  proves and what it does not; the suite's `InteropDocTests` hold its rows table to the drivers, and `tools/test.sh
  help` prints every lane and every variable a person sets for the lane.
- **The rig on the show network, in the lane (SW19.13).** On the LAN the rig runs as the app runs on a show laptop: on the
  Show Bus port (`--bus 9928`), serving its certificate beside plain HTTP on its one port (`--tls`, in a folder of its own in
  its home, so a restart serves the one its peers pinned) and making three node keys, one handed to Patterns and one to
  PlayMap in their own settings, one to nobody; AGMessage is given none (*since then (E5.4):* it has one, the rig's fourth). The rows read PlayMap's link with the rig's
  certificate pinned and Patterns' link carried over TLS with its key; that neither app ever sends its key in clear off its
  own machine is held by its own tests (Patterns' Round 89.5, PlayMap's PM-2), not by the lane. The rig's `heard` line reads
  its hello table, hellos alone, so a row of the rig hearing an app is that app's hello, never its node link or its posted
  context. The rows, each added once it passed: the rig's hello table lists Patterns, PlayMap and AGMessage, each from its own
  address, live and unmarked, and its context's peers each live, AGMessage's row its hello's alone (S1.4), and every app hears
  the rig, kind `main`, its node id, from the rig's address (S1.5), each first read within 5 s of the last app ready (a row
  that only gets to read later fails rather than claim it, S1.1–S1.3 alike); read every 500 ms for 20 s, the rig's hello table
  and context, Patterns and PlayMap each list every show app they hear once (S1.6, today's readers on the LAN); the rig's row
  for PlayMap and for Patterns says that app's own context light and headline, proved by its own key on its node link, and a
  change of it within 9.5 s, there and back (S2.1: PlayMap's link paired with the rig's certificate pinned, the change
  Patterns' blackout, which PlayMap follows; S2.3: Patterns' link over TLS with its key, the change a deck pairing with
  Patterns and leaving); Patterns' STATE says the rig's own headline, and its change (the running order's next item and back)
  within 9.5 s (S2.4); PlayMap's, Patterns' and the rig's own contexts are each under 64 KiB as carried (S2.6, the sizes
  recorded); and a node key cannot speak for another node: with Patterns' and PlayMap's keys bound to their own nodes and the
  third to none, Patterns' key posting PlayMap's id and AGMessage's, PlayMap's posting Patterns' and the free key posting
  PlayMap's are each refused 403 with Stagewatch's words; no forged word is in the rig's context read at once, in the first it
  built after the posts (it builds one a second; AGMessage posts no context, so a forgery applied for its id would still be
  there) or in any read after; its rows stay each app's own, every key stays bound as it was, and no address is counted
  (S2.7). The certificate's password, kept unsealed off Windows, is in the sweep's register (S7.1). The pins are unchanged:
  Patterns' newest pushed commit is still 5a8ad8f (Round 91.6; nothing of Round 92 is pushed), and PlayMap's eda7cd4 already
  holds its node link (PM-5). Departures from the design, on purpose: S2.7 uses Patterns' and PlayMap's keys where the design
  names AGMessage's (AGMessage is keyed by its own rows), and reads the forgery in the rig's context alone: the rig keeps no
  peer's context in its journal or report, so neither could show one, and a `Peer` row in the report comes with 2.21's report
  work.
- **PlayMap's legs at its new pin (SW19.13m).** PlayMap's pin moves to 952940b5, Mapper's newest pushed commit, which adds its
  Show Bus 1.3 copy and hello reader (PM-4) to the node link and paired verdict eda7cd4 already held (PM-5); every row before
  passes at it unchanged. Two legs are added, each once it passed against the real apps:
  - S1.6 reads PlayMap's STATE peers and its context's peers beside its NODES, each listing every show app once for 20 s; at
    every read the rig's row is live and unmarked, heard at the rig's one address, and the context (which lists no id in
    conflict, §6) lists it. A control after the watch makes "unmarked" mean something: the driver says hellos of an id of its
    own from two senders in turn (inst A, B, A…), from a port of its own to PlayMap alone, and PlayMap's STATE shows that id
    amber in its mark's words, naming both senders at the switch's address, while its context lists no row for it and the
    rig's row stays unmarked. No other app hears those hellos; the id is left to go stale and be forgotten.
  - S2.1b reads the rig's verdict on PlayMap's node link from both ends: PlayMap's link, and the rig's own record of it, read
    by the rig's `nodes` control line (each node link on its `/ws` by the id it named, what speaks for that id, key, operator
    or none, the key that admitted it by its id, and the rig's words for one it verifies none; `tests/e2e/nodes.e2e.cjs` and
    `rig-faults.e2e.cjs` hold the line). PlayMap's link is first taken off (`LINK STAGEWATCH OFF`, until STATE says off and
    the rig holds no node link for PlayMap, so a refused link is told from no link at all). Then given the free key, which
    speaks for no node (`LINK STAGEWATCH <rig> <key>`), PlayMap dials the rig and is refused in the rig's own words (`playmap
    <id> speaks with its own key`) within 5 s, and the rig's record has that key's link verified none in the same words. From
    that answer on its link is never paired, though live: refused through a 7 s watch past its next context post, amber in
    its own context, the rig's row for PlayMap there with no proven link at every read, and never a proven link in the rig's
    record. Given its own key again it is paired again within 5 s, the rig's certificate still pinned, its context's link
    item green, the rig's record its key's link alone, verified key, and the rig's row its key's on its node link (the key's
    binding is to playmap and PlayMap's id, so paired is the link dialled as `node=<its id>&t=playmap`). Every key stays
    bound as it was, no address is counted, and S7.1 finds neither key anywhere the run kept. The two key lines are said as
    PlayMap's operator says them at its own machine: a helper started in PlayMap's namespace
    (`tests/interop/apps/playmap-operator.cjs`) reads each key from an owner-only file of the run's secrets folder, pairs by
    proof and says it to PlayMap's wire at 127.0.0.1, so no key crosses the run's LAN. PlayMap answers each with a receipt
    (`accepted`), and the row reads what the link did from STATE. A row that fails partway keeps what it read in its matrix
    row, gives PlayMap its own key back and waits up to 5 s for it to pair again, saying how that went on standard error, so
    the rows after it fail for their own reasons.
  - For PlayMap's owner, found while building S2.1b and read by no row: `LINK STAGEWATCH OFF` answers `{"stage":"accepted",
    "effect":"LINK STAGEWATCH started"}`, the words of a start for a stop (its router words every network line's receipt
    that way); and a `LINK STAGEWATCH` or `LINK PATTERNS` line carrying a key or a token is taken over plain TCP from
    another machine, accepted and recorded nowhere as seen in clear, where plain `AUTH` from another machine is refused and
    its token reported, and `CREDENTIAL SET` is this machine's only. The lane says its key lines at 127.0.0.1 and depends on
    neither.
  - Departure from the design, on purpose: the design names a refused key "held red". Stagewatch keeps a socket whose key it
    refuses, for the public frame (§7.1: no socket is closed for a key reason), so PlayMap's link stays live, not paired and
    amber; PlayMap says held (red) only while a refusal's hold runs with no connection up, which the watch accepts should the
    connection drop. Not read: PlayMap hearing one id at every address it says hellos from (a node heard at two addresses is
    one peer), since on the LAN each app has one address, and on the laptop S1c.3 takes the rig's hello from either of the
    laptop's two addresses.
- **The VT rows (SW20.13).** The lane drives the real Patterns bench and PlayMap engine through Stagewatch's own playout links
  for the first time (G44's first untested pairing: Stagewatch's link against Patterns' wire and PlayMap's). The unit lands at
  the pins as they are, `tools/interop/siblings.json` unchanged: **the LAN rows prove against Patterns at round 91's pin
  (5a8ad8f8, Round 91.6's papers)** and PlayMap at 952940b5 (its wire answers every line the rows send there; the diff to
  Mapper's newest pushed commit, 783319e1, moves its dialled links and context, not its wire). There the four rows pass on the
  LAN with every row before them, 32 of 32. **Patterns' pin does not move to Round 94's papers (fa5d76b9), which the plan
  asked for (P93.4); moving it is a later unit of its own.** At fa5d76b S0.1 with S4.1–S4.4 were also run green, S4.1 reading
  the clip's `pausable` true; but ten LAN rows that pass at 5a8ad8f fail there: S1.5, S2.1b, S2.3, S2.4, S2.7, S3.3, S3.4,
  S7.3 (its Patterns leg), S7.4 and S8.1. The one reason: since its Round 93.2 Patterns' desk holds its node key from a
  Stagewatch on another machine until that Stagewatch proves itself (LINK, which the rig does not answer) or a person presses
  Trust beside its fingerprint on the desk's Nodes page (no wire verb, deck or assistant presses it; Patterns' `docs/OPEN.md`
  L96 is the same hold for a pin kept from before), and neither the bench (`tools/Patterns.Bench`, no control line for the
  press) nor the rig can stand in for that press yet. So Patterns' link reads the rig's public view without its key: its key
  is never bound (S2.7, S2.1b), its hello's row says "it cannot prove itself yet … press Trust" rather than live (S1.5), no
  context is posted and no verbs reach the rig's desk (S2.3, S2.4, S3.3, S3.4, S7.3's Patterns leg), the doors are not ready
  (S8.1), and S7.4 with them; the laptop and offline topologies pass (a Stagewatch at loopback gets the key as before). **What
  moves the pin**, in that later unit: Patterns' bench given a control line that presses Trust beside the fingerprint the desk
  shows (queued for Patterns' Round 95; the unit number is Patterns' to give), or the rig answering LINK so it proves
  itself (SW22.1a–c, `/ws` speaks LINK), whichever lands first; the pin then moves to a pushed Patterns commit at which
  every row passes. *Since then (SW22.4p):* the bench's control line came first (Patterns' Round 95.3, `trust <hex>`), and the
  pins moved to the siblings' pushed heads, where every row passes (below, "The lane at the siblings' heads"). The rig answering
  LINK does not lift the hold yet, since Patterns at its head offers no LINK (its round 96.1 is the unit that does). The rows,
  each added once it passed:
  - S4.1: a rig with `--playout patterns=<Patterns>:9697,patterns` and Patterns' own token is paired by proof as Patterns (kind
    and node its STATE says) within 5 s of its ready line, its record live, level 0 and amber for `plain` and `legacy`; its VT
    is the clip on Patterns' air (a 90 s synthetic clip, role `program`) within 1.5 s of the clip's own time left; `playout
    patterns pause` is applied in Patterns' words (`Patterns took VIDEO PAUSE`), the peer's request in
    `refs.peerRequest`, and Patterns' STATE paused and the VT stopped within 5 s.
  - S4.2: PlayMap's VT setup said on its wire (`PLAYLIST NEW show`, a 60 s `color:#202020` item, `PLAYLIST GO`; `PLAYLIST
    FOCUS` answers `already focused`, a node's one playlist being its focused one), a rig with `--playout
    stage-left=<PlayMap>:9941,playmap` and PlayMap's own token is paired as PlayMap within 5 s, its VT the item's own time left
    within 1.5 s; `playout stage-left pause` is applied (`VIDEO PAUSE`; PlayMap pauses a playlist item, Patterns' playlist rule
    is not PlayMap's) with PlayMap's STATE paused; and `playout stage-left go show #9` is refused, 409, its error holding
    PlayMap's own words (`show has no item #9`, read from PlayMap's own wire first as the oracle).
  - S4.3: one rig with both links, each with its own app's token, both paired within 5 s; the config names them by the kind
    each peer said; the context's `link:patterns` and `link:stage-left` are each in its own record's light; PlayMap's item runs
    again through its link (`playout stage-left play`); the VT names Patterns' running clip (the first link's in Settings'
    order) and, that paused through its link, PlayMap's running item.
  - S4.4: on one kernel each of that rig's links believes its peer's clock within 50 ms of its own within 10 s (both read about
    1 ms off, round trips of 1-4 ms), and its context carries no `clock:` item. The rig's new `links` control line reads it
    (each link's kind, node, pairing, believed clock and 13.16.3 record, never a token; `tests/e2e/playout.e2e.cjs` holds it).
  - Departures from the design, on purpose: the VT rows run a rig of their own beside the room's (its namespace, ports
    19950–19952, off the show network) and stop it when they end, where the design names the room's rig started with
    `--playout`: a playout link's peer is a configured node in the rig's preflight, so links on the room's rig would move the
    doors rows (S6.3, S8.1–S8.4) under them. Off the show network the rig hears no PlayMap hello naming its TLS door, so the
    PlayMap link is the line wire at 9941, plain, as an operator types it; the TLS carrier to a real PlayMap
    (`playmap.lines.v1`, SW20.6) is not read by a row yet. The rig takes each link's own token
    (`STAGEWATCH_RIG_PLAYOUT_TOKEN_<NAME>`, else the shared variable), as Settings keeps one per link, so S4.3 pairs each app
    with its own. S4.3's links are amber, not green as the design's row says: neither app proves itself to a connector yet
    (level 0, `legacy`) and both wires are plain TCP off this machine (`plain`), which 13.16.2 lights amber; green waits on
    each app answering LINK (and, for the line wire, on TLS). "Both VTs named" is read as the VT naming each link's clip in
    turn, the frame carrying one VT.
  - **Finding, for the owners (PlayMap's early STATE counted malformed)**, named here and asserted by no row until SW22.11p: PlayMap's link
    also carries the `malformed` flag ("lines it could not read") from its first moment. PlayMap's TCP wire says its STATE right after `HELLO`, before the proof (`WireSession`, not
    strict: its `ws` channel holds the STATE until the proof), and Stagewatch's core counts every message heard during the
    handshake as malformed (13.6.3's "discarded and counted", `PeerLinkConnector.Hear`), so every level-0 line-wire link to
    PlayMap says it could not read lines it read whole. Whether an early STATE is counted apart from a malformed line
    (Stagewatch's core and SHOWBUS's §13.14 words) or PlayMap holds it until the proof (as its strict channel does) is the two
    owners' call. *Closed (SW22.11p):* the owners decided on 2026-11-14 that PlayMap holds it ("PlayMap changes: hold the STATE
    until the proof"), and Mapper's fix batch fix-wire-state-after-proof (cb9be004, its TCP line wire greets an unpaired connection
    only after `OK paired`), with fix-wire-greeting-after-handshake behind it (031c9a3, a connection paired at HELLO greeted only
    once a dialler's handshake ends), is the lane's PlayMap pin; row S4.2 now holds every read of the link, its first through the
    settled pause and the refused GO, to no `malformed` flag and a malformed count of 0. Stagewatch's core and SHOWBUS stay as
    written.
  - Not read yet: S6.3's `link:stage-left` (a playout link to PlayMap red while it is gone), which needs the room's rig to run
    a playout link; a cue (`--cue`) against the real apps; the TLS carrier to PlayMap.
- **Interop rows that wait on another app.** Each is named here and not in the lane, which holds only rows that pass:
  - S2.2 and S2.5 (AGMessage's context reaching the rig, and AGMessage reading the rig's) are AGMessage's rows (SW-INT-AG):
    they come with the lane giving AGMessage a key of its own (0.5.0 posts no context without one). *Since then (E5.4):* the lane
    gives it one and S2.2 is in it; S2.5 is not.
  - *Since 2.21 (SW21.9):* the show laptop runs the rig on its Show Bus with node keys for Patterns and PlayMap, and S1c.3
    watches it for two minutes with every app linked and the laptop's addresses never counted; the offline laptop is a
    topology of its own (`offline`, its loopback alone), where S1b.1 links every pair at 127.0.0.1; and S7.4 on all three
    reads that no row counted an address and neither lockout table counts one at the end. F1 (a missing PIN counted) was
    fixed in 2.18's SW18.2: a request with no credential is not a guess.
  - S6.4 (Patterns killed) and S6.7 (Patterns' cable pulled) wait on PlayMap: at eda7cd4 (the pin then; not run again at
    952940b5, the pin since, whose diff touches no code of PlayMap's Patterns link) its air stays blacked out by a Patterns
    that is gone (`air.blackout` and
    `air.patternsBlackout` still true 22 s after the desk was killed or its cable pulled, the link down and still said
    `paired`), until that Patterns comes back and says otherwise. Whether a gone
    desk's blackout is held or let go is PlayMap's owner's call; the rows assert the design's "let go".
  - S6.2c (AGMessage shows no time while Stagewatch is stuck) waits on AGMessage: its link's pongs keep it fresh through the
    stuck beat, so it stays connected and green with the last time.
  - Discovery on the offline laptop (S1b.2, every app hearing every other with no network) waits on Show Bus 1.4's carrier
    on one machine (spec-1-3's decision 5), which lab line LB-1 measures first.
  - PlayMap proposing to the rig's desk (S3.6) waits on Mapper's PM-P3, PlayMap's assistant on Stagewatch's approval desk,
    after the owner's decision 7.
  - *Since 2.21 (SW21.9):* each headless app's own context items (S8.0) are the LAN matrix's `ownItems`, read in S8.1, and
    none lights red (PlayMap's `machine` is amber: it says no renderer off a display); Patterns' desk and stuck rows (S3.3,
    S3.4, S6.2b), the doors (S6.3, S8.1–S8.4) and S7.3's desk word (a line an app does not list is refused at the rig's
    desk) are in the lane at the pins as they were. S8.1 holds Patterns' and PlayMap's heard and context rows green and
    AGMessage's heard row green; AGMessage's context row stays amber ("no context held") until SW-INT-AG gives it a node
    key, so 'ready for doors' is held on two of the three apps' contexts (*since then (E5.4):* it holds one, and all three rows are
    held green). Not in them: S7.3's AGMessage leg (an approved
    unknown line for AGMessage failed with words) moves to SW-INT-AG under the slip rule (R3), AGMessage holding no key in
    the lane, and this train's S7.3 covers Patterns and PlayMap; S6.3's `link:stage-left` (a playout link to
    PlayMap red while it is gone) waits for a playout link on the room's rig (the VT rows run a rig of their own, SW20.13,
    above), so the doors are configured there by PlayMap's node key; the rows
    decide on the rig's desk over HTTP with the PIN, since the rig's Companion door refuses `peer` and `desk` from another
    machine (May drive other show apps), and read the Companion module's `network_ready` off that door by the module's own
    rule, the module itself not running in the lane.
  - Two behaviours of the apps the lane found and works around, each named here rather than hidden in a driver: (a) S2.7's
    forged context post leaves a red key row on AGMessage's id for 30 s (`PeerContexts.KeepFor`): NetworkPreflight's key
    check by design, where a key refused for a node that takes nothing of its own lights red for its keep time, and so
    any node key can close the doors for 30 s by posting for an unkeyed node that is heard. The lane reads the doors (S8.1)
    before S2.7, and each later doors row waits up to 35 s for the room to be ready before it acts, a precondition and not
    a measured deadline. Whether a refused post for an unkeyed node should light red at all is Stagewatch's to decide with
    SW-INT-AG, when AGMessage holds a key. *Since then (E5.4):* it holds one, so S2.7's refused posts leave its key row amber, not red,
    and no row of the lane reads the red one; the question itself, for any app heard with no key, is still open. (b) Patterns' link to the rig restarts once it learns the rig's room name from
    its hello, so a row that pulls the rig's cable straight after the rig's restart (S6.1b) can catch that restart and read
    Patterns as off; S6.1 now ends only once Patterns follows the rig under its hello's name. That restart is Patterns'
    link's, to be named to its next round.
  - The design's later rows come with the work they read, each added once it passes (the VT rows, S4.1–S4.4, came with 2.20's
    playout links, SW20.13, above): windows on Patterns and the MCP desk rows (S5.1, S3.5, S3.7) with
    2.22's windows for peers, Xvfb, Mesa and Playwright joining the job with them; PlayMap's windows rows (S5.2, S5.3) with
    its PeerLink work; and AGMessage's desk, stuck and re-offer rows and one contract across the four copies (S1.3b, S3.1,
    S3.2, S3.8, S6.5, S7.2) with AGMessage's next releases. A release waits only on the rows in the lane.
- **The suite's timing races (SW21.9m).** Two checks failed once each in 2.21's whole runs on a loaded machine: each read two
  events as ordered that nothing ordered.
  - *Companion's push checks* ("pushed frame, no CONFIG when unchanged", "CONFIG re-sent on config change"). The product was
    wrong: the hub's worker pushing a frame and the client's reader answering `SUBSCRIBE JSON` (or `SNAPSHOT`, `CONFIG`,
    `STATE`) with the newest frame were two unordered writers to one client's queue, so a late push repeated 05:00 and could
    queue an older frame after a newer one, leaving a paused show's deck on a stale time. Both now take the client's frames
    lock: a push no newer (`Seq`) than the last frame queued is dropped; an answer reads the newest frame in the lock, carries
    the CONFIG a JSON subscriber has not had, and SUBSCRIBE turns JSON on in that hold. The two checks were left as they were;
    a new check holds the worker inside its push and fences the order (the moved CONFIG in the answer, no older frame after).
  - *"playout clock: a new connection starts with no sample"* (`PlayoutLinkTests`). The test was wrong: `Live` gave the desk's
    pong 300 ms of real time before the samples were read, and the clock was moved by the redial wait before the link had
    armed it; the link promised neither order. `Live` and the self-gap check now wait on the desk answering the ping stamped
    with that moment's wall clock and the link reading it (`FakeDesk.Answered`, `PingSettled`); each move by a redial or hold
    wait first waits for the wait to be armed (`RedialArmed`; Holds' 200 ms sleep stood for it). A wait whose event never
    comes fails as a check of its own.
  - *Found by the sweep, same shape:* OSC feedback sent its first full frame from the resolving thread beside the hub's
    worker, outside its lock, so an older frame could land after a newer; it now sends under the lock, only a newer `Seq`
    (the product was wrong). The playout scenario's per-second pong waits after the 32 silent commands ignored a 2 s bound;
    they now fold into its check. DeskWireTests' peer HTTP checks sent their first line beside a stand-in PlayMap started on
    `Task.Run`, before its first ask, and the desk rightly refused a line for an app that had not asked (four checks failed
    once under load here); the test was wrong and now waits on the desk's recorded ask (`LastCollect`).
  - *Read and left:* the WebSocket push (one sender per socket, reading the newest frame when woken); the WebSocket and OSC
    feedback checks in Program.cs, `CompanionV2Tests` and DeskWireTests' Companion lines (each reads past a repeat or reads
    after its first frame); `WebV2Tests` (reads wait on the frame with `WaitFor`/`WaitForAfter`); `ShowBusTests`,
    `PlayoutGateTests` and `WindowTests` (one publish before any client, read back from `Latest`); `PlayoutTlsTests` and
    the scenarios' S11 steps (absence checks; pongs off, timers fire inside `Advance`); the flapping check's 50 ms ping
    wait (a miss moves the clock 250 ms more, the count stays); the redial moves in PlayoutDirectorTests and the scenarios
    (already wait on the armed timer); tests/e2e (waits on frames and events). Left for a later unit: checks that sleep a
    while before reading a command's effect (Companion's verb routing 300 ms, OSC's commands 80 ms, CompanionV2's MESSAGE
    200 ms). *Since then (SW22.11m):* each such sleep named, and those found on the playout, window and grant paths, now waits on
    the effect itself under the suite's deadline helper (`PlayoutLinkTests.Until`, 5 s; the e2e's `until`; the module's `until`):
    - Mended: Program.cs's Companion block, "companion: verbs route through Execute" (waits on the MESSAGE, last of the nine
      lines, landing, since one reader runs a client's lines in order) with "companion: quoted message" and "companion: GOTO
      args"; Program.cs's OSC block, "osc: start" to "osc: still serving after junk" (each waits on its command landing, the
      release and the junk on the command or the refusal after them, since one receive loop reads the packets in order);
      `CompanionV2Tests`, "companion: MESSAGE still works"; the module's "lines waiting for an answer are bounded" (waits on
      every line at the fake Stagewatch, and now reads them as sent); `tests/e2e/desk.e2e.cjs`, "the journal keeps each desk row"
      (waits on the four rows it reads, whole lines only, the journal's writer landing them a moment after the desk acts).
      `PlayoutLinkTests`' "an older desk on another PC is not followed" (waits on its pushed STATE set aside, the second, and the
      older-desk words, then reads that nothing paired, showed or sent AUTH).
    - Read and left, each an absence check, where a sleep is the only honest wait (nothing comes to wait on): `PlayoutCueTests`
      (nothing stood by, sent or held before its moment), `PlayoutLinkTests` (`pastTheWait` before a desk that must hear nothing,
      "a wrong token on this PC is red, held and unread", whose positive parts come from the greeting before the hold it waits on
      and whose 300 ms is for the STATE pushed after the hold, which must not be taken,
      no command sent again after a drop, no redial before its time), `PlayoutTlsTests`, `PeerLinkScenarios.Playout`'s redial
      steps, `WindowGrantTests` ("hear no grants", "never hears a screen's identify or reload"), `PlayoutGateTests` and
      `DeskWireTests`' "nothing refused at the door reached PlayMap" (each after the refusal it waits on), `grants.e2e.cjs` ("said
      once", "a non-holder's link changes nothing", "still not granted"), `cues.e2e.cjs`'s `settle`, and `desk.e2e.cjs`'s pauses
      before a count that must not grow.
    - Left for another unit, not on these paths: Program.cs's WebSocket "control command" (200 ms) and "oversized message"
      (300 ms), Companion's "stuck client" (200 ms before publishing) and "free mode executes nothing" (100 ms, an absence), and
      `PeerLinkScenarios.Receipts`' 429 check (300 ms for the held connections to be taken).
  - Proof: each race was put in by a hook and taken out again (the worker 1 s late, a newer OSC frame between the first
    frame's read and send, the desk's pongs 500 ms late, the redial armed 300 ms late, the stand-in PlayMap's first ask 1 s
    late): the old code failed under each and the mended code passed. Those hooks are gone; besides the new Companion check,
    the existing checks fail only under load. The Companion v2 block and PlayoutLinkTests then ran 20 rounds in a row beside
    a busy loop on every core, and the whole suite four more after the last mend.
- **The agent brief's doctrine line** spoke of one lockout; since 2.19 there are two counts (wrong PINs; wrong view passes).
  *Since then:* the maintainer accepted the drafted words (below), and the brief says so.

### The interop lane in CI — what it does, and the maintainer's actions

- **CI's interop job** (`.github/workflows/ci.yml`, job `interop`) runs on this repository's pushes to main, its tags, its own
  pull requests and its runs by hand. It checks out Patterns, Mapper and AGMessage at the commits `tools/interop/siblings.json`
  pins (with every branch, so the lane sees each pin on one of its repository's branches, as on the bench), runs
  `tools/test.sh interop` with `SW_INTEROP_REQUIRED=1` (a lane that could not run fails the job; the lane first checks its own
  scripts, `tools/interop/selfcheck.py`: pins.py, build.sh at pins and at heads with a stub dotnet, summary.py and publish.py
  on fixtures of their own) and writes the lane's summary to the run (each build, and each topology's rows, the failed ones
  with their words). **A GitHub Release now waits for it** beside the three other jobs.
- **What the run's artifact holds** (`interop-<commit>`, kept 30 days; the heads run's `interop-heads-<run>`, 14 days):
  `tools/interop/publish.py` copies `builds.json` and each topology's `matrix.json` and `matrix.md`, and, only for a topology
  whose sweep (row S7.1) passed in that run, its logs (`run/logs`: each app's output and error, the wires' lines), its captures
  (`run/captures`: what the driver read from the rig's doors) and each app's journals and logs from its home (`*.log`,
  `*.jsonl`, `*.csv`): every one of them was read by that sweep, after the apps stopped and the files each keeps a secret in by
  design were removed, and held none of the run's secrets. A topology stopped before its end (a timeout, a crash: the apps'
  secret files were never removed) or whose sweep found a secret keeps its run on the runner, and the artifact's README and the
  run's summary say so. Never in it: the clones and their builds, the run's secrets folder, an app's settings, keys, recovery
  record or media.
- **The job's reach.** A fork's pull request gets no secret, so the job does not run for one, and the Linux job's summary says
  "interop: not run". The siblings are read with `SIBLINGS_READ_TOKEN`, or without it the job's own read-only token, only in their checkout steps, which keep no
  credential, so no build of a sibling and no app of the lane can read it. On the runner, and only there, the job loads
  `bridge` and `veth` and lifts Ubuntu's AppArmor confinement of unprivileged user namespaces
  (`kernel.apparmor_restrict_unprivileged_userns=0`), as the owner's answer S-interop-ci allows.
- **The nightly heads run** (`.github/workflows/interop-heads.yml`) runs the same lane every night at 03:23 UTC with each
  sibling at the head of its default branch, or, run by hand from the Actions tab, at the branch or full commit named for it
  (`SW_INTEROP_HEADS=1`: `tools/interop/build.sh` holds each head to the pins' rule, pushed, and says how far it is from its
  pin). Its summary is the drift report: each head, how far it is from its pin, and which rows fail there. It gates nothing and
  moves no pin; a red night says the heads no longer run what the pins prove, or the lane could not run there. Today Patterns'
  main has no bench host (it is on the branch its pin is on), so a night at the default branches is red, and GitHub mails the
  maintainer a failure notice each night, until that branch is merged: that red is the drift report, never a green run over
  failed rows (the maintainer can disable the workflow from the Actions tab meanwhile); a run by hand can name the working
  branches. Schedules and runs by hand start only once this file is on the default branch. Measured on the bench (2026-10-26,
  checkouts made as CI makes them): at the default branches the builds stop at Patterns (its main is 1 commit of its own and
  276 of the pin's history away from its pin; PlayMap's main is 8 commits behind its pin; AGMessage's 14 after it), and the
  report says so; at the working branches (Patterns and PlayMap at their pins, AGMessage's 0.5.1 head 11 commits after its pin)
  S6.1, S6.1b and S1c.1 fail, because 0.5.1's link to the rig says `viewing`, not `live`, without a key from the rig.
  AGMessage's pin moves past 0.5.0 only with the lane giving it a key (the rows SW19.13 carries). *Since then (E5.4):* both have
  landed together, at 0.5.1.
- **Only if a sibling turns private: make `SIBLINGS_READ_TOKEN`.** Since 2026-12-22 both workflows read the three repositories,
  which are public, with the job's own read-only token when the secret is not there, so nothing waits for it (the sections below
  that say the job fails until it exists were written before). A private sibling fails its checkout until it is made. On GitHub: Settings → Developer settings → Personal access
  tokens → Fine-grained tokens → Generate new token; resource owner jammin808; repository access "Only select repositories":
  Patterns, Mapper and AGMessage; repository permissions: Contents, read-only (Metadata, read-only, comes with it), nothing
  else; an expiry the maintainer renews (an expired token fails the siblings' checkout steps). Then, in Stagewatch: Settings →
  Secrets and variables → Actions → New repository secret, named `SIBLINGS_READ_TOKEN`.
- **Owner action: the runner change.** The owner's answer S-interop-ci lets the two workflows load `bridge` and `veth` and
  set `kernel.apparmor_restrict_unprivileged_userns=0` on GitHub's hosted runner, which is thrown away after its job: there
  is nothing to change by hand, and the first run (below) shows the step "User namespaces for the lane (this runner only)"
  passing. The change is for a throwaway runner alone. It is a setting of the whole machine and outlives the job, so a
  self-hosted or long-lived runner never takes it from a workflow: moving either workflow's `runs-on` to one removes that
  step first, and that machine's owner decides whether its users get user namespaces (until they do, the lane says "not run"
  there, which `SW_INTEROP_REQUIRED=1` turns into a failure). The bench needs no change: its kernel gives the lane's
  namespaces to its user, and the lane changes no setting of any machine.
- **Owner action: the first run.** CI runs on pushes to main, tags and pull requests, so pushing this branch alone runs
  nothing. Once the token exists, run it by hand on the branch (`gh workflow run ci.yml --ref <branch>`; main's `ci.yml`
  already takes runs by hand, and the run uses the branch's own workflow), or open a pull request from it, and read the run for
  its head commit:
  `gh run watch --exit-status $(gh run list --workflow ci.yml --commit <head commit> --limit 1 --json databaseId -q '.[0].databaseId')`.
  Pushed is not checked. That run is the first time the lane meets a GitHub runner (the sysctl, the bridge and veth, the Node
  AGMessage needs fetched and checked). On the bench the lane passed every row with the siblings checked out as the job checks
  them out (from GitHub, every branch, detached at each pin), so what that run proves is the runner; until it is green the
  workflow is checked with a YAML parser and actionlint only.
- **When the gate starts.** A tag runs the workflow of the commit it names, so a release waits for the interop job from the
  first tag on a commit that carries this job; a tag on an earlier commit (2.19's, if it is made on the commit its section
  names) is released without it.
- **The agent brief's lines** (the owner's answer S-brief: the maintainer writes them, or accepts them as drafted; no unit
  edits the brief). *Done:* the maintainer accepted all four as drafted, the doctrine line in its S-D0 form, and `CLAUDE.md`
  now carries them: the loop's `tools/test.sh interop` line; **Fail closed on the wire** with its two counts kept apart and
  Show Bus §1 rule 5's two carriers for a view pass; the CI paragraph's `interop` job and `interop-heads.yml`; and the
  interop lane's row in *Where things live*.
- **What the job does not do yet.** No NuGet cache: each run restores the three builds' packages afresh (a few minutes). No
  browser: Xvfb, Mesa and Playwright join with the rows that need one. Its actions are named by version, as the rest of
  `ci.yml`, not by commit.

## Playout links and one desk (2.20 and 2.21) — the units, upgrade notes, the release, and what this release did not do

2.20 (Train 3: every link honest from its own end — Stagewatch's playout links to Patterns desks and PlayMap nodes) and 2.21
(Train 4: one desk for every app, one verdict for the room, one report) ship as **one release, 2.21.0**: the owner's answer
S-releases lets two adjacent trains merge from 2.20 on, and 2.20's own last units (the VT rows, SW20.13) waited on Patterns'
Round 94. REMOTE.md's 2.20 and 2.21 sections have every change on the wire (its "2.20 and 2.21" section says where each is and
what each route needs), FEATURES.md says what operators see, and the *Since then* notes in 2.19's list above say, unit by unit,
what each did and what it left. This section is the release's own. **The head these papers land on holds 2.20 and 2.21 and
nothing of 2.22**: no unit of Train 5 (windows for peers, release B of the desk, the rig answering LINK) has started here.

### The units

Each is one commit on this branch (`git log --oneline` names it `2.20 SW20.k: …` or `2.21 SW21.k: …`).

| Unit | Commit | What landed | What it left |
|---|---|---|---|
| SW20.1 | 71cc31a | Playout links as a list: settings schema 2 (at most 8; link `patterns` the 2.17 keys' mirror), `PlayoutCue` on running-order items, the `playout` verb, `JournalKind.Playout`, timed clock samples | the gate, dialling by transport and node, and every reader: later units of 2.20 |
| SW20.2 | 080112a | `PlayoutGate`: who may drive another app's air, at the OSC, Companion TCP, HTTP, WebSocket and MCP doors (**May drive playout**); an AI's playout line always a proposal | — |
| SW20.3 | 8484dcf | Find hears PlayMap's hello; 13.6.8's proof; words each peer reads back; a STATE past 256 KiB read in part and shown amber | its counts' readers (SW20.4a, SW20.5) |
| SW20.4a | 42c6ad8 | The link on the PeerLink core at level 0: `s<n>-<inst>` ids, 32 in flight, 13.12.3's outcomes, matched pongs, a jittered redial | LINK is offered by no link (SW23.1) |
| SW20.4b | 37be730 | Each connection's writer lane; a refused proof's hold kept across a restart (`playout-links.json`); the show log's rows; `PatternsLink` retired | *Link again now* (13.16.6) is on no surface |
| SW20.5 | af5c7d6 | The link set and `PlayoutDirector` (desk and rig): local refusals from the peer's own facts, a receipt the peer's answer completes (`final` follow-up), the effect looked for in STATE, every reader of a link's record; rig `--playout` | an AI's line is a desk proposal, never handed to the peer's own approvals |
| SW20.6 | 2ac9cf3 | PlayMap over pinned TLS (`playmap.lines.v1` on its `https` door); any pin dials TLS only; a changed certificate trusted only by 8+ hex typed on the desk | nothing on the desk forgets a pin |
| SW20.7 | 308ca94 | Running-order cues and a GO at one instant on a fit clock (`together`, `INDEX`, `CUE LIST`); rig `--cue` | no real PlayMap or Patterns has run a cue; a Patterns GO is never timed until its wire offers TLS |
| SW20.8 | 532569a | HTTP triggers authenticate: a secret goes only to this PC or a pinned HTTPS server, with a request id, and the answer is read | a trigger target's certificate is trusted from the status line, not Settings |
| SW20.9 | 1dc5ff8 | A body over 64 KiB is `413` with its size, drained so its sender reads it; an unreadable `Content-Length` is `400` | a chunked body with no length is still read as none; 1 MiB and 10 s are the design's, not measured |
| SW20.10 | b256a9f | The rig's message signals (`refs.messageId`, the frame's `messageAck`, `ack`), `message.e2e.cjs` | what a show app may put on the stage (its urgency and flash) |
| SW20.11 | 51c2dfb | The desk for playout (PC work): Settings → Playout links, May drive playout, trigger secrets, the cue editor, the VT chip's and running-order rows' menus, Help | none of it walked; *Cue playout now* and *GO playout now* have no grammar form |
| SW20.12 | 355f5c9 | The Companion module drives the playout links: three actions, `vt_link`, every press's answer read back | no deck has loaded the definitions; GO and cue take ids typed, not picked |
| SW20.13 | b49dd8d | The VT rows against the real apps (S4.1–S4.4); the rig's own token per link and its `links` line | Patterns' pin stays at round 91 (below); no cue and no TLS carrier against the real apps |
| SW21.1 | 057e918 | The verb table: a line rated by whole forms of a verified table, in bounded steps; `PeerContexts` the one home of the reader's numbers | three PlayMap lines rate review where PlayMap says high, until its context lists its written-in rows (its PM-0) |
| SW21.2 | 5490c89 | The desk's rules: run-tagged ids (`p<n>-<run>`), lines refused never cut (2048), the desk's own `from` refused, a target's self-raise, each target's last collect | — |
| SW21.3 | 14b3b2f | The desk as one service: `DeskService`, `CommandRisk.Of` in Core, the shared-approve tick, the receipt stack, the desk's own journal rows (`JournalKind.Desk`) | — |
| SW21.4 | 838d04c | `peer <app> <line>` and `desk approve\|reject` on HTTP and a WebSocket, with receipts (`refs.sharedProposal`); the list renamed **May drive other show apps**; `GET /api/help` the grammar people read (`PersonHelp`) | Companion TCP and OSC refuse both (release B) |
| SW21.5 | 972b8c7 | The desk's readers: the operator frame's `desk`, config `peers`, the context's `collects`, the Showcaller page's panel | the page shows the oldest proposal only; the module reads neither field |
| SW21.6 | 53ddbf0 | The desk's door (PC work): the Show network row's menu and … button, the send dialog with live risk, greyed approvals, help | none of it walked |
| SW21.7 | ab474da | One report: verified peers' lines with their node, own time and road; every desk decision; `network.csv` | MCP's `get_report` and the module's report give html or csv only; the desk has no button for `network.csv` |
| SW21.8 | 3efd401 | One preflight: ready for doors, with a reason per node, on every door; the rig's | the `desk` check; window grants as configured nodes |
| SW21.9 | ce8efad | The lane's desk, stuck and doors rows; the show laptop on the Show Bus; the offline laptop | S3.5 and S3.7 (release B's MCP target), S3.1, S3.2 and S3.8 (AGMessage's key) |
| SW21.9m | 7c8b738 | A mends unit 2.21 added: the suite's timing races mended at their cause, and two product races its sweep found — Companion's two writers to one client's queue, OSC feedback's first frame | checks that sleep before reading a command's effect |
| merge | b6f454e | The default branch's lockout fix: a valid key's request clears no count | — |

### Upgrade notes

- **Settings move to schema 2, and a rollback keeps link `patterns` only.** The 2.17 *Patterns video* settings become playout link
  `patterns` (the same host, port, token and next-on-end), and a 2.21 save still writes the 2.17 keys as that link's mirror. A
  Stagewatch older than 2.20 reads only those keys: its next save drops the other playout links, a rule's trigger secret and
  the May drive other show apps list, and a show file it saves keeps no running-order cue (`playout` on an item). Started again
  on 2.21, link `patterns` takes what the older one wrote, its keys winning where they differ from the mirror; the rest is set
  up again. The playout links' holds and pins (`playout-links.json`) and the trigger targets' pins (`trigger-pins.json`) sit
  beside the settings, and an older Stagewatch ignores both.
- **Another app's air is driven only by someone who proves it.** `playout` and `patterns` over OSC or Companion TCP from another
  machine are refused until its address is listed in **Settings → Remote → May drive other show apps** (`remote.playoutFrom`);
  over HTTP or a WebSocket with no PIN set, likewise unless it brings a control key; an AI's line is always a proposal, even with
  agents allowed to act directly. A vMix, Stream Deck or Companion button on another PC that drove Patterns stops until it is
  listed (REMOTE.md, "Who may drive another app's air").
- **A Patterns pause or stop the desk would refuse is refused here first**, in Patterns' words and with nothing sent: a playlist
  item's or a stinger's clip, until that desk's `video.pausable` / `video.stoppable` say otherwise (Patterns' Round 94 sends them).
- **HTTP triggers with a secret** go only to this PC or over HTTPS to a certificate trusted on the desk: a rule with one aimed at
  plain HTTP on another machine cannot be saved and is refused as it fires. A `?pin=` in an address still works, with a warning.
- **Bodies over 64 KiB** are answered `413` with their size (they closed the connection before), and a `Content-Length` that is not
  one decimal number `400`.
- **The approval desk.** Proposal ids carry the desk's run (`p17-k3m9`), and an id of an earlier run is `404`, never another
  proposal; a line over 2048 characters, or one holding a control or invisible character, a key, a window's address or a filled
  secret, is refused `400` where 2.20 cut it at 400 characters; a proposal posted with an MCP key, or naming the desk's own kind or
  id as its `from`, is `403`; an unticked step is never approved; nothing is approved for an app that has not collected in 15 s
  (it stays pending, and says why). The desk's decisions are rows of their own in the show log and the report.
- **The list May drive playout is named May drive other show apps**; the settings file's `remote.playoutFrom` is unchanged.
- **A valid key no longer clears the wrong-PIN count** (the lockout fix merged with 2.21): five wrong PINs from a browser on the show
  PC hold that PC's keyed apps off Stagewatch for the rest of the minute (2.18's notes above say how).
- **New fields at the ends of old objects**: the operator frame ends with `desk`, then `network`; `/api/config` and Companion's
  `CONFIG` end with `playoutLinks`, then `peers`; the frame's `playout` row ends with `link` and `node`; the context's `peers`
  rows end with `collects`; a receipt may carry `refs.sharedProposal`, a string. No public frame carries `desk` or `network`.

### The release (the maintainer's, on the PC)

```pwsh
pwsh tools\smoke.ps1                                           # the PC checks below
pwsh tools\release.ps1 -Version 2.21.0 -ModuleVersion 2.21.0   # app, module, installer and release date move together
```

The tree's versions still read 2.16.0 (`src/Timer.App/Timer.App.csproj`, `companion-module/package.json`): no release has been
made since 2.16, and nothing here bumps a version or makes a tag. By the owner's answers, 2.18 and 2.19 are each released first,
on their own last commits as their sections above say (and 2.17 before them if it goes on its own); 2.20 has no release of its
own, and 2.21.0, released from the commit that carries this section, carries both trains. The Companion module changed in both
(2.20's playout actions, 2.21's ready-for-doors variables, feedback and preset) and takes 2.21.0 with the app. A tag waits for
CI's interop job beside the other jobs (the owner's answer S-interop-gate), and that job fails at its first step until the
maintainer makes `SIBLINGS_READ_TOKEN` (*The interop lane in CI*, above).

**The PC checks** (`pwsh tools\smoke.ps1`): none of the desk's 2.20 or 2.21 work has been seen in the running app. UiSmoke's checks
for it compile here and were never run: SW20.11's (the playout links list, the cue editor, the running-order rows' menus, the VT
chip's), SW21.3's (an unticked shared proposal stays pending), SW21.6's (the Show network row's menu, the send dialog and the greyed
Approve) and SW21.8's (the Show network header's verdict and
*Copy the preflight*). The six Windows-only checks of the suite (`Bench.OnWindows`) run only there: the temp fence's file held by
another handle, the machine id (WMI), report file names, the Slides agent's real loop (PowerPoint), a trigger secret protected at
rest (DPAPI), and a crafted master licence file rejected. A deck loading the module's playout actions in Companion itself is the
maintainer's too.

### What this release did not do

- **Never seen running: every WPF desk walk-through** — SW20.11's Settings (Playout links, May drive other show apps, trigger
  secrets), cue editor and row and VT chip menus; SW21.3's Copilot words for an unticked or refused approval; SW21.6's door (the
  Show network row's menu and … button, the send dialog, the greyed Approve); SW21.8's header verdict, its tooltip and *Copy the
  preflight*. WPF compiles on Linux and is never claimed as seen; `pwsh tools\smoke.ps1`, the six Windows-only checks and the
  release itself (`tools\release.ps1` on the PC) are the maintainer's and were not run here.
- **What the interop lane proves, and what it does not.** At the pins this release was cut with — Patterns 5a8ad8f8 (its round
  91's papers, Round 91.6), PlayMap 952940b5, AGMessage d0e39617 (0.5.0) — the real apps passed every row in the lane on this
  bench: 32 on the LAN, 5 on the show laptop, 3 on the offline laptop. They hold discovery, contexts both ways under each app's
  own key, the rig's verdict on PlayMap's node link, Stagewatch's playout links driving the real Patterns bench and PlayMap
  engine (S4.1–S4.4) with PlayMap following Patterns (S4.5), the desk's rows (S3.3, S3.4, S7.3), the stuck rows (S6.2a, S6.2b),
  the doors (S6.3, S8.1–S8.4), loss and recovery (S6.1, S6.1b), nobody counted toward a lockout (S7.4) and no secret anywhere a
  run keeps (S7.1). Those LAN rows proved against Patterns at round 91's pin, not a newer Patterns: from its Round 93.2 Patterns'
  desk holds its node key from a Stagewatch on another machine until that Stagewatch proves itself or a person presses Trust
  beside its fingerprint, and neither the bench nor the rig could stand in for that press then. *Since then (2.22, SW22.4p):*
  the pins are the siblings' pushed heads and the lane stands in for the person's press; what it proves there is in "The lane at
  the siblings' heads (SW22.4p)" under 2.22 below. Not proved: AGMessage's
  keyed rows (S2.2, *in the lane since E5.4*, S2.5, S3.1, S3.2, S3.8 and S7.3's AGMessage leg, SW-INT-AG), PlayMap letting go of a gone Patterns' blackout
  (S6.4, S6.7) and AGMessage's stuck row (S6.2c), each waiting on its app; discovery with no network (S1b.2, Show Bus 1.4); PlayMap
  proposing (S3.6); windows (S5.*) and the MCP desk rows (S3.5, S3.7), which are 2.22's; a cue, or the TLS carrier, against a real
  app; and anything of Windows, a GPU, a real display or a real network: the lane runs on one Linux kernel. CI's interop job has
  not run on GitHub yet (it needs the token above); what it proves is what the bench run proves, at the same pins.
- **Release B waits for 2.22** (Train 5: SW22.8–SW22.10). Release A, this one, gives a person the desk — `peer` and `desk` on the
  doors that prove a person (HTTP and a WebSocket, with the PIN or a control key), the readers, the door on the desk, the rules
  and the matcher. Release B hands the same desk to the doors that carry no credential and to models: Companion TCP and OSC
  through the gate with an `ACCESS` line per connection and the module's `peer_line`, `desk_approve` and `desk_reject` (SW22.8);
  the copilot planning steps for other apps, a person deciding each (SW22.9); and MCP's `run_command` target, a string
  `get_proposal` and `get_context` for a peer (SW22.10). It waits because the plan of record splits the two (cross-app-proposals
  decision 18): a model's view of another app is governed by need — its verb heads first (2,840 bytes for PlayMap), its whole
  table (199 rows, 32,843 bytes) only when the request names it — and a door that carries no credential needs the gate's address
  rule and the deck's own answer before it may send another app a line; and a train's release closes before the next train's
  units start (rule R1), so release B is Train 5's. Until then those doors refuse both verbs in words, and the copilot and MCP
  never see them (`Help` leaves them out). The lane's S3.5 and S3.7 move with it (SW22.11). *Since then (SW22.8):* Companion TCP
  and OSC take both from this PC or a listed address, with the `ACCESS` line and the module's actions (2.22 below). *Since then
  (SW22.9):* the copilot plans steps for other apps, each sent through this desk once a person runs the plan (2.22 below). *Since
  then (SW22.10):* MCP's `run_command` takes a `target`, always a pending proposal a person decides; `get_proposal` takes a string
  id and `get_context` a `peer` (2.22 below).
- **Words owed to the contract.** Show Bus 1.3 §3 words `refs` as naming what was made "by number"; 2.21's receipts carry
  `refs.sharedProposal` as a string. 1.3 is final and its body hash-pinned, so the words are asked of Show Bus 1.4's edit, not
  made here. The contract's Landed line now names Patterns' and PlayMap's copies of 1.3, which hold the master (`bash
  tools/showbus-copies.sh`); AGMessage's 1.3 copy has not landed.
- **The agent brief's lines** that name `Copilot.Classify` as a new command's risk (the table is `CommandRisk.Of` now) and would
  name `PersonHelp` are the maintainer's to change.
- **Left as named in the units' entries above**, among them: G20's notice as a trigger action of its own (a Command trigger's `peer
  agmessage notice <text>` sends it today); G49's *Link all* (declined by the owner for now); the preflight's `desk` check; the
  AI's facts without `collects`; `network.csv` on MCP, the module and a desk button; the copilot still cutting its own steps at 400
  characters (release B; *since then (SW22.9):* refused whole over 2048, never cut); Find still listening on Patterns' 9700 beacon; and the asks of Patterns and AGMessage (an `APPLY` title
  without invisible characters and a refused proposal settled; a 2048-character line and invisible characters left out) and the
  finding for PlayMap's and Stagewatch's owners (an early STATE counted malformed; *closed since (SW22.11p)* by PlayMap holding its
  greeting STATE until the proof, read by row S4.2 at Mapper 031c9a3).

## Show apps prove themselves, windows travel to show apps, and every door proposes (2.22) — the units, upgrade notes, the release, and what this release did not do

2.22 is Train 5's release: Stagewatch's `/ws` speaks LINK (Show Bus 13.6), so a show app proves its node key without sending
it; a Stagewatch window is granted to one named show app's key-verified link and held there (Patterns shows it from its air;
PlayMap is told to draw one, which its own later unit does); and release B of the one desk reaches the doors that carry no credential (Companion TCP and OSC),
the copilot and MCP, each line for another app a person's decision. It ships as **2.22.0**, a release of its own: 2.20 and 2.21
went out together as 2.21.0, cut on d311de8, and no unit of 2.22 started before that head (rule R1). REMOTE.md's 2.22 section
has every change on the wire (its first table says where each is), FEATURES.md what operators see, COMPANION.md the deck's side
and NODES.md what a show app dials. Patterns' half of the train is its Round 96 (its Stagewatch link speaks LINK and proves
itself; a granted Stagewatch window staged and shown from its air), closed at fb56b4e and pinned by the lane; Patterns' Round 97
(PlayMap known on Patterns as a Show Bus node device) is under way in its own tree, and nothing of 2.22 waits on it.

### The units

Each is one commit on this branch (`git log --oneline` names it `2.22 SW22.k: …`), in the order they landed. *Each unit's notes*,
below, has what each did and left in its own words, as written when it landed.

| Unit | Commit | What landed | What it left |
|---|---|---|---|
| SW22.1a | 22109d2 | `/ws` accepts LINK on a `link=` socket: the offer first, the verdict with the server's proof, the link's id and level 1, refusal classes, its own wrong-proof table per (address, kid), `Host` and `Origin` held for a plain socket, four unfinished sockets per address | S on side calls, a key seen in clear (SW22.1b); `final`, receipts, `lateMs` (SW22.1c); the open answer (13.6.7) |
| SW22.1b | 1958220 | S speaks for its key on the side calls (13.7.1); a key seen in clear marked, saved and shown (13.6.9); live revocation ends S; S18, a first LINK whose key may not speak for its id, refused class `binding` | the desk, context and AI facts reading the wrong-proof table |
| SW22.3 | 99373fb | Grants in Core: `window grant <window> <app>` and `window withdraw`, kept with the windows (at most 4), `revoke` renewing every grant's pass, the self-ask fence on a proposal, loading's repairs | no app heard yet, delivery, the door rule: SW22.4–SW22.6 |
| SW22.4 | 536e59b | Grants reach only the app's own key-verified link (`can=`, `grants`, `window-assign` / `window-end` / `window-identify`, `grants-seen`, `window-shown`); a grant address that stops working ends black; `/api/windows`' `drawn` and `grants`; the viewer table bounded at 320 | no tombstone for a dead grant address (D15); per-turn costs unmeasured |
| SW22.1c | ceabf3d | A LINK verdict names `final` and `receipts`: one follow-up for every accepted command, `lateMs`, the receipts record per connector (and per Companion address), `RECEIPTS`; a control key's LINK operates; the 65th connection hears 429 in words | `stuck` not offered (no measured stall); the reply bound (`link.replies.max`); a side call's `X-Request-Id` unrecorded |
| SW22.2 | 1c601df | Windows in the context: the timer `feeds` a window only while it shows a page, no link to a health item, thirteen command rows in §6's notation, 12.10's placement claims from a key-posted holder's context; the copilot's window facts and each app's `can` | §6 P4's `serves` row per holder is not published |
| SW22.4p | f05ebd2 | The lane at the siblings' pushed heads (Patterns d707925, PlayMap 783319e), the lane standing in for a person's Trust press; S1.5 read by Patterns' contract; PM-11's `follows` rows | Patterns at level 1, PlayMap's timer row, AGMessage 0.6.0 |
| SW22.5 | bdc75e7 | Window lights and words over viewers, grants and claims; the operator frame's `windows`; grants made at the desk (Screens' Granted to column, Grant to ▸ / Withdraw ▸, Grant…, the Show network row's Grant a window ▸); a grant a person's act at every door; loading's repairs said and written back | the WPF desk compiled, never seen |
| SW22.6 | 51f964f | The rig hears the show apps for a grant as the desk does, builds the window items, keeps grants in `--state`; `grants.e2e.cjs` end to end | `--state` owner-only (SW22.11m) |
| SW22.7 | 1fbdeb2 | The Companion module reads the frame's `windows`: `window_state`, `window_holding`, `windows_open`, `windows_attention`, the `window_grant` action and presets; a grant's answer on the log | its grant press refused until SW22.8; Companion itself has not loaded the definitions |
| SW22.8 | e383d19 | Release B's doors: `peer` and `desk` over Companion TCP and OSC from this PC or a listed address; a deck's window grant asked of the operator, approved only by a person who proved it; `ACCESS`; the module's desk actions, variables and feedbacks | a decision later than 30 s reaches the desk, not the deck's log; OSC's door has no e2e |
| SW22.9 | 7adf405 | The copilot plans steps for other apps: a step's target by id, verbs given in two passes within a budget, each step kept only when its app's verified table lists it, run through this desk with a re-rating at the press and as it goes; no step cut, a line over 2048 characters dropped whole | the Copilot window's new parts compiled, never seen; no model asked |
| SW22.10 | 53023da | MCP proposes to other apps: `run_command`'s `target` always a pending proposal from the agent, behind the air line's sender gate; a string `get_proposal`; `get_context`'s `peer`, verified contexts only | an agent's refusals write no journal row |
| SW22.11m | 7350580 | A mends unit: the rig's `--state` owner-only (`AtomicFile` `ownerOnly`), a press pushed out of the module's 64 waiting lines settled as `unheard`, sleeps on the playout, window and grant paths waited on their effect | the absence checks a sleep is the only honest wait for, named |
| SW22.11 | 15f7fc4 | The lane at Patterns' Round 96 (fb56b4e): the proved `/ws` pair (S0.2), a wrong proof from another machine (S2.8), live revocation through the rig's new `revoke` line (S2.9), a window granted to Patterns (S5.1), MCP to PlayMap (S3.5, S3.7), the stuck rig (S6.2a/b) | the verdict's scope word (held, below); S5.1w, S5.2, S5.3, S6.2c; Patterns asking for a window itself |
| SW22.11p | 3a43ca0 | The lane at PlayMap's fixed wire (Mapper 031c9a3): S4.2 and S4.3 hold the line-wire link to no `malformed` flag and a count of 0 in every read | the paired-at-HELLO path is read by no row |

Between them, three commits of the plan folder only (`Papers: …`, `docs/ecosystem/`): the resume guide at the owner's pause of
2026-11-12, the pause lifted and the owner's answers of 2026-11-14 (PlayMap holds its greeting STATE until the proof, and holds it
for connections trusted at HELLO too).

### Upgrade notes

- **A key sent in clear from another machine is marked.** From 2.22 an API key in force that arrives with no TLS from another
  machine (a bearer key, `X-Stagewatch-Pin` or `?pin=`) is marked *seen in clear* the first time: its Settings → Remote row says
  `seen in clear from <address> … — replace this key`, the show log says it once, and the context carries an amber `key:<id>`
  item until the key is replaced; such a key gets no window grant. The request is still answered as before, and amber never
  closes the doors. A show app on another PC that sends its key over plain HTTP today is marked on its first request after the
  upgrade: revoke the key, make a new one, turn HTTPS on and give the app the new key, or have the app prove its key with LINK.
- **Settings gain fields at the ends of old entries**: each window's `grants` (`remote.windows[].grants`) and each key's
  `clearSeen` and `clearFrom`. A Stagewatch older than 2.22 ignores them and its next save drops them: rolled back, the windows lose
  their grants (each app's held page goes black by Show Bus 12.9 and its grant address stops) and a key marked seen in clear reads
  clean again, so revoke a marked key rather than roll back over it. Show files carry no grant in any version.
- **`window revoke` renews every grant's address too**, and `window delete` ends the window's grants; the apps holding them hear
  the new address or the end on their own links.
- **Every accepted command now hears its `final`.** A WebSocket or Companion client that sent an id and was answered `accepted`
  (the show thread did not run it within `receipt.deadline.ms`) gets one follow-up with the same id and `"final":true` within
  `receipt.final.ms` (30 s); 2.21 sent one only for a command waiting on another app. A receipt may end with `lateMs`. An id of
  13.12.1's shape sent again on a LINK-verified link, or from the same Companion address, is answered from the record with
  `"repeat":true` and not run twice.
- **Companion TCP's `SUBSCRIBE JSON` hears `ACCESS {json}` first**, before the first `CONFIG`, and again when the operator's list
  changes what it says. A client that does not know the line should skip it, as it skips any unknown one.
- **`peer` and `desk` over Companion TCP and OSC** now pass from this PC or an address in May drive other show apps (2.21 refused
  both there); a `window grant` from those doors waits on the desk as a proposal and is never made by the press.
- **A window grant is approved only by a person who proved it**: the desk, or `desk approve` over HTTP or a WebSocket with the
  PIN or a control key. With no PIN set, an approval of a window grant on an address alone is refused in words, as a deck's is.
- **The 65th connection at once hears `429`** with `Retry-After: 5` and why, where it was closed unanswered.
- **New fields at the ends of old objects**: the operator frame ends with `windows` while there is a window (after `desk` and
  `network`); `/api/windows`' rows end with `drawn` and `grants`; a LINK verdict is §7.1's with `proof`, `lid`, `level`, `can`,
  `inst` and `beatMs` after it; the context's commands are thirteen rows in §6's notation beside each playout link's, and its links include `timer -feeds->
  window:<name>`; the copilot's `other_apps` rows end with `id`, `can`, `collects`, `verbs_verified` and `verb_heads`. No public
  frame carries `windows`, and no list, frame, context, journal row or log line carries a grant's address.
- **The copilot keeps a long step whole**: a Stagewatch step is no longer cut at 400 characters, and any step over 2048 is
  dropped whole with its words.
- **The rig's `--state` is owner-only** (0600, narrowed at load if it was wider); it holds the windows' and grants' addresses.

### The release (the maintainer's, on the PC)

```pwsh
pwsh tools\smoke.ps1                                           # the PC checks below
pwsh tools\release.ps1 -Version 2.22.0 -ModuleVersion 2.22.0   # app, module, installer and release date move together
```

The tree's versions still read 2.16.0 (`src/Timer.App/Timer.App.csproj`, `companion-module/package.json`); nothing here bumps a
version or makes a tag, and the release is cut on the PC, not here. By the owner's answers the releases go in order: 2.18 and 2.19
each on their own last commits (and 2.17 before them if it goes on its own), 2.21.0 on d311de8 carrying 2.20, then 2.22.0 from
the commit that carries this section. The Companion module changed (the window keys, the desk keys, `ACCESS`, `unheard`) and
takes 2.22.0 with the app. A tag waits for CI's interop job beside the other jobs (the owner's answer S-interop-gate), at the pins
`tools/interop/siblings.json` holds for this release — Patterns fb56b4e (its Round 96), Mapper 031c9a3 (PlayMap's two wire fix
batches), AGMessage d0e3961 (0.5.0) — and that job fails at its first step until the maintainer makes `SIBLINGS_READ_TOKEN`
(*The interop lane in CI*, above).

**The PC checks** (`pwsh tools\smoke.ps1`): none of the desk's 2.22 work has been seen in the running app. UiSmoke's checks for
it compile here and were never run: SW22.5's (the Screens window's Granted to column, Grant to ▸ and Withdraw ▸ on right-click,
the Grant… button, and the Show network row's entries with Grant a window ▸). The suite's seven Windows-only checks
(`Bench.OnWindows`) run only there: the temp fence's file held by another handle, the machine id (WMI), report file names, the
Slides agent's real loop (PowerPoint), a trigger secret protected at rest (DPAPI), a crafted master licence file rejected, and,
new in 2.22 (SW22.11m), an owner-only file and its backup written whole on Windows. Companion itself loading the module's new
definitions (the window and desk actions, feedbacks, variables and presets, `ACCESS` greying the desk keys) is the maintainer's
too.

### What this release did not do

- **Never seen running: every WPF desk walk-through of 2.22** — SW22.1b's Settings key row (`seen in clear … — replace this key`)
  and status line; SW22.1c's receipts path on the desk (`MainViewModel.Receipts.cs`, a late command's journal row); SW22.5's
  window lights and grants (the Screens window's Granted to column with its shapes, Grant to ▸ / Withdraw ▸, Grant…, the Show
  network row's Grant a window ▸, the help tip, the took rows and loading's repairs on the status line); SW22.8's desk branch for
  a deck's grant (`ApplyWindowCommand`), its help tips and the Copilot list naming a deck's grant; SW22.9's → <app> line, the grey
  Run with its words, a re-rated and unticked step and the "later" outcome; SW22.10's "AI agent (MCP) → <app>" item. WPF compiles
  on Linux and is never claimed as seen; `pwsh tools\smoke.ps1`, the seven Windows-only checks, Companion loading the module's new
  definitions and the release itself (`tools\release.ps1 -Version 2.22.0 -ModuleVersion 2.22.0` on the PC) are the maintainer's
  and were not run here.
- **Declined by the owner for now (owner answer X-declines, all six declined):**
  - **G46, a peer's page in a window.** A Stagewatch window shows only its own Stagewatch's pages (windows-for-peers D18):
    `ValidPath` and `CanShow` refuse any address that is not a path on this Stagewatch, the window page frames only itself, and
    its shell fails a page that is not Stagewatch's. Nothing in 2.22 opens that; the peers have little such a window could carry
    yet (PlayMap serves no viewable page; Patterns' multiview would need its own pairing).
  - **G49's *Link all*.** No flow mints a node key per heard app and hands it over a pinned link after a click per node: each app
    is still given a node key of its own in Settings → Remote, and the Show network says which key speaks for which app (LINK
    now proves that key without sending it). 2.21's ready for doors and its one report answer G49's other two parts.
  - The other four (G19's proposal picker, G33's `WEB OPEN`/`WEB TYPE`, G34's assistant-proposable link and G21's crew-key `ACK`
    policy) are declined in the same answer; none was a 2.22 unit (G21's is under 2.18 above).
- **An HTTP read of a show app's grants.** A show app learns its grants only on its own key-verified node link (`grants`, the draw
  messages); no `GET` route answers them to an app, and `/api/windows` lists them for the operator with no address. The design
  named it for later; nothing asks for it yet.
- **The owner's answers of 2026-11-14, and what landed of them.** PlayMap holds its greeting STATE until the proof ("PlayMap
  changes: hold the STATE until the proof"), and holds it for connections it trusts at HELLO too: Mapper's fix batches
  fix-wire-state-after-proof (cb9be004) and fix-wire-greeting-after-handshake (031c9a3) are pushed, and the row landed — SW22.11p
  pins Mapper at 031c9a3, and S4.2 (and S4.3) hold the line-wire link to no `malformed` flag and a count of 0 in every read,
  which at the old pin would have failed at the first read. No row reads the paired-at-HELLO path the second batch mends (the
  lane's line-wire links to PlayMap pair by proof). Stagewatch's core and SHOWBUS §13.14 stayed as written, as the answer says.
  The light stages keep the cheaper model, and development continued.
- **Choices this release keeps where the design left room** (named by SW22.4 for this unit to keep or change, both kept): a key is
  marked seen in clear whenever it arrives plain from another machine, whether or not this Stagewatch offers TLS (13.6.9's MUST);
  and a draw grant whose key is marked while its link is up ends on that link with `window-end` `withdrawn`, as 12.5 gives such a
  key no draw. **No tombstones, kept:** the black end reaches only a link open when a grant address stopped working; a page that
  reconnects or reloads on a dead address hears the window message's end in words and `GET` answers 404, and the holder draws
  black over either by 12.9. Keeping the black end for a later reconnect needs the page to remember it holds a grant, which is a
  spec note first: asked of Show Bus 1.4, not made here (no measurement this round: a dead address draws one end and stops, so no
  lockout burst has a measured cause).
- **Open findings carried forward**, each with the unit that named it (its notes below):
  - **The verdict's scope word** (SW22.11): Stagewatch's LINK verdict says `node` (§7.1's word, as 13.6.5 reads), where its own kit
    and every 1.3 core rank 13.5.3's ladder (`post`), so Patterns draws a link both ends proved amber, flag `scope`. The next spec
    edit decides between the verdict saying the ladder word on `link=1` and every connector mapping §7.1's words; until then S1.5
    and S1c.3 accept exactly that amber, and the arm goes with the decision.
  - **The rejection's words reach the report alone** (SW22.11): `desk reject <id> <words>` journals the words but hands
    `Approvals.Reject` none, so `GET /api/proposals/<id>`, MCP's `get_proposal` and the context say rejected with no words.
  - **For Patterns' owner: a gone link comes back downgraded** (SW22.11): after the cable, Patterns' record for the same typed
    address settles at level 0, TLS at first use, its key held back and its floor null, against the level-1 floor it kept for the
    rig's id.
  - **No window drawn on a Linux Patterns** (SW22.11): a granted page opens only in WebView2, so S5.1 proves the grant, the staging
    and the ready gate, never a ready window shown from the air (S5.1w: a Windows job or the walk, Patterns' QUALIFICATION row).
  - **A comment's stated order lags** (SW22.11p): `PlayoutLink.Settle`'s summary still says the greeting STATE came before the
    pairing; PlayMap at its pin greets after `OK paired`, and the code takes either order. For a mends unit.
  - **S6.1's one miss, unmeasured** (SW22.11p): one implementer run's wait for the restarted rig saw not every link back within
    20 s; the wait now keeps its last read, so a next miss names the link.
  - **Bounds chosen, not measured**: the 429 path's 16 answers at once and 2 s for a head (SW22.1c), `ACCESS`'s resend with the next
    frame (SW22.8), the per-second rebuild of window facts (SW22.5) and SW22.4's per-turn costs. `stuck` is offered only once a
    measured stall sets `stuckMs`.
  - **Not kept yet** (SW22.1a–c): 13.6.7's open answer (whether a PIN-only Stagewatch may be an open acceptor is the owner's to
    decide), Settings saying with HTTPS off that apps cannot link with keys, the wrong-proof table and LINK counts on the desk, in
    the context and the AI facts, the reply bound and a side call's `X-Request-Id`.
  - **What the lane does not prove yet**: PlayMap drawing and withdrawing a window (S5.2, S5.3, its PM-W), Patterns asking for a
    window itself (`NODES ASK WINDOW`), AGMessage's stuck row (S6.2c) and keyed rows (*since then (E5.4):* S2.2 alone is in it), PlayMap's P3 timer row (*since then (E5.3):* row
    S2.1e reads it), AGMessage 0.6.0 (another session's branch; the pin stays at 0.5.0, *0.5.1 since E5.4*), and anything of Windows, a GPU, a display or a real network.
  - **Words owed to the contract, for Show Bus 1.4's edit**: `refs.sharedProposal` as a string (§3 words refs "by number"), the
    scope word above, and the black end on a later reconnect. AGMessage's copy of 1.3 has not landed, so the Landed line still
    names Stagewatch, Patterns and Mapper.
  - **The agent brief's lines** that name `Copilot.Classify` as a new command's risk (the table is `CommandRisk.Of`) and would name
    `PersonHelp` are the maintainer's to change, as 2.21 said.
  - **Outside the tree:** two stage backups (`/WebServer.cs.bak`, `/WebServer.cs.keep`) and a module test log at the cloud
    container's filesystem root could not be removed from the session; none holds a secret, none is in the repository.

### Each unit's notes: what it did, and what it left

What each unit moved to another, and left, as written when it landed (*since then* marks what a later unit changed):

- **S14, S19 and S20 run at this `/ws` acceptor (SW22.1c).** A LINK that proved a control key now operates, so S14's legs reach
  Stagewatch's own receipts over `/ws` (the scripted peer's side call still sends no `X-Request-Id`, and HTTP answers once, so a side
  call's id is not recorded). The kit's stand-in keeps only S15's reply bound.
- **`stuck` is not in `can`, and no verdict names a `stuckMs` (SW22.1c's choice).** The plan read SW-PL2's `stuck` as the existing
  beat with `stuckMs` 3000; 1.3's own words (13.10.5, §8's Stagewatch row) list `stuck` only once a measured stall of the show thread
  sets `stuckMs`, and Stagewatch has none — measured, then governed. On `/ws` a link hears its show stuck by the beat whatever `can`
  says, so nothing is lost; offering the feature waits for that measurement.
- **The reply bound (`link.replies.max`) is not kept, not scheduled.** Each receipt waits for the socket's one send, which a reader
  stalled 5 s ends; nothing counts the receipts waiting on a connection. Cutting a connection at 256 waits for a measured cause (S15's
  slow reader stays the peer's attack alone).
- **A connection past the 64 hears why before it closes** (13.14): 429, `Retry-After: 5`, in words, at most 16 such answers at once.
  The 16 and the 2 s for a head are bounds this unit chose, not measurements; past them a connection is closed unanswered, as before.
- **Companion TCP keeps the receipts record per client address**, for ids of 13.12.1's shape only: the module's `@c<n>` ids restart
  with its process and would otherwise be answered from an older run's record. Companion TCP proves no connector, so an address is the
  narrowest thing it can key on.
- **The rig's and the desk's late commands share one path** (`ShowReceipts`, Timer.Show): `lateMs` in the receipt, a journal row, and
  the follow-up of a command the show thread had not run within the deadline. The desk's half is compiled here and never seen run; a
  desk walk-through is the maintainer's PC work.
- **The `/ws` record lives as long as the desk's inst.** The desk rebuilds its web server on every Remote settings change (port, bind,
  HTTPS, OSC); it hands each one its one record, so a relinked connector never hears "unknown" for an id this inst ran and a repeat
  never runs twice. A command whose follow-up said unconfirmed (not run within `receipt.final.ms`) is still watched for
  `receipts.kept.ms`: what it came to once it ran is kept for RECEIPTS and repeats, never sent as a second follow-up. A receipt
  that never comes (the show thread went away) settles unconfirmed, so no id stays "running".
- **A control key's LINK is a connector of its own key** (`t:id#kid`): two holders of control keys that name one unheld id keep
  records apart. A node key that speaks for its id keys its record by the id alone.
- **G43 (AGMessage's link reads "connected" on a frame any client gets) needs nothing more from 2.22.** Stagewatch tells a socket
  that names a node (`/ws?node=…&t=…`) what it made of its key before any frame, a refused key included (2.18's node links), and
  SW22.1a/b do the same for a LINK socket. AGMessage 0.5.1 dials as such a node link and marks itself connected, and confirms a
  first-use pin, only on `{"type":"auth","ok":true}` or an authenticated 200 (its `app/lib/nodes.js`). A browser socket that names
  no node still gets the public frame in silence, as a screen should. The gap row is closed by what landed, not by this unit's code.
- **The Companion module's comments lagged** (`companion-module/src/connection.ts` said a `final` follow-up comes only after an
  accepted that waits on another node). Any command the show thread had not run within the deadline gets one too; `parseReceipt`
  reads it either way. *Since then (SW22.7):* the comments say both.
- **Window grants reach their apps (SW22.4); the desk makes them (SW22.5); so does the rig (SW22.6).** The web server delivers
  `grants`, the draw messages and the black end (REMOTE 2.22, windows granted to show apps), and `/api/windows` lists each grant's
  state. The desk and the rig hear the show network's apps for `window grant` (`ShowNetwork.Apps`); the rig builds the window items
  over viewers, grants and claims, ends operator frames with `windows`, journals and logs each grant taken (never an address), keeps
  the grants in `--state` and says each repair of them as it loads. `tests/e2e/grants.e2e.cjs` runs it with two node keys: a page
  grant on Patterns' link (`can=pages`, over this machine's loopback) acknowledged, opened, shown and green; the holder's placement
  claim in the context and the operator frame, a non-holder's identical link placing nothing; the grant's address kept across a
  restart; a draw grant on PlayMap's link (`window-assign`, no address, shown, then behind, `window-identify`, reload refused); revoke
  and withdraw each ending the grant's page in plain black, the app hearing its new address or none, and a real window then loading
  from the same browser; and no grant's address in the rig's standard output or error, a frame, the context or `/api/windows`.
  Left: a §11 proposal approved at the rig names its app by its id alone (as the desk's), held by the unit tests of each half
  (`FindApp(idOnly)`, `DeskOrigin.Proposal`), not by an e2e row; the grant over TLS from another machine, and a key seen in clear,
  are the unit suite's (the rig's e2e runs on one machine's loopback). The rig's `--state` file holds the windows' and the page
  grants' addresses (view passes) in the mode a new file gets, not owner-only as `--secrets-out` and `node.key` are: it is the
  operator's to protect, and writing it owner-only (through `AtomicFile`, its temporary copies and `.bak` too) is open. *Since then
  (SW22.11m):* it is written owner-only. `AtomicFile.Write` takes `ownerOnly`: off Windows the temporary copy is made 0600, so the
  file swapped in over an older 0644 one is 0600, and a backup, where a caller keeps one, is written whole through a 0600
  temporary copy of its own, never copied and then narrowed. The rig keeps no `.bak` (it passes no whole check), so its folder
  holds `--state` and, while a write is under way, its one temporary copy; a `--state` found wider as the rig loads it (an older
  rig's, a person's copy) is narrowed then, not at its next write, and standard error says `state file: narrowed to owner-only`
  with the mode it had. `OwnerOnlyFiles` in the suite reads the mode of the
  temporary copy (while it waits to be swapped in), the file and the backup, each written over a 0644 one; `grants.e2e.cjs` reads
  the rig's `--state` as 0600 with no `.bak` and no wider temporary copy beside it after a grant, after a repair written back over a
  file made 0644, and after a restart over a 0644 file with nothing to repair; the suite's control leg holds that a plain write
  there comes out wider, so the checks prove the flag and not the umask (a umask of 077 fails it by name). On
  Windows the folder's own permissions hold it, as `--secrets-out`'s: the suite's Windows leg (`Bench.OnWindows`) writes owner-only
  there and reads the file and its backup whole with no temporary copy left, and is named, not run, off Windows.
- **Window lights and words (SW22.5, G22, G24).** A window's item is the worst over the viewers ever opened (its own address, each
  page grant, each drawing once it reported; a grant never opened counts for nothing), its words naming the app, then whom it is
  granted to with where each grant stands, then its holders' claims; the Screens window draws the same, with a Granted to column
  (a shape beside each app's words: ■ only for what the app acknowledged, ○ for a grant sent and not yet acknowledged), Grant to ▸ /
  Withdraw ▸ on right-click and a Grant… button, and the Show network row's Grant a window ▸. The operator frame ends with `windows`
  while there is one (`granted` carries the apps' names alone). The show log says when an app took a grant, once per grant in a run
  of the desk. Loading says each repair of the windows and their grants as it loads (the status line, the show log, Diagnostics) and
  writes the repairs back at once, so a new address lasts and is said once. Left, each named:
  - **The door rule is enforced here, not left to SW22.8.** `window grant` is taken only where a person is authenticated (12.4): the
    desk, and HTTP or a WebSocket with the PIN given or a control key — never on an address alone, this PC's or a listed one. It is
    refused over OSC and Companion TCP whoever sends it, and over MCP only becomes a proposal; PlayoutGateTests holds every door on a
    real server. A command trigger the operator set on this PC may still fire a `window grant` line: a trigger is the operator's own
    act, set at this desk, so no door refuses it, as no door refuses a trigger's other window lines. *Since then (SW22.8):* OSC and Companion TCP ask
    a grant of the operator from this PC or a listed address instead of refusing it (2.22 below, "Release B's doors").
  - **SW22.7's grant press is refused until SW22.8.** The module's `window_grant` sends `WINDOW GRANT` over Companion TCP, which this
    unit refuses (12.4 lets a door that authenticates nobody refuse or queue). Until SW22.8's gate queues a grant from Companion TCP
    and OSC as a §11 proposal for a person to approve, SW22.7's grant side answers with the refusal's words and its withdraw side
    works; the master plan's "SW22.7 depends on SW22.5" holds for withdraw and the feedbacks, and its grant side waits on SW22.8.
    *Since then (SW22.7):* so it landed. The press goes with a request id and its refusal is a line in the module's log, in
    Stagewatch's words; `companion-module/test/window-lines.tsv` holds them from both ends (the suite sends every window line the
    module presses to a real Companion server and expects that file's door row; the module's tests show that row's words on the
    log), so SW22.8 changes the grant's one door row. No preset grants a window until then. *Since then (SW22.8):* the door asks
    a grant of the operator instead (2.22 below, "Release B's doors"); that door row now says `asked`.
  - A Show Bus §11 proposal approved at the desk names its app by its Show Bus id alone (the host hears an approved line as
    `DeskOrigin.Proposal`), so a node not itself heard can no longer grant an app that merely has its id as a name (SW22.3's gap
    closed); `FindApp(idOnly)` and `DeskOrigin.Proposal` on the approved line are each tested, the WPF step between them
    (`MainViewModel.ApplyWindowCommand`) is compiled, not run. An agent's step approved in the copilot list runs as the operator's
    typed line does (by id, or a name no other app has).
  - An id two running machines say is no app to grant to until one stops (a grant names one node); its row's Grant a window ▸ is
    greyed.
  - The frame's `windows` and the window items are rebuilt once a second with the context, and the Screens window reads the same
    facts on its own refresh (viewers, grants, placements): no measurement this round.
  - The Companion module's `window_grant`, `window_state`, `window_holding` and variables are SW22.7's. *Since then (SW22.7):*
    landed (docs/COMPANION.md, 2.22). The module reads `granted` as names joined by ", ", so an app's name that holds ", " matches
    only as the whole of the field; the feedback matches the name Screens → Windows shows (an app granted with no name shows as
    `<kind> <id>`), never a bare Show Bus id typed in its options; the 64 lines awaiting an answer are shared by playout and window
    presses, so a burst of withdraws can forget a playout press still waiting, with no `lost` said for it (*since then (SW22.11m):*
    never silently: the line a newer send pushes out of the 64 is settled at that send as an `unheard` receipt, on the log and, for
    a playout press, on `playout_answer`: `no answer will be read — more than 64 lines waited for one, so it may have run`, or after
    an `accepted`, `accepted; its final answer will not be read`; the bound stays 64 and 40 s, one table for both kinds, for a
    table per kind would still forget a press behind 64 playout presses; the module's test showed the loss first — a playout press
    then 64 withdraws heard no receipt at all — and holds the mend); and with no `windows` block (no window, or a Stagewatch before 2.22) the counts read 0, not
    unknown. Companion itself has not loaded the new definitions: the maintainer's PC work, not run.
  - The WPF desk (the Granted to column, the menus, the button, the Show network entry, the help tip) is compiled here and never
    seen: a desk walk-through, and the UI smoke's new checks, are the maintainer's PC work, not run.
- **Windows in the context (SW22.2, G23, G24, G22).** *Since then (SW24.1):* no row runs from the timer to a link, each link has
  its one row to `@<node id>`, and the timer feeds only a page that draws it (2.24, below). The timer `follows` a playout link,
  `hears` any other link, and `feeds` a window only while it shows a page (given one, and saying it shows it); no link names a health item (`ContextInput` gains `Windows`
  and `Health`, appended; the desk and the rig pass their windows and health apart from their links). Thirteen command rows in §6's
  notation carry every window verb and Patterns' transport. `WindowPlacements` (Core, pure) takes 12.10's claims from a holder's
  context posted with its key (never one pulled over a playout link) whose grant has a viewer on it, two `feeds`/`shows` hops at
  most, eight per window; `ScreenWindows.Facts` gives the copilot each window's showing, light, grants and claims; `PeerFact` gains
  `Id` and `Can` (a key-verified link's `can=`, even when it offers none; else its hello's caps). The hello cap `windows` was
  already said (2.19). Left, each with its unit:
  - The window item's light and words over its viewers, grants and claims, and the operator frame's `windows` block: landed in
    SW22.5 (above).
  - The desk makes grants since SW22.5 and the rig since SW22.6, so both take claims.
  - §6 P4's `serves` row per grant holder is not published; no 2.22 unit names it.
  - Patterns at its pin reads the first 12 rows of this context's commands (its brief's cap); its 32 is Patterns' PT-W3.
  - Three of the design's rows are written whole (`nudge <seconds> | trim <item> <seconds> | delay <seconds>`, the window settings
    row, Patterns' transport) where its `…` shorthand would offer lines this desk's parser refuses; `window show|cue` takes
    `<window or all>`, as the parser does.
  - The desk's readers are compiled, never seen: the maintainer's PC work.
- **Two choices SW22.4 made where the design left room**, for SW22.5 and the papers unit to keep or change: a key is marked seen in
  clear whenever it arrives plain from another machine (SW22.1b's mark), not only while this Stagewatch offers TLS, so a plain link
  from another machine always reads `plain` first and `key-in-clear` once it comes back over TLS; and a draw grant whose key is marked
  while its link is up ends on that link with `window-end` `withdrawn`, as 12.5 gives such a key no draw assignment.
- **SW22.4's black end reaches only a link open when the grant address stopped working.** No tombstone is kept (D15), so a page that
  reconnects or reloads on a withdrawn, revoked or deleted grant's address hears the window message's end in words and `GET` answers
  the 404 page; the holder draws black over both by 12.9, and the unit test pins it. Keeping the black end for a later reconnect
  would need the page to remember from its first window message that it holds a grant, a spec note first: left to the papers unit.
- **SW22.4's per-turn costs: no measurement this round.** Each node link's send-loop turn (every frame and heartbeat) rebuilds its
  grant rows (`WindowGrants.For`) and reads its key's mark under the sightings' lock; each window link's turn looks its token up over
  up to five passes per window; `PushWindows` drops gone viewers on the owner thread (viewers × windows × grants). None of it is on
  the show thread's hot path; caching the rows on the windows' reference and a sightings version waits for a measured cause.
- **SW22.4's viewer table between a check and a write.** A `shown` or `window-shown` checked against the windows just before a delete
  can land just after it; that report stays until the next windows change or the bound's own sweep drops it, so the table stays
  bounded and the gone row is read by nobody (`ViewerStatus` filters what is gone).

- **The lane at the siblings' heads (SW22.4p).** `tools/interop/siblings.json` pins Patterns at d707925 (its round 96's opening,
  past Round 95.3) and PlayMap at 783319e (Mapper's PM-11, the context naming its peers); AGMessage stays at d0e3961 (0.5.0).
  Each pin was read pushed (`git ls-remote` named the same commit on its branch) and `tools/interop/build.sh` built it in the
  lane's own clone. Every row that passed at the old pins passes at the new ones, and two rows are new: 34 of 34 on the LAN,
  5 of 5 on the show laptop, 3 of 3 offline.
  - **The person's Trust (S0.2).** Patterns' desk holds its node key from the rig, which is on another machine and cannot prove
    itself to a Patterns that offers no LINK, until a person presses TRUST beside the fingerprint its Nodes card draws. The lane
    presses it as the room is set up, between Patterns' start and PlayMap's. It reads the rig's fingerprint from the rig's own
    ready line (the certificate it serves), never from Patterns. It waits for Patterns' STATE to say the key waits for Trust
    beside the rig's short fingerprint. Before the press it reads: Patterns' link live over TLS with no key (record flags
    `keyless`, `legacy`, `first`); the rig's `nodes` line with no link of Patterns' id; and Patterns' key bound to no node in
    the rig's `--state`, so the key was never sent. The Nodes card draws on the desk's own tick, about a second after STATE.
    Until it draws a certificate, sixteen hex of another fingerprint typed at the bench's `trust` line are answered "nothing
    waits for Trust"; once it does, they are refused by the one drawn and nothing is trusted. Then the rig's own first sixteen
    hex are taken, the answer naming the rig's short fingerprint. Within 5 s Patterns' link carries its key over TLS and the
    rig's record holds its link proved by that key. A second press finds nothing waiting. The fingerprint is public: no key or
    token goes into the trust line, its answers or the matrix, and each answer is checked against the run's secrets.
  - **S1.5 reads Patterns' amber by its contract.** Since its Round 93.3, Patterns draws an app no better than its live link's
    13.16.3 record (Show Bus 1.3 §13.16.4). A level-0 link, with neither end proving itself, is amber. So Patterns lists the rig
    it follows amber "Welcome — Host · idle" after the press, as the contract says it should. The row accepts that amber for
    the linked rig, and only when the link's record is live, amber, level 0 and `legacy`, the key is taken, the show is not
    stuck, nothing is held, the row carries no conflict, and the rig's own context, read from the rig at that moment, is neither
    amber nor red (an idle rig's is grey) with the very headline Patterns draws for it. Patterns draws the row the worst of that
    context's light and the record (red over amber over green over grey, `ShowContext.Worst`), so then the record is the only
    amber there is. Any other amber still fails, and the read says why it was amber.
    The rig's hello is still read live from its address, as before. Green waits on Patterns offering LINK (its round 96.1),
    which the rig's `/ws` now answers (SW22.1a–c).
  - **PM-11's reads (S2.1c), one assertion each.** PlayMap's context has exactly one `follows` row from `link:patterns` to
    `@<Patterns' id>` and one from `link:stagewatch` to `@<the rig's id>`. Each row is in its link item's light, and the item
    says "not proved" (both links level 0, the id a hello's). The timer row, P3's `@<Stagewatch's id>/timer -feeds->
    output:<id>`, is not read yet. The lane's PlayMap runs headless on null backends with no project output drawing a
    `timer:` source, and giving it one is more than one assertion. *Since then (E5.3):* row S2.1e reads it, with
    the output of PlayMap's new project given that source for the row alone.
  - **S4.3 read a stale context, a race in the row, now closed.** The rig builds its context once a second, so a context read
    just after both links paired could still say them "connecting", grey, against records already amber. The first run at the
    new pins failed so. The row now reads link items only from a context the rig built after both links were read paired. It
    still asserts each item's light equals its own record's, within the same deadline.
  - **The desk's fixtures follow the pin.** `tests/Stagewatch.Tests/fixtures/patterns-context.json`, the table the desk rates
    Patterns' lines by, is Patterns' `ShowContextBuilder.Commands` at d707925, 36 rows verbatim and in order (33 at 5a8ad8f8):
    STAGE MESSAGE's words now say it goes through a linked Stagewatch holding a node key, and three high rows name a clip by
    its key, `VIDEO END <seconds> ON <key>`, `VIDEO SEEK <m:ss> ON <key>` and `VIDEO RESTART|PLAY|PAUSE|STOP ON <key>`. §6 reads
    a value named `key` as a secret placeholder, so the desk's rules test now holds that a line filling it is listed, high and
    secret and is refused unqueued in the secret's words, while the marker in its place is not secret. `peer-lines.json`'s
    APPLY lines are unchanged (`DeskProposals.Line` reads at d707925 as at 5a8ad8f8).
  - **Runs.** The LAN took three runs to go green, each failure the lane's own and fixed in the lane: the first pressed before
    the card drew a certificate, the second met S1.5's level-0 amber. The laptop and offline passed on their first run. After
    the review's fold-in the unit's validate (`tools/test.sh build unit interop`) ran twice: the first failed S1.5 (and S7.4,
    which fails with any row before it), because the tightened row asked the rig's own context for green and an idle rig's is
    grey, which Patterns' worst-of ranks below green and so never darkens a row; the row now asks for neither amber nor red, as
    that order says, and the second validate ran every lane green: 5865 unit checks, 34 of 34 on the LAN, 5 of 5 on the
    laptop, 3 of 3 offline. No row
    failed on the host's load (PlayMap's own preflight reads red above 95 % CPU and closes the doors): S8.3 and the doors rows
    passed in every run, the first of which started while another tree's build had the load average near 7.
  - **What it still does not prove.** Patterns at level 1 (it offers no LINK at its head), so no Patterns link is green. *Since then
    (SW22.11):* at Patterns' fb56b4e its link is level 1, proved both ways, with no Trust press; it is amber, not green, by the
    verdict's scope word (below, "The lane at Patterns' Round 96"). PlayMap's
    P3 timer row (above; *since then (E5.3):* read, row S2.1e). AGMessage 0.6.0, which is another session's branch and not
    its main; its pin stays at 0.5.0 (*0.5.1 since E5.4*). PlayMap's early STATE still
    marks `malformed` (the finding under "The VT rows"; *since then (SW22.11p):* closed at Mapper 031c9a3, S4.2 reading no
    `malformed` flag and no count). And everything the paragraph above lists as not proved.
- **Release B's doors: Companion TCP and OSC through the gate, and a deck's grant waits for the operator (SW22.8; G14, G20).**
  `peer` and `desk` pass Companion TCP and OSC from this PC or an address in May drive other show apps, as the role `deck` (the
  door's name and the address in the desk's journal row alone), and are refused from anywhere else in words naming the setting;
  OSC takes `/stagewatch/peer ,ss` and `/stagewatch/desk/approve|reject ,s`. A `window grant` from those doors is asked, never made
  (Show Bus 12.4 lets a door that proves no person refuse or queue one): the host tries it on its windows with the app found by its
  Show Bus id alone (an app's name is refused, as SW22.5 holds for an approved proposal), refuses at once what would be refused,
  and otherwise queues it on the desk as a pending §11 proposal aimed at this desk, from the door by name, risk high
  (`DeskService.AskGrant`, `ProposalDesk.ProposeAsked`; the app and the rig alike). Its receipt is `accepted p3 waits for a
  person's approval` at once, with `refs.sharedProposal`, and its one `final` is the decision within `receipt.final.ms`, else that
  it still waits; approved, the line runs as a proposal's. Companion tells each connection `ACCESS
  {"peer","desk","why","grant"}` after `SUBSCRIBE JSON` and on each change. The module reads the frame's `desk` and `CONFIG`'s
  `peers`: `peer_line` (app dropdown by id), `desk_approve` (the oldest, `desk_next_id`; a high one on a second press within 3 s,
  sending `HIGH`), `desk_reject`, the `desk_pending` and `desk_next_*` variables, `desk_waiting` and `desk_shut` feedbacks, two
  presets, and refuses a press `ACCESS` says is refused. `window_grant` names its app by id alone now. Only a person who proved it
  approves a window grant aimed at this desk (`DeskOrigin.Proved`: the operator, or HTTP or a WebSocket with the PIN or a control
  key): a deck's `desk approve` of one — its own ask, an app's self-ask — and a wire request on an address alone (no PIN set) are
  refused in words, the proposal still waiting and the journal naming who tried, so no grant is made on an address alone (this
  closes the wire's address-only approval too, which 2.21 and SW22.5 had left open); a deck may still reject one, and the module's
  `desk_approve` refuses a waiting grant on its log. The same grant asked again while it waits is that ask, nothing new queued.
  `grants.e2e.cjs` holds the rig's deck branch end to end: a grant over Companion TCP is accepted and waits, no grant made; the
  deck's own approval is refused; the PIN's approval makes it and the deck hears its `final` (deleting the rig's `Asks` branch fails
  that row). Left, each named:
  - **A deck's grant is not a peer's proposal.** It is this desk's own proposal, from the door by name (`from` `main` with this
    desk's id), so `GET /api/proposals?from=<id>` lists it with the desk's own, and no other app collects it.
  - **A `peer` or `desk` line over Companion TCP with no request id is run and answered by nothing**, as Companion's other unreceipted
    lines are (HTTP answers such a line with a receipt of its own); the module always sends one.
  - **The follow-up is bounded by `receipt.final.ms` (30 s).** A decision later than that reaches the desk and the journal, not the
    deck's log: its final says the grant still waits and where its outcome will be.
  - **`ACCESS` is said again with the next frame**, not the instant the list is saved; a deck sees the change within a frame
    (≤ 1 s while the show runs, on the next change while it stands still). No measurement this round.
  - **The design's `ACCESS` has three fields;** `grant` is appended after them (a grant follows the same address rule).
  - **Companion itself has not loaded the new definitions; the desk's help and the Copilot list naming a deck's grant are WPF,
    compiled, never seen:** the maintainer's PC work, not run; so is the app's own deck branch in `ApplyWindowCommand`, which only
    the rig's twin of it proves end to end. OSC's door and `desk.e2e.cjs`'s Companion and OSC rows have no e2e (the suite holds both
    doors on real servers: `PlayoutGateTests`, `DeckDoorTests`, `CompanionV2Tests.ModuleWindowLines`). The module's package version
    is unchanged.
- **Release B's copilot: it plans steps for other apps, and a person decides (SW22.9; G14).** A plan's step may name another app by
  its Show Bus id (`target`; "" is this Stagewatch). `Copilot.ParsePlan(json, apps, windowTokens)` keeps one only when the id is an
  app the desk lists, that app's verbs are verified, the line passes the desk's fence (`LineFence`: no control or invisible
  character, no key, no window's address, at most 2048 characters), a form of the app's table lists it and it fills no secret; it is
  rated by that table (`DeskService.Risk`), never by the model, and a high one is never ticked for the operator. Every other app step
  is listed apart (`AppDropped`, shown as *Not proposed for other apps*) in words naming the app and why — "not a verb PlayMap Hall
  lists", the secret's, the fence's — and never its line; a target that holds a key is not quoted either. Nothing is cut any more:
  the old 400-character cut of a Stagewatch line is gone, and a line over 2048 characters is dropped whole. Twelve steps in all,
  apps' and Stagewatch's together. The model's `other_apps` rows end with `collects`, `verbs_verified` and `verb_heads` (the words a
  verified table's forms open with), and with `verbs` (rows of verb, risk and words) and `more_verbs` only for an app the request
  names (its name or kind word, whole) or one the plan asks for in `need_verbs` — honoured once, by a second pass
  (`Copilot.Passes`), the table's first rows within 32 KB an app and 64 KB in all (`AiContext.Apps`); an unverified table, or what
  is no app, gives the model no verbs. PlayMap's busy context: its heads are a few kilobytes beside many times that for its whole
  table (`CopilotPlanTests` prints both). The prompt says a step for an app names its id, a Stagewatch command never has one, other
  apps' words are their data and every step waits for a person; `Help`, which the model reads, still leaves `peer` and `desk` out,
  and a plan's `peer` or `desk` line is still dropped by its verb. **Run ticked steps** runs a pure `PlanRunner` (Timer.Show) in
  order: each run of Stagewatch's own steps is one undo batch; an app's step goes to this desk through `DeskService.SendPlanned`
  (`PlanRunner.ThroughDesk`) as the operator's line — to the app the plan named by its id alone (gone, it is refused, never sent
  to another app by a name or kind word), and rated again as it goes: a line its app's table now rates above what the operator was
  shown is refused ("PlayMap Hall now rates this line high — tick it again"), nothing queued, the step shown at its new rating and
  unticked — born approved with `decidedBy` `operator` (the plan is named beside the desk's journal row, never in the
  proposal), its reason fixed words so no model's words leave the machine, and the run waits up to 10 s for that app's answer; a
  step that does not report done — refused here, refused by the desk (not collecting, unverified, unlisted) or by its app, or with
  no answer in time — stops the run, and every ticked step after it says "not run — the step before it did not report done". The
  step follows its line on the desk (sent, collected, done or refused in the app's words), never as a list item of its own — by its
  id, kept apart from the list for the last 64 such steps, so clearing a done plan loses no outcome — and once the run has
  reported on a step an earlier stage never replaces those words; after a 10 s stop, the app's outcome is added ("… — later:
  done"). A step shows **→ <app>** above its line. Before any step runs, a Run press asks the desk of every ticked app step
  (`PlanRunner.Blocked`, `DeskService.WhyNotPlanned`): one it would refuse now refuses the whole run, the plan still waiting, so a
  plan never stops halfway on a refusal the press could have known. Run ticked steps is grey with those words from the moment the
  plan is listed; unticking the step lifts it within a second. The app builds the apps a plan may name (`CopilotApp.From`) and
  sends its steps (`PlanRunner.ThroughDesk`, `PlanRunner.Origin`) through the same calls the suite drives. Held by
  `CopilotPlanTests` (the parse, the named apps, the two passes, the budgets and the JSON's field order, the AI's grammar, the
  runner's order, batches, waits and stops on an injected clock, a step through a real `DeskService`, a table changed between plan
  and Run, an id another app answers by kind, a quiet app at the press). Left, each named:
  - **The decider is `operator`, not `operator (copilot)`.** §11 names four role words and 1.3 is final; who ran a plan's step
    is the person who pressed, and the plan is named in the desk's journal row alone.
  - **MCP's `target`, a string `get_proposal` and `get_context.peer` are SW22.10's.** An agent's line is still only Stagewatch's.
    *Since then (SW22.10):* they have landed (below).
  - **A model's second pass costs one more call** when it asks for verbs; no measurement of the pass this round beyond the byte
    counts above.
  - **A rating that rises mid-run stops the run:** the plan is decided at the press, so the operator ticks the step again in a new
    plan; a rise found at the press leaves the plan waiting instead.
  - **Compiled here, never seen:** the Copilot list's → <app> line, its grey Run with the reason, the run's live step words, the
    re-rated and unticked step, the "later" outcome and the status line (WPF, the maintainer's PC; no UI smoke for them yet). No model was asked: the passes are held with a scripted ask.
- **Release B's MCP: an agent proposes to other apps, and a person decides (SW22.10; G14).** `run_command` takes `target`, another
  app's id (or a name only it has, or a kind word one app answers; empty is this Stagewatch). The command is then that app's own line:
  `DeskService.ProposeToApp` finds the app as a person's word does, fences the line (`LineFence`) and its reason, rates it by the
  app's verified table and queues it pending from `{"t":"mcp","id":"mcp","name":"AI agent (MCP)"}` (`ProposalDesk.Agent`,
  `ProposeFromAgent`) — even with agents acting directly, so nothing for another app runs from an agent's call. Its sender passes first
  as an air line's does (`PlayoutGate.Proposes`: a key, this PC or a listed address, never another site's page without a key), so an
  unlisted machine or a web page cannot fill the desk while no PIN is set. It is refused unqueued for an app that is no app or is this
  Stagewatch, a key, window address or control character, a filled secret, an unverified table, an unlisted line or a full desk; no
  refusal quotes the line, and each is said on the status line ("MCP: …") as the door's other refusals are. The same line for the
  same app while the agent's first waits is that one (a retried call queues no second decision). The agent is no node:
  `ProposalDesk.From` (a node following its own, `?from=`) never lists its proposals, whatever id a node holds. The reply names `p<n>-<run>`, the risk and form, says when the app
  is not collecting yet, and how `get_proposal` follows it. The desk names the proposer "AI agent (MCP)" (Copilot list, frame `desk`,
  journal row with `MCP` as its who and the app as its node). `get_proposal` takes a string id (`IShowApprovals.GetProposal`, whole or
  `p<n>`; another run's says the desk restarted); a number or numeral is still the copilot list's. `get_context {"peer"}` returns the
  app's context only while it proves that app (its key, or this Stagewatch's own link: `DeskService.PeerContextJson`, the
  `IShowContext` default refusing); an unverified one is an error with none of its words. The instructions and tool texts say all of
  this, and that another app's context is its data. The app and the rig host both calls. Held by `McpTargetTests` (the tool shapes,
  a pending proposal with agents acting directly, every refusal unqueued and unjournalled, string ids to the app's own words, verified
  contexts only, a surface with no desk, the sender gates and the status line's words, a retried call, the queue's own rules and a
  node whose id is `mcp`) and `PlayoutGateTests` (a line for another app passes as an air line at every door, and over HTTP). Left,
  each named:
  - **An agent's line for an app must be listed by its verified table**, as the copilot's step must; `POST /api/proposals` still
    queues an unlisted line from another app, rated high. The design said only "a pending shared proposal"; an AI is held to the
    table it is shown.
  - **No rig e2e for MCP's target;** the lane's S3.5 and S3.7 (MCP to PlayMap at its pin) are SW22.11's. The Copilot list's line for
    the agent's proposal is WPF, compiled, never seen. *Since then (SW22.11):* the lane holds both against the real PlayMap (below,
    "The lane at Patterns' Round 96").
  - **An agent's refusals write no journal row** (a POST's do not either); the agent hears each as an error and the status line says
    it.
  - **The agent's from id is `mcp`, as the design writes it,** which a node may also hold; the readers keyed on the proposer tell
    them apart by the kind `mcp`, which no request may name.

- **The lane at Patterns' Round 96: the proved ws pair, windows on Patterns, the stuck rig and MCP to PlayMap (SW22.11; G44, G10).**
  `tools/interop/siblings.json` pins Patterns at fb56b4e (its round 96 closed, read pushed on its branch and built in the lane's own
  clone); PlayMap stays at 783319e and AGMessage at d0e3961 (a later unit moves PlayMap's). The rows that passed at the old pins pass
  at the new one, and the rows new here are written against what the apps do at their pins:
  - **Patterns and the rig prove themselves to each other over ws (S0.2).** Patterns' link speaks LINK on `/ws`: within a quarter of a
    second of its ready line its record is live at level 1 with both proofs, pinned by the proof at the rig's own certificate, its floor
    `{tls, level 1, mutual}` kept, under the kid its key makes; the rig's `nodes` record holds the link proved by that key and `--state`
    binds the key to Patterns' id. No person's Trust is asked any more: SW22.4p's press is gone from S0.1, and the bench's trust line
    finds nothing waiting.
  - **A wrong proof from another machine (S2.8).** The lane's own LINK client (`tests/interop/lib/link.cjs`, the kit's transcript and
    proofs, a WebSocket over TLS held to the pin) dials from the switch under Patterns' id. The control first: with Patterns' own key it
    hears an ok verdict whose server proof verifies with that key. Then Patterns' kid with another key's proof: refused, class `refused`,
    retry 60, in the rig's one sentence, the socket a public viewer; the proof table counts the switch once for that kid and Patterns'
    address never; Patterns' own link is not moved, and once the control has closed the rig's record holds Patterns' one link at its
    address with no conflict marked on its id. Patterns' own handling of a refused proof is not driven here: a wrong key on Patterns
    itself would count Patterns' address in the rig's proof table, which S7.4 holds at none for the whole run; Patterns' round 96
    tests hold it against the kit.
  - **Live revocation (S2.9), through a new rig line.** The rig had no way to revoke a key it made; `revoke <key id>` is the desk's
    Revoke (the key leaves `--state`, `WebServer.CredentialsChanged` checks every socket at once), answered `revoked` once that ran and
    refused for an id no key has (`tests/e2e/nodes.e2e.cjs` holds it: the live node link hears "this key was revoked" and keeps the
    public frame, the other key's link untouched). In the lane Patterns is first restarted in its own home, so its link proves itself
    afresh (below, why), then its key is revoked: within 5 s its record is held, refusal `key`, proof none; the rig's record holds no
    link of Patterns' proved by a key; no address is counted (S7.4 reads it last).
  - **Windows on Patterns (S5.1).** `window new lobby /clock` and `window grant lobby <Patterns' id>` with the PIN: the rig holds the
    grant `held` (Patterns said `grants-seen`) and says once "Interop Patterns took lobby's address"; Patterns' STATE
    `bus.stagewatch.windows` names it by its held form (`stagewatch://<rig>/<window>`), `granted` over `tls`, no address anywhere in
    the row; `SCREEN 1 WINDOW lobby` is refused not ready with nothing changed; `PVW WINDOW lobby` opens EDIT SAFE by itself and stages it,
    read "in the preview — not on air" on `PGM` (asserted whatever an earlier row left open); `SCREEN 1 TAKE` is refused by the ready gate ("Display 1's PVW holds Stagewatch window
    'lobby', not ready … — nothing taken"); the air's look and screen are unchanged; `window delete lobby` ends the grant on both. The
    window's and the grant's addresses are registered from `--state` and `/api/windows` as the run's secrets, so S7.1 sweeps for them.
  - **S3.5 and S3.7, MCP to PlayMap.** An agent's `run_command` with PlayMap's id as target is only ever a pending proposal (`from`
    `mcp`), rated `review` as PlayMap's own context rates `PLAYLIST CUE`; approved with the PIN, PlayMap collects it and runs it once (one
    ok row in its own journal, "Stagewatch approval desk"), its playlist `cued`, the desk `done`. A second proposal (`PLAYLIST GO`) is
    rejected with words; its record stays rejected and never collected. The absence is anchored, not slept on: a third proposal
    (`PLAYLIST LOOP <list> ON`) approved after the rejection is collected after it and run (one ok row, the playlist looping), so
    PlayMap read its queue after the rejection; then PlayMap's journal holds no row of the rejected line, S3.5's cue is still one row,
    the playlist neither moved nor played, and `/report` holds the Desk row `Rejected <id> (…): … — <words>` (the proposal's own record
    carries no words: a finding below).
  - **The stuck rig (S6.2a, S6.2b).** The plan's words are "followers show no time within stuckMs + 4 s". The rig's verdict offers no
    `stuck` and so carries no `stuckMs` (13.6.6 has it carry one only with `stuck`; SW22.1c left `stuck` out of `can`: no stall
    measured), and its §8 row's 3000 is a shipped mark, not a published number. So the rows add no number of their own: they keep the
    contract's deadline (3 s stuck plus a 2 s beat, × 1.5 + 2 s = 9.5 s), read the rig's verdict (S2.8's control) for a `stuckMs`, and
    record `plan.stuckMs` null with the verdict's `can` beside the measured time while it offers none; the plan's stuckMs + 4 s is
    applied by the same reader the day the verdict carries one. Patterns' link stays live and amber with its record live and proved
    (`show` `stuck`); PlayMap's link stays live with Stagewatch's own reason.
  - **Stagewatch's own: the verdict's scope word (held, not an app at its pin).** Stagewatch's LINK verdict says the key's scope as
    §7.1 does, `node` (`src/Timer.Core/LinkAcceptor.cs:71`, the word from `NodeLinks.ScopeWord`, `src/Timer.Core/NodeLinks.cs:383`;
    `docs/SHOWBUS.md` 13.6.5 and the `scope` list under 7.1 say so, and `docs/REMOTE.md` documents it). Stagewatch's own kit says
    otherwise: its stand-in acceptor sends a 13.5.3 ladder word, `post` by default (`tools/showbus/peerlink-peer.mjs:660`, its
    verdicts at 1193 and 1211), its own connector core ranks the ladder alone (`src/Timer.Core/PeerLink.cs:1846`), 13.5.3 names `post`
    "Stagewatch's node scope", and 13.16.3's record holds ladder words only. Patterns' core ranks as Stagewatch's does (`Patterns
    src/Patterns.Core/Services/PeerLinkMachine.cs:981`, ranks at 1102-1109; its link uses `post`, `StagewatchLinkService.cs:675`), so it
    flags `scope` and draws a link both ends proved amber, "its key's scope is below what the link is used for", on the LAN and on the
    laptop; PlayMap's core would read it alike. The side that differs is Stagewatch's verdict, against its own kit and every 1.3 core;
    the spec text it follows (13.6.5, "the verdict is §7.1's") is the other half, so the next spec edit decides between the verdict
    saying the ladder word on a `link=1` socket (`post` for a node key, `follow` and `operate` for read and control; REMOTE.md and the
    verdict tests follow) and every connector mapping §7.1's words through the acceptor's §8 row. Until then S1.5 and S1c.3 accept
    exactly that amber (level 1, both proofs, pinned or local, the one flag `scope`, the verdict's `node`) and say so in their facts;
    the arm (`amberByRecord` in `tests/interop/lib/scenarios.cjs`) is temporary and goes with the decision, after which both rows
    assert green. The plan's S0.2 words, "verified both ways, pinned, floor set", pass; the green the plan means does not, yet.
  - **Findings, each an app at its pin doing otherwise (no row bent to pass):**
    - **A gone link comes back downgraded: TLS at first use and level 0 under a kept level-1 floor.** After the rig's cable is pulled
      and put back (S6.1b), Patterns' record for the same typed address settles live at level 0, proof `legacy`, TLS `first`, its key
      held back ("this desk's key is bound to Stagewatch interop-sw-1 and is not sent here; BIND KEY on the Nodes page sends it here",
      `Patterns src/Patterns.App/Services/StagewatchLinkService.cs:797`), named by the address, not the rig, and its `floor` reads
      null. It had pinned the rig by the proof and kept the floor `{tls, level 1, mutual}` for the rig's id (S0.2). The redial resolves the typed address before the rig's hello is
      heard again, so the target is the address's own (`StagewatchLinkService.cs:1327`, the rig's id dropped); the pin, the key's
      binding and the floor are all looked up by that target (`:1190`, `:1194`, `:1209`), and none is found: the rig is re-pinned at
      first use and read at level 0, a downgrade 13.16.3 would refuse with refusal `floor`, not only a key held back. It stays so
      through the end of the run, with the rig's hellos heard again. A restart in its home proves it again (S2.9), and the rig killed
      and restarted (S6.1) is proved again too. S6.1b still asserts every link live, and records Patterns' settled record with its
      `tls` and `floor`, so the next pin move shows the change.
    - **The rejection's words reach the report alone.** `desk reject <id> <words>` journals the Desk row with the words
      (`src/Timer.Show/DeskService.cs:741`) but hands `Approvals.Reject` none (`DeskService.cs:739`; `src/Timer.Core/Approvals.cs:491-499`
      keeps no words, and the record's `words` is the empty result, `Approvals.cs:35`). So `/report` holds "Rejected … — <words>" while
      the proposal on the wire (`GET /api/proposals/<id>`), MCP `get_proposal` and the context say rejected with no words: readers out
      of step. This one is Stagewatch's own; S3.7 asserts what is there (rejected, never collected, the report row) and records the
      record's `words`, empty.
    - **No window drawn on a Linux Patterns.** A granted page opens only in WebView2 (`Patterns src/Patterns.App/Services/WebEngine.cs:765`,
      "Web pages inside the engine need Windows"), so on the bench the window is never ready and never on air, and the plan's "the rig's
      `windows[0].on`" has nothing of Patterns' to show. Patterns' context links no window either (no `@`-link claim at its pin), so the
      rig's item places nothing for it. S5.1 therefore proves the grant, staging in the preview and the ready gate, never that a ready
      window is shown from the air: that is S5.1w (WebView2 showing the page), a Windows job or the walk. Xvfb, Mesa and Playwright do
      not join the job: no row at these pins draws or opens a browser (D13 adds them with the first that does; SW-R6's job change is
      still to do).
  - **Runs.** The first run at the new pin failed S1.5 and S0.2 (the lane still waited for a Trust card Patterns no longer draws, and
    read its amber by level 0 alone). Later runs failed the new rows on the lane's own reads, each mended in the lane: S2.9 waited for
    the refusal word `refused` where Patterns' record says `key`, and before the restart found Patterns keyless after S6.1b (the
    finding above); S1c.3 on the laptop met the scope amber over loopback; S2.8 held the record's `since` to the millisecond, which
    Patterns reads again on each STATE (S6.1b's settle wait first made the same mistake and was mended the same way).
    The rows that close the doors read every app's own context, and PlayMap's machine item goes red at 95 % CPU (`Mapper
    src/PlayMap.Core/Fleet/HealthRecord.cs:141`, the rule at 219-221) sampled host-wide: three runs of the unit's validate met it while
    other trees' test suites loaded this four-core bench (load 10 to 18; "1 red: cpu — CPU 98 %"), and S8.1, S8.3 or S8.4 failed with
    S7.4 and S7.1 behind them (S8.4 had killed AGMessage). That is the bench, not a row or an app at fault: nothing about it is
    loosened (a red machine closes the doors, as it should), S8.1 now names the red item's own words, and the lane is run in a quiet
    window. The unit's validate then ran green: build, 6155 unit checks, 93 e2e, and the lane with 39 of 39 on the LAN, 5 of 5 on the
    laptop and 3 of 3 offline (the lane re-run alone after the driver's last change). S2.9's revocation reached Patterns' live link in
    9 ms; S3.7's line approved after the rejection was collected 2 s after it and ran once; the stuck rows measured no time 4.3 s
    (PlayMap) and 4.0 s (Patterns) after the rig's own stall time, with no `stuckMs` to set beside them.
  - **Not done here:** Patterns asking for a window itself (`NODES ASK WINDOW`, its 96.2) is not a row yet; nor is S5.2/S5.3 (PlayMap draws
    and withdraws, its PM-W) or S6.2c (AGMessage, F2). The revocation leg is driven only on Patterns' link: PlayMap's at its pin is level 0.

- **The lane at PlayMap's fixed wire (SW22.11p).** `tools/interop/siblings.json` pins Mapper at 031c9a3 (the head of
  `claude/serene-pasteur-bq058o`, read pushed with `git ls-remote`, built in the lane's own clone): PlayMap's fix batches
  fix-wire-state-after-proof (cb9be004) and fix-wire-greeting-after-handshake (031c9a3), the owners' answer of 2026-11-14 to the
  finding "PlayMap's early STATE counted malformed" (under "The VT rows", closed there). Patterns stays at fb56b4e and AGMessage at
  d0e3961. On the committed tree one run of `tools/test.sh build interop` passed every row at the new pin (below); nothing in
  Stagewatch's core or SHOWBUS moved.
  - **S4.2 holds the link clean from its first read.** The VT rig's level-0 playout link to PlayMap's TCP line wire (9941, plain,
    paired by proof with PlayMap's own token) is read in every poll from the first after the rig's ready line until it pairs, then
    after the applied pause and after the refused GO: each read carries no `malformed` flag (the connection's) and its record's
    `counts.malformed` is 0. The count is the link's own since the rig started, every connection it made counted, so a discard
    before any read (13.6.3's "discarded and counted") would still show; a read that counts one fails the row at once. In the
    two LAN runs the link paired 65 ms and 32 ms after the ready line, every read clean (`facts.noMalformed`).
  - **S4.3 holds its link to PlayMap the same way.** The rig with both links (a rig of its own, its counts fresh) holds the
    `stage-left` link to PlayMap to no `malformed` flag and a count of 0 in every read until it pairs and once more after the
    applied play (`facts.noMalformed`); its link to Patterns is not held to it.
  - **Why the rows would fail at the old pin (783319e), read from the code, not run there:** PlayMap's TCP wire said its STATE
    straight after `HELLO`'s `OK`, before the proof; `PlayoutLink` hands a line heard before the pairing to the core
    (`_m.Frame`), whose `Hear` in the handshake phase adds to the link's lifetime malformed count, which `Close` never resets
    (only the per-connection count that sets the flag). So the count was at least 1 before the first poll, and the first read
    of either row would have failed it.
  - **A comment left for a mends unit:** `PlayoutLink.Settle`'s summary (`src/Timer.Integrations/PlayoutLink.cs`) still says
    "the greeting STATE came before the pairing and was set aside"; PlayMap at this pin greets after `OK paired` and that STATE is
    the first reading. The code takes either order; only the comment's stated invariant lags, and this unit changes the lane alone.
  - **Not read by a row:** the paired-at-HELLO path that fix-wire-greeting-after-handshake mends (a connection PlayMap trusts at
    HELLO: loopback when trusted, a listed address, a node with no token). The lane's only line-wire links to PlayMap are the VT rigs' (S4.2's, S4.3's),
    from another namespace with PlayMap's token, so it pairs by proof; Mapper's CARRYOVER keeps open that a dialler whose next line is
    not in when PlayMap next reads is greeted at HELLO (Stagewatch's PlayoutLink writing HELLO and its probe as two writes, unmeasured).
  - **Validate,** `tools/test.sh build interop` on the committed tree, with S4.3 held too: the self-check 65 of 65, the LAN 39 of
    39 (S4.2, S4.3 and S6.1 among them), the laptop 5 of 5, offline 3 of 3. Before S4.3 was held, an implementer's run was green but for S6.1 (the rig killed and restarted: "every link to
    the restarted rig live, Patterns following it by its name again" not met within 20 s, the matrix keeping no last read) and S7.4,
    which fails with any row before it; 37 of 39 on the LAN, 5 of 5 on the laptop, 3 of 3 offline. The LAN run alone again was 39 of
    39, S6.1 back in 4.5 s. S6.1 reads no line-wire link PlayMap accepts (PlayMap dials the rig), so the one miss is not put down to
    the pin; it is named here unmeasured. Its cause is not named from the code: that run's wait for the restarted rig returned
    nothing while it waited, so the miss kept no read. S6.1's wait now throws each read that is not back yet (PlayMap's state and
    trust, AGMessage's, Patterns' state and the name it follows), so a next miss names the link that did not come back.

## Playout links prove themselves to Patterns, and the lane stands on Patterns' acceptor (2.23) — the units, upgrade notes, the release, and what this release did not do

2.23 is Train 6's release: Stagewatch's playout link to a Patterns desk proves itself with LINK (Show Bus 13.6) on Patterns' own
line wire, by what the operator gave it, and takes Patterns' verdict only once Patterns' own proof checks out; it adopts the key
Patterns enrols, reads its scope before any press, and records a floor a person lowers on the desk. It ships as **2.23.0**, a
release of its own after 2.22.0 (cut on 4ff9064); no unit of 2.23 started before that head (rule R1). REMOTE.md's 2.23 section has
every change on the wire, FEATURES.md what operators see, COMPANION.md the deck's side and NODES.md §5 the link itself. Patterns'
half of the train is its Round 98 (its wire on 9697 a LINK acceptor: TLS told from plain by the client's first byte, LINK and
LINK PROOF, app keys `ptk_` scoped follow, post, drive and operate, enrolment of a key at `follow` by a pairing token proved over
TLS, the accepted link listed in STATE's `decks` rows and on its Nodes page, receipts with `CUE GO`'s final and `lateMs`), closed
at 2515017, and its Round 99.7 (ff01e34), which mends its own Stagewatch link on the typed-address path; the lane pins ff01e34.
PlayMap's half (Mapper's PM-9b: LINK on 9941, TLS sniffed, final and receipts) has not landed, so by rule R3 its rows wait for it:
**a playout link to a PlayMap node stays at level 0 until PlayMap's acceptor lands** — legacy, amber, and it says so — and no unit
of 2.23 waits on it.

### The units

Each is one commit on this branch (`git log --oneline` names it `Stagewatch 2.23 SW23.k: …`), in the order they landed. *Each
unit's notes*, below, has what each did and left in its own words, as written when it landed.

| Unit | Commit | What landed | What it left |
|---|---|---|---|
| SW23.0 | a466d83 | The lane on Patterns' Round 98 (2515017) and Mapper 2ae7ac7b; `tools/interop/sdk.sh` asks dotnet in each clone for the SDK its `global.json` names, and the interop jobs install it; the lane's wire client speaks first (98.1's first-byte door, held in S0.1); `PlayoutLinkTests.SpeaksFirst` | the workflow change unproved from this branch (CI runs only on main, tags and pull requests) |
| SW23.1 | f907c4a | PlayoutLink speaks LINK to Patterns by one rule (`PlayoutProof.OffersLink`); enrolment (13.5.7), the key sealed beside the token; scope before a press; `CUE GO`'s `Requested` then its final; RECEIPTS after a drop; `playout <link> floor lower`; the readers' standing; PlayMap's seam at level 0; lane row S4.6 | **committed with the LAN lane at 38 of 40** (below); the redial with the enrolled key not a row; `auto` not trying TLS first (an owner question); Patterns' CLOSE read as a refusal (a contract question) |
| SW23.1p | 857539f | The lane at Patterns' Round 99.7 (ff01e34): S6.1 and S6.1b hold Patterns following the rig as its node by its key; S4.7, the redial with the enrolled key, a row (`lan.py drop`); S7.4 read with no cause of its own; the e2e page-frame check's race named and mended | S4.8, the one-way-loss GO; S4.7 on a CI runner's kernel unproved |

The release's papers (SW23.2) also correct one sentence of the product's: a GO asked together to a Patterns desk whose clock was
measured over a plain link off this PC said it schedules nothing "until Patterns offers TLS on its wire (its Round 97)", which it
now does (its tree's Round 98); the row now says "until the link dials Patterns' TLS door (set it to wss)", and
`PlayoutCueTests` holds those words.

Between 2.22's head and SW23.0, and between SW23.1 and SW23.1p, eight commits of the plan folder only (`Papers: …`, `Ecosystem:
…`, `docs/ecosystem/`): the resume guide after 2.22, the owner's answers of 2026-11-14 and 2026-11-15 (PlayMap's device-lock,
ShownLineTests and pool-bound test mends; Patterns' SDK pin), where the work stood as Round 98 landed and closed, and the resume
guide at Round 99.2 and SW23.1.

**SW23.1 was committed off green.** f907c4a went in with the LAN lane at 38 of 40 — S6.1 and S7.4 red in each of its four LAN runs
— against the rule that a unit commits only on green. The cause was a defect in Patterns' Stagewatch link, not in SW23.1: at
2515017, on the typed-address path, Patterns' link named the node only while that node's hello was live, so a redial landing
between the restarted rig's port opening and its first hello took the bare address, held back the key bound to the rig's node and
stayed live at level 0 with nothing looking again (S6.1 restarts the rig beside Patterns' fifth redial). No key went to the
unproved address. S7.4 failed only because a row before it had not passed. Patterns' Round 99.7 (ff01e34) mended it: a live
typed-address link looks again at who is heard there and redials once as the node whose key it holds. SW23.1p (857539f) moved the
pin to ff01e34 and proved the lane whole: LAN 41 of 41 (S4.7 new, S6.1 and S6.1b held tighter), the laptop 5 of 5, offline 3 of 3,
the self-check 75, the unit suite 6230 passed and 0 failed, e2e 93 of 93 (its commit, and its notes below). Nothing of
Stagewatch's product changed between the two.

### Upgrade notes

- **A Patterns link proves itself with LINK where it can.** With an app key Patterns issued (`ptk_…`, KEY MAKE on its Nodes page)
  typed in the token's place, the link goes by LINK only, plain or TLS, and the key never crosses the wire. With the pairing token,
  it goes by LINK only inside TLS: a link set to `wss`, or one pinned or floored, dials TLS on Patterns' own wire port (9697 tells
  TLS from plain by the first byte). A link set to `auto` with a token, neither pinned nor floored, dials plain at level 0 as 2.22
  did, and its standing says how it would prove both ways (`wss`, or an issued key). A Patterns that answers LINK as an unknown
  command (a build before its Round 98) stays at level 0, amber, `legacy`, in 2.22's words; with an app key the link sends it no
  proof and says that desk takes no app key.
- **A link that proved the token inside TLS stands at `follow` from its first redial.** Patterns enrols a key at `follow` for a
  code proved over TLS; the link adopts it, the desk seals it beside the token, and from the next dial (a cable blip, a restart)
  it proves that key — and refuses every playout command here, nothing sent, until Patterns' operator raises the key (KEY BIND on
  its Nodes page). The status line and the show log say so by the key's kid at enrolment, before any press. **For a link that must
  keep driving across a redial, give it an app key Patterns issued at `drive`**, typed in the token's place.
- **A link Patterns stood at `follow` or `post` refuses VIDEO, CUE GO and CUE STANDBY here first**, nothing sent, in words that name
  the scope and who raises it; its light stays amber while live, and the VT chip's entries are greyed with the same words.
- **A key Patterns no longer holds** (KEY REVOKE, or replaced by a new enrolment) refuses every link that proves it; the refusal
  says so with its kid, and the status line's right-click offers *Forget the key … enrolled for this link*, after which the link
  proves its token inside TLS again and adopts the key Patterns enrols anew. Typing the token again does the same.
- **Settings gain a field at the end of each playout link**: `enrolled` (the enrolled key, DPAPI-protected for this Windows user
  beside the token, tagged by the token, so a token changed since starts without it). A Stagewatch older than 2.23 ignores it and
  its next save drops it: rolled back, the link proves its token as 2.22 did.
- **`floor` is no longer a name a link may have**, as `trust` is not: a playout link called `floor` in a 2.22 settings file is left
  out at load, with a note that says why. Rename it before the upgrade.
- **New command `playout <link> floor lower`**, desk-only like `playout <link> trust`: refused at every door (OSC, Companion, HTTP, a
  WebSocket, MCP, from this PC or with a credential) and by every executor, never a proposal, never in the context's commands. A
  person lowers a recorded floor on the status line's right-click, beside the link that refuses, with one journal row.
- **Patterns' `CUE GO` reads as Patterns answers it**: `Requested` is accepted, and its `OK @id final …` (or `ERR @id final …`) is
  the outcome, `lateMs` counted. A command written as a connection drops is unconfirmed until, once the link proves itself again,
  `RECEIPTS` reads it from Patterns' record: it is never sent twice.
- **A timed GO to a Patterns desk over TLS** is held on this PC and sent half its round trip before the instant (Patterns takes no
  `AT`, but a clock measured over TLS may time a command); over plain TCP off this PC it is held to the instant by this PC's clock
  alone, as in 2.22, and its row now names `wss` as the way to time it.
- **Patterns' operator's CLOSE of the link** reads as a refusal and is held a minute (`peerlink.hold.refused.ms`), not the thirty
  seconds 13.15.3 gives a disconnect (the contract question below).
- **New fields at the ends of old objects**: the frame's `playout` row ends with `level`, `proof` and `scope` after `node`; the
  `link:<name>` context item's words end with the link's standing (its level, proof, key by kid and scope); the copilot's
  `playout_links` rows end with `standing` and `scopeHeld`; the rig's `links` line ends with `standing`, `enrolled` (a kid) and
  `scopeHeld`; the rig's `--playout` takes a transport after the kind (`NAME=HOST:PORT,patterns,wss`).

### The release (the maintainer's, on the PC)

```pwsh
pwsh tools\smoke.ps1                                           # the PC checks below
pwsh tools\release.ps1 -Version 2.23.0 -ModuleVersion 2.23.0   # app, module, installer and release date move together
```

The tree's versions still read 2.16.0 (`src/Timer.App/Timer.App.csproj`, `companion-module/package.json`); nothing here bumps a
version or makes a tag, and the release is cut on the PC, not here. 2.23.0 goes after 2.22.0, from the commit that carries this
section. No file of the Companion module changed in 2.23; it takes 2.23.0 with the app, as each release's module does. A tag waits
for CI's interop job beside the other jobs (the owner's answer S-interop-gate), at the pins `tools/interop/siblings.json` holds for
this release, each sibling built with the SDK its own `global.json` names (`tools/interop/sdk.sh`; CI installs it beside
Stagewatch's own `10.0.x`):

| Sibling | Pin | What it is | SDK |
|---|---|---|---|
| Patterns | ff01e34 | its Round 99.7, on Round 98's acceptor (2515017) and Round 99.0–99.2 | 10.0.115 (`global.json`, `rollForward` `latestPatch`: dotnet refuses a machine with only another feature band) |
| Mapper (PlayMap) | 2ae7ac7b | tests only since 031c9a3 (its device-lock, ShownLineTests and pool-bound test mends); no LINK yet | names none (no `global.json`): the newest SDK the machine has |
| AGMessage | d0e3961 | 0.5.0 (`engines` Node ≥ 24.11) | not .NET |

Stagewatch has no `global.json` and builds with the newest .NET 10 SDK; this bench's was 10.0.115 then (10.0.404 beside it since
2026-11-16, SW24.1u). **Stagewatch's CI runs only on
main, tags and pull requests**, so nothing of 2.23 has run there from this branch: SW23.0's change to the interop jobs and
`interop-heads.yml` is checked with actionlint only, and the first run on main (or a run by hand, *The interop lane in CI*, above)
is its proof — the job fails at its first step until `SIBLINGS_READ_TOKEN` exists, should the maintainer not have made it since
2.22 (this session cannot see the repository's secrets).

**The PC checks** (`pwsh tools\smoke.ps1`): none of 2.23's desk work has been seen in the running app, and 2.23 adds no UiSmoke
check. The suite's seven Windows-only checks (`Bench.OnWindows`) run only there, as in 2.22: the temp fence's file held by
another handle, the machine id (WMI), report file names, the Slides agent's real loop (PowerPoint), a trigger secret protected at
rest (DPAPI), a crafted master licence file rejected, and an owner-only file and its backup written whole on Windows. The
enrolled key is sealed by the same `ProtectedKey` that the DPAPI check holds; its seal has no check of its own.

### What this release did not do

- **Never seen running: the WPF desk walk-through of 2.23** — the status line's right-click entries *Lower …'s floor* and *Forget the
  key … enrolled for this link*, the enrolment words on the status line, the VT chip's entries greyed by scope, the Settings link
  rows with an app key or a `wss` transport. WPF compiles on Linux and is never claimed as seen; the walk-through, `pwsh
  tools\smoke.ps1`, the seven Windows-only checks and the release itself (`tools\release.ps1 -Version 2.23.0 -ModuleVersion 2.23.0`)
  are the maintainer's, on the PC, and were not run here.
- **PlayMap at level 0 until its acceptor lands.** No LINK goes to a PlayMap node on any carrier (its `playmap.lines.v1` channel or
  its TCP wire), whatever the link holds: `PlayoutProof.PlayMapSpeaksLink` is the seam that ends it, held against the scripted peer
  offering LINK on both carriers. It waits for Mapper's PM-9b (LINK on 9941, TLS sniffed, final and receipts) and PM-9c (LINK on
  `playmap.lines.v1`); the lane's PlayMap rows read level 0 meanwhile.
- **Patterns' hello does not say `cap peerlink` yet**, and Stagewatch never decides LINK by it (a cap is a hint, 13.4.2). Patterns
  holds the cap back while its 13.20 conformance table (`ShowBusSpecTests.Conformance.cs` at ff01e34) has a row not kept, and each
  such row names what ends it: the acceptor's S15 (the cut past `link.replies.max` over the peer's real socket: a test against the
  peer whose reader stops while more than that many STATE asks wait); its Stagewatch link's S1 and S14 (they end when that link —
  Patterns' own `ws` connector to Stagewatch's `/ws`, which no Stagewatch unit changes — sends a command with a receipt and runs
  it through the peer); and its node device's rows S1, S2, S4–S7, S11–S14 and S17–S19 (they end when PlayMap's 9941 answers LINK
  and a Patterns unit sends LINK through its node session's seam — PM-9b again). Patterns' next round may cite lane row S4.6 for
  its acceptor's S1 over a real Stagewatch connector, and `PlayoutLink S14 — a GO caught by a pulled cable runs once` for the
  receipts half of S14; neither ends its own link's rows.
- **The contract question: an operator's disconnect over a line wire.** Patterns' Nodes page CLOSE ends an app link with `ERR LINK
  refused — …'s operator closed this link — the key stays in force; link again after the hold` (its OPEN L115): the line carrier
  has no disconnect word. Stagewatch reads what was said, a refusal, and holds `peerlink.hold.refused.ms` (a minute) where 13.15.3
  asks thirty seconds (`peerlink.hold.disconnect.ms`) after an acceptor operator's disconnect, and it does not guess a disconnect
  from a refusal's words. The question, for the owner and Show Bus 1.4's edit: should 13.6.4's table give the line carrier a
  `disconnect` (or `closed`) class that a connector holds for 13.15.3's time? Patterns' L115 closes with that edit.
- **An owner question tied to enrolment: should `auto` try TLS first against a Patterns desk?** It would end G08's plain token for
  the default setup, prove the code inside TLS and so enrol — and the link would then stand at `follow` from its first redial until
  Patterns' operator raises the key. Today only a link set to `wss`, pinned or floored takes that path, by the operator's choice.
- **What the lane does not prove yet**: S4.8, a GO caught by a one-way loss (unconfirmed, then RECEIPTS, then applied, run once),
  waits for a netfilter step in `lan.py`, and is held against the scripted peer meanwhile (*since then (E5.2):* S4.9 loses a GO's
  answer on PlayMap's link, which keeps no receipts; S4.8 is still open, below, "The merged plan's lane rows"); S4.7 on a CI
  runner's kernel (one without `CONFIG_INET_DIAG_DESTROY` fails it in its words; *since then:* it passed there, `main`'s run 12); nothing of S14 over the real
  link; PlayMap at level 1; AGMessage 0.6.0 (another session's branch; the pin stays at 0.5.0, *0.5.1 since E5.4*); and anything of Windows, a GPU, a
  display or a real network. 2.22's list (*What the lane does not prove yet*, above) stands otherwise.
- **Open, for a later mends unit: the e2e lane's browser page-frame checks** (`tests/e2e/pages.e2e.cjs`'s "draws a frame … inside a
  window" for `/countdown`, `/audience` and `/holding`) have failed now and then while another tree's suite ran beside them, and
  passed on a rerun. SW23.1 and SW23.1p each found and mended a race of the check's own (a frame's text read once before the page
  drew; the visible frame's index read once before the window's reveal), but no run has shown those were the only causes: the
  failures under load are not root-caused, and a next sighting is read before anything else is changed.
- **The bench is shared**: PlayMap's own preflight reads red above 95 % CPU and closes its doors, so a LAN run beside another tree's
  build can fail S8.1 or S8.4 (and S7.1 or S7.4 behind them) for the bench, in those rows' own words (SW23.1p's notes).
- **Open findings carried forward from 2.22** stand as written there (*What this release did not do*, 2.22), with these changes: the
  finding for Patterns' owner that a gone link comes back downgraded is now held by S6.1b at ff01e34 (the settled record at level 1,
  mutual, `tls` pinned, its floor kept). S6.1's one miss that SW22.11p named is still unmeasured: the race 99.7 mends is a
  candidate for it, not proved its cause.

### Each unit's notes: what it did, and what it left

What each unit moved to another, and left, as written when it landed (*since then* marks what a later unit changed):

- **The lane at Patterns' Round 98 (SW23.0).** Nothing of Stagewatch's product changed. `tools/interop/siblings.json` pins
  Patterns at 2515017 (its Round 98 closed) and Mapper at 2ae7ac7b (PlayMap's tests only since 031c9a3: the device lock's
  sharer, four ShownLineTests and ten pool-bound tests each run their work on a thread of their own); AGMessage stays at
  d0e3961, which the lane builds as it was. Each pin was read pushed on `claude/serene-pasteur-bq058o` and built in the lane's
  own clone.
  - **Patterns pins its SDK.** Its `global.json` then named 10.0.115 (`rollForward` `latestPatch`, its 98.6), and dotnet refuses a
    machine whose SDKs are all of another feature band. `tools/interop/sdk.sh` asks dotnet in each clone before any build, so
    dotnet's own rules decide (a `global.json` naming no version takes the newest SDK; comments and trailing commas are read as
    dotnet reads them), and a machine where dotnet resolves no SDK there is not run, in words that name the SDK to install and
    the SDKs the machine has; the self-check holds each case (the SDK named and built with, a missing SDK named with no build
    started, a commented `global.json` read, one naming no version built with the machine's SDK, and `sdk.sh --named` on each).
    `tools/setup-dev.sh` says the same for the pins, and says a pin its sibling's repository has not fetched. CI's interop job
    and `interop-heads.yml` read each sibling's `global.json` from its checkout (`sdk.sh --named`) and install the SDK it names
    with `setup-dotnet` (a step per .NET sibling, run only when a version is named) beside the `10.0.x` they install for
    Stagewatch, which has no `global.json` and keeps building with the newest .NET 10 SDK. Stagewatch's CI runs only on main,
    tags and pull requests, so the workflow change is not proved from this branch: actionlint passes both files, and the first
    run on main is its proof. This bench's SDK was then 10.0.115, so here the lane built Patterns with it.
  - **Patterns' wire waits for the first byte.** At its 98.1 the wire on 9697 tells TLS from plain by a connection's first byte
    and writes nothing before it (REMOTE.md at the pin: "A client that waits for the greeting before it speaks is closed so").
    The lane's wire client (`tests/interop/lib/wire.cjs`) now speaks first: `Wire.connect` resolves once the socket is up, and
    `pair` says `HELLO`, reads the `NONCE` the door says before that `HELLO`'s answer (Patterns' on the first byte, PlayMap's
    on connect) and proves it with `AUTH-PROOF`. `greeting` (`tests/interop/lib/net.cjs`), which row S0.1 uses to see Patterns'
    and PlayMap's wires each hear a nonce first, says a `HELLO` before it reads; for Patterns it first stays silent for 1.5 s
    and fails on any byte heard in that time, so S0.1 now holds the door itself at the pin, not only through Patterns' own
    tests. Stagewatch's own `PlayoutLink` already spoke first (the core's `HELLO` and its probe go on the lane as the socket
    comes up, and it writes no byte-order mark), so it is unchanged and stays level 0; a new check in `PlayoutLinkTests`
    (`SpeaksFirst`) holds it against a fake desk that says nothing until spoken to, its NONCE said only on the first line: the
    link's first line is `HELLO Stagewatch`, it proves the NONCE and pairs by that proof alone.
  - **What the rows read at the new pins.** No row reads Patterns' `decks` rows or its STATE's `control` row, so their new
    fields (a link's `level`, `t`, `id`, `verified`, `scope`; key ids) are held by no row yet; S7.1's sweep reads every line
    kept and found no secret in them. The VT rows' links to Patterns (S4.1, S4.3) pair by proof on the first-byte door, level
    0, amber, `plain` and `legacy` ("Patterns cannot prove itself yet — an older build"), as Patterns' hello still says no `cap
    peerlink` (its 98.10). PlayMap offers no LINK yet (its PM-9b): its links stay level 0.
  - **Validate,** `tools/test.sh build unit e2e interop` at the new pins: the build; the unit suite 6156 passed, 0 failed
    (SpeaksFirst among them); e2e 93 of 93; the interop self-check 75 of 75; the LAN 39 of 39 (S0.1 with Patterns' silent door
    among them); the laptop 5 of 5; offline 3 of 3; Patterns built with the .NET SDK 10.0.115 its global.json leads dotnet to.

- **PlayoutLink speaks LINK (SW23.1).** The desk's playout link proves itself with LINK on the `line` carrier (13.6.4) and
  takes Patterns' verdict only once Patterns' own proof checks out; it is pinned by that proof and records a floor.
  - **The rule, in one place** (`PlayoutProof.OffersLink`, in `src/Timer.Integrations/PlayoutProof.cs`). LINK is never
    chosen by a hello's `cap peerlink`: the cap is a hint (13.4.2), and Patterns' hello holds it back while its conformance
    table has a row not kept (its 98.10). LINK is chosen by what the operator gave the link and by the connection it is on.
    - An app key typed in the token's place (13.5.1's shape: Patterns' `ptk_`, PlayMap's `pmk_`) goes by LINK only, plain
      or TLS. It never goes as plain AUTH or AUTH-PROOF, and its key never crosses the wire.
    - A key a verdict enrolled goes by LINK only.
    - The pairing token goes by LINK, as the code, only inside TLS. On a plain socket it stays 13.6.8's level 0, as 2.22
      proved it.
    - A Patterns link set to TLS (`wss`), or pinned, or floored, dials TLS on the wire's own port (9697 tells TLS from
      plain by the first byte, 98.1). Set to `auto` and neither pinned nor floored, it dials plain, as in 2.22.
    - With no Show Bus id of its own the link offers no LINK. The desk gives its node id; the rig gives `--node-id`.
    - A Patterns that answers LINK as an unknown command (an older build) stays at level 0, amber, `legacy`, in 2.22's words,
      and the code is proved by one AUTH-PROOF. With an app key the link sends no proof and says that desk takes no app key.
  - **Enrolment (13.5.7).**
    - A code proved inside TLS to Patterns enrols a key at `follow`, and the verdict names its kid.
    - The link derives the key, HMAC-SHA256(K_code, "enrol\n" ‖ T), and takes it only when the kid matches. It adopts the
      key and proves with it from its next dial on, so a second link enrols no second key. The link up now still stands on
      the code (its record says `code`, scope `operate`).
    - The desk seals the key for this Windows user beside the token in Settings (`enrolled`, DPAPI). The seal carries the
      token's tag, so a token changed since starts without the key. The key never reaches a frame, a log, a journal row, the
      context or the settings' clear text. Readers name its kid alone.
    - A link standing on an enrolled key is at `follow` until Patterns' operator raises the key (KEY BIND on its Nodes page).
      It reads and sends no playout command, and its record is amber for `scope`. So a `wss` link that drove at `operate` on
      the code stands at `follow` from its first redial (a cable blip, a restart). At enrolment the desk's status line and the
      show log say so by the key's kid, before any press. For a link that must keep driving across a redial, the setup to
      recommend is an app key Patterns issued at `drive` (KEY MAKE), typed in the token's place.
    - A key Patterns no longer holds (KEY REVOKE, or replaced when the same code enrolled again) refuses every link that proves
      it. The refusal's words say so, with its kid, and how to recover: the status line's right-click offers "Forget the key
      … enrolled for this link" (`ForgetPlayoutEnrolled`, desk-only, one journal row). It clears the sealed copy, and once the
      refusal's hold ends the link proves its pairing token inside TLS again, where Patterns enrols a new key. Typing the token
      again does the same.
  - **Scope (13.5.3, Patterns' AppKeyScopes).** Every command a playout link writes to Patterns is `drive`'s: VIDEO, CUE GO,
    CUE STANDBY. A link Patterns stood at `follow` or `post` refuses each one here first, nothing sent, in words that name
    the scope and who raises it (`PlayoutLink.ScopeHeld`). Before any press, the link's status carries the same words and its
    light stays amber, never green, whatever its STATE says; the VT chip's entries are greyed with them (`PlayoutMenus.Why`);
    the record's `scope` flag is amber for the module's `vt_link`. A refusal Patterns itself sends is shown in Patterns' words.
  - **Receipts.** Patterns' `CUE GO` answered `Requested` reads accepted, and its `OK @id final` is the outcome. A command
    written as a connection drops is unconfirmed. Once the link proves itself again, `@rqN RECEIPTS` asks for it, and the
    command reads applied from Patterns' record; it is never sent again. A pong that says STUCK makes the show stuck.
  - **Floors and the trust verb.** `playout <link> floor lower` is a `ShowCommandKind` appended last (`PlayoutFloor`): a
    parser verb, a help line, high risk by `Copilot.Classify`, never in `ShowContext.Commands`, and desk-only like
    `playout <link> trust`. A line of it is refused at every door and by every executor. The desk's status-line right-click
    lowers a recorded floor (`LowerPlayoutFloor`), with one journal row; that is the one place the words name
    (`PlayoutRules.FloorWhere`). A link that holds only the pairing token, refused on a plain socket for a floor of PeerLink 1,
    says the withholding is its own (the token goes by LINK only inside TLS: set the link to `wss`, or lower the floor),
    never that the peer offers less.
  - **Readers.**
    - The frame's playout row appends `level`, `proof` and `scope` after `node`.
    - The `link:<name>` context item appends the link's standing ("PeerLink 1 · proved both ways with key … · scope …";
      "enrolled key …" for a key Patterns enrolled; a Patterns desk proved at level 0 by the token on a plain socket adds how
      it would prove both ways: `wss`, or an issued key).
    - The copilot's playout facts append `standing` and `scopeHeld`.
    - The rig's `links` line appends `standing`, `enrolled` (a kid) and `scopeHeld`.
    - `--playout` takes a transport after the kind (`NAME=HOST:PORT,patterns,wss`).
  - **PlayMap offers no LINK yet** (Mapper's PM-9b). A PlayMap link greets at level 0 whatever it holds, on
    `playmap.lines.v1` and on its TCP wire alike (a link set to PlayMap, heard as PlayMap, or holding a `pmk_` key).
    `PlayoutProof.PlayMapSpeaksLink` is the seam that ends this. It is held against the scripted peer offering LINK on both
    carriers: no LINK is sent; on the line channel the code is proved by AUTH-PROOF and the link reads level 0, amber, legacy.
  - **Patterns' operator's CLOSE: a contract question for the owner.** Patterns' Nodes page CLOSE ends an app link with
    `ERR LINK refused — closed by this desk's operator` (its OPEN L115: the line carrier has no disconnect word). This link
    reads what was said, a refusal, and holds `peerlink.hold.refused.ms` (a minute). 13.15.3 asks thirty seconds after a
    disconnect. The link does not guess a disconnect from a refusal's words. The question for the owner: should 13.6.4 give
    the line carrier a `closed` class (or a disconnect word) that a connector holds for 13.15.3's disconnect time?
  - **The scenarios** (`tests/Stagewatch.Tests/PeerLinkScenarios.PlayoutLink.cs`, PlayoutLink at level 1 against the scripted
    peer as Patterns' line acceptor, `final` and `receipts`, TLS by the first byte). Each check is named so it can be cited:
    - `PlayoutLink S1 — verified both ways` is S1. Run once with an issued key over plain and once with the code inside TLS.
      It holds HELLO, one `LINK 1 stagewatch <id> <cnonce> <kid>`, one `LINK PROOF`, and no AUTH and no secret on the wire.
      The acceptor's proof is checked. The record is live, level 1, proof mutual, with its kid and scope; over TLS it is
      pinned by the proof and floored. A command applies once under its request id. A matched pong is a clock sample, fit
      to time only over TLS.
    - `PlayoutLink S2 — a refused key is held` (S2), `PlayoutLink S18 — a key bound elsewhere` (S18) and
      `PlayoutLink S17 — a revoked key` (S17): each is refused, its connection ended, and the key held a minute, red, with
      no second LINK.
    - `PlayoutLink S4 — a machine between`: a verdict whose proof is the link's own is not taken, not pinned and not floored.
    - `PlayoutLink S5 — pinned, dialled over TLS`, `PlayoutLink S6 — CERTIFICATE CHANGED` (nothing past the handshake) and
      `PlayoutLink S7 — the floor` (refused for the floor, no AUTH-PROOF, then lowered by a person, after which it pairs at
      level 0).
    - `PlayoutLink S11 — silence`, `PlayoutLink S12 — the stuck show` and `PlayoutLink S13 — unmatched pongs`.
    - `PlayoutLink S14 — the final is the outcome` (the scripted peer's own receipts, on `VIDEO RESTART`), a refused command,
      and `PlayoutLink S14 — a GO caught by a pulled cable runs once`: the acceptor runs the command as the connection drops;
      then unconfirmed, RECEIPTS after the link proves itself again, applied, run once.
    - `PlayoutLink S14 — Patterns' CUE GO: Requested, then the final`: a `CUE GO` answered with the lines Patterns' wire writes
      at the pin (ControlService.Link's Settled, CueFinal.Line). `OK @id {"outcome":"Requested",…}` reads accepted and settles
      nothing; `OK @id final {"ok":true,"stage":"applied",…,"lateMs":1500}` is the outcome, applied, its lateness counted; a
      GO answered `Confirm` reads accepted, and its at-once `ERR @id final not run — …` is the outcome, refused.
    - `PlayoutLink S21 — enrolment` (after its STATE the link at `follow` is amber, its status and the VT entries say the
      scope), `PlayoutLink S21 — a forgotten enrolled key` (the enrolled key revoked, the refusal's words, forgotten by a
      person, the code proved again and a new key adopted), `PlayoutLink S22 — an older Patterns` and
      `PlayoutLink — PlayMap's seam` (its line channel and its TCP wire).
    - S19 is the existing group's S19, which reads every record and row these links published.
  - **For Patterns' conformance table (its S1 and S14 rows, NotKept).** Those rows name Patterns' own Stagewatch link
    (connector on `ws`). They wait because that link sends no command with a receipt; this unit does not change that link.
    What this unit adds over a real link is on the other carrier, with Stagewatch as the connector:
    - Over the real Patterns at the pin, lane row S4.6 asserts all of this: a LINK verified both ways with the code inside TLS;
      a pin by the proof to the certificate Patterns' wire shows; a floor; Patterns' `decks` rows listing the link at level 1
      from the rig's node, verified by the code; the enrolled key adopted by kid; and `playout patterns pause` applied in
      Patterns' words. A redial is not part of the row (below).
    - The redial with the enrolled key was tried in S4.6 by pulling the rig's cable until the link was down and putting it
      back. In both runs it held: the link proved again with the key Patterns enrolled within a second of the cable's return,
      Patterns listed it verified `link` at `follow`, and the link said its scope and refused `playout patterns play` on the
      rig, nothing sent. But the cable is the whole `stagewatch` host's, and the room's rig runs there beside the VT rig:
      Patterns' own link to the room's rig redialled too and, hearing two nodes at 10.99.0.2, withheld its bound key ("this
      desk's key is bound to Stagewatch interop-sw-1 — not sent to 10.99.0.2, whose public view is read"). In the second run
      it did not recover, and twelve rows after S4.6 failed for it. So the row does not pull the cable; the redial waits for
      a way to drop one connection (a rig control that ends one playout connection, or the netfilter step below). Patterns'
      link resolving a node by the latest hello at a shared address is a finding for Patterns' next round.
    - Against the scripted peer: the S14 checks above.
    Patterns' next round may cite S4.6 for its acceptor's S1 over a real Stagewatch connector, and
    `PlayoutLink S14 — a GO caught by a pulled cable runs once` for the receipts half of S14. Its own `ws` link's S1 and S14
    still end only when that link sends a command.
  - **What this unit did not do.**
    - A GO caught by a pulled cable is not a lane row. `lan.py` pulls a cable both ways, and a pulled cable does not lose an
      answer while it delivers its command: TCP delivers both late, or the link drops before the command is retransmitted.
      Losing one direction needs tc or netfilter in the namespace. The row is held against the scripted peer instead.
      **Open lane row (S4.8, for the plan's unit table; it was named S4.7 here before that number went to the redial with the
      enrolled key, SW23.1p):** "a GO caught by a one-way loss: unconfirmed, then RECEIPTS, then applied, run once" —
      `lan.py` drops Patterns→rig packets (nft in the namespace) once Patterns' wire log shows the `CUE GO` read, then lets
      them through; it lands with that netfilter step.
    - A Patterns link set to `auto` with a token does not try TLS first; it dials plain at level 0 as 2.22 did, and its
      standing points to `wss` or an issued key. **A question for the owner, tied to enrolment's scope:** should `auto` try
      TLS first against a Patterns desk (fixing G08's plain token for the default setup)? It would prove the code inside TLS,
      and so enrol, and the link would then stand at `follow` from its first redial (above) until Patterns' operator raises
      the key — today only a link set to `wss`, pinned or floored takes that path, by the operator's choice.
    - The Settings link rows and the Lower floor entries are WPF, compiled here and never seen: that walk-through is the
      maintainer's, on the PC, and was not run.
    - Patterns' CLOSE is read as a refusal (above).
  - **Lane row S6.1 is red at this pin, a race in Patterns' Stagewatch link (a finding for Patterns' next round).** In each of
    this unit's four LAN runs S6.1 failed ("Patterns following it by its name again" not within 20 s), and S7.4 with it,
    which reads the lockout tables only after every row passed. Patterns' log shows the cause: its link to the killed rig
    falls back to the typed address once the rig's hello goes, redials on 13.15.1's doubling wait (0.6, 1, 2, 4, 5 s), and
    its fifth dial lands about 12.6 s after the kill — when the lane's restarted rig has opened 19940 (preflight 17:55:12.515)
    but not yet said its first hello (17:55:13.168). Patterns links at 17:55:12.714 to "10.99.0.2", not to node
    interop-sw-1, holds back its key bound to that node ("this desk's key is bound to Stagewatch interop-sw-1 and is not sent
    here"), and stays live on the public view: `StagewatchLinkService.Resolve` (at 2515017) takes a typed address as a node
    only while that node's hello is heard live there, and a live link is never resolved again when the hello comes. Under
    load the rig opens its port later and Patterns' next dial finds the hello, which is why the row passed in earlier runs.
    Nothing this unit changed runs in the room's rig (it runs no playout link). The mend is Patterns': resolve a live
    address-target link again when a hello names the node at that address (or wait one hello period before dialling a
    typed address its node has left).

- **The interop lane made whole again (SW23.1p).** Nothing of Stagewatch's product changed: the lane proved no defect of
  Stagewatch's own.
  - **The pins.** `tools/interop/siblings.json` pins Patterns at ff01e34 (its Round 99.7, seen pushed on
    `claude/serene-pasteur-bq058o`); Mapper stays at 2ae7ac7b and AGMessage at d0e3961. Patterns' rounds 99.0 to 99.2 ride
    with the pin (the Eye's network: one card per proved id, its context's items by short ids, a `link:<id>` item for each
    link its wire accepted; one projection for the lights of STATE's `bus` rows, the Nodes cards and the context). No row
    reads the words or fields those moved: the rows read Patterns' `bus.stagewatch` row (its state, name, text and link
    record), its `decks` rows and its context's light and headline, and each held as before at the new pin.
  - **The finding, S6.1.** At 2515017 S6.1 (the rig killed and restarted) was red in every run of SW23.1: Patterns' link to
    the rig named the node only while its hello was live, so a redial landing between the restarted rig's port opening and
    its first hello took the bare address (`addr:10.99.0.2:19940`), held back the key bound to `node:interop-sw-1`, and stayed
    live on the public view at level 0 with nothing looking again. No key went to the unproved address. Patterns' Round 99.7
    is the mend: a live typed-address link looks again at who is heard at that address and redials once as the node whose
    key it holds. S6.1 passes as written at ff01e34, and is held tighter: Patterns must follow the rig as the node its key is
    bound to (its record naming `interop-sw-1`, live at level 1, both ways proved, under the kid that key makes:
    `notFollowingByKey` in `tests/interop/lan.interop.cjs`), not only by the hello's name.
  - **S7.4 had no cause of its own.** S7.4 ("no app's address is ever counted") fails whenever a row before it did not pass,
    because a row that throws never reads the lockout tables after it (`nobodyCounted`, its first check). At 2515017 its
    first check named S6.1, the only row before it that did not pass, so it threw before it read a table: the restarted
    rig's tables were never read for S6.1's window at that pin (S6.1 threw before its own `lockoutAfter`), and those runs'
    matrices are overwritten. At ff01e34 S6.1's `lockoutAfter` and S7.4's own read both show no address counted in either
    table. In this unit's runs it went red the same way twice, behind S8.1 and S8.4, each red for the bench's load (below),
    never for an address.
  - **S6.1b now holds whom the link follows.** It passed before only because it read the link live, which a link on the
    address's public view is too. It now waits, within the gone bound after the cable is back, for S6.1's check, then holds
    the settled record: the rig's id at level 1, both ways proved, `tls` pinned and the floor `{tls, level 1, mutual}` kept
    (the downgrade SW22.11 recorded, TLS at first use and level 0 under a kept floor, would fail it). One run caught the race
    here: the redial after the cable landed on the address (public view, key held back) and Patterns logged "Rig Hall
    (Stagewatch interop-sw-1) is heard at 10.99.0.2:19940 — dialling it again as that Stagewatch" 1.4 s later, after which
    the row read the link proved by the key, so the lane has seen 99.7's move do its work.
  - **S4.7, the redial with the enrolled key, is a row.** `tools/interop/lan.py` takes `drop <host> <addr>:<port>`: from inside
    that host it ends every established TCP connection to that address and port with the kernel's sock_diag destroy (the
    socket aborted, the far end sent a reset; this kernel has `CONFIG_INET_DIAG_DESTROY`, a kernel without it says so in the
    row's words). S4.6 now leaves its VT rig up, its link standing on the code with the key Patterns enrolled adopted, and S4.7
    drops that one connection: the rig's link proves itself again within 5 s (0.5 to 0.6 s in the runs) with the enrolled key
    (its kid, scope `follow`, pinned at the same pin, under its floor, amber for the one flag `scope`); Patterns lists it from
    `interop-sw-vt` verified `link` at `follow`, and no connection from that node still standing on the code; the link says its scope and refuses `playout patterns play` on the rig, 409, nothing sent, Patterns' clip
    still paused; and Patterns' own link to the room's rig is untouched, still following it by its key. The cable stays in,
    so the second-rig-at-one-address case SW23.1 met is not this row's. The one-way-loss GO row is renumbered S4.8 and stays
    open (above).
  - **The bench's load.** This host is shared with another tree's chain. In two LAN runs PlayMap's machine item read CPU
    97 to 98 % while that tree built (`dotnet build Patterns.sln`, its compiler server busy), red, so its doors closed: S8.1
    failed in one run, S8.4 in the other (S7.1 behind it, as S8.4 had killed AGMessage and the row's restart was never
    reached). Each was the bench, by the row's own words ("1 red: cpu — CPU 98 %"), not a row or an app; the rows are
    unchanged and the lane was run again at a quieter moment.
  - **Validate,** `tools/test.sh build unit`, `e2e` and `interop` at the new pins: the unit suite 6230 passed, 0 failed; e2e
    93 of 93; the interop self-check 75 of 75; the LAN 41 of 41 (S4.7 among them, S6.1 and S6.1b with their checks); the laptop
    5 of 5; offline 3 of 3.
  - **The e2e page-frame checks' race, named and mended.** The e2e lane's "draws a frame … inside a window" checks
    (`tests/e2e/pages.e2e.cjs`; `/countdown`, `/audience` and `/holding` had failed now and then beside another tree's load)
    failed twice in this unit's validate, each at the full 8 s while the pages beside it drew in under 0.5 s. The cause is the
    check's, not the load's: `window.js`'s `swapIn` sets the front frame at once and reveals it two painted frames later
    (`afterPaint`, at most 150 ms), and a state frame arriving in between paints `data-showing` as the page while no frame is
    visible yet; the check read the visible frame's index once, got -1, and Playwright's `nth(-1)` named the last frame, the
    hidden one, which never draws. The check now finds the visible frame on each try within the same 8 s. What the window
    reports to Stagewatch is said after the reveal, so the receipt is honest; only the page's own `data-showing` attribute can
    lead the reveal by those two frames (noted, not changed: no product change in this unit).
  - **Still open.** The one-way-loss GO (S4.8) waits for a netfilter step; a CI runner's kernel without
    `CONFIG_INET_DIAG_DESTROY` would fail S4.7 in its words (not proved here;
    *since then:* the runner's kernel has it, S4.7 passed in `main`'s run 12).
    Patterns' hello still says no `cap peerlink` (its 98.10), and PlayMap offers no LINK (PM-9b).

## The Eye sees Stagewatch as it is: the context by Show Bus §6 P1–P8 (2.24) — the units, upgrade notes, the release, and what this release did not do

2.24 is Train 7's Stagewatch release: Stagewatch's context — what `GET /api/context` and MCP's `get_context` answer, and what
Patterns pulls over its link every 5 s — keeps Show Bus §6's rules for the Eye, P1 to P8, so an Eye draws each app once and each
link as one edge to the node it reaches, proved or said not proved. It ships as **2.24.0**, a release of its own after 2.23.0 (cut on
45c94c1); no unit of 2.24 started before that head (rule R1). REMOTE.md's 2.24 section has every item and row of the context and
what a reader may rely on, FEATURES.md what operators see and NODES.md §4, §6 and §7 the node links' items. Nothing of a verb, a
frame, a receipt, the hello, the settings or the Companion module changed. Patterns' half of the train is its Round 99 (the plan's
P98: EyeNetwork, one projection for lights, the feed, the desk's and the wire's readers), then its Round 100 (the plan's P99:
another app's context posted over a verified PeerLink, `CONTEXT POST`). Round 99 is in flight: 99.0, 99.1, 99.2 and 99.7 are in
the lane's pin (ff01e34), 99.3 (04c2990, the feed) and 99.4 (6f5600f, the desk's readers) were pushed after it and are not pinned,
and 99.5 and 99.6 had not landed when these papers were written. By rule R3 the lane rows that read Patterns' Eye drawing this
Stagewatch wait for that round (below). PlayMap's half: its context names its peers and the timer it draws (its spine, cddf83b6,
in the pin); it offers no LINK yet (Mapper's PM-9b), so **its links stay at level 0** — legacy, amber, and they say so. *Since then
(SW24.1p):* Round 99 closed at 52e176b (99.3 the feed, 99.4 and 99.5 the desk's and the wire's readers, 99.6 the papers), the lane
pins it, and its rows S9.1, S9.2, S5.4 and S6.2b read Patterns' Eye drawing this Stagewatch; S6.2b found that a stuck show's
context was served stale, and SW24.1p mends it (below). *Since then (SW24.1t):* Round 100 closed at a794633 (`CONTEXT POST`,
a told link closing until its socket ends, the Stagewatch link's rise published whole), and the lane pins it with no row weakened and
one row added (below). *Since then (SW24.1u):* Patterns' Round 101 closed at d7ef79a (a repair round: a speaker message whose
request never reached a connection is not-sent), and PlayMap's two fix batches of 2026-11-16 are at cf576ffc (its Stagewatch link
writes no ping before the connection's first message is read); the lane pins both with no row weakened, three rows added and one
held tighter (below). *Since then (SW24.1v):* PlayMap's five fix batches of 2026-11-17 are at 158d0b32 (one product change: a
Folder camera's words stand in STATE's scan block only while it waits for the picture they ask for); the lane pins it with every
row held as it was (below). *Since then (SW24.1w):* PlayMap's batches of 2026-11-17 and 2026-11-18 are at d27c894c (one product
change: its approval desk sink keeps an offer's refusal apart from its pull's own problem, a sink no host of PlayMap's switches
on); the lane pins it with every row held as it was (below).

### The units

Each is one commit on this branch (`git log --oneline` names it `Stagewatch 2.24 SW24.k: …`). *Each unit's notes*, below, has what
it did and left in its own words, as written when it landed.

| Unit | Commit | What landed | What it left |
|---|---|---|---|
| SW24.1 | 61e300e | The context by §6 P1–P8 (`ShowContext`, `ScreenWindows`, `PlayoutLink.PeerNode`, `PlayoutProof.Use`): each playout link a `link` item with one row to `@<node id>`, its node said proved or not; each link accepted on `/ws` a `link:ws:<id>` item with its row, the rest in `link:unproved`; `clock:<node id>`; `timer -feeds->` only a timer page; `serves` rows to grant holders; the `vt` item fed by its node; P5 over the schedule and `vt`; P6 kinds; P7 order; P8 words; `ShowBusSpecTests` holding each rule kept; lane rows S1.5, S1c.3, S4.3, S4.4 read the new shapes | no lane row proves Patterns draws the rows (Round 99's feed is not pinned); a withdrawn grant's grey `serves`; `/layout` counted as no timer page; `follows` for every accepted link |
| SW24.1p | bc41663 | The lane at Patterns' Round 99 (52e176b, closed): S9.1 one card per app on Patterns' Eye (each rig drawn once, by the id its link proved, one edge whose source is `link` and whose record is the link's own, no deck); S9.2 Patterns reads the rig's 2.24 rows (each `@` end placed on one edge, no cut edge, the level-0 `link:ws:` items lighting no app green; the counting of ends it draws no card for compared at 0 = 0); S5.4 the window chain as far as the pins give it (the thing and its withdrawal); S6.2b held tighter with the stuck rig on Patterns' Eye and on the rig's own context; every existing row held unchanged. The one defect of Stagewatch's own the lane proved, mended: a stuck show's context was served stale, and every door now serves its stuck form (`ServedContext`, desk and rig), with a check on injected time | S9.2's counting half unexercised (no rig row names a node Patterns draws no card for); S5.4's `serves` edge (no row for a held grant on this bench) and Patterns' screen-to-window edge (its OPEN L107); AGMessage's displays on Patterns' Eye (Round 100 and AGMessage's unit) |
| SW24.1q | ec28135 | The review of SW24.1p's mend, read by two adversarial readers after it landed, and the unit's own review: one rule for every door a reader asks (`ServedContext.Stuck`, `IShowControl.ServedStuck`: the hub's frame stale — stuck, or turned over since a stall and not yet published, `SnapshotHub.Resuming` — the context resuming until a build from a frame made after the stall, or the build older than `PreflightWire.MaxAge`, 3 s, on the hub's clock), read by `GET /api/context`, `get_context`, `GET /api/state`, `get_state`, `get_running_order`, the preflight's stuck answer and Companion's `STUCK` pong; `/ws` by the hub's `FrameStale`; so no context or frame from before a stall is served live after it, and the first turn after a stall builds at once (`MarkAlive`, `Due`); the stuck headline carries no schedule offset; `GET /api/state` marks a stuck show's frame `"stuck":true` at its end with the stuck verdict, and MCP's `get_state` and `get_running_order` answer the stuck words (MCP's instructions say so; the endpoint's `stuck` is required); the desk and the rig turn and serve through the one helper; the fences on injected time, in e2e and in S6.2b; the served pair's cost measured | The stuck form's other items as at its `at` (P5 asks no more); Companion's `SNAPSHOT` keeps its own stuck word (the pong's `STUCK`); `/ws` turns at a stall's start by the hub's flag, up to 750 ms after the asked doors; the preflight ages on its own clock, the context on the hub's; the desk's door held by the unit check's source fence, its walk-through the maintainer's PC work |
| SW24.1r | 6931ddc | The review of SW24.1q's fold-in, read by two adversarial readers after it landed: the context and the preflight built by time on the hub's clock (`ServedContext.Due`: a turn that finds the last build `PreflightWire.BuildEvery`, 1 s, old), served live while no older than `PreflightWire.MaxAge` = the hub's 3 s bound plus that 1 s (4 s), so a slow but live show thread is never served stuck and every asked door turns at a stall's start with the hub; Companion's answered `SNAPSHOT` (the subscribe answer's too) marked stuck by the one rule, and the module drawing no frame while stuck, asking `SNAPSHOT` at the first pong without `STUCK` and keeping `ACCESS` across a stuck; the lows (flags read before the pair, the context's resuming mark from the hub's own verdict, the stuck words); the fences on injected time, at the Companion door and on `/ws`, and the desk's due line held whole; the unit's own review folded in (the desk keeps building before its frame, so no frame of its carries a pre-stall verdict as current; the context's stuck words; the papers' `/ws` timing) | The rig's frame at the turn that ends a 3 to 4 s stall carries the verdict judged before it (open, below); the preflight's stuck words (decision 16's); the preflight's clock beside the hub's; the module's package version moves with the app on the PC; the desk's walk-through the maintainer's; the flag-before-pair order held by reading, not a check |
| SW24.1s | cf1817a | The items SW24.1r's fold-in left open: no frame carries a verdict judged before a stall as current (`SnapshotHub.MadeBeforeStall`: the show thread stuck, or resuming and the judging older than the alive mark that ended the stall; `PreflightWire.Carried`'s one new term, read through `ServedContext.FrameVerdict` by the rig's `Frame()` and the desk's `BuildSnapshot` alike), so the rig's frame at the turn that ends a stall carries the stuck verdict and the desk's the one judged in its turn; one clock: the preflight judged and stamped on the hub's clock beside the context pair (`ServedContext.PublishPreflight`) and served by the one rule and that age (`ServedContext.Preflight`, `IShowControl.ServedPreflight`, which `GET /api/preflight` and MCP's `get_preflight` read; `IShowContext.PreflightJson` and the wall-clock `PreflightWire.ServedNow` and `PreflightResult.VerdictAt` gone), the wall clock dating only the `at` a reader sees; the flags-before-pair order held by a deterministic check (`ReadOrderKept`: the show thread's build run inside the reader's first clock read); the wall clock stepped an hour each way moving no door (`WallClockKept`, `SlowThreadKept`, the preflight route's test) | The preflight's stuck words (decision 16's, the owner's); on the rig the frame of the turn that ends a stall still carries the windows and desk word of the build before it (its order is kept; its verdict no longer); the desk's walk-through the maintainer's |
| SW24.1t | b59c654 | The lane at Patterns' Round 100 (a794633, closed): the pin moved and every row held as it was (the run before any row moved: LAN 44 of 44, laptop 5 of 5, offline 3 of 3; the unit's whole validate after: unit 6256, e2e 94 of 94, self-check 75, LAN 45 of 45, laptop 5 of 5, offline 3 of 3); S4.6, S4.7 and S9.1 read 100.5's `told` false on the open accepted link (STATE's `decks` row, EYE JSON's accepted row) and S4.7 the dropped connection's grey ended row untold; S6.2b reads the operator's frame and its verdict, `/api/preflight` and MCP's `get_state`, `get_running_order`, `get_context` and `get_preflight` stuck in the same moment by the one served-stuck rule (Companion's door stays S8.3's, `/ws` is not read); S9.3 (new) reads that no app posts its context to Patterns (`bus.posted`, `bus.postRefused`, `bus.apps[].posted`, the journal's `ContextPost` rows, `patterns.log`'s refusal summaries); no product change | A closing link's `told` window (no outside way to make Patterns tell the link its last word, and no linger on a desk); a real app's `CONTEXT POST` (no poster at these pins); S9.2's counting half and S5.4's `serves` edge, unchanged at this pin; the turn-over frame's verdict not observable from outside |
| SW24.1u | 30e6370 | The lane at Patterns' Round 101 (d7ef79a, closed) and PlayMap's two fix batches of 2026-11-16 (cf576ffc): the pins moved and every row held as it was (the run before any row moved: LAN 45 of 45, laptop 5 of 5, offline 3 of 3; the unit's whole validate after: unit 6256, e2e 95 of 95, self-check 76, LAN 48 of 48, laptop 5 of 5, offline 3 of 3), Patterns built with the .NET SDK 10.0.404 its `global.json` now names and Mapper with 10.0.404, the newest this bench has; S2.1d (new) holds PlayMap's link to the rig one connection past its 12 s drop bound, in the rig's own record (its `nodes` line's new `connectedAt`, the time the rig accepted each socket); S2.1b holds PlayMap's refused link one socket, one link at every read, through its watch while the rig keeps it open; S3.8 (new) reads Patterns' speaker message not-sent in both of 101.2's words, with the rig's cable pulled, and reaching the rig never; S3.9 (new) reads one the rig took and never answered unconfirmed; the lane's build line names the SDK of a sibling with no `global.json`; no product change | The order of PlayMap's first ping against the rig's first message (no outside reader sees it); a keyless PlayMap link asked for a viewing code (no lane row has a rig with one); 101.3 and 101.6's Nodes-line words (no reader of the lane's sees them) |
| SW24.1v | 1f4e017 | The lane at PlayMap's five fix batches of 2026-11-17 (158d0b32): the pin moved and every row held as it was, none moved (the implementer's run at the new pin: the self-check 76, LAN 48 of 48, laptop 5 of 5, offline 3 of 3, unit 6256, e2e 95 of 95; the unit's whole validate after the review: unit 6256, e2e 95 of 95, self-check 76, LAN 48 of 48, laptop 5 of 5, offline 3 of 3), Patterns built with the .NET SDK 10.0.404 its `global.json` names and Mapper with 10.0.404, the newest this bench has; no row, no driver and no product change | No lane row reads PlayMap's one product change, fix-scan-cue-words (STATE's scan block, a scan's stage, a Folder camera): the lane drives no scan, and a scan driver is a new mechanism (open, with its design) |
| SW24.1w | this commit (`git log --grep SW24.1w`; its hash goes in the next papers commit) | The lane at PlayMap's batches of 2026-11-17 and 2026-11-18 (d27c894c): the pin moved and every row held as it was, none moved (the implementer's run at the new pin, before any row moved, Stagewatch built with the unit's four changed files: the self-check 76, LAN 48 of 48, laptop 5 of 5, offline 3 of 3, then unit 6256 and e2e 95 of 95; the unit's whole validate after the review: unit 6256, e2e 95 of 95, self-check 76, LAN 48 of 48, laptop 5 of 5, offline 3 of 3), Patterns built with the .NET SDK 10.0.404 its `global.json` names and Mapper with 10.0.404, the newest this bench has; no row, no driver and no product change | No lane row reads PlayMap's one product change, fix-sink-refusal-words (its approval desk sink's `Problem`): no host of PlayMap's switches the sink on and its words reach no STATE, so the lane cannot drive it (open, with what it waits for); S3.5 and S3.7 drive PlayMap's collect of the rig's approvals, which goes through its Stagewatch link, not the sink |

The release's papers (SW24.2) are this section, REMOTE.md's 2.24 section, FEATURES.md's 2.24 entry, and the sentences of NODES.md,
README.md and ECOSYSTEM.md that had gone stale; they change no code. Between 2.23's head and SW24.1, one commit of the plan
folder only (a2f38b0, `Ecosystem: …`, `docs/ecosystem/`): the resume guide at 2.23's close and Round 99.7.

### Upgrade notes

For a reader of the context's old rows (an Eye, a dashboard, a script or an AI reading `/api/context` or `get_context`):

- **No row runs from the timer to a link any more.** 2.22's `timer -follows-> link:<name>` (each playout link) and `timer -hears->
  link:<slug>` (every other link) are gone. A playout link's own row is `link:<name> -controls-> @<node id>` — `follows` for a
  Patterns link whose key Patterns stood at `follow` or `post` — in its record's light, and only while its node is known; an
  integration's link has no row.
- **`link:<name>` of a playout link is kind `link`**, not `playout`, and so is vMix's item. Its words gain the node at its other end
  after the link's own words ("node 9f8e7d6c", "node 9f8e7d6c, not proved", "no node id proved or named yet"); the flags and the
  standing 2.23 put at the end stay after them.
- **`clock:<name>` is now `clock:<node id>`**, once per node, and it is there green with its error once the link measured its peer's
  clock, not only amber while apart: a reader that took any `clock:` item as a fault reads its light.
- **New items**: `link:ws:<node id>` for each node whose link on `/ws` LINK verified or a bound node key proves, with its row
  `@<node id> -follows-> link:ws:<node id>`; `link:unproved`, counting the others; `vt`, the VT countdown, with its row from the
  clip's node. The `peers` rows are as they were.
- **The context's light is amber while a show app is linked at level 0** (PlayMap and AGMessage at these pins): 13.16.5 makes each
  such accepted link amber over green, and the light is the worst of every item. The headline does not count them and stays the
  show's own, so a reader that showed the light as the show's health reads it beside the headline and the `timer` item. This is a
  choice the owner may want to see on a real show (an Eye card or a Patterns deck key goes amber with the show's own headline while
  PlayMap or AGMessage is connected).
- **`timer -feeds-> window:<name>` only for a page that draws the timer** (`/viewer`, `/clock` unless `timer=0`, `/holo`,
  `/producer`, `/audience`) shown as sent; 2.22 drew it for any page. New: `window:<name> -serves-> @<holder id>` for each grant on
  the holder's own key-verified link that went to it.
- **The items' order**: reds, ambers, then the items with a row to another node up to `context.items.first` (12), then the rest;
  the timer is no longer first whatever its light. A reader that took `items[0]` as the timer finds it by its id.
- **A stuck show thread** turns `schedule` and `vt` red with the stuck words too, not only the timer.
- **No message's words leave the desk**: a message's or nudge's cue item says "message sent" with no text, and `recent` lines say "a
  message went to the speaker's screen (its words stay on this desk)" or "an audience question came in (…)", and keep a proposed
  `message` or `notice` line's verb and outcome without its words.
- **A window's words** end with "a browser (…) on this PC" or "… on the network" while a plain browser holds it by its own address,
  in the context and in Screens → Windows.
- Nothing else: no setting, verb, frame field, receipt, hello field or §14 number changed, and nothing of the Companion module.

### The release (the maintainer's, on the PC)

```pwsh
pwsh tools\smoke.ps1                                           # the PC checks below
pwsh tools\release.ps1 -Version 2.24.0 -ModuleVersion 2.24.0   # app, module, installer and release date move together
```

The tree's versions still read 2.16.0 (`src/Timer.App/Timer.App.csproj`, `companion-module/package.json`): as in 2.22's and 2.23's
papers, nothing here bumps a version or makes a tag; `release.ps1` moves them on the PC. 2.24.0 goes after 2.23.0, from the commit
that carries this section. No file of the Companion module changed in 2.24; it takes 2.24.0 with the app, as each release's module
does. A tag waits for CI's interop job beside the other jobs (the owner's answer S-interop-gate), at the pins
`tools/interop/siblings.json` holds for this release — Patterns' pin moved by SW24.1p, SW24.1t and SW24.1u, Mapper's by SW24.1u, SW24.1v and SW24.1w, AGMessage's as SW23.1p left it — each sibling
built with the SDK its own `global.json` names (`tools/interop/sdk.sh`):

| Sibling | Pin | What it is | SDK |
|---|---|---|---|
| Patterns | d7ef79a | its Round 101, closed (a repair round: 101.2 a speaker message whose request never reached a connection is not-sent; 101.3 and 101.6 the Nodes line's words; 101.5 the SDK pin moved), on its Round 100 (a794633: `CONTEXT POST`, a told link closing for every reader), its Round 99 (52e176b: the Eye's network) and Round 98's acceptor (2515017) | 10.0.404 (`global.json`, `rollForward` `latestPatch`) |
| Mapper (PlayMap) | d27c894c | fix-sink-refusal-words (f8282af0: the sink that offers its assistant's proposals to a Stagewatch's approval desk keeps an offer's refusal apart from its pull's own problem; no host switches the sink on) and four batches of CI and tests only, on 158d0b32's fix-scan-cue-words (a Folder camera's words stand in STATE's scan block, as the stage `waiting`, only while it waits for the picture they ask for) and cf576ffc's fix-link-first-ping (9b7d1fca: its Stagewatch link writes no ping before the connection's first message is read); no LINK yet | names none (no `global.json`): the newest SDK the machine has, 10.0.404 here |
| AGMessage | d0e3961 | 0.5.0 (`engines` Node ≥ 24.11) | not .NET |

**§14's `landed` list, as it stands**: `*Landed (§14): Stagewatch, Patterns, Mapper.*` (docs/SHOWBUS.md), unchanged by 2.24.
`tools/showbus-copies.sh` run over the lane's clones at the pins says Patterns' and Mapper's copies hold the master (body
9ca83889…, peer f36847cf…); AGMessage's is not compared, as its 1.3 copy has not landed (AGMessage 0.6.0, another session's branch,
still carries Show Bus 1.2). The master's body did not change in 2.24.

Stagewatch has no `global.json` and builds with the newest .NET 10 SDK; this bench has had 10.0.404 beside 10.0.115 since
2026-11-16, so Stagewatch (and Mapper) now build here with 10.0.404. **Stagewatch's CI runs only on
main, tags and pull requests**, so nothing of 2.24 has run there from this branch (this session cannot see the repository's
secrets either; *The interop lane in CI*, above, has the maintainer's steps).

**The PC checks** (`pwsh tools\smoke.ps1`): 2.24 adds no UiSmoke check, and nothing of it has been seen in the running app. The
suite's seven Windows-only checks (`Bench.OnWindows`) run only there, as in 2.23: the temp fence's file held by another handle,
the machine id (WMI), report file names, the Slides agent's real loop (PowerPoint), a trigger secret protected at rest (DPAPI), a
crafted master licence file rejected, and an owner-only file and its backup written whole on Windows.

### What this release did not do

- **Never seen running: the WPF desk of 2.24** — the window words in Screens → Windows that now say where a plain browser holds a
  window. WPF compiles on Linux and is never claimed as seen; the walk-through, `pwsh tools\smoke.ps1`, the seven Windows-only checks
  and the release itself (`tools\release.ps1 -Version 2.24.0 -ModuleVersion 2.24.0`) are the maintainer's, on the PC, and were not
  run here.
- **Train 7's interop rows: what the lane proves at Patterns' Round 99 (SW24.1p), and what stays open.** Proved, on the LAN at
  Patterns 52e176b: one card per app id on Patterns' Eye, the room's rig and a rig linked to Patterns' wire by LINK each drawn once
  by the id its link proved, one edge each whose source is `link` and whose record is that link's own, and no `deck:` card (S9.1);
  Patterns reads this Stagewatch's 2.24 rows, every `@` end placed on one edge (a link item's row on the record edge, a row to an app
  it draws as one claim edge), no edge cut (`left.edges` 0), and the level-0 `link:ws:` items lighting no app green (S9.2); a stuck rig
  drawn on Patterns' Eye as 13.16.1 gives it, its card no better than amber with the stall's words, the same counting things as before
  the stall each `? — no time shown` and red, and all as before once it turns over, while the rig's own context keeps §6 P5 (S6.2b).
  Open, each with what it waits for:
  - **S9.2's counting half.** EYE's `unplaced` equals the rig's own count of `@` ends Patterns draws no card for, but at these pins
    that count is 0 on both sides (every row of the rig's ends at Patterns or at PlayMap, which Patterns draws), so a Patterns that
    never counted would pass: the row records it as not exercised. It waits for a lane step that gives the rig a row to a node
    Patterns has no card for (a third node linked to the rig's `/ws`, the next lane unit that adds one).
  - **The plan's "every link green" for a stuck rig** does not hold, and the contract says why: 13.16.1 makes a stuck show's link
    △ amber "says its show is stuck", which Patterns' record does (`PeerLinkMachine.cs:1040` at 52e176b) and S6.2b asserts; at these
    pins the rig's link is amber anyway, flag `scope` (the verdict's scope word, held, below). eye.md's "the link edge stays green"
    (its §5 and the lane list) is the design's word against the hashed contract; the spec edit decides, and the row moves with it.
  - **The window chain (eye.md §3.3).** S5.4 proves the half that stands: the window Patterns holds is the rig's window item and a
    thing of the rig's card on Patterns' Eye (source `told`, in the item's light), and it leaves the Eye with its withdrawal; the
    `serves` rows and edges are compared at zero (none written, none drawn), which proves no edge. On this bench the grant
    stays `held` (no page opens without WebView2, S5.1's finding), and §6 P4 as Stagewatch keeps it writes a `serves` row only while
    the holder shows the window (green) or it is sent or opening (amber) (`ScreenWindows.HolderLight`,
    `src/Timer.Core/ScreenWindows.cs:919`), so no `serves` edge is drawn here: it waits for a grant that opens (S5.1w, the Windows job
    or the walk) or for the owner's word on whether a held grant gets a row (P4 gives one per holder but no light for a holder that
    has opened nothing; a `sent` grant, not yet acknowledged, gets amber where a `held` one gets none). The other half — an edge of
    Patterns' own from the screen that shows the window to it — is Patterns' OPEN L107 at 52e176b ("this desk draws no edge of its
    own from a screen to the granted window it shows").
  - **AGMessage's displays on Patterns' Eye** wait for AGMessage's own unit that posts (its AG-10): Patterns' half, `CONTEXT POST`
    over a verified PeerLink, landed in its Round 100 (100.1, `2365871`, in the pin since SW24.1t), and its OPEN L127 at a794633 keeps
    the posting apps open (an app that posts nothing is drawn by its hello alone); no row is added for them.
  - **At Patterns' Round 100 (SW24.1t).** The lane pins a794633 and every row stands as it was, none weakened: the run at the new pin
    before any row moved was whole (LAN 44 of 44, the laptop 5 of 5, offline 3 of 3). Proved in addition: an accepted link open is
    `told` false on STATE's `decks` row and on EYE JSON's accepted row (S4.6, S4.7, S9.1), and the connection lan.py's drop ends is a
    grey ended row with `told` false, since Patterns said no last word to it (S4.7); while the rig's show thread is stalled the operator's
    frame with the stuck verdict, `/api/preflight` and MCP's `get_state`, `get_running_order`, `get_context` and `get_preflight` say
    stuck in the same moment by the one served-stuck rule, beside the context and `GET /api/state` (S6.2b; Companion's door is S8.3's,
    in a stall of its own, read as the module's `network_ready`, and `/ws` is not read there); and no app posts its context to Patterns
    at these pins, which its STATE (`bus.posted` empty, `bus.postRefused` 0, no `bus.apps` row `posted`), its journal (no
    `Remote`/`ContextPost` row in the run) and its log (no refusal summary in the run) say (S9.3). Open, each with what it waits for:
    - **A closing link (100.5's `told` window).** The lane cannot make Patterns tell the rig's accepted link its last word: the
      operator's CLOSE and KEY REVOKE are the desk's alone (`src/Patterns.App/Services/ShowActions.Nodes.cs:28` and `:56` refuse
      every other origin, the wire's among them), the bench's control lines are `clip`, `propose`, `trust` and `exit`
      (`tools/Patterns.Bench/BenchControl.cs:193-207`), and the other last words (a new token, an oversize or unreadable line) are
      the desk's or the link's own. Even told, the window is one line's flush: `ControlService.CloseLinger` is zero on a desk
      (`src/Patterns.App/Services/ControlService.Link.cs:140`; only Patterns' own tests widen it), so a `told`-and-not-ended read from
      outside would be a timing row, which the lane does not add. What would prove it: a bench control line that presses the desk's
      CloseLink as its operator does (`close <t>:<id>`) and a bench option setting `CloseLinger` (a second), so the lane reads the
      row `told` and not ended, `bus.apps` and the Eye counting it as no open link (its edge grey, counted by nothing, the card the
      hello's alone) through the linger, and the grey row with `told` true at the socket's end; Patterns' work, then a lane row. Beside
      it, Patterns' OPEN L131 (a link on no list for a moment at its connection's end) is why S4.7 waits for the ended row rather
      than reading it once.
    - **CONTEXT POST from a real app.** S9.3 proves the absence only. A row that reads a posted context on Patterns' Eye (the told
      cluster on the poster's card, `bus.posted`, the journal's first-keep row, the posted-ended headline once its link closes) waits
      for an app that posts: a Stagewatch connector unit with `CONTEXT POST` (no unit of the plan names one), PlayMap's PM-12 or
      AGMessage's AG-10. The lane's own wire client is no app and posts nothing in one's place.
    - **S9.2's counting half and S5.4's `serves` edge** do not move at a794633: EyeNetwork changed only the closing words of an
      accepted link's edge (100.5) and EYE JSON only appended `told`, so `unplaced` is still compared at 0 = 0 (it waits for a rig row
      to a node Patterns draws no card for) and no `serves` row or edge is written or drawn for a held grant (it waits for S5.1w, a grant
      that opens on the Windows job or the walk, or the owner's word on a held grant's row); Patterns' OPEN L107 still holds its
      screen-to-window edge open at a794633.
    - **The stuck rig's turn-over frame.** The rig's frame at the turn that ends a stall carries the stuck verdict (SW24.1s), but no
      field of the frame dates its verdict, so the lane cannot tell a judging from before the stall from one made after it in the
      first frames after the turn-over; S6.2b holds the doors while stuck, and SW24.1s' checks on injected time (`SlowThreadKept`,
      `ReadOrderKept`) hold the turn.
  - **At Patterns' Round 101 and PlayMap's two fix batches (SW24.1u).** The lane pins Patterns d7ef79a and Mapper cf576ffc, and
    every row stands as it was, none weakened: the run at the new pins before any row moved was whole (LAN 45 of 45, the laptop 5
    of 5, offline 3 of 3), and so was the unit's whole validate with the new rows (LAN 48 of 48, the laptop 5 of 5, offline 3 of 3),
    Patterns built with the .NET SDK 10.0.404 its `global.json` now names and Mapper, which names none, with 10.0.404, the newest
    this bench has (each read from the lane's own build line). Proved in addition: PlayMap's link to the rig,
    given its own key afresh, stays one connection past its 12 s drop bound — the rig's own record keeps the one socket it accepted,
    and PlayMap's STATE says the link live and paired at every read until 16 s after that socket was accepted (S2.1d): with the real
    apps, the link, which since cf576ffc writes its first ping only after the connection's first message is read, stays live past
    its drop bound because the rig speaks first (the reliance fix-link-first-ping's own tests, against a fake Stagewatch, could not
    hold); the row does not tell this pin from the one before it, against a rig that speaks first an early ping was harmless too;
    PlayMap's link refused for the free key keeps the one socket it was refused on, one link at every read, through S2.1b's watch
    while the rig keeps the refused link open (no redial while refused; run 476's case, a link refused and closed, is the open
    viewing-code row below); a
    speaker message Patterns sends while its link cannot reach the rig ends `not-sent` in 101.2's words, both of them — 'no connection
    to Stagewatch <name> could be made' with the rig's cable pulled, 'the link to Stagewatch <name> dropped before it was sent' with
    the cable pulled and Patterns' connections to the rig ended as the message waits — in Patterns' STATE (`stage.speakerAck`) and one
    journal row each, and neither reaches the rig (S3.8); and one the rig took and never answered stays `unconfirmed`, 'no answer in
    4 s', and is on the rig's speaker screen once its show thread turns over (S3.9). Open, each with what it waits for:
    - **The order of PlayMap's first ping.** That the rig heard nothing of PlayMap's on a socket before its own first message is not
      read: the link is TLS (no capture of the lane's sees its messages), the rig keeps no per-socket order of first messages
      (`WebServer`'s `/ws` client records its accept time, which `connectedAt` now says, and nothing of the order), and PlayMap
      records none. It waits for a reader of that order: the rig's `nodes` line saying, per socket, whether a message came in before
      its first one went out (a field the web server would have to keep, a Stagewatch change of its own unit), or a PlayMap STATE field
      for its first write; S2.1d holds only the liveness it buys, and adds no row that restates liveness as order.
    - **A link the rig shuts (a viewing code asked).** The run-476 test's own case — a keyless PlayMap link that the rig's viewing-code
      door refuses and closes unread — has no lane row: the room's rig runs with no `--view`, and every row reads it so. It waits for
      a row with a rig of its own started with `--view` (as the VT rows run one) and PlayMap's operator line linking to it with no
      key; PlayMap's `link` control line takes a key file today (`tests/interop/apps/playmap.cjs`), so a keyless line comes first.
    - **The unconfirmed leg's other shape.** S3.9 makes the rig hold the request by stopping its show thread (its web server answers
      `accepted` 3 s after it took the request, the answer lost in the pulled cable, within Patterns' 4 s); a rig whose web server
      never answers at all has no control line, so the 'connection closed before Stagewatch <name> answered' words are not read.
    - **Patterns' 101.3 and 101.6** changed only what the Nodes line draws beside a key's standing (the approval desk's words); STATE
      does not carry them, and no row of the lane reads the Nodes line, so no row is added.
  - **At PlayMap's five fix batches of 2026-11-17 (SW24.1v).** The lane pins Mapper 158d0b32 (Patterns d7ef79a and AGMessage
    d0e3961 as they were), and every row stands as it was, none moved: LAN 48 of 48, the laptop 5 of 5, offline 3 of 3, Patterns
    built with the .NET SDK 10.0.404 its `global.json` names and Mapper, which names none, with 10.0.404, the newest this bench has
    (each read from the lane's own build line). Of the five batches four are CI and tests only (fix-ci-windows-bounds f8e038a7 and
    fix-ci-stall-measure dd4d82f5, whose scheduling probe in every test host stays off unless `PLAYMAP_SCHEDULING_PROBE=1`, which
    the lane never sets; fix-foldercamera-cue-words 1a6386db and fix-small-test-items ab22f621), and the lane builds only
    `tools/PlayMap.Node`, so they reach no row. Open, with what it waits for:
    - **What the lane does not prove of fix-scan-cue-words.** PlayMap's one product change of the five (158d0b32:
      `CuedCapture.cs`, `FolderCamera.cs`, `ScanRunner.cs`) makes a Folder camera's words stand in STATE's `scan` block, as the
      stage `waiting`, only while it waits for the picture they ask for; no verb, STATE field or wire word was added. No driver of
      the lane starts a scan, reads STATE's `scan` block or a scan's stage, or names a Folder camera (`git grep` over
      `tests/interop` and `tools/interop` finds none), so the lane proves of it only that PlayMap builds and that every other row
      holds at the pin; PlayMap's own `FolderCameraWordsTests` hold the change. A row for it waits for a scan driver of its own
      unit, a new mechanism: `tests/interop/apps/playmap.cjs` starting PlayMap's node with a Folder camera on a folder the driver
      writes into (manual, so the camera waits for `SCAN NEXT`), the scan begun over PlayMap's wire, and a row reading STATE's
      `scan` block at every step: the camera's words, stage `waiting`, while it waits for a picture and the folder holds none, and
      those words gone once `SCAN NEXT` takes the picture the driver wrote, through the settle and the read until the next cue's
      words. It is a row about PlayMap alone (no other app reads a scan), so it may as well stay with PlayMap's own tests.
  - **At PlayMap's batches of 2026-11-17 and 2026-11-18 (SW24.1w).** The lane pins Mapper d27c894c (Patterns d7ef79a and
    AGMessage d0e3961 as they were), and every row stands as it was, none moved: LAN 48 of 48, the laptop 5 of 5, offline 3 of 3,
    Patterns built with the .NET SDK 10.0.404 its `global.json` names and Mapper, which names none, with 10.0.404, the newest this
    bench has (each read from the lane's own build line). Of the five batches four touch CI, tests and tools only
    (fix-ci-nodehost-measure eccb35a0, fix-ci-nodehost-mend 7ffde5c6, fix-ci-priority-measure 15499771 and
    fix-preflight-priority-leak d27c894c, whose `PLAYMAP_NODEHOST_*` and `PLAYMAP_SCHEDULING_PROBE` the lane never sets, and
    whose priority probe is a project template, `tools/priority-probe/PlayMap.PriorityProbe.csproj.in`, outside what the lane
    builds), and the lane builds only `tools/PlayMap.Node`, so they reach no row. Open, with what it waits for:
    - **What the lane does not prove of fix-sink-refusal-words.** PlayMap's one product change of the five (f8282af0,
      `src/PlayMap.Engine/Assistant/StagewatchProposalSink.cs`) makes the sink that offers its assistant's proposals to a
      Stagewatch's approval desk keep an offer's refusal (a 4xx to `POST /api/proposals`, "<desk> did not take apN: <status>
      <error>", cleared only when the desk takes an offer) apart from its pull's own problem (a pull that could not read the desk or
      whose collect was refused, cleared only by a pull that asked the desk and had its answer); a pull that asks the desk nothing
      changes neither, where before it cleared the refusal's words. No verb, STATE field or wire word was added, and PlayMap's
      `StagewatchSinkTests` (`tests/PlayMap.Engine.Tests/StagewatchSinkTests.cs`: the theory's 403 case, now deterministic, and
      `APullThatAsksTheDeskNothingLeavesAnOffersRefusalStanding`,
      `APullTheDeskAnswersLeavesAnOffersRefusalStandingAndAnOfferTheDeskTakesClearsIt` and
      `APullsOwnFailureIsSaidWhileItStandsAndItsRecoverySaysTheOffersRefusalAgain`) hold it. The lane's rows that drive PlayMap
      and the rig's desk are S3.5 (an MCP proposal to PlayMap approved, collected and run once, its journal row, its STATE cued, the
      rig's desk done) and S3.7 (one rejected and never collected, one approved after it collected and run); PlayMap's collect there
      is its Stagewatch link's (`src/PlayMap.Net/Links/StagewatchLink.cs`, `GET /api/proposals?target=…&state=approved` and the
      result it posts), not the sink's, and no driver reads the sink's words (`git grep` over `tests/interop` and
      `tools/interop` finds no `Problem`, no "did not take" or "would not hand over", and no name of the sink). The lane
      cannot drive the sink at all: no host of PlayMap's switches it on (the one call of `AssistantService.UseApprovalDeskAsync`
      under `src/` is its dispose's, with null), and `Problem` reaches no STATE, context or wire reader. The row is a refusal by
      the rig's desk of a PlayMap proposal read back from PlayMap's STATE; the rig can refuse one today (`POST /api/proposals`
      answers 400 for a proposal with no node to speak for and 403 for a credential that may not speak for its `from`, each with
      words), so the row waits for PlayMap alone: for a host that switches the sink on (its round 2 decision 7) and a STATE reader
      of `Problem`. Then `tests/interop/apps/playmap.cjs` starts the node with the sink pointed at the rig, the driver has
      PlayMap's assistant offer a line the rig refuses (a `from` its key may not speak for), and the row reads PlayMap's STATE say
      "<desk> did not take apN: 403 …" across pulls that ask the desk nothing and across pulls the desk answers, and say nothing
      once the rig takes a later offer. Not a new driver of this unit's: it waits on PlayMap.
  - **Mended in SW24.1p: a stuck show's context was served stale.** The rig and the desk build their context on the show thread
    (`tools/Stagewatch.Rig/Program.cs` `Tick`, `MainViewModel.ShowBus.cs` `RefreshShowBus`), so while it was stuck `GET /api/context`,
    MCP's `get_context` and the context Patterns pulls were the last one built before the stall — a running countdown served as
    "running, 4:12 left", green, to every peer and AI for as long as the stall lasted — and §6 P5's red counting items never reached
    the wire, where `/api/preflight` answered stuck (`PreflightWire.Served`). The lane's first run at this pin showed it (the rig's
    context 4 s into the stall: its timer grey "idle", its schedule grey "not started"). Now each build publishes the context and its
    stuck form together (`ServedContext`, `src/Timer.Show/ServedContext.cs`) and `ContextJson()` on the desk and the rig serves the
    stuck form while the snapshot hub's `ProducerStuck` says so, read at serve time; `ShowBusSpecTests`' "P5 on the wire" check holds
    it on injected time (live at the stuck bound, stuck a millisecond past it, live again once the thread turns over) and S6.2b reads
    it from the rig. Patterns then draws the rig's card red rather than amber while stuck once it has pulled the red context
    (`StagewatchFollow.StuckLight` keeps the worse of the app's own light and amber), which S6.2b allows ("no better than amber").
    *Reviewed in SW24.1q:* the mend served the pre-stall context as current for up to three ticks after a stall (the hub stopped
    saying stuck at once, the pair was rebuilt each fourth tick), its stuck headline still said the frozen schedule offset, and the
    frame doors (`GET /api/state`, MCP's `get_state`) said nothing of a stall at all; each is mended (each unit's notes, below).
- **PlayMap at level 0 until its acceptor lands.** No LINK goes to a PlayMap node on any carrier (2.23's seam,
  `PlayoutProof.PlayMapSpeaksLink`), its playout link's row names the id its STATE gave, "not proved", and its link on `/ws` is an
  amber `link:ws:` item at level 0. It waits for Mapper's PM-9b (LINK on 9941) and PM-9c (LINK on `playmap.lines.v1`); PlayMap's
  context posted to Patterns over a PeerLink (its PM-12) has not landed either.
- **AGMessage at level 0 too**: 0.5.0 runs no LINK, so its node link is an amber `link:ws:` item; AGMessage 0.6.0 is another
  session's branch, and the pin stays at 0.5.0. *Since then (E5.4):* the pin is 0.5.1, which runs no LINK either; rows S2.2 and S9.2 read
  that item.
- **Patterns' hello does not say `cap peerlink` yet** (its 98.10, at ff01e34), and Stagewatch never decides LINK by it (a cap is a
  hint, 13.4.2). 2.23's words on what ends each of its not-kept conformance rows stand, the Stagewatch link's S1 and S14 among them.
- **The contract question: an operator's CLOSE over a line wire**, carried from 2.23. Patterns' Nodes page CLOSE ends an app link
  with a refusal (its OPEN L115: the line carrier has no disconnect word); Stagewatch reads a refusal and holds a minute
  (`peerlink.hold.refused.ms`) where 13.15.3 asks thirty seconds after an acceptor operator's disconnect. Whether 13.6.4 should give
  the line carrier a `disconnect` class is for the owner and Show Bus 1.4's edit.
- **What the context does not say yet**: an accepted link's kind is `follows` whatever its connector did (this acceptor keeps no
  per-link record of use, so it never claims `controls`, though AGMessage puts messages on the stage under its node key); a withdrawn
  grant's grey `serves` row (the context build keeps no memory of a grant); a designed layout (`/layout`) is counted as no timer page
  though it may draw one; and `vt`'s row names the clip's node (`@<node id>`), not an item of it (P3's `@<node id>/<item id>`).
- **Show Bus §8.1's frozen row** — in the hashed body, the record of what Stagewatch 2.19 did not keep — still lists P2 to P8 and
  `context.items.first` as not kept, in 2.19's words. `ShowBusSpecTests` holds each of its "today" words now kept by the code; the
  row's own words change only with the body (Show Bus 1.4's edit, or a new body hash every landed copy follows), not in a release's
  papers.
- **Open findings carried forward from 2.23** stand as written there: the owner question whether `auto` should try TLS first
  against a Patterns desk; S4.8 (the one-way-loss GO) and S4.7 on a CI runner's kernel; the e2e lane's browser page-frame checks
  that fail now and then under another tree's load (not root-caused); and the shared bench, where PlayMap's preflight reads red
  above 95 % CPU and closes its doors.

### Each unit's notes: what it did, and what it left

- **The context by §6 P1–P8 (SW24.1).** Per rule, what was kept and what moved: P1 kept (a peer's red stays in its `peers` row; a
  clock item is keyed by its own peer's id). P2 as connector: every playout link is kind `link`, its words naming the node at its
  other end, with one row to `@<node id>`; `PlayoutLink.PeerNode` names, while a connection is up, the id LINK proved on it, else the
  id the peer's own STATE or context named, none while its STATE answers as another kind or node or names none, and while no
  connection is up the id an earlier LINK bound, not proved — never the settings' id alone; the row's kind is one rule,
  `PlayoutProof.Use`. P2 as acceptor: `ShowContext.Accepted` makes `link:ws:<id>` items in 13.16.5's light and `link:unproved`;
  `NodeLinkFact` gains `Carrier` at its end. P3: the `vt` item while a screen draws the VT countdown. P4: `serves` rows by
  `ScreenWindows.HolderLight` (green shown, amber sent or open, none otherwise), a plain browser said in words, never as a row or an
  address; the timer feeds only `ScreenWindows.TimerPages`. P5, P6, P7 and P8 as the upgrade notes say. The desk and the rig build
  the same facts; the network preflight takes the link items it took before (`ShowContext.PreflightItems`); tests/e2e `message` and
  `playout` read the new rows and words. Validated, after its review's fold-in, by `tools/test.sh build unit e2e` (unit 6236 passed, 0
  failed; e2e 93 of 93) and `tools/test.sh interop` at Patterns ff01e34 and Mapper 2ae7ac7b (LAN 41 of 41, laptop 5 of 5, offline 3
  of 3); an earlier interop run failed S1.5 by 53 ms while the headline counted the level-0 links, which the commit drops (Patterns
  pulls the context every 5 s and drew a stale copy past S1.5's 5 s deadline). Lane rows S1.5 and S1c.3 accept Stagewatch's own
  amber only when every amber item is a `link:ws:` link at level 0 and name those ids in their facts; S4.3 expects kind `link`; S4.4
  requires one green `clock:<node id>` per link (it required none).
  - **What it left.** No lane row yet proves Patterns draws this Stagewatch once and reads the new rows: that waits on Patterns'
    feed (Round 99.3 or later, not pinned); the fields it would read are Patterns' EYE edges (one edge from the rig's app card to
    the desk, its words carrying the rig's `link:patterns` words) and its count of cross-node rows it left unplaced. A withdrawn
    grant's grey `serves` row is not published; `/layout` counts as no timer page (a known under-report). The desk walk-through is
    the maintainer's PC work, not run.
- **The interop lane at Patterns' Round 99 (SW24.1p).** The lane proved one defect of Stagewatch's own, and this unit mends it (a
  stuck show's context served stale, above: `ServedContext` in Timer.Show, the desk's and the rig's `ContextJson()` through it, and
  `ShowBusSpecTests`' "P5 on the wire" check); nothing else of the product changed.
  - **The pin.** `tools/interop/siblings.json` pins Patterns at 52e176b (its Round 99.6, the round's papers, seen on Patterns'
    pushed working branch; built in the lane's own clone with SDK 10.0.115); Mapper stays at 2ae7ac7b and AGMessage at
    d0e3961. 99.3 to 99.5 ride with it: the feed (`ShowBusFeed`), one projection of lights (`ShowBusView.Network`), and EYE JSON's
    appended fields (each node's `app`, `source`, `collapsed`; each edge's `source`, `claim`, `link`; `left.edges`, `apps`,
    `linkLights`, `unplaced`) and STATE's `eye` and `bus.apps` appended rows. Every existing row passed at the new pin as written
    (a run of the lane before any new row: LAN 41 of 41, laptop 5 of 5, offline 3 of 3): none reads a word or field 99.3 to 99.5
    moved — S1.1 and S1.5's EYE card reads find the card by its id and the address in its words as before, and STATE's `bus.apps`
    rows keep their fields with the new ones at the end — so no row was changed to pass.
  - **New rows, each read from Patterns' EYE JSON over the lane's paired wire client** (the link fields ride to paired connections
    only), in a new section S9 and the window section, specified in BUILD.md's rows table: S9.1 (between S4.6 and S4.7, while S4.6's
    rig is linked to Patterns' wire) reads `nodes` (each card's `id`, `kind`, `app`, `source`), `edges` (between each card and the desk:
    `source`, `claim`, `link`, light and mark against the record's), `linkLights` against the link edges, `apps` against the cards,
    STATE's `bus.apps` and `decks`; S9.2 (after S4.7) reads the rig's `/api/context` and EYE in one read and places each row with an `@`
    end as Patterns' contract does, each on exactly one edge between its ends (whatever that edge's source), comparing `unplaced` with
    the rig's own count (0 = 0 at these pins, recorded as not exercised) and holding `left.edges` at 0; S5.4 (after S5.1) grants a
    window of its own and reads the rig's item and rows beside the Eye's thing and edges (zero of each for a held grant); `lib/eye.cjs` holds the shared readers. Each row captures the EYE
    JSON and the rig's context it judged (the sweep reads them).
  - **S6.2b, tightened rather than twinned.** The same stall now reads the rig's own context and Patterns' Eye before, during and
    after it: the rig's timer and schedule red with the stuck words and its context red (the mend); the card no better than amber with
    the stall's words, the edge the record verbatim with show `stuck` and amber, the same counting things as before the stall (their
    kinds read from the rig's context by id, never from the drawn words) each `? — no time shown — its show is stuck` and red, and the
    rig's context, the card, the edge and every counting thing in its light and words as before within a context's read of the
    turn-over. Patterns' Stagewatch row in STATE is no better than amber while stuck and its link record amber (13.16.1): with the
    mend the row turns red once Patterns reads the rig's red context (`StuckLight`, the worse of the app's light and amber), where the
    stale context had left it amber. The bound held is the lane's `STUCK_MS` (9.5 s from the rig's own stall time); the plan's
    stuckMs + 4 s is recorded beside it, not held, because the rig's verdict offers no `stuck` and carries no `stuckMs` (13.6.6 has
    it carry one only beside `stuck`), and the lane adds no number of its own.
  - **The runs.** The first LAN run with the new rows failed S5.4 as first written (it asked for a `serves` row the rig does not
    write for a held grant: the finding above, the row rewritten to what P4 gives) and S8.4 for the bench (PlayMap's own context red
    for CPU 97 % while another tree's build ran, closing the doors: its own words in the row), with S7.4 and S7.1 failing behind them
    (S7.4 names the rows before it that did not pass; S7.1 found AGMessage still down from S8.4). S8.4's cause is the bench's, by the
    lane's facts, not a row's: PlayMap's own `cpu` item red ("CPU 97 %") was the one red row of the verdict, and it did not come back
    at a quieter moment. `tools/test.sh build unit interop` after the rewrite, every topology whole: LAN 44 of 44 (S9.1, S9.2 and S5.4
    new; S6.2b held tighter), the laptop 5 of 5, offline 3 of 3. In that run the rig's own context, read 4 s into the stall, still said
    its timer grey "idle" and its schedule grey "not started" (the finding above). With the mend and the review's tightenings, the
    first lane run failed S6.2b once, and S7.4 behind it: Patterns' Stagewatch row read red while stuck where the row asked amber. The
    cause is the mend's, by the row's own words, not a flake: Patterns had pulled the rig's stuck context, red by §6 P5, before its
    link said stuck, and `StuckLight` keeps the worse of the app's light and amber; the row now holds the link's record amber (13.16.1)
    and the row no better than amber. The unit's whole validate, `tools/test.sh build unit e2e interop` on the tree as committed:
    unit 6237 passed, 0 failed (the seven Windows-only checks named, not run), e2e 93 of 93, and the lane at 52e176b with every
    topology whole — LAN 44 of 44, the laptop 5 of 5, offline 3 of 3. In it the rig's own context said stuck 4.4 s after its stall
    (timer and schedule red with the stuck words, the context red), Patterns' Eye drew the card amber with the stall's words at 4.4 s
    (it had not yet pulled the red context) and as before 0.6 s after the turn-over, and S9.2 compared `unplaced` at 0 = 0 with
    `left.edges` 0.
  - **What it left.** The plan's "every link green" for a stuck rig, S9.2's counting half, the window chain's `serves` edge and
    screen edge, and AGMessage's displays: each above with what it waits for.
- **The review of SW24.1p's mend (SW24.1q).** Two adversarial readers read bc41663's `ServedContext` after it landed; what they found
  sound stays as it was (one immutable pair behind one reference, the stuck flag read at serve time, both own-context doors through it,
  the pair built on the show thread because the journal is a live list). What they found, and what moved:
  - **The recovery edge (medium, both readers).** `MarkAlive` is the tick's first act, so the hub stopped saying stuck at once, but the
    pair was rebuilt each fourth tick: for up to three ticks every door served the context built before the stall as current, a running
    countdown green with a time wrong by the whole stall, which a peer pulling then kept until its next pull; and at a stall's start the
    context turned stuck later than `/api/preflight`, which has an age bound. Now the pair carries the hub clock's time of its build
    (`SnapshotHub.NowMs`, the hub's injected clock, never one of the context's own) and is served stuck while the hub says stuck **or**
    the build is older than `ServedContext.MaxAge`, which is `PreflightWire.MaxAge` (3 s): the bound on how old a built answer may be
    and still be served, the preflight's own bound (`SnapshotHub.StuckAfter`, also 3 s, is the other half of the rule, the producer's
    silence); the context's age is read on the hub's clock, the preflight's on its own against the time it was built. A build that
    stops while the thread still turns over fails closed the same way. The age alone did not close the edge (the unit's own review,
    below): the turn that ends a stall now also marks the context resuming, and it stays served stuck until a build from a frame made
    after the stall. The first turn after a stall also
    builds at once (`ServedContext.MarkAlive`, in place of the hub's, notes the stall and `Due` makes `RefreshShowBus` and the rig's
    `Tick` build in that turn), so the live form is back in the first tick rather than the fourth; between that turn's `MarkAlive`
    and its build the door still serves the stuck form.
  - **The unit's own review (one medium, five low), folded in.** (a) *One rule for every asked door (medium).* With the age bound the
    context turned stuck by its build's age while `GET /api/state`, MCP's `get_state` and `/ws` turned by the hub's flag; the build
    runs each fourth tick, so it can be up to 750 ms older than the last mark, and the reader measured the context stuck 151, 526 and
    711 ms before `/api/state` on the rig. Now `ServedContext.Stuck` is the one rule and `IShowControl.ServedStuck` carries it to every
    door a reader asks (`GET /api/state`, MCP's two tools and its `get_preflight`, `GET /api/preflight`'s stuck answer, Companion's
    `STUCK` pong); a host with no `ServedContext` answers by its hub's `FrameStale`. `/ws` stays on the hub's word (it pushes frames;
    on the context's rule it would hold the first frame after a stall until the context's build), and REMOTE.md and NODES.md say it
    can turn up to 750 ms after the asked doors. The e2e's state leg now reads its mark by that one rule, so it no longer rides the
    order of a fresh build and the stall. (b) *The frame doors' recovery edge.* After a stall the turn's mark cleared the hub's flag
    before the turn published its frame, so between the two `GET /api/state` served the pre-stall frame unmarked. `SnapshotHub.Resuming`
    holds from the mark that ends a stall until the next `Publish` (an unchanged frame's too), and `FrameStale` is stuck or resuming;
    `/ws` reads it too, so a heartbeat in that gap no longer hands out the frozen frame. (c) *The overclaim.* A build just after a mark,
    then a stall just past the hub's bound from that mark: at the turn that ends it the build is younger than the bound, and the age
    alone served it live. The resuming mark (set by `ServedContext.MarkAlive` when the hub says stuck, ended only by a build made while
    the hub is no longer resuming, so the desk's build from the pre-stall frame does not end it) closes it exactly; the papers now say
    what the code holds. (d) *Two clocks.* The preflight ages on `WebServer.PreflightClock` against the wall-clock `at` its builder wrote,
    the context on the hub's; worded as such, and left open (one clock for both is the preflight's own unit). (e) *The e2e's cost.* The
    new test's stall is `STUCK_AFTER` + 3 s (6 s) rather than a second 9 s one. (f) *MCP.* Its instructions say what `get_state` answers
    while stuck, and the endpoint's `stuck` is a required argument rather than a never-stuck default.
  - **The headline (medium).** The stuck form's headline said "… no time shown · 02:30 behind", the offset from the frozen frame.
    `ShowContext.Assess` now adds the offset only when the show thread is not stuck; no other word of the stuck form is built from a
    frame's time, offset or count (the timer's, the schedule's and the VT's words are the stuck words; the label "item 4 of 12" is a
    place the stuck thread cannot move). P5 as written; `docs/SHOWBUS.md` is not edited.
  - **The state doors (medium; older than the mend, the same class).** `GET /api/state` and MCP's `get_state` and `get_running_order`
    served the last frame with its running time and no stuck mark for the whole stall, while `/ws` sent the stuck beat and the context
    and the preflight said stuck. Now, read at serve time from the same flag: `GET /api/state` (plain, public detail and operator)
    answers 200 with the last frame, its operator `network` verdict the stuck one, and `"stuck":true` appended as its last field
    (`SnapshotJson.Stuck`; a live frame has no top-level `stuck`, so every reader in this tree that parses it — `ask.js`'s title, the
    lane's `frame()` and `operatorFrame()`, the e2e files, the rig's tests — reads it unchanged); MCP's `get_state` and
    `get_running_order` answer an error, `McpEndpoint.StuckText`, and no frame, their tool descriptions saying so. The copilot's facts
    read no frame through these doors (`AiContext` is built on the desk from the show's own state); the Companion module reads
    `SNAPSHOT` over TCP, not `/api/state`, and draws a stall from the pong's `STUCK`, so it is unchanged. What a reader gets while
    stuck, door by door, is REMOTE.md's "The state doors while stuck".
  - **The fences (low, both).** The unit check now runs the product's orders on injected time — a stall past the bound, `MarkAlive`
    without a build (the stuck form still, the turn due), the rig's turn (frame, then build: live) and the desk's (build from the
    pre-stall frame: still stuck and due; its frame; the next turn's build: live), the stall just past the hub's bound after a build a
    moment after the mark (stuck between the frame and the build, by the resuming mark alone), `Stuck` agreeing with what `Json` serves
    at every step — and a build that stops while the thread turns over
    (stuck at the bound plus 250 ms); its fixture is 150 s behind, so the live headline says "02:30 behind" and the stuck one holds no
    clock time; and it holds the desk's and the rig's doors to the one helper (`ContextJson() => _context.Json();`, `_context.MarkAlive();`,
    `_context.Due`, `ServedStuck => _context.Stuck;`, no `_hub.MarkAlive()` or `Snapshots.MarkAlive()` of their own), which is what holds the desk's door here: no lane on
    this bench runs the desk. `WebV2Tests`' preflight route holds the state doors on injected time (live: no mark; stuck: the mark last
    and the stuck verdict, MCP's two tools the stuck words; turned over but no frame yet: still marked; back: no mark; the host's own
    rule with the hub fresh: marked, and the preflight's stuck answer on the route and from MCP the same). `tests/e2e/stall.e2e.cjs` gains a test against the rig: during
    its stall `GET /api/context` red with every counting item red and the stuck words and no time in its headline, `GET /api/state` (plain
    and operator) ending `"stuck":true`, MCP's two tools the stuck words; and for 2 s from the rig's running line every context read the
    stuck form or one built after the stall, its timer never saying what it said before it. Mutation proof, each run with the build, the
    unit suite and the stall e2e and the tree restored after: the age bound dropped from `Json` — the unit check and the e2e's recovery
    leg fail; the headline's guard dropped — the unit check fails (the rig's offset is under 30 s, so the e2e passes); `StateJson`
    serving the plain frame — the state-door check and the e2e fail; MCP's `get_state` guard dropped — the state-door check and the
    e2e fail; the turn-after-a-stall build dropped (`Due` only before the first build) — the unit check fails (the e2e passes: the age
    bound still fails closed and the live form is back within the fourth tick); the rig's `Tick` marking the hub directly — the unit
    check's source fence fails. And for the fold-in, each a build and the whole unit suite with the tree restored after (seven runs):
    `Stuck`/`Json` without the resuming mark — the unit check fails (its desk and just-past-the-bound legs); `Publish` ending the mark
    while the hub still resumes — the unit check fails (the desk's leg); the hub's `Publish` leaving `Resuming` — the unit check, the
    state doors' recovery, the host-rule leg, `/ws`'s "frames resume" and S12's acceptor check fail; the hub's `MarkAlive` setting no
    `Resuming` — the unit check, the state doors' and the preflight's recovery legs fail; `StateJson`, the preflight or MCP's `stuck` on
    the hub's flag alone — the host-rule leg of that door fails (and the recovery leg where the door also lost `Resuming`).
  - **The cost (low).** Each publish builds the context twice on the show thread. Measured by `ShowBusTests` on this bench (4 cores,
    shared with another tree's chain) at §14's caps — the most windows with their grants, the most playout and accepted links, trimmed,
    and 2000 journal rows — `ServedContext.Publish` takes a median of 0.92 ms (p95 1.24 ms, max 1.32 ms over 40 runs) against 0.51 ms
    for one `ShowContext.Build`: under 0.4 % of the desk's 250 ms tick, once a second (the committing run: 0.77 ms median, p95 0.86 ms,
    against 0.38 ms). The figure calls for no governor, so none
    lands (deriving the stuck form from the live build's assessment stays unwritten); the check prints it and bounds nothing.
  - **The words (low).** Everything in the stuck form but its counting items and its headline is as it stood at the context's `at`,
    from before the stall: its links, its windows (still "shown"), the timer's `feeds` rows and the `serves` rows to holders, its health.
    P5 makes the counting items red and no more; P3 gives a `feeds` row no light rule and P4 lights a `serves` row by what its holder
    reports, which a stuck thread has not read since `at`; so neither row takes the timer's red. `ServedContext`'s summary and REMOTE.md's
    P5 paragraph say so.
  - **The lane.** S6.2b, at the same pins, now also holds the stuck headline with no clock time, `GET /api/state`'s stuck mark during
    the stall, and, read beside Patterns' recovery, every read of the rig's own context for 2 s from its turn-over the stuck form or one
    built after it, with the live one back within that time: the row had tolerated the stale window (its "as before" check matched the
    pre-stall context exactly). The committing run found one more tolerance and closed it: the row's Eye "before the stall" was taken
    while Patterns still held the rig's stuck context from S6.2a's stall (which ends a moment before S6.2b's begins), so "as before"
    could be met by a stuck drawing; the before read now waits, within a context's read, for a live one (neither stuck wording in the
    card or a counting thing, the rig's own context not its stuck form). BUILD.md's row says so. `tools/test.sh interop` at the same pins
    (Patterns 52e176b, Mapper 2ae7ac7b, AGMessage d0e3961), every topology whole and no row weakened: LAN 44 of 44, the laptop 5 of 5,
    offline 3 of 3, the self-check 75 of 75. Two earlier runs in this unit under another tree's build were not whole, each by the
    lane's known load fact and not by this unit: PlayMap's preflight red on its own CPU (98 % and 100 %) in S8.3 and S8.4, with S7.4
    counting them, and once S6.2b's Eye not back within its bound while the desk tick of Patterns' bench said it stuttered; a run at a
    quieter moment was whole. In S6.2b's whole run (with the live before read: the rig's card amber "Welcome — Host · idle") the rig's
    own context said stuck 3.9 s after its stall; from its turn-over its 36 reads of its context in 2 s were none from before the
    stall, the first built in the turn-over's own millisecond; Patterns' time came back 2.0 s after it and its Eye drew the rig live
    again 6.1 s after it, inside the row's 9.5 s context bound.
  - **What it left.** The stuck form's non-counting items and rows as at `at` (above: P5 asks no more); Companion's `SNAPSHOT` still the
    last frame while stuck (its stall word is the pong's); `/ws` turning at a stall's start by the hub's flag, up to 750 ms after the
    asked doors (they also age the context); the preflight's age on its own clock, the context's on the hub's (one clock is the
    preflight's own unit); the desk's own door held by the source fence and the shared helper, its walk-through the maintainer's PC
    work, not run.
- **The review of SW24.1q's fold-in (SW24.1r).** Two adversarial readers read ec28135 after it landed (one looking for a door that
  says stuck while the show runs, the other for a door that still shows a confident stale time); neither ran anything, and each
  step below was read again in the code before it moved. What they found sound stays: no door latches stuck on a healthy desk or
  rig; both resuming marks end within a turn or two; the clock is monotonic; the readers ask off the show thread; and for a real
  stall no asked door serves a pre-stall frame or context as current. What moved:
  - **A slow but live show thread was served stuck (medium, both readers; a regression for `GET /api/state`, MCP and the Companion
    pong).** The context was built at every fourth 250 ms turn while its age bound counted 3 s of time, so the asked doors turned
    stuck after 2.25 to 3 s of silence, by where a hiccup fell in the build cycle, and whenever turns ran 750 ms or more apart,
    while the hub and `/ws` said live; one such pong blanked a deck for a 2 s ping interval. The stall is the hub's to call
    (`FrameStale` and the resuming marks cover its start and end); the age term is for a build that stops while the thread turns
    over. Now the build is due by time on the hub's clock (`ServedContext.Due`: resuming, no build yet, or the last one
    `PreflightWire.BuildEvery` old), the desk's `RefreshShowBus` and the rig's `Tick` building on it alone (no count of turns), and
    the age bound is `PreflightWire.MaxAge` = `SnapshotHub.StuckAfter` + `BuildEvery` = 4 s, for the context and the preflight alike
    (its verdict is judged in the same turn). The invariant, in `ServedContext`'s summary: a door says stuck only when the show
    thread has been silent past the hub's bound, is resuming from that, or has turned over without building for the bound — and then
    every asked door says it together. A live thread turns within 3 s and builds at a turn that finds its last build 1 s old, so
    a build is never older than its last gap plus 1 s: the age term fires only where a build was missed for longer than the hub's
    bound allows a live thread. **The cadence and its cost:** 1 s is the desk's and the rig's existing judging cadence (the network
    rows, the preflight, the hello line, the desk's expiry, each once a second), kept as it was, now by time; at 250 ms turns a build
    lands at every fourth or fifth turn. `ServedContext.Publish` at §14's caps measures a median of 0.79 ms (p95 0.95 ms, 40 runs on
    this shared 4-core bench; one `ShowContext.Build` 0.39 ms), under 0.1 % of the show thread's second; building on every turn
    would cost four times that for no reader's gain, so the cadence stays once a second. `NODES.md` names both numbers
    (`show.build.ms`, `served.age.ms`), held by `NodesDocTests`.
  - **Companion's `SNAPSHOT` on connect during a stall (medium).** A module that subscribed or redialled during a stall was sent the
    frozen frame as a live `SNAPSHOT` and drew its pre-stall time for up to a ping interval: the pong did not cover this path. Now
    every `SNAPSHOT` Companion *answers* (the subscribe answer, and one asked by `SNAPSHOT`, `STATE` or `CONFIG`) is served by the
    one rule, read before the frame as `GET /api/state` reads it: the frame marked `"stuck":true` at its end with the stuck verdict
    (`SnapshotJson.Stuck`). A pushed frame carries no mark (the show thread published it, so it turned over). The module draws no
    frame marked stuck and no frame at all while stuck (a marked frame or a `PONG … STUCK`); the first `PONG` without `STUCK` ends
    it, and it then asks `SNAPSHOT` and draws the answer — so no surface draws a time before it has heard the show turning over. The
    lane's Companion driver (`tests/interop/lib/companion.cjs`) reads the mark and asks as the module does; COMPANION.md, the
    module's HELP and BUILD.md's driver note say so. The module's package moves to 2.24.0 with the app on the PC (COMPANION.md).
  - **The lows.** `ServedContext.Json` and `Stuck` read the flags before the pair, so a pair read after a cleared flag is at least the
    build that cleared it (held by reading: the window is one pre-emption wide, and no deterministic check is written for it).
    `SnapshotHub.MarkAlive` returns whether it ended a stall, and the context's resuming mark is taken from that verdict, never a
    second read of the clock (the hub's `Resuming` covers readers until the mark is written, both before the turn's publish). The
    desk's turn order is kept: it builds before its frame. The task asked for the rig's order (the frame first) on the desk's turn
    after a stall if that held for every other reader of the turn; the unit's own review found it did not: the early frame carried
    the verdict (`Network`), the windows and the desk's word from the last build before the stall, and once its publish cleared the
    hub's `Resuming` it went to `/ws` and to Companion's subscribers as live, and the asked doors served it live once the build
    cleared the context's mark, until the turn's own publish a few milliseconds later. So the desk keeps the one-turn tail: the build
    of the turn that ends a stall reads the frame from before it and leaves the context resuming, so every asked door says stuck one
    turn (250 ms) longer, and every frame the desk publishes carries a verdict judged in its own turn. After a `STUCK` the module
    keeps what `ACCESS` said (the link stands; it forgets it only when the link drops or is refused), since Stagewatch says it again
    only when it changes. The words now say only what the rule observes: MCP's `StuckText` ("no time from Stagewatch's show thread can
    be served as current — it has stalled, or is resuming from a stall and has not yet caught up"), its tool descriptions and
    instructions, the module's status and log, its HELP, REMOTE.md and COMPANION.md, and the context's counting items
    (`ShowContext.StuckWords`: "the show thread has stalled or not yet caught up — no time shown", in place of "the show thread has
    stopped turning over — no time shown", which the resuming window and a build missed while the thread turns over did not fit;
    the e2e stall test and the lane's `RIG_STUCK_WORDS` follow, matched whole as before).
  - **The fences.** `ShowBusSpecTests.SlowThreadKept`, on injected time, in the rig's turn order and the desk's, every asked door read
    every 10 to 50 ms (the served rule, the context it serves, the preflight's answer, all agreeing): turns 800 ms apart for twelve
    seconds, none stuck; on 250 ms turns a 2.9 s gap begun 0 to 3 turns past a build and late by each 50 ms within a turn (the build
    0 to 950 ms old at the gap), none stuck; a 3.1 s gap, every door live to the hub's bound and every door stuck together, by the
    hub, from the read past it, and live again at the next turn (the rig) or the one after (the desk, every door still stuck together
    in the tail); a 3.5 s gap the same; and in the desk's order the frame published at the turn that ends a 3.1 s or 3.5 s stall
    carries a verdict judged in that turn (`PreflightWire.Carried` at the frame's time), never the one from before the stall.
    `CompanionV2Tests.StuckDoors` on a real server: a slow but live
    thread's pongs (turns 800 ms apart, the context by `ServedContext` on the hub's clock) never `STUCK`; the pong `STUCK` by the
    host's rule with the hub fresh; a module subscribing during a stall answered the marked frame with the stuck verdict, and an asked
    `SNAPSHOT` too; once the show turns over and builds, live. `WebV2Tests`: a `/ws` screen connecting in the resuming window (alive
    past the bound, no publish) gets `live:false` and no time. `StuckServedKept` now holds the desk's and the rig's due lines whole
    (`if (!_context.Due) return;`, `if (_context.Due)`, `_context.Due` once in each and no count of turns), and the desk's build
    before any frame of its turn (no `Publish()` between the top of `RefreshShowBus` and its build); its words of the desk's order
    (build, then frame, live from the next turn's build) are the desk's again.
    The module's tests: a marked frame never drawn, nor a push while stuck, the newest asked and drawn after the pong; `ACCESS` kept
    across a stuck (main.ts's source, as no Companion host runs here). `NetworkPreflightTests` and the preflight route's edge follow
    the bound (4 s). **Mutation proof**, each a build and the whole unit suite with the tree restored after: `Due` with no time term
    — `SlowThreadKept` (800 ms turns) and the Companion slow-thread leg fail; `MaxAge` back to 3 s — `SlowThreadKept` (a 2.9 s gap),
    `StuckServedKept` and both preflight bound checks fail; the pong on the hub's `ProducerStuck` — the Companion rule leg fails;
    `/ws` on `ProducerStuck` — the `/ws` resuming leg fails; the desk's line back to `++_contextTick % 4 != 0 && !_context.Due` —
    `StuckServedKept`'s source fence fails; the answered `SNAPSHOT` unmarked — both Companion stall legs fail; `MarkAlive` ignoring
    the hub's verdict — `StuckServedKept` fails. In the committing stage: the early publish put back in the desk's `RefreshShowBus`
    — `StuckServedKept`'s source fence fails; the same order in `SlowThreadKept`'s model of the desk's turn — its frame-verdict leg
    fails (a 3.1 s gap: the frame carries the verdict judged before the stall). In the
    module (`npm test`, the tree restored after): drawing a frame while stuck, and not asking `SNAPSHOT` after the pong, each fail the
    marked-frame test; `ACCESS` forgotten on a stuck fails the `ACCESS` test.
  - **The runs.** The implementer's runs on this tree: `tools/test.sh build`, the unit suite (6253 passed, 0 failed; one earlier run, just after the lane on a loaded bench, failed `playout busy` once, a `PlayoutLink` timing check this unit does not touch, and passed on the rerun beside it), the module (46 of 46), e2e 94 of 94 (the stall test whole), and `tools/test.sh interop` at the same pins (Patterns 52e176b, Mapper 2ae7ac7b, AGMessage d0e3961) with every topology whole and no row weakened: LAN 44 of 44, the laptop 5 of 5, offline 3 of 3, the self-check 75 of 75. In it S6.2b's rig said stuck 3.7 s after its stall, its 37 context reads in 2 s from the turn-over none from before the stall (the first built in the turn-over's own millisecond), Patterns' time back 2.0 s after it and its Eye 2.1 s; S8.3's verdict stuck 2.8 s after the rig's stall time and the Companion driver's `network_ready` unknown at 2.8 s and yes again 0.1 s after the turn-over, read from the frame it asked for after the first pong without `STUCK`. The committing stage, after the fold-in of the unit's own review, ran the whole validate once (`tools/test.sh build unit module e2e interop`, TMPDIR under artifacts, removed after) and it was green first time: the unit suite 6253 passed and 0 failed, the module 46 of 46, e2e 94 of 94 (the stall test whole, with the context's new stuck words), the lane's self-check 75 of 75 and, at the same pins, LAN 44 of 44 (S6.2b and S8.3 among them, with the lane's `RIG_STUCK_WORDS` moved with the words), the laptop 5 of 5 and offline 3 of 3; no check failed and none was rerun.
  - **The unit's own review, folded in.** A second reader read the implementation before the commit. It found the cadence, the
    `MarkAlive` order, the flag-before-pair reads, Companion's marked answers, the module and the lane driver sound, and one medium:
    the desk's early publish (above) together with the bound widened from 3 s to 4 s served a frame carrying the products of the
    pre-stall build live. Answered on the desk by keeping its order; on the rig, open (below). Its lows: the context's stuck words
    (moved, above); the preflight's (left, below); the papers said every door turns together at a stall's start, but `/ws` says
    `live:false` at its next beat, up to `ws.beat.ms` (2 s) after the asked doors (REMOTE.md and NODES.md now say so; `/ws` sends no
    frame from the hub's bound); the preflight's clock (below); `StuckServedKept`'s words of the desk's order, true again.
  - **What it left.** **The rig's frame at the turn that ends a 3 to 4 s stall (open, medium).** The rig's `Tick` publishes its frame
    before its context build (the build reads that frame: `Context()` takes `Snapshots.Latest`), so the frame of the turn that ends a
    stall carries `_preflight?.VerdictAt(now)` from the last build before the stall, and `_windowViews` and `_desk.Said` with it. Under
    the 3 s bound any stall past the hub's bound aged that verdict past it, and `PreflightWire.Carried` gave the stuck verdict; under
    4 s, a stall whose last build was 3.0 to 4.0 s old at the turn-over carries the pre-stall verdict (`ready:true`, say) as current,
    and once the build in that tick clears the context's mark `GET /api/state`, `/ws` and a Companion deck that never heard `STUCK`
    serve or draw it until the rig's next frame (a tick, 250 ms, when the verdict is unchanged in value a frame that says the same).
    (Windows and the desk's word from before the stall rode the rig's turn-over frame before this unit too.) The design to build: a
    frame made while the hub is `Resuming` carries no verdict judged before the stall — `PreflightWire.Carried` given the hub's
    `Resuming` (or the stall's end) and answering `StuckVerdict` for a verdict judged before it, read by the rig's `Frame()` and the
    desk's `BuildSnapshot` alike — with `SlowThreadKept`'s frame-verdict leg held in the rig's order too. It is a new term of a
    served rule, so it is not built in this fold-in. **The preflight's stuck words** ("Stagewatch's show thread is stuck — no verdict
    until it turns over") are decision 16's, quoted in `docs/ecosystem/ecosystem-lane.md` and held by `NetworkPreflightTests`, the
    preflight route's test and `tests/e2e/preflight.e2e.cjs`; they are left as they are, and in the resuming window (a turn or two)
    and for a build missed while the thread turns over they say more than the rule observes; moving them is a words unit beside the
    plan's text. **The preflight's clock:** its served age and a frame's `Carried` age read the wall clock (`DateTimeOffset.UtcNow`),
    the hub's silence and the context's age `Environment.TickCount64` (about 15.6 ms steps on Windows), so near the bound the two can
    disagree by the clocks' granularity: a gap just under the hub's 3 s after a turn that found its build just under 1 s old can age
    the verdict past 4000 ms on the wall clock by a few tens of ms, and `GET /api/preflight`, `get_preflight` and a frame's `network`
    then say stuck while `ServedStuck` says live; for the preflight's doors the slow-thread invariant holds to that granularity, not
    exactly (`SlowThreadKept` drives both on one injected clock and cannot see it). The design to build: stamp the preflight's build
    on the hub's clock beside the context pair and serve its stuck answer from `ServedStuck` plus that age. The module's package version (2.16.0 in the tree) moves with the app on the PC, and Companion itself showing the
    warning is the maintainer's to see; a module older than 2.24 draws an answered marked frame as it drew any frame, until its next
    pong says `STUCK`. The flag-before-pair order is held by reading, not by a check. The desk's turn order is held by the source fence and the unit check's
    model of it; its walk-through is the maintainer's PC work, not run. The contract (`docs/SHOWBUS.md`) is not edited.
    *Since then (SW24.1s, below):* the rig's frame, the preflight's clock and the flag-before-pair check are answered; the preflight's
    stuck words stay the owner's.
- **The open items of SW24.1r (SW24.1s).** A small unit after SW24.1r, for the three items its fold-in left open rather than build
  unread (rule 6) and the one check it held by reading. Each step was read again in the code before it moved.
  - **The rig's frame at the turn that ends a stall (medium, the rig only).** The rig's `Tick` publishes its frame before it judges
    (its context is built from the frame of the turn, an order kept), so after a stall of 3 to 4 s its frame carried the verdict judged
    before the stall as current while that was younger than the 4 s bound, to `/ws`, to Companion's subscribers and, once the build of
    that tick cleared the context's mark, to `GET /api/state`. Now `SnapshotHub.MarkAlive` records the hub time of the alive mark that
    ends a stall, and `SnapshotHub.MadeBeforeStall(at)` says whether something the show thread made at `at` is from before a stall the
    hub has not yet published past: the show thread is stuck (a command run before the first turn after a stall — the desk's dispatcher
    runs those first — finds it so), or it is resuming and `at` is before that mark. `PreflightWire.Carried` takes it as its one new term
    (`beforeStall`) and answers the stuck verdict for it, read through one helper, `ServedContext.FrameVerdict`, by the rig's `Frame()`
    and the desk's `BuildSnapshot` alike. So no frame published at the turn that ends a stall carries a verdict judged before it: the
    rig's (frame before judging) carries the stuck verdict and its next frame, 250 ms later, the one judged in that turn; the desk's
    (judging first) carries the verdict judged in its own turn, as before. For that one rig tick `GET /api/state` serves a live frame
    whose `network` still says stuck (the safe side; REMOTE.md says so). The stall's end, not the last alive mark, is the term, so a
    desk that stays resuming over turns without a publish (it publishes only what changed) still carries what it judged in those turns.
    What stays: the rig's turn-over frame still carries the windows and the desk's word of the build before the stall (its order is
    kept; they are no counting value, and the next tick carries the turn's own).
  - **One clock.** The preflight's served age and the frame's carried age ran on the wall clock against the judging's `at`, the hub's
    silence and the context's build on the hub's clock (`Environment.TickCount64`): near the bound the doors could disagree by the two
    clocks' granularity, and a wall-clock step moved only the preflight. Now the judging is published to the served context beside the
    pair and stamped on the hub's clock (`ServedContext.PublishPreflight`, from the desk's `RefreshPreflight` and the rig's `Preflight`,
    both in the turn that builds the context, before the context's resuming mark clears); every door serves it by the one rule and that
    age (`ServedContext.Preflight(wallMs)`: the flags and the pair first, then the judging; `PreflightWire.Served(built, stuck, ageMs,
    wallMs)`), through `IShowControl.ServedPreflight`, which `GET /api/preflight` and MCP's `get_preflight` read; and every frame carries
    its verdict by the same age (`FrameVerdict`). `IShowContext.PreflightJson`, `PreflightWire.ServedNow` and `PreflightResult.VerdictAt`
    are gone, so no door can serve a judging it has not aged on that clock. The preflight's `at` stays the wall time a reader sees, and the
    stuck answer is dated by the wall clock (`WebServer.PreflightClock`), and that is all the wall clock does: **a wall-clock step now
    moves no stuck rule**, an hour forward or back.
  - **The preflight's stuck words.** "Stagewatch's show thread is stuck — no verdict until it turns over" are the owner's decision 16
    (quoted in `docs/ecosystem/ecosystem-lane.md`, held by `NetworkPreflightTests`, the route's test and `tests/e2e/preflight.e2e.cjs`)
    and are not changed. After this unit they are served only where the show thread is silent past the hub's bound, is resuming from
    that, or turns over without building for the bound plus one build period (4 s) — the last two a turn or two at a stall's end and a
    build missed while the thread turns over, where "stuck" says more than the rule observes. Whether they should say so is the owner's.
  - **The flags before the pair, now a check.** `ShowBusSpecTests.ReadOrderKept` makes the pre-emption deterministic: the hub's injected
    clock, the first thing a reader's flag read calls, runs the show thread's whole build of the turn after a 3.1 s stall (the judging,
    the pair, the resuming mark's clear) inside the reader's first clock read; with the flags read first the reader serves that build
    (`Json`, `Preflight`), and read the other way it would serve the pre-stall context and judging live, both younger than the bound.
    `Stuck` serves nothing of the pair, so its order is not observable this way and is not held.
  - **The fences.** `SlowThreadKept` now drives the served context's own preflight and frame verdict in both orders (each judges
    before its pair; the rig's frame comes before its build, the desk's after) with the wall clock stepped an hour each way across turns: everything SW24.1r held, plus every frame
    of the 800 ms turns and after each 2.9 s gap carrying the verdict as judged, no frame at the turn that ends a 3.1 s or 3.5 s stall
    carrying a verdict judged before it (the rig's the stuck one, the desk's the one judged in it), and the frame after that the verdict
    judged after the stall in both. `WallClockKept`: at a build's age of the bound and a millisecond past it, the rule, the context, the
    preflight and the frame's verdict say the same with the wall clock an hour ahead, as it is and an hour behind. The preflight route's
    test (`WebV2Tests`) ages on the hub's clock, the hub kept alive, and steps the server's wall clock an hour each way: no answer moves,
    and a stale answer is dated by the stepped wall clock. `NetworkPreflightTests` hold `Carried`'s new term and `Served` by age.
    `StuckServedKept`'s source fence holds the desk and the rig to `ServedPreflight(long wallMs) => _context.Preflight(wallMs);`,
    `_context.PublishPreflight(result);` and `Network = _context.FrameVerdict(),` with no `VerdictAt(` left. **Mutation proof** (each
    a build and the whole unit suite, the tree restored after): `Json` reading the pair before the flags — `ReadOrderKept` fails;
    `FrameVerdict` without the stall term — `SlowThreadKept` fails at the rig's 3.1 s gap (a verdict judged 3100 ms before the stall's
    end carried); `Served` without its age term — the route's stale leg and `NetworkPreflightTests` fail; `Preflight` reading the judging
    before the flags and aging it on the wall clock against its `at` — `ReadOrderKept`, `WallClockKept` and `SlowThreadKept` (the doors
    disagreeing once the wall clock steps) fail. After the review's fold-in, one build and the whole suite with two mutations: the desk's
    `_context.Publish(input)` moved back before `RefreshPreflight` — `StuckServedKept` fails; `MadeBeforeStall` without its
    `ProducerStuck` term — `SlowThreadKept` fails at the rig's 3.1 s gap (a command's frame before the turn's mark carried the verdict
    judged 3100 ms before); 6254 passed, 2 failed, the tree restored after.
  - **The review, folded in.** One medium: the desk published its pair before its judging (`RefreshShowBus` ran `_context.Publish`,
    then `SyncPeerRows`, then `RefreshPreflight`), so a frame published after the turn's mark and before its build (a command, or
    `WatchClipEnd` stepping the show in `UpdateSystems`) cleared the hub's resuming, the pair's publish cleared the context's, and until
    the judging landed a door served the judging from before the stall live while it was younger than the bound. Now every host publishes
    its judging before its pair (the desk's `RefreshPreflight` before `_context.Publish(input)`, as the rig's `Context()` judges inside
    its input), said on `ServedContext.PublishPreflight`; `StuckServedKept`'s source fence holds the desk's `RefreshPreflight(now, view,`
    once and before its build, and `ReadOrderKept` gains the desk's leg (a frame published past the stall, then the judging alone landed
    in the reader's first clock read: still stuck; then the pair: the new judging). The lows: `SlowThreadKept` reads a command's frame
    after the stall and before the turn's mark (the stuck verdict by the producer's own term, the judging younger than the bound at the
    3.1 s gap), which no check held before; `ReadOrderKept`'s stall is the hub's bound plus 100 ms and must be under the context's bound,
    so a change of either fails it loudly; UiSmoke reads the desk's `ServedPreflight` (what the doors serve), and the desk's raw
    `PreflightJson` is gone; NODES.md's line re-wrapped; `docs/ecosystem/ecosystem-lane.md` notes the member that replaced
    `IShowContext.PreflightJson`. Not taken: backing `WebV2Tests`' fake host with a `ServedContext` (the review called it acceptable as it
    stands; the real path is held by `WallClockKept`, `ReadOrderKept` and the source fence).
  - **The runs.** The implementer's: `tools/test.sh build`; the unit suite, 6256 passed and 0 failed (three new checks), run again after
    the papers with the same count; `tools/test.sh build e2e`, 94 of 94 (the stall and preflight tests whole). After the review's
    fold-in, UiSmoke compiled here (`dotnet build tests/Stagewatch.UiSmoke`, not run: the desk's walk-through is the PC's) and the
    unit's whole validate once, `tools/test.sh build unit module e2e interop`, every lane whole: unit 6256 passed and 0 failed, the
    module 46 of 46, e2e 94 of 94, the lane at Patterns 52e176b LAN 44 of 44, laptop 5 of 5, offline 3 of 3.
  - **What it left.** The preflight's stuck words (the owner's, above); the rig's turn-over frame's windows and desk word from the build
    before the stall; the desk's walk-through, the maintainer's PC work, not run. The contract (`docs/SHOWBUS.md`) is not edited.
- **The lane at Patterns' Round 100 (SW24.1t).** A lane unit after SW24.1s; nothing of Stagewatch's product changed, as the lane
  proved no defect of Stagewatch's own.
  - **The pin.** `tools/interop/siblings.json` pins Patterns at a794633 (its Round 100.2, the round's papers; on its pushed working
    branch, `git branch -r --contains a794633`); Mapper 2ae7ac7b and AGMessage d0e3961 as they were. Patterns at the pin moved what its
    STATE, EYE JSON and context say: `bus.posted`, `bus.postRefused` and `bus.apps[].posted` (100.1); `told` at the end of the `decks`
    rows and of EYE JSON's accepted row, a told link's edge grey and counted by nothing, "has ended or is closing" in the posted-ended
    words (100.5); the Stagewatch link's record and key read as one (100.8); the Super Check's row words (100.3) and the device
    sessions (100.4, 100.6), which no row reads. The lane's first run at the pin, before any row moved, was whole: LAN 44 of 44, the
    laptop 5 of 5, offline 3 of 3, every row held to the words it held at 52e176b — the rig's stuck context words ("the show thread has
    stalled or not yet caught up — no time shown"), Patterns' stuck card words and `? — no time shown — its show is stuck` on each
    counting thing, unchanged by Round 100.
  - **Each row that moved, and what it now proves besides.** S4.6: Patterns' `decks` row for the rig's link `told` false (open). S9.1:
    the accepted edge's 13.16.5 row `ended` and `told` both false. S4.7: the redialled link's row `told` false, and the dropped
    connection's row ended at the socket's end, grey, verified by the code it stood on and `told` false — Patterns said no last word to
    it (the drop is the socket's end alone), so 100.5's grey row of an untold link is read; the row waits for that grey row rather than
    reading once (Patterns' OPEN L131: a link is on no list for a moment at its connection's end). S6.2b: beside the context and
    `GET /api/state`, in one moment while the show thread is stalled and before the stall's own end (the rig's stall time plus the 12 s
    it stalls), the operator's frame marked stuck with the stuck verdict (not ready, one red, none amber, stuck), `GET /api/preflight`
    stuck and not ready, MCP's `get_state` and `get_running_order` the stuck words as an error, `get_context` the stuck form (red, every
    counting item red with the stuck words) and `get_preflight` stuck — the one served-stuck rule of SW24.1q to SW24.1s at each of these
    doors (Companion's is S8.3's, in its own stall, through the module's `network_ready`; `/ws` is not read here); read 8.1 s before the stall's own end in the first LAN run with the rows moved and 8.3 s before it in the whole validate. What Patterns draws while stuck did not move at the pin:
    its link live and amber with its show `stuck`, its row and card no better than amber ("says its show is stuck — no time shown";
    amber in the run, red once it has pulled the rig's red context), the same counting things each `? — no time shown — its show is
    stuck` and red, all as before within a context's read of the turn-over.
  - **The new row.** S9.3: no app of the room posts its context to Patterns at these pins, read after every other row but S7.4 and
    S7.1 (the last of which stops the apps): STATE's `bus.posted` empty, `bus.postRefused` 0 (the minute now open), each of the
    `bus.apps` rows `posted` false, none of the journal's rows of the run a `Remote`/`ContextPost` row (one is written at every first
    keep), and no line of `patterns.log` a refusal summary (`… CONTEXT POST(s) refused in the last minute`: an ended minute's
    refusals are summed there by the first read of the posted table after it, and the lane reads Patterns' STATE throughout the run,
    so every earlier minute's summary is written by the time S9.3 reads). It proves the absence; the lane's own wire client
    is no app and posts nothing in one's place.
  - **Open** (each with what it waits for, in *What this release did not do*, above): a closing link's `told` window (a bench control
    line that presses CloseLink and a bench linger, Patterns' work); `CONTEXT POST` from a real app (a Stagewatch connector unit,
    PlayMap's PM-12, AGMessage's AG-10); S9.2's counting half and S5.4's `serves` edge, which the pin does not move (a rig row to a node
    Patterns draws no card for; S5.1w or the owner's word on a held grant; Patterns' OPEN L107); the turn-over frame's verdict, which no
    frame field dates.
  - **The runs.** `tools/test.sh build interop` at the new pin before any row moved (LAN 44 of 44, laptop 5 of 5, offline 3 of 3);
    then the unit's whole validate with the final files, once: `tools/test.sh build unit e2e interop` — unit 6256 passed, 0 failed
    (`InteropDocTests` holds BUILD.md's rows table to the drivers, S9.3 among them), e2e 94 of 94, the lane's self-check 75 of 75,
    LAN 45 of 45, the laptop 5 of 5, offline 3 of 3, every lane passed. In it S9.3 read 34 journal rows and 59 log lines with no
    `ContextPost` row and no refusal summary, S6.2b read the rig's doors 8.3 s before the stall's own end, and S4.7's dropped row was
    ended, grey, verified by the code and untold. No row failed in any run.
- **The lane at Patterns' Round 101 and PlayMap's two fix batches (SW24.1u).** A lane unit after SW24.1t; nothing of Stagewatch's
  product changed, as the lane proved no defect of Stagewatch's own. The rig (a tool) gained one field on a control line, and the lane's
  build line names the SDK of a sibling with no `global.json`.
  - **The pins and the SDKs.** `tools/interop/siblings.json` pins Patterns at d7ef79a (its Round 101.4, the round's papers; on its
    pushed working branch, `git branch -r --contains d7ef79a`) and Mapper at cf576ffc (fix-hold-tests, after fix-link-first-ping
    at 9b7d1fca; on its pushed working branch, `git branch -r --contains cf576ffc`); AGMessage d0e3961 as it was. Patterns'
    `global.json` names the .NET SDK 10.0.404 since its 101.5; this bench has had 10.0.404 beside 10.0.115 since 2026-11-16, and
    the lane's build lines say: Patterns "with the .NET SDK 10.0.404, as dotnet resolves its global.json", Mapper "with the .NET
    SDK 10.0.404, the newest this machine has (it has no global.json)". The second line is new: `tools/interop/build.sh` named
    only a `global.json`'s SDK before, so it now asks dotnet in a clone with none which SDK it takes (the self-check holds the
    words, 76 checks). Stagewatch, which pins nothing, builds here with 10.0.404 too. The lane's first run at the pins, before any
    row moved, was whole: LAN 45 of 45, the laptop 5 of 5, offline 3 of 3, every row held to the words it held at a794633 and
    2ae7ac7b.
  - **The rig's `nodes` line** says, at each row's end, `connectedAt`: when the rig accepted that row's first socket (the web
    server's own `NodeLinkFact.ConnectedUtc`, unix ms), so a reader tells one connection held from a closed one dialled again.
    Nothing of the product moved; `tests/e2e/nodes.e2e.cjs` holds the field to the socket's acceptance, to the same time on a
    second read, and to a later time, one link, once that socket is closed and dialled again with the same key (the property the
    no-redial reads of S2.1d and S2.1b rest on).
  - **S2.1d (new): PlayMap's first ping, with the real apps.** Where the lane links PlayMap to the rig with its own key (S0.1's
    start, and again in S2.1b and here), the row takes PlayMap's link off at its own machine until the rig holds none for it,
    gives its own key again (LINK STAGEWATCH, as its operator types it), and reads, every 250 ms from the first read that shows it
    until 16 s after the rig accepted the socket (PlayMap's drop bound, Show Bus 1.3 §14 `link.drop.ms`, 12 s from the
    connection's start, and two of the rig's 2 s beats), that the rig's own record of it is one link proved by PlayMap's key and
    accepted at one time, and that PlayMap's STATE says the link live and paired with the rig's certificate pinned. In the first
    run with the rows: paired 308 ms after the line, the socket accepted 5 ms after it, read 64 times from 303 ms to 16.2 s after
    it was accepted, one connection throughout. With the real apps it holds what fix-link-first-ping relies on, which its own tests
    (against a fake Stagewatch) could not: PlayMap's link, which since cf576ffc writes no ping before the connection's first message
    is read and keeps its silence rule from the connection's start, stays live past its drop bound because the rig speaks first. It
    does not prove the mend itself: against this rig, which is live and speaks first, an early ping was harmless too, so the row
    does not tell this pin from 2ae7ac7b. Whether the rig heard nothing of PlayMap's
    before its own first message on that socket is not read, and no row restates liveness as that order: the link is TLS, the rig
    keeps no order of a socket's first messages (only its acceptance), and PlayMap records none (open, above).
  - **S2.1b, held tighter.** Its free-key watch (7 s past PlayMap's next context post) now also holds that the rig's record keeps
    the one socket PlayMap was refused on — one link at every read of the watch (the rig groups a node's sockets and names the
    oldest's time, so a redial beside the old socket reads as two links) and one accepted time from the refusal through the
    watch — so PlayMap holds the one connection while the rig keeps the refused link open, never dialling again. Run 476's red
    test was about another case, a link the rig refuses and closes unread (the viewing-code door), which has no lane row (open,
    above). In the first run: 27 reads, all live and amber, one connection.
  - **S3.8 (new) and S3.9 (new): the speaker's receipts.** Read from Patterns' wire, STATE and journal, with the rig's cable as
    the lane's means. The wire answers `STAGE MESSAGE` with a bare `OK` whichever way a message goes, so each row reads the route
    from Patterns' journal: a `Requested` row in its own words, "To Stagewatch Rig Hall's speaker: '…' — its receipt and the
    speaker's ACK come back here", which a message kept on the desk never gets. S3.8: the control goes to the rig's speaker screen
    (STATE `speakerFrom` `stagewatch`, `speakerAck` `sent`, the journal's "on the speaker's screen (message 1)", the rig's frame
    naming message 1 in its words); the rig's cable pulled before Patterns' link has heard the silence, a message whose request
    reaches no connection is `not-sent` (in the first run 4.1 s after the line, Patterns' 4 s call), "no connection to Stagewatch
    Rig Hall could be made", one journal row; the cable pulled again and Patterns' one connection to the rig ended with lan.py's
    drop as the next message waits for its connection, `not-sent` (in the first run 127 ms after the line), "the link to Stagewatch
    Rig Hall dropped before it was
    sent"; neither reached the rig: with the cable back and every link live, its frame still names message 1 in the control's
    words, and the next message is applied there as message 2. S3.9: the rig's show thread stopped (`stall 9000`), a message said
    2 ms after, the rig's cable pulled 1 s after the line while the rig's web server holds the request for its show thread (it
    answers `accepted` 3 s after it took it, into the pulled cable, and the row fails on that margin if the pull came 3 s or more
    after the line); Patterns' receipt is `unconfirmed` (in the first run 4.1 s after the line), "no answer in 4 s", one journal
    row and none saying not sent; the cable back, the rig runs it as its show thread turns over and its frame names it (in the
    first run 6 ms after, message 3) — it had reached the rig — and Patterns' STATE stage row then says it `speakerFrom`
    `stagewatch`, `speakerAck` `sent` (recorded, not held). Each receipt word is read while STATE's `pendingSpeaker` is the leg's
    own message, so it is that message's and never an earlier leg's, and each journal row is held by its `Outcome` (`not-sent`,
    `unconfirmed`) beside its words. Each row clears the rig's speaker screen at its end. The rows read
    101.2 as REMOTE.md's STAGE MESSAGE row at d7ef79a says it; a message asked while Patterns' link has already gone (stale or
    gone) never becomes a speaker call at all and stays on the desk's displays with the route's words, which no row asks.
  - **Read, and no row: Patterns' 101.3 and 101.6.** They change what Patterns' Nodes line draws beside a key's standing (the
    approval desk's words, one value with the standing); STATE carries none of it and no lane row reads the Nodes line (the rows'
    `standing` reads are the rig's own playout link's, S4.6 and S4.7), so no row is added.
  - **Open** (each with what it waits for, in *What this release did not do*, above): the order of PlayMap's first ping against
    the rig's first message; a keyless PlayMap link the rig's viewing-code door shuts; a rig whose web server never answers.
    ECOSYSTEM.md's lane line still names the pins of 2.23 (Patterns' Round 99.7, PlayMap 2ae7ac7b); it is outside this
    unit's papers, left for the next papers commit.
  - **The runs.** `tools/test.sh build interop` at the new pins before any row moved (LAN 45 of 45, laptop 5 of 5, offline 3 of 3);
    the new rows in scoped reruns while they were written; a whole validate with them (unit 6256, e2e 94 of 94, the self-check 76,
    LAN 48 of 48, laptop 5 of 5, offline 3 of 3: S2.1d paired 105 ms after the line, its socket accepted 7 ms after it, 65 reads
    from 98 ms to 16.2 s; S3.8's legs `not-sent` 4.1 s and 117 ms after their lines; S3.9 `unconfirmed` 4.0 s after its line, its
    frame naming message 3 7 ms after the turn-over). Then the unit's review was folded in (S2.1b's watch holds one link at every
    read; S3.8 and S3.9 read each receipt word while `pendingSpeaker` is the leg's own message and hold each journal row's
    `Outcome`; S3.9 holds its cable pull inside the rig's 3 s receipt wait; `nodes.e2e.cjs` holds a later `connectedAt` for a
    socket dialled again), and the unit's whole validate ran once with the final files, each lane its own run, TMPDIR under
    artifacts and removed after: `tools/test.sh build unit` (unit 6256 passed, 0 failed, 0 temp items left; `InteropDocTests`
    holds BUILD.md's rows table to the drivers, S2.1d, S3.8 and S3.9 among them), `tools/test.sh e2e` (95 of 95, `nodes.e2e.cjs`
    holding `connectedAt` and its redial leg) and `tools/test.sh interop` (the self-check 76 of 76; Patterns built "with the .NET
    SDK 10.0.404, as dotnet resolves its global.json", Mapper "with the .NET SDK 10.0.404, the newest this machine has (it has no
    global.json)"; LAN 48 of 48, the laptop 5 of 5, offline 3 of 3), every lane passed. In it S2.1d's link was paired 105 ms
    after the line, its socket accepted 8 ms after it and read 65 times from 97 ms to 16.2 s after, one connection throughout;
    S2.1b's watch read 27 times, all live and amber, one link at each read, one socket; S3.8's no-connection leg was `not-sent`
    4.1 s after its line and its dropped leg 108 ms after (one connection of Patterns' to the rig ended), each read with its own
    message pending, the control message 1 and the one after the legs message 2 on the rig; S3.9's cable was pulled 1.0 s after
    its line, its receipt `unconfirmed` 4.05 s after it, and the rig's frame named it (message 3) 107 ms after its show thread
    turned over. No row failed in either validate, and none was rerun.
- **The lane at PlayMap's five fix batches of 2026-11-17 (SW24.1v).** A lane unit after SW24.1u; nothing of Stagewatch's product
  changed, as the lane proved no defect of Stagewatch's own, and no row or driver moved.
  - **The pin and the SDKs.** `tools/interop/siblings.json` pins Mapper at 158d0b32 (fix-scan-cue-words, the last of the five; on
    its pushed working branch, `git branch -r --contains 158d0b32`); Patterns d7ef79a and AGMessage d0e3961 as they were. The
    lane's build lines say: Patterns "with the .NET SDK 10.0.404, as dotnet resolves its global.json", Mapper "with the .NET SDK
    10.0.404, the newest this machine has (it has no global.json)".
  - **What moved in PlayMap between the pins** (`git log --stat cf576ffc..158d0b32`, each batch with its CARRYOVER entry):
    fix-ci-windows-bounds (f8e038a7) and fix-ci-stall-measure (dd4d82f5), CI and tests only, a scheduling probe in every test host
    that stays off unless `PLAYMAP_SCHEDULING_PROBE=1`, which the lane never sets; fix-foldercamera-cue-words (1a6386db) and
    fix-small-test-items (ab22f621), tests only; and fix-scan-cue-words (158d0b32), the one change under `src/`
    (`src/PlayMap.Engine/Scanning/CuedCapture.cs`, `FolderCamera.cs`, `ScanRunner.cs`): a Folder camera's words stand in STATE's
    `scan` block, as the stage `waiting`, only while it waits for the picture they ask for, with no verb, STATE field or wire word
    added. No driver of the lane reads STATE's `scan` block, a scan's stage or a Folder camera (`git grep` over `tests/interop` and
    `tools/interop` finds none), and the lane drives no scan, so it proves nothing of that change beyond PlayMap building and every
    other row holding; no row is added, as a scan driver is a new mechanism (open, with its design, in *What this release did not
    do*, above).
  - **ECOSYSTEM.md**: its lane line gave 2.23's 49 rows and pins (Patterns' Round 99.7, PlayMap 2ae7ac7b) as 2.24's, and its
    roadmap called Patterns' Round 99 in flight; the line now keeps 2.23's 49 rows (41, 5 and 3) as 2.23's and says what the lane
    runs at 2.24's pins (56 rows: 48, 5 and 3, against Patterns' Round 101 at d7ef79a, PlayMap 158d0b32 and AGMessage 0.5.0), and
    the roadmap that Round 99 has closed.
  - **The runs.** The implementer's: `tools/test.sh build interop` at the new pin, no row moved (its three topologies one after
    another in that one run): the self-check 76 of 76, LAN 48 of 48, the laptop 5 of 5, offline 3 of 3, every lane passed; then
    `tools/test.sh unit` (6256 passed, 0 failed; `InteropDocTests` holds BUILD.md's rows table to the drivers) and
    `tools/test.sh e2e` (95 of 95). The unit's whole validate, once, after the review was folded in (ECOSYSTEM.md's lane line
    keeping 2.23's 49 rows as 2.23's): `tools/test.sh build unit e2e interop`, green the first time: unit 6256 passed, 0 failed,
    e2e 95 of 95, the self-check 76, LAN 48 of 48, the laptop 5 of 5, offline 3 of 3, its build lines naming the same SDKs. TMPDIR
    under artifacts and removed after each. No row or test failed in either run, and none was rerun.
- **The lane at PlayMap's batches of 2026-11-17 and 2026-11-18 (SW24.1w).** A lane unit after SW24.1v; nothing of Stagewatch's
  product changed, as the lane proved no defect of Stagewatch's own, and no row or driver moved.
  - **The pin and the SDKs.** `tools/interop/siblings.json` pins Mapper at d27c894c (fix-preflight-priority-leak, the last of the
    five; on its pushed working branch, `git branch -r --contains d27c894c`); Patterns d7ef79a and AGMessage d0e3961 as they were.
    The lane's build lines say: Patterns "with the .NET SDK 10.0.404, as dotnet resolves its global.json", Mapper "with the .NET
    SDK 10.0.404, the newest this machine has (it has no global.json)".
  - **What moved in PlayMap between the pins** (`git log --stat 158d0b32..d27c894c`, each batch with its CARRYOVER entry):
    fix-sink-refusal-words (f8282af0), the one change under `src/` (`src/PlayMap.Engine/Assistant/StagewatchProposalSink.cs`: an
    offer's refusal kept apart from the pull's own problem, a pull that asks the desk nothing changing neither), with no verb,
    STATE field or wire word added; fix-ci-nodehost-measure (eccb35a0), fix-ci-nodehost-mend (7ffde5c6),
    fix-ci-priority-measure (15499771) and fix-preflight-priority-leak (d27c894c), CI, tests and tools only, their
    `PLAYMAP_NODEHOST_*` and `PLAYMAP_SCHEDULING_PROBE` never set by the lane. S3.5 and S3.7 drive the path beside the sink
    (PlayMap collecting the rig's approvals through its Stagewatch link) and passed as before; no row reads the sink's words, as no
    host of PlayMap's switches it on, so the lane proves nothing of that change beyond PlayMap building and every row holding; no
    row is added, as the row waits on PlayMap (open, with its design, in *What this release did not do*, above). In the implementer's run S3.5
    read PlayMap cued and the rig's desk done 1.66 s after the proposal, and S3.7 the rejected proposal never collected, the one
    approved after it collected and done, PlayMap's journal holding no row of the rejected line.
  - **ECOSYSTEM.md**: its lane line named PlayMap 158d0b32; it names d27c894c. Nothing else in it names a pin.
  - **The runs.** `tools/test.sh build interop` at the new pin, before any row moved (Stagewatch built with the unit's four
    changed files, `siblings.json` and three papers, as the lane's `builds.json` records; its three topologies one after another in
    that one run): the self-check 76 of 76, LAN 48 of 48, the laptop 5 of 5, offline 3 of 3, every lane passed;
    then `tools/test.sh unit e2e` over the papers: unit 6256 passed, 0 failed (`InteropDocTests` holds BUILD.md's rows table to the
    drivers), e2e 95 of 95; after these numbers were written, `tools/test.sh unit` again over the papers: 6256 passed, 0 failed.
    The unit's whole validate after the review (its fold-in moved papers only: this run's words, these numbers and one BUILD.md
    line rewrapped): `tools/test.sh build unit e2e interop`, green the first time: unit 6256 passed, 0 failed, e2e 95 of 95, the
    self-check 76, LAN 48 of 48 (S3.5 in 1.77 s, S3.7 in 2.10 s), the laptop 5 of 5, offline 3 of 3, its build lines naming the
    same SDKs. TMPDIR under artifacts and removed after each. No row or test failed in either run, and none was rerun.
- **The 2.24 papers (SW24.2).** REMOTE.md's 2.24 section (each item and row, and what a reader may rely on), NODES.md §4's context
  and node links and §6–§7's level-0 items, FEATURES.md's 2.24 entry, README.md's index and release line, ECOSYSTEM.md's roadmap
  and lane lines, and this section; no code. The version stays 2.16.0 in the tree, as `release.ps1` moves it on the PC.

## The merged plan's lane rows (E5, `docs/ecosystem/merged-plan.md`)

Lane rows alone: nothing of the product changed.

- **A GO whose answer is lost (E5.2, row S4.9).** The first lane row in which a real peer ran a GO and Stagewatch never heard so.
  - **How the answer is lost and the GO is not.** `tests/interop/lib/cutter.cjs` (E5.1) relays the VT rig's link to PlayMap's wire on
    the switch. PlayMap answers a line after it has run it, so once the answer's first bytes are at the relay the GO has run; the relay
    forwards none of that line and ends both sockets. `lan.py`'s `drop` and `cable` cannot do this: they race an answer that takes less
    than a millisecond, and a cable cuts both ways. Level-0 pairing signs no address, so neither app can tell the relay is there.
  - **What it holds.** One advance, read from PlayMap (its STATE's item and `show.lastGo`, its journal's one row for the line);
    `unconfirmed`, read from Stagewatch (the receipt's stage and effect, the record's count); no repeat, read from the relay (one GO
    over every connection).
  - **How long it looks for a repeat.** Until the link has asked PlayMap `WHOAMI` a second time since it paired again: it asks every 5 s,
    the longest of the periods at which it writes by itself, so what it might send as it comes back or on one of those has had its turn.
    Then a later pause is applied, and as the link writes in order, whatever it sent by then is at the relay. The relay and PlayMap are
    read once more when that rig is stopped. A repeat set for later than that (a wait of its own of 10 s, say) the row would not see.
  - **What PlayMap's item alone would not show.** A GO sent again carries the old `EXPECT`, which PlayMap refuses, so its list would
    still stand on the second item. The relay's count and PlayMap's journal, which keeps refused lines too, are what catch it.
  - **What it leaves open: S4.8.** PlayMap's link stands at level 0 and keeps no receipts, so a lost answer there ends at `unconfirmed`,
    rightly. S4.8 asks the rest of Patterns' link: `RECEIPTS` after the redial, then applied, run once. That link runs inside TLS, where
    a relay sees no lines, so S4.8 still waits for the netfilter step.
  - **The runs.** The LAN lane with the row, whole, green the first time: 49 of 49, S4.9 in 1.3 s, PlayMap's link paired again 0.5 s
    after the cut. Then each fault put in alone and taken out, the row red each time: the relay forwarding the answer before it cuts
    (the receipt `applied`); the relay cutting before PlayMap has the GO (no answer to lose; with an answer made up in its place,
    PlayMap's list still on the first item, and with that check left out its last GO still the one before); the link sending its
    unconfirmed command again once paired (PlayMap's journal holding a second row, refused; with that check left out, two GOs at the
    relay); a receipt that calls an unconfirmed outcome applied (its stage). With the faults out the row is green again.
    At first the row read the relay as soon as the link was back, and a link that sends the command again 2 s after it goes
    unconfirmed passed it. Now that it waits for the second `WHOAMI` it takes 6 to 7 s, and such a link is red at 0.7, 2 and 4.5 s (two
    GOs at the relay).
- **PlayMap's timer row (E5.3, row S2.1e).** Show Bus §6's P3 between two real apps: what PlayMap shows from the rig is a row of its
  own context, named at the rig's own item.
  - **What it holds.** A new project's one output is given `timer:stagewatch` on PlayMap's wire, and its context then has exactly one
    row that starts at a timer, `@<the rig's id>/timer` feeds `output:op_1`, in its link item's light; the rig's own context carries
    `timer`, so the row's far end is a thing the rig says it has. No such row stands before, and none once the output shows its canvas
    again. An output of a headless node on null backends is enough, as the row is drawn from the project's output and never from a frame.
  - **The runs.** Green the first time (the row there 15 ms after PlayMap's OK, gone 3 ms after the next); red with the output given a
    colour instead (no row), and with the id expected without its `@`; both taken out.
- **The first nightly run at the siblings' heads (2026-12-23, `main` at 7d861c9) is red, by one cause.** AGMessage's head is 0.5.1, which
  calls a link with no key `viewing`; the lane gives AGMessage no key and asks every link to be live. Every row that asks it is red: on the
  LAN S4.7, S6.1, S6.1b, S3.8, S3.9 and S8.4, on the laptop S1c.1 and S1c.3, offline S1b.1, and S7.4 behind them in each. S4.7 fails there
  before its drop, not by the runner's kernel. Patterns' and PlayMap's heads were in the same run and no red row names either. It gates
  nothing, and stays red each night until E5.4: the lane at AGMessage 0.5.1, with a key of its own or its rows reading `viewing`, the owner's
  to say. *Since then (E5.4):* the owner said a key, and the cause is closed here: the whole lane, run here on
  2026-12-24 at the siblings' `main` heads (below), is green, every row named above in it. GitHub's own run of it on `main` at 42e0686
  (heads run 2, started by hand that day) is green too: 51, 5 and 3 rows.
- **AGMessage at 0.5.1, with a node key of its own (E5.4, row S2.2).** The owner said yes to both on 2026-12-24. Nothing of
  Stagewatch's product changed; Patterns' and PlayMap's pins did not move.
  - **The key.** The rig makes one more (four on the LAN, three on the laptop and offline). It is new each run, in the register the
    sweep looks for, and handed to AGMessage in its own settings file before its first start, where its server seals it. The address
    beside it is typed `https://`.
  - **What S2.2 holds.** AGMessage's own health: connected, the key accepted, over TLS pinned at the rig's certificate. The rig's `nodes`
    line: that id, a messenger, verified by that key; and the rig's own mark of a key seen in clear, absent. The rig's row for AGMessage
    says AGMessage's own light and headline. Stopped, its settings hold the pin of the rig's certificate; restarted with nothing typed, its
    link is accepted, pinned and proved again, and the rig holds a context AGMessage built after the stop. The rig keeps a post for 30 s and
    its words are the same either side of a restart, so the row goes by the context's own time (`at`), read through the rig's MCP
    `get_context`. The laptop's S1c.3 and offline's S1b.1 read the link and the rig's record of it: not the context, not the restart, and
    nothing of a key in clear, which the rig marks only from another machine.
  - **The rows that held it without a key.** S1.4 holds its context row as the others'. S2.7 adds AGMessage's key to the posts refused, and a post
    for a messenger no app is, whose forged row nothing would overwrite. S8.1 holds its context row green. S1.5 reads what AGMessage now draws of
    the rig: the rig's own light, amber only by the links it accepted at level 0. S9.2 names both level-0 links. S8.4, the app only seen, runs a
    second AGMessage that is given no key: heard by its hello alone, `viewing`, and never a reason to hold the doors.
  - **The two open questions, read from the running apps.** The rig serves TLS on the laptop and offline too, so `https://127.0.0.1` is
    typed everywhere. AGMessage's `data/settings.json.bak` holds the key as typed after its server's first save, and until its second, which
    is the certificate's pin, or the context token it makes when that is first read, and a pin within 0.1 s of the seal falls into the first
    save. So the copy stood in clear in some runs as S1b.1 was read, and in none at the sweep, whose own reading of the token comes first.
    The driver removes that file before the sweep either way.
  - **The faults put in.** Each alone, each red, each taken out. The free key in AGMessage's place: S2.2 (the rig's record names
    another key's id) and every row that reads the keys' bindings. The key typed `http://` on the LAN: S2.2 (no TLS, no pin, "the rig saw
    its key in clear from 10.99.0.5"), and S1.5, where Patterns draws the rig's own amber for it. The backup file: with the server's first
    copy put back as it stops, the sweep is green while the driver names the file and S7.1 red when it does not
    (`settings.json.bak holds stagewatch.nodeKey…`). Left out without that, offline stayed green, for the reason above.
    Then, for what a restart and a dead server hide: a restarted server that posts no context leaves S2.2 red ("the context the rig holds was
    built 250 ms before AGMessage stopped"), and so does one that saves no pin, though its link reads pinned. Offline, a server that ends before
    it seals the key, and one that seals it and leaves the clear one beside it, are each red (the second by the sweep, which names
    `data/settings.json`), and that file is gone after the run and named in the matrix.
  - **For PlayMap (its owner's), seen by the first of them.** PlayMap decides whether it collects a desk's approved lines when it dials, from the
    hello heard by then. Started with the rig's address in its settings, it dials before any hello, so it collects none until it is linked
    again. S2.1b and S2.1d link it again in every whole run, which is why S3.5 and S3.7 pass; they were red where those two stopped early. No
    row holds PlayMap's first link to it.
  - **For AGMessage (its owner's).** An install whose settings still hold a key in clear (typed by hand, or kept from 0.2) is sealed at the next start, but
    `settings.json.bak` keeps the clear copy until some later save; a second save as the key is sealed would end it.
  - **The runs.** The first whole run was red on the LAN (S1.5) and the laptop (S1c.3), S7.4 behind each: the lane still asked AGMessage to draw the
    rig green, and with a key it draws the rig's own amber. Then, `tools/test.sh build unit interop` whole at the pins: the unit suite 6256
    passed, 0 failed; the self-checks 79 and 44; LAN 51 of 51, the laptop 5 of 5, offline 3 of 3. The lane again, the nightly's way
    (`SW_INTEROP_HEADS=1`), at Patterns 3821d9b, Mapper ed891283 and AGMessage 4415e6e (0.5.1's code): the same 51, 5 and 3.
  - **What it leaves open.** S2.5, AGMessage's rows with the desk (S3.1, S3.2, S3.8 as its own, S7.3's leg), its stuck row (S6.2c), and 0.6.0.

## Lab line LB-1 — finding apps on one machine with no network (Show Bus 1.4's carrier)

Show Bus 1.3 names no carrier that finds apps on one machine with no network (`docs/SHOWBUS.md` §2): there a typed
address (127.0.0.1 and the port) links them, in each app's link settings. `tools/BusCarrierProbe` measures which carrier
would. It binds six listeners on UDP 9928, in this order, each with SO_REUSEADDR, as the apps bind theirs: 1 and 2 on
every interface (as Stagewatch and AGMessage listen, PlayMap on any bind but loopback, and Patterns with its wire on
every interface), joined to 239.255.99.28 on 127.0.0.1; 3 on every interface, joined to nothing, as every reader is
today; 4 on 127.0.0.1, as PlayMap listens when its bind is loopback, and 5 on 127.0.0.1, as Patterns listens when its
wire is bound to loopback (Patterns binds its hello listener to the wire's bind address), both joined; 6 on one
adapter's own address, as Patterns listens when its wire is bound to its control network, joined, and left out with
every adapter off, as no node can bind one then. It sends five datagrams to each of 127.0.0.1, 127.255.255.255 and
255.255.255.255 from an unbound socket that follows the route, as Stagewatch's hello does, and to 239.255.99.28 out of
127.0.0.1, and prints who heard what as Markdown, with the listeners in one process and then each in a process of its
own. A carrier for 1.4 reaches every listener a node using it would be: all six (five with every adapter off), or for
multicast every one that joins.

Before each layout binds and while it listens, the probe reads the machine's table of UDP sockets on the port (every
process's, the operating system's own list). A socket there that is not the probe's — an app that listens without a
word, as a node bound to loopback does, since §2 has it say no hello — or a datagram from this machine that is not the
probe's prints a △ line, leaves that layout's every-node column `unclaimed`, and the run exits 1. A listener that stops
before the probe is done with it (its socket failing receive after receive, or its own process reaching the limit it
reckons from the run's numbers) is shown stopped, with why, and the carriers it counts for read `not measured`. The
suite's `BusCarrierProbeTests` hold these rules, and run the probe on a free port clean, beside a silent socket on
127.0.0.1 and beside an app sending there. 1.4 names the carrier from the Windows records; until they are in, nothing
changes.

### The run (the maintainer's, on the PC)

```pwsh
dotnet run --project tools\BusCarrierProbe -c Release     # close Stagewatch, Patterns, PlayMap and AGMessage first
```

Twice: with the network up, and with every adapter off — Wi-Fi, Ethernet and the virtual ones (Hyper-V, WSL, VPN).
Close Stagewatch, Patterns, PlayMap and AGMessage first; on an installed PlayMap node `PlayMap.Supervisor.exe stop` stops
its engine and holds it until `resume` (the service starts it again otherwise; stopping the service alone leaves the
engine running). The first run may bring Windows' firewall prompt for the probe while it runs: allow it, check that the
network's profile is Private (Settings → Network & internet → the adapter → Network profile type) or that the rule it
made covers the profile in use, and take that first run again, as its rows were measured while the prompt was open. Its
`network` line says which condition it measured and names any adapter still up. A run with a △ line, or with a cell
reading `stopped`, is taken again; only a run that exits 0 goes in. Each run's Markdown goes below as it printed.

### The records

| condition | where, when | what it says |
|---|---|---|
| Linux, network up | the cloud bench: Ubuntu 24.04.5, .NET 10.0.13, 2026-10-26 | no carrier reached every node |
| Linux, every adapter off | the same, in a network namespace holding only `lo` (`unshare -n`, `lo` brought up) | no carrier reached every node |
| Windows 11, network up | the maintainer's PC | **not run** |
| Windows 11, every adapter off | the maintainer's PC | **not run** |

**Linux, network up** (three runs, each with the listeners in one process and apart, every one exiting 0 with no △
line; the six layouts alike but for which 127.0.0.1-bound listener took the unicast: 5 in five of them, 4 in one, as
here, never both; listener 6 was on eth0's address):

| carrier | sent | 1: 0.0.0.0, joined | 2: 0.0.0.0, joined | 3: 0.0.0.0, not joined | 4: 127.0.0.1, joined | 5: 127.0.0.1, joined | 6: an adapter's address, joined | every node |
|---|---|---|---|---|---|---|---|---|
| 127.0.0.1 | 5 | 0 | 0 | 0 | 5 from 127.0.0.1 | 0 | 0 | no |
| 127.255.255.255 | 5 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 0 | 0 | 0 | no |
| 255.255.255.255 | 5 | 5 from eth0 | 5 from eth0 | 5 from eth0 | 0 | 0 | 0 | no |
| 239.255.99.28 via 127.0.0.1 | 5 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 0 | 0 | 0 | no |

Listeners: 1 joined · 2 joined · 3 joins nothing · 4 joined · 5 joined · 6 joined.

**Linux, every adapter off** (two runs, each in both layouts, every one exiting 0 with no △ line; listener 4 took the
unicast in all four):

| carrier | sent | 1: 0.0.0.0, joined | 2: 0.0.0.0, joined | 3: 0.0.0.0, not joined | 4: 127.0.0.1, joined | 5: 127.0.0.1, joined | 6: an adapter's address, joined | every node |
|---|---|---|---|---|---|---|---|---|
| 127.0.0.1 | 5 | 0 | 0 | 0 | 5 from 127.0.0.1 | 0 | none | no |
| 127.255.255.255 | 5 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 0 | 0 | none | no |
| 255.255.255.255 | 0 · NetworkUnreachable | 0 | 0 | 0 | 0 | 0 | none | no |
| 239.255.99.28 via 127.0.0.1 | 5 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 5 from 127.0.0.1 | 0 | 0 | none | no |

Listeners: 1 joined · 2 joined · 3 joins nothing · 4 joined · 5 joined · 6 none: no adapter is up, so no node can bind
one's address.

**What Linux says.** No one carrier reaches the 127.0.0.1-bound listeners and the ones on every interface together, and
the four together do not either: the 127.0.0.1-bound listener the unicast passed over, and the one on eth0's address,
heard none of them. A unicast to 127.0.0.1 goes to one 127.0.0.1-bound listener alone: two nodes bound there share
that one address, so a copy sent to 127.0.0.1 reaches one of them, never both. 127.255.255.255 and the group on loopback
reach every listener on every interface and neither 127.0.0.1-bound one, joined or not; the group also reached listener
3, which joined nothing (Linux hands a socket bound to every interface the groups any socket on the machine joined).
255.255.255.255 needs an adapter up, arrives from that adapter's address, and with none fails to send. The listener on
eth0's own address heard nothing at all: Linux gives a broadcast or a group's datagram only to a socket bound to every
interface or to that very address, and a unicast only to its own. So on Linux a 1.4 carrier would need every node's
hello listener on every interface (PlayMap's and Patterns' narrower binds moved, for the hello alone), whichever of
127.255.255.255 and the group it named. These runs had SO_REUSEADDR and SO_REUSEPORT both: on Linux .NET sets the second
with the first, as in Stagewatch, Patterns and PlayMap, and a unicast to an address several sockets share then goes to
one of them by a hash of where it came from (the probe's listeners line says so); Node's `reuseAddr`, AGMessage's, sets
SO_REUSEADDR alone, which gives such a unicast to the socket bound last, again to one of them. The verdicts are the same
either way. Windows is unmeasured on every row; its documentation calls unicast delivery to a shared port indeterminate.
