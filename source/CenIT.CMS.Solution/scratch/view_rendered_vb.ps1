$r = Invoke-WebRequest -Uri 'http://taynhatrang.cenit.vn/Controls/VanBanNew/Index' -UseBasicParsing
Write-Host "Length: $($r.Content.Length)"
Write-Host $r.Content.Substring(0, [Math]::Min(1000, $r.Content.Length))
