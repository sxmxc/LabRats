# Use the compiler's Roslyn parser without resolving game types.
Add-Type -Path "$toolDir/Microsoft.CodeAnalysis.dll"
Add-Type -Path "$toolDir/Microsoft.CodeAnalysis.CSharp.dll"
$files = Get-ChildItem -File -Recurse -Include *.cs,*.ps1 |
    Where-Object FullName -NotMatch '[\\/](bin|obj|\.agents|\.git|References|lib)[\\/]' |
    Select-Object -ExpandProperty FullName
foreach ($file in $files) {
    if ($file.EndsWith('.cs')) {
        $source = Get-Content -Raw -LiteralPath $file
        $tree = [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($source)
        $issues = $tree.GetDiagnostics() | Where-Object Severity -eq Error
    } else {
        $issues = $null
        $null = [System.Management.Automation.Language.Parser]::ParseFile(
            (Resolve-Path -LiteralPath $file).Path, [ref]$null, [ref]$issues)
    }
    if ($issues) { throw "Syntax error in $file`n$($issues -join [Environment]::NewLine)" }
}
Write-Host "Parsed $($files.Count) C# and PowerShell files."
