$ErrorActionPreference="Stop"
$root=Join-Path $PSScriptRoot 'Project/Assets/TheEmpire'
$files=@('Identity','Expedition','Motion','Migration','RunFile','People','Remembrance','Instinct','SocialMemory','Recollections')|ForEach-Object {Join-Path $root "$_.cs"}
Add-Type -Path ($files+@((Join-Path $PSScriptRoot 'Checks.cs'),(Join-Path $PSScriptRoot 'MindChecks.cs')))
[EmpireChecks]::Run()
[MindChecks]::Run()
