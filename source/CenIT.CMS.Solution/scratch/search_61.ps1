$lines = Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\.system_generated\logs\transcript_full.jsonl'
for ($i = 0; $i -lt $lines.Length; $i++) {
    if ($lines[$i] -match 'VanBanNewControl.*Index\.cshtml') {
        $parsed = $lines[$i] | ConvertFrom-Json
        if ($parsed.content -match '61:') {
            $parsed.content | Out-File 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\found_61.txt' -Encoding utf8
            Write-Host "Found at $i"
        }
    }
}
