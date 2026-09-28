$msbuild = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
$proj = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.VanBanNewControl\CenIT.CMS.Controls.VanBanNewControl.csproj"
$solutionDir = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\"

Write-Host "Building $proj in Release mode..."
& $msbuild $proj /t:Rebuild /p:Configuration=Release /p:SolutionDir=$solutionDir

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build SUCCESS!"
    # Copy DLL to WebApp\bin
    $outDll = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.VanBanNewControl\bin\CenIT.CMS.Controls.VanBanNewControl.dll"
    $webAppDll = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\bin\CenIT.CMS.Controls.VanBanNewControl.dll"
    Copy-Item $outDll $webAppDll -Force
    Write-Host "Copied $outDll -> $webAppDll"

    # Copy views to WebApp
    $srcViews = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.VanBanNewControl\Areas\Controls\Views\VanBanNew"
    $dstViews = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\Controls\Views\VanBanNew"
    Copy-Item "$srcViews\*" $dstViews -Force -Recurse
    Write-Host "Copied views to $dstViews"

    # Copy contents to WebApp
    $srcContent = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.VanBanNewControl\Contents\Controls\VanBanNew"
    $dstContent = "d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Contents\Controls\VanBanNew"
    Copy-Item "$srcContent\*" $dstContent -Force -Recurse
    Write-Host "Copied contents to $dstContent"
} else {
    Write-Host "Build FAILED with exit code $LASTEXITCODE"
}
