@echo off
REM QCDC VR Game Test Runner for Windows
REM This script runs all tests and generates reports

setlocal enabledelayedexpansion

set PASSED=0
set FAILED=0
set TOTAL=0

echo.
echo ==========================================
echo QCDC VR Game - Test Suite
echo ==========================================
echo.

REM Function to run a test
setlocal enabledelayedexpansion
for %%A in (
    "EncryptionService:CoreSystemTests:Encrypt_WithPlainText_ReturnsEncryptedData"
    "DataManager:CoreSystemTests:SetCurrentUser_WithValidData_SavesAndRetrieves"
    "QCDCModelController:CoreSystemTests:HighlightPart_WithValidPartName_HighlightsCorrectPart"
    "Logger:CoreSystemTests:Log_WithMessage_DoesNotThrow"
    "VR Integration:IntegrationTests:VRInteraction_OnInitialize_SystemReady"
    "AR Integration:IntegrationTests:ARInteraction_OnInitialize_SystemReady"
    "Authentication:IntegrationTests:AuthManager_InitializesSuccessfully"
    "API Encryption:IntegrationTests:Encryption_DecryptionRoundTrip_Success"
) do (
    for /f "tokens=1,2,3 delims=:" %%i in ("%%A") do (
        set TEST_NAME=%%i
        set TEST_CLASS=%%j
        set TEST_METHOD=%%k
        
        set /a TOTAL=!TOTAL!+1
        echo Running: !TEST_NAME! ... 
        
        REM Run test with Unity
        unity -projectPath "." ^
              -runTests ^
              -testClass !TEST_CLASS! ^
              -testMethod !TEST_METHOD! ^
              -batchmode ^
              -quit > nul 2>&1
        
        if !ERRORLEVEL! equ 0 (
            echo  [PASSED]
            set /a PASSED=!PASSED!+1
        ) else (
            echo  [FAILED]
            set /a FAILED=!FAILED!+1
        )
    )
)

echo.
echo ==========================================
echo Test Summary
echo ==========================================
echo Total Tests: %TOTAL%
echo Passed: %PASSED%
echo Failed: %FAILED%

set /a SUCCESS_RATE=%PASSED%*100/%TOTAL%
echo Success Rate: %SUCCESS_RATE%%%
echo.

if %FAILED% equ 0 (
    echo All tests passed!
    exit /b 0
) else (
    echo Some tests failed!
    exit /b 1
)

endlocal
