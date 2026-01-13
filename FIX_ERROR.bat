@echo off
echo ========================================
echo   FIX LOI ENTITY FRAMEWORK
echo ========================================
echo.
echo Loi: The store type 'decimal(18,2)' could not be found
echo.
echo NGUYEN NHAN: Database chua duoc tao!
echo.
echo ========================================
echo   GIAI PHAP
echo ========================================
echo.
echo Dang tao database...
echo.

cd Database
call RunCreateDatabase.bat

echo.
echo ========================================
echo.
echo Neu thanh cong, hay RESTART Visual Studio
echo va chay lai ung dung (F5)
echo.
pause
