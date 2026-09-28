$t = Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\.system_generated\logs\transcript_full.jsonl' | Where-Object { $_ -match '"step_index":3567' }
$obj = $t | ConvertFrom-Json
$obj.content | Out-File 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\step3567.txt' -Encoding utf8

$t2 = Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\.system_generated\logs\transcript_full.jsonl' | Where-Object { $_ -match '"step_index":3568' }
$obj2 = $t2 | ConvertFrom-Json
$obj2.content | Out-File 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\step3568.txt' -Encoding utf8

$t3 = Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\.system_generated\logs\transcript_full.jsonl' | Where-Object { $_ -match '"step_index":3569' }
$obj3 = $t3 | ConvertFrom-Json
$obj3.content | Out-File 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\step3569.txt' -Encoding utf8

Write-Host "Extracted steps"
