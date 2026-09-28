try {
    $r = Invoke-WebRequest -Uri 'http://taynhatrang.cenit.vn/' -UseBasicParsing -TimeoutSec 20
    Write-Host "Homepage status: $($r.StatusCode) Length: $($r.Content.Length)"
} catch {
    Write-Host "Homepage error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        Write-Host "Response Status: $($_.Exception.Response.StatusCode.value__)"
        $stream = $_.Exception.Response.GetResponseStream()
        $reader = New-Object System.IO.StreamReader($stream)
        $body = $reader.ReadToEnd()
        Write-Host "Body snippet (first 300 chars):"
        Write-Host $body.Substring(0, [Math]::Min(300, $body.Length))
    }
}
