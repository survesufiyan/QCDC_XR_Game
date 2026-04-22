#!/bin/bash
# QCDC VR Game Test Runner
# This script runs all tests and generates reports

# Color codes for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Test Results
PASSED=0
FAILED=0
TOTAL=0

echo "=========================================="
echo "QCDC VR Game - Test Suite"
echo "=========================================="
echo ""

# Function to run a test
run_test() {
    local test_name=$1
    local test_command=$2
    
    echo -n "Running: $test_name ... "
    TOTAL=$((TOTAL + 1))
    
    if eval "$test_command" > /dev/null 2>&1; then
        echo -e "${GREEN}PASSED${NC}"
        PASSED=$((PASSED + 1))
    else
        echo -e "${RED}FAILED${NC}"
        FAILED=$((FAILED + 1))
    fi
}

# Unit Tests
echo -e "${YELLOW}=== Unit Tests ===${NC}"
run_test "EncryptionService" "unity -projectPath . -executeMethod EncryptionServiceTests.Encrypt_WithPlainText_ReturnsEncryptedData -batchmode -quit"
run_test "DataManager" "unity -projectPath . -executeMethod DataManagerTests.SetCurrentUser_WithValidData_SavesAndRetrieves -batchmode -quit"
run_test "QCDCModelController" "unity -projectPath . -executeMethod QCDCModelControllerTests.HighlightPart_WithValidPartName_HighlightsCorrectPart -batchmode -quit"
run_test "Logger" "unity -projectPath . -executeMethod LoggerTests.Log_WithMessage_DoesNotThrow -batchmode -quit"

echo ""
echo -e "${YELLOW}=== Integration Tests ===${NC}"
run_test "VR Integration" "unity -projectPath . -executeMethod VRIntegrationTests.VRInteraction_OnInitialize_SystemReady -batchmode -quit"
run_test "AR Integration" "unity -projectPath . -executeMethod ARIntegrationTests.ARInteraction_OnInitialize_SystemReady -batchmode -quit"
run_test "Authentication" "unity -projectPath . -executeMethod AuthenticationIntegrationTests.AuthManager_InitializesSuccessfully -batchmode -quit"
run_test "API Encryption" "unity -projectPath . -executeMethod APIEncryptionTests.Encryption_DecryptionRoundTrip_Success -batchmode -quit"

echo ""
echo -e "${YELLOW}=== Build Tests ===${NC}"
run_test "Android Build" "gradle build"
run_test "APK Generation" "ls builds/*.apk"

echo ""
echo "=========================================="
echo -e "${YELLOW}Test Summary${NC}"
echo "=========================================="
echo "Total Tests: $TOTAL"
echo -e "Passed: ${GREEN}$PASSED${NC}"
echo -e "Failed: ${RED}$FAILED${NC}"
echo "Success Rate: $((PASSED * 100 / TOTAL))%"
echo ""

if [ $FAILED -eq 0 ]; then
    echo -e "${GREEN}All tests passed!${NC}"
    exit 0
else
    echo -e "${RED}Some tests failed!${NC}"
    exit 1
fi
