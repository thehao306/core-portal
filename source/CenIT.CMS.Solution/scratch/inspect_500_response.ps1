try {
    $r = Invoke-WebRequest -Uri "http://taynhatrang.cenit.vn/Controls/VanBanNew/Index" -UseBasicParsing
    Write-Host "Success: $($r.StatusCode)"
} catch {
    Write-Host "Caught error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        $stream = $_.Exception.Response.GetResponseStream()
        $reader = New-Object System.IO.StreamReader($stream)
        $body = $reader.ReadToEnd()
        Write-Host "Status code: $($_.Exception.Response.StatusCode.value__)"
        Write-Host "Body: $body"
    }
}
