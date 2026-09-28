$files = @(
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.VanBanNewControl\Areas\Controls\Views\VanBanNew\Index.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\Controls\Views\VanBanNew\Index.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.VanBanNewControl\Areas\Controls\ControlsAreaRegistration.cs"
)
$bom = New-Object System.Text.UTF8Encoding($true)
foreach ($f in $files) {
    $t = [System.IO.File]::ReadAllText($f)
    [System.IO.File]::WriteAllText($f, $t, $bom)
    Write-Host "Set UTF-8 BOM: $f"
}
