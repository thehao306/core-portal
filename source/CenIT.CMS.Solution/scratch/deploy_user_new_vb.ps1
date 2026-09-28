$ftpHost = "10.57.30.16"
$ftpUser = "taynhatrang"
$ftpPass = "ghF@1sD2Da"
$localBase = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp"

$filesToDeploy = @(
    "bin\CenIT.CMS.Controls.VanBanNewControl.dll",
    "Areas\Controls\Views\VanBanNew\Index.cshtml",
    "Areas\Controls\Views\VanBanNew\_Config.cshtml",
    "Areas\Controls\Views\VanBanNew\_ConfigBody.cshtml",
    "Contents\Controls\VanBanNew\style.css"
)

Write-Host "=========================================="
Write-Host "Uploading User New VanBanNew to FTP..."
Write-Host "=========================================="

foreach ($rel in $filesToDeploy) {
    $localFile = Join-Path $localBase $rel
    if (-not (Test-Path $localFile)) {
        Write-Host "[ERROR NOT FOUND] $localFile"
        continue
    }

    $remoteRel = $rel.Replace("\", "/")
    $remoteUrl = "ftp://$ftpHost/$remoteRel"

    # Ensure remote directory exists
    $parts = $remoteRel.Split("/")
    if ($parts.Length -gt 1) {
        $cur = ""
        for ($i = 0; $i -lt ($parts.Length - 1); $i++) {
            $cur += "/" + $parts[$i]
            try {
                $mk = [System.Net.FtpWebRequest]::Create("ftp://$ftpHost$cur")
                $mk.Method = [System.Net.WebRequestMethods+Ftp]::MakeDirectory
                $mk.Credentials = New-Object System.Net.NetworkCredential($ftpUser, $ftpPass)
                $mk.UseBinary = $true
                $mk.UsePassive = $true
                $mk.GetResponse().Close()
            } catch { }
        }
    }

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
    Write-Host "[UPLOAD OK] $remoteRel ($($bytes.Length) bytes): $($resp.StatusDescription)"
    $resp.Close()
}

Write-Host "`nRecycling IIS AppPool via Web.config..."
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
Write-Host "[TOUCH OK] Remote Web.config recycled: $($upResp.StatusDescription)"
$upResp.Close()
