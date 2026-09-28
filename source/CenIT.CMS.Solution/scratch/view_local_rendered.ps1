$r = Invoke-WebRequest -Uri 'http://taynhatrangdemo.cenit.vn/Controls/VanBanNew/Index' -UseBasicParsing
Write-Host "Length: $($r.Content.Length)"
Write-Host $r.Content.Substring(0, [Math]::Min(1200, $r.Content.Length))
