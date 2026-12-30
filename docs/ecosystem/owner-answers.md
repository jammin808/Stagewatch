# Owner answers (given 2026-10-25 by the maintainer, the owner of all four repos)

Every owner question in master-plan.md is answered with the plan's RECOMMENDED answer. In particular:

- X-branches: each repo's work commits to the working branch (Stagewatch, Patterns, Mapper). AGMessage's AG-1 is
  handed to the session that owns AGMessage's 0.5.0 branch (a note was given to the user); later AGMessage
  units land after 0.5.0 on a branch named then.
- P-numbers: Patterns rounds 89-99, PLAN §107-§117, as numbered in master-plan.md.
- P-ADR016: scope A (STATE, EYE, CONTEXT and SUBSCRIBE pair first; NAV, MENU, CUE LIST, ARCADE and ASSISTANT stay open and named).
- P-twin-secrets: yes, in Round 89 (SendSecrets off by default, refused on a plain twin link to another machine, words on both desks, a §22 walk row).
- P-OSC12h: yes (the 12-hour OSC carry-over ends; OSC ALLOW and loopback only on a paired desk; an ADR).
- P-legacy: keep labelled amber fallbacks for OTHER apps' older versions only, each in OPEN, removed at 1.4's default flip.
- P-scopes: follow / post / drive / operate as recommended (no OUTPUTS, TAKE/CUT, SCREEN or settings below operate).
- S-217: release 2.17 first if the maintainer runs release.ps1 before 2.18; otherwise 2.18 carries 2.17's section.
- S-releases: one release per train for 2.18 and 2.19; from 2.20 two adjacent trains may merge.
- S-sections: §13 PeerLink, §14 numbers.
- S-D0: yes — a window grant's page address rides exactly two carriers: a browser's address bar and the one verified
  PeerLink (or key-verified node link) to the grant's own app.
- S-exemptions: keep ?pin= in browser addresses and Companion TCP 9923's door as named §8 exemptions in 1.3; schedule
  9923's authentication with 1.4's default flip.
- S-interop-gate: yes (release waits for the interop job at the siblings' pins; the nightly heads run reports drift only).
- S-interop-ci: yes (a read-only SIBLINGS_READ_TOKEN, contents:read on the three repos; relax the userns AppArmor
  restriction on the ephemeral runner; forks skip with words). The maintainer creates the token.
- S-shared-keys: refuse the second app with words, a one-press "Make a key for <app>" on its Show network row, and the
  upgrade note in 2.18.
- S-brief: the maintainer writes the two CLAUDE.md lines when SW19.11L lands (or accepts them drafted for review).
- X-declines: all six declined for now (G46, G49 'Link all', G19's proposal picker, G33's WEB OPEN/TYPE, G34's
  assistant-proposable link, G21's crew-key ACK policy), recorded in the papers named in the plan.
- M-PMX: yes — PM-1 to PM-8 land now as named round-2 fix batches with CARRYOVER entries, spine lines through §5.7,
  merged between wave merges; WIRE, README and ROADMAP stay the integrator's through papers notes.
- M-content-before-W3: yes, before W3 starts; otherwise at the integration pass.
- M-wp4-peerlink: yes, first after the integration pass.
- M-trusted-addresses: yes (legacy Lines devices only, amber "trusted by address — not a proof").
- M-eye-spine: yes.
- M-decision7: yes, after W4, with CollectApproved=false.
- M-decision17: yes, after Round 96.
- M-G36: defer until someone asks; keep the design.
- M-windows-package: yes, beside or after wp4-peerlink.
- A-branch / A-hold-050 / A-direct-path: AG-1 goes to the 0.5.0 session (hold the tag until it lands); the direct path
  is lost until scoped keys exist.
- A-display-names: publish the admin-set name (60 characters at most) with a per-display "keep private" switch.
- A-versions: 0.5.1 and 0.6.0 as recommended.
- M-PMX extension (2026-10-25): the leave for fix-showbus-keys (PM-2) is extended to src/PlayMap.Net/Wire/WireServer.cs and
  src/PlayMap.Net/Http/HttpHost.cs (one nullable option each). fix-media-page-import's (PM-3) ask for the new
  src/PlayMap.Core/Media/PrivateAddress.cs is extended too (same day).

- M-PMX extension (2026-10-26): the leave for fix-showbus-node-link (PM-5) is extended to src/PlayMap.Engine/Host/NetworkHost.cs
  (the change already made) and to src/PlayMap.App/ViewModels/MainViewModel.cs's LinkLight arm only (held draws red; a live link
  that is not paired draws amber, as preflight and the context do).

- M-PMX extension (2026-10-26, later): the leave for fix-showbus-1.3 (PM-4) is extended to src/PlayMap.Core/Bus/ShowBus.cs,
  src/PlayMap.Net/Bus/PeerTable.cs and src/PlayMap.Engine/Host/NetworkHost.cs (Peers()'s conflict arm and OnPeer's Changed).
- S-brief (2026-10-26): the maintainer accepts all four drafted Stagewatch CLAUDE.md lines, with 2-D0 (scratchpad/brief-lines-draft.md).

- M-PMX (2026-10-27): a new round-2 fix batch, fix-proposal-sink-deadline, is allowed with the leave
  src/PlayMap.Engine/Assistant/StagewatchProposalSink.cs and tests/PlayMap.Engine.Tests/StagewatchSinkTests.cs: the sink's 10 s
  real-time HttpClient limit becomes a deadline on an injectable clock (a running node behaves as today), and a late or missing
  answer is said as "no answer within 10 s; the desk may hold it", never "did not take".

- M-PMX extension (2026-10-27): the leave for fix-stagewatch-timer-air (PM-7) is extended to src/PlayMap.Engine/Host/NetworkHost.cs
  (the timer JSON by its writer; the held blackout's hold and words), tests/PlayMap.Render.Tests/PlayMap.Render.Tests.csproj (the
  item group compiling TimerView.cs and SourceLeases.cs) and the new tests/PlayMap.Engine.Tests/Host/StagewatchTimerAirTests.cs.

- M-PMX (2026-10-27): a new round-2 fix batch, fix-desk-unconfirmed, is allowed: the reply carries its outcome
  (src/PlayMap.Core/Wire/Endpoints.cs, WireReply) and the desk draws an unconfirmed command amber with "it may have run — look at
  its state", never a refusal (EngineLinkClient and its readers, DeskSession's toast, the GO guard's Replied), with their tests and a
  CARRYOVER entry; the desk's 30 s reply wait stays. Desk files are the wave's desk package's: the leave covers the lines this needs.

- M-PMX extension (2026-11-11): the leave for fix-context-peer-rows (PM-11) is extended to src/PlayMap.Engine/Seams.cs (LinkView
  gains the init-only PeerId, through the spine lane) and src/PlayMap.Engine/Host/NetworkHost.cs (HeardId, the one rule that says
  which hello a link's far end is, and its two call sites).

- M-PMX (2026-11-14): the early STATE counted malformed (the finding in Stagewatch's docs/WHATS_NEXT.md, "PlayMap's early STATE
  counted malformed") is PlayMap's to change: "PlayMap changes: hold the STATE until the proof." A new round-2 fix batch,
  fix-wire-state-after-proof, is allowed with the leave src/PlayMap.Net/Wire/WireSession.cs (an unpaired TCP line connection's
  greeting STATE waits for "OK paired", as the web port's line channel already does; a connection paired at connect hears it
  after HELLO as today), the tests of the wire that hold it (tests/PlayMap.Net.Tests), the papers that word a connection's life
  (docs/WIRE.md and the documents that quote it) and a CARRYOVER entry. Stagewatch's core and SHOWBUS §13.14 stay as written.

- M-PMX (2026-11-14, second answer): fix-wire-state-after-proof (Mapper cb9be004) holds the greeting on a connection that pairs by
  proof; a connection PlayMap already trusts at HELLO (loopback when the settings trust it, a listed address, a node with no token)
  still hears it right after HELLO's OK, so a dialler still in its handshake there (Stagewatch's PlayoutLink on one laptop) may
  still count it. Asked "should PlayMap hold the greeting there too?" the owner answered "Yes". A new round-2 fix batch,
  fix-wire-greeting-after-handshake, is allowed with the same leave as fix-wire-state-after-proof (src/PlayMap.Net/Wire/
  WireSession.cs, the wire's tests under tests/PlayMap.Net.Tests, the papers that word a connection's life, a CARRYOVER entry),
  and every reader of the paired-at-HELLO order still hears its STATE. Asked whether the three comments that describe the old
  order may be reworded (src/PlayMap.Net/Wire/WireServer.cs's class comment, src/PlayMap.Net/Links/EngineLinkClient.cs's class
  comment, integrations/companion-module-playmap/src/link/session.ts's hello comment), the owner answered "Yes": comment lines
  only, in the same batch.

- M-PMX (2026-11-14, third answer): CI's run 473 on Mapper cb9be004 was red on the Windows job at one Core test no batch
  touched, GpuDeviceLockTests.ASharerWaitsForTheHolderAndABoundedTakeGivesUpWithinItsBound (its second taker, started on the
  thread pool, did not begin to wait within the test's ten seconds; green unchanged on run 474). Asked whether the test may be
  mended so that taker runs on its own thread, the owner answered "Yes". A new round-2 fix batch, fix-devicelock-test-thread, is
  allowed with the leave tests/PlayMap.Core.Tests/Media/GpuDeviceLockTests.cs and a CARRYOVER entry: test-only, no product line.

- M-PMX (2026-11-15): fix-devicelock-test-thread (Mapper f6181596) found the same dependency in four tests of
  tests/PlayMap.Core.Tests/Wire/ShownLineTests.cs (each waits 30 s on work it starts on the thread pool). Asked whether they may
  be mended the same way, the owner answered "Yes, mend the four ShownLineTests". A new round-2 fix batch,
  fix-shownline-test-threads, is allowed with the leave tests/PlayMap.Core.Tests/Wire/ShownLineTests.cs and a CARRYOVER entry:
  test-only, no product line.

- M-PMX (2026-11-15, second answer): fix-shownline-test-threads (Mapper 46129380) swept the other suites and found ten tests in
  nine files of the Engine, Media and Net suites with the same dependency (its CARRYOVER entry's Open list names each). Asked
  whether they may be mended too, as one batch with a small shared helper in tests/Shared, the owner answered "mend those ten
  too". A new round-2 fix batch, fix-pool-bound-tests, is allowed with the leave: one new helper file under tests/Shared, the
  nine test files that entry names (tests/PlayMap.Engine.Tests: Fleet/MachineSamplerTests.cs, Optimise/OptimiseWorkerEndTests.cs,
  Rendering/FactsSignalTests.cs, Rendering/EngineSourcesTests.cs, Phone/FolderCameraTests.cs, Control/DmxPersonalityTests.cs;
  tests/PlayMap.Media.Tests/Video/NativeBuildTests.cs; tests/PlayMap.Net.Tests: Phone/ToolProbeTests.cs,
  Companion/LineWebSocketTests.cs), a test project's csproj only where the shared file must be named to compile, and a CARRYOVER
  entry: test-only, no product line.

- Three calls after PlayMap's batches (2026-11-17): put to the owner as three questions with a recommendation each; the
  owner chose the recommended answer to each. What that allows, and no more:
  1. The approval desk sink's refusal words ("Mend it"): a new round-2 fix batch, fix-sink-refusal-words, a product line.
     An offer's refusal is kept apart from the pull's own problem: a pull that asked the desk nothing changes neither, and
     a pull the desk answers does NOT clear an offer's refusal (it clears when the desk takes an offer); `Problem` is the
     pull's if any, else the offer's; both written under the sink's gate. The design is fix-small-test-items' CARRYOVER
     entry. The leave: src/PlayMap.Engine/Assistant/StagewatchProposalSink.cs, its tests
     (tests/PlayMap.Engine.Tests/StagewatchSinkTests.cs: the 403 case kept as it is and now deterministic, and the new
     cases the design names), any paper that says when `Problem` clears, and a CARRYOVER entry.
  2. The manual Folder camera's refusal ("Keep as landed"): it stands in the scan's status for the whole re-wait, in place
     of the cue's "…, then SCAN NEXT", as fix-scan-cue-words (158d0b32) landed it. Nothing to do.
  3. Extra CI runs ("Up to three runs"): the orchestrator may dispatch the normal build on Mapper's working branch up to
     three times, stopping at the first run whose Windows Engine host stalls, to read a stall with the new measurements.
     No more than three without asking again; a push's own run is not one of the three.

- PlayMap's Windows job and what it showed (2026-11-16, second answer): five items were put to the owner with a
  recommendation each (all yes); the owner answered "Carry on with your recommendations". What that allows, and no more:
  1. fix-ci-windows-bounds (items 4 and 5): in `.github/workflows/build.yml`, a 60-minute limit on the windows job; in its
     test step a deadline per project that, when it runs out, prints the process tree, stops that tree and goes on to the
     next project; a proof, run on demand, of whether the hang guard's dump setting (`VSTEST_DUMP_FORCENETDUMP=1`) ends a
     stuck test host on Windows, or the setting's removal if the proof says it does not; and the measurement: a test-only
     probe in each test host (a file under tests/Shared, on only where the CI job turns it on) recording thread wake
     overshoot, pool dispatch latency and pool counts to a file both the Windows and the Linux job upload. The leave: the
     workflow file, a script or probe project under tools/ where the workflow needs one, tests/Shared, a test project's
     csproj only where a shared file must be named to compile, the papers that describe the job, and a CARRYOVER entry.
  2. fix-foldercamera-cue-words (item 1): the simulated person in `FolderCameraTests` waits for its own cue's words; a
     refusal ends the wait at once with its own message. The leave: tests/PlayMap.Engine.Tests/Phone/FolderCameraTests.cs,
     Phone/PhoneScanKit.cs, another test of the same shape only where the code shows it (DmxPersonalityTests' console
     start is to be read), and a CARRYOVER entry that also corrects fix-pool-bound-tests' line about this test. Test-only.
  3. fix-small-test-items (item 2): `StagewatchIdentifyTests`' fake Stagewatch speaks first (a beat), and
     `OptimiseWorkerEndTests`' hold is seen on a thread of its own; `StagewatchSinkTests`' 403 case is READ first, and is
     mended in this batch only if its defect is the test's and the mend is test-only: a product defect is written down
     with its path and design and put to the owner. The leave: tests/PlayMap.Engine.Tests/Host/StagewatchIdentifyTests.cs,
     Optimise/OptimiseWorkerEndTests.cs, the StagewatchSinkTests file, tests/Shared, and a CARRYOVER entry.
  4. fix-scan-cue-words (item 3), a product line: the scan's status never names a wait that has ended (between the last
     locate frame and the first pattern it still said the previous cue's "then SCAN NEXT"). The leave:
     src/PlayMap.Engine/Scanning/CuedCapture.cs (FolderCamera.cs or ScanRunner.cs only where the words are made), their
     tests, every reader's fixture that the words move, the papers that quote them, and a CARRYOVER entry.
  The owner did not object to the two CI actions taken on run 479 (a cancel and one re-run); a stuck run is cancelled and
  re-run once, bounded, and said.

- The six open calls (2026-11-16): put to the owner with a recommendation each, the owner answered "Yes to all". What that
  allows, and no more:
  1. M-PMX, PlayMap's first ping: the link sends no ping before its first message is read (CI run 476 on Mapper 46129380;
     `StagewatchLinkTests.AKeylessLinkAskedForTheViewingCodeIsRefusedInThoseWordsAndHeld`). A new round-2 fix batch,
     fix-link-first-ping, is allowed with the leave src/PlayMap.Net/Links/StagewatchLink.cs, tests/PlayMap.Net.Tests/
     StagewatchLinkTests.cs with the fakes it uses, a paper only where it words the beat's order, and a CARRYOVER entry: a
     product line, low severity, with a test that fails without it on every platform.
  2. M-PMX, the remaining test-only cases in one batch: `BackupMirrorLinkTests`' holds (CI run 477 on Mapper 2ae7ac7b),
     `HelloTests.AHelloIsCountedHeardOnlyOnceThePeerTableHasTakenItIn` (the same shape) and `VerbRowTests`' one test
     fix-pool-bound-tests' Open list names. A new round-2 fix batch, fix-hold-tests, is allowed with the leave
     tests/PlayMap.Engine.Tests/Fleet/BackupMirrorLinkTests.cs, tests/PlayMap.Net.Tests/HelloTests.cs,
     tests/PlayMap.Engine.Tests/VerbRowTests.cs, tests/Shared (the existing helper or one small file beside it) and a CARRYOVER
     entry: test-only, no product line.
  3. Patterns' SDK band: the pin moves from 10.0.115 (the 10.0.1xx band) to 10.0.404 (the 10.0.4xx band, the one a current
     Visual Studio carries), `rollForward` `latestPatch` as before. It lands as a unit of its own in Patterns; what the newer
     band's analysis reports is mended, never silenced. This bench installs the 10.0.404 SDK beside its own at the start of a
     session (docs/ecosystem/README.md says how).
  4. The contract's word for an operator's CLOSE on a line wire (Patterns OPEN L115): yes, as part of Show Bus 1.4 (a
     `disconnect` class on the line carrier, held `peerlink.hold.disconnect.ms`); 1.4 is not opened for this alone, and 1.3
     stays final until then.
  5. SW24.1's amber: confirmed. An accepted link at level 0 is amber by 13.16.5, so Stagewatch's own context is amber while
     PlayMap or AGMessage is linked at level 0; the headline stays the show's own. The owner may look at it on a real show.
  6. The preflight's stuck words (decision 16) stay as they are, also while the show thread is resuming.

- Patterns' SDK (2026-11-14): asked whether Patterns pins its .NET SDK (OPEN L114: CI's runner image built with a newer SDK whose
  analysis failed the build on every unit of Round 97), with patch updates only, at the cost that the maintainer's PC must have
  that SDK's feature band installed, the owner answered "Yes". It lands as a unit Round 98 inserts (a global.json with
  rollForward latestPatch, and CI installing the SDK it names).

- Models (2026-11-14): the light stages (a round's opening, the papers' check-and-commit) stay on the cheaper model; the work
  stages stay as set on 2026-11-12.

- The pause of 2026-11-12 is lifted (2026-11-14): "Continue development."

- PlayMap's Windows stall, after run 490's three legs (2026-11-18; asked with the legs' readings: output on = about four
  processors and a test of 2 min 36 s, output off = near zero and 9 s). Four answers, each the recommended one:
  1. NodeHostTests' child: "Mend it". Test-only: the test starts its child with the default project's one output not
     enabled, asserts from STATE that none is enabled and, on Windows, that the child reads High; the test host's own
     class is recorded each run; the papers say what CI stops seeing (a saturating 1080p draw under HIGH; the dispatched
     `nodehostab` job keeps measuring it). No second real-child test with a small output was asked for.
  2. `PreflightMachineTests`' leak of HIGH into the shared Engine test host: "Fix it after the mend". Test-only, and
     strictly after the NodeHost mend has landed and run green; watched over the next Windows runs.
  3. `tests/PlayMap.Devices.Tests/Simulators/FakeTcpServer.cs`' accept race (run 489's one red test): "Mend it".
     Test-only, with a test that fails without the mend; it rides in the NodeHost mend's batch.
  4. The product questions (a node's default priority class; whether a headless node draws outputs nobody sees; whether
     a render loop that overruns yields): "No change; measure first". Nothing in the product changes; a dispatched CI
     measurement of the hazard on its own subject is built (what a saturating HIGH process costs a normal-priority
     process doing real work, at HIGH and at NORMAL); the owner reads it, then decides.

- After PlayMap's runs 491 to 494 and the priority measurement's check (2026-11-21): the owner answered "Continue with your
  recommendations", read as approval of each recommendation in the report of 2026-11-18, all on PlayMap and none touching
  its product:
  1. libvmx's compiler on CI: prefer Visual Studio's own clang (the one its standard library is built for), print its
     version, and fail with words if the component is absent; no fallback to the runner's LLVM on the PATH.
  2. The priority probe: its reader rebuilds every frame slot (no stall that straddles the window's start is dropped),
     reports the burning lead before each window, marks pool waits still pending at the window's end as lower bounds,
     stamps each process's processor time at the window's bounds and records the runner's scheduler settings; its README
     and CARRYOVER text say what the data supports; the probe and its reader are built and checked on every push. One
     more dispatch of `prioritycost` follows once the reader is fixed, with the legs repeated and in another order (the
     orchestrator's recommendation, made in this answer's reading: one run per leg is n=1).
  3. The test-only items found on the way: the six other test fakes with the same accept race; `PlatformCallsTests`
     putting its test host back as found; `PreflightMachineTests` in a serial collection (the run order it changes no
     longer decides the host's class); and the race in `HostNetworkTests`' fake desk if a deterministic reading confirms it.
  Not in it: the product's default priority class and the other product calls stay as they are (2026-11-18, answer 4).

- After run 498 (the second priority measurement) and its check (2026-11-21, the day's second answer): "Continue with your
  recommendations", read as approval of the three recommendations in that report:
  1. The node's default priority class stays HIGH until a third measurement reports what HIGH buys the node beside what it
     costs the rest of the machine; then the owner decides with both halves. No product change to the class, the pools, the
     supervisor's or the desk's class.
  2. The race in PlayMap's link to Patterns is mended (a product change, a leave of its own: fix-patterns-link-answer-order):
     the link no longer takes its asked STATUS answer after a newer pushed STATE; the mend is in
     `src/PlayMap.Net/Links/PatternsLink.cs`, fenced by a test that fails without it on every platform; the Net suite's fake
     desk says its lines in one lane, as the Engine suite's already does.
  3. A third `prioritycost` dispatch (tools and CI only, a leave of its own: fix-priority-probe-third): a warm-up before the
     first leg and the "HIGH, all but one" leg early and late; the build's servers stopped before the legs and the sampler
     listing every process with its base priority; a deadline loop on the busy side, at HIGH and at NORMAL beside a competing
     Normal load (what HIGH buys); a leg keeping a whole core free; the labels say logical processors where they count them.
     It is dispatched once the batch is green on its push.

- After PlayMap's run 499 (2026-11-21; red on the Windows job at `NodeLogTests.EveryFileTheLogStartsBeginsWithTheBuild`, "line 3
  was not moved aside: the log has dropped 1", the second time after run 480): "go with your recommendation". A product change
  with a leave of its own (fix-nodelog-roll): NodeLog's roll on Windows replaces with POSIX semantics as `DurableFile` does, a
  failed roll is tried again without waiting for the next line, and it is counted on its own, never as a dropped line; the
  Windows test designed in PlayMap's CARRYOVER is added; the three replaces of the same shape (`SupervisorLog.cs`,
  `MediaTransfer.cs`, `PhoneKeys.cs`) are mended alongside.

- After run 502 (the third priority measurement) and its check (2026-11-22): "Continue with your recommendations", read as
  approval of the three recommendations in that report:
  1. The node's default class stays HIGH; the real node's demand is measured next (tools and CI only, a leave of its own:
     fix-priority-probe-node): the engine itself playing a HAP clip with its Compute and decode pools busy, at HIGH and at
     NORMAL, recording its processor use and what a Normal process beside it loses; the sampler made one the busy process
     cannot starve, and the reader refusing a sample whose processes sum past the machine and joining by pid. A cap on the
     pools so a whole core stays free is a later product change, the owner's once those figures are in.
  2. A read-only check of the supervisor: whether a supervisor that is itself held could stop a healthy engine (HEALTH
     silent 10 s, frozen after 3 s). Nothing is changed by it.
  3. `PhoneKeys.Load`'s outer catch takes UnauthorizedAccessException (a product change, a leave of its own:
     fix-phonekeys-load-access), with a test.

- After the read-only check of PlayMap's supervisor (2026-11-22: no risk today, the freeze rule is inactive while HEALTH carries no
  shown frames or GPU phase; once wp3-stability's heartbeat fills them, a supervisor held about 10 s, or an engine starving its own
  HEALTH answer, can be stopped as frozen): "Continue with your recommendations, and keep the thorough alternative heartbeat with
  no request and reply at all in the plans if it is better." Read as:
  1. wp3-stability's heartbeat (HEALTH's ShownFrames and the gpu phase kept running; round 3 PLAN wp3-stability item 3) lands only
     after the mends below; the plan says so.
  2. The supervisor sees its own lateness (fix-supervisor-held): each step records how late it ran and how long its ask took, and a
     lost ask from a late step is counted as the supervisor held, not as the engine silent; tested on the supervisor's manual clock
     (the check's test design); the words that promise a stop never comes while frames move corrected (INSTALL.md, the installer
     design, SupervisorCore's and SupervisorTests' summaries, the stop message).
  3. The engine answers HEALTH from a snapshot on a thread of its own above its pools (fix-engine-health-thread), so a saturated
     engine still answers.
  4. The heartbeat with no round trip (the engine writes its shown-frame count where the supervisor reads it with no deadline: the
     installer design's second path) stays in the plans as the better design at the root, to be built later; the papers name it
     so.

- After fix-priority-probe-node (2026-11-22; the node decodes only what an enabled output draws, so its legs enable one 64 x 36
  output per clip and on a runner with no GPU mostly measure Mesa's llvmpipe inside the node): "Continue with your
  recommendations". Read as:
  1. The node legs are dispatched as built (prioritycost on the head that carries them, once its push is green); their thread
     groups split the node's own decode from Mesa's draw; no decode-only mode is built into the product for the measurement.
     The figure for a show machine is a lab line (the real node at HIGH and NORMAL on the show laptop, with its GPU), named in
     PlayMap's ROADMAP lab list.
  2. The engine's start-up fault on a node home whose settings lack the link fields (`NetworkHost.cs` 290, a
     NullReferenceException on `s.PatternsHost.Length`) is mended (a product change, a leave of its own:
     fix-node-settings-missing-fields): a missing field reads as its default, the node says so once in its log, a test fences
     it.

- On the handed-in "Patterns ecosystem engineering and implementation plan", revision 1.0 (2026-12-22), after its review against the
  trees: "Write merged plan". Read as: write it into this folder (`merged-plan.md`) and link it from the guide. It starts no unit and
  answers none of the open decisions (its §3: the heartbeat in place of fix-engine-health-thread, the class on a software renderer,
  the probe's mends, the branches onto `main`, Patterns' LICENSE, OGraf, the lab's machines).

- On the handed-in "Asset Studio standalone development plan", revision 1.0 (2026-12-22): "Consider this, research possibilities and
  improvements. Add to plan if useful." Read as: assess it and write what is useful into `merged-plan.md` (its §2.1, E7, E8, E13 to E15,
  Annex C). It starts no unit, creates no repository and answers no open decision; it adds one, O8 (a tool in the Patterns tree, not a
  separate application).

- On the merged plan's open decisions (2026-12-22): "O8: yes. yes to these five: 1. Build the heartbeat in place of the engine-health
  batch. 2. Don't claim HIGH priority when the node draws in software. 3. Fix the probe and run it again. 4. Bring the branches onto
  `main`. 5. Use OGraf for lower-third export, once a trial proves it. Remove the Patterns' license file. Start E1 to E3 first.
  Assess if small fixes don't need the full test suite and checks. For token efficiency and speed." Read as:
  1. O1, O2, O3, O4, O6 and O8 are yes as recommended; O5 is answered: the file goes, on the branch now, so the merge has nothing to
     decide. The Companion module's own licence file stays: its package check asks for one, and it was not named.
  2. O4 allows merges onto `main` of Patterns, PlayMap and Stagewatch: a merge commit each, never a rebase, CI green on it.
     AGMessage is its own session's.
  3. The order is E1 to E3, then E13 and E0, then the plan's.
  4. The checks: an assessment is asked for, not a change of rule. The briefs' wording is the owner's; until it is answered the briefs
     hold as written.
  5. O7 (which machines are the lab) is not answered. E4 is built without it (2026-12-24, below); its lines wait for a machine.

- On Patterns (2026-12-22): "YouTube playback is still poor. Maybe time to fully upgrade the way it works? How do apps like vMix, OBS, etc handle
  super smooth Youtube and intenet video?" and "Could anything be learnt from PlayMap for Patterns video playback?" Read as: a fault report and two
  questions. The faults found are mended in Patterns Round 102; the questions are answered in Patterns' `docs/WEB-VIDEO.md` §7 and E16. A new
  way of taking a page's picture is not started: it waits on the owner's choice.

- On IMAG (2026-12-22): "Estimate latency within Patterns. Especially from video capture and camera capture. Could iMag be possible?" Read as a
  question. Answered from the code and Patterns' own research as E17; it starts no unit.

- On output timing (2026-12-22): "Patterns and PlayMap are designed to eliminate tearing across multiple outputs. If this isn't possible due to lack of
  control of hardware, could a fine tuning timing adjustment feature be useful?" Answered as E18: useful in whole refreshes, no cure for a tear or a
  slip. It waits on the owner's word.

- On checks (2026-12-22): asked "Shall I adopt the lighter checks for small fixes?", "Adopt lighter checks". §10 of the merged plan is the rule, written
  into the briefs of Patterns, PlayMap and Stagewatch.

- On long names (2026-12-22): asked "Should a name that's still too long at 40% size keep shrinking until it fits?", "Keep the 40% limit". E13 keeps
  the floor; the desk names a name that runs past its box before doors.

- On what is built next (2026-12-24), four questions, each answered "Yes": push PlayMap's frame code (E6), its edits to shared files included, and
  merge it onto `main` once its CI is green; build the lab kit (E4) now, with PresentMon (MIT) in it; move the lane to AGMessage 0.5.1 with a key used
  only inside the tests (E5.4); and put stills of one number in one order in PlayMap's image sequences too, not only in the frame reader.

- On the lab kit and the image sequences (2026-12-24): asked whether to push the lab kit, its edits to shared files included (the online build, the
  display bench, the notices, the README, the roadmap, round 3's plan and two lines of PlayMap's `CLAUDE.md`), with the loop's timing test, and to merge
  both onto `main` when green: "Yes". Asked the same of the image-sequence work (E15's part that needs nothing from E8), its edits to the desk, the media
  commands, the shared tests and papers included, once it is reviewed: "Yes".

- On OGraf (2026-12-24): asked "Do you have a system you want to play OGraf graphics on?", with the advice to leave OGraf out for now if not and go straight
  to PlayMap taking in the packages: "No". Read as: O6 stands as a yes to the format, but nothing is built for it until a player is named.

- On the alignment check and stage drawings (2026-12-24): asked whether to push both PlayMap pieces (E11, and E9 with the mend that keeps an imported model
  to its own folder), their edits to shared files included, once reviewed and mended, and to merge them onto `main` when green: "Yes".

- On two additions to that (2026-12-24): asked whether to push the import mend with five files its first list did not name (the PLY and E57 readers, the
  survey import's failed words and two test files), and a mend of the desk's right-click entries, which do not show for objects made on a node
  (`DeskModule.cs`), each once reviewed, and to merge them onto `main` when green: "Yes".

- On the import mend's last files (2026-12-25): asked whether to push it with seven further files (the OBJ and point readers, the thinning and its
  measuring, the map-projection names, two test files) and a limit of 10,000,000 triangles, once the last check is clean, and to merge it onto `main` when
  green: "Push it when checked". The check was not clean: it found six faults on ordinary models. They were mended and checked again, clean, and it was
  pushed on 2026-12-25.

- On the next four designs and the faults their checks found (2026-12-25): asked whether to build the fixes to today's PlayMap (PANIC held behind a slow
  line, a running list that keeps its old next title, a backup that counts image sequences missing, projectors that play on while another is scanned, and the
  smaller ones) and the four designs (the moved-camera check in every scan; taking Patterns' packages in; the backup show; stage stills), with the choices put
  to the owner, their edits to shared files included, to push each once it is reviewed, and to merge it onto `main` when the online checks are green:
  "Build and push all". The choices: projectors that wait go black during a scan, and a scan whose camera moved ends marked doubtful; a package's titles show by
  number and none is taken in while the show is armed; the backup show is built to its first part (any output out to a file), shown to the owner, then gone on
  with; PlayMap draws the stage stills itself, without Blender. A file that neither a fix nor a design names is asked about first.

- On the files the PANIC and playlist fixes needed beyond those named (2026-12-25): asked whether to include the control surface code, the Companion
  module's BLACKOUT and FREEZE keys, and PlayMap's status report and sync between machines in that push, once its check is clean, and to merge it onto
  `main` when green: "Yes, include the extra files".

- On the files the right-click and smaller fixes needed beyond those named (2026-12-26): asked whether to include PlayMap's armed show rules, project save
  and open, effects, and preflight and status files in that push, once its check is clean, and to merge it onto `main` when green: "Yes".

- On what the stage drawing work needed beyond its named files (2026-12-26): asked whether to include four changes in that push (the command counts in two test
  files; the survey import code, so that closing PlayMap stops a drawing being read; the code behind typed edits, so that a 3D model added by typing its path
  follows an import's safety rules; the saved project, which remembers where each drawing's zero stands), once a last check is clean, and to merge it onto
  `main` when green: "Continue with your recommendations", all four having been recommended.

- On five small mends found beside that work (2026-12-27): asked whether to build, push and merge them once reviewed and green: a zero moved in a blind
  draft takes the drawing's kept zero with it (`ProjectDiff.cs`), a scan reads a show's model by the import's rules (`ScanOutcome.cs`), a project with one damaged
  character is refused with the reason (`ProjectJson.cs`), PlayMap closes while a command still runs (`ControlLane.cs`), and one comment
  (`GeometryReadOptions.cs`): "Continue with your recommendations", all five having been recommended.
- On two more of the same mend (2026-12-27): asked whether an effect's import (`FxSources.cs`) and the desk's demo project (`ProjectEdits.cs`) may
  refuse damaged text with the reason too, pushed with the five and merged onto `main` when green: "Include both fixes".
- On PANIC ahead of a slow line (2026-12-27): asked whether its files beyond the approved list may be included (PlayMap's drawing files: `RenderEngine.cs`,
  `FramePasses.cs`, `Contracts.cs`, `SendStage.cs`, `PackedSend.cs`, `LedPass.cs`, `RenderHost.cs`, `RenderHost.Show.cs`; its status files:
  `EngineCore.Modules.cs`, `EngineCore.ShowMode.cs`, `ShowStrip.cs`; and `docs/wire/show.md`, with their tests and samples), the whole pushed to PlayMap's
  working branch once it passes review, and merged onto `main` when the online checks are green: "Include drawing files".
- On the moved-camera check and the survey import's timing test (2026-12-27): asked whether `CuedCapture.cs` and `OpsRenderScanTests.cs` (the check) and
  `LaneProbe.cs` and PlayMap's `docs/round2/CARRYOVER.md` (the timing test) may be included, the check pushed to PlayMap's working branch once it passes review
  and the timing test too, and both merged onto `main` when the online checks are green: "Include all four files".
- On PlayMap's pictures of the stage, with four samples shown (2026-12-28): asked whether `ContextFitTests.cs` (its count of commands, which the package work
  raises again) and the stage's light in `ShaderLibrary.cs` and `stage.hlsl` (a second light and clear edges, with a floor, the truss in the frame and the test
  card's shape in files already approved; MAP's view as it is) may be changed, the pictures pushed to PlayMap's working branch once they pass review and merged
  onto `main` when the online checks are green: "Include all three files".
- On taking packages in (2026-12-28): asked whether to push PlayMap's package intake, with five test files beyond its list (`ContextFitTests.cs`,
  `NodeMenuTests.cs`, `LockGuardTests.cs`, `ProjectDiffTests.cs`, `ShowPolicyTests.cs`), and Patterns' Round 107, with `SandboxService.cs`, `SettingsStore.cs` and the
  raised limit in `ArchitectureFenceTests.cs`, and to merge each onto its `main` once its online checks are green: "Push both pieces", and yes to the five test files by name.
- On three faults Round 107 left open (2026-12-28): "These need fixing": a title taken off while a clip plays comes back when the clip ends, a title keeps the last
  person's photograph when the next has none, and the swap cannot be done from Companion or the remote control commands. In the same message, on PlayMap's page tests that
  were skipped online: "Fix the browser issue. (Maybe use Playwright?)".
- On two mends of PlayMap (2026-12-28): asked whether to push the fleet mend (`HealthFeeds.cs`, `FleetMonitor.cs`; tests and notes `HealthFeedsTests.cs`, `FleetWait.cs`,
  `FleetMonitorTests.cs`, `BackupRig.cs`, `BackupRigTests.cs`, `ManualTime.cs`, `FLEET.md`, `CARRYOVER.md`) and, once proven, the mend of PANIC's hold (`EngineCore.Panic.cs`,
  `AirHoldTests.cs`) to PlayMap's working branch, and to merge each onto `main` once its online checks are green: "Push both fixes".
- On package intake's one red test online (2026-12-29): "Push the mend once it's proven".
- On two older title faults in Patterns and six status faults in PlayMap (2026-12-29): asked whether to mend a name tried in the preview reaching the air with the next TAKE, CUT
  or closing of EDIT SAFE, and TAKE and CUT refusing a title alone (`SandboxService.cs`, possibly `ShowActions.Switcher.cs`), and STATE's six (`SacnInput.cs`, `ControlService.cs`,
  `ArtNetInput.cs`, `WebSocketSession.cs`, `WireSession.cs`, `LineSessions.cs`, `EngineCore.Timecode.cs`, `MediaBackend.cs`), with tests and documents, each pushed to its app's working
  branch once reviewed and merged onto `main` when its online checks pass: "Yes please".
- On pictures shown straight on an output of PlayMap that hold the first one (2026-12-29): asked whether to mend it in `GlDevice.cs` and `RenderHost.cs`, push it to PlayMap's working
  branch once reviewed, and merge it onto `main` when its online checks pass: "Yes, fix the frozen picture".
- On PlayMap's online checks (2026-12-29): asked whether to run the engine's tests on a second Windows machine (`build.yml`, `tools/ci-tests.ps1` and the line of PlayMap's `CLAUDE.md` that
  counts the online jobs), push it to PlayMap's working branch, and merge it onto `main` when its online checks pass: "Continue with your recommendations".

# Commit identity (all repos, from 2026-10-25)
The committer is always the session's configured committer identity (each repo's git config says so; never override it with -c user.name/
user.email). The AUTHOR follows the repo: Stagewatch --author="jammin808 <b.rohleder@gmail.com>"; Patterns
--author="Patterns <b.rohleder@gmail.com>"; Mapper the default (Claude); AGMessage as its branch does.
