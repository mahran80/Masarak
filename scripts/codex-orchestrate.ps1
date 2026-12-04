# scripts/ai-workflow/codex-orchestrate.ps1
# Invokes Codex CLI as the Lead Software Architect and Technical Orchestrator.

param(
    [Parameter(Mandatory = $true)]
    [string]$TaskId,

    [Parameter(Mandatory = $false)]
    [string]$TaskTitle = "",

    [Parameter(Mandatory = $true)]
    [ValidateSet("Plan", "Review")]
    [string]$Mode,

    [Parameter(Mandatory = $false)]
    [string]$RoleId = "",

    [Parameter(Mandatory = $false)]
    [string]$Model = "gpt-6.2-sol",

    [Parameter(Mandatory = $false)]
    [ValidateSet("low", "medium", "high", "xhigh", "max")]
    [string]$ReasoningEffort = "medium",

    [Parameter(Mandatory = $false)]
    [string]$PromptText = "",

    [Parameter(Mandatory = $false)]
    [string]$PromptFile = "",

    [Parameter(Mandatory = $false)]
    [string]$OutputFile = ""
)

$ErrorActionPreference = "Stop"

. (Join-Path $PSScriptRoot "workflow-state.ps1")

$repo = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$stateDir = Get-StateDir
$briefsDir = Join-Path $stateDir "briefs"
$plansDir = Join-Path $repo "docs\improvement"
$reviewsDir = Join-Path $repo "docs\improvement"

if (!(Test-Path -LiteralPath $briefsDir)) { New-Item -ItemType Directory -Path $briefsDir -Force | Out-Null }
if (!(Test-Path -LiteralPath $plansDir)) { New-Item -ItemType Directory -Path $plansDir -Force | Out-Null }

# Reconcile and load role routing from .delegate/role-routing.json
$routingFile = Join-Path $repo ".delegate\role-routing.json"
if (-not (Test-Path -LiteralPath $routingFile)) {
    throw "SAFETY VIOLATION: Role routing configuration missing at: $routingFile"
}

$routingJson = Get-Content -LiteralPath $routingFile -Raw -Encoding utf8 | ConvertFrom-Json
if ([string]::IsNullOrWhiteSpace($RoleId)) {
    if ($Mode -eq "Plan") { $RoleId = "technical-architect-planner" }
    elseif ($Mode -eq "Review") { $RoleId = "code-reviewer" }
}

if (-not ($routingJson.roles.PSObject.Properties.Name -contains $RoleId)) {
    throw "SAFETY VIOLATION: Unknown RoleId '$RoleId' requested. Refusing execution."
}

$roleConfig = $routingJson.roles.$RoleId
if ($roleConfig.engine -ne "codex") {
    throw "SAFETY VIOLATION: Role '$RoleId' is routed to engine '$($roleConfig.engine)', not 'codex'."
}
if ($roleConfig.mode -ne $Mode) {
    throw "SAFETY VIOLATION: Role '$RoleId' requires mode '$($roleConfig.mode)', but orchestrator was invoked in mode '$Mode'."
}
if (-not ($routingJson.executionLanes.PSObject.Properties.Name -contains $roleConfig.lane)) {
    throw "SAFETY VIOLATION: Role '$RoleId' defines invalid execution lane '$($roleConfig.lane)'."
}

# Resolve model and validate against permitted list
$validModels = @($roleConfig.primaryModel) + @($roleConfig.permittedFallbacks)
if ([string]::IsNullOrWhiteSpace($Model) -or $Model -eq "gpt-6.1-sol") {
    $Model = $roleConfig.primaryModel
} elseif (-not ($validModels -contains $Model)) {
    throw "SAFETY VIOLATION: Model '$Model' is not permitted for role '$RoleId'. Permitted: $($validModels -join ', ')"
}

function Invoke-CodexStdin([string]$FullPrompt, [string]$OutPath, [string]$ModelName = "gpt-6.2-sol", [string]$Effort = "medium") {
    # Confine wrapper writes strictly to authorized artifact directories
    $resolvedOut = [System.IO.Path]::GetFullPath($OutPath)
    $sep = [System.IO.Path]::DirectorySeparatorChar
    $allowedDocs = [System.IO.Path]::GetFullPath((Join-Path $repo "docs\improvement")).TrimEnd($sep) + $sep
    $allowedScratch = [System.IO.Path]::GetFullPath((Join-Path $repo "scratch")).TrimEnd($sep) + $sep
    if (-not ($resolvedOut.StartsWith($allowedDocs, [System.StringComparison]::OrdinalIgnoreCase) -or $resolvedOut.StartsWith($allowedScratch, [System.StringComparison]::OrdinalIgnoreCase))) {
        throw "SAFETY VIOLATION: Output file '$OutPath' is outside authorized write directories ('docs/improvement/', 'scratch/'). Refusing write."
    }

    if (Test-Path -LiteralPath $OutPath) {
        Remove-Item -LiteralPath $OutPath -Force
    }

    Write-Host "Piping structured prompt into Codex CLI (Role: $RoleId, Model: $ModelName, Reasoning: $Effort) via stdin..."
    
    # Use PowerShell pipeline with cmd wrapper to avoid .NET Process deadlock on stderr
    $FullPrompt | & cmd.exe /c "codex.cmd exec -s read-only -c model=$ModelName -c model_reasoning_effort=$Effort -o `"$OutPath`" -"
    $codexExit = $LASTEXITCODE

    if ($codexExit -ne 0) {
        throw "Codex CLI failed with exit code $codexExit."
    }

    if (!(Test-Path -LiteralPath $OutPath)) {
        throw "Codex completed but did not produce expected output file at: $OutPath"
    }

    $content = Get-Content -LiteralPath $OutPath -Raw
    if ([string]::IsNullOrWhiteSpace($content)) {
        throw "Codex produced an empty output file at: $OutPath"
    }

    return $content
}

if ($Mode -eq "Plan") {
    Write-Host "=== CODEX ORCHESTRATOR: PLANNING TASK '$TaskId' ==="

    if ([string]::IsNullOrWhiteSpace($TaskTitle)) {
        $TaskTitle = $TaskId
    }

    # Resolve input prompt
    $userGoal = $PromptText
    if ([string]::IsNullOrWhiteSpace($userGoal) -and !([string]::IsNullOrWhiteSpace($PromptFile))) {
        if (Test-Path -LiteralPath $PromptFile) {
            $userGoal = Get-Content -LiteralPath $PromptFile -Raw
        }
    }
    if ([string]::IsNullOrWhiteSpace($userGoal)) {
        throw "Planning requires a prompt (-PromptText or -PromptFile)."
    }

    Initialize-WorkflowTask -TaskId $TaskId -TaskTitle $TaskTitle | Out-Null

    if ([string]::IsNullOrWhiteSpace($OutputFile)) {
        $OutputFile = Join-Path $plansDir "$TaskId-PLAN-v1.0.md"
    }

    $systemPrompt = @"
You are the Lead Software Architect and Technical Orchestrator for the Masarak Education Platform.
Your role: Analyze the task below, establish the technical solution, determine the strict file scope, list gate validation commands, define measurable acceptance criteria, provide a comprehensive test plan, and write a self-contained implementer brief for Antigravity (agy).

Follow these rules:
1. Ground all instructions in actual local files in this repository. Use existing discovery documents (such as docs/improvement/MAS-00-Discovery-v1.0.md and docs/improvement/MASTER_PLAN-v1.0.md) to minimize repeated codebase crawling.
2. Set minimal, bounded file scope under a section titled '### Allowed Files:'. Only list files that genuinely need modification.
3. Define exact test commands under a section titled '### Gate Commands:' (e.g. npm run test, npm run build, dotnet test, etc.) that must pass with exit code 0.
4. Provide a distinct section titled '## TEST PLAN' containing explicit test cases, test fixtures, acceptance criteria, and failure recovery guidance.
5. Provide a distinct section titled '## ANTIGRAVITY BRIEF' containing the exact, self-contained brief the local runner will feed to agy.

User Task:
Title: $TaskTitle
ID: $TaskId
Requirements:
$userGoal

Please output the complete plan in standard GitHub Flavored Markdown.
"@

    $planContent = Invoke-CodexStdin -FullPrompt $systemPrompt -OutPath $OutputFile -ModelName $Model -Effort $ReasoningEffort

    # Extract test plan if present
    $testPlanPath = if ($OutputFile -match '-PLAN-') { $OutputFile -replace '-PLAN-', '-TEST-PLAN-' } else { Join-Path $plansDir "$TaskId-TEST-PLAN-v1.0.md" }
    $testPlanMatch = [regex]::Match($planContent, '(?ms)## TEST PLAN\s*(.+?)(?=## ANTIGRAVITY BRIEF|\Z)')
    if ($testPlanMatch.Success) {
        $testPlanText = "# $TaskId Test Plan: $TaskTitle`n`n" + $testPlanMatch.Groups[1].Value.Trim()
        Set-Content -LiteralPath $testPlanPath -Value $testPlanText -Encoding utf8
        Write-Host "Test plan file: $testPlanPath"
    } else {
        $testPlanPath = $null
    }

    # Extract brief for Antigravity
    $briefPath = Join-Path $briefsDir "$TaskId.brief.md"
    $briefMatch = [regex]::Match($planContent, '(?ms)## ANTIGRAVITY BRIEF\s*(.+)$')
    if ($briefMatch.Success) {
        $briefText = $briefMatch.Groups[1].Value.Trim()
    } else {
        $briefText = $planContent
    }
    Set-Content -LiteralPath $briefPath -Value $briefText -Encoding utf8

    # Extract file scope if listed
    $allowedFiles = @()
    $scopeMatch = [regex]::Match($planContent, '(?ms)### Allowed Files[:\s]*(.+?)(?=###|\Z)')
    if ($scopeMatch.Success) {
        $fileMatches = [regex]::Matches($scopeMatch.Groups[1].Value, '`([^`]+)`')
        foreach ($fm in $fileMatches) {
            $val = $fm.Groups[1].Value.Trim()
            if ($val -and !($allowedFiles -contains $val)) { $allowedFiles += $val }
        }
    }

    # Extract gate commands if listed
    $gateCommands = @()
    $gateMatch = [regex]::Match($planContent, '(?ms)### Gate Commands[:\s]*(.+?)(?=###|\Z)')
    if ($gateMatch.Success) {
        $cmdMatches = [regex]::Matches($gateMatch.Groups[1].Value, '`([^`]+)`')
        foreach ($cm in $cmdMatches) {
            $val = $cm.Groups[1].Value.Trim()
            if ($val -and !($gateCommands -contains $val)) { $gateCommands += $val }
        }
    }

    $updates = @{
        PlanPath = $OutputFile
        BriefPath = $briefPath
        AllowedFiles = $allowedFiles
        GateCommands = $gateCommands
        Phase = "PENDING_APPROVAL"
        Status = "AWAITING_USER_APPROVAL"
    }
    if ($testPlanPath) { $updates["TestPlanPath"] = $testPlanPath }

    Update-WorkflowState -TaskId $TaskId -Updates $updates | Out-Null

    Write-Host "`nPLAN GENERATED BY CODEX:"
    Write-Host "Plan file: $OutputFile"
    if ($testPlanPath) { Write-Host "Test plan file: $testPlanPath" }
    Write-Host "Brief file: $briefPath"
    Write-Host "Phase: PENDING_APPROVAL"
    Write-Host "Status: AWAITING_USER_APPROVAL"
    Write-Host "Action required: User approval in Gemini Chat before execution."

} elseif ($Mode -eq "Review") {
    Write-Host "=== CODEX ORCHESTRATOR: TECHNICAL REVIEW FOR '$TaskId' ==="

    $state = Get-WorkflowState
    if ($null -eq $state -or $state.TaskId -ne $TaskId) {
        throw "Workflow state for '$TaskId' not found."
    }

    if ([string]::IsNullOrWhiteSpace($OutputFile)) {
        $OutputFile = Join-Path $reviewsDir "$TaskId-REVIEW-v1.0.md"
    }

    $gitDiff = git diff --no-color
    $gitStatus = git status --short

    $allowedFilesContent = @()
    if ($state.AllowedFiles) {
        foreach ($af in $state.AllowedFiles) {
            $p = Join-Path $repo $af
            if (Test-Path -LiteralPath $p) {
                $allowedFilesContent += "=== FILE: $af ===`n" + (Get-Content -LiteralPath $p -Raw)
            }
        }
    }
    $filesText = $allowedFilesContent -join "`n`n"

    $testLogs = ""
    if ($state.LastResult -and $state.LastResult.TestOutput) {
        $testLogs = $state.LastResult.TestOutput
    }

    $reviewPrompt = @"
You are the Lead Software Architect and Technical Reviewer for the Masarak Education Platform.
Review the following changes, created files, and test results against the approved task criteria.

Task: $($state.TaskId) - $($state.TaskTitle)
Original Plan: $($state.PlanPath)
Allowed Files: $(($state.AllowedFiles -join ', '))

=== GIT STATUS ===
$gitStatus

=== GIT DIFF ===
$gitDiff

=== CREATED / MODIFIED ALLOWED FILES ===
$filesText

=== RUNNER TEST VERIFICATION LOGS ===
$testLogs

Provide your technical review including:
1. Exact verdict on its own single line:
Verdict: READY
or
Verdict: CHANGES_REQUESTED
2. Acceptance Criteria Assessment (list each criteria from the plan and whether it is met)
3. Scope Compliance (verify no unapproved files were touched)
4. Code Quality & Regressions (highlight any issues found)
5. Recommendation to the Human Developer
"@

    $reviewContent = Invoke-CodexStdin -FullPrompt $reviewPrompt -OutPath $OutputFile -ModelName $Model -Effort $ReasoningEffort

    $verdictMatch = [regex]::Match($reviewContent, '(?im)^\s*#*\s*Verdict\s*:\s*(READY|CHANGES_REQUESTED)\b')
    $verdict = "CHANGES_REQUESTED"

    if ($verdictMatch.Success) {
        $extractedVerdict = $verdictMatch.Groups[1].Value.ToUpperInvariant()
        if ($extractedVerdict -eq "CHANGES_REQUESTED") {
            $verdict = "CHANGES_REQUESTED"
        } elseif ($extractedVerdict -eq "READY") {
            # Fail closed: reject if conflicting rejection tokens appear
            if ($reviewContent -match 'CHANGES_REQUESTED' -or $reviewContent -match '\[REJECTED\]') {
                Write-Host "WARNING: Ambiguous/conflicting verdict tokens detected. Failing closed to CHANGES_REQUESTED." -ForegroundColor Yellow
                $verdict = "CHANGES_REQUESTED"
            } else {
                $verdict = "READY"
            }
        }
    } else {
        Write-Host "WARNING: No explicit unambiguous 'Verdict: READY' or 'Verdict: CHANGES_REQUESTED' found. Failing closed to CHANGES_REQUESTED." -ForegroundColor Yellow
        $verdict = "CHANGES_REQUESTED"
    }

    Update-WorkflowState -TaskId $TaskId -Updates @{
        ReviewPath = $OutputFile
        Phase = "REVIEWED"
        Status = $verdict
    } | Out-Null

    Write-Host "`nCODEX TECHNICAL REVIEW COMPLETE:"
    Write-Host "Verdict: $verdict"
    Write-Host "Review file: $OutputFile"
}
