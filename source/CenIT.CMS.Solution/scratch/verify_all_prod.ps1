Start-Sleep -Seconds 5

$urls = @(
    "http://portal.cenit.vn/",
    "http://portal.cenit.vn/Controls/VanBanNew/Index",
    "http://portal.cenit.vn/vi-vn/Controls/VanBanNew/Index",
    "http://portal.cenit.vn/Controls/NewByOneCatList/Index",
    "http://portal.cenit.vn/vi-vn/Controls/NewByOneCatList/Index",
    "http://portal.cenit.vn/Controls/NewByCatSlide/Index",
    "http://portal.cenit.vn/Controls/BannerTable/Index",
    "http://portal.cenit.vn/Controls/NewByOneCatV2/Index"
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
