param(
    [Parameter(Mandatory=$true)][string]$GameDir,
    [Parameter(Mandatory=$true)][string]$CompilerDll,
    [string]$OutputDir = (Join-Path $PSScriptRoot 'port-build')
)
$ErrorActionPreference = 'Stop'
$managed = Join-Path $GameDir 'KSP2_x64_Data/Managed'
$required = @('mscorlib.dll','System.dll','System.Core.dll','netstandard.dll','Ksp2Redux.dll','UitkForKsp2.dll','UnityEngine.dll','UnityEngine.CoreModule.dll','UnityEngine.UIElementsModule.dll','UnityEngine.InputLegacyModule.dll','UnityEngine.PropertiesModule.dll','Unity.ResourceManager.dll','Unity.Addressables.dll','UnityEngine.AssetBundleModule.dll','UnityEngine.UI.dll','UnityEngine.UIModule.dll','UnityEngine.IMGUIModule.dll','UnityEngine.TextRenderingModule.dll','UnityEngine.ImageConversionModule.dll')
$refs = foreach ($dll in $required) {
    $file = Join-Path $managed $dll
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing game reference: $dll" }
    '/r:' + $file
}
if (!(Test-Path -LiteralPath $CompilerDll -PathType Leaf)) { throw 'Roslyn csc.dll not found' }
New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
$sources = Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'Assets/DockingAlignmentDisplay/Code') -Recurse -Filter '*.cs' | Select-Object -ExpandProperty FullName
& dotnet $CompilerDll /nologo /target:library /langversion:latest /nostdlib+ /optimize+ ('/out:'+(Join-Path $OutputDir 'DockingAlignmentDisplay.dll')) $refs $sources
if ($LASTEXITCODE -ne 0) { throw "Compiler failed: $LASTEXITCODE" }