@echo off
REM ==========================================================
REM  FixCampus - buat satu file .exe (klik dua kali file ini)
REM  Butuh: .NET 10 SDK (sudah ada bila Visual Studio bisa build)
REM ==========================================================
cd /d "%~dp0"

echo Membuat FixCampus.exe ... (pertama kali bisa beberapa menit)
dotnet publish "FixCampus\FixCampus.vbproj" -p:PublishProfile=FixCampus-SatuExe
if errorlevel 1 (
    echo.
    echo GAGAL. Cek pesan error di atas.
    pause
    exit /b 1
)

echo.
echo SELESAI. File ada di:
echo   %~dp0FixCampus\bin\Publish\
echo Bagikan FixCampus.exe BERSAMA appsettings.json (taruh di folder yang sama).
explorer "FixCampus\bin\Publish"
pause
