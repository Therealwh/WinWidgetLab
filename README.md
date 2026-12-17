<p align="center"><strong>English</strong> · <a href="README.ru.md">Русский</a></p>

<h1 align="center">WinWidgetLab</h1>
<p align="center">
  <strong>One desktop panel or a handful of small widgets?</strong><br>
  Keep the weather, clock and system stats together in GlassDesk, or arrange individual widgets around your work.
</p>

> [!IMPORTANT]
> **Install the [WinWidgetLab engine 1.1.0][engine] first.** Every `.wwl` file requires the engine. A widget package cannot run on its own.
>
> **Windows 10 / 11 x64** · Windows 11 has not been tested.

<p align="center">
  <a href="https://github.com/Therealwh/WinWidgetLab/releases/download/engine-v1.1.0/WinWidgetLab-Setup-1.1.0-win-x64.exe"><strong>Download WinWidgetLab 1.1.0 for Windows x64 (.exe)</strong></a><br>
  <a href="#installation">Installation</a> · <a href="#widget-gallery">Five widgets</a> · <a href="#settings-and-updates">Settings and updates</a> · <a href="#troubleshooting">Help</a> · <a href="#for-creators">For creators</a>
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="Shots/catalog-dark.png">
    <img src="Shots/catalog-light.png" alt="WinWidgetLab catalog with widget cards, search and library navigation" width="100%">
  </picture>
  <br>
  <a href="Shots/catalog-dark.png">View dark catalog</a> · <a href="Shots/catalog-light.png">View light catalog</a>
</p>

## Installation

1. **Every `.wwl` file requires the [WinWidgetLab engine][engine].** Run `WinWidgetLab-Setup-1.1.0-win-x64.exe`. Setup installs WinWidgetLab for your Windows account without administrator rights.
2. To open `.wwl` files by double-clicking, enable the file association during setup. Setup preserves existing associations. Select **Install**, then **Finish**. If the catalog opens in Russian, select **EN**.
3. Open **Catalog** and choose a widget. If it requires a newer engine, select **Updates → Update engine** first. Finish setup, reopen WinWidgetLab and return to the widget.
4. **Download → Install** applies to all five widgets. Select **Download** on each widget you want to get from GitHub. When the download finishes, select **Install**.

The engine includes descriptions and local screenshots for all five widgets. It contains no widget packages, so you can browse the catalog offline before downloading anything.

| Already have the package? | What you can do offline |
| --- | --- |
| Downloaded in WinWidgetLab | Select **Install** on the widget card. No second download is needed. |
| Saved a `.wwl` from a direct link | In WinWidgetLab, select **Catalog → Import widget**. Choose the file and check its name, version and ID before confirming installation or replacement. |
| Already installed | Start the widget from **My widgets**. Online features such as weather still need a connection. |

## Widget gallery

Use these direct downloads if you want a specific package to import. **Each `.wwl` requires the [WinWidgetLab engine][engine].** GlassDesk here is the widget, not the standalone application.

| Preview | On your desktop | Download for import |
| :---: | --- | --- |
| <img src="Shots/glassdesk.png" width="260" alt="GlassDesk panel with clock, weather and system readings"> | **GlassDesk**<br>Check the weather, disk space and PC activity alongside the clock. Add quick links to sites you visit often. Weather requires internet access. | [GlassDesk 1.2.1 · .wwl](https://github.com/Therealwh/WinWidgetLab/releases/download/wwl-glassdesk-v1.2.1/glassdesk-1.2.1.wwl)<br>Requires the [WinWidgetLab engine][engine] |
| <img src="Shots/neoclock.png" width="260" alt="NeoClock with a row of 60 second marks"> | **NeoClock**<br>Read the local time in 24-hour format. The scale fills one tick per second, with the day and date underneath. | [NeoClock 1.0.0 · .wwl](https://github.com/Therealwh/WinWidgetLab/releases/download/wwl-neoclock-v1.0.0/neoclock-1.0.0.wwl)<br>Requires the [WinWidgetLab engine][engine] |
| <img src="Shots/daybook.png" width="260" alt="Daybook month grid with today highlighted"> | **Daybook**<br>See the current month at a glance. Weeks start on Monday, weekends use an accent color and today has its own highlight. | [Daybook 1.0.0 · .wwl](https://github.com/Therealwh/WinWidgetLab/releases/download/wwl-daybook-v1.0.0/daybook-1.0.0.wwl)<br>Requires the [WinWidgetLab engine][engine] |
| <img src="Shots/pulsepc.png" width="260" alt="Pulse PC with separate CPU, GPU and RAM meters"> | **Pulse PC**<br>Compare CPU, GPU and memory usage on three meters. A dash means the reading is unavailable, not zero. | [Pulse PC 1.0.0 · .wwl](https://github.com/Therealwh/WinWidgetLab/releases/download/wwl-pulsepc-v1.0.0/pulsepc-1.0.0.wwl)<br>Requires the [WinWidgetLab engine][engine] |
| <img src="Shots/quicknote.png" width="260" alt="QuickNote desktop note with save status"> | **QuickNote**<br>Type directly on the note. It saves to your local profile automatically. Press **Ctrl+S** to save immediately. | [QuickNote 1.0.0 · .wwl](https://github.com/Therealwh/WinWidgetLab/releases/download/wwl-quicknote-v1.0.0/quicknote-1.0.0.wwl)<br>Requires the [WinWidgetLab engine][engine] |

## Settings and updates

- In **Catalog**, press **Ctrl+F** to search by name or ID. Filter by type or source, or sort by **Active first**. Select the heart on a card to save it to **Favorites** without installing it.
- In **My widgets**, start or stop individual widgets. Select the gear for **Widget settings**. Drag a small widget by its title bar and open its **…** menu to adjust size, opacity or **Behind other windows**. GlassDesk has its own appearance settings.
- Use **RU / EN** to switch languages and the dark theme toggle to change the catalog appearance. In **Settings**, enable **Auto-start** to launch at sign-in. **Desktop only** can pause live readings while another window is in focus.
- Reminders about new widgets and updates appear when WinWidgetLab starts and every four hours while it is running. You can turn these reminders off in **Settings**. To check manually, select **Updates → Check widgets**. The engine has a separate **Update engine** action.
- Closing the catalog leaves widgets running. Double-click the WinWidgetLab tray icon to reopen it, or right-click and choose **Exit** to stop the app and its widgets.

## Profiles, backups and rollback

**Remove** keeps the widget profile. Uninstalling WinWidgetLab also leaves profiles and settings on the computer. QuickNote stores text locally, so keep a separate copy of important notes.

To back up the library, select **Settings → Data folder → Open**, exit WinWidgetLab from the tray, then copy the entire folder to a separate location. Keep the backup private.

If a widget update causes problems, try **My widgets → More → Roll back** before removing the widget. This option appears when a previous package is available. It switches the widget version, not the contents of your profile.

> [!CAUTION]
> GlassDesk’s **Sort desktop** moves actual files. Review the proposed destinations before choosing **Move files**. A widget rollback does not undo file moves.

## Troubleshooting

| Problem | Try this |
| --- | --- |
| Windows asks which app opens `.wwl` | Install the [WinWidgetLab engine][engine], then use **Catalog → Import widget**. Double-clicking is optional. |
| Setup says WinWidgetLab is running | Choose **Exit** from the tray icon, then **Retry** in setup. Closing the catalog alone is not enough. |
| The online catalog is unavailable | Widget descriptions and screenshots remain available offline. You can import a saved `.wwl`, install a package already downloaded by WinWidgetLab, and run installed widgets without the catalog. Once connected, go to **Updates → Check widgets** and read the status at the bottom of the window. |
| An official package fails verification | Refresh the catalog and download the package again from its card. WinWidgetLab checks the catalog signature and verifies the size and SHA-256 of catalog downloads. Do not bypass a failed check. |
| GlassDesk still shows the old version | Close its settings, exit WinWidgetLab from the tray and relaunch it to load the new module. |
| The clock or meters seem stuck | Return to the desktop or turn off **Desktop only**. GlassDesk also has its own pause settings. |

## Public repository

**Only the SDK source code is public.** The repository contains the two README files and the `SDK`, `Shots`, `Catalog` and `.github` directories. The engine and the five widgets are available as downloads, not as source code.

## For creators

Start with the [FocusNote manifest](SDK/Samples/FocusNote/manifest.json) and the [SDK guide (Russian)](SDK/README.md). Community widgets use a single `manifest.json` with a unique ID and one of four types: `clock`, `calendar`, `monitor` or `note`. The engine draws the widget. Do not include scripts, executables or DLLs.

With the .NET 8 SDK, use `init` to start a project, `pack` to build a `.wwl` and `verify` to check it. Test it in WinWidgetLab through **For creators → Import**.

`submit` only prepares a local draft. To request review, include links to the package and source, the license and SHA-256 in the [widget submission form](https://github.com/Therealwh/WinWidgetLab/issues/new?template=widget.yml). Review and send it yourself. A successful format check does not publish the widget.

[engine]: https://github.com/Therealwh/WinWidgetLab/releases/download/engine-v1.1.0/WinWidgetLab-Setup-1.1.0-win-x64.exe
