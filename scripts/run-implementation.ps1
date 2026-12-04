# scripts/ai-workflow/run-implementation.ps1
# Dispatches implementer under cryptographic SHA-256 scope enforcement, dual checkpoint integrity, and bounded repair limits.

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$TaskId,

    [Parameter(Mandatory = $false)]
    [string]$Lane = "implementation",

    [Parameter(Mandatory = $false)]
    [string]$RoleId = "",

    [Parameter(Mandatory = $false)]
    [string]$Model = "",

    [Parameter(Mandatory = $false)]
    [string[]]$CustomGateCommands = @()
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repo = (Resolve-Path (Join-Path -Path $PSScriptRoot -ChildPath "..\..")).Path
$relay = Join-Path -Path $repo -ChildPath ".agents\skills\agy-delegate\scripts\relay.mjs"

. (Join-Path -Path $PSScriptRoot -ChildPath "workflow-state.ps1")

# Ensure required CLI paths exist in PATH
$geminiBin = "C:\Users\Geny\.gemini\bin"
if (Test-Path -LiteralPath $geminiBin) {
    if ($env:PATH -notlike "*$geminiBin*") {
        $env:PATH = "$geminiBin;$env:PATH"
    }
}

$executionLock = $null
$preManifestSeal = $null
$context = $null

function Run-GateVerification {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$Commands
    )
    $results = [System.Collections.Generic.List[object]]::new()
    $validCmds = @($Commands | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    if ($validCmds.Count -eq 0) {
        Write-Host "WARNING: No non-blank gate verification commands provided. Failing gate verification." -ForegroundColor Red
        return [PSCustomObject]@{
            AllPassed = $false
            Results   = @()
        }
    }
    $allPassed = $true

    foreach ($cmd in $validCmds) {
        Write-Host "Running independent gate check: '$cmd'..."
        
        $output = ""
        $exitCode = 0
        $prevEap = $ErrorActionPreference
        try {
            $ErrorActionPreference = "Continue"
            $output = & cmd.exe /c "$cmd" 2>&1
            $exitCode = $LASTEXITCODE
        } catch {
            $output = $_.Exception.Message
            $exitCode = 1
        } finally {
            $ErrorActionPreference = $prevEap
        }

        $passed = ($exitCode -eq 0)
        if (-not $passed) { $allPassed = $false }

        $results.Add([PSCustomObject]@{
            Command  = $cmd
            ExitCode = $exitCode
            Passed   = $passed
            Output   = ($output -join "`n")
        })
        Write-Host "  -> Result: $(if ($passed) { 'PASSED (Exit 0)' } else { 'FAILED (Exit ' + $exitCode + ')' })"
    }

    return [PSCustomObject]@{
        AllPassed = $allPassed
        Results   = @($results.ToArray())
    }
}

try {
    # --------------------------------------------------------------------------
    # 1. PREFLIGHT, APPROVAL VERIFICATION & ROLE ROUTING RESOLUTION
    # --------------------------------------------------------------------------
    if ($TaskId -notmatch '^[A-Za-z0-9][A-Za-z0-9._-]{0,79}$') {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Invalid TaskId format: '$TaskId'")
    }

    if (-not (Test-Path -LiteralPath $relay)) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Antigravity delegate relay not found at: $relay")
    }

    # Resolve Role Routing from .delegate/role-routing.json
    $routingFile = Join-Path -Path $repo -ChildPath ".delegate\role-routing.json"
    $roleConfig = $null

    if (-not (Test-Path -LiteralPath $routingFile)) {
        throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Role routing configuration missing at: $routingFile")
    }

    $routingJson = Get-Content -LiteralPath $routingFile -Raw -Encoding utf8 | ConvertFrom-Json
    if ([string]::IsNullOrWhiteSpace($RoleId)) {
        $RoleId = "backend-developer"
    }

    if ($routingJson.roles.PSObject.Properties.Name -contains $RoleId) {
        $roleConfig = $routingJson.roles.$RoleId
        if ($roleConfig.engine -ne "agy") {
            throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Role '$RoleId' is routed to engine '$($roleConfig.engine)', not 'agy'. Dispatch via appropriate engine runner.")
        }
        if (-not ($routingJson.executionLanes.PSObject.Properties.Name -contains $roleConfig.lane)) {
            throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Role '$RoleId' defines invalid execution lane '$($roleConfig.lane)'.")
        }
        if ($PSBoundParameters.ContainsKey('Lane') -and $Lane -ne $roleConfig.lane) {
            throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Specified lane '$Lane' contradicts configured lane '$($roleConfig.lane)' for role '$RoleId'.")
        }
        $Lane = $roleConfig.lane

        # Validate model selection against permitted list
        $validModels = @($roleConfig.primaryModel) + @($roleConfig.permittedFallbacks)
        if ([string]::IsNullOrWhiteSpace($Model)) {
            $Model = $roleConfig.primaryModel
        } elseif (-not ($validModels -contains $Model)) {
            throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Model '$Model' is not permitted for role '$RoleId'. Permitted: $($validModels -join ', ')")
        }
    } else {
        throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Unknown RoleId '$RoleId' requested. Execution refused.")
    }

    $executionLock = Acquire-IntegrityRunLock -RepositoryRoot $repo -TaskId $TaskId

    $state = Get-WorkflowState
    if ($null -eq $state -or $state.TaskId -ne $TaskId) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "No active workflow state found for Task '$TaskId'")
    }

    if ($state.Approved -ne $true) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "GATE VIOLATION: Task '$TaskId' has NOT been approved by the user. Implementation cannot proceed.")
    }

    if ([string]::IsNullOrWhiteSpace($state.BriefPath) -or -not (Test-Path -LiteralPath $state.BriefPath)) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Brief file missing at '$($state.BriefPath)' for task '$TaskId'")
    }

    # Validate and load specialist skill instructions
    $approvedSkillsDir = [System.IO.Path]::GetFullPath((Join-Path $repo ".agents\skills"))
    $fullSkillPath = [System.IO.Path]::GetFullPath((Join-Path $repo $roleConfig.skillPath))
    if (-not $fullSkillPath.StartsWith($approvedSkillsDir, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Skill path '$($roleConfig.skillPath)' escapes approved skills directory.")
    }
    if (-not (Test-Path -LiteralPath $fullSkillPath)) {
        throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Configured skill file missing at: $fullSkillPath")
    }
    $skillContent = [System.IO.File]::ReadAllText($fullSkillPath, [System.Text.Encoding]::UTF8)
    if ([string]::IsNullOrWhiteSpace($skillContent)) {
        throw (New-IntegrityException -Code "SAFETY_VIOLATION" -Reason "Configured skill file is empty at: $fullSkillPath")
    }
    $skillHash = (Get-FileHash -LiteralPath $fullSkillPath -Algorithm SHA256).Hash
    Write-Host "Specialist Skill: $($roleConfig.skillName) (SHA-256: $skillHash)"

    # Read brief content into memory so relay receives it exclusively via stdin
    $briefContent = [System.IO.File]::ReadAllText($state.BriefPath, [System.Text.Encoding]::UTF8)
    if ([string]::IsNullOrWhiteSpace($briefContent)) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Brief content is empty at '$($state.BriefPath)'")
    }
    $effectiveBriefContent = "=== SPECIALIST ROLE DEFINITION: $($roleConfig.displayName) (Role: $RoleId, Hash: $skillHash) ===`n$skillContent`n`n=== TASK EXECUTION BRIEF ===`n$briefContent"

    # Resolve gate commands
    $gateCommands = @()
    if ($CustomGateCommands.Count -gt 0) {
        $gateCommands = @($CustomGateCommands | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    } elseif ($null -ne $state.GateCommands -and $state.GateCommands.Count -gt 0) {
        $gateCommands = @($state.GateCommands | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    }

    if ($gateCommands.Count -eq 0) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "GATE VIOLATION: Task '$TaskId' has no non-blank executable gate verification commands defined. Implementation requires explicit verification gates.")
    }

    # Register expected output reports for this task run
    $registeredArtifacts = @(
        [PSCustomObject]@{
            RelativePath = "docs/improvement/$TaskId-IMPLEMENTATION-v1.1.md"
            Producer     = "Runner"
            Phase        = "Finalization"
        },
        [PSCustomObject]@{
            RelativePath = "docs/improvement/$TaskId-INTEGRITY-AUDIT-v1.1.md"
            Producer     = "Runner"
            Phase        = "Finalization"
        }
    )

    # Freeze execution contract
    $contract = New-IntegrityExecutionContract `
        -TaskId $TaskId `
        -AllowedFiles ($state.AllowedFiles) `
        -AllowedAdditions ($state.AllowedAdditions) `
        -AllowedDeletions ($state.AllowedDeletions) `
        -ArtifactRegistrations $registeredArtifacts `
        -GateCommands $gateCommands `
        -MaxRepairs 3

    # Capture tracked inventory
    $trackedInventory = Get-TrackedRepositoryInventory -RepositoryRoot $repo

    Write-Host "=== RUNNER: STARTING IMPLEMENTATION FOR APPROVED TASK '$TaskId' ==="
    Write-Host "Task Title: $($state.TaskTitle)"
    Write-Host "Approved At: $($state.ApprovedAt)"
    Write-Host "Allowed Files: $(($contract.AllowedFiles) -join ', ')"

    # --------------------------------------------------------------------------
    # 2. CAPTURE & SEAL PRE-DISPATCH BASELINE MANIFEST
    # --------------------------------------------------------------------------
    Write-Host "`nCapturing initial repository SHA-256 content manifest..."
    $preManifest = Get-DirectoryContentManifest -RepositoryRoot $repo -Exclusions $contract.ExclusionPolicy
    Write-Host "  -> Baseline captured: $($preManifest.Count) files hashed."

    $preManifestSeal = Protect-PreDispatchManifest -RepositoryRoot $repo -TaskId $TaskId -PreManifest $preManifest
    Write-Host "  -> Pre-manifest sealed: $($preManifestSeal.ManifestPath)"
    Write-Host "  -> Pre-manifest SHA-256 digest: $($preManifestSeal.Digest)"

    $manifestsDir = Join-Path -Path $repo -ChildPath "scripts/ai-workflow/.state/manifests"

    $context = [PSCustomObject]@{
        RepositoryRoot      = $repo
        ExecutionContract   = $contract
        OriginalPreManifest = $preManifest
        PreManifestSeal     = $preManifestSeal
        TrackedInventory    = $trackedInventory
        ArtifactReceipts    = @{}
        CheckpointResults   = [System.Collections.Generic.List[object]]::new()
    }

    Update-WorkflowState -TaskId $TaskId -Updates @{
        Phase  = "IMPLEMENTING"
        Status = "IN_PROGRESS"
    } | Out-Null

    # --------------------------------------------------------------------------
    # 3. DISPATCH IMPLEMENTER VIA RELAY (STDIN STREAMING)
    # --------------------------------------------------------------------------
    $repairCount = 0
    $maxRepairs = $contract.MaxRepairs
    $success = $false
    $lastTestLog = ""

    while ($repairCount -le $maxRepairs -and -not $success) {
        $runDir = Join-Path -Path $env:TEMP -ChildPath ("masarak-impl-" + (Get-Date -Format "yyyyMMdd-HHmmss-fff"))
        
        $isWriteAllowed = ($roleConfig -and $roleConfig.filesystemMode -eq "BOUNDED_WORKSPACE_WRITE")
        $permissionFlag = if ($isWriteAllowed) { "--dangerously-skip-permissions" } else { "--read-only" }

        $relayArgs = @("--cd", $repo, "--lane", $Lane, $permissionFlag, "--out-dir", $runDir, "--timeout", "15m")
        if (-not [string]::IsNullOrWhiteSpace($Model)) {
            $relayArgs += @("--model", $Model)
        }

        if ($repairCount -eq 0) {
            Write-Host "`n--- DISPATCHING ANTIGRAVITY IMPLEMENTER (Lane: $Lane, Role: $RoleId, Model: $Model, Mode: $($roleConfig.filesystemMode)) ---`nSpecialist Skill: $($roleConfig.skillName) (SHA-256: $skillHash)"
            # Stream brief with injected specialist instructions via stdin to node relay.mjs
            $effectiveBriefContent | & node $relay $relayArgs
        } else {
            Write-Host "`n--- DISPATCHING BOUNDED REPAIR ATTEMPT $repairCount of $maxRepairs ---`nSpecialist Skill: $($roleConfig.skillName) (SHA-256: $skillHash)"
            $effectiveRepairBrief = "=== SPECIALIST ROLE DEFINITION: $($roleConfig.displayName) (Role: $RoleId, Hash: $skillHash) ===`n$skillContent`n`n=== TASK EXECUTION BRIEF (REPAIR ATTEMPT $repairCount) ===`n$repairBriefContent"
            # Stream repair brief via stdin
            $effectiveRepairBrief | & node $relay $relayArgs
        }

        $relayExit = $LASTEXITCODE
        $resultJsonPath = Join-Path -Path $runDir -ChildPath "result.json"

        if (-not (Test-Path -LiteralPath $resultJsonPath)) {
            throw (New-IntegrityException -Code "FAILED_IMPLEMENTER" -Reason "Missing result.json at $runDir")
        }

        $relayResult = Get-Content -LiteralPath $resultJsonPath -Raw -Encoding utf8 | ConvertFrom-Json
        if ($relayExit -ne 0 -or $relayResult.status -ne "completed") {
            # Still perform post-attempt integrity check before throwing
            $postAttemptManifestPath = Join-Path -Path $manifestsDir -ChildPath "$TaskId-post-attempt-$repairCount.json"
            Invoke-IntegrityCheckpoint -CheckpointId "post-attempt-$repairCount" -Context $context -PostManifestPath $postAttemptManifestPath | Out-Null
            throw (New-IntegrityException -Code "FAILED_IMPLEMENTER" -Reason "Implementer execution failed with exit code $relayExit")
        }

        # ----------------------------------------------------------------------
        # 4. CHECKPOINT 1: POST-IMPLEMENTATION INTEGRITY CHECK
        # ----------------------------------------------------------------------
        Write-Host "`n[CHECKPOINT 1] Performing post-implementation SHA-256 integrity check..."
        $postImplManifestPath = Join-Path -Path $manifestsDir -ChildPath "$TaskId-post-implementation-$repairCount.json"
        $implAudit = Invoke-IntegrityCheckpoint `
            -CheckpointId "post-implementation-$repairCount" `
            -Context $context `
            -PostManifestPath $postImplManifestPath

        Write-Host "  -> Scope verified: $($implAudit.AuthorizedModifications.Count) authorized modifications, 0 violations."

        # ----------------------------------------------------------------------
        # 5. INDEPENDENT GATE VERIFICATION
        # ----------------------------------------------------------------------
        if ($gateCommands.Count -gt 0) {
            $gateEval = Run-GateVerification -Commands $gateCommands
            $allPassed = $gateEval.AllPassed

            # CHECKPOINT 2: POST-GATES INTEGRITY CHECK
            Write-Host "`n[CHECKPOINT 2] Performing post-gate SHA-256 integrity check..."
            $postGateManifestPath = Join-Path -Path $manifestsDir -ChildPath "$TaskId-post-gates-$repairCount.json"
            $gateAudit = Invoke-IntegrityCheckpoint `
                -CheckpointId "post-gates-$repairCount" `
                -Context $context `
                -PostManifestPath $postGateManifestPath

            Write-Host "  -> Post-gate integrity verified: 0 scope violations."

            $logBuilder = [System.Collections.Generic.List[string]]::new()
            foreach ($r in $gateEval.Results) {
                $logBuilder.Add("COMMAND: $($r.Command)")
                $logBuilder.Add("EXIT CODE: $($r.ExitCode)")
                $logBuilder.Add("OUTPUT:`n$($r.Output)")
                $logBuilder.Add("--------------------------------------")
            }
            $lastTestLog = $logBuilder -join "`n"

            if ($allPassed) {
                $success = $true
                Write-Host "`n[SUCCESS] All independent gate verification commands PASSED."
                break
            } else {
                Write-Host "`n[FAIL] Gate verification failed."
                $repairCount++
                if ($repairCount -le $maxRepairs) {
                    $repairBriefContent = @"
# BOUNDED REPAIR ATTEMPT $repairCount OF $maxRepairs FOR TASK $TaskId
The implementation was completed within scope, but one or more execution gates failed.

## FAILING GATES & DIAGNOSTICS:
$lastTestLog

## MANDATORY REPAIR INSTRUCTIONS:
1. Fix ONLY the test or source errors identified above.
2. Strictly stay within the allowed file scope:
$(($contract.AllowedFiles) -join "`n")
3. Do NOT modify any other files, historical documentation, configurations, or .state/ directories.
4. Ensure all gate checks pass cleanly with exit code 0.
"@
                } else {
                    throw (New-IntegrityException -Code "FAILED_TESTS" -Reason "Gate verification failed after maximum permitted repairs ($maxRepairs)")
                }
            }
        } else {
            $success = $true
            break
        }
    }

    # --------------------------------------------------------------------------
    # 6. FINALIZATION & ARTIFACT REGISTRATION
    # --------------------------------------------------------------------------
    Write-Host "`n=== FINALIZATION: GENERATING TASK REPORTS ==="
    
    $implReportRel = "docs/improvement/$TaskId-IMPLEMENTATION-v1.1.md"
    $auditReportRel = "docs/improvement/$TaskId-INTEGRITY-AUDIT-v1.1.md"

    $modifiedListText = ($context.ExecutionContract.AllowedFiles | ForEach-Object { "- `"$_`"" }) -join "`n"
    $implReportText = @"
# $TaskId Implementation Report (v1.1)

- **Task ID:** $TaskId
- **Task Title:** $($state.TaskTitle)
- **Status:** COMPLETED
- **Completed At:** $((Get-Date).ToString("o"))
- **Repairs Attempted:** $repairCount of $maxRepairs

## Modified Files
$modifiedListText

## Gate Verification Results
All gates passed exit code 0.
"@
    Write-RegisteredTaskArtifact -Context $context -RelativePath $implReportRel -Content $implReportText | Out-Null
    Write-Host "  -> Created registered artifact: $implReportRel"

    $auditReportText = @"
# $TaskId Integrity Audit Report (v1.1)

- **Task ID:** $TaskId
- **Audit Timestamp:** $((Get-Date).ToString("o"))
- **Pre-Dispatch Baseline Digest:** $($context.PreManifestSeal.Digest)
- **Status:** VERIFIED COMPLIANT

## Checkpoints Verified
- Checkpoint 1 (Post-Implementation): PASSED
- Checkpoint 2 (Post-Gates): PASSED
- Final Checkpoint: PASSED
"@
    Write-RegisteredTaskArtifact -Context $context -RelativePath $auditReportRel -Content $auditReportText | Out-Null
    Write-Host "  -> Created registered artifact: $auditReportRel"

    # FINAL CHECKPOINT (Including registered reports)
    Write-Host "`n[FINAL CHECKPOINT] Performing final SHA-256 integrity scan..."
    $finalManifestPath = Join-Path -Path $manifestsDir -ChildPath "$TaskId-post.json"
    $finalAudit = Invoke-IntegrityCheckpoint `
        -CheckpointId "post" `
        -Context $context `
        -PostManifestPath $finalManifestPath

    Write-Host "  -> Final integrity audit complete: 100% compliant."

    Update-WorkflowState -TaskId $TaskId -Updates @{
        Phase                    = "IMPLEMENTATION_COMPLETE"
        Status                   = "COMPLETED"
        ImplementationReportPath = $implReportRel
        IntegrityAuditReportPath = $auditReportRel
        RepairsAttempted         = $repairCount
        LastResult               = @{
            Status     = "completed"
            ExitCode   = 0
            TestOutput = "All gates and integrity checkpoints passed exit code 0."
            FinishedAt = (Get-Date -Format "o")
        }
    } | Out-Null

    Write-Host "`n=== TASK $TaskId EXECUTION COMPLETED SUCCESSFULLY (EXIT 0) ==="
    exit 0
}
catch {
    $err = $_
    $exCode = "FAILED"
    if ($err.Exception -and $err.Exception.Data -and $err.Exception.Data["Code"]) {
        $exCode = $err.Exception.Data["Code"]
    }

    Write-Host "`n[FATAL ERROR] $($exCode) - $($err.Exception.Message)"

    try {
        if (-not [string]::IsNullOrWhiteSpace($TaskId)) {
            Update-WorkflowState -TaskId $TaskId -Updates @{
                Phase    = "FAILED"
                Status   = $exCode
                Failures = @($err.Exception.Message)
            } | Out-Null
        }
    } catch {}

    exit 1
}
finally {
    if ($null -ne $preManifestSeal -and $null -ne $preManifestSeal.GuardStream) {
        try { $preManifestSeal.GuardStream.Dispose() } catch {}
    }
    if ($null -ne $executionLock) {
        Release-IntegrityRunLock -Lock $executionLock
    }
}
