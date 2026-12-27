$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/version.ps1"
function Assert-Rejected([scriptblock]$Action) {
    try { & $Action } catch { return }
    throw "Expected rejection of $Action"
}
foreach ($bad in '1.2.3-rc.1','01.0.0','1.0.0+build','1.0.0-beta.02','1.2.3-preview','1.2','1.2.3-ALPHA.1') {
    Assert-Rejected { Read-Version $bad }
}
foreach ($case in @(
    '0.1.0-alpha.1 alpha 0.1.0-alpha.2','0.1.0-alpha.2 beta 0.1.0-beta.1',
    '0.1.0-beta.1 beta 0.1.0-beta.2','0.1.0-beta.2 stable 0.1.0','0.1.0 minor 0.2.0-alpha.1 alpha',
    '1.2.3 major 2.0.0','1.2.3-beta.2 minor 1.3.0','1.2.3 patch 1.2.4',
    '1.2.3 alpha 1.2.4-alpha.1','1.2.4-alpha.1 alpha 1.2.4-alpha.2',
    '1.2.3 beta 1.2.4-beta.1','1.2.4-alpha.5 beta 1.2.4-beta.1',
    '1.2.4-beta.1 beta 1.2.4-beta.2','1.2.4-beta.2 stable 1.2.4',
    '1.2.3 minor 1.3.0-alpha.1 alpha','1.2.3 major 2.0.0-beta.1 beta'
)) {
    $from,$part,$expected,$channel = $case.Split(' ')
    if ((Step-Version $from $part $channel) -cne $expected) { throw "Failed $case" }
}
Assert-Rejected { Step-Version 1.2.3 stable }
Assert-Rejected { Step-Version '1.2.3-beta.2' alpha }
Assert-Rejected { Step-Version 1.2.3 patch rc }
Assert-Rejected { Step-Version 1.2.3 rc }
Write-Host 'Version tests passed.'
# Compile the actual state class in memory. PowerShell 7 supplies Json.NET.
$stateSource = Get-Content -Raw "$PSScriptRoot/../Infection/InfectionState.cs"
$tests = Get-Content -Raw "$PSScriptRoot/state-tests.csx"
Add-Type -CompilerOptions '/nowarn:1701' -ReferencedAssemblies 'System.Collections.dll',([Newtonsoft.Json.JsonConvert].Assembly.Location) -TypeDefinition ($stateSource + $tests)
[LabRats.StateTests]::Run()
Write-Host 'Infection state and JSON tests passed.'
if (!(Get-Command Test-Packages -ErrorAction Ignore)) { return }
$temp = New-Item -ItemType Directory -Path "obj/test-$([guid]::NewGuid())"
try {
    Copy-Item packages/mods $temp -Recurse
    Copy-Item "packages/LabRats-$version-*.zip" $temp
    Test-Packages $temp
    foreach ($runtime in 'Il2cpp','Mono') {
        $asm = [Mono.Cecil.AssemblyDefinition]::ReadAssembly("$temp/mods/LabRats_$runtime.dll")
        try {
            $il = ($asm.MainModule.GetType('LabRats.Effects').Methods | Where-Object Name -eq Register).Body.Instructions
            $rules = foreach ($op in $il) {
                if ($op.Operand -is [Mono.Cecil.MethodReference] -and $op.Operand.Name -eq 'AddRule') {
                    if ($op.Previous.OpCode.Name -ne 'ldc.i4.1') { throw 'Expected replacement rules.' }
                    ($il | Where-Object { $_.Offset -lt $op.Offset -and $_.OpCode.Name -eq 'ldsfld' } |
                        Select-Object -Last 3).Operand.Name -join '/'
                }
            }
            if (($rules -join ',') -cne 'Toxic/Zombifying/infected,Sneaky/infected/antidote') {
                throw "Unexpected compiled recipes for $runtime"
            }
            if ($runtime -eq 'Il2cpp') {
                $repair = [Mono.Cecil.TypeDefinition]::new('S1Interop.Compiler.Generated','S1InteropEventRepairInitialization',0)
                $asm.MainModule.Types.Add($repair)
                Assert-Rejected { Test-PortableModule $asm.MainModule }
            }
        } finally { $asm.Dispose() }
    }
    Write-Host 'Compiled reaction and portability tests passed.'
    # Simulate a newer build while keeping the staged DLL and ZIP identical.
    $outputs = @{ Mono = 'packages/mods/LabRats_Mono.dll'; Il2cpp = 'packages/mods/LabRats_Il2cpp.dll' }
    Test-Packages $temp -CompareBuild
    $outputs.Mono = $outputs.Il2cpp
    Assert-Rejected { Test-Packages $temp -CompareBuild }
    $mono = "$temp/mods/LabRats_Mono.dll"
    Copy-Item "$temp/mods/LabRats_Il2cpp.dll" $mono -Force
    Assert-Rejected { Test-Packages $temp }
    Set-Content $mono stale
    Assert-Rejected { Test-Packages $temp }
    Copy-Item packages/mods/LabRats_Mono.dll $mono -Force
    $file = "$temp/LabRats-$version-Mono.zip"
    Copy-Item "$temp/LabRats-$version-Il2cpp.zip" $file -Force
    Assert-Rejected { Test-Packages $temp }
    Copy-Item "packages/LabRats-$version-Mono.zip" $file -Force
    $zip = [IO.Compression.ZipFile]::Open($file,'Update')
    try { $null = $zip.CreateEntry('extra') } finally { $zip.Dispose() }
    Assert-Rejected { Test-Packages $temp }
    Remove-Item -LiteralPath $file
    Assert-Rejected { Test-Packages $temp }
} finally {
    if ($temp.Parent.FullName -eq (Resolve-Path obj).Path) { Remove-Item -LiteralPath $temp.FullName -Recurse -Force }
}
Write-Host 'Package rejection tests passed.'
