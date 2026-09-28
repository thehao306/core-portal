$ftpHost = "10.57.30.16"
$ftpUser = "taynhatrang"
$ftpPass = "ghF@1sD2Da"
$req = [System.Net.FtpWebRequest]::Create("ftp://$ftpHost/Logs/")
$req.Method = [System.Net.WebRequestMethods+Ftp]::ListDirectoryDetails
$req.Credentials = New-Object System.Net.NetworkCredential($ftpUser, $ftpPass)
$resp = $req.GetResponse()
$reader = New-Object System.IO.StreamReader($resp.GetResponseStream())
$lines = $reader.ReadToEnd()
Write-Host $lines
$resp.Close()
