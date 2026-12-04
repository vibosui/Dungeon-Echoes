param(
    [Parameter(Mandatory=$true)][string]$Fury,
    [Parameter(Mandatory=$true)][string]$Combo
)
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '..\Assets\MiniMyHeroes\Art\Resources\Sfx'
$items = @(
    @{ Source=$Fury; Bank='warcryFury'; Name='Fury_WarCry04.wav' },
    @{ Source=$Combo; Bank='warcryCombo'; Name='Combo_Effort05.wav' }
)
# Validate both inputs before changing the project.
foreach($item in $items) {
    $file = Get-Item -LiteralPath $item.Source
    if($file.PSIsContainer -or $file.Length -lt 44){throw "Invalid WAV: $($item.Source)"}
    $stream = [IO.File]::OpenRead($file.FullName)
    try {
        $header = New-Object byte[] 12
        [void]$stream.Read($header,0,12)
        if([Text.Encoding]::ASCII.GetString($header,0,4) -ne 'RIFF' -or [Text.Encoding]::ASCII.GetString($header,8,4) -ne 'WAVE'){throw "Expected WAV: $($item.Source)"}
    } finally {$stream.Dispose()}
    $item.Source=$file.FullName
}
foreach($item in $items) {
    $folder=Join-Path $root $item.Bank
    New-Item -ItemType Directory -Path $folder -Force | Out-Null
    $target=Join-Path $folder $item.Name
    if(!(Test-Path -LiteralPath $target)){Copy-Item -LiteralPath $item.Source -Destination $target}
    elseif((Get-FileHash -LiteralPath $target).Hash -ne (Get-FileHash -LiteralPath $item.Source).Hash){throw "Different file exists: $target. Rename it before importing."}
    Write-Host "Ready: $target"
}
Write-Host 'Restart Play after Unity imports the files. Approved takes have priority over all older recordings.'
