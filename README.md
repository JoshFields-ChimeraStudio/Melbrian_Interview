# Quetz Coding Challenge: Build and Run (macOS + VS Code)

This folder contains a simplified version of the **Quetz** game-hosting Storefront. It has two projects that run together:

| Project | What it is | URL when running |
| --- | --- | --- |
| `BlazorApp1` | The Storefront website (Blazor Server + MudBlazor). | https://localhost:7206 |
| `WebApplication1` | A small API that stands in for the Products and Shopping Cart services. Uses an in-memory database. | https://localhost:7152 (Swagger at https://localhost:7152/swagger) |

The Storefront calls the API at `https://localhost:7152`, so **both must be running** for pages to show data.

Your interviewer will explain the task. This file only covers getting set up.

---

## 1. Install the prerequisites

### .NET 8 SDK

Both projects target **.NET 8**.

1. Download the **.NET 8.0 SDK** macOS installer from <https://dotnet.microsoft.com/download/dotnet/8.0>.
   - Apple Silicon (M1–M4): choose **Arm64**.
   - Intel Mac: choose **x64**.
2. Run the installer, then open a **new** Terminal window and check:

   ```bash
   dotnet --list-sdks
   ```

   You should see a line starting with `8.0.`. Newer SDKs (9, 10) can be installed alongside it, but the 8.0 SDK must be there to run the apps.

### VS Code extensions

1. Install [Visual Studio Code](https://code.visualstudio.com/) if you don't have it.
2. Install the **C# Dev Kit** extension (`ms-dotnettools.csdevkit`). It also installs the C# extension.
3. Optional: **REST Client** (`humao.rest-client`) to send the sample requests in `WebApplication1/WebApplication1.http`.

When you open the folder, VS Code offers to install both, because they are listed in `.vscode/extensions.json`.

### Trust the HTTPS development certificate

Both apps use HTTPS on localhost. Run this once:

```bash
dotnet dev-certs https --trust
```

macOS asks for your password to add the certificate to your keychain. **Don't skip this.** Without it, the Storefront can't call the API, and pages load with no servers, subscriptions or cart.

---

## 2. Open the project

In VS Code, choose **File > Open Folder…** and pick this folder (the one containing `BlazorApp1.sln` and this README). Or, from Terminal:

```bash
cd path/to/this/folder
code .
```

C# Dev Kit loads the solution, and both projects appear in the **Solution Explorer** panel. The first load restores NuGet packages, which can take a minute.

---

## 3. Build

Press **⇧⌘B** (Terminal > Run Build Task). This runs the `build` task in `.vscode/tasks.json`, which builds both projects.

Or, from the terminal in this folder:

```bash
dotnet build BlazorApp1.sln
```

Warnings are expected; there should be **0 errors**.

---

## 4. Run

### Option A: Run and debug both apps from VS Code (recommended)

1. Open the **Run and Debug** view (**⇧⌘D**).
2. Choose **API + Storefront** from the drop-down at the top.
3. Press **F5**.

VS Code builds the solution, starts the API and then the Storefront, and opens https://localhost:7206 in your browser. Breakpoints work in both projects. **⇧F5** stops both.

The single-project entries (**API (WebApplication1)** and **Storefront (BlazorApp1)**) don't build first. Use them only after a build, for example to restart one app on its own.

### Option B: Run from the terminal

Open two terminals in VS Code (**⌃`**, then the **+** button), both in this folder.

Terminal 1, the API:

```bash
dotnet run --project WebApplication1/WebApplication1.csproj --launch-profile https
```

Terminal 2, the Storefront:

```bash
dotnet run --project BlazorApp1/BlazorApp1.csproj --launch-profile https
```

Then open https://localhost:7206. Press **⌃C** in each terminal to stop.

### Hot reload while working on the UI

To see `.razor` and `.css` changes without restarting, run the Storefront with `dotnet watch` instead (the API still needs to be running):

```bash
dotnet watch run --project BlazorApp1/BlazorApp1.csproj --launch-profile https
```

Some changes, such as new files or changed method signatures, need a restart. `dotnet watch` tells you when, and pressing **⌃R** in that terminal restarts it.

---

## 5. Look around

| Page | Path |
| --- | --- |
| Home | `/` |
| Subscriptions | `/services/subscriptions` |
| Hosting (pre-built servers) | `/services/hosting` |
| Cart | The cart icon in the top bar |

- **Data:** the API seeds an in-memory database every time it starts. Restart the API to reset the cart.
- **Calling the API directly:** use Swagger at https://localhost:7152/swagger, or open `WebApplication1/WebApplication1.http` and click **Send Request** above a request (needs REST Client).

---

## Troubleshooting

| Problem | Fix |
| --- | --- |
| Pages load but show no servers, subscriptions or cart items. | The API isn't running, or the certificate isn't trusted. Check that the API is running, then run `dotnet dev-certs https --trust` again. If that doesn't help: `dotnet dev-certs https --clean`, then `dotnet dev-certs https --trust`, then restart both apps. |
| Browser warns that the connection isn't private. | Same certificate fix as above, then restart the browser. |
| `You must install or update .NET to run this application` | The .NET 8 SDK is missing. Install it (step 1) and open a new terminal. |
| `Address already in use` (port 7152 or 7206) | An earlier run is still going. Find it with `lsof -i :7152` (or `:7206`) and stop it with `kill <PID>`. |
| Odd build or restore errors right after copying the folder. | Delete the old build output and rebuild: `rm -rf BlazorApp1/bin BlazorApp1/obj WebApplication1/bin WebApplication1/obj`, then `dotnet build BlazorApp1.sln`. |
| Solution Explorer is empty or C# features (IntelliSense, go to definition) don't work. | Wait for the first restore to finish (see the status bar), then run **Developer: Reload Window** from the Command Palette (**⇧⌘P**). |
