param($url = 'http://taynhatrangdemo.cenit.vn/Controls/NewByOneCatList/Config?controlId=e868cbe6-17b5-2cfc-084e-28bfa17cb12c&panelId=undefined')

try {
    $r = Invoke-WebRequest -Uri $url -Headers @{'X-Requested-With'='XMLHttpRequest'} -UseBasicParsing
    Write-Host "URL: $url"
    Write-Host "Status: $($r.StatusCode)"
    Write-Host "Length: $($r.Content.Length)"
} catch {
    Write-Host "URL: $url"
    Write-Host "Error: $_"
    if ($_.Exception.Response) {
        Write-Host "Status code: $($_.Exception.Response.StatusCode)"
        $stream = $_.Exception.Response.GetResponseStream()
        $reader = New-Object System.IO.StreamReader($stream)
        $body = $reader.ReadToEnd()
        Write-Host "Body: $($body.Substring(0, [Math]::Min(500, $body.Length)))"
    }
}
