using System.IO;
using System.Net.WebSockets;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Stagewatch.App;
using Stagewatch.App.ViewModels;
using Stagewatch.Core;
using Stagewatch.Licensing;

namespace UiSmoke;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var outDir = args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "sw-uismoke");
        Directory.CreateDirectory(outDir);
        App.Hosted = true;   // the harness owns startup: never touch (or wake) a Stagewatch running on this PC
        var app = new App();
        app.InitializeComponent();
        app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        var code = Body(outDir, args.Length > 1 ? args[1] : "");
        Environment.Exit(code);
        return code;
    }

    private static int Body(string outDir, string only)
    {
        var failures = 0;

        var settingsPath = Path.Combine(outDir, "settings.json");
        if (File.Exists(settingsPath)) File.Delete(settingsPath);
        var store = new SettingsStore(settingsPath);
        store.Update(s => { s.Remote.WebPort = 19924; s.Remote.WebBindAll = false; s.Remote.Https = false; /* no certificate in the real AppData */ s.Companion.Enabled = false; s.Remote.OscEnabled = false; });
        var license = LicenseStatus.Trial(TimeSpan.FromDays(10));
        typeof(App).GetProperty("SettingsStore")!.SetValue(null, store);
        typeof(App).GetProperty("License")!.SetValue(null, license);

        void Shot(Window w, string name, Action<Window>? before = null)
        {
            try
            {
                w.WindowStartupLocation = WindowStartupLocation.Manual;
                w.Left = -30000; w.Top = 0; w.ShowInTaskbar = false; w.ShowActivated = false;
                w.Show();
                before?.Invoke(w);
                Pump(600);
                var content = (FrameworkElement)w;
                var width = (int)Math.Max(1, content.ActualWidth); var height = (int)Math.Max(1, content.ActualHeight);
                var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
                var bg = new DrawingVisual();
                using (var dc = bg.RenderOpen()) dc.DrawRectangle(w.Background, null, new Rect(0, 0, width, height));
                rtb.Render(bg);
                rtb.Render((Visual)VisualTreeHelper.GetChild(w, 0));
                var enc = new PngBitmapEncoder();
                enc.Frames.Add(BitmapFrame.Create(rtb));
                using var fs = File.Create(Path.Combine(outDir, name + ".png"));
                enc.Save(fs);
                Console.WriteLine($"OK   {name} ({width}x{height})");
            }
            catch (Exception ex) { failures++; Console.WriteLine($"FAIL {name}: {ex}"); }
            finally { try { w.Hide(); } catch { } }
        }

        // A window rendered to a PNG as it is (already shown, off-screen).
        void Save(Window w, string name)
        {
            Pump(300);
            var width = (int)Math.Max(1, w.ActualWidth); var height = (int)Math.Max(1, w.ActualHeight);
            var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            var bg = new DrawingVisual();
            using (var dc = bg.RenderOpen()) dc.DrawRectangle(w.Background, null, new Rect(0, 0, width, height));
            rtb.Render(bg);
            rtb.Render((Visual)VisualTreeHelper.GetChild(w, 0));
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using var fs = File.Create(Path.Combine(outDir, name + ".png"));
            enc.Save(fs);
            Console.WriteLine($"OK   {name} ({width}x{height})");
        }
        void Expect(bool ok, string what) { Console.WriteLine((ok ? "OK   " : "FAIL ") + what); if (!ok) failures++; }

        if (only == "panels")
        {
            // Draggable panels and ALL GO, on the real main window (off-screen).
            try
            {
                var main = new MainWindow();
                var vm = (MainViewModel)main.DataContext;
                Shot(main, "panels-main", w =>
                {
                    w.Width = 1500; w.Height = 950;
                    Pump(400);
                    var dock = (PanelDock)typeof(MainWindow).GetField("_dock", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(w)!;
                    var tabs = (TabControl)w.FindName("SideTabs");
                    var sideCol = (ColumnDefinition)w.FindName("SideCol");
                    var cuesTab = (TabItem)w.FindName("TabCues");
                    Expect(tabs.Items.Count == 6, $"six panels docked to start ({tabs.Items.Count})");

                    // Stand two departments by, then tear the Cues panel out into its own window.
                    Run(vm, "signal standby Lighting LX_12");
                    Run(vm, "signal standby Sound SQ_4");
                    Pump(500);
                    var lx = vm.DepartmentRows.FirstOrDefault(r => r.Name == "Lighting");
                    Expect(vm.StandingByCount == 2 && lx is { StandingBy: true, State: "STANDBY" } && vm.AllGoText.Contains("(2)"),
                           $"two departments standing by, shown on their rows ({vm.StandingByCount}, {lx?.State}, {vm.AllGoText})");
                    dock.PopOut("cues");
                    Pump(500);
                    var panel = Application.Current.Windows.OfType<PanelWindow>().SingleOrDefault();
                    Expect(panel is { PanelId: "cues" } && !tabs.Items.Contains(cuesTab) && tabs.Items.Count == 5 && vm.Settings.Panels.Floating.Any(f => f.Id == "cues"),
                           "Cues & Q&A pops out into its own window (and the layout remembers)");
                    if (panel is not null)
                    {
                        panel.Width = 440; panel.Height = 760;
                        Save(panel, "panel-cues-standing-by");
                    }
                    Run(vm, "signal go all");
                    Pump(500);
                    var gos = vm.Snapshots.Latest.Signals.Where(g => g.Kind == SignalKind.Go).Select(g => g.Target + " " + g.Text).ToList();
                    Expect(vm.StandingByCount == 0 && gos.Count == 2 && gos.Contains("Lighting LX_12") && gos.Contains("Sound SQ_4") && lx!.Gone,
                           $"ALL GO fires every department standing by with its cue ({string.Join(", ", gos)})");
                    if (panel is not null) Save(panel, "panel-cues-all-go");

                    // Reorder, dock back where it was, fold the column away with everything out.
                    dock.Nudge("timers", -10);
                    Expect(((tabs.Items[0] as TabItem)?.Name) == "TabAux" && vm.Settings.Panels.Order[0] == "timers", "a panel moves along the strip, and the order is saved");
                    dock.Dock("cues");
                    Pump(300);
                    Expect(tabs.Items.Count == 6 && tabs.SelectedItem == cuesTab && !Application.Current.Windows.OfType<PanelWindow>().Any() && vm.Settings.Panels.Floating.Count == 0,
                           "docking puts the panel back in the strip and closes its window");
                    foreach (var id in PanelLayout.Default) dock.PopOut(id);
                    Pump(500);
                    Expect(tabs.Items.Count == 0 && sideCol.ActualWidth < 1 && Application.Current.Windows.OfType<PanelWindow>().Count() == 6,
                           $"with every panel out, the timer gets the whole window (side column {sideCol.ActualWidth:0})");
                    Save(w, "panels-all-out");
                    dock.Reset();
                    Pump(300);
                    Expect(tabs.Items.Count == 6 && sideCol.ActualWidth > 299 && !Application.Current.Windows.OfType<PanelWindow>().Any(), "reset docks everything at the standard width");

                    // A saved layout comes back as it was left (what a restart does).
                    App.SettingsStore.Update(s => { PanelLayout.Move(s.Panels, "running", 0); PanelLayout.Float(s.Panels, "producer", -30000, 0, 420, 700); s.Panels.SideWidth = 480; });
                    dock.Restore();
                    Pump(400);
                    Expect((tabs.Items[0] as TabItem)?.Name == "TabRunning" && Application.Current.Windows.OfType<PanelWindow>().Any(p => p.PanelId == "producer")
                           && Math.Abs(sideCol.ActualWidth - 480) < 2, $"a saved layout is restored (first {(tabs.Items[0] as TabItem)?.Name}, width {sideCol.ActualWidth:0})");
                    dock.Reset();

                    // Show network: another app posts its context; Producer lists it with its light, headline and problems.
                    var agm = "{\"v\":1,\"node\":{\"t\":\"messenger\",\"id\":\"agm01\",\"name\":\"AGM backchannel\"},\"light\":\"amber\",\"headline\":\"Board room live · 2 action prompts open\"," +
                              "\"items\":[{\"id\":\"prompts\",\"kind\":\"prompts\",\"label\":\"Action prompts\",\"light\":\"amber\",\"state\":\"2 waiting for the chair\"}]}";
                    var pat = "{\"v\":1,\"node\":{\"t\":\"patterns\",\"id\":\"9f8e7d6c\",\"name\":\"Patterns FOH\"},\"light\":\"red\",\"headline\":\"14 things · 1 red — Projector 1 MISMATCH\"," +
                              "\"items\":[{\"id\":\"screen:1\",\"kind\":\"screen\",\"label\":\"Projector 1\",\"light\":\"red\",\"state\":\"MISMATCH: carries 1080p60 against a 50 contract\"}]}";
                    Expect(vm.AcceptPeerContext(agm, "10.0.0.7", NodeCredential.None) is (200, null, NodeProof.None) && vm.AcceptPeerContext(pat, "10.0.0.5", NodeCredential.None) is (200, null, NodeProof.None),
                           "two show apps post their context (held unverified: no credential names them)");
                    Pump(1600);
                    Expect(vm.PeerRows.Any(r => r is { Name: "Patterns FOH", Kind: "Patterns", Light: "red" }) && vm.PeerRows.Any(r => r is { Name: "AGM backchannel", Light: "amber" }) && vm.ContextJson() is { } ctx && ctx.Contains("AGM backchannel"),
                           $"Producer lists them, and this Stagewatch's context names them ({vm.PeerRows.Count})");
                    Expect(vm.PeerRows.Where(r => r.Name is "Patterns FOH" or "AGM backchannel").ToList() is { Count: 2 } posted
                           && posted.All(r => r is { Mark: "○", LinkLine: "posts its context unverified, so it sets no risk · not linked on /ws", KeyId: "", NodeId.Length: > 0 })
                           && vm.ContextJson() is { } ctxRows && ctxRows.Contains("\"link\":\"\",\"verified\":\"none\",\"collects\":false}", StringComparison.Ordinal),
                           "each row says what proves it (○ unverified, a shape beside the light) and how it reaches this Stagewatch; the context says the same");

                    // A key of its own: ✓, and "Revoke its key…" has the key to revoke. The same key pasted into a second install, and
                    // a node key on a socket that names no id, are rows apart: ○, no key to revoke, and the refused one can be given a key.
                    var patSecret = vm.CreateApiKey("Patterns FOH", ApiKeyScope.Node);
                    var patKey = vm.ApiKeys.SingleOrDefault(k => k.Name == "Patterns FOH")?.Id ?? "";
                    Expect(patSecret is not null && vm.AcceptPeerContext(pat, "10.0.0.5", NodeCredential.Key(patKey)) is (200, null, NodeProof.Key),
                           "Patterns posts again with a node key of its own");
                    Pump(1600);
                    Expect(vm.PeerRows.SingleOrDefault(r => r.Id == "9f8e7d6c") is { Mark: "✓", Apart: false, RefusalOnly: false } keyedRow && keyedRow.KeyId == patKey
                           && keyedRow.LinkLine == "posts its context with key 'Patterns FOH' · not linked on /ws" && keyedRow.MarkTip == ShowNetwork.MarkWords("key"),
                           "a key of its own: ✓, what proves it in words, and the key Revoke would revoke");

                    // The desk's door (Show Bus §11, a person's line): Patterns posts its verbs under its own key. Its row's right-click
                    // offers a line, its quick verbs and its verbs — a line greyed with why while Patterns is not asking this desk for its
                    // approved lines. The send dialog shows the risk of the form that takes the line as it is typed, and Send is live only
                    // once the send would take the line. Nothing is sent here.
                    var patVerbs = pat[..^1] + ",\"commands\":[{\"verb\":\"EYE | EYE NEXT\",\"risk\":\"low\",\"words\":\"the God's Eye\"},"
                                   + "{\"verb\":\"CUE GO <cue>\",\"risk\":\"review\",\"words\":\"runs a cue\"},{\"verb\":\"VIDEO PLAY | PAUSE\",\"risk\":\"high\",\"words\":\"the clip on air\"}]}";
                    Expect(vm.AcceptPeerContext(patVerbs, "10.0.0.5", NodeCredential.Key(patKey)) is (200, null, NodeProof.Key), "Patterns posts its verbs under its own key");
                    Pump(1600);
                    const string notAsking = "has not asked this desk for approved lines";
                    var doorRow = vm.PeerRows.SingleOrDefault(r => r.Id == "9f8e7d6c");
                    var doorItems = doorRow is null ? new List<MenuItem>() : main.ActionsFor("show-network", new Border { DataContext = doorRow }).OfType<MenuItem>().ToList();
                    var doorMenu = doorItems.Select(m => m.Header as string ?? "").ToList();
                    Expect(doorRow is { Verified: true, Collects: false } && doorRow.SendBlocked.Contains(notAsking, StringComparison.Ordinal)
                           && doorMenu.Take(4).SequenceEqual(new[] { "Send a line to Patterns FOH…", "CUE GO <cue>… (review)", "Its verbs…", "Copy its headline" })
                           && doorItems[0] is { IsEnabled: false, ToolTip: string whySend } && whySend == doorRow.SendBlocked
                           && doorItems[1] is { IsEnabled: false, ToolTip: string whyQuick } && whyQuick == whySend && doorItems[2].IsEnabled && doorItems[3].IsEnabled,
                           $"the row's right-click: a line and its quick verb greyed with why while the app is not asking for its lines; its verbs and headline live ({string.Join(", ", doorMenu)})");
                    var dialog = new SendLineWindow(vm, "9f8e7d6c", "Patterns FOH", "", verbs: false)
                    {
                        Owner = w, WindowStartupLocation = WindowStartupLocation.Manual, Left = -30000, Top = 0, ShowActivated = false,
                    };
                    dialog.Show();
                    Pump(300);
                    var lineBox = (TextBox)dialog.FindName("LineBox");
                    var riskText = (TextBlock)dialog.FindName("RiskText");
                    var sendButton = (Button)dialog.FindName("SendButton");
                    var whyText = (TextBlock)dialog.FindName("WhyText");
                    var allForms = dialog.Shown?.Forms.Count ?? 0;
                    string Chip(string line) { lineBox.Text = line; Pump(30); return riskText.Text; }
                    var chips = new[] { "EYE", "eye next", "CUE GO 3", "VIDEO PLAY", "VIDEO STOP" }.Select(Chip).ToList();
                    var videoChip = Chip("VIDEO");
                    var typedForms = dialog.Shown?.Forms.Select(f => f.Form).ToList() ?? new List<string>();
                    Chip("CUE GO 3");
                    var heldSend = !sendButton.IsEnabled && whyText.Text.Contains(notAsking, StringComparison.Ordinal) && dialog.Shown is { Risk: "review", Form: "CUE GO <cue>" };
                    Expect(allForms == 5 && chips.SequenceEqual(new[] { "LOW", "LOW", "REVIEW", "HIGH", "NOT LISTED" }) && videoChip == "NOT LISTED"
                           && typedForms.SequenceEqual(new[] { "VIDEO PLAY", "VIDEO PAUSE" }) && heldSend,
                           $"the send dialog's risk chip follows typing, its forms follow the typed words, and Send is grey with why while the app is not asking ({string.Join("/", chips)}; {whyText.Text})");
                    var patAsked = vm.CollectApproved("9f8e7d6c", NodeCredential.Key(patKey));
                    Pump(1300);
                    Expect(patAsked.Status == 200 && sendButton.IsEnabled && whyText.Text.Length == 0 && doorRow is { Collects: true, SendBlocked: "" }
                           && main.ActionsFor("show-network", new Border { DataContext = doorRow }).OfType<MenuItem>().First().IsEnabled,
                           $"once the app asks for its lines, Send and the row's Send a line are live ({patAsked.Status}; {whyText.Text})");
                    Chip("VIDEO STOP");
                    Expect(!sendButton.IsEnabled && whyText.Text == "Patterns FOH does not list 'VIDEO STOP' — see its verbs",
                           $"a line no form lists keeps Send grey, in the send's own words ({whyText.Text})");
                    // The box cuts nothing: a line over the cap reaches the service whole, which refuses it in words, never a shorter line.
                    var overLong = "CUE GO " + new string('3', LineFence.MaxChars);
                    var overChip = Chip(overLong);
                    Expect(lineBox.Text.Length == overLong.Length && !sendButton.IsEnabled && whyText.Text == LineFence.TooLong && overChip.Length == 0,
                           $"a line over {LineFence.MaxChars} characters stays whole in the box, Send grey with the length refusal and no chip ({lineBox.Text.Length}; {whyText.Text}; '{overChip}')");
                    dialog.Close();
                    var oldSecret = vm.CreateApiKey("Old AGMessage", ApiKeyScope.Node);
                    var port = vm.WebPort ?? 19924;
                    using var twin = new ClientWebSocket();
                    twin.Options.SetRequestHeader("Authorization", "Bearer " + patSecret);
                    using var legacy = new ClientWebSocket();
                    legacy.Options.SetRequestHeader("Authorization", "Bearer " + oldSecret);
                    var linked = Await(twin.ConnectAsync(new Uri($"ws://127.0.0.1:{port}/ws?node=9f8e7d6d&t=patterns"), CancellationToken.None), 5000)
                                 && Await(legacy.ConnectAsync(new Uri($"ws://127.0.0.1:{port}/ws?cid=legacy01&page=/patterns"), CancellationToken.None), 5000);
                    Pump(1600);
                    var twinRow = vm.PeerRows.SingleOrDefault(r => r.Id == "9f8e7d6d");
                    var keyRow = vm.PeerRows.SingleOrDefault(r => r.Name == "Key 'Old AGMessage'");
                    Expect(linked && twinRow is { Apart: true, Mark: "○", Name: "Patterns 9f8e7d6d", NodeId: "9f8e7d6d", KeyId: "", MakeKeyLabel: "Make a key for Patterns" }
                           && twinRow.Headline == ShowNetwork.ApartUnproven && twinRow.LinkLine.Contains("unverified: this key speaks for patterns 9f8e7d6c", StringComparison.Ordinal),
                           $"a key two installs share: the second is a row apart, ○, and can be given a key of its own ({twinRow?.LinkLine})");
                    Expect(keyRow is { Apart: true, Mark: "○", NodeId: "", KeyId: "", MakeKeyLabel: "" } && keyRow.Headline == ShowNetwork.ApartNoId
                           && vm.ShowNetworkLine.Contains("· 2 unverified on /ws", StringComparison.Ordinal) && vm.ContextJson() is { } apartCtx
                           && PeerIds(apartCtx) is var peerIds && peerIds.Contains("9f8e7d6c") && !peerIds.Contains("9f8e7d6d") && !peerIds.Any(id => id.StartsWith("key:", StringComparison.Ordinal)),
                           $"a node key that names no id is a row of its own with no node id to copy; the headline counts both, and the context lists neither ({vm.ShowNetworkLine})");

                    // The bindings are kept: Patterns' first use is saved on its key and journalled; Settings' row says what it
                    // speaks for and what it was refused for. Letting the old key speak for the second install (the row's
                    // right-click, the same rebind as Settings) saves both, journals the operator's choice, and the row's
                    // right-click offers what the buttons do.
                    var patSaved = vm.Settings.Remote.ApiKeys.SingleOrDefault(k => k.Id == patKey);
                    Expect(patSaved is { Node: "9f8e7d6c", NodeKind: "patterns" } && vm.ContextJson() is { } boundCtx
                           && RecentLines(boundCtx).Any(l => l.EndsWith("API key 'Patterns FOH' now speaks for patterns 9f8e7d6c (first use)", StringComparison.Ordinal)),
                           $"a key's first use is saved on the key (a restart keeps it) and journalled ({patSaved?.Node} {patSaved?.NodeKind})");
                    Expect(vm.ApiKeyBindingLine(patKey).StartsWith("speaks for patterns 9f8e7d6c · refused for patterns 9f8e7d6d ", StringComparison.Ordinal),
                           $"Settings: the key's row says what it speaks for and what it was refused for ({vm.ApiKeyBindingLine(patKey)})");
                    var oldKey = vm.ApiKeys.SingleOrDefault(k => k.Name == "Old AGMessage")?.Id ?? "";
                    var twinItems = twinRow is null ? new List<MenuItem>() : main.ActionsFor("show-network", new Border { DataContext = twinRow }).OfType<MenuItem>().ToList();
                    var menu = twinItems.Select(m => m.Header as string ?? "").ToList();
                    Expect(menu.Count == 8 && menu[0].StartsWith("Send a line to ", StringComparison.Ordinal) && menu[0].EndsWith('…')
                           && menu.Skip(1).SequenceEqual(new[] { "Its verbs…", "Copy its headline", "Copy node id", "Make a key for Patterns", "Let a key speak for this node…", "Revoke its key…", "Grant a window" })
                           && twinItems[^1] is { IsEnabled: false, ToolTip: string grantWhy } && grantWhy.Length > 0
                           && twinItems.Take(2).All(m => m is { IsEnabled: false, ToolTip: string twinWhy } && twinWhy.Length > 0),
                           $"the row's right-click offers the desk's door first — greyed with why for a row nothing verifies — then its button's action and the rebind ({string.Join(", ", menu)})");
                    var keyChoices = twinRow is null ? Array.Empty<KeyChoice>() : vm.KeyChoicesFor(twinRow);
                    Expect(keyChoices.Count == 2 && keyChoices[0].KeyId == patKey && keyChoices[0].Label.Contains("refused for this node", StringComparison.Ordinal)
                           && keyChoices[0].Label.EndsWith("speaks for patterns 9f8e7d6c now, and would stop", StringComparison.Ordinal)
                           && keyChoices[1].KeyId == oldKey && keyChoices[1].Label.EndsWith("speaks for no node yet", StringComparison.Ordinal),
                           $"Let a key speak for this node… lists the key refused for it first, saying what each speaks for now ({string.Join(" | ", keyChoices.Select(c => c.Label))})");
                    var (rebound, rebindWords) = twinRow is null ? (false, "") : vm.LetKeySpeakForPeer(twinRow, oldKey);
                    Pump(1600);
                    var oldSaved = vm.Settings.Remote.ApiKeys.SingleOrDefault(k => k.Id == oldKey);
                    Expect(rebound && rebindWords == "API key 'Old AGMessage' now speaks for patterns 9f8e7d6d (the operator's choice; it spoke for no node)"
                           && oldSaved is { Node: "9f8e7d6d", NodeKind: "patterns" } && vm.ApiKeyBindingLine(oldKey) == "speaks for patterns 9f8e7d6d"
                           && vm.ContextJson() is { } reboundCtx && RecentLines(reboundCtx).Any(l => l.EndsWith(rebindWords, StringComparison.Ordinal)),
                           $"the operator's choice is saved and journalled ({rebindWords})");
                    Expect(vm.RebindApiKey(oldKey, "patterns", "9f8e7d6d") is (false, var same) && same.StartsWith("Not changed: it already speaks for patterns 9f8e7d6d", StringComparison.Ordinal)
                           && vm.ApiKeyNodeChoices(patKey).FirstOrDefault()?.Id == "9f8e7d6d",
                           "a rebind that changes nothing is refused with the reason; Settings offers the node a key was refused for first");
                    tabs.SelectedItem = (TabItem)w.FindName("TabProducer");
                    Pump(1600);
                    // One verdict for the doors: the Show network header says it after the network's counts, its tooltip lists the
                    // preflight's rows (each light a shape and a word), and Copy the preflight is its button and its right-click
                    // entry, the same code. The route serves what the desk judged.
                    var header = (TextBlock)w.FindName("ShowNetworkLineText");
                    var copyButton = (Button)w.FindName("CopyPreflightButton");
                    var preflightText = vm.PreflightText();
                    Expect(vm.ShowNetworkLine.StartsWith("Show network: ", StringComparison.Ordinal)
                           && (vm.ShowNetworkLine.Contains(" · ready", StringComparison.Ordinal) || vm.ShowNetworkLine.Contains(" · not ready: ", StringComparison.Ordinal))
                           && header.Text == vm.ShowNetworkLine && header.ToolTip as string == vm.PreflightTip && vm.PreflightTip == preflightText
                           && preflightText.Split('\n') is { Length: > 1 } tipLines && vm.ShowNetworkLine.EndsWith(tipLines[0], StringComparison.Ordinal)
                           && tipLines.Skip(1).All(l => l.StartsWith("✕ red  ", StringComparison.Ordinal) || l.StartsWith("△ amber  ", StringComparison.Ordinal) || l.StartsWith("✓ green  ", StringComparison.Ordinal)),
                           $"the Show network header says the verdict, its tooltip lists the rows ({vm.ShowNetworkLine})");
                    var doorsMenu = main.ActionsFor("network-ready", header).OfType<MenuItem>().Select(m => m.Header as string ?? "").ToList();
                    Expect(doorsMenu.SequenceEqual(new[] { "Copy the preflight", "Copy", "Remote settings…" }) && copyButton.Content as string == "Copy the preflight"
                           && copyButton.IsVisible && Stagewatch.App.Help.ContextHelp.GetTip(copyButton) == "network-ready" && Stagewatch.App.Help.HelpContent.Tip("network-ready") is not null,
                           $"Copy the preflight on the right-click and the button ({string.Join(", ", doorsMenu)})");
                    Expect(vm.ServedPreflight(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) is { } served && Stagewatch.Core.PreflightWire.At(served) is not null
                           && System.Text.Json.JsonDocument.Parse(served).RootElement.GetProperty("words").GetString() == preflightText.Split('\n')[0],
                           "the preflight the doors serve is the one the desk shows");
                    Save(w, "producer-show-network");
                });
                vm.Dispose();
            }
            catch (Exception ex) { failures++; Console.WriteLine("FAIL panels: " + ex); }
            Console.WriteLine(failures == 0 ? "ALL OK" : $"{failures} FAILED");
            return failures;
        }

        if (only == "review")
        {
            // The reviewer's scenarios, on a real view model.
            void Report(bool ok, string what) { Console.WriteLine((ok ? "OK   " : "FAIL ") + what); if (!ok) failures++; }
            store.Update(s =>
            {
                s.RundownName = "Day 1";
                s.Rundown.ScheduledStart = DateTime.Now.AddHours(-3).ToString("HH:mm");
                s.Rundown.Items = new List<RundownItem> { new() { Title = "Day 1 talk", DurationSeconds = 300 }, new() { Title = "Day 1 panel", DurationSeconds = 900 } };
                s.OtherRundowns.Add(new NamedRundown { Name = "Day2", Rundown = new Rundown { Items = { new RundownItem { Title = "Day 2 opening", DurationSeconds = 300 } } } });
            });
            var vm = new MainViewModel(store, license);
            Pump(400);

            // 1 + 5: trim in Day 1, start its talk, switch, undo.
            Run(vm, "trim 1 -60");
            Run(vm, "goto 1 start");
            Pump(1200);
            Run(vm, "rundown Day2");
            Pump(400);
            var f = vm.Snapshots.Latest;
            Report(f.State != TimerState.Running && f.Title.Contains("Day 2 opening") && !f.Title.Contains("Day 1"),
                $"switching stops the old timer and takes its title off screens (state={f.State}, title={f.Title})");
            Run(vm, "undo");
            Pump(300);
            Report(vm.Settings.Rundown.Items[0].AdjustSeconds == 0 && vm.Settings.Rundown.Items[0].EffectiveSeconds == 300,
                $"undo in Day 2 doesn't touch Day 2's first item ({vm.Settings.Rundown.Items[0].EffectiveSeconds} s)");
            Run(vm, "rundown Day 1");
            Pump(300);
            Run(vm, "undo");
            Pump(300);
            Report(vm.Settings.Rundown.Items[0].AdjustSeconds == 0, $"back in Day 1, undo reverses Day 1's trim ({vm.Settings.Rundown.Items[0].AdjustSeconds})");

            // 6: Roll steps aside when the operator adds a minute.
            store.Update(s => { s.Rundown.ScheduledStart = DateTime.Now.AddMinutes(-1).ToString("HH:mm"); s.Rundown.Items[0].AdjustSeconds = 0; });
            vm.ApplySettings();
            Run(vm, "roll on");
            Pump(1200);
            var rolling = vm.RollMode && vm.Snapshots.Latest.State == TimerState.Running;
            Run(vm, "nudge 60");
            Pump(1000);
            Report(rolling && !vm.RollMode, $"adding a minute hands over from Roll (was rolling={rolling}, roll now={vm.RollMode})");

            // 3: a one-item looping running order restarts on each pass.
            var secIntoMinute = DateTime.Now.Second;
            store.Update(s =>
            {
                s.Rundown.ScheduledStart = DateTime.Now.ToString("HH:mm");
                s.Rundown.Items = new List<RundownItem> { new() { Title = "Loop clip", DurationSeconds = 10 } };
                s.Rundown.Loop = -1;
            });
            vm.ApplySettings();
            Run(vm, "roll on");
            Pump(800);
            var before = vm.Snapshots.Latest;
            Pump(12_500);                    // past at least one pass boundary
            var after = vm.Snapshots.Latest;
            Report(vm.RollMode && after.State == TimerState.Running && after.Seconds > 0,
                $"one-item loop restarts on the next pass (before: {before.State} {before.Text}; after: {after.State} {after.Text}; roll={vm.RollMode})");

            vm.Dispose();
            Console.WriteLine(failures == 0 ? "ALL OK" : $"{failures} FAILED");
            return failures;
        }
        if (only == "vm")
        {
            // Roll, department notes and switching running orders on a real view model with a live dispatcher.
            var start = DateTime.Now.AddMinutes(-2);
            store.Update(s =>
            {
                s.Rundown.ScheduledStart = start.ToString("HH:mm");
                s.Rundown.Items = new List<RundownItem>
                {
                    new() { Title = "Walk-in", DurationSeconds = 60 },
                    new() { Title = "Keynote", DurationSeconds = 1800 },
                    new() { Title = "Panel", DurationSeconds = 1800 },
                };
                s.OtherRundowns.Add(new NamedRundown { Name = "Day 2", Rundown = new Rundown { Items = { new RundownItem { Title = "Day 2 opening", DurationSeconds = 600 } } } });
            });
            var vm = new MainViewModel(store, license);
            Pump(400);
            Run(vm, "roll on");
            Pump(1200);
            var f = vm.Snapshots.Latest;
            var minuteOffset = (DateTime.Now - DateTime.Now.Date.AddHours(start.Hour).AddMinutes(start.Minute)).TotalSeconds;
            Console.WriteLine($"roll: item={f.ItemIndex} state={f.State} title={f.Title} text={f.Text} roll={f.Roll} line={vm.RollLine}");
            // Started 2 min (+ seconds) ago: Walk-in (1 min) is over, so Keynote should be running with ~28 min left.
            var ok1 = f.Roll && f.ItemIndex == 1 && f.State == TimerState.Running && f.Seconds is > 1500 and <= 1740;
            Console.WriteLine((ok1 ? "OK   " : "FAIL ") + "roll runs the item whose planned window is now");
            if (!ok1) failures++;
            Run(vm, "pause");
            Pump(600);
            Console.WriteLine((!vm.RollMode ? "OK   " : "FAIL ") + "roll steps aside when the operator pauses");
            if (vm.RollMode) failures++;
            Run(vm, "deptnote 2 Lighting Blue wash");
            Pump(300);
            var notes = vm.DeptNotesFor("lighting");
            var ok3 = notes is { Count: 3 } && notes[1].Note == "Blue wash" && vm.Snapshots.Latest.NotesVersion > 0;
            Console.WriteLine((ok3 ? "OK   " : "FAIL ") + $"department note stored and versioned ({notes?[1].Note})");
            if (!ok3) failures++;
            Run(vm, "trim 3 -120");
            Pump(200);
            var trimmed = vm.Settings.Rundown.Items[2].AdjustSeconds;
            Run(vm, "undo");
            Pump(200);
            var undone = vm.Settings.Rundown.Items[2].AdjustSeconds;
            Run(vm, "redo");
            Pump(200);
            var redone = vm.Settings.Rundown.Items[2].AdjustSeconds;
            var okU = trimmed == -120 && undone == 0 && redone == -120;
            Console.WriteLine((okU ? "OK   " : "FAIL ") + $"undo/redo a trim ({trimmed} → {undone} → {redone})");
            if (!okU) failures++;
            Run(vm, "undo");
            Pump(200);
            var plan = vm.PlanRecovery(300, RecoverMethod.Proportional, "rest");
            var sim = vm.Simulate(plan.Trims);
            Console.WriteLine($"sim: {sim?.Summary} rows={sim?.Rows.Count} plan={string.Join(",", plan.Trims)}");
            vm.ApplyRecovery(plan, "Recovered 5:00");
            Pump(200);
            var after = vm.Settings.Rundown.Items.Sum(i => i.AdjustSeconds);
            Run(vm, "undo");
            Pump(200);
            var back = vm.Settings.Rundown.Items.Sum(i => i.AdjustSeconds);
            var okR = sim is not null && after == -plan.Applied && back == 0;
            Console.WriteLine((okR ? "OK   " : "FAIL ") + $"recovery applies as one undoable step ({after} → {back})");
            if (!okR) failures++;
            // Receipts tell the truth: a refused action is ok:false with why, not "applied" with the failure as its effect.
            ShowCommand Cmd(string line) { var tk = line.Split(' '); ShowCommandParser.TryParse(tk[0], tk.Skip(1).ToList(), out var cc, out _); return cc; }
            var missing = vm.ExecuteWithReceiptAsync(Cmd("rundown Nowhere"), "r1", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            var noPatterns = vm.ExecuteWithReceiptAsync(Cmd("patterns end 10"), "r2", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            var fine = vm.ExecuteWithReceiptAsync(Cmd("note hello"), "r3", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            // No playout link here (or no licence for one): both words for one are refused with the reason, and nothing is sent.
            var noPlayout = vm.ExecuteWithReceiptAsync(Cmd("playout pause"), "r4", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            var okR2 = !missing.Ok && missing.Error!.Contains("Nowhere") && !noPatterns.Ok && noPatterns.Error!.Contains("playout link") && fine is { Ok: true, Stage: "applied" }
                       && !noPlayout.Ok && noPlayout.Error!.Contains("playout");
            Console.WriteLine((okR2 ? "OK   " : "FAIL ") + $"receipts: refusals are refusals ({missing.Ok}/{missing.Error} · {noPatterns.Ok}/{noPatterns.Error} · {noPlayout.Ok}/{noPlayout.Error} · {fine.Stage})");
            if (!okR2) failures++;
            // A speaker message that asks for its acknowledgement, as a show app sends one: the receipt names its signal, the
            // first ACK applies and the frame says done by whom, and an ACK that would change nothing is refused with the board's
            // words, never applied (the rig's tests/e2e/message.e2e.cjs pins the same steps' bytes).
            var asked = vm.ExecuteWithReceiptAsync(Cmd("message Wrap info slow ack"), "m1", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            var signalId = asked.Refs is { } askedRefs && askedRefs.TryGetValue("messageId", out var named) ? named : 0;
            var ackLine = "ack " + signalId.ToString(System.Globalization.CultureInfo.InvariantCulture) + " seen Patterns";
            var firstAck = vm.ExecuteWithReceiptAsync(Cmd(ackLine), "m2", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            var secondAck = vm.ExecuteWithReceiptAsync(Cmd(ackLine), "m3", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            Pump(200);
            var answered = vm.Snapshots.Latest;
            var okM = asked is { Ok: true, Stage: "applied" } && signalId > 0 && firstAck is { Ok: true, Stage: "applied" }
                      && secondAck is { Ok: false } && secondAck.Error == SignalBoard.GoneWords
                      && answered.MessageSignalId == signalId && answered.MessageAck == "done" && answered.MessageAckBy == "Patterns";
            Console.WriteLine((okM ? "OK   " : "FAIL ") + $"message ack: refs.messageId {signalId}, first ACK {firstAck.Stage}, second refused ({secondAck.Ok}/{secondAck.Error}), frame {answered.MessageAck} by {answered.MessageAckBy}");
            if (!okM) failures++;

            // The shared approval queue: another app's proposal lands in the Copilot list; approving it here lets that app
            // collect it — only once that app asks for its approved lines, until then it stays pending and the Copilot says why;
            // one aimed at this Stagewatch runs here with a receipt.
            var forPatterns = vm.SubmitProposal("{\"from\":{\"t\":\"patterns\",\"id\":\"pat1\",\"name\":\"Patterns FOH\"},\"target\":{\"t\":\"patterns\",\"id\":\"pat1\",\"name\":\"Patterns FOH\"},\"line\":\"EYE FOCUS screen 2\",\"reason\":\"Projector 1 is on the wrong mode\"}", NodeCredential.Key("keyP"));
            var forUs = vm.SubmitProposal("{\"from\":{\"t\":\"messenger\",\"id\":\"ag1\",\"name\":\"AGM\"},\"target\":{\"t\":\"main\"},\"line\":\"note From the board\",\"reason\":\"log it\"}", NodeCredential.Key("keyA"));
            Pump(300);
            // Found by the id each submit was given: the list names a proposer as this desk knows it, never by the name it sent.
            CopilotProposal? Listed(string json)
            {
                using var given = System.Text.Json.JsonDocument.Parse(json);
                var id = given.RootElement.GetProperty("id").GetString();
                return vm.Proposals.FirstOrDefault(x => x.SharedId == id);
            }
            var pPat = Listed(forPatterns.Json);
            var pUs = Listed(forUs.Json);
            var queued = forPatterns.Status == 201 && forUs.Status == 201 && pPat is { IsPending: true } && pUs is { IsPending: true } && pPat.Steps[0].Risk == Stagewatch.Integrations.CopilotRisk.High;
            // Run ticked steps is grey, with the reason under it, while the proposal's app is not asking for its approved lines; one aimed
            // at this Stagewatch is never grey.
            var greyed = pPat is { CanApprove: false } && pPat.ApproveBlocked.Contains("has not asked this desk for approved lines", StringComparison.Ordinal)
                         && pUs is { CanApprove: true, ApproveBlocked: "" };
            // A high step is never ticked for the operator: approving it unticked approves nothing, and it still waits.
            var unticked = queued && !pPat!.Steps[0].Selected;
            vm.ApproveProposalCommand.Execute(pPat);
            Pump(200);
            unticked = unticked && pPat is { IsPending: true } && vm.CopilotStatus.StartsWith(Stagewatch.Show.DeskService.NothingTicked, StringComparison.Ordinal);
            if (pPat is not null) pPat.Steps[0].Selected = true;
            vm.ApproveProposalCommand.Execute(pPat);
            Pump(200);
            var held = pPat is { IsPending: true } && vm.CopilotStatus.Contains("has not asked this desk for approved lines", StringComparison.Ordinal);
            var firstAsk = vm.CollectApproved("pat1", NodeCredential.Key("keyP"));
            Pump(1300);
            var ungreyed = pPat is { CanApprove: true, ApproveBlocked: "" };
            vm.ApproveProposalCommand.Execute(pPat);
            vm.ApproveProposalCommand.Execute(pUs);
            Pump(300);
            var collected = vm.CollectApproved("pat1", NodeCredential.Key("keyP"));
            var stolen = vm.CollectApproved("pat1", NodeCredential.Key("keyA"));
            var okD = queued && unticked && held && greyed && ungreyed && firstAsk.Status == 200 && collected.Json.Contains("EYE FOCUS screen 2") && stolen.Status == 403 && pUs!.Steps[0].Result.StartsWith("done");
            Console.WriteLine((okD ? "OK   " : "FAIL ") + $"approval desk: queued, an unticked approval approves nothing, held until its app asks, approved, collected by its own app only; ours ran here ({forPatterns.Status}/{forUs.Status}, {pPat?.Source} / {pUs?.Source}, {pUs?.Steps[0].Result}, unticked {unticked}, held {held}, approve greyed {greyed} then live {ungreyed})");
            if (!okD) failures++;

            Run(vm, "rundown Day 2");
            Pump(400);
            var g = vm.Snapshots.Latest;
            var ok4 = g.RundownName == "Day 2" && g.RundownNames.Contains("Main") && g.ItemCount == 1 && vm.Settings.OtherRundowns.Any(r => r.Name == "Main" && r.Rundown.Items[1].DeptNote("Lighting") == "Blue wash");
            Console.WriteLine((ok4 ? "OK   " : "FAIL ") + $"switched running order ({g.RundownName}; others: {string.Join(",", g.RundownNames)})");
            if (!ok4) failures++;
            vm.Dispose();
            Console.WriteLine(failures == 0 ? "ALL OK" : $"{failures} FAILED");
            return failures;
        }
        if (only != "main" && only != "main-ro")
        {
            if (only == "screens-windows")
                store.Update(s => s.Remote.Windows = new List<ScreenWindow>
                {
                    new() { Id = "wlobby1", Name = "lobby", Token = ScreenWindows.NewToken(), Content = "/clock", Revision = 2 },
                    new() { Id = "wstage1", Name = "stage-left", Token = ScreenWindows.NewToken(), Content = "/viewer", Hold = true, HoldText = "Back at 2pm", Revision = 3 },
                });
            var vm2 = new MainViewModel(store, license);
            switch (only)
            {
                case "screens": Shot(new ScreensWindow(vm2), "screens"); break;
                case "screens-windows":
                {
                    // The Windows tab, through the view model's own commands: a made window, a refused no-op, the rows.
                    static ShowCommand Line(string line) { var tk = line.Split(' '); ShowCommandParser.TryParse(tk[0], tk.Skip(1).ToList(), out var cc, out _); return cc; }
                    var made = vm2.ExecuteWithReceiptAsync(Line("window new foyer /timeline"), "w1", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
                    var again = vm2.ExecuteWithReceiptAsync(Line("window show lobby /clock"), "w2", TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
                    var okW = made is { Ok: true, Stage: "applied" } && !again.Ok && again.Error!.Contains("already shows") && vm2.ControlledWindows.Count == 3
                              && vm2.Settings.Remote.Windows.Count == 3;
                    Console.WriteLine((okW ? "OK   " : "FAIL ") + $"windows: made through the command, a no-op refused with words, saved ({made.Effect} · {again.Error})");
                    if (!okW) failures++;
                    var sw = new ScreensWindow(vm2);
                    sw.ShowWindowsTab();
                    Shot(sw, "screens-windows", w =>
                    {
                        // Grants: the Granted to column, right-click's Grant to and Withdraw, and the Grant… button that opens the same entries.
                        var grid = (DataGrid)w.FindName("WindowGrid");
                        Expect(grid.Columns.Any(c => c.Header as string == "Granted to") && w.FindName("GrantToMenu") is MenuItem && w.FindName("WithdrawMenu") is MenuItem
                               && w.FindName("GrantButton") is Button { Content: "Grant…" },
                               "windows: the Granted to column, Grant to ▸ and Withdraw ▸ on right-click, and the Grant… button");
                    });
                    break;
                }
                case "copilot": Shot(new CopilotWindow(vm2), "copilot"); break;
                case "slides-agent": Shot(new SlidesAgentWindow(), "slides-agent"); break;
                case "rundown-editor":
                {
                    // An item's playout cues: the grid's button says how many, and the editor is given the desk's links to pick from.
                    store.Update(s => s.Rundown.Items = new List<RundownItem>
                    {
                        new() { Title = "Walk-in", DurationSeconds = 600 },
                        new() { Title = "Open", DurationSeconds = 300, Playout = { new PlayoutCue { Link = "stage-left", List = "pl1", Item = "it1", Label = "Show · Intro", Together = true }, new PlayoutCue { Link = "patterns", Item = "c1", Label = "12 Walk-in", Standby = true } } },
                    });
                    var editor = new RundownEditor(store, _ => Task.FromResult(new Stagewatch.Integrations.AgendaDraft(Array.Empty<Stagewatch.Integrations.AgendaDraftItem>(), Array.Empty<string>())))
                    {
                        PlayoutSources = vm2.PlayoutCueSources,
                    };
                    Shot(editor, "rundown-editor", w =>
                    {
                        var rows = ((DataGrid)w.FindName("Grid")).Items.OfType<RundownEditor.Row>().ToList();
                        Expect(rows is [{ PlayoutLabel: "Add…" }, { PlayoutLabel: "2 cues" } open] && open.Playout.Count == 2,
                               $"running-order editor: each item's Playout button says how many cues it has ({string.Join(", ", rows.Select(r => r.PlayoutLabel))})");
                    });
                    break;
                }
                case "settings":
                {
                    // Settings on the view model's own key hooks (as the desk opens it): a node key's row says what it speaks
                    // for, a typed id that is this Stagewatch's own is refused, and Remote's key buttons and the list's
                    // right-click menu are enabled together for a node key, a read key and nothing.
                    var nodeSecret = vm2.CreateApiKey("Patterns FOH", ApiKeyScope.Node);
                    var readSecret = vm2.CreateApiKey("Dashboard", ApiKeyScope.Read);
                    var nodeKey = vm2.ApiKeys.SingleOrDefault(k => k.Name == "Patterns FOH")?.Id ?? "";
                    var readKey = vm2.ApiKeys.SingleOrDefault(k => k.Name == "Dashboard")?.Id ?? "";
                    var patJson = "{\"v\":1,\"node\":{\"t\":\"patterns\",\"id\":\"9f8e7d6c\",\"name\":\"Patterns FOH\"},\"light\":\"green\",\"headline\":\"14 things\"}";
                    Expect(nodeSecret is not null && readSecret is not null && vm2.AcceptPeerContext(patJson, "10.0.0.5", NodeCredential.Key(nodeKey)) is (200, null, NodeProof.Key),
                           "settings: Patterns posts with a node key of its own, and its first use binds the key");
                    Pump(600);
                    var own = vm2.Settings.NodeId;
                    Expect(vm2.RebindApiKey(nodeKey, "", own) is (false, var ownWords) && ownWords == $"Not changed: {own} is this Stagewatch's own id."
                           && vm2.ApiKeyBindingLine(nodeKey) == "speaks for patterns 9f8e7d6c" && vm2.ApiKeyNodeChoices(nodeKey).All(c => c.Id != own),
                           "settings: this Stagewatch's own id, typed, is refused with the reason and never offered; the key keeps its node");
                    // Two playout links (switched off: nothing dials), one address that may drive playout, a trigger with a secret.
                    var secretRule = new TriggerRule { Name = "GO VT", Action = Stagewatch.Core.TriggerAction.Http, Target = "https://10.0.0.12:9940/api/cmd", Payload = "PLAYLIST GO show #4", Auth = new TriggerAuth { Kind = "playmap", SecretProtected = "eA==" } };
                    store.Update(s =>
                    {
                        s.Integrations.PlayoutLinks = new List<PlayoutLinkSettings>
                        {
                            new() { Name = "patterns", Enabled = false, Host = "10.0.0.5" },
                            new() { Name = "stage-left", Kind = "playmap", Enabled = false, Host = "10.0.0.12", Port = 9941, Transport = "wss", Node = "a1b2c3d4" },
                        };
                        s.Remote.PlayoutFrom = new List<string> { "10.0.0.40" };
                        s.Triggers = new List<TriggerRule> { secretRule.Clone() };
                    });
                    var dlg = new SettingsDialog(store, license, null, vm2.IntegrationStatus, vm2.PresenterPcs)
                    {
                        Keys = new SettingsDialog.KeyHooks(vm2.CreateApiKey, vm2.RevokeApiKey, vm2.ApiKeyLastUsed, vm2.ApiKeyBindingLine, vm2.ApiKeyNodeChoices, vm2.RebindApiKey),
                        Playout = new SettingsDialog.PlayoutHooks(vm2.PlayoutLinkState, vm2.CertificateWaitingFor, vm2.TrustCertificate),
                    };
                    Shot(dlg, "settings", w =>
                    {
                        var tabs = (TabControl)w.FindName("Tabs");
                        var first = tabs.SelectedIndex;
                        tabs.SelectedItem = tabs.Items.OfType<TabItem>().FirstOrDefault(t => t.Header as string == "Remote");
                        Pump(300);
                        var list = (ListBox)w.FindName("ApiKeyList");
                        var speak = (Button)w.FindName("ApiKeySpeakButton");
                        var revoke = (Button)w.FindName("ApiKeyRevokeButton");
                        var menu = list.ContextMenu?.Items.OfType<MenuItem>().ToDictionary(m => m.Tag as string ?? "", m => m) ?? new Dictionary<string, MenuItem>();
                        object? RowOf(string id) => list.Items.Cast<object>().FirstOrDefault(r => r.GetType().GetProperty("Id")?.GetValue(r) as string == id);
                        static string LabelOf(object? row) => row?.GetType().GetProperty("Label")?.GetValue(row) as string ?? "";
                        bool InStep(bool speakOn, bool revokeOn)
                            => menu.TryGetValue("speak", out var sp) && menu.TryGetValue("revoke", out var rv) && menu.TryGetValue("new", out var nw) && nw.IsEnabled
                               && speak.IsEnabled == speakOn && sp.IsEnabled == speakOn && revoke.IsEnabled == revokeOn && rv.IsEnabled == revokeOn
                               && sp.Header as string == speak.Content as string && rv.Header as string == revoke.Content as string;
                        string State() => $"buttons {speak.IsEnabled}/{revoke.IsEnabled}, menu {string.Join("/", menu.Select(m => m.Key + "=" + m.Value.IsEnabled))}";
                        var nodeRow = RowOf(nodeKey);
                        Expect(LabelOf(nodeRow).Contains("speaks for patterns 9f8e7d6c", StringComparison.Ordinal) && !LabelOf(RowOf(readKey)).Contains("speaks for", StringComparison.Ordinal),
                               $"settings: the node key's row says what it speaks for, a read key's says nothing of a node ({LabelOf(nodeRow)})");
                        list.SelectedItem = nodeRow;
                        Pump(100);
                        Expect(InStep(speakOn: true, revokeOn: true), $"settings: a node key — Let it speak for… and Revoke on, the buttons and the right-click alike ({State()})");
                        list.SelectedItem = RowOf(readKey);
                        Pump(100);
                        Expect(InStep(speakOn: false, revokeOn: true), $"settings: a read key — Revoke on, Let it speak for… off, the buttons and the right-click alike ({State()})");
                        list.SelectedItem = null;
                        Pump(100);
                        Expect(InStep(speakOn: false, revokeOn: false), $"settings: nothing selected — both off, the buttons and the right-click alike ({State()})");
                        list.SelectedItem = nodeRow;
                        Save(w, "settings-remote-keys");
                        Expect(((TextBox)w.FindName("PlayoutFromBox")).Text == "10.0.0.40", "settings: May drive other show apps shows the listed addresses, one a line");

                        // Integrations → Playout links: the list, and its buttons and right-click menu enabled together by one rule.
                        tabs.SelectedItem = tabs.Items.OfType<TabItem>().FirstOrDefault(t => t.Header as string == "Integrations");
                        Pump(300);
                        var links = (ListBox)w.FindName("PlayoutLinkList");
                        var linkButtons = new[] { "PlayoutFindButton", "PlayoutAddButton", "PlayoutEditButton", "PlayoutRemoveButton", "PlayoutTrustButton" }
                            .Select(n => (Button)w.FindName(n)).ToList();
                        var linkMenu = links.ContextMenu?.Items.OfType<MenuItem>().ToDictionary(m => m.Tag as string ?? "", m => m) ?? new Dictionary<string, MenuItem>();
                        bool LinksInStep(bool selected)
                            => linkMenu.Count == 5 && linkButtons.Zip(new[] { "find", "add", "edit", "remove", "trust" })
                                   .All(p => linkMenu.TryGetValue(p.Second, out var m) && m.Header as string == p.First.Content as string && m.IsEnabled == p.First.IsEnabled)
                               && linkButtons[1].IsEnabled && linkButtons[2].IsEnabled == selected && linkButtons[3].IsEnabled == selected && !linkButtons[4].IsEnabled;
                        string LinkState() => string.Join("/", linkButtons.Select(b => $"{b.Content}={b.IsEnabled}"));
                        string Words(object? row) => row?.GetType().GetProperty("Line")?.GetValue(row) as string ?? "";
                        string Status(object? row) => row?.GetType().GetProperty("Status")?.GetValue(row) as string ?? "";
                        object? Waiting(object? row) => row?.GetType().GetProperty("Waiting")?.GetValue(row);
                        links.SelectedItem = null;
                        Pump(100);
                        Expect(links.Items.Count == 2 && LinksInStep(selected: false), $"settings: playout links listed, nothing selected — Add and Find on, Edit, Remove and Trust off, the buttons and the right-click alike ({LinkState()})");
                        links.SelectedIndex = 1;
                        Pump(100);
                        Expect(LinksInStep(selected: true), $"settings: a link selected — Edit and Remove on, Trust off with no certificate waiting, the buttons and the right-click alike ({LinkState()})");
                        Expect(links.Items.Cast<object>().All(r => Waiting(r) is null) && !linkButtons[4].IsEnabled && linkMenu.TryGetValue("trust", out var trustItem) && !trustItem.IsEnabled,
                               "settings: a row drawn without a certificate waiting offers no Trust — the button and the right-click are bound to what the row showed");
                        Expect(Words(links.SelectedItem) == "stage-left · PlayMap Stage left at 10.0.0.12:9941 · wss · VT · node a1b2c3d4 (off)" && Status(links.SelectedItem) == "switched off",
                               $"settings: a link's row says where it dials, what it feeds and that it is off ({Words(links.SelectedItem)} · {Status(links.SelectedItem)})");
                        Expect(((TextBox)w.FindName("PlayoutLead")).Text == "300", "settings: the GO-together lead shows its 300 ms");
                        Save(w, "settings-playout-links");

                        // Triggers: a rule's secret is shown by its kind, never by itself.
                        Expect(new TriggerSecretLabel().Convert(secretRule, typeof(string), null!, System.Globalization.CultureInfo.InvariantCulture) as string == "PlayMap token (X-PlayMap-Token) · secret set",
                               "settings: a trigger's Secret column names its kind and that a secret is set, never the secret");
                        tabs.SelectedIndex = first;
                    });
                    break;
                }
            }
            vm2.Dispose();
            Console.WriteLine(failures == 0 ? "ALL OK" : $"{failures} FAILED");
            return failures;
        }
        if (only == "main-ro")
        {
            store.Update(s =>
            {
                s.RundownName = "Day 1";
                s.Rundown.ScheduledStart = "09:00";
                s.Rundown.Items = new List<RundownItem>
                {
                    new() { Title = "Welcome", Speaker = "Host", DurationSeconds = 600, Group = "Morning" },
                    new() { Title = "Keynote", Speaker = "Ana Ruiz", DurationSeconds = 2700, Group = "Morning", Playout = { new PlayoutCue { Link = "stage-left", List = "pl1", Item = "it1", Label = "Show · Intro" } } },
                    new() { Title = "Coffee", DurationSeconds = 900, Kind = SegmentKind.Break },
                    new() { Title = "Panel", DurationSeconds = 2700, Group = "Panels" },
                };
                s.Rundown.GroupTargets["Morning"] = 3000;
                s.OtherRundowns.Add(new NamedRundown { Name = "Day 2" });
            });
        }
        try
        {
            var main = new MainWindow();
            if (only == "main-ro") ((TabControl)main.FindName("SideTabs")).SelectedItem = main.FindName("TabRunning");
            var vm = (MainViewModel)main.DataContext;
            if (only != "main-ro") ((TabControl)main.FindName("SideTabs")).SelectedIndex = 5;
            Run(vm, "aux 1 name VT"); Run(vm, "aux 1 set 2:30"); Run(vm, "aux 1 start"); Run(vm, "aux 1 stage"); Run(vm, "aux 2 up"); Run(vm, "aux 3 name Changeover");
            Shot(main, only == "main-ro" ? "main-running-order" : "main-timers", w =>
            {
                w.Width = 1500; w.Height = 950;
                var tabs = (TabControl)w.FindName("SideTabs");
                tabs.SelectedIndex = only == "main-ro" ? 1 : tabs.Items.Count - 1;
                Pump(300);
                Run(vm, "aux 1 name VT");
                Run(vm, "aux 1 set 2:30");
                Run(vm, "aux 1 start");
                Run(vm, "aux 1 stage");
                Run(vm, "aux 2 up");
                Pump(800);
                tabs.UpdateLayout();
                var tw = (int)tabs.ActualWidth; var th = (int)tabs.ActualHeight;
                var trtb = new RenderTargetBitmap(tw, th, 96, 96, PixelFormats.Pbgra32);
                var tbg = new DrawingVisual();
                using (var dc = tbg.RenderOpen()) dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(11, 13, 18)), null, new Rect(0, 0, tw, th));
                trtb.Render(tbg);
                var vb = new VisualBrush(tabs);
                var dv = new DrawingVisual();
                using (var dc = dv.RenderOpen()) dc.DrawRectangle(vb, null, new Rect(0, 0, tw, th));
                trtb.Render(dv);
                var tenc = new PngBitmapEncoder();
                tenc.Frames.Add(BitmapFrame.Create(trtb));
                using (var tfs = File.Create(Path.Combine(outDir, "timers-tab.png"))) tenc.Save(tfs);
                Console.WriteLine($"tab={tabs.SelectedIndex}/{tabs.Items.Count} header={(tabs.SelectedItem as TabItem)?.Header} aux0={vm.AuxItems[0].Name} {vm.AuxItems[0].Text} running={vm.AuxItems[0].Running} stage={vm.AuxItems[0].OnStage} aux1Up={vm.AuxItems[1].CountUp}");
            });
            if (only == "main-ro")
            {
                // A running-order item with a playout cue: ▶ on its row, and Cue and GO playout now on its right-click, greyed with why
                // exactly when the press is refused; an item with none offers neither. The VT chip with nothing feeding it offers no clip.
                var keynote = vm.RundownRows.FirstOrDefault(r => r.Title == "Keynote");
                var entries = keynote is null ? new List<MenuItem>() : main.ActionsFor("rundown-row", new Button { Tag = keynote }).OfType<MenuItem>().ToList();
                var cueNow = entries.FirstOrDefault(m => m.Header as string == "Cue playout now");
                var goNow = entries.FirstOrDefault(m => m.Header as string == "GO playout now");
                var why = keynote is null ? "no row" : vm.PlayoutRowWhy(keynote);
                Expect(keynote is { PlayoutCues: 1, ItemId.Length: > 0 } && keynote.Subtitle.Contains("▶ 1", StringComparison.Ordinal) && cueNow is not null && goNow is not null
                       && cueNow.IsEnabled == (why is null) && goNow.IsEnabled == (why is null) && (why is null || (cueNow.ToolTip as string == why && goNow.ToolTip as string == why)),
                       $"running order: an item's playout cues on its row and its right-click, greyed with why as the press is refused ({why ?? "live"})");
                var welcome = vm.RundownRows.FirstOrDefault(r => r.Title == "Welcome");
                Expect(welcome is not null && !main.ActionsFor("rundown-row", new Button { Tag = welcome }).OfType<MenuItem>().Any(m => (m.Header as string ?? "").Contains("playout", StringComparison.Ordinal)),
                       "running order: an item with no playout cues offers no playout entries");
                // A row whose item is no longer at its place under that id (the running order changed under its menu) sends nothing.
                if (keynote is not null)
                {
                    vm.GoPlayoutNow(new RundownRow { Index = keynote.Index, ItemId = "gone", PlayoutCues = 1 });
                    Pump(100);
                    Expect(vm.StatusLine.Contains(Stagewatch.Integrations.PlayoutMenus.ChangedUnder, StringComparison.Ordinal),
                           $"running order: a press whose item changed under its menu is refused, nothing sent ({vm.StatusLine})");
                    vm.GoPlayoutNow(keynote);
                }
                Pump(300);
                Expect(why is null ? vm.StatusLine.StartsWith("Item 2: playout cue Show · Intro on Stage left: skipped — no playout link called stage-left on this PC", StringComparison.Ordinal)
                                   : vm.StatusLine.Contains(why, StringComparison.Ordinal),
                       $"running order: GO playout now runs the planner and says what became of each cue ({vm.StatusLine})");
                var vtEntries = main.ActionsFor("chip-vt", new Border()).OfType<MenuItem>().Select(m => m.Header as string).ToList();
                Expect(vm.VtOffers() is null && vtEntries.SequenceEqual(new[] { "Integrations settings…" }),
                       $"VT chip: nothing feeds the VT, so no clip entries — Integrations settings… alone ({string.Join(", ", vtEntries)})");
            }
        }
        catch (Exception ex) { failures++; Console.WriteLine("FAIL MainWindow: " + ex); }
        Console.WriteLine(failures == 0 ? "ALL OK" : $"{failures} FAILED");
        return failures;
    }

    private static void Run(MainViewModel vm, string line)
    {
        var t = line.Split(' ');
        if (ShowCommandParser.TryParse(t[0], t.Skip(1).ToList(), out var c, out var e)) vm.Execute(c); else Console.WriteLine("bad: " + e);
    }

    /// <summary>The ids of a context's peers rows (Show Bus §6).</summary>
    private static List<string> PeerIds(string contextJson)
    {
        using var doc = JsonDocument.Parse(contextJson);
        return doc.RootElement.GetProperty("peers").EnumerateArray().Select(p => p.GetProperty("id").GetString() ?? "").ToList();
    }

    /// <summary>A context's recent journal lines (Show Bus §6), as text.</summary>
    private static List<string> RecentLines(string contextJson)
    {
        using var doc = JsonDocument.Parse(contextJson);
        return doc.RootElement.GetProperty("recent").EnumerateArray().Select(r => r.GetProperty("text").GetString() ?? "").ToList();
    }

    /// <summary>Pumps the dispatcher until <paramref name="task"/> ends or <paramref name="ms"/> pass; true when it ran to completion.</summary>
    private static bool Await(Task task, int ms)
    {
        for (var waited = 0; !task.IsCompleted && waited < ms; waited += 50) Pump(50);
        return task.IsCompletedSuccessfully;
    }

    private static void Pump(int ms)
    {
        var frame = new DispatcherFrame();
        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
        t.Tick += (_, _) => { t.Stop(); frame.Continue = false; };
        t.Start();
        Dispatcher.PushFrame(frame);
    }
}
