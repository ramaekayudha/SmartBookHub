$ErrorActionPreference = 'Stop'

$repositoryRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectFile = Join-Path $repositoryRoot 'SmartBookHub.vbproj'
$payloadRoot = Join-Path $repositoryRoot 'bin\InstallerPayload'
$releaseRoot = Join-Path $repositoryRoot 'bin\Release'
$outputRoot = Join-Path $repositoryRoot 'bin\InstallerOutput'

$payloadFiles = @(
    'SmartBookHub.exe',
    'LICENSE',
    'assets\fonts\Lora-Regular.ttf',
    'assets\fonts\Lora-Bold.ttf',
    'assets\fonts\Lora-Italic.ttf',
    'assets\fonts\Lora-BoldItalic.ttf',
    'assets\fonts\OFL.txt'
)

Push-Location $repositoryRoot
try {
    & dotnet msbuild $projectFile /t:Rebuild /p:Configuration=Release /nologo
    if ($LASTEXITCODE -ne 0) {
        throw "Release Rebuild gagal dengan exit code $LASTEXITCODE."
    }

    $builtVersion = [System.Reflection.AssemblyName]::GetAssemblyName(
        (Join-Path $releaseRoot 'SmartBookHub.exe')).Version.ToString()
    if ($builtVersion -ne '1.0.0.0') {
        throw "Versi assembly $builtVersion tidak cocok dengan versi installer 1.0.0.0."
    }

    if (Test-Path -LiteralPath $payloadRoot) {
        Remove-Item -LiteralPath $payloadRoot -Recurse -Force
    }
    New-Item -ItemType Directory -Path $payloadRoot -Force | Out-Null

    foreach ($relativePath in $payloadFiles) {
        $source = Join-Path $releaseRoot $relativePath
        $destination = Join-Path $payloadRoot $relativePath
        if (-not (Test-Path -LiteralPath $source -PathType Leaf)) {
            throw "File allowlist tidak ditemukan pada output Release: $relativePath"
        }
        $destinationDirectory = Split-Path -Parent $destination
        if (-not (Test-Path -LiteralPath $destinationDirectory)) {
            New-Item -ItemType Directory -Path $destinationDirectory -Force | Out-Null
        }
        Copy-Item -LiteralPath $source -Destination $destination
    }

    $actualFiles = @(Get-ChildItem -LiteralPath $payloadRoot -File -Recurse | ForEach-Object {
        $_.FullName.Substring($payloadRoot.Length).TrimStart('\')
    } | Sort-Object)
    $expectedFiles = @($payloadFiles | Sort-Object)
    if (Compare-Object -ReferenceObject $expectedFiles -DifferenceObject $actualFiles) {
        throw 'Audit payload gagal: daftar file aktual berbeda dari allowlist.'
    }

    $forbiddenExtensions = @('.pdb', '.mdf', '.ldf', '.ndf', '.bak', '.db', '.db3', '.sqlite', '.sqlite3', '.log', '.tmp')
    $forbiddenFiles = @(Get-ChildItem -LiteralPath $payloadRoot -File -Recurse |
        Where-Object { $forbiddenExtensions -contains $_.Extension.ToLowerInvariant() })
    if ($forbiddenFiles.Count -gt 0) {
        throw ('Payload memuat file terlarang: ' +
            (($forbiddenFiles | ForEach-Object { $_.FullName }) -join ', '))
    }

    New-Item -ItemType Directory -Path $outputRoot -Force | Out-Null
    $compilerCandidates = @(
        (Get-Command ISCC.exe -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty Source),
        'C:\Program Files\Inno Setup 7\ISCC.exe',
        'C:\Program Files (x86)\Inno Setup 7\ISCC.exe',
        'C:\Program Files\Inno Setup 6\ISCC.exe',
        'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
    ) | Where-Object { $_ -and (Test-Path -LiteralPath $_ -PathType Leaf) } |
        Select-Object -Unique

    if ($compilerCandidates.Count -eq 0) {
        Write-Warning 'Payload siap, tetapi ISCC.exe tidak ditemukan. Unduh Inno Setup dari https://jrsoftware.org/isinfo.php.'
        exit 0
    }

    $compiler = $compilerCandidates | Select-Object -First 1
    & $compiler (Join-Path $repositoryRoot 'installer.iss')
    if ($LASTEXITCODE -ne 0) {
        throw "Kompilasi installer gagal dengan exit code $LASTEXITCODE."
    }

    $installer = Join-Path $outputRoot 'SmartBookHubSetup-1.0.0.0.exe'
    if (-not (Test-Path -LiteralPath $installer -PathType Leaf) -or
        (Get-Item -LiteralPath $installer).Length -le 0) {
        throw 'Compiler selesai tetapi installer EXE tidak ditemukan atau kosong.'
    }

    Write-Output "Release version: $builtVersion"
    Write-Output "Payload files:"
    Get-ChildItem -LiteralPath $payloadRoot -File -Recurse |
        Sort-Object FullName |
        ForEach-Object {
            '{0,10}  {1}' -f $_.Length, $_.FullName.Substring($payloadRoot.Length).TrimStart('\')
        }
    Write-Output "Installer: $installer"
}
finally {
    Pop-Location
}
