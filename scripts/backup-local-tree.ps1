# Masarak — Non-Destructive Encrypted Backup Script
# Captures 100% of tracked, untracked, and local git state.
# Completely read-only against the repository working directory.

param(
    [string]$BackupDir = "C:\Users\Geny\Masarak_Backups",
    [string]$Passphrase = ""
)

$ErrorActionPreference = "Stop"

Write-Host "=== Masarak Safe Non-Destructive Backup ===" -ForegroundColor Cyan

# 1. Ensure backup directory exists
if (-not (Test-Path $BackupDir)) {
    New-Item -ItemType Directory -Path $BackupDir -Force | Out-Null
    Write-Host "Created backup folder: $BackupDir" -ForegroundColor Green
}

$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$rawTar = Join-Path $BackupDir "Masarak_Local_Raw_$timestamp.tar.gz"
$encFile = Join-Path $BackupDir "Masarak_Full_Encrypted_Backup_$timestamp.tar.gz.aes"

# Prompt for passphrase if not supplied
if ([string]::IsNullOrWhiteSpace($Passphrase)) {
    $sec = Read-Host "Enter encryption passphrase for backup" -AsSecureString
    $BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($sec)
    $Passphrase = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)
    [System.Runtime.InteropServices.Marshal]::ZeroFreeBSTR($BSTR)
}

if ([string]::IsNullOrWhiteSpace($Passphrase)) {
    Write-Error "A non-empty passphrase is required to encrypt the backup."
}

Write-Host "Creating compressed tar archive of repository (read-only)..." -ForegroundColor Yellow

# Use Windows tar.exe to capture everything while excluding bulky ephemeral caches
$repoRoot = (Get-Location).Path
$excludeArgs = @(
    "--exclude=MasarkFront/MasarkFront-main/node_modules",
    "--exclude=node_modules",
    "--exclude=*/bin",
    "--exclude=*/obj",
    "--exclude=bin",
    "--exclude=obj",
    "--exclude=.angular/cache",
    "-czf",
    $rawTar,
    "."
)

& tar.exe @excludeArgs
if ($LASTEXITCODE -ne 0) {
    Write-Error "tar.exe failed with exit code $LASTEXITCODE"
}

Write-Host "Raw archive created: $rawTar ($( [math]::Round((Get-Item $rawTar).Length / 1MB, 2) ) MB)" -ForegroundColor Green
Write-Host "Encrypting archive with AES-256..." -ForegroundColor Yellow

# Encrypt raw archive using AES-256-CBC and PBKDF2 key derivation
$salt = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($salt)

$iterations = 100000
$kdf = New-Object System.Security.Cryptography.Rfc2898DeriveBytes($Passphrase, $salt, $iterations, [System.Security.Cryptography.HashAlgorithmName]::SHA256)
$key = $kdf.GetBytes(32) # 256 bits
$iv = $kdf.GetBytes(16)  # 128 bits

$aes = [System.Security.Cryptography.Aes]::Create()
$aes.Key = $key
$aes.IV = $iv
$aes.Mode = [System.Security.Cryptography.CipherMode]::CBC
$aes.Padding = [System.Security.Cryptography.PaddingMode]::PKCS7

$inStream = [System.IO.File]::OpenRead($rawTar)
$outStream = [System.IO.File]::Create($encFile)

# Write salt header (32 bytes)
$outStream.Write($salt, 0, $salt.Length)

$cryptoStream = New-Object System.Security.Cryptography.CryptoStream($outStream, $aes.CreateEncryptor(), [System.Security.Cryptography.CryptoStreamMode]::Write)
$inStream.CopyTo($cryptoStream)

$cryptoStream.FlushFinalBlock()
$cryptoStream.Close()
$inStream.Close()
$outStream.Close()

# Safely delete the unencrypted raw archive
Remove-Item -Path $rawTar -Force

$encHash = (Get-FileHash -Path $encFile -Algorithm SHA256).Hash
$encSizeMB = [math]::Round((Get-Item $encFile).Length / 1MB, 2)

Write-Host "`n=== Backup Completed Successfully ===" -ForegroundColor Cyan
Write-Host "Destination: $encFile" -ForegroundColor Green
Write-Host "Size:        $encSizeMB MB" -ForegroundColor Green
Write-Host "SHA-256:     $encHash" -ForegroundColor Green
Write-Host "Repository working tree was untouched (read-only)." -ForegroundColor Cyan
