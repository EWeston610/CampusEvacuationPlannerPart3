@echo off
REM Test runner script for Windows

echo Building project...
dotnet build

if %errorlevel% neq 0 (
    echo Build failed!
    exit /b 1
)

echo.
echo =========================================
echo Running Unit Tests
echo =========================================

REM Compile and run unit tests
csc /target:exe /out:UnitTests.exe WeightedListTests.cs WeightedList.cs 2>&1
if %errorlevel% neq 0 (
    echo Failed to compile unit tests
    exit /b 1
)

UnitTests.exe
set UNIT_RESULT=%errorlevel%

echo.
echo =========================================
echo Running Integration Tests
echo =========================================

REM Compile and run integration tests
csc /target:exe /out:IntTests.exe IntegrationTests.cs WeightedList.cs BuildingData.cs 2>&1
if %errorlevel% neq 0 (
    echo Failed to compile integration tests
    exit /b 1
)

IntTests.exe
set INT_RESULT=%errorlevel%

echo.
echo =========================================
echo Test Summary
echo =========================================

if %UNIT_RESULT% equ 0 (
    echo ^✓ Unit Tests: PASSED
) else (
    echo ^✗ Unit Tests: FAILED
)

if %INT_RESULT% equ 0 (
    echo ^✓ Integration Tests: PASSED
) else (
    echo ^✗ Integration Tests: FAILED
)

REM Cleanup temporary executables
del /q UnitTests.exe 2>nul
del /q IntTests.exe 2>nul

exit /b %UNIT_RESULT%
