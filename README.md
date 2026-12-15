# Unity WebGL → GitHub Pages

A modernized version of Benjamin Crocker's UnityWebGLTemplate. Push your Unity project to GitHub and GitHub Actions builds a browser-playable game and deploys it to GitHub Pages.

## Supported editor versions

Designed for Unity 2021 LTS, Unity 2022 LTS, Unity 2023 and Unity 6 (6000.x), including the newer Unity 6.6+ shared-memory fix in GameCI Builder 4.8.2.

The workflow detects the version from `ProjectSettings/ProjectVersion.txt`. No workflow edits are needed after upgrading your Unity project. The exact editor and WebGL module must be available in [GameCI's editor images](https://game.ci/docs/docker/versions/). Preview, alpha, beta and newly released Unity versions may not have an image yet.

## Setup

1. Create a GitHub repository (or use this template). No `gh-pages` branch is required.
2. Extract the template into your repository. Keep the hidden `.github` folder, `.gitignore` and `.gitattributes`.
3. In Unity Hub, create or open a project using your desired editor version. Install **WebGL Build Support** (called Web/Build Support in some editor versions).
4. Copy your project's `Assets/`, `Packages/` and `ProjectSettings/` directories into the repository root. Do not copy `Library/`, `Temp/` or generated build folders.
5. In Unity, add your game scenes to the enabled scene list and verify they build for **WebGL / Web**. In Unity 6, this is under **File → Build Profiles**; older versions use **File → Build Settings**.
6. Set the browser publishing options below, save your project settings, and commit everything.

Your repository should look like this:

```text
your-repo/
├── .github/
│   ├── scripts/
│   └── workflows/main.yml
├── Assets/
├── Packages/
│   └── manifest.json
├── ProjectSettings/
│   └── ProjectVersion.txt
├── .gitignore
└── .gitattributes
```

### Unity Web publishing settings

Switch to the Web/WebGL platform, then open **Edit → Project Settings → Player** and select Web/WebGL. Under **Publishing Settings**:

- Set **Compression Format** to **Disabled** for the simplest GitHub Pages setup. Alternatively, use Gzip or Brotli with **Decompression Fallback** enabled. GitHub Pages cannot be configured with arbitrary response headers.
- Leave native C/C++ multithreading (or Threads Support) disabled, if present. Threaded Web builds require cross-origin isolation headers that a standard Pages deployment does not supply.
- If using a custom WebGL template or streaming assets, prefer relative URLs so the build works at a repository subpath.

Commit the changed settings. The workflow checks for common incompatible compressed output before deploying rather than silently publishing a broken game.

### Configure the Unity license

The original manual `.alf` activation workflow is no longer included. Use the [current GameCI activation instructions](https://game.ci/docs/github/activation/) for your license type instead.

In your GitHub repository, open **Settings → Secrets and variables → Actions → New repository secret**.

For **Unity Personal**:

| Secret | Value |
| --- | --- |
| `UNITY_LICENSE` | Contents of the Unity Personal `.ulf` license file obtained through Unity Hub |
| `UNITY_EMAIL` | Unity account email |
| `UNITY_PASSWORD` | Unity account password |

For **Unity Pro / other supported serial-based licenses**:

| Secret | Value |
| --- | --- |
| `UNITY_SERIAL` | Unity serial key |
| `UNITY_EMAIL` | Unity account email |
| `UNITY_PASSWORD` | Unity account password |

Don't set both license types at once. Never commit the license or your credentials into the repository. Unity Hub's license UI and activation availability vary; see the linked GameCI guide for current instructions and returning a license seat. For organizations using a license server, configure `unityLicensingServer` as described in that guide.

### Enable Pages and build

1. In GitHub, go to **Settings → Pages**.
2. Change **Build and deployment → Source** to **GitHub Actions** (not Deploy from a branch).
3. Push to `main` or visit **Actions → Build To Pages → Run workflow** and choose `main`.
4. When the job completes, open the deployment URL shown in the workflow's Publish to GitHub Pages job, or in **Settings → Pages**.
5. You can also download the standalone `Unity-WebGL` build artifact from the workflow run. To test locally, serve the extracted build with a web server, e.g. `python -m http.server 8000`, rather than opening index.html directly.

The workflow deploys on pushes changing the project or CI files and supports manual builds. Manual builds on branches other than `main` produce a downloadable artifact but do not deploy. If your default branch is named something else, change both the push branch and the two `refs/heads/main` conditions in the workflow.

## Unity 6 Build Profiles

The workflow uses GameCI's ordinary WebGL platform build by default. If your game relies on a specific Unity 6 Build Profile (including a custom scene list or player settings overrides), uncomment `buildProfile` in `.github/workflows/main.yml` and set it to the committed Web profile's actual asset path. Keep the publishing options compatible with Pages in that profile as well.

## Migrating an older copy of the template

- Replace the old `.github/workflows/main.yml` and copy in `.github/scripts/`.
- Delete the obsolete `.github/workflows/activate.yml` and use the license setup above.
- Change Pages publishing source to GitHub Actions. You don't need to delete an old `gh-pages` branch.
- Open your project in the target Unity editor, allow it to upgrade, verify a local Web build, and commit the upgraded project files. This template does not upgrade game assets, packages or C# APIs for you.

## Troubleshooting

| Problem | What to check |
| --- | --- |
| Project missing | The Unity project directories must be at the repository root. |
| Docker image not found | Check that GameCI provides a WebGL image for the exact editor version in ProjectVersion.txt. |
| Activation failed | Verify the appropriate secrets, Unity account, license eligibility and available seats. Refer to GameCI's activation guide. |
| WebGL build fails | Check the Unity console logs from the Actions job. Confirm your code, packages and plugins support the target editor and Web platform. |
| No scenes in build | Enable scenes in Build Settings or your Unity 6 Web Build Profile. |
| Compression error / browser cannot load game | Disable compression or enable decompression fallback, commit settings, and rebuild. |
| Browser SharedArrayBuffer error | Disable Web native multithreading or choose hosting that supports cross-origin isolation headers. |
| Pages deploy forbidden | Check Pages source, Actions permissions, and github-pages environment branch protection. |
| First build runs slowly / disk full | Unity images and imports are large; cache helps on later runs, but large projects may need a larger runner. |

## Credits

Original template by Benjamin Crocker, MIT-licensed. See [LICENSE.md](LICENSE.md).

References: [GameCI Builder](https://game.ci/docs/github/builder/), [GameCI releases](https://github.com/game-ci/unity-builder/releases), [GitHub Pages custom workflows](https://docs.github.com/en/pages/getting-started-with-github-pages/using-custom-workflows-with-github-pages), [Unity decompression fallback](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerSettings.WebGL-decompressionFallback.html).
