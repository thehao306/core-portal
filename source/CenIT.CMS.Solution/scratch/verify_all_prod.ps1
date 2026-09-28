Start-Sleep -Seconds 5

$urls = @(
    "http://taynhatrang.cenit.vn/",
    "http://taynhatrang.cenit.vn/Controls/VanBanNew/Index",
    "http://taynhatrang.cenit.vn/vi-vn/Controls/VanBanNew/Index",
    "http://taynhatrang.cenit.vn/Controls/NewByOneCatList/Index",
    "http://taynhatrang.cenit.vn/vi-vn/Controls/NewByOneCatList/Index",
    "http://taynhatrang.cenit.vn/Controls/NewByCatSlide/Index",
    "http://taynhatrang.cenit.vn/Controls/BannerTable/Index",
    "http://taynhatrang.cenit.vn/Controls/NewByOneCatV2/Index"
)

foreach ($u in $urls) {
    try {
        $r = Invoke-WebRequest -Uri $u -UseBasicParsing -TimeoutSec 20
        Write-Host "$u -> $($r.StatusCode) OK (Length: $($r.Content.Length))"
    } catch {
        Write-Host "$u -> ERROR: $($_.Exception.Message)"
        if ($_.Exception.Response) {
            Write-Host "   Status: $($_.Exception.Response.StatusCode.value__)"
        }
    }
}
