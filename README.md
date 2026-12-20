<p align="center"><strong>English</strong>　·　<a href="README.ru.md">Русский</a></p>

<h1 align="center">WinWidgetLab</h1>
<p align="center"><strong>Widgets and live wallpapers for your Windows desktop</strong><br>Clocks, weather, calendars, notes, PC monitoring, device batteries, clipboard history, voice commands and AI chat.</p>

<p align="center">
  <a href="#widgets"><strong>↓ Available widgets</strong></a>　·　<a href="#wallpapers">Live wallpapers</a>　·　<a href="#setup">Get started</a>　·　<a href="#catalog">Catalog</a>　·　<a href="#creators">Build a widget</a>
</p>

<a href="#widgets"><img src="Shots/desktop.png" width="100%" alt="Nine WinWidgetLab widgets arranged together. Jump to the gallery"></a>

Build a desktop that fits the way you work. Put a clock above your calendar and keep a note beside it for today's tasks. Prefer a single panel? GlassDesk combines the forecast, PC activity and shortcuts to your favorite sites.

**Install the [WinWidgetLab engine][engine] once.** Pick your widgets in the catalog. Every `.wwl` package needs the engine to run. You can start, stop and update each widget independently.

**[Quick AI](#quick-ai)** lets you choose your AI provider and model. **[Voice Commander](#voice-commander)** controls volume, windows and apps. Update the [engine][engine], then choose **Catalog → Download → Install**. If a card is missing, select **Updates → Check widgets**.

<a name="widgets"></a>
## Available widgets

[GlassDesk](#glassdesk)　·　[NeoClock](#neoclock)　·　[Daybook](#daybook)　·　[Pulse PC](#pulse-pc)　·　[QuickNote](#quicknote)　·　[Device Hub](#device-hub)　·　[Clipboard Pro](#clipboard-pro)　·　[Voice Commander](#voice-commander)　·　[Quick AI](#quick-ai)

Select a screenshot to see the full-size widget. Each release link opens a GitHub page where you can choose a version.

### GlassDesk

**Your morning dashboard.** Check the weather before heading out, see how much space is left on your drives and open your inbox from the same panel.

<p align="center"><a href="Shots/glassdesk.png"><img src="Shots/glassdesk.png" width="340" alt="GlassDesk showing time, cloudy weather, three system gauges and drive capacity bars"></a></p>

- Start typing a city and choose a weather provider, Open-Meteo or MET Norway. Weather needs an internet connection.
- Try Glass, Cyberpunk or Porcelain. Adjust the accent color, opacity and size. Matching desktop wallpapers are optional.
- Add a site with a custom icon or edit the VK and Gmail buttons. Choose which browser opens your links.
- Drag the panel by its header. If you see a lock, right-click the widget and choose **Unlock movement**.

> [!CAUTION]
> Sorting icons changes their layout. Organizing files into folders moves the files themselves. Review the proposed destinations before confirming.

[GlassDesk releases][glass] · Requires the [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### NeoClock

**Watch a minute unfold.** A strip below the clock fills one mark per second. The 24-hour display shows seconds alongside the time, with the weekday and date below.

<p align="center"><a href="Shots/neoclock.png"><img src="Shots/neoclock.png" width="354" alt="NeoClock with a 24-hour clock and a 60-tick seconds scale"></a></p>

Drag the clock into an empty corner and reduce its opacity from the **…** menu. If all you need is the time, you can stop every other widget.

[NeoClock releases][clock] · Requires the [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### Daybook

**Keep the whole month in view.** Check which weekday a meeting falls on or count the working days before a trip. Weeks start on Monday, weekends use an accent color and today has its own highlight.

<p align="center"><a href="Shots/daybook.png"><img src="Shots/daybook.png" width="354" alt="Daybook showing a monthly grid with weekends and today highlighted"></a></p>

Pair Daybook with QuickNote to see this week's plans beside the calendar.

[Daybook releases][calendar] · Requires the [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### Pulse PC

**Three meters for a quick system check.** During a video export, compare processor, graphics and memory usage. Each meter has a distinct color and shows the exact percentage.

<p align="center"><a href="Shots/pulsepc.png"><img src="Shots/pulsepc.png" width="354" alt="Pulse PC with separate CPU, GPU and RAM meters"></a></p>

A dash means Windows couldn't provide a reading. Turn off **Desktop only** to keep the meters running while another window has focus.

[Pulse PC releases][monitor] · Requires the [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### QuickNote

**A place to leave yourself a reminder.** Jot down a question for your next call, a shopping list or the next step in a project. Type directly on the note.

<p align="center"><a href="Shots/quicknote.png"><img src="Shots/quicknote.png" width="354" alt="Yellow QuickNote widget with an editable text area and autosave indicator"></a></p>

QuickNote saves text to your local profile. Press **Ctrl+S** to save immediately. Include important notes in your backups.

[QuickNote releases][note] · Requires the [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### Device Hub

**What needs a charge?** Check mice, keyboards, headsets, gamepads and the system battery. Devices with a known charge level appear first.

<p align="center"><a href="Shots/device-hub.png"><img src="Shots/device-hub.png" width="372" alt="Device Hub showing sample battery readings for a mouse, keyboard, headset, controller and laptop"></a></p>

- Find **Device Hub** in the catalog, download and install it, then allow device access. Readings refresh every minute or with **F5**. Use **…** to hide devices without battery data.
- Windows and Bluetooth do not always report charge. Device Hub reads the MCHOSE A7 Ultra directly on receiver `5253:1020`. XInput controllers may report a level rather than a percentage.
- After you allow access, Device Hub automatically runs the bundled [BatteryHub JSON](https://github.com/ferloom/wireless-device-battery-monitor/tree/64b34d0edbbde8bab4440e606ced49ee2c56f811). No separate download or build is needed. Windows readings appear first, followed by supported receivers and Bluetooth devices, including phones. “Offline” means the receiver has no connection; “No data” means the battery level is unknown.
- Disable this extra scan under **… → Read devices with BatteryHub**. After the first scan, **… → BatteryHub license and source** opens the GPL-3.0-or-later license, program source and dependencies.

[Device Hub releases][device-hub] · Requires a compatible [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### Clipboard Pro

**Find something you copied earlier.** Install **Clipboard Pro** from the catalog and allow clipboard reading. New text, links and images appear in history. Allow clipboard writes, then click a clip or press Enter to copy it again.

<p align="center"><a href="Shots/clipboard-pro.png"><img src="Shots/clipboard-pro.png" width="408" alt="Clipboard Pro showing search, a favorite, text, a link and an image thumbnail with sample data"></a></p>

- **Ctrl+F** searches the current tab by text, URL or template name. Star a favorite or choose **Pin as template** from a clip’s menu to give text a name. Use **+** to create a template from scratch.
- Local history is encrypted for your Windows account. Limits: 100 regular clips, 512 entries including favorites and templates, 16 MiB of data in total. Each clip can hold up to 65,536 characters or a 4 MiB PNG of up to 12 megapixels.
- **Pause before copying passwords.** Not all apps mark sensitive content. You can still copy saved clips while paused. Revoking access or removing the widget keeps the local profile. Select **… → Delete all data** before removal to erase history, favorites and templates without changing the system clipboard.

[Clipboard Pro releases][clipboard-pro] · Requires a compatible [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### Voice Commander

**Say “Volume thirty”, “Open calculator” or “Minimize window”.** Press the microphone, use a configured Ctrl+Alt+letter shortcut or type a command and press Enter. Press again or use Esc to cancel. There is no always-on listening.

<p align="center"><a href="Shots/voice-commander.png"><img src="Shots/voice-commander.png" width="390" alt="Voice Commander microphone, command field, examples and permissions"></a></p>

- **Permissions.** Microphone, network and PC control are separate. Local commands require no key. Windows voice input requires an installed, supported speech language. Offline mode recognizes predefined phrases, not free dictation.
- **Shortcuts.** Assign a phrase to a local application. Arguments are fixed in settings. Closing a window, running a shortcut with arguments and acting on cloud model output require confirmation.
- **Providers.** Choose OpenRouter, OpenAI, Relay Fast or a compatible endpoint. Enter your key, use **Test connection → Import**, or add a model manually. Both Chat Completions and Responses are supported. Keys are encrypted for the current Windows account.
- **Speech and AI.** Choose a model for unmatched text independently of speech recognition. Cloud recognition sends a six-second recording to your selected provider and requires transcription or audio input support. Text interpretation sends the phrase and shortcut names, not program paths or arguments.
- **Relay Fast.** The [model API](https://relay.fast/reference/api.ru.md) has main, Russian and reserve profiles. [Web search](https://relay.fast/reference/web-api.md) is off by default. Enable it and type “Search the web for …” or use cloud transcription. Confirm before each billable search.

[Provider settings preview](Shots/voice-providers.png) · [Voice Commander releases][voice-commander] · Requires a compatible [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

### Quick AI

**Ask a question right on your desktop.** Follow up in the same chat, translate text, explain a Windows error code, brainstorm ideas or write a draft. Quick AI works without Voice Commander and never executes system commands from replies.

<p align="center"><a href="Shots/quick-ai.png"><img src="Shots/quick-ai.png" width="390" alt="Sample Quick AI conversation about a Windows error, with the message field and OpenRouter model selector"></a></p>

1. Open **Settings → Providers**. Select OpenRouter, OpenAI, Relay Fast or add a compatible endpoint. Check the URL before entering your key. Both Chat Completions and Responses are supported. A local server can use HTTP on localhost.
2. Choose **Test connection → Import** or add a model ID manually. In **Chat and voice**, choose a provider and model and select **Save**. Importing connections from Voice Commander requires your consent.
3. Allow network access. **Enter** sends, **Shift+Enter** inserts a line break, **Esc** stops generation and **Ctrl+N** starts a new conversation. Expand the window to search past chats in the sidebar.
4. Choose a transcription model for dictation. The microphone sends six seconds of audio to that service and puts the result in a draft. The separate voice command button uses Windows offline recognition for “new chat”, “send” and “stop”. An installed, supported speech language is required.

Keys and history are encrypted separately for your Windows account. The provider receives your question and up to 40 recent messages of this conversation within the text limit. Changing endpoints requires confirmation. Provider charges may apply. Remove secrets and personal information before sharing error logs.

[Provider setup](Shots/quick-ai-providers.png) · [Expanded chat](Shots/quick-ai-expanded.png) · [Quick AI releases][quick-ai] · Requires the [WinWidgetLab engine][engine] · [↑ All widgets](#widgets)

<a name="wallpapers"></a>
## Live wallpapers

[Apply a wallpaper](LiveWallpapers.md#apply)　·　[Quality and FPS](LiveWallpapers.md#playback)　·　[Automatic pause](LiveWallpapers.md#pause)　·　[Create a wallpaper](LiveWallpapers.md#package)

### Aurora Pulse

**Northern lights over a mountain lake.** Watch the ribbons of light shift across the sky and ripple in the water. The scene runs offline, with or without the system metrics panel.

<p align="center"><a href="Shots/aurora-pulse.webp"><img src="Shots/aurora-pulse.webp" width="100%" alt="Aurora Pulse with northern lights reflected in a mountain lake"></a></p>

- **One display or all of them.** Choose a display above the library and select **Apply**. Use the **Stop** button with its vector icon on the active card to end playback without removing the wallpaper.
- **Up to 4K (3840×2160).** Use the animated scene or set its poster as your Windows background. The poster stays in place when you exit WinWidgetLab.
- **30 FPS by default, 15 FPS in Economy.** On compatible displays you can select **120 or 240 FPS**. The engine takes the current Windows refresh rate into account. Actual frame rates depend on your hardware and workload.

**Aurora Pulse** is bundled. Open **Live wallpapers → My wallpapers**. For the standalone `.wwp` package, use the latest engine.

[Aurora Pulse releases (.wwp)][aurora] · [Wallpaper guide](LiveWallpapers.md) · [Install WinWidgetLab](#setup) · [↑ All widgets](#widgets)

<a name="setup"></a>
## Install your first widget

**Windows 10 22H2 x64 and Windows 11 x64.** Tested on Windows 10 only.

1. Open [engine releases][engine]. Expand **Assets** on the newest stable **WinWidgetLab** release and select the Windows x64 installer. [Browse all releases][all].
2. Run the installer. It installs for your Windows account without administrator rights. You can optionally associate `.wwl` files with WinWidgetLab.
3. For widgets in the catalog, select the widget and select **Download → Install**. If you see **Update engine**, update WinWidgetLab first.
4. In **My widgets**, use the gear to adjust the widget's settings. Drag a widget by its header to position it.

Already have a `.wwl` file? Choose **Catalog → Import widget** and check its name, ID and version. Offline, you can import local files, install previously downloaded packages and start installed widgets.

**Tray and opacity.** Minimizing or closing the catalog hides it in the tray. Click the WinWidgetLab icon once to reopen it. Choose **Exit** to quit. All nine widgets remember their opacity. Choose **… → Opacity**, or open appearance settings in GlassDesk.

<a name="catalog"></a>
## Catalog and updates

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="Shots/catalog-dark.png">
    <img src="Shots/catalog-light.png" width="100%" alt="WinWidgetLab catalog with search, filters, widget cards and favorites">
  </picture><br>
  <a href="Shots/catalog-dark.png">Dark theme</a>　·　<a href="Shots/catalog-light.png">Light theme</a>
</p>

Press **Ctrl+F** to search by name or ID. Select the heart to add a widget to **Favorites** before installing it. Switch languages or themes in the catalog header.

WinWidgetLab checks for new widgets and updates at launch and every four hours. Turn off notifications in **Settings** or run a manual check in **Updates → Check widgets**. The engine has a separate update action.

<details>
<summary><strong>Back up your data or roll back an update</strong></summary>

Open **Settings → Data folder**, exit WinWidgetLab from the system tray and copy the entire folder to a separate location. Keep backups private.

If a previous package is available, choose **My widgets → More → Roll back**. Your profile, notes and settings stay in place. Rolling back a package won't undo desktop file moves.

</details>

<details>
<summary><strong>Troubleshoot paused clocks and installation issues</strong></summary>

- **The clock stopped.** Return to the desktop or turn off **Desktop only**. GlassDesk has its own pause settings too.
- **Setup is waiting for WinWidgetLab to close.** Select **Exit** from the tray menu. Closing the catalog keeps the widgets running.
- **A package failed verification.** Refresh the catalog and download the package again. The engine verifies the catalog signature, file size and SHA-256 digest.
- **GlassDesk still shows the old version.** Close its settings, exit WinWidgetLab from the tray and reopen the app.

</details>

<a name="creators"></a>
## Build your own widget

Start with the [FocusNote manifest](SDK/Samples/FocusNote/manifest.json) from the public **widget SDK v1**. A community `.wwl` package needs only `manifest.json`. Choose `clock`, `calendar`, `monitor` or `note` and give your widget a unique ID. The engine renders the widget. The native GlassDesk module is reserved for the official package.

Install the .NET 8 SDK and follow the [widget SDK guide](SDK/README.md) (in Russian) to build and verify your package. Try it in **Catalog → Import widget**. The CLI command `submit` creates a local draft. To [request a review](https://github.com/Therealwh/WinWidgetLab/issues/new?template=widget.yml), include links to the source and package, the license and the SHA-256 digest.

Review access under **Settings → Permissions → Manage**. Grants apply to a widget ID and package SHA-256. A catalog signature grants no data access. The engine and official packages are distributed separately through [GitHub Releases][all].

[↑ Available widgets](#widgets) · [Live wallpapers](#wallpapers) · [Get started](#setup) · [Русский](README.ru.md)

[aurora]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Aurora+Pulse%22
[engine]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Windows+x64+engine%22
[glass]: https://github.com/Therealwh/WinWidgetLab/releases?q=GlassDesk
[clock]: https://github.com/Therealwh/WinWidgetLab/releases?q=NeoClock
[calendar]: https://github.com/Therealwh/WinWidgetLab/releases?q=Daybook
[monitor]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Pulse+PC%22
[note]: https://github.com/Therealwh/WinWidgetLab/releases?q=QuickNote
[all]: https://github.com/Therealwh/WinWidgetLab/releases
[device-hub]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Device+Hub%22
[clipboard-pro]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Clipboard+Pro%22
[voice-commander]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Voice+Commander%22
[quick-ai]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Quick+AI%22
