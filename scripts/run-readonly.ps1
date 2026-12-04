param(
    [Parameter(Mandatory = $true)]
    [string]$BriefPath,

    [Parameter(Mandatory = $false)]
    [string]$RoleId = "",

    [ValidateSet("implementation", "ui-audit", "qa")]
    [string]$Lane = "qa"
)

$ErrorActionPreference = "Stop"

$repo = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$relay = Join-Path $repo ".agents\skills\agy-delegate\scripts\relay.mjs"
$routingFile = Join-Path $repo ".delegate\role-routing.json"

if (!(Test-Path -LiteralPath $BriefPath)) {
    throw "Brief file not found: $BriefPath"
}

if (!(Test-Path -LiteralPath $relay)) {
    throw "Antigravity relay not found at: $relay"
}

$brief = Get-Content -LiteralPath $BriefPath -Raw

if ([string]::IsNullOrWhiteSpace($brief)) {
    throw "Brief cannot be empty"
}

$roleConfig = $null
$skillHash = $null
$skillPath = $null

if (-not [string]::IsNullOrWhiteSpace($RoleId)) {
    if (-not (Test-Path -LiteralPath $routingFile)) {
        throw "SAFETY VIOLATION: Role routing configuration missing at: $routingFile"
    }

    $routingJson = Get-Content -LiteralPath $routingFile -Raw -Encoding utf8 | ConvertFrom-Json
    if (-not ($routingJson.roles.PSObject.Properties.Name -contains $RoleId)) {
        throw "SAFETY VIOLATION: Unknown RoleId '$RoleId' requested. Refusing execution."
    }

    $roleConfig = $routingJson.roles.$RoleId
    if ($roleConfig.engine -ne "agy") {
        throw "SAFETY VIOLATION: Role '$RoleId' is routed to engine '$($roleConfig.engine)', not 'agy'."
    }

    if ($PSBoundParameters.ContainsKey('Lane') -and $Lane -ne $roleConfig.lane) {
        Write-Warning "Specified lane '$Lane' differs from configured lane '$($roleConfig.lane)' for role '$RoleId'. Using specified lane."
    } else {
        $Lane = $roleConfig.lane
    }

    # Validate skill path confinement
    $approvedSkillsDir = [System.IO.Path]::GetFullPath((Join-Path $repo ".agents\skills"))
    $fullSkillPath = [System.IO.Path]::GetFullPath((Join-Path $repo $roleConfig.skillPath))
    if (-not $fullSkillPath.StartsWith($approvedSkillsDir, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "SAFETY VIOLATION: Skill path '$($roleConfig.skillPath)' escapes approved skills directory."
    }

    if (-not (Test-Path -LiteralPath $fullSkillPath)) {
        throw "SAFETY VIOLATION: Configured skill file missing at: $fullSkillPath"
    }

    $skillContent = [System.IO.File]::ReadAllText($fullSkillPath, [System.Text.Encoding]::UTF8)
    if ([string]::IsNullOrWhiteSpace($skillContent)) {
        throw "SAFETY VIOLATION: Configured skill file is empty at: $fullSkillPath"
    }

    $skillHash = (Get-FileHash -LiteralPath $fullSkillPath -Algorithm SHA256).Hash
    $skillPath = $roleConfig.skillPath

    Write-Host "Resolved Role: $($roleConfig.displayName) ($RoleId)"
    Write-Host "Skill File: $skillPath"
    Write-Host "Skill SHA-256: $skillHash"
}

$runDir = Join-Path $env:TEMP (
    "masarak-workflow-" + (Get-Date -Format "yyyyMMdd-HHmmss-fff")
)
New-Item -ItemType Directory -Path $runDir -Force | Out-Null

$effectiveBriefPath = $BriefPath
if ($null -ne $roleConfig) {
    $injectedBrief = "=== SPECIALIST ROLE DEFINITION: $($roleConfig.displayName) (Role: $RoleId) ===`n$skillContent`n`n=== TASK EXECUTION BRIEF ===`n$brief"
    $effectiveBriefPath = Join-Path $runDir "brief-injected.txt"
    [System.IO.File]::WriteAllText($effectiveBriefPath, $injectedBrief, [System.Text.Encoding]::UTF8)
}

Write-Host "Running read-only delegation..."
Write-Host "Lane: $Lane"
Write-Host "Artifacts: $runDir"

$nativeExitCode = 0
try {
    & node $relay `
        --brief $effectiveBriefPath `
        --cd $repo `
        --lane $Lane `
        --read-only `
        --out-dir $runDir `
        --timeout 10m
    $nativeExitCode = $LASTEXITCODE
} catch {
    $nativeExitCode = if ($LASTEXITCODE -ne 0) { $LASTEXITCODE } else { 1 }
    throw "Relay execution encountered an exception: $($_.Exception.Message). ExitCode: $nativeExitCode"
}

if ($nativeExitCode -ne 0) {
    throw "Relay execution failed with exit code $nativeExitCode. Artifacts: $runDir"
}

$resultPath = Join-Path $runDir "result.json"

if (!(Test-Path -LiteralPath $resultPath)) {
    throw "Missing result.json at $runDir"
}

$result = Get-Content -LiteralPath $resultPath -Raw |
    ConvertFrom-Json

if (
    $result.status -ne "completed" -or
    $result.readOnly -ne $true -or
    $result.readOnlyViolation -ne $false
) {
    throw "Delegation validation failed: status='$($result.status)', readOnly='$($result.readOnly)', readOnlyViolation='$($result.readOnlyViolation)'"
}

# Audit Record
$auditRecord = [PSCustomObject]@{
    Timestamp      = (Get-Date -Format "o")
    RoleId         = $RoleId
    RoleName       = if ($roleConfig) { $roleConfig.displayName } else { "Unspecified" }
    SkillPath      = $skillPath
    SkillHash      = $skillHash
    Engine         = if ($roleConfig) { $roleConfig.engine } else { "agy" }
    Model          = $result.model
    Lane           = $Lane
    NativeExitCode = $nativeExitCode
    RunDirectory   = $runDir
    Status         = $result.status
}

Write-Host "`nDELEGATION PASSED"
Write-Host "Native Exit Code: $nativeExitCode"
if ($null -ne $roleConfig) {
    Write-Host "Specialist Injected: $($roleConfig.displayName) (SHA-256: $skillHash)"
}
Write-Host "`n--- Agent Response ---"
Write-Host $result.finalMessage
Write-Host "`nArtifacts saved to: $runDir"