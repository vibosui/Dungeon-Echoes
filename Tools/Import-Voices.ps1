$ErrorActionPreference = 'Stop'
$dest = Join-Path $PSScriptRoot '..\Assets\MiniMyHeroes\Art\Resources\Sfx\warcryShared'
$work = Join-Path $env:TEMP 'DungeonEchoes-Voices-072'
New-Item -ItemType Directory -Path $work,$dest -Force | Out-Null
$pageUrl = 'https://opengameart.org/content/5-male-attack-voices'
$zipName = 'male-attack-sounds.zip'
$page = Invoke-WebRequest -Uri $pageUrl -UseBasicParsing
$url = @($page.Links | ForEach-Object { if($_.href){[Uri]::new([Uri]$pageUrl,[Net.WebUtility]::HtmlDecode($_.href))} } | Where-Object {
 $_.Scheme -eq 'https' -and $_.Host -eq 'opengameart.org' -and [Uri]::UnescapeDataString($_.AbsolutePath.Split('/')[-1]) -eq $zipName
}) | Select-Object -First 1
if(!$url){throw "Download link not found. Download $zipName from $pageUrl and extract individual audio files into $dest"}
$zip = Join-Path $work $zipName
Invoke-WebRequest -Uri $url.AbsoluteUri -OutFile $zip -UseBasicParsing
$folder = Join-Path $work 'extracted'
Expand-Archive -LiteralPath $zip -DestinationPath $folder -Force
$files = @(Get-ChildItem $folder -File -Recurse | Where-Object {$_.Extension -in '.wav','.ogg','.mp3' -and $_.Name -notmatch '^\.|preview'})
if(!$files.Count){throw 'No supported individual audio files found.'}
foreach($f in $files){
 $target=Join-Path $dest $f.Name
 if(!(Test-Path $target)){Copy-Item -LiteralPath $f.FullName -Destination $target}
}
Write-Host "Imported attack voices: $($files.Count). Source: remaxim, CC BY-SA 3.0. See SFX.md."
Write-Host 'Return to Unity, wait for import, and restart Play. Check the voice bank counts in Console.'
