# Dot-source this to get Resolve-VaultDatabase: the SqlClient connection string of a MindAttic Vault Databases
# entry (%APPDATA%\MindAttic\Databases\providers.json), built the way MindAttic.Vault's DatabaseRegistry.Resolve
# builds it, with the entry's passwordFile unsealed by DPAPI for the current user (IDEA-T223). IdeaCms' entries
# are IdeaCms and IdeaCmsDev, both on mindattic-01. A missing entry throws one line naming it.
#
#   . (Join-Path $PSScriptRoot 'vault-database.ps1')
#   $conn = Resolve-VaultDatabase 'IdeaCmsDev'

function Resolve-VaultDatabase([Parameter(Mandatory)][string]$Name, [string]$ApplicationName = 'IdeaCms') {
    $bucket    = Join-Path $env:APPDATA 'MindAttic\Databases'
    $providers = Join-Path $bucket 'providers.json'
    $missing   = "No Vault Databases entry '$Name': add it to $providers (server mindattic-01) or pass -Conn."
    if (-not (Test-Path -LiteralPath $providers)) { throw $missing }

    $entries = Get-Content -LiteralPath $providers -Raw | ConvertFrom-Json
    $prop = $entries.PSObject.Properties | Where-Object { $_.Name -ieq $Name.Trim() } | Select-Object -First 1
    if ($null -eq $prop) { throw $missing }
    $e = $prop.Value

    function Get-Field([string]$field) {
        $p = $e.PSObject.Properties | Where-Object { $_.Name -ieq $field } | Select-Object -First 1
        if ($null -eq $p) { $null } else { $p.Value }
    }

    $hostName = Get-Field 'host'; $database = Get-Field 'database'
    if ([string]::IsNullOrWhiteSpace($hostName) -or [string]::IsNullOrWhiteSpace($database)) {
        throw "Vault Databases entry '$Name' needs a host and a database."
    }
    $user = Get-Field 'user'; $password = Get-Field 'password'; $passwordFile = Get-Field 'passwordFile'

    if ([string]::IsNullOrEmpty($password) -and -not [string]::IsNullOrWhiteSpace($passwordFile) -and -not [string]::IsNullOrWhiteSpace($user)) {
        $path = Join-Path $bucket ([Environment]::ExpandEnvironmentVariables($passwordFile.Trim()))
        if ([IO.Path]::IsPathRooted($passwordFile.Trim())) { $path = [Environment]::ExpandEnvironmentVariables($passwordFile.Trim()) }
        if (-not (Test-Path -LiteralPath $path)) { throw "Vault Databases entry '$Name': passwordFile $path doesn't exist." }
        $sealed = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
        if ($sealed.Login -ine $user.Trim()) { throw "Vault Databases entry '$Name': passwordFile $path is for login $($sealed.Login), not $user." }
        Add-Type -AssemblyName System.Security
        $hex = [string]$sealed.Protected
        $bytes = New-Object byte[] ($hex.Length / 2)
        for ($i = 0; $i -lt $bytes.Length; $i++) { $bytes[$i] = [Convert]::ToByte($hex.Substring($i * 2, 2), 16) }
        $plain = [Security.Cryptography.ProtectedData]::Unprotect($bytes, $null, [Security.Cryptography.DataProtectionScope]::CurrentUser)
        $password = [Text.Encoding]::UTF8.GetString($plain)
    }

    $b = New-Object System.Data.Common.DbConnectionStringBuilder
    $port = Get-Field 'port'
    $b['Server']   = if ($port) { "$($hostName.Trim()),$port" } else { $hostName.Trim() }
    $b['Database'] = $database.Trim()
    $integrated = Get-Field 'integratedSecurity'
    if ($null -eq $integrated) { $integrated = [string]::IsNullOrWhiteSpace($user) }
    if ($integrated) { $b['Integrated Security'] = 'True' }
    else {
        if ([string]::IsNullOrWhiteSpace($user)) { throw "Vault Databases entry '$Name' turns Integrated Security off but names no user." }
        $b['User ID'] = $user.Trim(); $b['Password'] = [string]$password
    }
    $b['Encrypt'] = 'True'
    $cert = Get-Field 'serverCertificate'
    if (-not [string]::IsNullOrWhiteSpace($cert)) { $b['Server Certificate'] = $cert.Trim() }
    else { $b['TrustServerCertificate'] = if ((Get-Field 'trustServerCertificate') -eq $true) { 'True' } else { 'False' } }
    $timeout = Get-Field 'connectTimeout'
    $b['Connect Timeout'] = if ($timeout -gt 0) { [string]$timeout } else { '15' }
    $b['Application Name'] = $ApplicationName
    $b['MultipleActiveResultSets'] = 'True'
    $b.ConnectionString
}
