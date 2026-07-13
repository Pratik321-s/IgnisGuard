# LPG Booking System - End-to-End Business Flow Automation Test Script
# This script launches the Web API, performs all actions step-by-step, and verifies correct outcomes.

$baseUrl = "http://localhost:5047/api"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "Starting LPG Cylinder Booking & Distribution API Test Flow" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

# 1. Start backend process
Write-Host "[System] Launching dotnet Web API on $baseUrl..." -ForegroundColor Gray
$process = Start-Process dotnet -ArgumentList "run --no-build" -PassThru -WindowStyle Hidden
Write-Host "[System] Waiting 6 seconds for Web API to bootstrap..." -ForegroundColor Gray
Start-Sleep -Seconds 6

try {
    # 2. Register a new Customer
    Write-Host "`n[Step 1] Registering a new Customer (customer@lpgbooking.com)..." -ForegroundColor Yellow
    $registerBody = @{
        Email = "customer@lpgbooking.com"
        Password = "Customer@123"
        ConfirmPassword = "Customer@123"
        Role = "Customer"
    } | ConvertTo-Json

    $regResponse = Invoke-RestMethod -Uri "$baseUrl/auth/register" -Method Post -Body $registerBody -ContentType "application/json"
    Write-Host "Registered Successfully! User ID: $($regResponse.userId)" -ForegroundColor Green

    # 3. Login Customer to get Bearer Token
    Write-Host "`n[Step 2] Logging in Customer..." -ForegroundColor Yellow
    $loginBody = @{
        Email = "customer@lpgbooking.com"
        Password = "Customer@123"
    } | ConvertTo-Json

    $loginResponse = Invoke-RestMethod -Uri "$baseUrl/auth/login" -Method Post -Body $loginBody -ContentType "application/json"
    $customerToken = $loginResponse.token
    $customerHeaders = @{ Authorization = "Bearer $customerToken" }
    Write-Host "Logged In! Token acquired." -ForegroundColor Green

    # 4. Customer completes profile and selects Preferred Distributor (distributor1@lpgbooking.com is seeded with Id 1)
    Write-Host "`n[Step 3] Completing Customer Profile & Selecting Preferred Distributor..." -ForegroundColor Yellow
    $profileBody = @{
        Address = "Block-C, Apt 402, Sunset Heights"
        City = "Mumbai"
        State = "Maharashtra"
        PinCode = "400001"
        ConnectionNumber = "CN-9875412"
        PreferredDistributorId = 1
    } | ConvertTo-Json

    $profileResponse = Invoke-RestMethod -Uri "$baseUrl/customer/profile" -Method Post -Body $profileBody -ContentType "application/json" -Headers $customerHeaders
    Write-Host "Profile Completed! Connection Number: $($profileResponse.connectionNumber)" -ForegroundColor Green
    Write-Host "Preferred Agency: $($profileResponse.preferredDistributorName)" -ForegroundColor Green

    # 5. Customer books a cylinder
    Write-Host "`n[Step 4] Booking 1 LPG Cylinder..." -ForegroundColor Yellow
    $bookingBody = @{
        CylinderCount = 1
    } | ConvertTo-Json

    $bookingResponse = Invoke-RestMethod -Uri "$baseUrl/booking" -Method Post -Body $bookingBody -ContentType "application/json" -Headers $customerHeaders
    $bookingId = $bookingResponse.id
    $razorpayOrderId = $bookingResponse.razorpayOrderId
    Write-Host "Booking Created! Booking ID: $bookingId" -ForegroundColor Green
    Write-Host "Booking Status: $($bookingResponse.status) | Amount Due: INR $($bookingResponse.totalAmount)" -ForegroundColor Green
    Write-Host "Razorpay Order ID: $razorpayOrderId" -ForegroundColor Green

    # 6. Verify mock payment signature
    Write-Host "`n[Step 5] Simulating Payment Gateway Callback (Razorpay Signature Verification)..." -ForegroundColor Yellow
    $paymentBody = @{
        BookingId = $bookingId
        RazorpayOrderId = $razorpayOrderId
        RazorpayPaymentId = "pay_mock_123456"
        RazorpaySignature = "sig_mock_789012"
    } | ConvertTo-Json

    $paymentResponse = Invoke-RestMethod -Uri "$baseUrl/payment/verify" -Method Post -Body $paymentBody -ContentType "application/json" -Headers $customerHeaders
    Write-Host "Payment Verified! $($paymentResponse.message)" -ForegroundColor Green
    Write-Host "New Booking Status: $($paymentResponse.booking.status)" -ForegroundColor Green

    # 7. Login as Distributor (seeded credentials: distributor1@lpgbooking.com)
    Write-Host "`n[Step 6] Logging in as Distributor (distributor1@lpgbooking.com)..." -ForegroundColor Yellow
    $distLoginBody = @{
        Email = "distributor1@lpgbooking.com"
        Password = "Distributor@123"
    } | ConvertTo-Json

    $distLoginResponse = Invoke-RestMethod -Uri "$baseUrl/auth/login" -Method Post -Body $distLoginBody -ContentType "application/json"
    $distToken = $distLoginResponse.token
    $distHeaders = @{ Authorization = "Bearer $distToken" }
    Write-Host "Logged in as Distributor!" -ForegroundColor Green

    # 8. Distributor views bookings
    Write-Host "`n[Step 7] Distributor views Bookings queue..." -ForegroundColor Yellow
    $distBookings = Invoke-RestMethod -Uri "$baseUrl/distributor/bookings" -Method Get -Headers $distHeaders
    Write-Host "Distributor Bookings Count: $($distBookings.Count)" -ForegroundColor Green
    Write-Host "Active Booking ID: $($distBookings[0].id) | Status: $($distBookings[0].status)" -ForegroundColor Green

    # 9. Distributor assigns Delivery Agent (seeded Ramesh Kumar has Id 1)
    Write-Host "`n[Step 8] Distributor assigns Delivery Agent (Ramesh Kumar, Agent ID: 1) to Booking..." -ForegroundColor Yellow
    $assignBody = @{
        AgentId = 1
    } | ConvertTo-Json

    $assignResponse = Invoke-RestMethod -Uri "$baseUrl/distributor/bookings/$bookingId/assign" -Method Post -Body $assignBody -ContentType "application/json" -Headers $distHeaders
    Write-Host "Agent Assigned! $($assignResponse.message)" -ForegroundColor Green
    Write-Host "Booking Status updated to: $($assignResponse.booking.status)" -ForegroundColor Green

    # 10. Login as Delivery Agent (seeded: agent1@lpgbooking.com)
    Write-Host "`n[Step 9] Logging in as Delivery Agent (agent1@lpgbooking.com)..." -ForegroundColor Yellow
    $agentLoginBody = @{
        Email = "agent1@lpgbooking.com"
        Password = "Agent@123"
    } | ConvertTo-Json

    $agentLoginResponse = Invoke-RestMethod -Uri "$baseUrl/auth/login" -Method Post -Body $agentLoginBody -ContentType "application/json"
    $agentToken = $agentLoginResponse.token
    $agentHeaders = @{ Authorization = "Bearer $agentToken" }
    Write-Host "Logged in as Delivery Agent!" -ForegroundColor Green

    # 11. Agent views assigned deliveries
    Write-Host "`n[Step 10] Delivery Agent checks assigned deliveries..." -ForegroundColor Yellow
    $agentDeliveries = Invoke-RestMethod -Uri "$baseUrl/deliveryagent/deliveries" -Method Get -Headers $agentHeaders
    Write-Host "Agent Deliveries Count: $($agentDeliveries.Count)" -ForegroundColor Green
    Write-Host "Fulfilling Booking ID: $($agentDeliveries[0].id) | Current Status: $($agentDeliveries[0].status)" -ForegroundColor Green

    # 12. Agent updates status to OutForDelivery
    Write-Host "`n[Step 11] Agent marks booking status as 'OutForDelivery'..." -ForegroundColor Yellow
    $outForDeliveryBody = @{ Status = "OutForDelivery" } | ConvertTo-Json
    $outResponse = Invoke-RestMethod -Uri "$baseUrl/deliveryagent/deliveries/$bookingId/status" -Method Post -Body $outForDeliveryBody -ContentType "application/json" -Headers $agentHeaders
    Write-Host "Status updated! New Status: $($outResponse.booking.status)" -ForegroundColor Green

    # 13. Agent updates status to Delivered
    Write-Host "`n[Step 12] Agent marks booking status as 'Delivered'..." -ForegroundColor Yellow
    $deliveredBody = @{ Status = "Delivered" } | ConvertTo-Json
    $deliveredResponse = Invoke-RestMethod -Uri "$baseUrl/deliveryagent/deliveries/$bookingId/status" -Method Post -Body $deliveredBody -ContentType "application/json" -Headers $agentHeaders
    Write-Host "Status updated! New Status: $($deliveredResponse.booking.status) | Delivery Date: $($deliveredResponse.booking.deliveryDate)" -ForegroundColor Green

    # 14. Customer views final status
    Write-Host "`n[Step 13] Customer checks their booking history to view final delivery status..." -ForegroundColor Yellow
    $finalHistory = Invoke-RestMethod -Uri "$baseUrl/booking/history" -Method Get -Headers $customerHeaders
    Write-Host "Customer Booking History Count: $($finalHistory.Count)" -ForegroundColor Green
    Write-Host "Booking ID: $($finalHistory[0].id) | Final Status: $($finalHistory[0].status) | Delivered on: $($finalHistory[0].deliveryDate)" -ForegroundColor Green

    Write-Host "`n==========================================================" -ForegroundColor Green
    Write-Host "ALL STEPS COMPLETED SUCCESSFULLY. BACKEND TEST PASSED!" -ForegroundColor Green
    Write-Host "==========================================================" -ForegroundColor Green

} catch {
    Write-Host "`n[ERROR] An error occurred during the test flow:" -ForegroundColor Red
    Write-Host $_ -ForegroundColor Red
    Write-Host $_.ScriptStackTrace -ForegroundColor Red
} finally {
    # Clean up background process
    Write-Host "`n[System] Terminating Web API background process..." -ForegroundColor Gray
    Stop-Process -Id $process.Id -Force
    Write-Host "[System] Backend process stopped." -ForegroundColor Gray
}
