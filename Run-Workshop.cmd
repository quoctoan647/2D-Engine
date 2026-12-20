@echo off
setlocal
pushd "%~dp0" || exit /b 1
echo Building Workshop...
dotnet build Workshop\Workshop.csproj
if errorlevel 1 goto failed
if /i "%~1"=="--build-only" goto done
dotnet run --no-build --project Workshop\Workshop.csproj
if errorlevel 1 goto failed
:done
popd
exit /b 0
:failed
echo Workshop failed. Read the first error above. Check the .NET SDK in global.json.
popd
if /i not "%~1"=="--build-only" pause
exit /b 1
