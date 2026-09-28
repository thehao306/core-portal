$lines = Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\.system_generated\logs\transcript_full.jsonl'
foreach ($l in $lines) {
    if ($l -match 'Showing lines 61 to 80' -or $l -match '61:                             <div class="vanban-item-title">') {
        $obj = $l | ConvertFrom-Json
        $obj.content | Out-File 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\step_tail.txt' -Encoding utf8
        Write-Host "Found step_tail!"
        break
    }
}
