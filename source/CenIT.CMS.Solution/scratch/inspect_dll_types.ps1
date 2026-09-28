Set-Location 'd:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\bin'
[System.AppDomain]::CurrentDomain.add_AssemblyResolve({
    param($sender, $args)
    $assemblyName = $args.Name.Split(',')[0]
    $targetPath = Join-Path 'd:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\bin' ($assemblyName + '.dll')
    if (Test-Path $targetPath) {
        return [System.Reflection.Assembly]::LoadFrom($targetPath)
    }
    return $null
})

Write-Host '=== BACKUP DLL ==='
$b = [System.Reflection.Assembly]::LoadFrom('d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\deploy_backups\Backup_20260906\bin\CenIT.CMS.Controls.VanBanNewControl.dll')
$b.GetTypes() | Select-Object FullName, BaseType | Format-Table -AutoSize

Write-Host '=== WEBAPP BIN DLL ==='
$w = [System.Reflection.Assembly]::LoadFrom('d:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.WebApp\bin\CenIT.CMS.Controls.VanBanNewControl.dll')
$w.GetTypes() | Select-Object FullName, BaseType | Format-Table -AutoSize
