@echo off
chcp 65001 >nul
setlocal
title Publicar Speaks Devs no GitHub

cd /d "%~dp0.."

for /f "delims=" %%I in ('where git 2^>nul') do set "GIT_EXE=%%I"
if "%GIT_EXE%"=="" (
    for /d %%D in ("%LOCALAPPDATA%\Microsoft\WinGet\Packages\Git.MinGit_*") do (
        if exist "%%D\cmd\git.exe" set "GIT_EXE=%%D\cmd\git.exe"
    )
)
for /f "delims=" %%I in ('where gh 2^>nul') do set "GH_EXE=%%I"
if "%GH_EXE%"=="" (
    if exist "C:\Program Files\GitHub CLI\gh.exe" set "GH_EXE=C:\Program Files\GitHub CLI\gh.exe"
)

if "%GIT_EXE%"=="" (
    echo [ERRO] Git nao encontrado.
    pause
    exit /b 1
)

if not "%GH_EXE%"=="" (
    "%GH_EXE%" auth status >nul 2>&1
    if errorlevel 1 (
        echo [Speaks Devs] Faca login na sua conta GitHub no navegador...
        "%GH_EXE%" auth login --web --git-protocol https
        "%GH_EXE%" auth setup-git
    )
)

set "MSG=%~1"
if "%MSG%"=="" set "MSG=Atualizacao Speaks Devs Build"

"%GIT_EXE%" add -A
"%GIT_EXE%" diff --cached --quiet
if errorlevel 1 (
    "%GIT_EXE%" commit -m "%MSG%"
)

echo [Speaks Devs] Enviando para origin/main...
"%GIT_EXE%" push -u origin main
if errorlevel 1 (
    echo [ERRO] Falha no push. Verifique o login com: gh auth login
    pause
    exit /b 1
)

echo [OK] Repositorio Speaks-Devs-GTA-VI atualizado com sucesso!
pause
exit /b 0
