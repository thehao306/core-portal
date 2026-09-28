$urls = @(
    "http://taynhatrangdemo.cenit.vn/",
    "http://taynhatrangdemo.cenit.vn/Controls/VanBanNew/Index",
    "http://taynhatrangdemo.cenit.vn/vi-vn/Controls/VanBanNew/Index"
)

foreach ($u in $urls) {
    try {
        $r = Invoke-WebRequest -Uri $u -UseBasicParsing -TimeoutSec 15
        Write-Host "$u -> $($r.StatusCode) OK (Length: $($r.Content.Length))"
    } catch {
        Write-Host "$u -> ERROR: $($_.Exception.Message)"
        if ($_.Exception.Response) {
            Write-Host "   Status: $($_.Exception.Response.StatusCode.value__)"
            $stream = $_.Exception.Response.GetResponseStream()
            $reader = New-Object System.IO.StreamReader($stream)
            $body = $reader.ReadToEnd()
            Write-Host "   Snippet: $($body.Substring(0, [Math]::Min(300, $body.Length)))"
        }
    }
}
