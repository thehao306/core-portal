$c = New-Object System.Data.SqlClient.SqlConnection('Data Source=10.57.30.16;Initial Catalog=taynhatrang.cenit.vn;User Id=taynhatrang.cenit.vn;Password=G@gh3g@Fd1;')
$c.Open()
$cmd = $c.CreateCommand()
$cmd.CommandText = 'SELECT TOP 5 UserName, FullName, IsEditor, IsSuperAdmin FROM Sys_User'
$r = $cmd.ExecuteReader()
while ($r.Read()) {
    Write-Host "$($r['UserName']) | $($r['FullName']) | IsEditor: $($r['IsEditor']) | IsSuperAdmin: $($r['IsSuperAdmin'])"
}
$c.Close()
