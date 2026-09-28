$ftpHost = "10.57.30.16"
$ftpUser = "taynhatrang"
$ftpPass = "ghF@1sD2Da"
$client = New-Object System.Net.WebClient
$client.Credentials = New-Object System.Net.NetworkCredential($ftpUser, $ftpPass)
$logDate = (Get-Date).ToString("yyyy-MM-dd")
$logUrl = "ftp://$ftpHost/Logs/${logDate}_LogsFile.log"
$dest = "C:\Users\HAUTM-KHA\.gemini\antigravity-ide\brain\684643b6-fd2d-490c-9f59-e78108af3896\scratch\prod_latest.log"
$client.DownloadFile($logUrl, $dest)
$lines = Get-Content $dest -Tail 30
Write-Host "Total lines in log: $((Get-Content $dest).Count)"
Write-Host "Latest 30 lines:"
$lines | ForEach-Object { Write-Host $_ }
