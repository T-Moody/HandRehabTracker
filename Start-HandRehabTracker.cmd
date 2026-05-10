@echo off
setlocal

set "APP_ROOT=%~dp0"
set "PUBLISH_DIR=%APP_ROOT%src\HandRehabTracker.Client\bin\Release\net10.0\publish\wwwroot"

if not exist "%PUBLISH_DIR%\index.html" (
    echo Publishing app (first run only)...
    dotnet publish "%APP_ROOT%src\HandRehabTracker.Client\HandRehabTracker.Client.csproj" -c Release
    if errorlevel 1 goto :error
)

dotnet tool install -g dotnet-serve
if errorlevel 1 (
    dotnet tool update -g dotnet-serve
)

pushd "%PUBLISH_DIR%"
start "" "msedge" "http://localhost:8080"

dotnet serve -p 8080
popd

goto :eof

:error
color 0C
echo Failed to start Hand Rehab Tracker.
pause
exit /b 1
