
## Redux snapshot compatibility (26w47a)

The runtime port uses the new SpaceWarp2 configuration API and PanelRenderer window roots. The docking HUD is created with explicit UI Toolkit styles instead of depending on the older USS layout. Signed X/Y offset is shown in addition to the existing range, closing velocity, tangent offset and tangent velocity.

Tested in KSP2 Redux 0.2.9.0.109473-beta (26w47a): mod registration, campaign loading, HUD, live dock-target measurements, and successful docking between two S-size ports. The Unity Editor / SDK package build was not exercised.

### Standalone DLL build (Windows)

With an existing game installation and the .NET 8 runtime, obtain Microsoft.Net.Compilers.Toolset 4.11.0 from NuGet and extract it. Run:

~~~powershell
./build-redux.ps1 -GameDir <installed-game-directory> -CompilerDll <toolset-directory>/tasks/netcore/bincore/csc.dll
~~~

The output is a DLL, not a redistributable game. Keep the official DAD release addressables (the toolbar icon is loaded from them), replace its DLL with the built DLL, and use the updated swinfo.json. No game assemblies, save files, or compiled output are included in this source change.
