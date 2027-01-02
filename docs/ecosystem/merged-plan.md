# The merged plan: what follows the trains (2026-12-22)

The owner handed in "Patterns ecosystem engineering and implementation plan", revision 1.0 of 22 December 2026 (below, "the
proposal"), and on 2026-12-22 asked for it to be merged into the plan of record. This file is that merge. It was written from the
trees at the heads in §1 and from the outside sources in §9, by reading. The same day the owner handed in a second paper, "Asset Studio
standalone development plan", revision 1.0; what was useful in it is merged here too (§2.1, E7, E8, E13 to E15). For that one a throwaway
program was built and run (Annex C); nothing else here was built, run or measured.

- `master-plan.md` stays the plan for Show Bus and PeerLink: its trains, unit ids and rules R1 to R7 are unchanged.
- PlayMap's `docs/round3/PLAN.md` stays the plan for the installed node and Direct3D 12.
- This file adds units E0 to E18 (E, so none is taken for a roadmap or round 3 M-number) and the owner's decisions O1 to O8, says what the proposal's packages became (§2) and what was declined (§6).
- **Writing a unit here does not start it.** Each starts on the owner's word; §3 lists the decisions that gate them.

## 1. The baseline, corrected

The proposal reviewed old commits. The current work is on the designated working branch, the same name in every repository.

| Repository | Proposal reviewed | Head read here | Ahead of the reviewed commit | Against `main` |
|---|---|---|---|---|
| Patterns | `2746612e` (Round 85.7) | `d7ef79a` (Round 101 closed) | 95 commits | 347 ahead; `main` holds one commit the branch lacks (`fb06999`, "Delete LICENSE") |
| PlayMap (repo Mapper) | `f6470944` (`main`) | `990847f3` | 48 | 48 ahead, none behind |
| Stagewatch | `af2f3e6b` (`main`) | `97f45c8` | 142 | 142 ahead, none behind |
| AGMessage | `4415e6e8` (`main`) | `4415e6e8` | 0 | equal; its own session holds its later work |

A trial merge of each branch into its `main` has no text conflict (`git merge-tree`, 2026-12-22). That says nothing about
the build or tests of the result.

## 2. What the proposal's packages became

| Proposal | Verdict | Why, and where it goes |
|---|---|---|
| §1 working rules, §10 evidence contract | Taken | They agree with "attempts are not facts". PASS, FAIL, BLOCKED or NOT RUN with the environment named; a simulated pass never clears a hardware gate. E4 uses the record |
| B0 baseline | Done here (§1) | Repeated at each unit's start by R6 |
| I1 prove the existing connection | Mostly built | The interop lane (`tests/interop`, `docs/BUILD.md`) runs the four apps on one LAN and one laptop. A lost answer to a GO is row S4.9 (E5.2) and PlayMap's timer row S2.1e (E5.3); AGMessage runs at 0.5.1 with a node key of its own, row S2.2 (E5.4). Left: AGMessage's rows with the desk, in WHATS_NEXT |
| I2 interchange records | Mostly built | Event trace: receipts, request ids and `unconfirmed` (Show Bus §3, §13). Stage view: MVR in, not a private format (E9). Media descriptor: E8's manifest. Preview lease: round 3's texture work |
| Asset Studio A1, A3 | Reshaped | Patterns already has the keyframed lower-third designer, branding and the CSV or Excel people sheet. What is missing is export (E7, E8). No separate application until a user needs one without Patterns (§2.1, O8) |
| Asset Studio A2, 3D stills | Later, smaller | E12, drawn by PlayMap itself |
| R1 backend comparison | Declined | Decided: Direct3D 12 through TerraFX behind the RHI, OpenGL the reference (round 3 D1 to D3). The backend itself is not built yet; round 3 builds it |
| R2 protect the live frame | Taken as checks | Bounded latest-wins previews, no readback in the present path, counted copies: round 3 already says so |
| R3 realistic viewer | Declined | No operator need shown. Eyelines and occlusion stay a technical view, if asked for |
| U1, U2 desk rules and trials | Taken in part | The five uncoached tasks and the "fail the release if" list join PlayMap's lab line L19. The external style tool is a reading reference only |
| Q1 to Q3 on AWS | Declined as the default | §5 |
| Q4 independent calibration | Taken | E11 |
| H1, H2 rigs and gates | Taken | They sit beside round 3 §7's lab lines through E4. The 15 ms (50 fps) and 12.5 ms (60 fps) p99 GPU targets are provisional, never a presentation claim |
| H3 competitors | Taken, corrected | Add Resolume 7.26's own MCP servers and MadMapper 6's timeline to PlayMap's `docs/COMPETITIVE.md` when it is next edited |

### 2.1 The Asset Studio paper

It proposes a new desktop application in a repository of its own that turns a people sheet and a template into finished title files for
Patterns and PlayMap. The need is real; most of the engine for it exists. Patterns' designer, brand kit, people import and renderer sit in
`Patterns.Core` and `Patterns.Rendering`, which do not reference Avalonia. A throwaway program on those two projects made the paper's own first
demonstration (two speakers, two sizes, 100 frames each: 400 PNG files with alpha) in 22 seconds (Annex C).

| The paper | Verdict | Why, and where it goes |
|---|---|---|
| A new application, nine screens, about ten projects | Not now (O8) | It would be a second designer, brand kit, people sheet and text renderer to keep in step with the first. A command-line tool on Patterns' own libraries gives the files without it, and what is exported is drawn by the code that draws the air |
| Private template and recipe format | Declined | Patterns' design is the source; OGraf is the exchange format (E8) |
| Batch by stable record id, only what changed rendered again | Taken | E14 |
| A layout per screen shape, never a stretched one | Taken | E14; Patterns has one layout per design today |
| Missing glyph, missing font or a name too long stops the batch | Taken, and wider | The live air has the same fault today: E13, first |
| Versioned packages that are never edited, verify, rollback, approval tied to the exact content | Taken | E8, E15 |
| PNG sequence as the delivery to PlayMap | Corrected | PlayMap plays one but does not optimise it; its own encoder should take sequences as a source (E15) |
| Gates P1 (Patterns) and P2 (PlayMap), tests T02 to T11 and T16 | Taken | They are the proofs of E7, E8, E14 and E15 |
| 3D through prisma-render | Declined | §6. Stage geometry as glTF can be written from .NET (SharpGLTF, MIT); stills are E12 |
| AI drafts | Reshaped | Through the assistant Patterns has and its proposal gate; no second key store or assistant |
| Base commits | Out of date | It starts from Patterns Round 85.7; see §1 |

**Better options found, and where they fit**
- **A rich canvas already exists elsewhere.** OGraf Studio (Zero Density, AGPL-3.0, one file for Windows, macOS and Linux) and Eyevinn's ograf-editor
  both export OGraf packages. A designer who wants more than Patterns' designer uses one of those, and E8 brings the package in. OGraf Studio
  stays a separate program: none of its code enters these trees.
- **Canva** can fill a brand template from data and export it, but online only, with client names leaving the machine, and transparent export
  through its API was not confirmed. A client's finished files are welcome through E15's intake; no link is planned.

## 3. The owner's decisions

Answered on 2026-12-22 (`owner-answers.md`, the last entry), but O7, which is open. The first units are E1 to E3.

| # | Decision | Recommended | Gates |
|---|---|---|---|
| O1 | Build the heartbeat with no request and reply in place of fix-engine-health-thread (Annex A) | **Yes, 2026-12-22** | E1; wp3-stability item 3 lands after it |
| O2 | A node whose renderer is software does not claim HIGH, and says so | **Yes, 2026-12-22**: run 510 is a measured cause (Annex B). On a GPU the class stays HIGH until E4 measures it | E2 |
| O3 | Mend the priority probe, then dispatch it again (tools and CI only) | **Yes, 2026-12-22** | E3 |
| O4 | Bring the working branches onto `main` | **Yes, 2026-12-22**, one repository at a time, each with its CI green on the merge | E0 |
| O5 | Patterns' LICENSE: `main` deleted it, the branch still has it; a merge deletes it | **Remove it, 2026-12-22**: gone from the branch (Patterns `bb35e29`) | E0 for Patterns |
| O6 | OGraf as the export format for lower thirds | **Yes, 2026-12-22**, after E7's proof | E8 |
| O7 | Which machines are the lab: the show laptop first, and any capture card, second display, webcam or projector with it | Say what exists (not answered) | E4 |
| O8 | Asset Studio: a command-line tool inside the Patterns tree now; a window of its own, or its own repository, only when somebody without Patterns needs it | **Yes, 2026-12-22** | E7's shape |

## 4. The units

Order: E0 to E3 and E13 first (they protect the show or everything after them), then E4 to E6 (evidence), then E7, E14, E8, E15, E9 and E10
(what an operator gains), then E11 and E12. Numbers are names, not an order. A unit may start when its needs are met; one unit is in progress per tree. Size is a judgement
(S: one batch; M: a few; L: a round), not a measured estimate, except E1's.

| Unit | Tree | What | Needs | Size |
|---|---|---|---|---|
| E0 | all | Working branches onto `main` | O4, O5 | S each |
| E1 | PlayMap | The heartbeat with no round trip | O1 | L: about 1,100 to 1,400 lines, 18 files |
| E2 | PlayMap | No HIGH class on a software renderer | O2 | S |
| E3 | PlayMap | The priority probe mended | O3 | S |
| E4 | PlayMap, Patterns | The one-command lab kit | O7 | M |
| E5 | Stagewatch | Lane rows: a lost GO answer; the gaps §2 names | none | S |
| E6 | PlayMap | Frames that identify themselves | none | M |
| E7 | Patterns | Lower thirds out as files, by a command-line tool; OGraf proved | O8; E13 before a client uses it | M |
| E8 | Patterns | The delivery package; OGraf out and in | E7; O6 for the OGraf half | M |
| E9 | PlayMap | MVR stage import | none | M |
| E10 | PlayMap | The baked backup show | E6, `EXPORT OUTPUT` | L |
| E11 | PlayMap | Independent calibration truth | none | M |
| E12 | PlayMap | Stage stills | E9 | S |
| E13 | Patterns | Every name draws, or the desk says so | none | M |
| E14 | Patterns | A layout per screen shape; only what changed is rendered | E7 | M |
| E15 | Patterns, PlayMap | Packages taken in, staged, swapped and rolled back | E8 | M |
| E16 | Patterns | Web video that plays smoothly | the owner's choice of route, after the show laptop runs Round 102 | S, then M |

| E17 | Patterns, then PlayMap | IMAG: a camera to the room's screen, measured and then shortened | a capture card and a camera (O7) | S to measure |
| E18 | PlayMap, then Patterns | Output timing by hand: a picture delay per output, set by eye against a moving pattern | nothing to build; two real displays to prove | S |

**Landed (to 2027-01-01):** E0: `main` holds each branch: PlayMap `ed891283`, Stagewatch `7d861c9`, Patterns `b9e4a6d` (Round 102 in it),
each with its CI green; since then Stagewatch `42e0686` (E5.1 to E5.4), Patterns `3821d9b` (Round 103), `08e75b3` (Round 104), `6a59cbd` (Round 105), `2ad3084` (Round 106, E8's first half), `426cc4a` (Round 107, E15's Patterns half), `0cd93d1` (Round 108) and `f43f385` (Round 109), and PlayMap
`7dd2a053` (E6), `0b6ff033` (E4), `f1c48240` (E15's first part), `60cdf66a` (E9's import mend), `24349656` (the faults of PlayMap as it was), `674b8dce` (a running list), `603ed207` (E11), `dc6c73be` (E9's stage drawings), `d2700ee4` (a steady timing test), `5c50774c` (PANIC ahead of a slow line), `44436961` (a scan's moved-camera check), `eef6710e` (E12, pictures of the stage), `ee8f1d65` (E15, a package taken in), `24d0ee40` (the fleet's watch, a held line, and STATE beside a PANIC) `0860086b` (E10's first part, one output as a file), `df160c24` (the mend of its tests' leftovers), `90e73c4f` (the engine's tests on a Windows runner of their own), `6aef0732` (a picture that held its first one), `450bcde9` (faults behind STATE), `6648272e` (E10's second part, the backup show), `b24803f9` (three older faults of its sound), `ad349704` (five older faults: a share that freezes, a second PANIC, a sound's end, an edited volume, the LEDs' first frame) and `2b7be3d3` (four more: what PANIC CLEAR forgot, a projector being edited, a sound that breaks off, LED output off and on), `cb76931c` (the workers' pipes on threads of their own, steadier tests) and `764a6875` (a large survey's import no longer stops the engine). E1 (PlayMap `67a07d01`), E2 (`125b30bd`), E3 (`16aca4a1`), each with its CI green; E3's dispatch is run 511 (Annex B). E5.1 to E5.3 (Stagewatch `a8751b4`, `4eade38`,
`fd75ebc`): the relay, row S4.9 and row S2.1e, green in CI. E5.4 (`git log --grep E5.4`): the owner said yes
on 2026-12-24, and the lane runs AGMessage 0.5.1 with a node key of its own, row S2.2 added; on `main` as Stagewatch `42e0686`, its CI
green there (run 16) and the lane green at the siblings' heads the same day (heads run 2, started by hand). E13 is Patterns' Round 103, its
branch's CI green (run 354); the names on a real output and a native reader's eye are still to come. E6 (PlayMap
`7d9d17fe` to `173afb64`) is on `main`, its CI green there (run 520): the generator `pattern.framecode`, the reader and its report in Core, and the
command-line tool `PlayMap.FrameRead`; the paper is PlayMap's `docs/FRAMECODE.md`. It has read software-made pictures and encoded clips only: a
real capture card, a camera, a projector and the pattern drawn by Direct3D 12 are not run. E4 (PlayMap
`976a4cc8` to `4a069b1c`; the owner said yes to it, with PresentMon in it, on 2026-12-24) is on `main`, its CI green there (run 523): the kit's 95 checks
hold in Windows PowerShell 5.1 and in PowerShell 7, and the built folder ran whole on a machine with no graphics card, every line NOT RUN with its
reason. No figure from a graphics card exists yet: PresentMon recorded nothing on that machine, so its columns wait for the show laptop's first run,
which is the owner's (O7). K4, the made load, is not built. E7 is Patterns' Round 104 (`40e9a2f` to
`463f8e0`), on `main` with its CI green there (run 357): one library draws a lower third as a function of its design and the instant, and the command-line
tool, the desk's EXPORT FILES panel and its two right-click entries all use it. Not run: an export beside a running show (Patterns `docs/QUALIFICATION.md` §32).
The part of E15 that needs nothing from E8 (PlayMap `2a0b274f` to `51c782f6`) is on `main`, its CI green there (run 51827847812): a folder of
pictures is one item with its exact rate, given by a person or read from Patterns' `patterns-export.json`, gaps and mixed sets are refused with the reason, and
the optimise worker makes one HAP file of it with its alpha kept. Pictures in linear light (HDR) stay pictures. Not run: a real graphics card's encode and filter,
and dropped frames while a show plays.
E9's first piece, the import mend (PlayMap `90af4e45` to `1734786f`), is on `main`, its CI green there (run 51845754573): a glTF model reads files from its own
folder only, an import stops at 10,000,000 triangles (a laser scan is thinned to fit), and broken coordinates are refused with the reason. A mesh added by
typing its path does not pass these rules yet.
The first of the faults the four designs' checks found in PlayMap (`54338293` to `ce36fae3`) are mended on `main`, its CI green there (run 51933239168): right-click
entries follow what an object is and not how its id is spelled, and an armed show holds it by the same rule; a sequence whose folder changed is not read whole again
while anything on an output moves; a picture or a mesh that cannot be read is said by name; the optimiser holds back for whatever moves. No show laptop has run it.
The rest of a running list's faults (`fa13d098` to `f07ab613`) are mended on `main` as `674b8dce`, its CI green there (run 52021246499): a list that plays follows an
edit of it and keeps the title it shows; pictures that change are read once they have settled and nothing moves, and a copy in another folder is read before it is
called ready; the deck's BLACKOUT and FREEZE keys say ON or OFF and never TOGGLE. No show laptop has run it.
E11 (PlayMap `eb8ddd4b` to `8c335b4d`) is on `main` as `603ed207`, its CI green there (run 52047761749): a scan is judged by a truth PlayMap did not make, says what it
cannot know, and leaves out a camera's place that failed by name. Measured on made scenes only, no camera and no projector: of 1,000 answers on walls that are not flat
40 were wrong with nothing said, the worst 1.32 and 2.70 pixels; the first SCAN APPLY after a restart holds the control lane 1.7 to 4.2 s, as before. Still open: a scan
of many views finds the projectors' zooms 2 to 5 % off, and in a project an earlier build saved, a projector beside a failed one can still read as solved.
E14 is Patterns' Round 105 (its commits "Round 105.1" to "105.20", up to `3f9debd`), on `main` with its CI green there (run 362): a design holds a layout for each screen
shape and none is stretched, an export makes again only what changed, and a cue, a pad or a deck key goes with its person and not with a place in the list; a line that
cannot tell which person it means is refused with the reason. Not run: a real portrait or square screen.
E9's stage drawings (PlayMap, up to `f50b2528`) are on `main` as `dc6c73be`, its CI green there (run 52133112475): an MVR file is read as a proposal, set beside
the stage, and only what a person accepts is put on it; the project remembers where the drawing stands, so a later version lines up, and says what is gone from it.
Seven small mends the owner said yes to on 2026-12-27 went with it. Two drawings of one template can still be taken for one when their files share a name or what
they are known by is a piece of the template. No real `.mvr` with a video screen has been read and the Windows file picker is not tried. The online machines moved to
.NET 10.0.16, which reads a damaged entry of a zip another way than 10.0.15; PlayMap's reader no longer hangs on which.
The survey import's timing test (PlayMap up to `6e8ba7b1`, on `main` as `d2700ee4`, run 540 green) tells a stop of the whole process to collect memory from a held
lane; the limits are as they were. Those stops were 0.2 s on a quiet machine and up to 0.7 s on a loaded one for a 2-million-triangle survey, in a test host and not in
the engine. Measured in January on a thread waking every millisecond, with no output drawing: 338 ms at 2 million triangles and 245 ms at 10 million on Linux. The cause was a list held
for each point as a mesh is thinned; those lists are now a few arrays and the result is the same bit for bit (PlayMap up to `5cc65403`, run 582 green; on `main` as
`764a6875`, run 584 green). The longest stop is 6.5 ms on Linux; on the Windows job 27 to 32 ms became 1.5 to 1.8 ms. Not tried beside real outputs.
PANIC (PlayMap up to `f79db8b6`, on `main` as `5c50774c`, run 542 green) no longer waits behind a line that takes long: the outputs and the LED fixtures go dark at once, on
one plain rule that errs to dark. PANIC CLEAR behind a slow line still waits for it, and an output that is sent on as another picture is late in two narrow cases
(PlayMap's `docs/WIRE.md`). No real projector or LED wall has been driven with it.
The moved-camera check (PlayMap up to `bb868997`, run 543 green; on `main` as `44436961`, run 544) is in every scan: one whose camera or projector moved while it ran ends
marked doubtful, and one that cannot tell says "not checked" and why. The projectors that wait go black during a scan. Tried on simulated pictures only; its limits are in
PlayMap's `docs/ROADMAP.md`. Run 544's Windows job failed once, on a test of one node hearing another's health that the check does not touch, and was green when run again:
the cause is being looked for. The three tests of the phone's camera page in a real browser are skipped online, where no browser is installed; they were run by hand on `bb868997` and pass.
E12 (PlayMap up to `7e92ee13`, run 545 green; on `main` as `eef6710e`, run 546 green) writes pictures of the stage as PNG files beside the show: from the front, from the
side and from the audience, with the show's content for a client or without it for the crew. PlayMap draws them itself; Blender is not used. They show where things are
and what is on them, not brightness, blend or shadows, and none are made while armed. MAP's own view was the same to the byte before and after. Not run: a set made on a
real graphics card while an output plays, and Direct3D 12 on hardware.
E8's first half is Patterns' Round 106 (up to `d376118`, on `main` as `2ad3084`, run 366 green). A finished set of titles becomes one folder: the pictures, a contact sheet
drawn from the package's own files, a read-me, the live title and a list of every file with its hash. It has its name only once every byte was read back, and a release is
never replaced: a change is the next one. `verify` names the file that differs. An approval is a file of its own, tied to the SHA-256 of the list's own bytes and given by a
person at the desk; it is a note and no signature, and no wire, deck, assistant or tool can give one. People held back are left out of the contact sheet and are still in the
package, in STATE and on the phone page. Another Patterns can take a package's titles in, after a list of what changes. A title may hold at most 100 elements, 8 of them moving,
and 33, 67 or 134 megapixels of pictures by the machine's memory. The first run on Windows found that no export at all could be made there; that is mended, and the call that
did it is banned by the build. OGraf, out and in, is put off: there is no system to play it on (the owner, 2026-12-24). Not run: a package made beside a running show, and a
stick on a second machine (Patterns' `docs/QUALIFICATION.md` section 34).
E15's Patterns half is Round 107 (up to `4ce006d`, run 367 green; on `main` as `426cc4a`, run 368 green). A title taken in from a package knows its release, and at the
desk another release of it can be put in its place. Not walked on the show laptop.
E15's PlayMap half (up to `37ae526b`, run 548 green; on `main` as `ee8f1d65`, run 549 green): `PACKAGE IMPORT` takes a package in, checked whole on the node before it has a
name; `PACKAGE USE` puts another release wherever the show has one, and the same line goes back; titles show by number, and none is taken in while the show is armed or on a
running backup. An unapproved package may go in, with an amber word. Whoever writes another reader works from Patterns' `docs/PACKAGE.md` and holds it to
`tests/Patterns.Core.Tests/Assets/PackageCases.json`. Known limits: `PACKAGE USE NOW` was black for 10 to 16 ms at 64 x 36, not measured at full size; an approval reads "unproved"
after a restart; `MEDIA OPTIMISE` on a second machine does not find a package's pictures. Not run: the show laptop, and a stick on a second machine. In the same push, PlayMap's page tests
run in a real browser online on Linux; the Windows job, and two long phone scans everywhere online, still leave them out.
Patterns' Round 108 (up to `b462098`, run 369 green; on `main` as `0cd93d1`, run 370 green), three faults the owner asked for on 2026-12-28: a title taken off while a clip plays
stays off; whoever has no photograph is shown with the design's own picture; `LT SWAP <title> WITH <release>` from the wire, Companion and the assistant. A show saved by it has a
new schema, which an older Patterns opens without a word and may save without the design's own picture. The two older faults it left open (L210,
L211) are Round 109's. Not walked on the show laptop.
Patterns' Round 109 (up to `b6b04c4`, run 371 green; on `main` as `f43f385`, run 372 green), which the owner said yes to on 2026-12-29: a title on the air keeps its words
and its photograph until it is taken or taken off, whatever is typed or tried in the preview; a preview whose title alone differs can be taken; and a TAKE no longer wipes the speaker
message. Open (Patterns' `docs/OPEN.md`, L216 to L222), two of them the owner's to choose: a look or a cue that names a title brings the words the page has at that moment (L216), and
closing EDIT SAFE puts a design changed or deleted on the page on the screens, words kept (L219). Not walked on the show laptop.
PlayMap's fleet and held-line mends (up to `eb83cf19`, run 550 green; on `main` as `24d0ee40`, run 551 green): a watch on another node that goes quiet is dropped and dialled again; a held
line's wait counts from when it was heard; STATE asked for as a hold or a panic's device lines change no longer fails (it could cut a browser's screen, or leave a control client without
updates until it subscribed again; the picture was never touched), and an output whose light is back is no longer said to be held. What run 544's dial hung on, on Windows, is not proved.
The six faults of STATE that left open are mended too (up to `342a37d3`, run 563 green; on `main` as `450bcde9`, run 564 green): see below.
PlayMap's E10, first part (up to `c06f0962`, run 554 green; on `main` as `0860086b`): `EXPORT OUTPUT` writes one output, as it is sent, to a video file by a worker process of its
own; `EXPORT CHECK` says first what will be left out, `EXPORT JOBS` and `EXPORT CANCEL` are the queue, and on the desk it is *Export to a file…*. PlayMap's `docs/EXPORT.md` says what is in a file and
what is not. The frames were compared with the air's byte for byte before compression, on one show and in OpenGL 3.30 only. Limits then: silent files, in HAP Q only, which Windows' own player does not play;
no colour tags; the queue is forgotten at a restart; an export can run up to a second more after arming. Not tried: a real graphics card, beside a running show, a real player.
`main`'s run 555 stopped on Windows with no test failed: the engine's suite ran past its 30 minutes, held back in part by services its new tests left running. They let go of them now (`9d3cdbf6`,
run 556 green; on `main` as `df160c24`, run 557 green, the suite in 27 min 47 s of its 30: too near). That suite has a second Windows
runner of its own now, with 60 minutes (up to `aeda513e`, run 559 green; on `main` as `90e73c4f`, run 560 green): the same tests, and a run of the online checks takes about
half an hour where it took 55 minutes.
An image sequence, a GIF, an APNG or an FFV1 clip shown straight on an output no longer holds an old picture (up to `3bf8e747`, run 561 green; on `main` as `6aef0732`, run 562 green):
the next picture was written over another in the card's memory, most often a mask, once a mask landed on that output, or from the start where two outputs of the same file had a mask
each. Not tried on a real graphics card. Open, in PlayMap's `docs/ROADMAP.md`: an APNG shown from the library, and not from a playlist, stands at its first picture (`EngineSources.cs`); nothing reads the
errors a graphics card reports.
PlayMap's six faults of STATE (`450bcde9`): sACN and Art-Net sources are read whole while consoles come and go, and a console that leaves is gone from STATE though the others on its universe are silent;
a STATE, a context or a project that faults as it is written loses itself alone, cuts no browser's screen and no control client, and is tried again every second; each line of the wire is answered once;
STATE says of a playlist on timecode only what the engine has published; the media sweep takes its index in one step. With nothing at fault, control clients get the messages they got, in the order they got them;
a console that leaves is one message more, which is the mend. Open, in PlayMap's `docs/round2/CARRYOVER.md`: `/api/state` and `/api/context` answer 500 to a fault, that request alone (`HttpHost.cs`,
`CommandRunner.cs`); a line that faults writes a log row with its stack each time (`CommandRunner.cs`); under load, a client that subscribes twice to one thing can hear an older STATE after a newer one, until the next
(`LineWriter.cs`); no limit on the sACN sources held for a universe.
PlayMap's E10, second part (up to `2f7565d1`, run 565 green; on `main` as `6648272e`, run 566 green): `EXPORT SHOW` makes a whole playlist's files, one for each cue on each output, with a sheet a
person follows by hand in Patterns or VLC; a file is HAP Q or AV1 and has the run's sound; `set.json` keeps what the set was made from, and preflight says when the show has changed since. Limits: live
cameras, the show's fades between cues and PlayMap's master volume are in no file, and the players do not start together. Not tried: a file in Patterns, in VLC or on Windows, a full-length show, the speed on
a real graphics card, the switch in a room. PlayMap's `docs/EXPORT.md` says the rest.
Three older faults of PlayMap's sound (up to `b7b968c9`, run 568 green; on `main` as `b24803f9`, run 569 green): a clip that fades in plays at its own level, a clip from a delivery package is heard,
and sound that starts after its picture or has a hole in it is heard where it belongs, in the room and in an exported file; a file whose sound cannot be read to its end says so. What unusual files
still miss is in PlayMap's `docs/ROADMAP.md`. With them, LED output is said off from the moment `LED OUTPUT OFF` is asked, not after its black frames have gone; the LEDs were never sent anything wrong.
Five more (up to `500dd184`, run 570 green; on `main` as `ad349704`, run 571 green): a share that stops answering as its clip plays holds no other line, GO among them; a second PANIC's lines reach
each projector in the order they were given, and STATE says one is carried out only once it is; a film whose sound ends before its picture is not asked for more some 18 times a second; an edited
volume of the clip now playing is heard at once; the first frame after LED output comes back on is a new one.
Four more (up to `babfab21`, run 576 green; on `main` as `2b7be3d3`, run 577 green): PANIC CLEAR takes back what the panic had asked a projector for, after a second press too; commands to a projector keep
their order and are answered while its device is edited; a sound that breaks off, a copy cut short or a place that cannot be read, is not read again without end; an LED OUTPUT OFF and the ON right
after it are both carried out. Run 577 was first red in one test of the heartbeat, which took a collection of memory
for an allocation; nothing of the product failed and the job passed when run again. Left, in PlayMap's `docs/ROADMAP.md`: after a second PANIC and a restart of the node, PANIC CLEAR leaves effects
bypassed and shutters closed. Not tried: a real sound card, a real network share, a pulled drive, a real projector, a real LED node. The designs themselves (that check, E15's packages, E10, E12) were said yes to on
2026-12-25 (`owner-answers.md`). OGraf waits for a system to play it on.
The pipes to PlayMap's worker processes (up to `4c73bef9`, runs 580 and 581 green; on `main` as `cb76931c`, run 583 green) are read on threads of their own: on Windows two of
them held two threads of the shared pool, and new work waited as long as the 12 s it was looked at; now none is held and nothing waits. With them went two hold tests (`8a65030a`,
run 579 green) and three counts of allocations that a collection of memory could turn red.
Found by the owner on 2027-01-02, not mended: a PlayMap engine left running without its desk, still armed, stops the installer with words that say neither that it runs without a
window nor how to stop it. The desk has no way to stop its engine, and a leftover engine that is disarmed lets the install go on while it still holds the ports the new one needs.

### E0. Branches onto `main`
Merge, never rebase or squash: other papers cite these commits. Per repository: merge, the tree's whole validate, push, CI green.
AGMessage is its own session's. **Done when** `main` holds each branch's head and a fresh clone of `main` builds.

### E1. The heartbeat
Annex A is the brief. **Done when** a held thread pool and a held supervisor each fail to look like a frozen engine, and a frozen
engine is still stopped, on both CI jobs.

### E2. No HIGH class on a software renderer
When the GL renderer reads as a software one (llvmpipe, WARP, Microsoft Basic Render Driver), the node claims NORMAL, and
preflight, STATE's process claim and the log say why. A person's own `MACHINE SET PROCESS` still wins, with a warning. **Proof:** a table test of renderer
names (an unknown name keeps today's class) and an engine test with a fake renderer name. **Limit:** a node that saturates the
processors for another reason is not covered; that waits on E4.

### E3. The priority probe mended
From Annex B: one sampler for the whole job, started and raised before the first leg, its rows cut per leg by time; node-high-load's
burner started before the node goes to work, and a late burner a named result, not a red job; Mesa's threads grouped by the module
they start in; each thread's priority recorded; STATE's figures labelled as cached. Then one dispatch, read as the earlier ones were.

### E4. The one-command lab kit
One script on a Windows machine that lists the hardware, runs the checks that machine can answer and writes one evidence folder.
- It reuses what exists: `docs/round3/lab/`, `bench/r3-present`, `tools/priority-probe`'s node legs (the show machine's figure for
  the default class) and Patterns' `tools/show-machine.ps1`. It adds PresentMon, whose CSV gives the present mode per
  frame and either `MsUntilDisplayed` (its default columns) or `DisplayedTime` (`--v2_metrics`), never both in one file (2.6.1). The kit reads the default
  columns: the present mode, the time to the display and the GPU time.
- A line it cannot answer is NOT RUN with its reason. It installs nothing without asking, never runs on an armed show, and keeps
  tokens, addresses and names out of the folder. A person reads the folder before it is committed.
- **First lines, if the laptop allows:** the node's cost at HIGH and NORMAL with its GPU and the desk in front; Independent Flip on
  the OpenGL path; the p99 targets of §2.
- **Virtual displays** (a signed open-source driver) are for a separate test machine: many screens, EDIDs, hot-plug. They need an
  administrator, say nothing about scan-out and never go on the show laptop.

### E5. Lane rows
A GO from Stagewatch to PlayMap whose answer is lost: exactly one advance, the receipt `unconfirmed`, no repeat on reconnect, PlayMap's
own state read as the truth. The link's tests cover the outcomes; no lane row was found that loses a GO's answer. Then PlayMap's timer
row and AGMessage's current version. **Later:** a recorded and scrubbed show journal replayed through the lane as a regression test;
scrubbing by allow-list, since a journal can hold names and messages.

### E6. Frames that identify themselves
A test generator draws a strip on every output: frame number, output and node, Gray-coded, with check bits and each bit beside its
inverse so exposure needs no guess. A reader takes a capture-card file or a camera's pictures and says which frame each output showed,
and what was missed, repeated or out of step. PlayMap's scanner decodes Gray code from a camera, but one pixel over many pictures in time, while
a frame code is read across one picture: only the Gray code and the idea of a bit beside its inverse carry over.
**Proof:** the reader on rendered pictures with blur, noise and tearing; a wrong read refused by the check bits, never guessed.
**Limits:** a camera shows which frame, not sub-frame timing (exposure, rolling shutter); that stays a photodiode's (L1, L12).

### E7. Lower thirds out as files, and OGraf proved
1. **The tool.** A console program in the Patterns tree beside `tools/Patterns.Bench`, on `Patterns.Core` and `Patterns.Rendering` only: a show file,
   a design, the people sheet and a size in; stills or a PNG sequence with alpha out, one set per person. It needs no desk, display or GPU.
   The desk's own Export button calls the same library, so there is one path.
2. **The rules.** Every frame is drawn from its absolute frame number at a rational rate (25, 50, 60000/1001) with a fixed clock; the end frame is
   not repeated. Files are written beside the final folder and renamed whole; a cancel, crash or full disk leaves the last good set. A live clock, web page
   or feed in a design is refused by name.
3. **The proof.** Frames out of order equal frames in order; the exported frame equals the air's frame for the same design and instant; edges over black, white
   and a colour show no fringe; 400 files for the paper's fixture. Annex C shows the first on ten presets.
4. **The proof for O6:** one design as an OGraf graphic, stepped with `goToTime()` in a pinned browser engine, compared with the tool's frames.
   **Met for one design**, Clean, in headless Chrome 159 at 1920 × 1080 and 50 fps: any order of steps gives the same picture, pixels outside the text differ
   by at most 1 level, and the text's ink boxes agree within 1 px. The pictures are not equal: letter edges differ by up to 234 levels at single pixels,
   because the two smooth edges differently. So E8 promises no equal pixels, and no design that has not been measured.

### E8. The delivery package, OGraf out and in
- **The package** is one folder per release that is never edited: the media, a contact sheet, and a manifest with hashes, size, rational frame rate, frame count,
  alpha kind, colour, fonts and licence notes (the first proposal's §3 and §4 in one file). `verify` names the exact file that differs. A person's
  approval is tied to the package's hash, so any change after it needs a new one.
- **It carries both forms:** the finished frames and the editable Patterns design with its people. When a name changes at the last minute the operator
  can put the live design up instead of waiting for a render.
- **What it must not carry:** speaker names in file names, private paths, the brief, or font files without a licence to pass on.
  An award winner is marked in the sheet and left out of the shared contact sheet.
- **OGraf out:** a design becomes an OGraf package (EBU, version 1, MIT) other systems can play. The native designer stays the editor and the air's
  renderer. Live OGraf inside Patterns is not promised: on the field machine web pages run at 20 fps (Patterns OPEN L10).
- **OGraf in:** a template is somebody's code. It renders offline with no network, a time limit and a folder of its own, into the same package.
- **What the brief changed (2026-12-24):** OGraf out is narrowed to the presets that are measured, six at most (particles, fractals, clips and live time are refused
  by name). OGraf in is put off: nothing proved today fences a stranger's code on Windows, no browser ships with Patterns, and no template is in hand. It comes
  back with a real template, a written trial of the fences on Windows 11, and a machine that is not running the show. PlayMap's sequence import takes finished
  pictures from other tools meanwhile. **OGraf out is put off too:** asked whether there is a
  system to play it on, the owner said no (2026-12-24). The brief keeps its design; it comes back when a player is named. E8 is the package alone, and E15's
  intake follows it.

### E9. MVR stage import
MVR carries `VideoScreen` and `Projector` nodes with their transforms and geometry, so a drawing package's stage can arrive with units and
placement. It is already in PlayMap's design as next-round work for fixtures (`docs/round2/design/led.md`); this widens it to screens
and projectors. An import is a proposal the operator accepts: it never moves an existing surface. **Proof:** an asymmetric test stage
whose labelled corners come back without mirror, turn or scale error; an archive with a path outside its folder refused.

### E10. The baked backup show
Each output rendered already warped, blended and corrected to an ordinary video file, for a simple player when the engine cannot run.
It needs PlayMap's planned deterministic `EXPORT OUTPUT` (roadmap M9), which comes first.
- Only for content that is a pure function of show time: no live feed, camera or interaction, and the bake says what it left out.
- The bake carries the hash of the project, calibration and media; any change marks it stale in preflight.
- One output has one owner: the player never runs beside the engine on an output. Taking over is a person's act.
- **Proof:** the bake against the engine's own frames, pixel for pixel before encoding. Not proven by it: the switch in the room.

### E11. Independent calibration truth
`MultiProjectorSim` is PlayMap's own geometry testing PlayMap's own solver. Render a plane, an angled box and a curved wall with known
projector and camera poses in Blender, keep the truth beside the pictures and out of the solver's reach, and include one case that
cannot be solved: a confident wrong answer fails. Rendered fixtures are committed small or generated, never fetched by a test.

### E12. Stage stills
**Done** (see "Landed" above): front, side and audience views of an E9 stage, drawn by PlayMap itself and never while armed. The first design used an installed Blender as a
separate process; it was not needed.

### E13. Every name draws, or the desk says so
**A fault on the air today** (Annex C): with the built-in font, a name in Arabic, Hebrew, Hindi or Chinese draws as empty boxes, and the renderer has no
shaping, so an installed Arabic font would still give unjoined letters in the wrong order. A 78-character name shrinks to its 40 % floor
and runs out of the bar. Nothing found warns of either.
- Text runs are split by script and direction, given a font that has the glyphs, and shaped with HarfBuzz (`SkiaSharp.HarfBuzz`, MIT, the renderer's own
  version). The result is cached per text, font and size, so a held title costs nothing per frame.
- The people sheet, the design and the cue checks name each person whose name has a missing glyph or does not fit, before doors. The air
  still draws; an export (E7) stops.
- It is done in the shared drawing helper, so clocks, messages and tickers gain it too; the paper lists any text it does not reach.
- **Proof:** reference pictures for five scripts and a mixed line, today's Latin pictures unchanged, no allocation on a held frame, and the desk's warning asserted.
- **To settle inside the unit:** which fallback fonts travel with the app (their size and licence) and which come from Windows.

### E14. A layout per screen shape, and only what changed
- A design may hold a layout for wide, square and tall screens: positions, sizes and line breaks, with the words, colours and motion shared. A size with no
  layout uses the main one and says so; nothing is stretched. The live air picks by the output's shape, so this is not only for export.
- **Why it matters live:** a design is scaled by the screen's height alone (`LowerThirdRenderer.BoxOf`), so on a 1080 × 1920 portrait screen any design wider than 607 of its own
  pixels runs off the side at 100 %. This is read from the code, not seen on a screen.
- The people sheet takes an optional `id` column. A repeated id is refused; without one, a row matches by name, as an appended sheet does today.
- Each output's fingerprint covers the design, that person's fields, brand, fonts, pictures, size, rate and the renderer's version. Before rendering, the tool lists what will
  be made again and why. **Proof:** changing one person's role rebuilds that person's files only and leaves the others byte for byte.

### E15. Packages taken in, staged, swapped and rolled back
- **Patterns and PlayMap** each take a package folder: verify, copy into their own media, list it as staged. Nothing goes on air by arriving, and an item on air is
  never replaced under it: a new release is a new item, and the operator picks when to swap. Rolling back is picking the release before.
- **Done:** **PlayMap's optimise worker takes an image sequence as a source** and makes its own HAP Alpha file. Patterns therefore needs no video
  encoder: it ships none, and PlayMap has its own.
- **An optional watched folder** only stages. A half-copied package waits until its manifest and hashes are whole.
- **Proof:** the paper's P1 and P2: a package made on one machine opens on another with no relinking; the alpha edge is right over three colours in both apps; a
  tampered file is refused by name; playback at rate is a lab line (E4), not claimed.

### E16. Web video that plays smoothly
Asked by the owner on 2026-12-22 ("YouTube playback is still poor"). The full weighing, and what PlayMap's player lends, is Patterns'
`docs/WEB-VIDEO.md` §7.
1. **Done, Patterns Round 102:** a reused buffer drew an older picture on a graphics card, and a page lost its full-rate frames as it opened its
   next document. Both are measured on a Linux bench, neither on the show laptop.
2. **Next, small:** late, dropped and repeated frames counted for each clip; a clip's frames chosen by the show clock; the next playlist item
   opened early. All three help clips and streams, and the first decides whether FFmpeg beside libVLC is ever worth its size.
3. **The stream route:** the resolver's new need (Deno) checked and named on the desk, a dated tool said plainly, the page as the fallback. The
   operator's choice per item: YouTube's terms allow its embedded player and restrict other access without permission.
4. **A trial, only if pages are still not smooth:** WebView2 captured on the card, on a Windows machine with a GPU. **Pass:** 60 pictures a second at
   1080p for ten minutes.

### E17. IMAG
Asked by the owner on 2026-12-22. Patterns' `docs/PLAYER-RESEARCH.md` §9 holds the estimate: about 75 to 115 ms from stage to screen with its
low-latency and direct-output ticks, 175 to 215 without, none of it measured.
1. **Measure first:** `docs/QUALIFICATION.md` §2 on the show laptop with a real card, a phone at 240 frames a second counting the whole chain.
2. **Patterns' own capture (Media Foundation)** only if the reading says the app's share matters: on paper it saves about 6 ms.
3. **PlayMap** has the better design (about 1.5 to 2.5 frames from the card to the scan-out) and has not built it: round 3's wp3-capture. Until then a
   capture card on its air most likely does not open. IMAG is Patterns' job today.

### E18. Output timing by hand
Asked by the owner on 2026-12-22: where the hardware gives no control, is a fine timing adjustment useful? Yes, for one of three faults.

| What is seen | A hand trim | What mends it |
|---|---|---|
| Two screens a frame or more apart (one display is slower) | **Yes**, in whole refreshes | the delay below |
| Two screens less than a refresh apart, or slowly slipping past each other | No: each display shows a picture only at its own refresh, so a delay moves it by whole refreshes, and a fixed one goes stale | hardware lock (PlayMap's wp3-framelock), or one clock feeding every display |
| A tear across one picture | No | that output's own wait for its refresh |

**Today.** PlayMap has the delay: each output's input lag in milliseconds (`Output.LatencyMs`, 0 to 500) holds the faster outputs back whole frames, and
STATE says what is left over (`latencyResidualMs`, half a frame at most). It has no way to set it by eye. Patterns delays sound by output and has
SYNC CHECK's flash, but no picture delay.
1. **PlayMap:** a setting mode on the desk. A bar sweeps across every output with frame numbers; a person presses one frame earlier or later until they
   agree, or films it and types the two numbers. Beside it, the measured phase and the next slip, with an amber line where only hardware can help.
2. **Patterns:** the same delay per screen, 0 to 8 frames, off by default. It costs memory for each held frame and adds latency, so a screen
   carrying IMAG (E17) is never the one held back without a warning.
3. **Proof:** the delay in frames on the test clock in both apps; by eye and phone camera on two unlike displays (a lab line).

### Later, each on its own evidence
- **A flash warning** over rendered clips using EA's IRIS library: a warning before doors, never a certificate. Its licence file was not found at the usual path, so that is checked first.
- **Brand import** from a design-tokens file (the W3C community group's 2025.10 format): colours and type sizes only.
- **A stage kit:** walls, screens and lecterns to size as glTF, for `SURVEY IMPORT` and E12.
- **Seamless loops and moving backgrounds** from Patterns' existing generators, through E7's tool.

## 5. Where evidence comes from

| Question | Use | It does not show |
|---|---|---|
| Logic, wire, recovery between apps | The interop lane | Windows, a real switch or venue network |
| Windows, shaders, packaging | The Windows CI jobs | A GPU, displays, timing |
| GPU cost, present mode, the desk in front | E4 on the show laptop | Other vendors' hardware |
| Which frame each display showed | E6 with a capture card or camera | Sub-frame timing |
| Light, colour, alignment | Two projectors and a camera (L24) | Another venue |

**AWS is not the default lab.** The saved design's two guests have 2 processors and no GPU each: they would measure software drawing
(Annex B), and a VPC does not carry ordinary LAN broadcast, which the interop lane's bridge does. It stays an option for one question, two real
Windows machines on a network, if a second machine is not to hand. A hosted GPU runner costs $0.102 a minute for Windows by GitHub's published
price; whether this account may use one was not checked. Any spending is the owner's.

## 6. Declined

- Diligent as a third backend or a viewer, and both projects named Prisma: the renderer is decided, prisma-engine is a personal showcase,
  and prisma-render calls itself experimental and runs on Windows only through WSL 2.
- A Lottie runtime (Skottie or ThorVG) inside the apps: revisit only if a client supplies Lottie files.
- A separate Asset Studio application for now (O8), a private recipe format, a plugin framework, a second truth for the show.
- Rive: its C# runtime's sample apps are UWP, no offline render was found, and its editor's exports are a paid plan.
- Projector models learned by Gaussian splatting: research to watch, not a unit.

## 7. The first joined-up milestone

The proposal's awards evening, narrowed: a title and two people from E7, delivered as an E8 package and taken in by E15, a two-second numbered clip with E6's strip, one
3072 × 3072 wall. Import without relinking; one GO from the desk advances once; a Stagewatch timer and one hall message arrive; the PlayMap
desk is closed and reopened with the picture unbroken by the strip's own count. Every hardware guarantee not tested is listed as such.

## 8. What this plan does not know

No figure here comes from a GPU, a display or an operator. Annex C ran on Linux with software drawing, not on Windows. Sizes are judgements. The branches' merge results are not built. OGraf in the
browser engine Patterns uses is read as likely and not tried. The scanner's decoder was read for E6 and is not reused (§4, E6).

## 9. Sources (read 2026-12-22)

- OGraf specification and licence: https://github.com/ebu/ograf
- MVR specification: https://github.com/mvrdevelopment/spec/blob/main/mvr-spec.md
- PresentMon console: https://github.com/GameTechDev/PresentMon/blob/main/README-ConsoleApplication.md
- Virtual Display Driver: https://github.com/VirtualDrivers/Virtual-Display-Driver
- prisma-render at the proposal's pin (`docs/setup.md`): https://github.com/Mdx2025/prisma-render/tree/593d62b9e20330ead7118335a6d7ab8a62b76384
- prisma-engine: https://github.com/deni2312/prisma-engine
- OGraf Studio: https://ografstudio.org/ and Eyevinn's ograf-editor: https://github.com/Eyevinn/ograf-editor
- IRIS (flash analysis): https://github.com/electronicarts/IRIS
- SharpGLTF and its licence: https://github.com/vpenades/SharpGLTF
- GitHub runner prices: https://docs.github.com/en/billing/reference/actions-runner-pricing
- From search results only, not opened: Blender's Python module (https://pypi.org/project/bpy/), Resolume 7.26
  (https://resolume.com/forum/viewtopic.php?p=109039), GS-ProCams (https://arxiv.org/abs/2412.11762), MadMapper 6's timeline,
  Canva's export API (https://www.canva.dev/docs/connect/api-reference/exports/create-design-export-job/), design tokens 2025.10
  (https://www.w3.org/community/design-tokens/2025/10/28/design-tokens-specification-reaches-first-stable-version/), Rive (https://github.com/rive-app/rive-sharp).

---

## 10. Checks that fit the change (adopted 2026-12-22)

The owner asked whether small fixes need every suite. **They do not, if CI keeps running everything.** Measured on this bench and in CI on 2026-12-22:
PlayMap's suites take 2 m 10 s (Core), 1 m 9 s (Render), 9 m 40 s (Engine), 1 m 55 s (App) and 54 s (Net), and a push to it 15 to 23 minutes of CI
whatever changed. Patterns' push takes about 30 minutes, nearly all of it the App suite; its Core and Rendering suites take 13 and 17 s.

| Change | Before the commit | Before `main`, a round's close or a release |
|---|---|---|
| Papers and words | the tests that read that paper | nothing more |
| A tool or CI script | that tool's build and its self-check | nothing more |
| A small fix inside one project | the build, the touched classes' tests, that project's suite | every suite |
| Shared code: the core, the wire, rendering, threads, settings on disk | every suite that can reach it | every suite |

- CI runs every suite on every push, as now (Stagewatch's runs by hand on a working branch), and is read before anything goes onto `main`. A red run is mended before the next unit.
- Small commits are pushed together. No test is skipped, disabled or weakened, and a fault found by CI alone earns a local test.
- **Not proposed:** leaving CI out for papers. It saves machine time, not waiting time, and some papers are held to the code by tests.
- The owner said yes on 2026-12-22. The rule is in the briefs of Patterns, PlayMap and Stagewatch, which now hold it. AGMessage's brief is its own
  session's: it still asks for `npm run check` and the browser smoke before every commit.

# Annex A. E1's brief: the heartbeat with no round trip

From the read-only design check of 2026-11-22 on Mapper `990847f3` (two readers and a judge). Its working notes were in a session's scratch folder
and are gone; this annex is what is kept.

**Why not answer HEALTH from a snapshot, as first approved.** The control lane's tick is posted by a pool timer (`EngineCore.cs` 159), so
the snapshot stops exactly when the pool is held. A door that works is a new loopback listener: a second exception to the bind rule, one slot
a silent local client can hold, and a possible disk look inside `HealthNow` (`MediaBackend.Readiness`). A route on the shared port exists but
changes how every wire connection starts.

**An older gap it closes for the supervisor:** a node bound to a LAN address listens only there, while the supervisor asks 127.0.0.1, so
the freeze rule could never arm. The armed pre-install check has the same gap and needs its own row; this unit does not mend it.

**Nothing is at risk today:** the freeze rule is inactive while HEALTH carries no shown frames or GPU phase.

**The design**
- The supervisor makes one small pagefile-backed shared section per engine start, named from the same drawn digits as that start's stop event,
  with an access list like it: the show user maps it to write, SYSTEM and administrators read, nobody may change the list.
- The engine opens it from its `--stop-event` name and checks the owner.
- The render thread writes one 64-byte record at the end of each frame under a sequence word, allocating nothing and waiting on nothing:
  process id, system-counter stamp, frames, the sum of shown frames over open outputs, the stamp of its last change, the open count, the GPU
  phase and epoch.
- The supervisor reads it each step with no request and no deadline. Shown frames standing still is judged against the stale time, the record's age
  against the silent time. A step that ran late decides nothing.

**The leave**
- New `src/PlayMap.Core/Machine/EngineBeat.cs` (layout, single writer, a reader of at most four tries); `SupervisorNames.cs`.
- `src/PlayMap.Render/Engine/RenderEngine.cs`, `src/PlayMap.Engine/Rendering/RenderHost.cs`, `src/PlayMap.Engine/Host/EngineEntry.cs`: owned by
  round 3 packages, so through the amendment lane (round 3 PLAN §5.7), said in the commit.
- `src/PlayMap.Supervisor/Windows/SupervisorHost.cs`, `Native.cs`, `Policy/SupervisorCore.cs`, `SupervisorPolicy.cs`; the words in
  `InstallFacts.cs` and `InstallPreflight.cs`.
- Papers: the installer design §5, `INSTALL.md`, `ROADMAP.md`, round 3 PLAN, the stability design §4, `docs/wire/install.md`, `ARCHITECTURE.md`,
  `PLATFORM.md`, `CARRYOVER.md`.

**The tests**
- Core: layout, round trip, an odd sequence reads "not seen", wrap, a bounded two-thread torn-read test.
- Supervisor policy on the manual clock (about 12 rewritten): still frames stop, moving frames never do, a silent record stops, closed outputs or no
  record never do, a hold followed by a fresh record stops nothing.
- Windows only: the access list, a foreign owner refused, the engine opening and refusing the section.
- The fence: every pool worker held, the record still advances for 2 s; it must fail when the write is moved to the pool. The render loop's
  allocation fence stays flat.

**Stop and ask if** it needs a listener, port, pipe or verb; the section cannot be made with that access list by documented calls; the owner cannot
be read; or the render loop allocates.

**Known limits:** the system counter through sleep is unmeasured; a dead render loop writes "unknown" and is not restarted, as today; any
process of the show user can forge the record, the same trust as HEALTH today.

# Annex B. Runs 510 and 511: what the node's process class costs

The fourth `prioritycost` dispatch, on Mapper `990847f3` (Actions run 44985717411), checked by two readers and an adversarial check. The
working notes are gone; the raw artifact stays on GitHub until 2027-02-20. A hosted Windows Server VM: 4 logical processors on 2 cores, no GPU,
two legs a kind.

| Beside a Normal process that alone misses 0 of 1200 frames | Node's processors | The Normal process |
|---|---|---|
| Node at HIGH | 3.83, 3.84 of 4 | finished 17 and 29 of 1200 frames |
| Node at NORMAL | 3.22, 3.24 | missed 262 and 285 of 1200 (22 to 24 %) |
| Node at NORMAL and a 4-thread Normal burner | 1.62, 1.66 | missed about 47 % |
| Node at HIGH and that burner | no window: the leg broke both times | finished 27 and 13 of 1200 in its own window |

- **The load is mostly drawing.** Four unnamed threads, one per logical processor, took 87 to 89 % of the HIGH node's time; read as Mesa's software
  rasteriser, not proven. The node saturated from its start, on its test card, before any clip. HAP work took 0.28 to 0.38 of a processor.
- **Starting is starved too:** a Normal process beside the HIGH node took 16 to 22 s to its first line in three of four tries, the burner 24 and
  35 s. That late burner is why the job was red; its written rules did not name the case.
- **The probe's sampler distorts legs with one processor free:** raised to High, it takes that processor. Those legs must not be set beside
  run 502's. It wrote no row in 8 of 34 legs and only late rows in 3.
- **It cannot say** what a node costs with a GPU, decoding at full rate, or with the desk in front on Windows 11. It does not decide the default class.

**Run 511** (Actions run 51165848096 on `16aca4a1`, the probe mended by E3; the same kind of machine) agrees, and fills the gap:

| Beside a Normal process that alone misses 0 of 1200 frames | Node's processors | The Normal process |
|---|---|---|
| Node at HIGH | 3.83, 3.85 of 4 | finished 35 and 38 of 1200 frames |
| Node at NORMAL | 3.00, 3.28 | missed 326 and 229 of 1200 (27 and 19 %) |
| Node at NORMAL and a 4-thread Normal burner | 1.36, 1.76 | missed 378 of 710 and 476 of 1013 (53 and 47 %) |
| Node at HIGH and that burner | 3.80, 3.83 | finished 15 of 1118 and 14 of 1200 |

- The four threads are Mesa's, read by module: about 88 % of the HIGH node's time. HIGH bought the node about one picture a second (6.8 to 7.1
  against 5.3 to 6.0). E2 stops a node claiming HIGH there.
- The sampler wrote through the whole job for less than a tenth of a processor, and no burner was late. It still cannot say what run 510 could not.

# Annex C. The trial behind E7 and E13

A 23-line throwaway program, 2026-12-22, on a copy of Patterns `d7ef79a`: `Patterns.Core` and `Patterns.Rendering` unchanged, SkiaSharp 3.116.1, .NET SDK 10.0.404,
Linux, 4 processors, software drawing, one thread. Nothing of it is committed.

| Asked | Result |
|---|---|
| Do the libraries draw a lower third with no desk? | Yes, onto a transparent bitmap, with `LowerThirdLibrary` reading the paper's CSV |
| Is a frame the same when sought directly and when played in order? | Yes, pixel for pixel, for frames 12 and 60 of all ten presets, the particle and fractal ones included |
| The paper's fixture: two people, 1920 × 1080 and 3072 × 3072, 100 frames at 50 fps | 400 RGBA PNG files, right sizes, 21.7 s, of which 16.3 s was PNG encoding; 53 MB against 9.2 GB raw |
| Can such a sequence become a clip with alpha? | FFmpeg made HAP Alpha (10.5 MB), ProRes 4444 (8.5 MB) and QuickTime Animation (4.1 MB) files of 100 frames at 50 fps; none was played in PlayMap or Patterns |
| Names in the built-in font | Latin with accents and Vietnamese draw. Arabic, Hebrew, Hindi and Chinese draw as empty boxes. A 78-character name overruns its bar |
| Arabic in a font that has the letters | Drawn as Patterns draws text: letters unjoined, in the wrong order. Through HarfBuzz: right |

**Not shown by it:** Windows, a live output beside the export, the square wall's layout (the same design was used at both sizes), photographs or clips inside a design.
