$line = (Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\.system_generated\logs\transcript_full.jsonl')[4219]
$parsed = $line | ConvertFrom-Json
$parsed.content | Out-File 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\line4219.txt' -Encoding utf8
Write-Host "Wrote line 4219"
