$lines = Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\.system_generated\logs\transcript_full.jsonl'
for ($i = 0; $i -lt $lines.Length; $i++) {
    if ($lines[$i] -match '"step_index":3567') {
        Write-Host "Found 3567 at index $i"
        # Check next few steps
        for ($j = $i; $j -le [Math]::Min($lines.Length - 1, $i + 10); $j++) {
            $parsed = $lines[$j] | ConvertFrom-Json
            Write-Host "Index $j -> Type: $($parsed.type), Step: $($parsed.step_index), Content length: $($parsed.content.Length)"
            if ($parsed.content -match 'vanban-item-title') {
                $parsed.content | Out-File 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\exact_step.txt' -Encoding utf8
                Write-Host "Saved step to exact_step.txt"
            }
        }
        break
    }
}
