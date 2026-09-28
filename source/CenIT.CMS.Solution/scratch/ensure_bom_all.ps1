$files = @(
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.NewByOneCatListControl\Areas\Controls\Views\NewByOneCatList\_Config.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.NewByOneCatListControl\Areas\Controls\Views\NewByOneCatList\_ConfigBody.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.NewByOneCatListControl\Areas\Controls\Views\NewByOneCatList\Index.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\Controls\Views\NewByOneCatList\_Config.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\Controls\Views\NewByOneCatList\_ConfigBody.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\Controls\Views\NewByOneCatList\Index.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Views\Shared\_Main.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\publish_20260904\Areas\Controls\Views\NewByOneCatList\_Config.cshtml",
    "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\publish_20260904\Views\Shared\_Main.cshtml"
)

$utf8Bom = New-Object System.Text.UTF8Encoding $true

foreach ($f in $files) {
    if (Test-Path $f) {
        $bytes = [System.IO.File]::ReadAllBytes($f)
        $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
        if (-not $hasBom) {
            $content = [System.IO.File]::ReadAllText($f)
            [System.IO.File]::WriteAllText($f, $content, $utf8Bom)
            Write-Host "Added BOM: $f"
        } else {
            Write-Host "Has BOM: $f"
        }
    } else {
        Write-Host "Not found: $f"
    }
}
