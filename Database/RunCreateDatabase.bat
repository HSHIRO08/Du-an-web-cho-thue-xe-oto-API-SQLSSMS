@echo off
echo ========================================
echo   Tao Database ChothuexeotoDB
echo ========================================
echo.

REM Run PowerShell script
powershell -ExecutionPolicy Bypass -File "%~dp0CreateDatabase.ps1"

echo.
pause
