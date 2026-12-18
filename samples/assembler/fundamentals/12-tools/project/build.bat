@echo off
rem build.bat: запускати з "x64 Native Tools Command Prompt"
if not exist build mkdir build

for %%f in (masm\*.asm) do (
    ml64 /nologo /c /Zi /Fobuild\%%~nf.obj /Flbuild\%%~nf.lst %%f || exit /b 1
)

cl /nologo /EHsc /Zi /Fo:build\ /Fd:build\ app.cpp build\*.obj /Fe:build\app.exe /link /MAP:build\app.map || exit /b 1

echo Build OK: build\app.exe
