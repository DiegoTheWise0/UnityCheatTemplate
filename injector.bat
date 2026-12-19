<# :
@echo off
rem Batch launcher. Everything below the closing comment marker is PowerShell.
rem Usage: injector.bat [-Action Inject ^| Build]
set "SCRIPT_PATH=%~f0"
powershell -NoProfile -ExecutionPolicy Bypass -Command "& ([ScriptBlock]::Create((Get-Content -LiteralPath $env:SCRIPT_PATH -Raw))) %*"
exit /b %errorlevel%
#>

[CmdletBinding()]
param(
    [ValidateSet('Menu', 'Inject', 'Build')]
    [string]$Action = 'Menu'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $env:SCRIPT_PATH
Set-Location -LiteralPath $Root

$SettingsFile = Join-Path $Root 'injector.settings.json'
$InjectorDir  = Join-Path $Root 'submodules\SharpMonoInjector'
$InjectorZip  = 'https://github.com/wh0am15533/SharpMonoInjector/archive/6f2a7c3c654e9774dfac35a0c6ac7bcdbe101553.zip'

$Settings = [ordered]@{
    ProjectName = 'UnityCheatTemplate'
    GameName    = 'GameName'
    AutoBuild   = $true
}

# --- Settings ---------------------------------------------------------------

function Import-Settings {
    if (-not (Test-Path -LiteralPath $SettingsFile)) { return }
    try {
        $saved = Get-Content -LiteralPath $SettingsFile -Raw | ConvertFrom-Json
        foreach ($key in @($Settings.Keys)) {
            if ($saved.PSObject.Properties[$key]) { $Settings[$key] = $saved.$key }
        }
    }
    catch {
        Write-Warning "Could not read $SettingsFile. Using defaults."
    }
}

function Export-Settings {
    $Settings | ConvertTo-Json | Set-Content -LiteralPath $SettingsFile -Encoding UTF8
}

function Update-Settings {
    $name = Read-Host "Project name [$($Settings.ProjectName)]"
    if ($name.Trim()) { $Settings.ProjectName = $name.Trim() }

    $game = Read-Host "Game process name [$($Settings.GameName)]"
    if ($game.Trim()) { $Settings.GameName = $game.Trim() -replace '\.exe$', '' }

    $current = if ($Settings.AutoBuild) { 'y' } else { 'n' }
    $auto = (Read-Host "Auto-build before injecting? (y/n) [$current]").Trim()
    if ($auto -in 'y', 'n') { $Settings.AutoBuild = ($auto -eq 'y') }

    Export-Settings
    Write-Host 'Settings saved.' -ForegroundColor Green
}

# --- Build and inject -------------------------------------------------------

function Get-DllPath {
    Join-Path $Root "src\bin\$($Settings.ProjectName).dll"
}

function Invoke-DotNet {
    param([Parameter(Mandatory)][string[]]$Arguments)

    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw 'The .NET SDK is required, but "dotnet" was not found on PATH.'
    }
    & dotnet @Arguments | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Arguments[0]) failed (exit code $LASTEXITCODE)." }
}

function Build-Project {
    $project = Join-Path $Root "src\$($Settings.ProjectName).csproj"
    if (-not (Test-Path -LiteralPath $project)) { throw "Project not found: $project" }

    Write-Host "Building $($Settings.ProjectName)..." -ForegroundColor Cyan
    Invoke-DotNet 'build', $project, '-c', 'Release', '--nologo'
    Write-Host 'Build completed.' -ForegroundColor Green
}

# Finds the console project wherever the fork keeps it.
function Get-InjectorProject {
    if (-not (Test-Path -LiteralPath $InjectorDir)) { return $null }
    Get-ChildItem -LiteralPath $InjectorDir -Recurse -Filter '*.csproj' -File |
        Where-Object { $_.Name -match 'Console|smi' } |
        Select-Object -First 1 -ExpandProperty FullName
}

# Finds the newest built smi.exe, ignoring intermediate obj folders.
function Get-InjectorExe {
    if (-not (Test-Path -LiteralPath $InjectorDir)) { return $null }
    Get-ChildItem -LiteralPath $InjectorDir -Recurse -Filter 'smi.exe' -File -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '[\\/]obj[\\/]' } |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1 -ExpandProperty FullName
}

# smi.exe calls Console.Clear(), which throws when output is redirected.
# Wrap the call so the script can capture the output and show only the result.
# The lookbehind skips calls that are already wrapped.
function Repair-InjectorSource {
    param([Parameter(Mandatory)][string]$Project)

    $programCs = Join-Path (Split-Path -Parent $Project) 'Program.cs'
    if (-not (Test-Path -LiteralPath $programCs)) { return }

    $code = Get-Content -LiteralPath $programCs -Raw
    $patched = $code -replace '(?<!try \{ (?:System\.)?)((?:System\.)?Console\.Clear\(\);)', 'try { $1 } catch (System.IO.IOException) { }'
    if ($patched -ne $code) {
        Set-Content -LiteralPath $programCs -Value $patched -Encoding UTF8 -NoNewline
    }
}

# True when there is nothing left to patch (or no source to patch).
function Test-InjectorPatched {
    $proj = Get-InjectorProject
    if (-not $proj) { return $true }
    $programCs = Join-Path (Split-Path -Parent $proj) 'Program.cs'
    if (-not (Test-Path -LiteralPath $programCs)) { return $true }
    (Get-Content -LiteralPath $programCs -Raw) -notmatch '(?<!try \{ (?:System\.)?)(?:System\.)?Console\.Clear\(\);'
}

function Install-Injector {
    param([switch]$Force)

    if (-not $Force -and (Get-InjectorExe) -and (Test-InjectorPatched)) { return }

    $proj = Get-InjectorProject

    # Only download when there is no source. A rebuild never deletes existing source.
    if (-not $proj) {
        $temp = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid())
        $null = New-Item -ItemType Directory -Path $temp
        try {
            Write-Host 'Downloading SharpMonoInjector...' -ForegroundColor Cyan
            [Net.ServicePointManager]::SecurityProtocol =
                [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
            $zip = Join-Path $temp 'injector.zip'
            Invoke-WebRequest -Uri $InjectorZip -OutFile $zip -UseBasicParsing
            Expand-Archive -LiteralPath $zip -DestinationPath $temp

            $source = Get-ChildItem -LiteralPath $temp -Directory | Select-Object -First 1
            $null = New-Item -ItemType Directory -Path $InjectorDir -Force
            Copy-Item -Path (Join-Path $source.FullName '*') -Destination $InjectorDir -Recurse -Force
        }
        finally {
            Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction SilentlyContinue
        }

        $proj = Get-InjectorProject
        if (-not $proj) {
            $found = (Get-ChildItem -LiteralPath $InjectorDir -Recurse -Filter '*.csproj' -File |
                ForEach-Object { $_.FullName.Substring($InjectorDir.Length + 1) }) -join "`n  "
            throw "No console project found in the download. Projects present:`n  $found"
        }
    }

    Repair-InjectorSource -Project $proj

    # The fork targets .NET Framework 4.0, which has no reference assemblies on a
    # plain .NET SDK install. Pull them from NuGet and retarget to 4.8.
    $propsFile = Join-Path $InjectorDir 'Directory.Build.props'
    @'
<Project>
  <ItemGroup>
    <PackageReference Include="Microsoft.NETFramework.ReferenceAssemblies" Version="1.0.3" PrivateAssets="all" />
  </ItemGroup>
</Project>
'@ | Set-Content -LiteralPath $propsFile -Encoding UTF8

    Write-Host "Building $([IO.Path]::GetFileName($proj))..." -ForegroundColor Cyan
    # Build only the console project; the solution also holds a GUI and an example DLL.
    $buildArgs = @('build', $proj, '-c', 'Release', '--nologo', '-p:TargetFrameworkVersion=v4.8')
    if ($Force) { $buildArgs += '--no-incremental' }
    Invoke-DotNet $buildArgs

    if (-not (Get-InjectorExe)) { throw "Build finished, but smi.exe was not found under $InjectorDir." }
    Write-Host 'SharpMonoInjector is ready.' -ForegroundColor Green
}

function Invoke-Injection {
    # Check the game first so you don't wait on a build just to find it isn't running.
    if (-not (Get-Process -Name $Settings.GameName -ErrorAction SilentlyContinue)) {
        throw "$($Settings.GameName) is not running. Start the game and try again."
    }

    if ($Settings.AutoBuild) { Build-Project }

    $dll = Get-DllPath
    if (-not (Test-Path -LiteralPath $dll)) { throw "DLL not found: $dll" }

    Install-Injector
    $exe = Get-InjectorExe
    if (-not $exe) { throw "smi.exe not found under $InjectorDir." }

    Write-Host "Injecting $($Settings.ProjectName).dll..." -ForegroundColor Cyan
    $previous = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'   # native stderr must not abort the script
    try {
        $output = & $exe inject -p $Settings.GameName -a $dll -n $Settings.ProjectName -c Loader -m Load 2>&1 | Out-String
    }
    finally {
        $ErrorActionPreference = $previous
    }

    # smi.exe exits with 0 even on failure. It prints "<dll>: 0x<address>" only on success.
    if ($output -match '\.dll: 0x[0-9A-F]+') {
        Write-Host 'Injection completed.' -ForegroundColor Green
    }
    else {
        Write-Host $output.Trim()
        throw 'Injection failed.'
    }
}

# --- Menu -------------------------------------------------------------------

function Show-Menu {
    Clear-Host
    $auto = if ($Settings.AutoBuild) { 'on' } else { 'off' }
    Write-Host @"

  SharpMonoInjector Manager
  -------------------------
  Project:    $($Settings.ProjectName)
  Target:     $($Settings.GameName)
  Auto-build: $auto

  [1] Inject DLL into process
  [2] Build project only
  [3] Rebuild injector
  [4] Settings
  [X] Exit

"@
}

Import-Settings

if ($Action -ne 'Menu') {
    try {
        if ($Action -eq 'Build') { Build-Project } else { Invoke-Injection }
        exit 0
    }
    catch {
        Write-Host "[ERROR] $($_.Exception.Message)" -ForegroundColor Red
        exit 1
    }
}

$Host.UI.RawUI.WindowTitle = 'SharpMonoInjector Manager'

while ($true) {
    Show-Menu
    $choice = (Read-Host 'Select an option').Trim()
    if ($choice -eq 'x') { break }
    if ($choice -notin '1', '2', '3', '4') { continue }

    try {
        switch ($choice) {
            '1' { Invoke-Injection }
            '2' { Build-Project }
            '3' { Install-Injector -Force }
            '4' { Update-Settings }
        }
    }
    catch {
        Write-Host "[ERROR] $($_.Exception.Message)" -ForegroundColor Red
    }
    $null = Read-Host 'Press Enter to continue'
}