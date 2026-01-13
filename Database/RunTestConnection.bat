@echo off
echo ========================================
echo   Test Ket Noi Database
echo ========================================
echo.

REM Run PowerShell test script
powershell -ExecutionPolicy Bypass -File "%~dp0TestConnection.ps1"
