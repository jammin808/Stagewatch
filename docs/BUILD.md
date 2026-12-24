# Build & ship

## Prerequisites

| Tool | Why |
|---|---|
| **.NET 10 SDK** (LTS) | All non-VSTO projects |
| **Visual Studio Build Tools 2022** with the "Office/SharePoint development" workload | Required for VSTO (`Timer.PowerPoint`). NuGet alone can't build a VSTO add-in. |
| **NDI Tools / NDI Runtime** (https://ndi.video/tools/) | Optional, on the machine that *runs* Stagewatch. No build-time dependency: the runtime DLL is loaded at run time. |
| **Inno Setup 6** (https://jrsoftware.org/isinfo.php) | Builds the installer in `installer/`. |
| **Code-signing cert** (EV preferred) | Avoids SmartScreen warnings on first run. |

## Repo layout

See `README.md`.

## Quick build

```pwsh
dotnet restore
dotnet build -c Release
```

That builds Core / Licensing / Companion / Output / App / KeyGen. **Timer.PowerPoint is intentionally excluded** from the basic CLI build — open `Timer.sln` in Visual Studio with the Office workload installed, or run `MSBuild` after installing the VSTO targets.

## NDI

Nothing to build. `Timer.Output/NdiNative.cs` loads `Processing.NDI.Lib.x64.dll` at run time from
`NDI_RUNTIME_DIR_V6` / `_V5` / `_V4` (set by the free NDI Runtime / NDI Tools installer), the app folder, or the
DLL search path. Without it the NDI button explains what to install. Don't redistribute the runtime unless
you follow the NDI SDK licence; pointing users at NDI Tools is simpler. Display "NDI® is a registered trademark
of Vizrt NDI AB" (already in Settings → About).

## Licensing keys

Already set up for this repo (2026-10-08): a fresh build pepper, and an ECDSA P-256 public key in
`CryptoEnvelope.cs` whose private key is at `%USERPROFILE%\.stagewatch\license-signing-key.pem`.
See `docs/LICENSING.md` for issuing licenses and master serials, and for key rotation.

## Tests

```pwsh
dotnet run --project tests/Stagewatch.Tests      # engine, schedule, CSV, commands, OSC, web, windows, Companion, licensing
cd companion-module; npm test                      # Companion module
```
Both exit non-zero on any failure. The positive licence-signing tests run only where the private key exists.

### The Linux bench (cloud sessions, CI's Linux job)

Everything but WPF, WMI, COM and PowerPoint also builds and runs on Linux (the root `Directory.Build.props` sets
`EnableWindowsTargeting` off Windows):

```bash
tools/setup-dev.sh            # .NET 10 SDK, Node packages, Chromium's headless shell (Playwright)
tools/test.sh                 # build, unit, module, holo, e2e — or name lanes: tools/test.sh unit e2e
tools/test.sh pageshot        # PageShot's screenshots into artifacts/pages
tools/test.sh rig             # the headless rig in the foreground: open its pages in a browser
tools/test.sh interop         # not a default lane: the real apps at their pins on one LAN, then on one show laptop (below)
tools/test.sh help            # what each lane does, and the variables a person sets for them
```

- The suite names the checks it leaves to the Windows job (`Bench.OnWindows`): today the WMI hardware id, the crafted
  master file, the report file names and the slides agent's PowerPoint loop. On Windows it names the one it leaves to the
  Linux bench (`Bench.OffWindows`): `tools/showbus-copies.sh` run by bash. Neither is ever counted as passed.
- The suite, the browser workflows and the interop lane remove the temporary folders and files they make. The suite makes
  each through `Scratch`, named `sw-<kind>-<run>-<id>` with the run's tag, lists the temp folder's `sw-*` entries as it
  starts and as it ends, and fails on an entry of its own still there (its summary's `temp:` line counts them; a removal a
  process still holds is retried, then said there). An e2e file fails when a folder it made (`tests/e2e/temp.cjs`) stands
  at its end, and the rig runs there with the .NET runtime's diagnostics off, so a rig ended with SIGKILL leaves no pipe or
  socket behind. The interop lane removes each app's temporary folder once the apps have stopped, whatever a stop did, and
  names any it could not in its matrix (`tempFoldersLeft`). An entry made outside those makers would carry no run tag, so
  the suite also fails when any of its files but `Scratch.cs`, or the code the suite and the lanes run (`src/`, the rig,
  the scripted peer, the copies script), names the temp folder. An earlier run's leftovers, and what another run made,
  are never counted or touched.
- `tools/Stagewatch.Rig` is the real web server, Companion server and OSC server around a simulated show (timer,
  messages, blackout, a holding image, Next/Previous/GoTo, windows, screen commands, the contexts show apps post and
  their node links); anything else is refused with words. A message that asks for its acknowledgement (`ack`) is the
  app's, on the app's own signal board: its receipt's `refs.messageId` names the signal, frames carry `messageId`,
  `messageAck` (`sent`, then `done`: a message completes on its first answer, never `seen`) and `messageAckBy` and
  list it in `signals`; `ack <id>` answers it from a page, a show app or the operator, a newer message cancels it and
  `clearmessage` clears it, as the app's do. One the PIN does not speak for is named by its name and the device's
  address, the name cut to fit 40 characters, never the address. An ACK that would change nothing is refused: with a
  403 at the door once the cue has left the frame's `signals` (cancelled, or 30 s after its answer), with a 409
  receipt while it is listed but already answered. The three fields go back to `0`, `""`, `""` 30 s after the answer
  or the cancel, the message maybe still on stage, so a peer keeps `done` for the `messageId` it sent. The rig always
  makes the signal; the app, under a licence with no crew cues, puts the message up alone, and an `applied` receipt
  without `refs.messageId` means no answer will follow. A receipt's `effect` is free words (the rig's own; the app's
  is the status line it made, often empty for a remote message): a peer shows and asserts none of it. Its first output
  line is JSON with its ports, its node id and the node keys made in this run (`--port`, `--companion`, `--osc`,
  `--pin`, `--bind`, `--state`, `--view`, `--room`, `--node-keys`, `--exit-after`). For the interop lane:
  `--node-id <id>` keeps one id across restarts;
  `--bus PORT [--bus-to ADDRESS:PORT]` puts it on the Show Bus: it hears hellos on that port, joins the nodes it hears
  into its context as the app does, and says the app's own hello to Show Bus §2's targets on that port, or only to
  `--bus-to` (nothing while `--bind` is local, as the app; the ready line's `bus` is the port, or 0);
  `--tls <folder>` serves its certificate on its port beside plain HTTP, as the app serves its own (a connection that
  opens with a TLS handshake is encrypted): the app's kind, made in the folder on the first start and served again by every
  later one, so a peer that pinned it pins it again after a restart; off Windows the key's password is not sealed, so the
  folder is the rig's own: one not there yet is made the user's alone, and one already there is taken only when it holds
  nothing but the certificate's files and no other user may open it, else refused, never narrowed; the ready line's `tls` is
  its fingerprint (or null), and the hello names it with `https`;
  `--journal <file>|-` keeps the show journal as the app does (a file it can't open for appending is refused), and
  `/report` and `/api/report.csv` answer from it (404 "no report" while its show thread is stalled, as the app's);
  `--playout NAME=HOST:PORT[,patterns|playmap|auto[,tcp|wss|auto]]` (up to 8) runs a playout link to a Patterns desk or a PlayMap node as
  the app runs one, each with a pairing token of its own as Settings keeps one, from `STAGEWATCH_RIG_PLAYOUT_TOKEN_<NAME>`
  (the link's name upper case, `-` as `_`: `stage-left` reads `STAGEWATCH_RIG_PLAYOUT_TOKEN_STAGE_LEFT`), else from
  `STAGEWATCH_RIG_PLAYOUT_TOKEN` (never a flag, so no secret is in its arguments):
  `playout` and `patterns` lines go through the app's executor, each receipt the peer's own answer with its one follow-up
  on a WebSocket and Companion, and the context, the frame, the config and the journal take the links as the app's do (its
  running order never moves on a clip's end); the ready line's `playout` lists each link's name, kind and address;
  `--cue ITEM=LINK:LIST:ITEM[:standby][:together]` (up to 4 an item, ITEM its place in the rig's running order, LIST
  empty for a Patterns cue) puts a running-order cue on an item, run by the app's planner: a cue set to stand by does so
  at the end of the turn that loaded its item, unless the item started in it (PlayMap's CUE only on an idle playlist),
  and each cue GOes when its item first starts, one per sync group, those marked together at one instant where each
  link's clock allows (`AT` on a node's clock fit for it, held on the rig for the others), every row in the journal
  and its log (`playout: Item 4: …`, as the desk's status line has it);
  `--pin-file <file>` takes the PIN from a file's first line (never with `--pin`); `--secrets-out <file>` writes the
  PIN, the windows' addresses and the keys' secrets to a file of the user's own, so standard output and error carry none
  (each start rewrites it with that start's secrets, as its ready line would, so a key made on an earlier start isn't in
  it: read it after each start); `--exit-on-eof` stops it when its input ends. The rig is an approval desk as the app is
  (Show Bus §11, the app's own `DeskService`): show apps propose, collect and report on `/api/proposals` with their node
  keys, and `peer <app> <line>` and `desk approve|reject <id>|next` run over HTTP and a WebSocket by the app's sender
  gate; `--desk-fresh SECONDS` (0.2-600, the contract's 15 by default) is how long an app's last collect keeps it
  collecting (`tests/e2e/desk.e2e.cjs` runs it at 2, against three show apps asking every 200 ms). It grants windows as
  the app does: `window grant <window> <app>` finds its app among the show apps it hears (its node links, the contexts
  posted to it, the hellos on `--bus`) and the web server delivers each grant on that app's own key-verified link;
  operator frames end with `windows` while there is one, each grant its app took is a journal row and a log line, never
  an address, and `--state` keeps the grants, repairing them as it loads as the app's settings do (each repair said on
  standard error, never a token). The `--state` file holds the windows' and the page grants' addresses, which are view
  passes, so off Windows it is written owner-only (0600) as `--secrets-out` is, its temporary copy too, whatever mode an
  older file had (one found wider as the rig loads it is narrowed then, said on standard error as `state file: narrowed`);
  it keeps no `.bak` (on Windows the folder's own permissions hold it). Lines on
  its standard input: `stall <ms>`
  stops its show thread that long, as a stuck show (`stalled`, then `running`); `auth` reads the lockout tables, each
  address in its open minute (`addresses` for wrong PINs, `viewPasses` for wrong window addresses, viewing codes and
  crew links, `proofs` for wrong LINK proofs per address and key id, so a check that nothing is locked out reads all
  three); `heard` reads its hello table, the hellos it hears with
  `--bus` and nothing else (each id's kind, address, age and conflict mark); `nodes` reads its own record of the show
  apps' node links on `/ws` (each by the id it named, what speaks for that id, key, operator or none, the key that admitted
  it by its id, never its secret, its words for one it verifies none, and when it accepted its first socket, `connectedAt`,
  so a socket dialled again is a new time; a socket that only claims an id is not one);
  `links` reads its playout links as they stand (each link's kind and node as its peer said them, where its pairing
  stands, the clock its matched pongs believe and its 13.16.3 record, never a token); `revoke <key id>` is the desk's
  Revoke for a node key the rig made (the key leaves `--state` and every socket it admitted is checked again at once, so a
  node link it proved hears that the key was revoked; answered `revoked` once that has run, refused for an id no key has, the word said back only when it is shaped like a key id);
  `exit` stops it as Ctrl+C does;
  anything else is
  refused and a blank line is ignored. It exits 0 when stopped, 2 on an option it can't take, 3 when a server can't
  listen and 4 when the secrets file can't be written; on 3 and 4 the node keys made in that start aren't kept.
  `tools/test.sh rig` passes `$SW_RIG_ARGS` on to it (`SW_RIG_ARGS="--node-keys 2"`).
- `tools/BusCarrierProbe` is lab line LB-1, not a test: the build lane builds it and a person runs it
  (`dotnet run --project tools/BusCarrierProbe -c Debug --no-build`). It binds six listeners on UDP 9928 as the apps
  bind theirs (every interface, 127.0.0.1 twice, an adapter's own address), sends to 127.0.0.1, 127.255.255.255 and
  255.255.255.255 from an unbound socket, as Stagewatch's hello leaves, and to 239.255.99.28 out of 127.0.0.1, and prints
  who heard what as Markdown, for `docs/WHATS_NEXT.md`'s LB-1 records (`--port`, `--count`, `--wait-ms`, `--layout`). A
  socket on the port that is not its own, from the machine's table, leaves a record unclaimed. The suite references it:
  `BusCarrierProbeTests` hold its rules and run it on a free port, so the Windows job compiles it too.
- `tests/e2e` drives it with Playwright: the window workflows (swap only when drawn, hold/cue/release, a page that won't
  load, link loss and a restarted rig, revoke), every public page drawing a real frame alone and inside a window, the
  same commands over HTTP, Companion TCP, OSC and MCP, show apps' node links on /ws (`nodes.e2e.cjs`), a stuck
  show's exact beat (`stall.e2e.cjs`), the speaker's message and its acknowledgement as a show app sends and answers it,
  the bytes Patterns' fake Stagewatch is to copy (`message.e2e.cjs`), playout links to a fake PlayMap node and a fake
  Patterns desk (`playout.e2e.cjs`, `fakepeers.cjs`: pairing by proof, receipts in the peer's words with their follow-up,
  a refusal from the peer's own facts that sends nothing, every reader), windows granted to show apps (`grants.e2e.cjs`:
  a page grant opened, shown and green, the holder's placement claim, a draw grant, revoke and withdraw ending in plain
  black with no lockout, no grant's address in any output), and the rig as the interop lane drives it
  (`rig-faults.e2e.cjs`: its id across a restart, no secret on its output, `auth`, its input's end, the journal and
  report, no key kept by a start that failed). `SW_E2E_OUT=<folder>` keeps screenshots.
- `tools/showbus-copies.sh` is Show Bus 1.3's comparison of the trees (`docs/SHOWBUS.md` §14.5): it holds the master's own
  header and §14 to its body and its scripted peer (`tools/showbus/peerlink-peer.mjs`), then each tree the header's Landed
  line names — at `../Patterns`, `../Mapper`, `../AGMessage`, or `$SW_PATTERNS_DIR`, `$SW_MAPPER_DIR`, `$SW_AGMESSAGE_DIR`,
  or `Patterns=<dir>` — to it, and names each stale copy (`bash tools/showbus-copies.sh`; an absent tree is "not run", a
  failure with `SW_INTEROP_REQUIRED=1`). A tree the Landed line does not name is not compared: until then its copy is held by
  its own tree's test. The suite's `ShowBusCopiesTests` run it against this tree and trees made for it. It needs bash 4 and
  GNU sed, grep and coreutils: Linux, or Git Bash on Windows by hand.

### The interop lane (`tools/test.sh interop`)

Every other test plays the other apps with a script. The interop lane runs the real ones against each other: Stagewatch's
rig, Patterns' bench host, PlayMap's node and AGMessage's server, the three siblings at commits this tree pins, each app in
a network namespace of its own on one Linux kernel. It writes one matrix row per cross-app fact, pass or fail, with what it
read and how long it took. It is not a default lane: it builds three other repositories and runs for minutes.

```bash
tools/setup-dev.sh                                # once: Python 3.12+, unshare, nsenter, mount, the driver's packages;
                                                  # says a pinned sibling's .NET SDK this machine lacks
tools/test.sh interop                             # the build lane, the self-check, the siblings' builds, each topology
SW_INTEROP_TOPOLOGY=laptop tools/test.sh interop  # one topology: lan, laptop or offline
tools/test.sh help                                # every lane, and every variable a person sets for it
```

**The four apps.**

| App | What runs | Built from |
|---|---|---|
| Stagewatch | the rig (`tools/Stagewatch.Rig`, above): the real web, Companion and OSC servers around a simulated show; on the LAN it is on the Show Bus port, serves its certificate beside plain HTTP and makes four node keys, one each handed to Patterns, PlayMap and AGMessage in their own settings, one to nobody | this tree, as the build lane built it (the matrix says how many uncommitted files it included) |
| Patterns | its bench host (`tools/Patterns.Bench`): the real desk's services booted headless, its clips synthetic, control lines on its input (a clip, the assistant's proposal, and `trust <hex>`, the desk's own TRUST press beside the fingerprint its Nodes card draws) | the Patterns repository at its pin |
| PlayMap | its node host (`tools/PlayMap.Node`, `engine --headless`) on null backends: it plays and answers, and draws nothing | the Mapper repository at its pin |
| AGMessage | its server (`app/server.js`), its own page plain HTTP, on a Node its `engines` field accepts; its link to the rig typed `https://` with the node key the rig made for it. On the LAN row S8.4 runs a second one beside it, given no key | the AGMessage repository at its pin |

**The clones and the pins.**
- `tools/interop/siblings.json` pins each sibling to one full commit, never a branch or a tag, and names what the lane
  builds there. `tools/interop/pins.py` is its one reader, for the lane and CI's workflows alike, and refuses anything else.
- `tools/interop/build.sh` makes a clone of the lane's own for each sibling, `artifacts/interop/trees/<app>` (`git clone
  --shared --no-checkout` from the sibling's repository, then a detached checkout of the pin). It never builds, checks out
  or writes in a sibling's working tree or its repository, and builds one tree at a time: Patterns and PlayMap with `dotnet
  build -c Release --disable-build-servers`, AGMessage with `npm ci --ignore-scripts --omit=dev`.
- A pin names a pushed commit only. One the sibling's repository holds must be on one of its remote branches; one it does
  not hold is fetched from its origin into the clone, never into the sibling. A commit the sibling's repository holds on
  none of its remote branches is refused, even if it was pushed since from elsewhere: `git fetch` in that repository's
  `.git` brings its remote branches up to date and changes no working tree.
- A sibling whose `global.json` pins its .NET SDK builds with that SDK only: dotnet refuses a machine whose SDKs are all of
  another feature band. Patterns pins one since its round 98 (10.0.115 then; 10.0.404, the 10.0.4xx band, since its 101.5,
  `rollForward` `latestPatch`); Mapper and AGMessage pin none. Before any build starts, `tools/interop/sdk.sh` asks dotnet in
  each clone, where its `global.json` applies, so dotnet's own rules decide (a `global.json` that names no version takes the
  newest SDK; comments in it are read as dotnet reads them),
  and a machine where dotnet resolves no SDK there is not run, in words that name the SDK to install and the SDKs it has:
  Microsoft's `dotnet-install.sh --version <that SDK>` into the dotnet folder, beside the others (apt's `dotnet-sdk-10.0` is
  one feature band). `tools/setup-dev.sh` says the same for the pins in `siblings.json`, and says a pin its sibling's
  repository has not fetched. CI's interop job and the nightly heads job install each SDK a sibling's `global.json` names
  (`sdk.sh --named` reads it from the checkout) beside the `10.0.x` they install; Stagewatch has no `global.json` and builds
  with the newest .NET 10 SDK the machine has. Each build's line says the SDK it builds with: the one dotnet resolves from the
  sibling's `global.json`, or, for a sibling with none (Mapper), the newest the machine has, as dotnet answers in its clone.
- When the machine's Node is not one AGMessage's `engines` field accepts, the Node `build.sh` pins is fetched once into
  `artifacts/interop/node`, its SHA-256 checked, and never installed on the machine (`SW_INTEROP_AGMESSAGE_NODE` names
  another).
- `artifacts/interop/builds.json` then says what was built, at which commit, and on which branch each pin was seen pushed;
  the driver learns where each app is from it alone.
- The siblings' repositories are looked for at `../Patterns`, `../Mapper` and `../AGMessage`, or where `SW_PATTERNS_DIR`,
  `SW_MAPPER_DIR` and `SW_AGMESSAGE_DIR` say.
- A pin moves by hand, to a pushed commit at which every row of the lane passes; a row that needs a sibling's later work
  comes with the pin that brings it. `SW_INTEROP_HEADS=1` runs each sibling at the commit its repository has checked out
  instead (still pushed only), and `builds.json` and the matrix say how far each is from its pin: the nightly drift report,
  which moves no pin.
- The pins are the siblings' pushed heads: Patterns d7ef79a (its Round 101 closed, a repair round: a speaker message whose
  request never reached a connection is `not-sent` in the link's words, which rows S3.8 and S3.9 read beside `unconfirmed` for one
  the rig took and never answered; its `global.json` names the .NET SDK 10.0.404; on its Round 100, closed at a794633:
  `CONTEXT POST` from another app over a verified PeerLink, STATE's `bus.posted` and `bus.postRefused` and each `bus.apps`
  row's `posted`, which row S9.3 reads at none; a link it has
  told its last word `told` and closing until its socket ends, at the end of STATE's `decks` rows and EYE JSON's accepted row, which
  rows S4.6, S4.7 and S9.1 read untold; on its Round 99, closed at 52e176b: the Eye draws each app once, folded by the id its link
  proved, each link as one edge that says its source and carries its record, and EYE JSON and STATE's `eye` and `bus.apps` rows say
  so, which rows S9.1, S9.2, S5.4 and S6.2b read; its 99.7 makes a typed-address Stagewatch link that dialled
  the bare address look again at who is heard there and redial once as the node whose key it holds; its round 98, closed
  at 2515017, made its wire, 9697, a LINK acceptor with app keys, lists the link it accepted in STATE's `decks` rows, and tells TLS from plain by a connection's first byte, writing
  nothing before it, so every client of it speaks first: the lane's own wire client says its `HELLO` and then hears the `NONCE`
  that byte brought, row S0.1 holds that a connection which says nothing for 1.5 s hears nothing, and the VT rigs' playout
  links to it speak first too; its hello does not say `cap peerlink` yet, and the rigs' links to it stay level 0, amber,
  legacy), PlayMap d27c894c (its fix-sink-refusal-words: the sink that offers its assistant's proposals to a Stagewatch's
  approval desk keeps an offer's refusal apart from its pull's own problem, which no row reads, as no host of PlayMap's
  switches that sink on and its words reach no STATE; beside it four batches of CI and tests only; on 158d0b32's
  fix-scan-cue-words: a Folder camera's words stand in STATE's `scan` block, as the stage `waiting`, only while it waits for
  the picture they ask for, which no row reads, as the lane drives no scan; on cf576ffc's fix-link-first-ping, 9b7d1fca: its
  Stagewatch link writes no ping before the connection's first message is read, its silence rule still running from the
  connection's start, so it relies on the rig
  speaking first, which row S2.1d reads holding past the drop bound, and
  fix-hold-tests, tests only; on 031c9a3's fix batches, whose line wire says its greeting STATE only after a connection's proof,
  so a level-0 link to it counts no line it could not read; it offers no LINK yet), AGMessage 89104d8
  (0.5.1, its tag `v0.5.1`: a link with no key says `viewing`, one whose key the rig accepted `connected`). Patterns' link proves itself to the rig and the rig to it with the node key the rig made for it, pins the
  certificate the proof was made over and keeps a floor, so no person's Trust is asked on the LAN (row S0.2 reads the bench's
  trust line finding nothing waiting). The laptop and offline topologies link at 127.0.0.1.

**The topologies.** `tools/test.sh interop` starts `tools/interop/run.sh <topology>` once per topology inside `unshare
--user --map-root-user --net --pid --fork --mount-proc --kill-child`, with 20 minutes to finish. The run's processes live in
user, network, PID and mount namespaces of their own: no network socket of the machine's or of another session's (TCP, UDP,
an abstract Unix socket) is reachable from the run, no proxy reaches in, no setting of the machine's changes, and every
process of the run ends with it, a crashed driver's included. The namespaces do not hide the machine's files: the run sees
them as its user does, so a Unix socket bound to a path (a build server's pipe, a session bus) stays reachable. No app is
pointed at one: each app's environment is the lane's own (its `PATH`, and a home and a temporary folder of its own), with no
session bus or display in it. `tools/interop/lan.py` builds the topology with rtnetlink, and only in a fresh namespace made
for the run; it pulls a host's cable (its bridge port down) and drops one host's TCP connections to one address and port
(the kernel's sock_diag destroy, from inside that host: its socket aborted, the far end sent a reset), so a row can end one
connection and leave the cable and every other link as they were.

| Topology | What it is | Its driver |
|---|---|---|
| `lan` | separate hosts on one switch: a bridge at 10.99.0.1 (the driver, which never listens on the Show Bus port) and a namespace per app joined to it by a veth, each with its own address and loopback: the rig 10.99.0.2, Patterns 10.99.0.3, PlayMap 10.99.0.4, AGMessage 10.99.0.5. A broadcast crosses the bridge as on a real LAN, and a cable is pulled and put back at the bridge's end, so the host keeps its addresses as a machine with a pulled cable does | `tests/interop/lan.interop.cjs` |
| `laptop` | the maintainer's show laptop: the four apps on one host, its Wi-Fi a veth at 10.99.0.2 with a default route, the access point at 10.99.0.1; each app is typed the others' addresses as on one machine, 127.0.0.1 and the port | `tests/interop/laptop.interop.cjs` |
| `offline` | the show laptop with no network at all: the four apps on one host whose only interface is its loopback, so nothing is heard on the Show Bus and every link is an address typed as on one machine, 127.0.0.1 and the port; the rig makes its node keys and serves its certificate with no Show Bus port | `tests/interop/offline.interop.cjs` |

**Secrets.** Every secret the run makes or learns is in the run's register: the rig's PIN and node keys, its certificate's
password (kept unsealed beside the key off Windows), each app's token, and AGMessage's admin and context tokens. The driver
hands a secret to an app through an owner-only file in the run's secrets folder, a tmpfs of the run's own mount namespace
that is gone with the run; AGMessage's admin token through its environment, its one door for it, and so Patterns' and
PlayMap's tokens to the VT rows' rig, each in its playout link's own variable; and PlayMap's own token,
Patterns' token and PlayMap's node key through an owner-only settings file in PlayMap's home (`playmap.node.json`, its door
for them), on the disk; AGMessage's node key the same way, in its `data/settings.json`, where its server seals it as it starts;
and, in row S2.1b, two of the rig's keys (the free key, then PlayMap's own again) through
owner-only files in the secrets folder to a helper started in PlayMap's namespace, which pairs by proof with PlayMap's
token (from a file there too) and says each key to PlayMap's wire at 127.0.0.1 (`LINK STAGEWATCH`), as its operator types
it at its own machine, so no key crosses the run's LAN; the lane keeps what that wire says back, never what it sends. None
goes on a command line, and the one line an app prints a secret in by design
(AGMessage's start banner, with its admin token) is redacted by name before it is kept; every other line is kept as said.
The files an app keeps a secret in by design are on the disk, owner-only in the run's owner-only folder, until the app has
stopped and the driver removes them: PlayMap's settings and its keys, Patterns' settings, recovery record and certificate,
the rig's state and its certificate's folder (its key, and the key's password unsealed off Windows), and AGMessage's
`data/secret.key`, `keys` and `data/settings.json.bak`: the copy its server keeps of the settings file before the last save, which
holds the node key as it was typed until the settings are saved a second time. `data/settings.json` itself is left for the sweep, so
a key its server did not seal is found there; once the sweep has read it, or will not run (a server that never started stops S7.1
before it), the driver removes one that still holds the key and names it in the matrix (`measured.unsealedFilesRemoved`). A run cut short by its 20 minutes or by Ctrl+C does not get to remove them: they stay until
that topology's next run removes its folder, and `publish.py` never copies them. Row S7.1 reads every file the run kept,
once those are removed, for every secret of the register, in either case. A row's words name a secret and never say it.
`run.sh` hands the driver its topology in `SW_INTEROP_RUN_TOPOLOGY`, which nobody sets by hand.

**The rows.**
- Each row is one cross-app fact: a `node:test` test that writes its matrix row. The rows run in order: S0.1 starts the
  apps, the rows that take an app down come last but one, and S7.1 last, since it stops the apps to sweep what they left.
  The VT rows (S4.1–S4.4, S4.6, S4.7 and S4.9) run a rig of their own beside the room's, in its namespace on ports of its own
  (19950–19952) and off the show network, with playout links to Patterns' and PlayMap's wires, and stop it once they end, so
  the room's rig, its doors and the rows after them are as they were; both rigs' lockout tables are read after each.
  S4.9's link reaches PlayMap's wire through a relay of the driver's own on the switch (`tests/interop/lib/cutter.cjs`): once
  PlayMap's answer to the GO is at the relay the GO has run, and the relay forwards none of that answer and ends the
  connection, so what is lost is the answer and never the GO, and no clock decides it.
- A row is added only once it passes against the real apps. One that cannot pass yet is not in the lane, and
  `docs/WHATS_NEXT.md` names it with what it waits on.
- Each deadline is the contract's number × 1.5 + 2 s: a hello every 2 s, so heard within 5 s; stale after 6 s, said within
  11 s; gone after 12 s, within 20 s; a stuck show thread said within 9.5 s; a context within 9.5 s. It counts from the
  moment the app that caused the event says it happened, else from the driver's act, and a hello from the moment the last
  app said it was ready. A row that only gets to read after its deadline fails rather than claim it.
- After every row both of the rig's lockout tables (wrong PINs; wrong view passes) are read, and no address of the run is
  counted in either: on the LAN the switch's and every app's, on the laptop 127.0.0.1 and its own address, offline
  127.0.0.1. A control from those addresses shows each table's reader sees them. Row S7.4, last but one on each topology,
  reads that every row before it did so and that neither table counts any address at all.

| Row | On | What it holds |
|---|---|---|
| S0.1 | lan | each app is ready in its own namespace, within 60 s of its start, and Patterns' wire says nothing to a connection until it speaks; between Patterns' start and PlayMap's the lane reads Patterns' link to the rig prove itself, which S0.2 asserts |
| S0.2 | lan | Patterns links to the rig over ws, verified both ways, pinned, floor set: within 5 s of Patterns' ready line its link's record is live at level 1 with both proofs, over TLS pinned by the proof at the certificate the rig serves (read from the rig), floor `{tls, level 1, mutual}`, under the kid its key makes; the rig's `nodes` record holds the link proved by that key and `--state` binds the key to Patterns' id; the bench's trust line finds nothing waiting |
| S1.1 | lan | Patterns hears PlayMap and AGMessage, each from its own address |
| S1.2 | lan | PlayMap hears Patterns and AGMessage, each from its own address where its NODES says one |
| S1.3 | lan | AGMessage hears Patterns from its own address |
| S1.4 | lan | the rig's hello table lists Patterns, PlayMap and AGMessage, each from its own address, live and unmarked, and its context's peers are each live |
| S1.5 | lan | every app hears the rig: kind `main`, its node id, from the rig's own address where the reader says one; Patterns draws the rig it follows no better than its link's record, amber only with that record live and amber, the key taken, and either at level 0 and `legacy` or at level 1, both ways proved and pinned, flagged `scope` alone (the verdict's scope `node`: Stagewatch's own verdict word against its kit, held until the spec decides, WHATS_NEXT), and the rig's own context, read from the rig, neither amber nor red with the headline Patterns draws; AGMessage, whose key reads the rig's context, says that context's own light and headline: amber only by the links the rig accepted at level 0 |
| S1.6 | lan | one id is one peer: read every 500 ms for 20 s, the rig, Patterns and PlayMap (its NODES, its STATE's peers and its context's) each list every show app they hear once; PlayMap reads the rig's Show Bus 1.3 hello as live and unmarked at the rig's one address at every read, and marks an id two senders say in turn (a control: hellos of the driver's own id, sent to PlayMap alone) |
| S2.1 | lan | PlayMap's context reaches the rig: its link paired with the rig's certificate pinned, the rig's row for it proved by its own key, and a change of it there and back within 9.5 s |
| S2.1b | lan | PlayMap reads the rig's verdict on its node link from both ends, its link and the rig's own record (`nodes`): its link taken off until the rig holds none for it, then given the free key, which speaks for no node, at its own machine, it is refused in the rig's own words and the rig's record says that key's link verified none in them; its link live and never paired through a 7 s watch (amber in its context, no proven link in the rig's row or record, which keeps open the one socket PlayMap was refused on: one link at every read and one accepted time, no redial while the rig keeps the refused link open; a link the rig refuses and closes has no row); given its own key again, it is paired again with the rig's certificate still pinned, the rig's record its key's alone |
| S2.1d | lan | PlayMap's link to the rig, taken off and given its own key again at its own machine, is paired within 5 s and stays one connection past its drop bound (§14 `link.drop.ms`, 12 s from the connection's start: since PlayMap's fix-link-first-ping at cf576ffc its first ping waits for the rig's first message, and the rig speaks first; the row does not tell this pin from the one before it): read every 250 ms until 16 s after the rig accepted its socket, the rig's record (`nodes`, with the time it accepted each socket, `connectedAt`) is one link proved by PlayMap's key and accepted at one time, and PlayMap's STATE says it live and paired with the rig's certificate pinned at every read; whether the rig heard nothing of PlayMap's before its own first message is not read (no outside reader sees a TLS socket's first messages in order) |
| S2.1c | lan | PlayMap's context names the peers it follows (§6 P2): `link:patterns` follows `@<Patterns' id>` and `link:stagewatch` follows `@<the rig's id>`, each in its link item's light, the item saying "not proved" |
| S2.1e | lan | PlayMap's context says what the rig's timer feeds (§6 P3): with PlayMap's one output set to `timer:stagewatch`, exactly one row `@<the rig's id>/timer` feeds `output:<that output>`, in its `link:stagewatch` item's light, within 5 s, the rig's own context carrying the item `timer`; no such row before, and none again once the output shows its canvas |
| S2.2 | lan | AGMessage's context reaches the rig: by AGMessage's own health its link is connected, its key accepted, over TLS pinned at the certificate the rig serves, with the key sealed in its settings; the rig's `nodes` line lists its id, a messenger, verified by that key, and the rig never saw the key in clear; and the rig's row for it says its own context's light and headline within 9.5 s; stopped, its settings hold the pin of that certificate at the rig's address; started again with nothing typed, it is back by the same key, from its sealed settings, over TLS pinned at the same certificate, and a context it built after its stop is held by the rig and shown in the rig's own, within 20 s |
| S2.3 | lan | Patterns' context reaches the rig: its link over TLS with its key, the rig's row for it proved by that key, and a change of it there and back within 9.5 s |
| S2.4 | lan | Patterns reads the rig's context: its STATE says the rig's own headline, and a change of it there and back within 9.5 s |
| S2.6 | lan | PlayMap's, Patterns' and the rig's own contexts are each under 64 KiB as carried |
| S2.7 | lan | a node key cannot speak for another node: Patterns', PlayMap's, AGMessage's and the free key each posting for an id that is not theirs, and one posting for a messenger no app is, are each refused 403 with Stagewatch's words, no forged word reaches the rig's context, and every key stays bound as it was |
| S4.5 | lan | PlayMap follows Patterns' clip and blackout, paired by proof |
| S4.1 | lan | a rig's playout link to Patterns' wire, with Patterns' own token: paired by proof as Patterns within 5 s, amber for level 0 over plain TCP; its VT Patterns' clip's own time left within 1.5 s; `playout patterns pause` applied in Patterns' words, its STATE paused and the VT stopped within 5 s |
| S4.2 | lan | a rig's playout link to PlayMap's wire, with PlayMap's own token and a 60 s colour item playing in its playlist `show`: paired by proof as PlayMap within 5 s; its VT the item's own time left within 1.5 s; `playout stage-left pause` applied, PlayMap's STATE paused; `playout stage-left go show #9` refused in PlayMap's own words; in every read of the link from its first after the rig's ready line through the settled pause and the refused GO, no `malformed` flag and a malformed count of 0 |
| S4.3 | lan | one rig with both links, each with its own app's token: both paired within 5 s, the config names each by the kind its peer said, the context's `link:patterns` and `link:stage-left` each in its own record's light, and the VT names Patterns' running clip, then, that paused through its link, PlayMap's running item; the link to PlayMap counts no line it could not read in any read until it pairs and after the play (S4.2's check) |
| S4.4 | lan | on one kernel each link believes its peer's clock within 50 ms of its own, within 10 s, and the context carries one green `clock:<node id>` item per link, none apart |
| S4.6 | lan | the rig's link to Patterns' wire set to TLS (`wss`), with Patterns' own token: verified both ways by LINK with the code inside TLS, pinned by the proof to the certificate Patterns' wire shows, its floor set, listed among Patterns' `decks` rows as a level-1 app link, open (not ended, not `told`), the key Patterns enrolled adopted by kid, and `playout patterns pause` applied |
| S4.7 | lan | S4.6's link dropped alone (`lan.py`'s drop of the rig host's one connection to Patterns' wire): proved both ways again within 5 s with the key Patterns enrolled for it (its kid, never the code), pinned as before and floored; Patterns lists it from the rig's node verified `link` at `follow`, not `told`, and the dropped connection's row ended at the socket's end, grey and never `told` (Patterns said no last word to it); the link says its scope and refuses `playout patterns play`, nothing sent; Patterns' own link to the room's rig untouched |
| S4.9 | lan | a GO PlayMap ran and answered, its answer lost: the rig's link reaches PlayMap's wire through a relay, PlayMap's playlist `show` of three 60 s colour items on its first; the control, a pause and a play through the relay, applied; then `playout stage-left go show`, PlayMap's `OK` to it (the relay keeps it: PlayMap's own word that it took it) never forwarded and the connection ended: the receipt `accepted` with `unconfirmed` first, never `applied`, naming the request that was cut, and the link's record counting one unconfirmed (none before); PlayMap's STATE on the second item by a new accepted GO of the rig's, and its journal the line once, ok; paired again on a new connection within 5 s, the VT naming the second item with its own time left; once the link has asked `WHOAMI` there a second time (every 5 s, the longest of the periods at which it writes by itself), a later pause applied, the relay having carried one GO over every connection, the rig's journal saying it once, `unconfirmed`, never resolved since, and PlayMap's item, last GO and journal row as that GO left them; the relay's count and PlayMap's word the same again once that rig is stopped |
| S9.1 | lan | one card per app on Patterns' Eye (EYE JSON over the paired wire): with Patterns following the room's rig by its key and S4.6's rig linked to Patterns' wire by LINK, exactly one card for each rig's node id (its own card, source `link`) and no deck drawn from the rig host's address; each drawn once as one edge to the desk whose source is `link` and whose `link` is that link's record in its light, the room's the 13.16.3 record STATE carries (level 1, `mutual`, the kid the rig's key makes), the accepted one the 13.16.5 row (`acceptor`, level 1, open — `ended` and `told` false — verified as STATE's `decks` row says); STATE's `bus.apps` holds each id once, `linkLights` counts every link edge once by its light and `apps` every card |
| S9.2 | lan | Patterns reads the rig's 2.24 context, read beside the rig's own `/api/context`: every row with an `@` end is placed — a link item's row to `@<Patterns' id>` on the record edge of the link Patterns holds, which carries the rig's word for it (never a second edge), a row to an app the Eye draws as a claim edge between that card and the rig's (source `told`, `claim` the rig's, in the item's light) — and the rest counted, EYE's `unplaced` equal to the rig's own count of them with no edge cut (`left.edges` 0; at these pins every end has a card, so the count is compared at 0 = 0 and recorded as not exercised); the rig's level-0 `link:ws:` items (PlayMap's and AGMessage's) light no app green: their cards not green, not drawn by a link of Patterns' own, and their `bus.apps` rows not green |
| S9.3 | lan | no app posts its context to Patterns by `CONTEXT POST` at these pins, and Patterns says so, read after every other row but S7.4 and S7.1 (the last of which stops the apps): STATE's `bus.posted` empty and `bus.postRefused` (the minute now open) 0, no `bus.apps` row marked `posted`, no `Remote`/`ContextPost` row in its journal and no refusal summary in its `patterns.log` for the whole run (an ended minute's refusals are summed there by the first read of the posted table after it, and the lane reads Patterns' STATE throughout); the absence, not a post (no app at these pins posts one, and the lane's own wire client stands in for none) |
| S6.1 | lan | the rig killed and restarted: every link lets go, then is gone, then is live again, Patterns following the rig as the node its key is bound to (its record naming the rig's id at level 1, both ways proved, under that key's kid) |
| S6.1b | lan | the rig's cable pulled: every link goes stale, then gone, through silence; put back, every link is live again, Patterns following the rig as its node by its key (S6.1's check), and its link record, settled, still the rig's id at level 1, both ways proved, pinned and under the floor it kept |
| S3.8 | lan | Patterns' speaker message through its Stagewatch link (its Round 101.2): the control on the rig's speaker screen (Patterns' `stage.speakerAck` `sent`, its journal row naming the rig's message id); with the rig's cable pulled before Patterns' link hears the silence, a message whose request reached no connection is `not-sent` within 8 s, 'no connection to Stagewatch <name> could be made', one journal row; with the cable pulled again and Patterns' connections to the rig ended (`lan.py`'s drop) as the next one waits for its connection, `not-sent`, 'the link to Stagewatch <name> dropped before it was sent'; neither reached the rig (its frame still names the control's id and words, and the next message gets a later id) |
| S3.9 | lan | a speaker message the rig took and never answered stays `unconfirmed` in Patterns: the rig's show thread stopped (9 s), the message said at once, the rig's cable pulled 1 s after while its web server holds the request; Patterns' receipt `unconfirmed` within 8 s, 'no answer in 4 s', one journal row; the cable back, the rig runs it when its show thread turns over and its frame says its words |
| S6.2a | lan | a stuck Stagewatch: PlayMap's link stays live and shows no time, for Stagewatch's own reason, and the rig's running time again once the show turns over |
| S3.3 | lan | Patterns' assistant proposes a look to the rig's desk (the bench's `propose look`): pending there at review as the bench's own `APPLY <id>` naming the look, approved by the operator (`desk approve <id>`), Patterns applies it once, opening EDIT SAFE with the air's look unchanged, its chip says applied once, and the rig's desk says done |
| S3.4 | lan | the rig's desk sends Patterns `VIDEO STOP` (`peer patterns`) with a synthetic clip on its air: the clip is held at its top, the rig rates it high by Patterns' table, and the rig's desk says done in Patterns' words (`ran VIDEO STOP: OK`) |
| S2.8 | lan | a wrong proof for Patterns' key from another machine (the switch, LINK under Patterns' id and kid with another key's proof) is refused in the rig's words (class `refused`, retry 60) and keeps the public view; the proof table counts the switch once for that kid and Patterns' address never; Patterns' own link stays live and proved, its record not moved; the control first: the same client with Patterns' own key hears an ok verdict whose server proof verifies, and once it has closed the rig's record holds Patterns' one link at its address with no conflict on its id |
| S5.1 | lan | a window granted from the rig to Patterns (`window new lobby /clock`, `window grant lobby <id>` with the PIN): the rig holds the grant `held` and says once that Patterns took its address; Patterns' STATE `bus.stagewatch.windows` names it by its held form, no address, over TLS, not ready (no web engine off Windows: a finding), shown nowhere; `SCREEN 1 WINDOW lobby` refused not ready with nothing changed, `PVW WINDOW lobby` opens EDIT SAFE and stages it on PGM (in the preview, not on air), `SCREEN 1 TAKE` refused by the ready gate with nothing taken, never said on air; deleting the window ends the grant on both (a ready window shown from the air is S5.1w's, on Windows) |
| S5.4 | lan | the window chain as far as the pins give it: a window the rig grants Patterns (held) is a window item of the rig's context and a thing of the rig's card on Patterns' Eye (source `told`), read beside the rig's context; the rig's rows from it to `@<Patterns' id>` are exactly those §6 P4 gives the grant's state (green shown, amber sent or open, none otherwise), each drawn as one `serves` claim edge to the desk and none drawn where the rig writes none; withdrawn, the thing leaves the Eye within a context's read (held on this bench, P4 gives no row, so rows and edges are compared at zero: what it proves is the thing and its withdrawal; the serves edge, with S5.1w, and Patterns' own screen-to-window edge, its OPEN L107, stay open) |
| S3.5 | lan | an AI agent on the rig's MCP endpoint proposes `PLAYLIST CUE <list> #1` to PlayMap (`run_command` with PlayMap's id as target): a pending proposal only, rated by PlayMap's own table; the operator approves it; PlayMap collects it and runs it once (one ok journal row), its playlist cued, and the desk says done |
| S3.7 | lan | a second MCP proposal to PlayMap rejected with words: the desk says rejected and it is never collected; a third, approved after the rejection (`PLAYLIST LOOP <list> ON`), is collected after it and run, so PlayMap read its queue after the rejection; PlayMap's journal holds no row of the rejected line and S3.5's cue still one, its playlist neither moved nor played, and `/report` holds the Desk row `Rejected <id> (…): … — <words>` (the proposal's own record carries no words: a finding in WHATS_NEXT) |
| S6.2b | lan | a stuck Stagewatch: Patterns' link stays live and amber (its record live, proved and amber; its row no better than amber, red once it reads the rig's red context) and says stuck with no time from it, and its time comes back once the rig's show turns over; the time to no time is recorded beside the plan's stuckMs + 4 s when the rig's verdict carries a `stuckMs`, and beside its `can` (no `stuck`, no number) while it does not (the bound held is the lane's 9.5 s); the rig's own `/api/context` within the same bound keeps §6 P5: its counting items red with the stuck words, the context red and no time in its headline, and GET /api/state marks the frame stuck, the operator's frame, `/api/preflight` and MCP's `get_state`, `get_running_order`, `get_context` and `get_preflight` saying the same in the same moment by the one served-stuck rule (the operator's frame stuck with the stuck verdict, `/api/preflight` stuck, MCP's `get_state` and `get_running_order` the stuck words, `get_context` the stuck form, `get_preflight` stuck), read before the stall's own end (Companion's door is S8.3's, in a stall of its own, read as the module's `network_ready`; `/ws` is not read here); from the rig's turn-over on no read of its context is the one from before the stall, and the live one is back within 2 s; Patterns' Eye, read live before the stall (never a stuck form it still holds from an earlier one), within the same bound: the rig's one card no better than amber (red once it reads the rig's red context) with the stall's words, its one edge the record verbatim (live, show `stuck`, amber as 13.16.1 says), the same counting things as before the stall (their kinds the rig's context's), each `? — no time shown` and red; once the show turns over, within a context's read, the rig's context, the card, the edge and every counting thing in its light and words as before the stall |
| S6.3 | lan | PlayMap killed: the rig's context row for it goes stale, then gone; the doors are not ready, PlayMap's heard row red and first, naming the node key that configures it; restarted, its links to the rig and to Patterns pair again and the doors are ready again |
| S7.1 | lan, laptop, offline | no secret of the register in any log, frame, STATE, context, report or capture the run kept |
| S7.3 | lan | unknown words are refused by Patterns, PlayMap and the rig, and by the rig's desk: a line an app's verbs do not list is refused there with the words and becomes no proposal |
| S7.4 | lan, laptop, offline | no address is ever counted: every row before it read both lockout tables with the run's addresses at 0, and neither table counts any address at all |
| S8.1 | lan | ready for doors with everything up: the rig's verdict (`/api/preflight`) ready with Patterns', PlayMap's and AGMessage's heard and context rows green, no app's own context lighting red (the matrix's `ownItems`, S8.0), and the operator frame's `network` and the Companion module's `network_ready` saying the same |
| S8.2 | lan | not ready, saying why (read inside S6.3): one red row, first, PlayMap's heard, naming its node key and the fix; the frame's `network` and the Companion module's `network_ready` say not ready |
| S8.3 | lan | a stuck show is never ready: the verdict not ready and stuck with one red row within 6.5 s of the rig's stall, the Companion module's `network_ready` unknown, both ready again once the show turns over |
| S2.9 | lan | live revocation, after Patterns restarted in its own home proves its link afresh: the rig's `revoke` of Patterns' key reaches its live link within 5 s (its record held, its refusal `key`, its proof none), the rig's record holds no link of Patterns' proved by a key and `--state` keeps no such key, and no address of the LAN is counted (a revoked key is no guess) |
| S8.4 | lan | a second AGMessage, given no key and so only seen (no key or link configures it), is heard by its hello alone and its own link to the rig is `viewing`; killed: its heard row amber and the doors ready at every read through the gone bound; restarted, `viewing` again and green; none of its requests, which carry no credential, counted as a guess |
| S1c.1 | laptop | on one laptop every app hears every other from the laptop's own addresses, and every link to the rig is live at 127.0.0.1 |
| S1c.2 | laptop | PlayMap follows Patterns at 127.0.0.1, paired by proof |
| S1c.3 | laptop | the rig on the laptop's Show Bus hears every app from the laptop's own addresses and every app hears it; Patterns, PlayMap and AGMessage speak with their own node keys, AGMessage's over TLS pinned at the rig's certificate; for two minutes with every app linked, neither lockout table counts 127.0.0.1 or the laptop's address |
| S1b.1 | offline | with no network, the addresses typed as 127.0.0.1 link every pair: PlayMap follows Patterns, paired by proof; every link to the rig is live, each app's with its own node key from 127.0.0.1, AGMessage's over TLS pinned at the rig's certificate |

The suite's `InteropDocTests` hold this table to the drivers, so a row a driver adds or drops fails the suite until the
table says so: a driver's rows are its top-level `test(…, row({ id: '…', … }))` calls, one per id, and a driver that skips,
marks as to do or singles out a test is refused. They also hold that this section names every variable the lane's scripts
and drivers read, and that `tools/test.sh help` prints its header, which names every lane it runs and every variable a
person sets for the lane (every one the lane reads but `SW_INTEROP_RUN_TOPOLOGY`, which `run.sh` sets).

**What a run leaves** (in `artifacts/interop`, which git ignores, or the folder `SW_INTEROP_OUT` names):
- `builds.json`, and per topology `matrix.json` and `matrix.md`: the machine, each build's commit and the words each app
  said of itself, each row's verdict, its time against its deadline, the lockout counts read after it, its evidence files
  and what it read;
- `<topology>/run`, owner-only: each app's output and error, its home, the wires' lines and the driver's captures of the
  rig's doors;
- `python3 -I tools/interop/summary.py` prints what was built and each topology's rows; `tools/interop/publish.py` copies
  what may leave the machine (CI's artifact): `builds.json`, the matrices and, only for a topology whose sweep passed in
  that run, its logs, its captures and the apps' journals and logs.

**Its verdict.** The lane passes when every row of every topology passes, and fails when one fails. First
`tools/interop/selfcheck.py` checks the lane's own scripts (`pins.py`, `build.sh` at pins and at heads, `summary.py`,
`publish.py`) on fixtures of their own, with no network, and `tools/interop/selfcheck-cutter.cjs` the relay with which the
driver loses an answer (`tests/interop/lib/cutter.cjs`: every byte before the awaited answer passes, not one of the answer
nor anything after it on that connection, and every byte on the next) on loopback sockets of its own; the lane does not run
when one fails. Where a sibling's
repository is absent, a pin cannot be fetched, no Node for AGMessage is found or fetched, or the kernel gives this user no
user, network and PID namespaces, bridge or veth, the lane is "not run", said with why, and never counted as passed;
`SW_INTEROP_REQUIRED=1`, as CI sets it, makes that a failure. The lane changes no setting of the machine's to run: where
unprivileged user namespaces are confined (Ubuntu 24.04's AppArmor), it is "not run" until that machine's owner allows them.

**In CI.** The `interop` job of `.github/workflows/ci.yml` runs the lane at the pins with `SW_INTEROP_REQUIRED=1` on this
repository's pushes to main, its pull requests, its tags and its runs by hand, and a release waits for it.
`.github/workflows/interop-heads.yml` runs it nightly at the siblings' heads and gates nothing. Both read the siblings with
the repository secret `SIBLINGS_READ_TOKEN` where it exists, else with the job's own read-only token (public repositories only), and on their throwaway runner alone load `bridge` and `veth` and lift Ubuntu's
AppArmor confinement of unprivileged user namespaces. A fork's pull request gets no secret, and the Linux job says "interop:
not run". `docs/WHATS_NEXT.md` has the job's details and the maintainer's actions.

**What it proves.** That the four apps, at the pinned commits, built from their own sources and run as they run:
- find each other on the Show Bus by real hellos on UDP 9928, each from its own address, one peer per id, PlayMap's reader
  marking an id two senders say;
- link with real keys, tokens and proofs: PlayMap paired with Patterns by proof, Patterns' link to the rig over TLS with its
  key, PlayMap's with the rig's certificate pinned, paired by the rig's verdict for its own key and never by a live link
  alone (a key that speaks for no node refused in the rig's words), and AGMessage's over TLS pinned at the rig's certificate,
  its key accepted and never seen in clear;
- carry PlayMap's, Patterns' and AGMessage's contexts to the rig and the rig's to Patterns, within Show Bus §14's bounds, and refuse
  unknown words and a key speaking for another node;
- let every link to the rig go when the rig is killed or its cable pulled, and come back; PlayMap and Patterns show no time
  while the rig's show thread is stuck, and the rig's time again after;
- drive the real Patterns desk and PlayMap node through Stagewatch's own playout links (the rig's, the app's
  `PlayoutLink`), each paired by proof with its own app's token: the VT read from Patterns' clip and PlayMap's playlist
  item, a pause applied in each peer's words, a GO PlayMap refuses refused in its words, a GO whose answer is lost said
  unconfirmed, run once and not sent again as the link comes back nor through one round of what it writes by itself (5 s),
  and each link's clock believed within 50 ms on one kernel;
- carry a line across the rig's desk both ways: Patterns' assistant's proposal approved at the rig and applied at Patterns
  in EDIT SAFE, and the rig's own line run at Patterns, each with the desk saying done in Patterns' words; a line an app does
  not list is refused at the desk;
- give the room one verdict on every door (the route, the operator frame, the Companion door read by the module's rule):
  ready with everything up, not ready naming the configured node that went and its key, never ready while the show is
  stuck, and still ready when a node only seen goes away;
- lock no address of the run out of Stagewatch, and leave no secret of the run's register in any log, frame, STATE,
  context, report or capture the run keeps (a secret an app makes for itself, such as its own certificate's key or
  AGMessage's `data/secret.key`, is not in the register and is not looked for);
- on separate hosts on one switch; for hearing each other, PlayMap following Patterns, the rig on the Show Bus with keys,
  the lockout over two minutes and the sweep, on one show laptop; for every pair linked at 127.0.0.1, the lockout and the
  sweep, on that laptop with no network; each run from a clean start, with each fact's measured time.

**What it does not prove.**
- **Two machines and a real network.** One kernel is not two machines: a firewall's prompts, a machine with two networks,
  Wi-Fi lost and found, and Windows' own UDP stack are walks on the rig (Patterns' QUALIFICATION §26 and §27, its OPEN rows
  L47, L50 and L56; LB-1 above for one machine with no network).
- **Windows.** The WPF desk (its Show network line, its mirror, its right-click menus: the UI smoke and the PC's walk),
  WebView2 (the design's S5.1w, Patterns showing a granted page: a Windows job or the walk), DPAPI (the rig's certificate
  password is unsealed off Windows) and PlayMap's Direct3D 12 never run on the lane.
- **The desk itself.** The rig is Stagewatch's servers around a simulated show, not the WPF app: the app's playout link
  (`PlayoutLink`) runs in the lane only as the VT rows' rig of their own runs it, plain TCP at level 0 (amber), never over
  PlayMap's TLS carrier and with no cue; the rest is held by the suite against scripted desks and the scripted peer. The rows
  decide on the rig's desk over HTTP with the operator's PIN: its Companion door refuses `peer` and `desk` from another
  machine, and the Companion module itself does not run here; its `network_ready` is read off the rig's Companion door by the
  module's own rule (a frame's `network`; a STUCK pong or a frame marked stuck throws the frame away, no frame is kept while
  stuck, and the first pong without STUCK asks for the newest, so yes or no after a stall is read from a frame sent after it). S6.3's doors are configured by PlayMap's node key, not by a playout link to it: the VT rows run a
  rig of their own, so the room's rig runs no playout link.
- **AGMessage's words with the desk.** Its context reaches the rig (S2.2) and the doors hold it (S8.1); AGMessage reading the
  rig's context as its own row (S2.5), its proposals and sends, and an approved line it refuses are in no row yet. Its link
  runs no LINK, so it stands at level 0, amber on the rig, and the certificate's pin is taken on first use: no one compares it.
- **A key refused for an app that has none.** Any node key posting for a heard app that holds no key lights that app's key row
  red for 30 s, and the doors close with it. The suite holds the red row; every app S2.7 forges for on the lane has a key of its own,
  beside which the refusal is amber, so no row here reads it. Whether it should be red is open (`docs/WHATS_NEXT.md`).
- **Pictures, media and timing.** Patterns' clips are synthetic and PlayMap draws nothing: no decoder, renderer or output
  runs, and the deadlines are the contract's bounds with slack, not a show machine's latency.
- **Browsers and AI.** No browser runs on the lane yet (windows, pages and grants come with the rows that need one, and
  Xvfb, Mesa and Playwright with them), and no model runs: nothing of the assistant or the copilot is in a row.
- **Certificates over time.** A certificate replaced, or a tablet that trusts one, is in no row.
- **Each app's own promises.** That neither Patterns nor PlayMap sends its key in clear off its own machine is held by its
  own tests (Patterns' Round 89.5, PlayMap's PM-2), not read by the lane. AGMessage's is read, as the rig marks a key it saw in
  clear (S2.2), for a link typed `https://`: typed `http://` with a key, it dials plain until the rig's hello says TLS. The rig
  marks only a key from another machine, so this is read on the LAN; on one host (S1c.3, S1b.1) no row says it.
- **The rows that wait.** The rest of AGMessage's rows, the rows that need a sibling's later work, the offline laptop, and the
  design's desk, windows and doors rows are not in the lane until they pass, nor is a playout cue against the real apps; `docs/WHATS_NEXT.md` names each with what
  it waits on.

## Single-file publish

```pwsh
dotnet publish src/Timer.App -c Release -r win-x64 -p:PublishSingleFile=true --self-contained false -o publish/
```

Self-contained also works (`--self-contained true`); larger but no .NET runtime install needed on target.

## Sign

`tools
elease.ps1` signs the exe and the installer (SHA-256, RFC 3161 timestamp, then verifies) when
`STAGEWATCH_SIGN_THUMBPRINT` holds the thumbprint of a code-signing certificate in your certificate store
(an EV or OV certificate from a CA; for cloud HSM certificates, install the vendor's signing tool so the
certificate appears in the store). Without it, the build is unsigned and says so.

```pwsh
$env:STAGEWATCH_SIGN_THUMBPRINT = '0123456789ABCDEF0123456789ABCDEF01234567'
powershell -ExecutionPolicy Bypass -File tools
elease.ps1 -Bump patch
```

Needs `signtool.exe` from the Windows 10/11 SDK.

## Installer

The installer asks "only for me" (no admin rights, installs under the user profile) or "all users"
(admin, Program Files). It registers the `.stagewatch` show-file type for that scope. Silent per-user install:
`Stagewatch-Setup.exe /VERYSILENT /CURRENTUSER`.

Open `installer/Stagewatch.iss` in Inno Setup. Adjust the version, the source paths, and the VSTO add-in flag. Build → produces `installer\Output\Stagewatch-Setup.exe`.

## Reproducible builds

`Deterministic=true` is set in every csproj; combined with single-file publish on a fixed .NET 10 SDK version this gives a byte-identical output for a given commit. Useful when validating that a release binary corresponds to a specific source tag.

## Smoke test checklist

After a build:

- Launch the exe, verify the trial counter shows "Trial — 14 day(s) left" the first time, then loads instantly.
- Click START — timer counts down. Try -1m, +1m nudges while running.
- Press 1, 2, 3 — presets load.
- Hit "Open output" — appears on the configured monitor in full screen.
- "Cycle mode" → keyed full screen → blue background.
- "Cycle key" → green/magenta/black.
- Send a message "TEST", set Critical + Fast flash — output flashes.
- `telnet 127.0.0.1 9923` — connect, send `START\n`, see `TICK` events.
- Open PowerPoint, start a slideshow — overlay appears lower-left, ticks live.
