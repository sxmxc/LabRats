#requires -Version 7
param(
    [Parameter(Mandatory)][string]$Tag,
    [Parameter(Mandatory)][string]$Commit,
    [Parameter(Mandatory)][string]$Repository
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/version.ps1"
. "$PSScriptRoot/changelog.ps1"

$version = (Get-Content -Raw -LiteralPath "$PSScriptRoot/../VERSION").TrimEnd()
$parsed = Read-Version $version
if ($Tag -cne "v$version") { throw "Tag $Tag does not match VERSION ($version)." }
$notes = Get-ReleaseNotes $version
$assets = foreach ($runtime in 'Il2cpp','Mono') {
    (Get-Item -LiteralPath "$PSScriptRoot/../packages/LabRats-$version-$runtime.zip").FullName
}

# The tag could have moved while CI ran. Resolve annotated tags to the commit.
$remoteCommit = gh api "repos/$Repository/commits/refs%2Ftags%2F$Tag" --jq .sha
if ($LASTEXITCODE -or $remoteCommit -cne $Commit) { throw "Cannot confirm $Tag still points to $Commit." }

$file = New-TemporaryFile
try {
    Set-Content -LiteralPath $file.FullName -Value $notes -Encoding utf8
    $flags = @()
    if ($parsed.Channel) { $flags = @('--prerelease', '--latest=false') }
    gh release create $Tag --repo $Repository --verify-tag --title "Lab Rats $version" --notes-file $file.FullName @flags @assets
    if ($LASTEXITCODE) { throw "Could not publish $Tag. Check GitHub Releases for an existing release or partial draft." }
} finally {
    Remove-Item -LiteralPath $file.FullName
}
