<p align="center"><strong>English</strong>　·　<a href="LiveWallpapers.ru.md">Русский</a></p>

<h1 align="center">Live wallpapers</h1>
<p align="center"><strong>Aurora Pulse 1.1.0</strong>　·　Included with <a href="README.md#setup">WinWidgetLab 1.4.0</a> for Windows x64</p>

<p align="center">
  <a href="#apply"><strong>Apply</strong></a>　·　<a href="#playback">Quality and FPS</a>　·　<a href="#pause">Automatic pause</a>　·　<a href="#package">Create a wallpaper</a>　·　<a href="#api">WebView2 API</a>　·　<a href="#tests">Checklist</a>
</p>

<a href="Shots/aurora-pulse.webp"><img src="Shots/aurora-pulse.webp" width="100%" alt="Aurora Pulse with northern lights reflected in a mountain lake"></a>

**Aurora Pulse runs offline.** Watch the northern lights move across the lake, add a system metrics panel or keep the poster as your Windows background. Both the animated graphics and the static poster support up to **4K (3840×2160)**.

[Separate Aurora Pulse package (.wwp)][aurora] · Requires **WinWidgetLab 1.4.0 or later** · [Back to WinWidgetLab](README.md#wallpapers)

<a name="apply"></a>
## Apply Aurora Pulse

1. Open **Live wallpapers → My wallpapers**. The bundled copy is ready to use on a fresh install. Select **Preview** to see the scene.
2. Choose a monitor or **All displays** above the library and select **Apply**. Review the requested data and reasons. All five permissions are optional. The animation works even if you decline them all.
3. To use different scenes, select each monitor in turn and apply a wallpaper. Check the assignments under **Active**. Recheck display names after reconnecting a monitor.

| Control | What happens on the selected displays |
| --- | --- |
| **Pause** / **Resume** | Freeze the scene or restart it once the pause conditions clear. |
| **Stop** | The button with the vector stop icon on the active card ends playback. The wallpaper stays in your library. |
| **More → Set as static** | Windows keeps the poster after you exit. To restore your previous background, select it again in Windows personalization settings. |

### Find, import and update wallpapers

- **Browse.** Open **All** to search by name or filter by category. Check the author, version, size and minimum engine version. The heart adds a card to **Favorites**.
- **Restore.** If you removed Aurora Pulse with **More → Remove**, choose **All → Aurora Pulse → Download**. The engine can reinstall the bundled copy offline.
- **Import.** For a manual install, expand **Assets** in [Aurora Pulse releases][aurora] and select `aurora-pulse-1.1.0.wwp`. Choose **Import .wwp**, review the permissions and confirm. Skip this step if you already have the same version. Widgets use `.wwl` files.
- **Update.** Wallpapers have a separate signed catalog. Select **Check for updates → Updates**, then **Update** on the card. The engine checks the catalog signature, package size, SHA-256, manifest details and minimum engine version.

### If the scene stays still

Animation requires the stable [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/). If the launcher reports it missing, choose **Get Runtime**, install it and restart WinWidgetLab. Static display remains available without the runtime. The desktop layer depends on Explorer's `Progman` and `WorkerW` window layout. If the scene fails to attach behind the icons, use a static background and record the Windows build.

<a name="playback"></a>
## Quality and frame rate

Open **Live wallpapers → Wallpaper settings**. The defaults are **Balanced** and **30 FPS**, with the panel and automatic resume enabled.

| Mode | Frame rate limit |
| --- | --- |
| **Economy** | 15 FPS with simpler effects, regardless of the selected limit. |
| **Balanced** / **Quality** | Choose 15, 24, 30 or 60 FPS, or **120 or 240 FPS** on compatible displays. Aurora Pulse adjusts canvas resolution, star count and reflection detail. |

> [!NOTE]
> The engine takes the refresh rate currently set in Windows for each display into account. If a 240 Hz display is set to 60 Hz, selecting 240 FPS cannot make it show 240 frames per second. Check **Settings → System → Display → Advanced display** in Windows. The selected frame rate is a target. Actual performance depends on hardware, resolution and other workloads.

<a name="pause"></a>
## Automatic pause and system metrics

| Setting | Effect |
| --- | --- |
| Foreground browser | On by default for Chrome, Edge, Firefox, Brave, Opera and Vivaldi. A background process or minimized window alone does not trigger this rule. |
| Games and full-screen apps | Both rules default to on. Game detection uses a limited list of process names. The independent full-screen rule checks whether the foreground client area covers the monitor. Maximizing a window may leave the taskbar visible. |
| Other apps and custom list | Enable **When any other app is active** for a broad rule. For specific apps, enter names such as `editor.exe, game.exe` under **Additional apps that pause animation** and choose **Save list**. Remove names and save again to undo. |
| Scope | By default an app pauses all displays. Enable **Pause only on the display with the active app** to use the monitor with the largest overlap. Optional battery and Remote Desktop rules still apply across displays. |
| Resume | Returning to the desktop normally restarts animation. Use **Resume** after a manual pause or with automatic resume disabled. Check for another active rule if playback stays paused. |

On a transition to static mode, the engine tries to capture the loaded scene with `CapturePreviewAsync`. It displays the snapshot or falls back to `poster.webp`, then closes the WebView. The scene's JavaScript stops. A snapshot may show frozen readings. Resuming creates a new page, so animation can restart from the beginning.

**Show system metrics panel** controls visibility. Use **More → Permissions** on the card to grant or revoke data access. Hiding the panel does not revoke grants. Aurora Pulse hides unavailable readings and hides the panel when there are no readings.

<a id="package"></a>
## Create a `.wwp` package

Create a separate source directory with your own ID and artwork. Link local files from `index.html` using `<link rel="stylesheet" href="style.css">` and `<script src="scene.js" defer></script>`. Use relative paths without query strings.

| ZIP location | Required content and limits per file |
| --- | --- |
| `wallpaper.json` | UTF-8 manifest, up to 64 KiB |
| `index.html`, `*.css`, `*.js` | UTF-8 HTML plus at least one stylesheet and one script at the root, up to 2 MiB each |
| `preview.webp`, `poster.webp` | Required catalog preview and static background, up to 16 MiB each |
| `assets/` | Optional PNG, JPEG (`.jpg` or `.jpeg`), WebP up to 16 MiB each and WOFF2 up to 4 MiB each. No subdirectories. |

Both the archive and the uncompressed total have a 32 MiB limit. Include at most 128 nonempty files. Use lowercase filenames with one extension. Stems must match `[a-z0-9][a-z0-9_-]{0,63}`. Avoid Windows device names. The reader checks ZIP structure, paths, duplicates, sizes and media types. Links, traversal paths, native code, shell scripts, SVG and video are excluded.

### Manifest v1

Use exactly these 16 fields. Choose a unique 3–32 character ID using lowercase ASCII letters and digits separated by single hyphens. Use `X.Y.Z` versions without leading zeros. Set `minEngine` to the earliest compatible engine version, here `1.4.0`. Keep the ID and increment `version` for an update.

```json
{
  "formatVersion": 1,
  "id": "lake-light",
  "name": "Lake Light",
  "description": "Light moving across a lake",
  "author": "Example",
  "version": "1.0.0",
  "minEngine": "1.4.0",
  "category": "Nature",
  "type": "html",
  "entry": "index.html",
  "preview": "preview.webp",
  "poster": "poster.webp",
  "responsive": true,
  "fps": 30,
  "quality": "balanced",
  "permissions": []
}
```

Use `permissions: []` for a scene without metrics. For each requested group include its `id`, a specific `reason` and a Boolean `required`. Mark a request required only if the scene cannot run without it. The declaration alone grants no access. Unknown or duplicate IDs fail validation.

Example of an optional [permission](#api) for the CPU meter

```json
{"id":"system.cpu.read","reason":"Show CPU usage on the panel","required":false}
```

### Package and verify locally

Save the files in a ZIP32 archive with the `.wwp` extension. Put `wallpaper.json` at the root. Use Store or Deflate with CRC-32 and sizes in the local headers. Keep files in central directory order. Omit directory entries, encryption, extra fields, data descriptors and comments.

To check a downloaded package, run PowerShell in the folder containing the file. Compare the result with a SHA-256 digest from a trusted source before importing.

```powershell
Get-FileHash -LiteralPath '.\aurora-pulse-1.1.0.wwp' -Algorithm SHA256
```

A matching hash confirms that the file matches the reference copy. It cannot establish authorship or test rendering. Check the ID and version on import, then try **Preview**.

<a id="api"></a>
## WebView2 API and permissions

Listen in an external script. The engine sends an object in `e.data` through a one-way channel. This example displays the latest CPU value in `<output id="cpu" hidden></output>` when permitted. Request `system.cpu.read` first.

```js
const output = document.getElementById('cpu');
let panel = false;
window.chrome.webview.addEventListener('message', e => {
  const m = e.data;
  if (m?.type === 'config') {
    panel = m.panel;
    document.documentElement.lang = m.english ? 'en' : 'ru';
    if (!panel) output.hidden = true;
  } else if (m?.type === 'stats') {
    output.hidden = !panel || !Number.isFinite(m.cpu);
    output.textContent = output.hidden ? '' : `CPU ${m.cpu}%`;
  } else if (m?.type === 'pause') {
    document.getAnimations().forEach(animation => animation.pause());
  }
});
```

- `type: "config"` carries the effective `fps`, `quality` (`eco`, `balanced`, `quality`), `panel` (Boolean) and `english` (true for English, false for Russian). Honor the runtime settings in your drawing loop.
- `type: "stats"` replaces the previous snapshot. Unavailable or denied fields are **absent**. Clear stale values and preserve valid zeros. Temperature, audio and media session data are outside this API.
- `type: "pause"` signals the scene to stop. Cancel pending animation frames and timers as well as CSS animations. Initialize on each page load without waiting for a `resume` message.

| Permission group | `stats` fields | Meaning |
| --- | --- | --- |
| `system.cpu.read` | `cpu`, `cpuName` | CPU usage (%) and model name |
| `system.gpu.read` | `gpu`, `gpuName` | GPU usage (%) and model name |
| `system.memory.read` | `memory` | RAM used (%) |
| `system.disk.read` | `disk` | System drive space used (%) |
| `network.statistics.read` | `rx`, `tx` | Receive and transmit rates in KiB/s. No network access. |

### Runtime limits and optimization

WebView2 serves validated files from memory at a virtual HTTPS origin in an isolated InPrivate profile. The content security policy blocks inline scripts and styles, external resources, frames and workers. Network access, arbitrary file access, pop-ups, navigation, downloads and .NET host objects are disabled. There is no command channel back to the engine. Keep the runtime current and review unfamiliar JavaScript before import.

Use a single `requestAnimationFrame` loop and skip draws until the next frame is due. Stop work when the page is hidden. Reuse layers and DOM nodes, cap canvas size independently of DPI and update gauges only on `stats`. For example, limit the star count and draw reflections at a lower resolution. Check each quality mode on integrated graphics and multiple displays.

### Licenses

Check the Microsoft WebView2 terms and the license for every dependency, font, image and script before distribution. Review attribution and commercial use requirements. Use your own artwork or obtain permission to redistribute it.

<a id="tests"></a>
## Wallpaper checklist

Use these scenarios to check your own setup. Record the Windows build, engine and runtime versions, CPU, GPU, driver, RAM and power source. Note the resolution, refresh rate and scaling for each display. Record expected and actual behavior and flag any skipped checks.

<details>
<summary><strong>Desktop, permissions and display checks</strong></summary>

| Action | Expected result |
| --- | --- |
| 1. Preview and apply Aurora Pulse offline. Move icons, open Start and switch windows. | The aurora and reflection move behind icons. Explorer, the taskbar and other windows accept input. |
| 2. Import a valid test package with a distinct ID. Try a truncated copy, a missing poster, an unknown permission and a package requiring a newer engine. | The valid package appears in **My wallpapers**. Invalid or incompatible inputs leave the current installation intact. |
| 3. Deny all optional requests, grant CPU only, revoke it and toggle the panel. Switch languages, FPS and quality. Restart the app. | Only permitted readings appear. The scene runs without readings. Check localized labels, saved settings and assignments. Economy targets 15 FPS. |
| 4. Pause and resume repeatedly. Try **Set as static** and test on a machine without the runtime if available. | A snapshot or poster remains visible without a running scene. No black layer or accumulating renderers. The poster works without WebView2. Animation returns with the runtime. |
| 5. Leave a browser in the background, focus it, then minimize it. Repeat with a full-screen game and a listed windowed process. Remove the process and disable automatic resume. | Focus changes trigger the matching rules only. The desktop resumes automatically when enabled. Otherwise use **Resume**. Verify battery and remote session rules separately where available. |
| 6. Apply one scene to all displays, then different scenes. Try 1080p, 1440p and 4K with mixed DPI. Move the browser between screens with per-display pause off and on. Disconnect and reconnect a monitor. | Check scaling, correct screen assignments and pause scope. No orphan windows or duplicate layers after reconnecting. |
| 7. Restart Windows Explorer from Task Manager. Then sleep and wake the PC. | Check that one layer returns behind icons on each assigned display and respects current pause conditions. |
| 8. Stop, remove and reinstall Aurora Pulse offline. Apply again, then exit WinWidgetLab fully. | Removal clears active assignments. The bundled copy remains available. The Windows background returns on exit and the app's WebView2 descendants terminate. Exclude unrelated WebViews. |

</details>

### Compare resource use

Use the same displays, power plan, panel grants and Balanced 30 FPS settings across runs. Close unrelated widgets. Compare **Static** (ordinary Windows wallpaper, app closed), **Active** (Aurora Pulse on the desktop), **Browser** (foreground browser) and **Game** (full-screen game). Repeat the browser and game workloads with WinWidgetLab closed to isolate their own cost.

Compare CPU and GPU usage, working set, private memory and process counts over equal intervals. Include the engine and its WebView2 child processes. Check whether paused load approaches the matching baseline and whether memory grows over repeated cycles. Leave unavailable counters blank.

[↑ Apply Aurora Pulse](#apply) · [Quality and FPS](#playback) · [WinWidgetLab](README.md#wallpapers) · [Русский](LiveWallpapers.ru.md)

[aurora]: https://github.com/Therealwh/WinWidgetLab/releases?q=%22Aurora+Pulse%22
