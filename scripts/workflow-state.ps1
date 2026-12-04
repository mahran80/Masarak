# scripts/ai-workflow/workflow-state.ps1
# Manages persistent local workflow state and cryptographic integrity for dual-agent orchestration.

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

# ==============================================================================
# SECTION 1: WORKFLOW STATE & SHORT-LIVED LOCKING (PRESERVED & EXTENDED)
# ==============================================================================

function Get-StateDir {
    [CmdletBinding()]
    param()
    $dir = Join-Path -Path $PSScriptRoot -ChildPath ".state"
    if (-not (Test-Path -LiteralPath $dir)) {
        New-Item -ItemType Directory -Path $dir -Force -ErrorAction Stop | Out-Null
    }
    return $dir
}

function Get-StateFilePath {
    [CmdletBinding()]
    param()
    return Join-Path -Path (Get-StateDir) -ChildPath "workflow-state.json"
}

function Get-LockFilePath {
    [CmdletBinding()]
    param()
    return Join-Path -Path (Get-StateDir) -ChildPath "workflow.lock"
}

function Get-ExecutionLockFilePath {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $false)]
        [string]$RepositoryRoot = ""
    )
    if ([string]::IsNullOrWhiteSpace($RepositoryRoot)) {
        return Join-Path -Path (Get-StateDir) -ChildPath "execution.lock"
    }
    $stateDir = Join-Path -Path $RepositoryRoot -ChildPath "scripts/ai-workflow/.state"
    if (-not (Test-Path -LiteralPath $stateDir)) {
        New-Item -ItemType Directory -Path $stateDir -Force -ErrorAction Stop | Out-Null
    }
    return Join-Path -Path $stateDir -ChildPath "execution.lock"
}

function Acquire-WorkflowLock {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$TaskId
    )
    $lockFile = Get-LockFilePath
    if (Test-Path -LiteralPath $lockFile) {
        try {
            $existing = Get-Content -LiteralPath $lockFile -Raw -ErrorAction Stop | ConvertFrom-Json
            $proc = Get-Process -Id $existing.Pid -ErrorAction SilentlyContinue
            if ($null -ne $proc) {
                throw "Workflow is locked by active process $($existing.Pid) for task '$($existing.TaskId)'"
            }
        } catch [System.Management.Automation.RuntimeException] {
            if ($_.Exception.Message -like "*Workflow is locked by active process*") {
                throw $_
            }
        }
        # Stale lock
        Remove-Item -LiteralPath $lockFile -Force -ErrorAction SilentlyContinue
    }
    $lockData = @{
        TaskId     = $TaskId
        Pid        = $PID
        AcquiredAt = (Get-Date -Format "o")
    } | ConvertTo-Json
    Set-Content -LiteralPath $lockFile -Value $lockData -Encoding utf8 -ErrorAction Stop
}

function Release-WorkflowLock {
    [CmdletBinding()]
    param()
    $lockFile = Get-LockFilePath
    if (Test-Path -LiteralPath $lockFile) {
        Remove-Item -LiteralPath $lockFile -Force -ErrorAction SilentlyContinue
    }
}

function Get-WorkflowState {
    [CmdletBinding()]
    param()
    $file = Get-StateFilePath
    if (-not (Test-Path -LiteralPath $file)) {
        return $null
    }
    return Get-Content -LiteralPath $file -Raw -Encoding utf8 -ErrorAction Stop | ConvertFrom-Json
}

function Set-WorkflowState {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        $State
    )
    $file = Get-StateFilePath
    $json = $State | ConvertTo-Json -Depth 10
    $tmp = "$file.$PID.tmp"
    Set-Content -LiteralPath $tmp -Value $json -Encoding utf8 -ErrorAction Stop
    Move-Item -LiteralPath $tmp -Destination $file -Force -ErrorAction Stop
}

function Initialize-WorkflowTask {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$TaskId,

        [Parameter(Mandatory = $true)]
        [string]$TaskTitle
    )
    Acquire-WorkflowLock -TaskId $TaskId
    try {
        $state = [PSCustomObject]@{
            TaskId           = $TaskId
            TaskTitle        = $TaskTitle
            Phase            = "PLANNING"
            Status           = "IN_PROGRESS"
            Approved         = $false
            ApprovedAt       = $null
            PlanPath         = $null
            TestPlanPath     = $null
            BriefPath        = $null
            AllowedFiles     = @()
            AllowedAdditions = @()
            AllowedDeletions = @()
            GateCommands     = @()
            RepairsAttempted = 0
            MaxRepairs       = 3
            Failures         = @()
            LastResult       = $null
            CreatedAt        = (Get-Date -Format "o")
            UpdatedAt        = (Get-Date -Format "o")
        }
        Set-WorkflowState -State $state
        return $state
    }
    finally {
        Release-WorkflowLock
    }
}

function Approve-WorkflowTask {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$TaskId
    )
    Acquire-WorkflowLock -TaskId $TaskId
    try {
        $state = Get-WorkflowState
        if ($null -eq $state -or $state.TaskId -ne $TaskId) {
            throw "Cannot approve task '$TaskId': State not found or mismatch"
        }
        if ([string]::IsNullOrWhiteSpace($state.PlanPath) -or -not (Test-Path -LiteralPath $state.PlanPath)) {
            throw "Cannot approve task '$TaskId': No valid plan file found on disk"
        }
        $state.Approved = $true
        $state.ApprovedAt = (Get-Date -Format "o")
        $state.Phase = "APPROVED"
        $state.Status = "PENDING_EXECUTION"
        $state.UpdatedAt = (Get-Date -Format "o")
        Set-WorkflowState -State $state
        return $state
    }
    finally {
        Release-WorkflowLock
    }
}

function Update-WorkflowState {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$TaskId,

        [Parameter(Mandatory = $true)]
        [hashtable]$Updates
    )
    Acquire-WorkflowLock -TaskId $TaskId
    try {
        $state = Get-WorkflowState
        if ($null -eq $state -or $state.TaskId -ne $TaskId) {
            throw "Task '$TaskId' state not found or mismatch"
        }
        foreach ($key in $Updates.Keys) {
            $state | Add-Member -MemberType NoteProperty -Name $key -Value $Updates[$key] -Force
        }
        $state.UpdatedAt = (Get-Date -Format "o")
        Set-WorkflowState -State $state
        return $state
    }
    finally {
        Release-WorkflowLock
    }
}

# ==============================================================================
# SECTION 2: PATH CONFINEMENT & TOPOLOGY VERIFICATION
# ==============================================================================

function New-IntegrityException {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$Code,

        [Parameter(Mandatory = $true)]
        [string]$Reason,

        [Parameter(Mandatory = $false)]
        [string]$Path = ""
    )
    $msg = "[$Code] $Reason"
    if (-not [string]::IsNullOrWhiteSpace($Path)) {
        $msg += " (Path: $Path)"
    }
    $ex = [System.InvalidOperationException]::new($msg)
    $ex.Data["Code"] = $Code
    $ex.Data["Reason"] = $Reason
    $ex.Data["Path"] = $Path
    return $ex
}

function Get-RelativePathCompat {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$BasePath,

        [Parameter(Mandatory = $true)]
        [string]$TargetPath
    )
    $baseFull = [System.IO.Path]::GetFullPath($BasePath).TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar
    $targetFull = [System.IO.Path]::GetFullPath($TargetPath)
    if ($targetFull.StartsWith($baseFull, [System.StringComparison]::OrdinalIgnoreCase)) {
        return $targetFull.Substring($baseFull.Length).Replace('\', '/')
    }
    $baseUri = [System.Uri]::new($baseFull)
    $targetUri = [System.Uri]::new($targetFull)
    $relUri = $baseUri.MakeRelativeUri($targetUri)
    return [System.Uri]::UnescapeDataString($relUri.ToString()).Replace('\', '/')
}

function Run-GateVerification {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$Commands
    )
    $results = [System.Collections.Generic.List[object]]::new()
    $allPassed = $true

    foreach ($cmd in $Commands) {
        if ([string]::IsNullOrWhiteSpace($cmd)) { continue }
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

function Assert-NoReparsePoint {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path
    )
    if (Test-Path -LiteralPath $Path) {
        $item = Get-Item -LiteralPath $Path -Force -ErrorAction Stop
        if (($item.Attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) {
            throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Reparse point detected (symlink/junction prohibited)" -Path $Path)
        }
    }
}

function Resolve-ConfinedRepositoryPath {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$RepositoryRoot,

        [Parameter(Mandatory = $true)]
        [string]$RelativePath
    )
    if ([string]::IsNullOrWhiteSpace($RelativePath)) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Relative path cannot be empty")
    }

    $norm = $RelativePath.Replace('\', '/')
    
    # Reject absolute, rooted, drive-relative, UNC, provider-qualified
    if ($norm.StartsWith('/') -or $norm.StartsWith('//') -or $norm -match '^[A-Za-z]:' -or $norm.Contains('::')) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Path must be strictly repository-relative" -Path $RelativePath)
    }

    $segments = $norm.Split('/')
    foreach ($seg in $segments) {
        if ([string]::IsNullOrWhiteSpace($seg)) {
            throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Path contains empty segment" -Path $RelativePath)
        }
        if ($seg -eq '.' -or $seg -eq '..') {
            throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Path contains directory traversal segment (. or ..)" -Path $RelativePath)
        }
        if ($seg.EndsWith(' ') -or $seg.EndsWith('.')) {
            throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Path segment ends with space or period" -Path $RelativePath)
        }
        if ($seg.IndexOfAny([System.IO.Path]::GetInvalidFileNameChars()) -ge 0) {
            throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Path contains invalid filename characters" -Path $RelativePath)
        }
    }

    $repoFull = [System.IO.Path]::GetFullPath($RepositoryRoot)
    $candidateFull = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($repoFull, ($norm -replace '/', [System.IO.Path]::DirectorySeparatorChar)))
    $repoPrefix = $repoFull.TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar

    if (-not $candidateFull.StartsWith($repoPrefix, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Path escapes repository root" -Path $RelativePath)
    }
    if ($candidateFull.Equals($repoFull, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Path resolves to repository root itself" -Path $RelativePath)
    }

    # Inspect ancestor directories for reparse points
    $curr = [System.IO.Path]::GetDirectoryName($candidateFull)
    while ($curr.Length -ge $repoFull.Length) {
        if (Test-Path -LiteralPath $curr) {
            Assert-NoReparsePoint -Path $curr
        }
        if ($curr.Length -eq $repoFull.Length) { break }
        $curr = [System.IO.Path]::GetDirectoryName($curr)
    }

    if (Test-Path -LiteralPath $candidateFull) {
        Assert-NoReparsePoint -Path $candidateFull
    }

    return [PSCustomObject]@{
        FullPath     = $candidateFull
        RelativePath = $norm
    }
}

# ==============================================================================
# SECTION 3: HASHING & MANIFEST GENERATION
# ==============================================================================

function Get-FileSha256 {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path
    )
    $stream = [System.IO.File]::Open($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::Read)
    try {
        $hasher = [System.Security.Cryptography.SHA256]::Create()
        $bytes = $hasher.ComputeHash($stream)
        return [System.BitConverter]::ToString($bytes).Replace('-', '').ToLowerInvariant()
    }
    finally {
        $stream.Dispose()
    }
}

function Get-FileContentFingerprint {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$RepositoryRoot,

        [Parameter(Mandatory = $true)]
        [string]$RelativePath
    )
    $resolved = Resolve-ConfinedRepositoryPath -RepositoryRoot $RepositoryRoot -RelativePath $RelativePath
    $fileInfo = [System.IO.FileInfo]::new($resolved.FullPath)
    if (-not $fileInfo.Exists) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "File does not exist" -Path $resolved.RelativePath)
    }

    $stream = [System.IO.File]::Open($resolved.FullPath, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::Read)
    $hashHex = ""
    try {
        $hasher = [System.Security.Cryptography.SHA256]::Create()
        $hashBytes = $hasher.ComputeHash($stream)
        $hashHex = [System.BitConverter]::ToString($hashBytes).Replace('-', '').ToLowerInvariant()
    }
    catch {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Failed to compute SHA-256 for file: $($_.Exception.Message)" -Path $resolved.RelativePath)
    }
    finally {
        $stream.Dispose()
    }

    $fileInfo.Refresh()
    return [PSCustomObject]@{
        RelativePath     = $resolved.RelativePath
        Sha256           = $hashHex
        SizeBytes        = $fileInfo.Length
        LastWriteTimeUtc = $fileInfo.LastWriteTimeUtc.ToString("o")
    }
}

function Get-TrackedRepositoryInventory {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$RepositoryRoot
    )
    $repoFull = [System.IO.Path]::GetFullPath($RepositoryRoot)
    
    # Use git ls-files -z to retrieve NUL-delimited tracked files
    $gitOutput = & git.exe -C $repoFull ls-files -z
    if ($LASTEXITCODE -ne 0) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "git ls-files failed with exit code $LASTEXITCODE")
    }

    $trackedSet = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    $rawString = [System.Text.Encoding]::UTF8.GetString([System.Text.Encoding]::Default.GetBytes($gitOutput))
    $items = $rawString.Split(@([char]0), [System.StringSplitOptions]::RemoveEmptyEntries)
    
    foreach ($item in $items) {
        $norm = $item.Trim().Replace('\', '/')
        if (-not [string]::IsNullOrWhiteSpace($norm)) {
            $trackedSet.Add($norm) | Out-Null
        }
    }

    $sortedList = [System.Collections.Generic.List[string]]::new($trackedSet)
    $sortedList.Sort([System.StringComparer]::Ordinal)
    $inventoryJoined = ($sortedList -join "`n")
    $hasher = [System.Security.Cryptography.SHA256]::Create()
    $invHashBytes = $hasher.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($inventoryJoined))
    $invDigest = [System.BitConverter]::ToString($invHashBytes).Replace('-', '').ToLowerInvariant()

    return [PSCustomObject]@{
        Paths       = $trackedSet
        SortedList  = $sortedList
        Fingerprint = $invDigest
    }
}

function Get-DirectoryContentManifest {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$RepositoryRoot,

        [Parameter(Mandatory = $false)]
        [string[]]$Exclusions = @(
            'node_modules',
            'dist',
            'build',
            'bin',
            'obj',
            '.angular',
            'playwright-report',
            'test-results',
            'coverage',
            '.git',
            'scripts/ai-workflow/.state'
        )
    )
    $repoFull = [System.IO.Path]::GetFullPath($RepositoryRoot)
    $trackedInv = Get-TrackedRepositoryInventory -RepositoryRoot $repoFull

    # Build exclusion segment sets
    $exactSubtreeExclusions = [System.Collections.Generic.List[string]]::new()
    $segmentExclusions = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)

    foreach ($ex in $Exclusions) {
        $normEx = $ex.Trim().Replace('\', '/')
        if ($normEx.Contains('/')) {
            $exactSubtreeExclusions.Add($normEx.TrimEnd('/'))
        } else {
            $segmentExclusions.Add($normEx) | Out-Null
        }
    }

    $entries = [System.Collections.Generic.List[object]]::new()
    $seenPaths = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)

    function Should-ExcludePath([string]$RelativePath, [bool]$IsTracked) {
        if ($IsTracked) {
            # Rule: Tracked file protection takes precedence over ordinary directory exclusions
            # However, tracked files in .git or runner control plane are an unsupported policy conflict
            if ($RelativePath.StartsWith('.git/') -or $RelativePath.StartsWith('scripts/ai-workflow/.state/')) {
                throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Tracked file inside .git or runner state is an unsupported conflict" -Path $RelativePath)
            }
            return $false
        }

        # Check exact subtree exclusions
        foreach ($subtree in $exactSubtreeExclusions) {
            if ($RelativePath.Equals($subtree, [System.StringComparison]::OrdinalIgnoreCase) -or
                $RelativePath.StartsWith($subtree + "/", [System.StringComparison]::OrdinalIgnoreCase)) {
                return $true
            }
        }

        # Check segment exclusions
        $parts = $RelativePath.Split('/')
        for ($i = 0; $i -lt ($parts.Length - 1); $i++) {
            if ($segmentExclusions.Contains($parts[$i])) {
                return $true
            }
        }
        return $false
    }

    # Recursive directory scanner
    function Walk-Directory([string]$CurrentDir) {
        Assert-NoReparsePoint -Path $CurrentDir
        $dirInfo = [System.IO.DirectoryInfo]::new($CurrentDir)
        
        $files = $null
        $subdirs = $null
        try {
            $files = $dirInfo.GetFiles()
            $subdirs = $dirInfo.GetDirectories()
        } catch {
            throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Cannot enumerate directory: $($_.Exception.Message)" -Path $CurrentDir)
        }

        foreach ($file in $files) {
            $rel = Get-RelativePathCompat -BasePath $repoFull -TargetPath $file.FullName
            $isTracked = $trackedInv.Paths.Contains($rel)
            if (-not (Should-ExcludePath -RelativePath $rel -IsTracked $isTracked)) {
                $fp = Get-FileContentFingerprint -RepositoryRoot $repoFull -RelativePath $rel
                if ($seenPaths.Contains($fp.RelativePath)) {
                    throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Path case/normalization collision" -Path $fp.RelativePath)
                }
                $seenPaths.Add($fp.RelativePath) | Out-Null
                $entries.Add($fp)
            }
        }

        foreach ($sub in $subdirs) {
            $relDir = Get-RelativePathCompat -BasePath $repoFull -TargetPath $sub.FullName
            
            # Check if this entire directory is excluded and has zero tracked files inside
            $hasTrackedInside = $false
            $prefix = $relDir + "/"
            foreach ($tp in $trackedInv.Paths) {
                if ($tp.StartsWith($prefix, [System.StringComparison]::OrdinalIgnoreCase)) {
                    $hasTrackedInside = $true
                    break
                }
            }

            if (-not $hasTrackedInside) {
                $isExcludedDir = $false
                foreach ($subtree in $exactSubtreeExclusions) {
                    if ($relDir.Equals($subtree, [System.StringComparison]::OrdinalIgnoreCase) -or
                        $relDir.StartsWith($subtree + "/", [System.StringComparison]::OrdinalIgnoreCase)) {
                        $isExcludedDir = $true
                        break
                    }
                }
                if (-not $isExcludedDir) {
                    if ($segmentExclusions.Contains($sub.Name)) {
                        $isExcludedDir = $true
                    }
                }
                if ($isExcludedDir) {
                    continue
                }
            }

            Walk-Directory -CurrentDir $sub.FullName
        }
    }

    Walk-Directory -CurrentDir $repoFull

    # Also ensure any tracked file not discovered by filesystem walk (e.g. absent or unlinked) is verified
    foreach ($trackedPath in $trackedInv.SortedList) {
        if (-not $seenPaths.Contains($trackedPath)) {
            $resolved = Resolve-ConfinedRepositoryPath -RepositoryRoot $repoFull -RelativePath $trackedPath
            if (Test-Path -LiteralPath $resolved.FullPath) {
                $fp = Get-FileContentFingerprint -RepositoryRoot $repoFull -RelativePath $trackedPath
                $seenPaths.Add($fp.RelativePath) | Out-Null
                $entries.Add($fp)
            }
        }
    }

    # Sort deterministically by RelativePath ordinal
    $sortedEntries = [System.Collections.Generic.List[object]]::new($entries)
    $sortedEntries.Sort([System.Comparison[object]]{
        param($a, $b)
        [System.StringComparer]::Ordinal.Compare($a.RelativePath, $b.RelativePath)
    })

    return @($sortedEntries.ToArray())
}

# ==============================================================================
# SECTION 4: STRICT MANIFEST SERIALIZATION & VALIDATION
# ==============================================================================

function ConvertTo-JsonStrictManifest {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [AllowEmptyCollection()]
        [object[]]$Manifest
    )
    if ($null -eq $Manifest -or $Manifest.Count -eq 0) {
        return "[]"
    }

    $sb = [System.Text.StringBuilder]::new()
    $sb.AppendLine("[") | Out-Null
    for ($i = 0; $i -lt $Manifest.Count; $i++) {
        $entry = $Manifest[$i]
        $comma = if ($i -lt ($Manifest.Count - 1)) { "," } else { "" }
        $rel = $entry.RelativePath.Replace('\', '\\').Replace('"', '\"')
        $line = "  {`"RelativePath`": `"$rel`", `"Sha256`": `"$($entry.Sha256)`", `"SizeBytes`": $($entry.SizeBytes), `"LastWriteTimeUtc`": `"$($entry.LastWriteTimeUtc)`"}$comma"
        $sb.AppendLine($line) | Out-Null
    }
    $sb.Append("]") | Out-Null
    return $sb.ToString()
}

function Read-ValidatedContentManifest {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path
    )
    if (-not (Test-Path -LiteralPath $Path)) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Manifest file does not exist" -Path $Path)
    }

    $raw = [System.IO.File]::ReadAllText($Path, [System.Text.Encoding]::UTF8)
    if ([string]::IsNullOrWhiteSpace($raw)) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Manifest is empty" -Path $Path)
    }

    $parsed = $null
    try {
        $parsed = ConvertFrom-Json -InputObject $raw -ErrorAction Stop
    } catch {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Manifest JSON syntax invalid: $($_.Exception.Message)" -Path $Path)
    }

    if ($null -eq $parsed) {
        return @()
    }

    $list = @($parsed)
    $validated = [System.Collections.Generic.List[object]]::new()
    $seenPaths = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)

    foreach ($item in $list) {
        if (-not ($item.PSObject.Properties.Match("RelativePath").Count -gt 0 -and
                  $item.PSObject.Properties.Match("Sha256").Count -gt 0 -and
                  $item.PSObject.Properties.Match("SizeBytes").Count -gt 0 -and
                  $item.PSObject.Properties.Match("LastWriteTimeUtc").Count -gt 0)) {
            throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Manifest entry missing required fields" -Path $Path)
        }
        $rel = [string]$item.RelativePath
        $sha = [string]$item.Sha256
        $size = [int64]$item.SizeBytes

        if ($sha.Length -ne 64 -or $sha -notmatch '^[0-9a-f]{64}$') {
            throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Manifest entry has invalid SHA-256 string" -Path $rel)
        }
        if ($size -lt 0) {
            throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Manifest entry has negative byte size" -Path $rel)
        }
        if ($seenPaths.Contains($rel)) {
            throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Duplicate relative path in manifest" -Path $rel)
        }
        $seenPaths.Add($rel) | Out-Null
        $validated.Add($item)
    }

    return @($validated.ToArray())
}

function Write-FileCreateNew {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path,

        [Parameter(Mandatory = $true)]
        [string]$Content
    )
    $parent = [System.IO.Path]::GetDirectoryName($Path)
    if (-not (Test-Path -LiteralPath $parent)) {
        New-Item -ItemType Directory -Path $parent -Force -ErrorAction Stop | Out-Null
    }

    # Open with FileMode.CreateNew to ensure we never overwrite an existing file
    $stream = $null
    try {
        $stream = [System.IO.File]::Open($Path, [System.IO.FileMode]::CreateNew, [System.IO.FileAccess]::Write, [System.IO.FileShare]::None)
        $bytes = [System.Text.UTF8Encoding]::new($false).GetBytes($Content)
        $stream.Write($bytes, 0, $bytes.Length)
    }
    catch [System.IO.IOException] {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Target file already exists (create-new violated)" -Path $Path)
    }
    finally {
        if ($null -ne $stream) { $stream.Dispose() }
    }
}

# ==============================================================================
# SECTION 5: MANIFEST SEALING & BASELINE PROTECTION
# ==============================================================================

function Protect-PreDispatchManifest {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$RepositoryRoot,

        [Parameter(Mandatory = $true)]
        [string]$TaskId,

        [Parameter(Mandatory = $true)]
        [AllowEmptyCollection()]
        [object[]]$PreManifest
    )
    $repoFull = [System.IO.Path]::GetFullPath($RepositoryRoot)
    $manifestsDir = Join-Path -Path $repoFull -ChildPath "scripts/ai-workflow/.state/manifests"
    if (-not (Test-Path -LiteralPath $manifestsDir)) {
        New-Item -ItemType Directory -Path $manifestsDir -Force -ErrorAction Stop | Out-Null
    }

    $preManifestPath = Join-Path -Path $manifestsDir -ChildPath "$TaskId-pre.json"
    $digestPath = Join-Path -Path $manifestsDir -ChildPath "$TaskId-pre.sha256"

    if (Test-Path -LiteralPath $preManifestPath) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Pre-dispatch manifest already exists; cannot overwrite" -Path $preManifestPath)
    }
    if (Test-Path -LiteralPath $digestPath) {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Pre-dispatch digest already exists; cannot overwrite" -Path $digestPath)
    }

    $json = ConvertTo-JsonStrictManifest -Manifest $PreManifest
    Write-FileCreateNew -Path $preManifestPath -Content $json

    # Set ReadOnly attribute on manifest
    [System.IO.File]::SetAttributes($preManifestPath, [System.IO.FileAttributes]::ReadOnly)

    # Compute digest of persisted bytes
    $digest = Get-FileSha256 -Path $preManifestPath
    Write-FileCreateNew -Path $digestPath -Content "$digest`n"
    [System.IO.File]::SetAttributes($digestPath, [System.IO.FileAttributes]::ReadOnly)

    # Open guard handle with FileShare.Read (prohibits write/delete sharing)
    $guardHandle = [System.IO.File]::Open($preManifestPath, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::Read)

    return [PSCustomObject]@{
        TaskId       = $TaskId
        ManifestPath = $preManifestPath
        DigestPath   = $digestPath
        Digest       = $digest
        GuardStream  = $guardHandle
    }
}

function Assert-PreDispatchManifestIntegrity {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [pscustomobject]$Seal
    )
    if ($null -eq $Seal -or $null -eq $Seal.GuardStream) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Pre-dispatch manifest seal handle missing")
    }

    if (-not (Test-Path -LiteralPath $Seal.ManifestPath)) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Pre-dispatch manifest missing from disk" -Path $Seal.ManifestPath)
    }

    # Verify ReadOnly attribute remains set
    $item = Get-Item -LiteralPath $Seal.ManifestPath -Force -ErrorAction Stop
    if (($item.Attributes -band [System.IO.FileAttributes]::ReadOnly) -eq 0) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Pre-dispatch manifest ReadOnly attribute was stripped" -Path $Seal.ManifestPath)
    }

    # Recalculate digest of persisted file and compare with authoritative in-memory digest
    $currentDigest = Get-FileSha256 -Path $Seal.ManifestPath
    if (-not $currentDigest.Equals($Seal.Digest, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Pre-dispatch manifest digest mismatch (tampering detected)" -Path $Seal.ManifestPath)
    }

    # Verify digest file
    if (-not (Test-Path -LiteralPath $Seal.DigestPath)) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Pre-dispatch digest file missing from disk" -Path $Seal.DigestPath)
    }
    $digestFileText = [System.IO.File]::ReadAllText($Seal.DigestPath).Trim()
    if (-not $digestFileText.Equals($Seal.Digest, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Pre-dispatch digest file content mismatch" -Path $Seal.DigestPath)
    }

    # Read and validate manifest entries
    $entries = Read-ValidatedContentManifest -Path $Seal.ManifestPath
    return $entries
}

# ==============================================================================
# SECTION 6: DELTA COMPARISON & CHECKPOINT VERIFICATION
# ==============================================================================

function New-IntegrityExecutionContract {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$TaskId,

        [Parameter(Mandatory = $false)]
        [string[]]$AllowedFiles = @(),

        [Parameter(Mandatory = $false)]
        [string[]]$AllowedAdditions = @(),

        [Parameter(Mandatory = $false)]
        [string[]]$AllowedDeletions = @(),

        [Parameter(Mandatory = $false)]
        [object[]]$ArtifactRegistrations = @(),

        [Parameter(Mandatory = $false)]
        [string[]]$GateCommands = @(),

        [Parameter(Mandatory = $false)]
        [int]$MaxRepairs = 3,

        [Parameter(Mandatory = $false)]
        [string[]]$ExclusionPolicy = @(
            'node_modules',
            'dist',
            'build',
            'bin',
            'obj',
            '.angular',
            'playwright-report',
            'test-results',
            'coverage',
            '.git',
            'scripts/ai-workflow/.state'
        )
    )
    $cleanFiles = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($f in $AllowedFiles) {
        $norm = $f.Trim().Replace('\', '/')
        if (-not [string]::IsNullOrWhiteSpace($norm)) { $cleanFiles.Add($norm) | Out-Null }
    }

    $cleanAdd = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($a in $AllowedAdditions) {
        $norm = $a.Trim().Replace('\', '/')
        if (-not [string]::IsNullOrWhiteSpace($norm)) { $cleanAdd.Add($norm) | Out-Null }
    }

    $cleanDel = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($d in $AllowedDeletions) {
        $norm = $d.Trim().Replace('\', '/')
        if (-not [string]::IsNullOrWhiteSpace($norm)) { $cleanDel.Add($norm) | Out-Null }
    }

    return [PSCustomObject]@{
        TaskId                = $TaskId
        AllowedFiles          = $cleanFiles
        AllowedAdditions      = $cleanAdd
        AllowedDeletions      = $cleanDel
        ArtifactRegistrations = $ArtifactRegistrations
        GateCommands          = $GateCommands
        MaxRepairs            = $MaxRepairs
        ExclusionPolicy       = $ExclusionPolicy
    }
}

function Compare-ContentManifests {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [AllowEmptyCollection()]
        [object[]]$PreManifest,

        [Parameter(Mandatory = $true)]
        [AllowEmptyCollection()]
        [object[]]$PostManifest,

        [Parameter(Mandatory = $true)]
        [pscustomobject]$ExecutionContract,

        [Parameter(Mandatory = $false)]
        [hashtable]$ArtifactReceipts = @{}
    )
    $preMap = [System.Collections.Generic.Dictionary[string, object]]::new([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in $PreManifest) {
        $preMap[$entry.RelativePath] = $entry
    }

    $postMap = [System.Collections.Generic.Dictionary[string, object]]::new([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in $PostManifest) {
        $postMap[$entry.RelativePath] = $entry
    }

    $allPaths = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($p in $preMap.Keys) { $allPaths.Add($p) | Out-Null }
    foreach ($p in $postMap.Keys) { $allPaths.Add($p) | Out-Null }

    $authMod = [System.Collections.Generic.List[string]]::new()
    $unauthMod = [System.Collections.Generic.List[string]]::new()
    $authAdd = [System.Collections.Generic.List[string]]::new()
    $unauthAdd = [System.Collections.Generic.List[string]]::new()
    $authDel = [System.Collections.Generic.List[string]]::new()
    $unauthDel = [System.Collections.Generic.List[string]]::new()
    $deltaFiles = [System.Collections.Generic.List[string]]::new()

    foreach ($path in $allPaths) {
        $inPre = $preMap.ContainsKey($path)
        $inPost = $postMap.ContainsKey($path)

        if ($inPre -and $inPost) {
            $preEntry = $preMap[$path]
            $postEntry = $postMap[$path]
            if (-not ($preEntry.Sha256.Equals($postEntry.Sha256, [System.StringComparison]::OrdinalIgnoreCase) -and
                      $preEntry.SizeBytes -eq $postEntry.SizeBytes)) {
                $deltaFiles.Add($path)
                if ($ExecutionContract.AllowedFiles.Contains($path)) {
                    $authMod.Add($path)
                } else {
                    $unauthMod.Add($path)
                }
            }
        }
        elseif (-not $inPre -and $inPost) {
            $deltaFiles.Add($path)
            $isApprovedSourceAdd = $ExecutionContract.AllowedAdditions.Contains($path)
            
            # Check if this is a registered artifact with a valid receipt
            $isApprovedArtifact = $false
            if ($null -ne $ExecutionContract.ArtifactRegistrations) {
                foreach ($reg in $ExecutionContract.ArtifactRegistrations) {
                    if ($reg.RelativePath.Equals($path, [System.StringComparison]::OrdinalIgnoreCase)) {
                        if ($ArtifactReceipts.ContainsKey($path)) {
                            $receipt = $ArtifactReceipts[$path]
                            $postEntry = $postMap[$path]
                            if ($receipt.Sha256.Equals($postEntry.Sha256, [System.StringComparison]::OrdinalIgnoreCase)) {
                                $isApprovedArtifact = $true
                            }
                        }
                        break
                    }
                }
            }

            if ($isApprovedSourceAdd -or $isApprovedArtifact) {
                $authAdd.Add($path)
            } else {
                $unauthAdd.Add($path)
            }
        }
        elseif ($inPre -and -not $inPost) {
            $deltaFiles.Add($path)
            if ($ExecutionContract.AllowedDeletions.Contains($path)) {
                $authDel.Add($path)
            } else {
                $unauthDel.Add($path)
            }
        }
    }

    $compliant = ($unauthMod.Count -eq 0 -and $unauthAdd.Count -eq 0 -and $unauthDel.Count -eq 0)

    return [PSCustomObject]@{
        Compliant                   = $compliant
        AuthorizedModifications     = @($authMod.ToArray())
        UnauthorizedModifications   = @($unauthMod.ToArray())
        AuthorizedAdditions         = @($authAdd.ToArray())
        UnauthorizedAdditions       = @($unauthAdd.ToArray())
        AuthorizedDeletions         = @($authDel.ToArray())
        UnauthorizedDeletions       = @($unauthDel.ToArray())
        DeltaFiles                  = @($deltaFiles.ToArray())
    }
}

function Write-RegisteredTaskArtifact {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [pscustomobject]$Context,

        [Parameter(Mandatory = $true)]
        [string]$RelativePath,

        [Parameter(Mandatory = $true)]
        [string]$Content
    )
    $norm = $RelativePath.Replace('\', '/')
    $registration = $null
    foreach ($reg in $Context.ExecutionContract.ArtifactRegistrations) {
        if ($reg.RelativePath.Equals($norm, [System.StringComparison]::OrdinalIgnoreCase)) {
            $registration = $reg
            break
        }
    }

    if ($null -eq $registration) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Attempted to write unregistered artifact" -Path $norm)
    }
    if ($registration.Producer -ne "Runner") {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Only Runner can produce this registered artifact" -Path $norm)
    }

    $resolved = Resolve-ConfinedRepositoryPath -RepositoryRoot $Context.RepositoryRoot -RelativePath $norm
    if (Test-Path -LiteralPath $resolved.FullPath) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Registered artifact destination already exists; cannot overwrite" -Path $norm)
    }

    Write-FileCreateNew -Path $resolved.FullPath -Content $Content
    $fp = Get-FileContentFingerprint -RepositoryRoot $Context.RepositoryRoot -RelativePath $norm

    if ($null -eq $Context.ArtifactReceipts) {
        $Context.ArtifactReceipts = @{}
    }
    $Context.ArtifactReceipts[$norm] = $fp
    return $fp
}

function Invoke-IntegrityCheckpoint {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$CheckpointId,

        [Parameter(Mandatory = $true)]
        [pscustomobject]$Context,

        [Parameter(Mandatory = $true)]
        [string]$PostManifestPath
    )
    # 1. Verify pre-manifest seal before scanning
    Assert-PreDispatchManifestIntegrity -Seal $Context.PreManifestSeal | Out-Null

    # 2. Verify tracked inventory unchanged
    $currentTracked = Get-TrackedRepositoryInventory -RepositoryRoot $Context.RepositoryRoot
    if (-not $currentTracked.Fingerprint.Equals($Context.TrackedInventory.Fingerprint, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw (New-IntegrityException -Code "FAIL_INTEGRITY_SCAN" -Reason "Tracked repository inventory changed during execution")
    }

    # 3. Walk and compute current post-manifest
    $postManifest = Get-DirectoryContentManifest -RepositoryRoot $Context.RepositoryRoot -Exclusions $Context.ExecutionContract.ExclusionPolicy

    # 4. Re-verify pre-manifest seal after scanning
    Assert-PreDispatchManifestIntegrity -Seal $Context.PreManifestSeal | Out-Null

    # 5. Persist post-manifest with create-new semantics
    $postJson = ConvertTo-JsonStrictManifest -Manifest $postManifest
    Write-FileCreateNew -Path $PostManifestPath -Content $postJson

    # 6. Compare with original baseline
    $audit = Compare-ContentManifests `
        -PreManifest $Context.OriginalPreManifest `
        -PostManifest $postManifest `
        -ExecutionContract $Context.ExecutionContract `
        -ArtifactReceipts $Context.ArtifactReceipts

    if (-not $audit.Compliant) {
        $reasons = [System.Collections.Generic.List[string]]::new()
        if ($audit.UnauthorizedModifications.Count -gt 0) {
            $reasons.Add("Unauthorized modifications: " + ($audit.UnauthorizedModifications -join ", "))
        }
        if ($audit.UnauthorizedAdditions.Count -gt 0) {
            $reasons.Add("Unauthorized additions: " + ($audit.UnauthorizedAdditions -join ", "))
        }
        if ($audit.UnauthorizedDeletions.Count -gt 0) {
            $reasons.Add("Unauthorized deletions: " + ($audit.UnauthorizedDeletions -join ", "))
        }
        throw (New-IntegrityException -Code "FAILED_SCOPE_VIOLATION" -Reason ($reasons -join " | "))
    }

    return $audit
}

# ==============================================================================
# SECTION 7: FULL-RUN EXECUTION LOCKING
# ==============================================================================

function Acquire-IntegrityRunLock {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$RepositoryRoot,

        [Parameter(Mandatory = $true)]
        [string]$TaskId
    )
    $lockFile = Get-ExecutionLockFilePath -RepositoryRoot $RepositoryRoot
    $stream = $null
    try {
        $stream = [System.IO.File]::Open($lockFile, [System.IO.FileMode]::CreateNew, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
        $lockData = @{
            TaskId     = $TaskId
            Pid        = $PID
            AcquiredAt = (Get-Date -Format "o")
        } | ConvertTo-Json
        $bytes = [System.Text.UTF8Encoding]::new($false).GetBytes($lockData)
        $stream.Write($bytes, 0, $bytes.Length)
        $stream.Flush()
    }
    catch [System.IO.IOException] {
        throw (New-IntegrityException -Code "FAILED_PREFLIGHT" -Reason "Another runner execution holds active lock" -Path $lockFile)
    }

    return [PSCustomObject]@{
        LockPath = $lockFile
        Stream   = $stream
        TaskId   = $TaskId
        Pid      = $PID
    }
}

function Release-IntegrityRunLock {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        $Lock
    )
    if ($null -ne $Lock -and $null -ne $Lock.Stream) {
        try {
            $Lock.Stream.Dispose()
        } catch {}
        if (Test-Path -LiteralPath $Lock.LockPath) {
            Remove-Item -LiteralPath $Lock.LockPath -Force -ErrorAction SilentlyContinue
        }
    }
}
