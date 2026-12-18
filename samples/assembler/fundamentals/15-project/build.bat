@echo off
rem build.bat: запускати з "x64 Native Tools Command Prompt"
rem   build.bat            зібрати rlebox.exe, tests.exe, repro.exe у build\
rem   build.bat test       зібрати й запустити тести
rem   build.bat tasks      зібрати й запустити перевірку розв'язку завдання 1
rem Модулі можна підмінити: set RLE=bugs\masm\rle-nocheck.asm  і  set BUILD=build\bug
if "%BUILD%"=="" set BUILD=build
if "%RLE%"=="" set RLE=masm\rle.asm
if "%ADLER%"=="" set ADLER=masm\adler.asm
if "%PACK%"=="" set PACK=masm\pack.asm

if not exist %BUILD% mkdir %BUILD%

ml64 /nologo /c /Zi /Fo%BUILD%\rle.obj /Fl%BUILD%\rle.lst %RLE% || exit /b 1
ml64 /nologo /c /Zi /Fo%BUILD%\adler.obj /Fl%BUILD%\adler.lst %ADLER% || exit /b 1
ml64 /nologo /c /Zi /Fo%BUILD%\pack.obj /Fl%BUILD%\pack.lst %PACK% || exit /b 1

set ASMOBJ=%BUILD%\rle.obj %BUILD%\adler.obj %BUILD%\pack.obj
set CL=/nologo /EHsc /Zi /W3 /utf-8 /Fo:%BUILD%\ /Fd:%BUILD%\

cl main.cpp %ASMOBJ% /Fe:%BUILD%\rlebox.exe || exit /b 1
cl tests.cpp reference.cpp %ASMOBJ% /Fe:%BUILD%\tests.exe || exit /b 1
cl repro.cpp %ASMOBJ% /Fe:%BUILD%\repro.exe || exit /b 1

echo Build OK: %BUILD%\rlebox.exe
if /i "%1"=="test" %BUILD%\tests.exe
if /i "%1"=="tasks" (
    ml64 /nologo /c /Zi /Fo%BUILD%\runs.obj /Fl%BUILD%\runs.lst tasks\masm\runs.asm || exit /b 1
    cl tasks\runs_test.cpp reference.cpp %BUILD%\runs.obj /Fe:%BUILD%\runs.exe || exit /b 1
    %BUILD%\runs.exe
)
