param([string]$Managed = (Join-Path $PSScriptRoot '..\..\..\hollow_knight_Data\Managed'))
$ErrorActionPreference='Stop'
$Managed=(Resolve-Path $Managed).Path
$name='BenchwarpInAtlas'
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$refs='Newtonsoft.Json','mscorlib','System','System.Core','netstandard','UnityEngine.ImageConversionModule','UnityEngine.CoreModule','UnityEngine.IMGUIModule','UnityEngine.InputLegacyModule','UnityEngine.TextRenderingModule','UnityEngine','PlayMaker','Assembly-CSharp','MMHOOK_Assembly-CSharp','Assembly-CSharp-firstpass' | ForEach-Object {"/r:$Managed\$_.dll"}
$dep=Join-Path $PSScriptRoot '..\CursorInInventory\CursorInInventory.dll'
if (!(Test-Path $dep)) { $dep=Join-Path $Managed 'Mods\CursorInInventory\CursorInInventory.dll' }
$refs+="/r:$dep"
& $csc /nologo /target:library /nostdlib /noconfig /optimize+ /codepage:65001 @refs "/out:$PSScriptRoot\$name.dll" "$PSScriptRoot\$name.cs"
if ($LASTEXITCODE) { throw "Compilation failed for $name" }
