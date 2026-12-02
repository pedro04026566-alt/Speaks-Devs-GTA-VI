@echo off
chcp 65001 >nul
setlocal
title Speaks Devs - GTA VI PC (Build v19)

set "ROOT=%~dp0"
set "ENGINE=%ROOT%engine\victory.exe"
set "LAUNCHER=%ROOT%SpeaksDevs.exe"
set "GAME=%ROOT%game_scarlett_master.exe"

if not exist "%GAME%" (
    if exist "%ROOT%..\game_scarlett_master.exe" (
        set "GAME=%ROOT%..\game_scarlett_master.exe"
    )
)

echo ======================================================================
echo   SPEAKS DEVS - GTA VI PC (Build v19 / Motor 100%% PT-BR)
echo ======================================================================

if /i "%~1"=="--check" (
    if exist "%ENGINE%" (echo [OK] Engine v19 : %ENGINE%) else (echo [ERRO] Engine nao encontrada: %ENGINE% & exit /b 1)
    if exist "%LAUNCHER%" (echo [OK] Launcher   : %LAUNCHER%) else (echo [ERRO] Launcher nao encontrado: %LAUNCHER% & exit /b 1)
    if exist "%ROOT%engine\victory-write-sites.txt" (echo [OK] Patches    : %ROOT%engine\victory-write-sites.txt) else (echo [AVISO] engine\victory-write-sites.txt nao encontrado)
    if exist "%ROOT%engine\speaks-opt-shaders.txt" (echo [OK] Shaders    : %ROOT%engine\speaks-opt-shaders.txt) else (echo [AVISO] engine\speaks-opt-shaders.txt nao encontrado)
    if exist "%GAME%" (echo [OK] Jogo       : %GAME%) else (echo [AVISO] Coloque esta pasta dentro da pasta do jogo contendo game_scarlett_master.exe)
    echo Verificacao concluida. Nenhum jogo foi iniciado.
    exit /b 0
)

if not exist "%LAUNCHER%" (
    echo [ERRO] SpeaksDevs.exe nao encontrado em: %ROOT%
    pause
    exit /b 1
)

if not exist "%ENGINE%" (
    echo [ERRO] engine\victory.exe nao encontrado em: %ROOT%engine\
    pause
    exit /b 1
)

start "" "%LAUNCHER%"
exit /b 0
