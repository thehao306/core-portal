$backupDll = 'd:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\deploy_backups\Backup_20260906\bin\CenIT.CMS.Controls.VanBanNewControl.dll'
$localDll = 'd:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\CenIT.CMS.Controls.VanBanNewControl\bin\Debug\CenIT.CMS.Controls.VanBanNewControl.dll'

Write-Host "=== BACKUP DLL ==="
$b = [System.Reflection.Assembly]::LoadFrom($backupDll)
$b.GetExportedTypes() | ForEach-Object { $_.FullName }

Write-Host "`n=== LOCAL DLL ==="
$l = [System.Reflection.Assembly]::LoadFrom($localDll)
$l.GetExportedTypes() | ForEach-Object { $_.FullName }
