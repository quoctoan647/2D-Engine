@echo off
setlocal
pushd "%~dp0.." || exit /b 1
echo Building the solution and checking the shared Workshop workflow...
dotnet build 2D-Engine.sln
if errorlevel 1 goto failed
dotnet run --no-build --project checks\Workshop.Checks -- "%CD%"
if errorlevel 1 goto failed
echo PASS Workshop checks. Press F5 in Visual Studio to test the actual form.
popd
if /i not "%~1"=="--no-pause" pause
exit /b 0
:failed
echo FAIL Read the first error above. See Workshop\README.md.
popd
if /i not "%~1"=="--no-pause" pause
exit /b 1
