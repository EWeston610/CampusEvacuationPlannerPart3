#!/bin/bash
# Test runner script for running all tests

echo "Building project..."
dotnet build

if [ $? -ne 0 ]; then
    echo "Build failed!"
    exit 1
fi

echo ""
echo "========================================="
echo "Running Unit Tests"
echo "========================================="
dotnet run --project WeightedListTests.cs 2>&1

UNIT_RESULT=$?

echo ""
echo "========================================="
echo "Running Integration Tests"
echo "========================================="
dotnet run --project IntegrationTests.cs 2>&1

INT_RESULT=$?

echo ""
echo "========================================="
echo "Test Summary"
echo "========================================="

if [ $UNIT_RESULT -eq 0 ]; then
    echo "✓ Unit Tests: PASSED"
else
    echo "✗ Unit Tests: FAILED"
fi

if [ $INT_RESULT -eq 0 ]; then
    echo "✓ Integration Tests: PASSED"
else
    echo "✗ Integration Tests: FAILED"
fi

exit $(($UNIT_RESULT + $INT_RESULT))
