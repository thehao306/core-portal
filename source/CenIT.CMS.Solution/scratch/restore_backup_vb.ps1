$ftpHost = "10.57.30.16"
$ftpUser = "taynhatrang"
$ftpPass = "ghF@1sD2Da"

$backupBase = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\deploy_backups\Backup_20260906"

$restoreFiles = @(
    "bin\CenIT.CMS.Controls.VanBanNewControl.dll",
    "Areas\Controls\Views\VanBanNew\Index.cshtml"
)

foreach ($rel in $restoreFiles) {
    $localFile = Join-Path $backupBase $rel
    $remoteRel = $rel.Replace("\", "/")
    $remoteUrl = "ftp://$ftpHost/$remoteRel"

    Write-Host "Restoring $localFile -> $remoteUrl"
    $bytes = [System.IO.File]::ReadAllBytes($localFile)

    $req = [System.Net.FtpWebRequest]::Create($remoteUrl)
    $req.Method = [System.Net.WebRequestMethods+Ftp]::UploadFile
    $req.Credentials = New-Object System.Net.NetworkCredential($ftpUser, $ftpPass)
    $req.UseBinary = $true
    $req.UsePassive = $true
    $stream = $req.GetRequestStream()
    $stream.Write($bytes, 0, $bytes.Length)
    $stream.Close()
    $resp = $req.GetResponse()
    Write-Host "Restore response: $($resp.StatusDescription)"
    $resp.Close()
}

# Touch Web.config
Write-Host "Recycling IIS via Web.config..."
$wcUrl = "ftp://$ftpHost/Web.config"
$wcReq = [System.Net.FtpWebRequest]::Create($wcUrl)
$wcReq.Method = [System.Net.WebRequestMethods+Ftp]::DownloadFile
$wcReq.Credentials = New-Object System.Net.NetworkCredential($ftpUser, $ftpPass)
$wcReq.UseBinary = $true
$wcReq.UsePassive = $true
$wcResp = $wcReq.GetResponse()
$ms = New-Object System.IO.MemoryStream
$wcResp.GetResponseStream().CopyTo($ms)
$wcResp.Close()
$wcBytes = $ms.ToArray()

$upReq = [System.Net.FtpWebRequest]::Create($wcUrl)
$upReq.Method = [System.Net.WebRequestMethods+Ftp]::UploadFile
$upReq.Credentials = New-Object System.Net.NetworkCredential($ftpUser, $ftpPass)
$upReq.UseBinary = $true
$upReq.UsePassive = $true
$upStream = $upReq.GetRequestStream()
$upStream.Write($wcBytes, 0, $wcBytes.Length)
$upStream.Close()
$upResp = $upReq.GetResponse()
Write-Host "Web.config touched: $($upResp.StatusDescription)"
$upResp.Close()

Start-Sleep -Seconds 3

# Test endpoints
Write-Host "`nTesting endpoints..."
foreach ($url in @("http://taynhatrang.cenit.vn/", "http://taynhatrang.cenit.vn/Controls/VanBanNew/Index", "http://taynhatrang.cenit.vn/vi-vn/Controls/VanBanNew/Index")) {
    try {
        $res = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 15
        Write-Host "$url -> $($res.StatusCode) OK (Length: $($res.Content.Length))"
    } catch {
        Write-Host "$url -> ERROR: $($_.Exception.Message)"
    }
}
