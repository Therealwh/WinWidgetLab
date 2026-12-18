<p align="center"><strong>English</strong>　·　<a href="README.ru.md">Русский</a></p>

<h1 align="center">WinWidgetLab</h1>
<p align="center"><strong>Widgets and live wallpapers for your Windows desktop</strong><br>One engine for clocks, weather, calendars, notes and PC monitoring.</p>

<p align="center">
  <a href="#widgets"><strong>↓ Available widgets</strong></a>　·　<a href="#wallpapers">Live wallpapers</a>　·　<a href="#setup">Get started</a>　·　<a href="#catalog">Catalog</a>　·　<a href="#creators">Build a widget</a>
</p>

<a href="#widgets"><img src="Shots/desktop.png" width="100%" alt="Five WinWidgetLab widgets arranged together. Jump to the gallery"></a>

Build a desktop that fits the way you work. Put a clock above your calendar and keep a note beside it for today's tasks. Prefer a single panel? GlassDesk combines the forecast, PC activity and shortcuts to your favorite sites.

**Install the [WinWidgetLab engine][engine] once.** Pick your widgets in the catalog. Every `.wwl` package needs the engine to run. You can start, stop and update each widget independently.

**WinWidgetLab 1.4.0 includes [Aurora Pulse 1.1.0](#wallpapers).** Open **Live wallpapers → My wallpapers** to try it without a separate download.

<a name="widgets"></a>
## Available widgets

[GlassDesk](#glassdesk)　·　[NeoClock](#neoclock)　·　[Daybook](#daybook)　·　[Pulse PC](#pulse-pc)　·　[QuickNote](#quicknote)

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

<a name="wallpapers"></a>
## Live wallpapers

[Apply a wallpaper](LiveWallpapers.md#apply)　·　[Quality and FPS](LiveWallpapers.md#playback)　·　[Automatic pause](LiveWallpapers.md#pause)　·　[Create a wallpaper](LiveWallpapers.md#package)

### Aurora Pulse

**Northern lights over a mountain lake.** Watch the ribbons of light shift across the sky and ripple in the water. The scene runs offline, with or without the system metrics panel.

<p align="center"><a href="Shots/aurora-pulse.webp"><img src="Shots/aurora-pulse.webp" width="100%" alt="Aurora Pulse with northern lights reflected in a mountain lake"></a></p>

- **One display or all of them.** Choose a display above the library and select **Apply**. Use the **Stop** button with its vector icon on the active card to end playback without removing the wallpaper.
- **Up to 4K (3840×2160).** Use the animated scene or set its poster as your Windows background. The poster stays in place when you exit WinWidgetLab.
- **30 FPS by default, 15 FPS in Economy.** On compatible displays you can select **120 or 240 FPS**. The engine takes the current Windows refresh rate into account. Actual frame rates depend on your hardware and workload.

**Aurora Pulse 1.1.0** comes with WinWidgetLab 1.4.0. The separate `.wwp` package requires **WinWidgetLab 1.4.0 or later**.

[Aurora Pulse releases (.wwp)][aurora] · [Wallpaper guide](LiveWallpapers.md) · [Install WinWidgetLab](#setup) · [↑ All widgets](#widgets)

<a name="setup"></a>
## Install your first widget

**Windows 10 22H2 x64 and Windows 11 x64.** Tested on Windows 10 only.

1. Open [engine releases][engine]. Expand **Assets** on the newest stable **WinWidgetLab** release and select `WinWidgetLab-Setup-…-win-x64.exe`. [Browse all releases][all].
2. Run the installer. It installs for your Windows account without administrator rights. You can optionally associate `.wwl` files with WinWidgetLab.
3. Open **Catalog**, pick a widget and select **Download → Install**. If you see **Update engine**, update WinWidgetLab first.
4. In **My widgets**, use the gear to adjust the widget's settings. Drag a widget by its header to position it.

Already have a `.wwl` file? Choose **Catalog → Import widget** and check its name, ID and version. Offline, you can import local files, install previously downloaded packages and start installed widgets.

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
