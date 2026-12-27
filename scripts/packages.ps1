$pin = (Get-Content -Raw .config/dotnet-tools.json | ConvertFrom-Json).tools.s1interop.version
$cache = (Get-Content -Raw obj/project.assets.json | ConvertFrom-Json -AsHashtable).packageFolders.Keys | Select-Object -First 1
$toolDir = "$cache/s1interop/$pin/tools/net8.0/any"
Add-Type -Path "$toolDir/Mono.Cecil.dll"
$outputs = @{
    Mono = 'bin/DualRuntime/Mono/netstandard2.1/LabRats_Mono.dll'
    Il2cpp = 'bin/DualRuntime/Il2Cpp/net6.0/LabRats_Il2cpp.dll'
}

function Test-PortableModule($module) {
    $calls = $module.GetType('<Module>').Methods.Body.Instructions.Operand.FullName
    $types = @($module.Types.FullName) + @($module.GetTypeReferences().FullName)
    if ($types -match 'S1InteropEventRepair' -or $calls -match 'EventRepair') {
        throw 'Machine-specific S1Interop event repairs detected. See S1Interop issue #5.'
    }
    # Inspect IL string literals only. The compiler also emits legitimate AuthoringSha256 metadata.
    $identities = $module.GetTypes().Methods.Body.Instructions | Where-Object {
        $_.OpCode.Name -eq 'ldstr' -and $_.Operand -match '^(?:[0-9a-f]{64}|[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12})$'
    }
    if ($identities) { throw 'Unexpected embedded hash or module identity. Review generated IL.' }
    $validation = $module.GetType('S1Interop.Compiler.Generated.S1InteropRuntimeCheck').Methods.Body.Instructions.Operand.FullName
    if (!($calls -match 'S1InteropRuntimeCheck::Initialize') -or !($validation -match 'S1InteropRuntimeContract::Validate')) {
        throw 'Missing S1Interop module validation.'
    }
}

function Test-Assembly($runtime, $file) {
    $asm = [Mono.Cecil.AssemblyDefinition]::ReadAssembly((Resolve-Path -LiteralPath $file).Path)
    try {
        $numeric = $version.Split('-')[0] + '.0'
        $attributes = @{}
        foreach ($a in $asm.CustomAttributes) { $attributes[$a.AttributeType.Name] = $a }
        $info = $attributes.MelonInfoAttribute.ConstructorArguments
        if ($asm.Name.Name -cne "LabRats_$runtime" -or $asm.Name.Version.ToString() -ne $numeric -or
            $attributes.AssemblyFileVersionAttribute.ConstructorArguments[0].Value -ne $numeric -or
            $attributes.AssemblyInformationalVersionAttribute.ConstructorArguments[0].Value -cne $version -or
            $info[0].Value.FullName -cne 'LabRats.Core' -or $info[1].Value -cne 'Lab Rats' -or
            $info[2].Value -cne $version -or $info[3].Value -cne 'sxmxc' -or
            $attributes.MelonGameAttribute.ConstructorArguments[1].Value -cne 'Schedule I') { throw "Wrong metadata in $file" }
        $refs = $asm.MainModule.AssemblyReferences
        foreach ($name in 'Assembly-CSharp','0Harmony','MelonLoader','UnityEngine.CoreModule','S1API') {
            if ($name -cnotin $refs.Name) { throw "Missing $name in $file" }
        }
        $native = $runtime -eq 'Il2cpp'
        if ($native) { Test-PortableModule $asm.MainModule }
        $mixed = $asm.MainModule.GetType('LabRats.Patches').Methods | Where-Object Name -eq Mixed
        if ($mixed.Parameters[0].ParameterType.FullName -cne 'System.Object&') {
            throw "Incompatible Harmony mix result parameter in $file"
        }
        # MelonLoader 0.7.5 serializes CompatibleDomains as an Int32 after the attribute prolog.
        $domain = [BitConverter]::ToInt32($attributes.MelonPlatformDomainAttribute.GetBlob(), 2)
        if ($domain -ne (1 + [int]$native) -or
            $attributes.MelonGameAttribute.ConstructorArguments[0].Value -cne 'TVGS' -or
            ($refs | Where-Object Name -eq S1API).Version.ToString() -ne '3.3.0.0' -or
            ('S1Interop.Runtime' -in $refs.Name) -ne $native -or ('netstandard' -in $refs.Name) -eq $native -or
            ('Il2CppScheduleOne.NPCs.NPC' -in $asm.MainModule.GetTypeReferences().FullName) -ne $native) {
            throw "Wrong runtime references in $file"
        }
    } finally { $asm.Dispose() }
}

function Test-Packages($root, [switch]$CompareBuild) {
    foreach ($runtime in $outputs.Keys) {
        $entry = "mods/LabRats_$runtime.dll"
        $file = Join-Path $root $entry
        Test-Assembly $runtime $file
        $hash = (Get-FileHash -LiteralPath $file).Hash
        if ($CompareBuild -and (Get-FileHash -LiteralPath $outputs[$runtime]).Hash -ne $hash) {
            throw "Stale $entry. Run just package after rebuilding the mod."
        }
        $zip = [IO.Compression.ZipFile]::OpenRead("$root/LabRats-$version-$runtime.zip")
        try {
            if ($zip.Entries.Count -ne 1 -or $zip.Entries[0].FullName -cne $entry) { throw "Expected only $entry" }
            $stream = $zip.Entries[0].Open()
            try {
                if ((Get-FileHash -InputStream $stream).Hash -ne $hash) { throw "Wrong ZIP contents for $entry" }
            } finally { $stream.Dispose() }
        } finally { $zip.Dispose() }
        if ($root -eq "packages") { Write-Host "Verified $root/$entry and $root/LabRats-$version-$runtime.zip" }
    }
}

function New-Packages {
    $stage = New-Item -ItemType Directory -Path "obj/pack-$([guid]::NewGuid())"
    try {
        $null = New-Item -ItemType Directory "$stage/mods"
        foreach ($runtime in $outputs.Keys) {
            Test-Assembly $runtime $outputs[$runtime]
            $entry = "mods/LabRats_$runtime.dll"
            Copy-Item -LiteralPath $outputs[$runtime] -Destination "$stage/$entry"
            $zip = [IO.Compression.ZipFile]::Open("$stage/LabRats-$version-$runtime.zip",'Create')
            try { $null = [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,"$stage/$entry",$entry) }
            finally { $zip.Dispose() }
        }
        Test-Packages $stage -CompareBuild
        $null = New-Item -ItemType Directory packages/mods -Force
        Copy-Item "$stage/mods/*.dll" packages/mods -Force
        Copy-Item "$stage/*.zip" packages -Force
        Test-Packages packages -CompareBuild
    } finally {
        if ($stage.Parent.FullName -eq (Resolve-Path obj).Path) { Remove-Item -LiteralPath $stage.FullName -Recurse -Force }
    }
}
