$ErrorActionPreference = 'Stop'

# Confirmed project source and existing local Git working folder.
$source = 'U:\5th-Semester\Web Development\Sem- Project\HvacComplyWeb_MVC_NET10_EXTENDED\HvacComplyWeb'
$repo = 'U:\5th-Semester\Web Development\Sem-Project\HVAC-Comply-MVC-Minimal\HVAC-Comply-MVC-Minimal'
$expectedRemote = 'https://github.com/Umar-Gulzar-2/HVACComply-Web-Project.git'
$commitMessage = 'D4 submission 3 Dec 26'

Write-Host 'HVAC Comply repository replacement' -ForegroundColor Cyan
Write-Host "SOURCE: $source"
Write-Host "REPO:   $repo"
Write-Host "REMOTE: $expectedRemote"

if (-not (Test-Path (Join-Path $source 'HvacComply.Web.sln'))) {
    throw "New solution not found at '$source'. Extract HvacComplyWeb_MVC_NET10_EXTENDED.zip so HvacComply.Web.sln is directly inside the HvacComplyWeb folder."
}
if (-not (Test-Path (Join-Path $source 'HvacComply.Web.csproj'))) {
    throw 'HvacComply.Web.csproj was not found in the source folder.'
}
if (-not (Test-Path (Join-Path $repo '.git'))) {
    throw "The existing local Git repository was not found at '$repo'. This script will not create a new repository."
}

$actualRemote = (git -C $repo remote get-url origin).Trim()
if ($LASTEXITCODE -ne 0 -or $actualRemote -ne $expectedRemote) {
    throw "Wrong origin remote. Expected '$expectedRemote' but found '$actualRemote'. Nothing was deleted."
}

$currentBranch = (git -C $repo branch --show-current).Trim()
if ($LASTEXITCODE -ne 0) { throw 'Could not read the current Git branch.' }
if ($currentBranch -ne 'main') {
    throw "The existing checkout is on '$currentBranch', not 'main'. Switch to main manually and run this script again."
}

$dirty = git -C $repo status --porcelain
if ($LASTEXITCODE -ne 0) { throw 'Could not check Git working-tree status.' }
if ($dirty) {
    Write-Host $dirty
    throw 'The old repository has uncommitted changes. Commit or back them up first; the script will not discard them.'
}

Write-Host 'Fetching latest main from GitHub...' -ForegroundColor Yellow
git -C $repo fetch origin
if ($LASTEXITCODE -ne 0) { throw 'git fetch failed.' }
git -C $repo pull --ff-only origin main
if ($LASTEXITCODE -ne 0) { throw 'git pull failed. Resolve branch divergence manually before replacing files.' }

$confirmation = Read-Host "This will DELETE all tracked/untracked project files inside '$repo' except .git, then copy the new MVC project. Type REPLACE to continue"
if ($confirmation -cne 'REPLACE') { throw 'Cancelled. No project files were deleted.' }

# Remove old project files but preserve the .git directory and remote/history.
Get-ChildItem -LiteralPath $repo -Force |
    Where-Object { $_.Name -ne '.git' } |
    Remove-Item -Recurse -Force

# Copy the contents of the new HvacComplyWeb source folder into the repository root.
robocopy $source $repo /E /XD .vs bin obj publish .git /XF *.user *.suo
$copyCode = $LASTEXITCODE
if ($copyCode -ge 8) { throw "Robocopy failed with exit code $copyCode. Inspect the destination before retrying." }

# Verify solution is at repository root, not nested one directory down.
if (-not (Test-Path (Join-Path $repo 'HvacComply.Web.sln'))) {
    throw 'Copy verification failed: HvacComply.Web.sln is not at the repository root.'
}

Write-Host 'Reviewing changed files...' -ForegroundColor Yellow
git -C $repo add -A
if ($LASTEXITCODE -ne 0) { throw 'git add failed.' }

$staged = git -C $repo diff --cached --quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host 'No file changes detected; nothing to commit.' -ForegroundColor Yellow
} else {
    git -C $repo commit -m $commitMessage
    if ($LASTEXITCODE -ne 0) { throw 'git commit failed.' }
}

Write-Host 'Pushing replacement to existing GitHub repository...' -ForegroundColor Yellow
git -C $repo push origin main
if ($LASTEXITCODE -ne 0) { throw 'git push failed. The local commit is retained; inspect the GitHub branch and retry after resolving the reported issue.' }

Write-Host ''
Write-Host 'SUCCESS: New HVAC Comply MVC .NET 10 EXTENDED project pushed.' -ForegroundColor Green
Write-Host "Commit message: $commitMessage"
Write-Host 'Repository: https://github.com/Umar-Gulzar-2/HVACComply-Web-Project'
