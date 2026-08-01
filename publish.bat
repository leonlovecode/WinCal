@echo off
chcp 65001 >nul
:: WinCal Publish Script
:: Output: ./dist/WinCal.exe (Single file, ~2-5 MB, requires .NET 8 Desktop Runtime)

echo ========================================
echo   WinCal Publish Script
echo ========================================
echo.

:: Clean old publish output
if exist ".\dist" (
    echo [1/3] Cleaning old output...
    rmdir /s /q ".\dist"
) else (
    echo [1/3] Nothing to clean
)

:: Publish
echo.
echo [2/3] Publishing (Release, win-x64, SingleFile, Framework-dependent)...
dotnet publish WinCal.csproj ^
  -c Release ^
  -r win-x64 ^
  --self-contained false ^
  -p:PublishSingleFile=true ^
  -o ./dist

if %ERRORLEVEL% neq 0 (
    echo.
    echo [ERROR] Publish failed! Check the error messages above.
    pause
    exit /b 1
)

:: Clean debug symbols
echo.
echo [3/3] Cleaning debug symbols...
if exist ".\dist\WinCal.pdb" del ".\dist\WinCal.pdb"

:: Show result
echo.
echo ========================================
echo   Publish complete!
echo ========================================
echo.
echo Output: %cd%\dist\
echo.

:: Show file size
for %%F in (".\dist\WinCal.exe") do (
    set SIZE=%%~zF
)
echo WinCal.exe size: %SIZE% bytes
echo.
pause
