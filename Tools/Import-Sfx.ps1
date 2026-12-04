$ErrorActionPreference = 'Stop'
$dest = Join-Path $PSScriptRoot '..\Assets\MiniMyHeroes\Art\Resources\Sfx'
$work = Join-Path $env:TEMP 'DungeonEchoes-SFX-071'
New-Item -ItemType Directory -Path $work,$dest -Force | Out-Null
$packs = @(
 @{Page='https://opengameart.org/content/swishes-sound-pack'; File='swishes.zip'; Banks=@('slash','heavy')},
 @{Page='https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes'; File='sword_-_starninjas.zip'; Banks=@('hit')},
 @{Page='https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes'; File='sword_clash_-_starninjas.zip'; Banks=@('parry')},
 @{Page='https://opengameart.org/content/male-gruntyelling-sounds'; File='yelling sounds.zip'; Banks=@()}
)
foreach($bank in @('slash','heavy','hit','parry','hurt','warcryFury','warcryCombo')){
 New-Item -ItemType Directory -Path (Join-Path $dest $bank) -Force | Out-Null
}
foreach($pack in $packs){
 try {
  $page=Invoke-WebRequest -Uri $pack.Page -UseBasicParsing
  $url=@($page.Links | ForEach-Object { if($_.href){[Uri]::new([Uri]$pack.Page,[Net.WebUtility]::HtmlDecode($_.href))} } | Where-Object {
   $_.Scheme -eq 'https' -and $_.Host -eq 'opengameart.org' -and [Uri]::UnescapeDataString($_.AbsolutePath.Split('/')[-1]) -eq $pack.File
  }) | Select-Object -First 1
  if(!$url){throw 'Download link not found'}
  $zip=Join-Path $work $pack.File
  Invoke-WebRequest -Uri $url.AbsoluteUri -OutFile $zip -UseBasicParsing
  $folder=Join-Path $work ([IO.Path]::GetFileNameWithoutExtension($pack.File))
  Expand-Archive -LiteralPath $zip -DestinationPath $folder -Force
  $files=@(Get-ChildItem $folder -File -Recurse | Where-Object {$_.Extension -in '.wav','.ogg','.mp3' -and $_.Name -notmatch '^\.|preview'})
  foreach($bank in $pack.Banks){
   foreach($file in $files){
    $target=Join-Path (Join-Path $dest $bank) $file.Name
    if(!(Test-Path $target)){Copy-Item -LiteralPath $file.FullName -Destination $target}
   }
  }
  Write-Host "Extracted $($pack.File): $($files.Count) audio files to $folder"
 } catch {Write-Warning "Failed: $($pack.Page) - $($_.Exception.Message)"}
}
Write-Host "Listen to the recorded vocal pack in $work and copy chosen single cries to warcryFury/warcryCombo. Use SFX.md for credits and manual alternatives."
