@echo off
REM Chay ung dung ASP.NET Core MVC - double-click file nay hoac chay: run.bat
cd /d "%~dp0"

set ASPNETCORE_ENVIRONMENT=Development
set ASPNETCORE_URLS=http://localhost:5000

echo Dang restore + build...
dotnet restore
if errorlevel 1 goto :error

dotnet build --no-restore
if errorlevel 1 goto :error

echo.
echo Dang khoi dong: http://localhost:5000
echo Nhan Ctrl+C de dung.
echo.

dotnet run --no-build --no-launch-profile
if errorlevel 1 goto :error

goto :eof

:error
echo.
echo Co loi khi chay. Kiem tra .NET SDK 8 va SQL Server.
pause
exit /b 1
