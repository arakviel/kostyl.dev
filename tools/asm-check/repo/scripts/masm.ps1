# Збирає й запускає всі MASM-приклади; помилки з errors/ мають не зібратися.
$vs = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -property installationPath
Import-Module "$vs\Common7\Tools\Microsoft.VisualStudio.DevShell.dll"
Enter-VsDevShell -VsInstallPath $vs -DevCmdArguments '-arch=x64 -host_arch=x64' -SkipAutomaticLocation | Out-Null
$root = Join-Path $PSScriptRoot '..\samples' | Resolve-Path
$out = Join-Path $env:RUNNER_TEMP 'asm'; New-Item -ItemType Directory -Force $out | Out-Null
"VS: $vs"; (cl 2>&1 | Select-Object -First 1); (ml64 2>&1 | Select-Object -First 1)
$failed = 0
foreach ($lesson in Get-ChildItem $root -Directory -Recurse | Where-Object { Test-Path "$($_.FullName)\main.cpp" }) {
  Set-Location $out; Copy-Item "$($lesson.FullName)\main.cpp" . -Force
  $files = @(Get-ChildItem "$($lesson.FullName)\masm\*.asm") + @(Get-ChildItem "$($lesson.FullName)\tasks\masm\*.asm", "$($lesson.FullName)\practice\masm\*.asm" -ErrorAction SilentlyContinue)
  foreach ($asm in $files) {
    $n = $asm.BaseName
    "=== $($lesson.Name)/$n"
    ml64 /nologo /c /Zi "/Fl$n.lst" "/Fo$n.asm.obj" $asm.FullName; if ($LASTEXITCODE) { $failed++; continue }
    # власна програма-оболонка: <ім'я>.cpp поруч із main.cpp замінює main.cpp для <ім'я>.asm
    $cpp = 'main.cpp'
    if (Test-Path "$($lesson.FullName)\$n.cpp") { Copy-Item "$($lesson.FullName)\$n.cpp" . -Force; $cpp = "$n.cpp" }
    cl /nologo /EHsc /Zi $cpp "$n.asm.obj" "/Fe:$n.exe" | Out-Null; if ($LASTEXITCODE) { $failed++; continue }
    $list = "$($lesson.FullName)\inputs.txt"
    if ($asm.Directory.Parent.Name -eq 'practice' -and (Test-Path "$($lesson.FullName)\practice\inputs.txt")) { $list = "$($lesson.FullName)\practice\inputs.txt" }
    if (Test-Path "$($lesson.FullName)\$n.inputs.txt") { $list = "$($lesson.FullName)\$n.inputs.txt" }
    foreach ($in in (Get-Content $list)) { "$in -> $($in | & ".\$n.exe")" }
    if ($asm.Directory.Parent.Name -ne 'practice' -and $asm.Directory.Parent.Name -ne 'tasks') { Get-Content "$n.lst" | Select-Object -First 24; dumpbin /nologo /disasm:bytes "$n.asm.obj" }
  }
  if (Test-Path "$($lesson.FullName)\trace-inputs.txt") {
    "=== trace"
    $cdb = "${env:ProgramFiles(x86)}\Windows Kits\10\Debuggers\x64\cdb.exe"
    ml64 /nologo /c /Zi /Focalc.obj "$($lesson.FullName)\masm\calc.asm" | Out-Null
    cl /nologo /EHsc /Zi main.cpp calc.obj /Fe:calc.exe | Out-Null
    $regs = 'r rax, rcx, rdx, r8, efl'
    foreach ($in in (Get-Content "$($lesson.FullName)\trace-inputs.txt")) {
      "INPUT $in"; Set-Content in.txt $in -Encoding ascii
      cmd /c "`"$cdb`" -c `"bp calc!calc; g; $regs; t; $regs; t; $regs; t; $regs; q`" calc.exe < in.txt" | Select-String '^rax=|^efl=|efl='
    }
  }
  if (Test-Path "$($lesson.FullName)\masm\vars.asm") {
    "=== memory"
    cmd /c "`"$cdb`" -c `"bp vars!calc; g; db vars!delta L10; dq vars!total L1; q`" vars.exe < in.txt" | Select-String '^[0-9a-f]{8}`'
    $vars = 'r rax, rdx'
    cmd /c "`"$cdb`" -c `"bp vars!calc; g; $vars; t; $vars; t; $vars; t; $vars; t; $vars; t; $vars; t; $vars; q`" vars.exe < in.txt" | Select-String '^rax=' | ForEach-Object { "VARS masm $_" }
  }
  foreach ($asm in Get-ChildItem "$($lesson.FullName)\errors\masm\*.asm") {
    "=== errors/$($asm.Name)"
    Remove-Item err.exe -ErrorAction SilentlyContinue
    ml64 /nologo /c "/Foerr.obj" $asm.FullName; if ($LASTEXITCODE) { continue }
    cl /nologo /EHsc main.cpp err.obj /Fe:err.exe
    if (Test-Path err.exe) { $r = '5 7 2' | & .\err.exe; "run -> $r (exit $('{0:X8}' -f $LASTEXITCODE))" }
  }
  if (Test-Path "$($lesson.FullName)\errors\no-extern.cpp") {
    "=== errors/no-extern.cpp"
    ml64 /nologo /c /Focalc.obj "$($lesson.FullName)\masm\calc.asm" | Out-Null
    cl /nologo /EHsc "$($lesson.FullName)\errors\no-extern.cpp" calc.obj /Fe:err.exe
  }
}
# trace.list: ім'я;вхід;кількість кроків;регістри через кому;скільки QWORD стека показати
foreach ($lesson in Get-ChildItem $root -Directory -Recurse | Where-Object { Test-Path "$($_.FullName)\trace.list" }) {
  Set-Location $out
  $cdb = "${env:ProgramFiles(x86)}\Windows Kits\10\Debuggers\x64\cdb.exe"
  foreach ($line in Get-Content "$($lesson.FullName)\trace.list" | Where-Object { $_ -and $_ -notmatch '^#' }) {
    $n, $in, $steps, $regs, $stack = $line.Split(';')
    $cpp = "$($lesson.FullName)\$n.cpp"; if (-not (Test-Path $cpp)) { $cpp = "$($lesson.FullName)\main.cpp" }
    ml64 /nologo /c /Zi "/Fo$n.asm.obj" "$($lesson.FullName)\masm\$n.asm" | Out-Null
    cl /nologo /EHsc /Zi $cpp "$n.asm.obj" "/Fe:$n.exe" | Out-Null
    Set-Content in.txt $in -Encoding ascii
    $show = "r $($regs -replace ',', ', ')"; if ([int]$stack -gt 0) { $show += "; dq /c1 rsp L$stack" }
    $cmds = "bp $n!calc; g; $show" + ("; t; $show" * [int]$steps) + "; q"
    "=== trace $($lesson.Name)/$n [$in]"
    cmd /c "`"$cdb`" -c `"$cmds`" $n.exe < in.txt" | Select-String '^[a-z0-9]+=|^[0-9a-f]{8}`[0-9a-f]{8} ' | ForEach-Object { "TRACE|masm|$n|$in|$_" }
  }
}
if ($failed) { throw "не зібралося прикладів: $failed" }
exit 0
