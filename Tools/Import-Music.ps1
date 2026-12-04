# Run from project root: powershell -ExecutionPolicy Bypass -File .\Tools\Import-Music.ps1
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '..\Assets\MiniMyHeroes\Art\Resources\Music'
New-Item -ItemType Directory -Path $root -Force | Out-Null
$tracks = @(
    @{ Page='https://opengameart.org/content/dark-cavern-ambient'; Pattern='dark_cavern_ambient_002\.ogg$'; Name='DarkCavern.ogg' },
    @{ Page='https://opengameart.org/content/col-legno'; Pattern='Vehicle.*Col.Legno\.wav$'; Name='ColLegno.wav' },
    @{ Page='https://opengameart.org/content/determined-pursuit-epic-orchestra-loop'; Pattern='determined_pursuit_loop\.wav$'; Name='DeterminedPursuit.wav' }
)
foreach($track in $tracks) {
    $dest = Join-Path $root $track.Name
    if(Test-Path $dest) { Write-Host "Already exists: $dest"; continue }
    try {
        $page = Invoke-WebRequest -Uri $track.Page -UseBasicParsing
        $matchesFound = @($page.Links | ForEach-Object {
            if($_.href) { [System.Uri]::new([System.Uri]$track.Page, [System.Net.WebUtility]::HtmlDecode($_.href)) }
        } | Where-Object {
            $_.Scheme -eq 'https' -and $_.Host -eq 'opengameart.org' -and
            [System.Uri]::UnescapeDataString($_.AbsolutePath) -match $track.Pattern
        } | Select-Object -Unique)
        if($matchesFound.Count -eq 0) { throw 'Original file link not found' }
        Invoke-WebRequest -Uri $matchesFound[0].AbsoluteUri -UseBasicParsing -OutFile "$dest.download"
        $stream = [IO.File]::OpenRead("$dest.download")
        try {
            $bytes = New-Object byte[] 12
            [void]$stream.Read($bytes,0,12)
            $magic = [Text.Encoding]::ASCII.GetString($bytes)
        } finally { $stream.Dispose() }
        if(($track.Name.EndsWith('.wav') -and ($magic.Substring(0,4) -ne 'RIFF' -or $magic.Substring(8,4) -ne 'WAVE')) -or
           ($track.Name.EndsWith('.ogg') -and $magic.Substring(0,4) -ne 'OggS')) { throw 'Downloaded file is not expected audio format' }
        Move-Item "$dest.download" $dest
        Write-Host "Imported: $dest"
    } catch {
        Remove-Item "$dest.download" -ErrorAction SilentlyContinue
        Write-Warning "Download failed: $($track.Page). Download the original manually as $($track.Name). $($_.Exception.Message)"
    }
}
Write-Host 'Return to Unity and wait for audio import. Check all three files before building.'
