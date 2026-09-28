$lines = Get-Content 'C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\webapp_vb.il'
foreach ($line in $lines) {
    if ($line -match '^\.class') {
        Write-Host $line
    }
}
