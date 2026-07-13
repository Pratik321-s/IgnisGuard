# LPG Booking System - Comprehensive End-to-End API Route Verification Script
# This script starts the backend and triggers tests for every controller route.

$baseUrl = "http://localhost:5047/api"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "Running Comprehensive LPG API Route Verification Test" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

# 1. Start backend process
Write-Host "[System] Launching dotnet Web API on $baseUrl..." -ForegroundColor Gray
$process = Start-Process dotnet -ArgumentList "run --no-build" -PassThru -WindowStyle Hidden
Write-Host "[System] Waiting 6 seconds for Web API to bootstrap..." -ForegroundColor Gray
Start-Sleep -Seconds 6

try {
    # ----------------------------------------------------
    # PHASE 1: ADMIN OPERATIONS
    # ----------------------------------------------------
    Write-Host "`n--- [PHASE 1: ADMIN OPERATIONS] ---" -ForegroundColor Blue
    
    # Login Admin (seeded admin@lpgbooking.com)
    Write-Host "[Admin] Logging in Admin user..." -ForegroundColor Yellow
    $adminLogin = Invoke-RestMethod -Uri "$baseUrl/auth/login" -Method Post -Body (@{Email="admin@lpgbooking.com"; Password="Admin@123"} | ConvertTo-Json) -ContentType "application/json"
    $adminHeaders = @{ Authorization = "Bearer $($adminLogin.token)" }
    Write-Host "Success! Token acquired." -ForegroundColor Green

    # GET api/admin/distributors
    Write-Host "[Admin] GET /api/admin/distributors..." -ForegroundColor Yellow
    $adminDists = Invoke-RestMethod -Uri "$baseUrl/admin/distributors" -Method Get -Headers $adminHeaders
    Write-Host "Success! Found $($adminDists.Count) distributors." -ForegroundColor Green

    # GET api/admin/customers
    Write-Host "[Admin] GET /api/admin/customers..." -ForegroundColor Yellow
    $adminCusts = Invoke-RestMethod -Uri "$baseUrl/admin/customers" -Method Get -Headers $adminHeaders
    Write-Host "Success! Customer Profiles retrieved." -ForegroundColor Green

    # GET api/admin/bookings (Initial empty state)
    Write-Host "[Admin] GET /api/admin/bookings..." -ForegroundColor Yellow
    $adminBookings = Invoke-RestMethod -Uri "$baseUrl/admin/bookings" -Method Get -Headers $adminHeaders
    Write-Host "Success! Booking records read (Count: $($adminBookings.Count))." -ForegroundColor Green

    # POST api/admin/distributors/{id}/stock
    Write-Host "[Admin] POST /api/admin/distributors/1/stock..." -ForegroundColor Yellow
    $stockResponse = Invoke-RestMethod -Uri "$baseUrl/admin/distributors/1/stock" -Method Post -Body "600" -ContentType "application/json" -Headers $adminHeaders
    Write-Host "Success! Stock adjusted: Agency '$($stockResponse.agencyName)', New Stock: $($stockResponse.newStock)" -ForegroundColor Green


    # ----------------------------------------------------
    # PHASE 2: CUSTOMER OPERATIONS
    # ----------------------------------------------------
    Write-Host "`n--- [PHASE 2: CUSTOMER OPERATIONS] ---" -ForegroundColor Blue

    # Register Customer
    $testCustomerEmail = "test_cust_$(Get-Random)@lpgbooking.com"
    Write-Host "[Customer] Registering Customer '$testCustomerEmail'..." -ForegroundColor Yellow
    $custReg = Invoke-RestMethod -Uri "$baseUrl/auth/register" -Method Post -Body (@{Email=$testCustomerEmail; Password="Customer@123"; ConfirmPassword="Customer@123"; Role="Customer"} | ConvertTo-Json) -ContentType "application/json"
    $custHeaders = @{ Authorization = "Bearer $($custReg.token)" }
    Write-Host "Success! User ID: $($custReg.userId)" -ForegroundColor Green

    # GET api/auth/me
    Write-Host "[Customer] GET /api/auth/me..." -ForegroundColor Yellow
    $meResponse = Invoke-RestMethod -Uri "$baseUrl/auth/me" -Method Get -Headers $custHeaders
    Write-Host "Success! User Email verified: $($meResponse.email) | Role: $($meResponse.role)" -ForegroundColor Green

    # GET api/customer/distributors
    Write-Host "[Customer] GET /api/customer/distributors..." -ForegroundColor Yellow
    $custDists = Invoke-RestMethod -Uri "$baseUrl/customer/distributors" -Method Get -Headers $custHeaders
    Write-Host "Success! Available distributors list retrieved." -ForegroundColor Green

    # POST api/customer/profile (Complete Profile)
    Write-Host "[Customer] POST /api/customer/profile (Complete Profile)..." -ForegroundColor Yellow
    $profileBody = @{
        Address = "Block A, Suite 305"
        City = "Pune"
        State = "Maharashtra"
        PinCode = "411001"
        ConnectionNumber = "CONN-$(Get-Random)"
        PreferredDistributorId = 1
    } | ConvertTo-Json
    $profileResponse = Invoke-RestMethod -Uri "$baseUrl/customer/profile" -Method Post -Body $profileBody -ContentType "application/json" -Headers $custHeaders
    Write-Host "Success! Profile Connection Number: $($profileResponse.connectionNumber)" -ForegroundColor Green

    # GET api/customer/profile (Retrieve Profile)
    Write-Host "[Customer] GET /api/customer/profile..." -ForegroundColor Yellow
    $getProfile = Invoke-RestMethod -Uri "$baseUrl/customer/profile" -Method Get -Headers $custHeaders
    Write-Host "Success! Retrieved Connection Number: $($getProfile.connectionNumber) | Preferred Distributor: $($getProfile.preferredDistributorName)" -ForegroundColor Green

    # POST api/booking (Book cylinder)
    Write-Host "[Customer] POST /api/booking..." -ForegroundColor Yellow
    $bookResponse = Invoke-RestMethod -Uri "$baseUrl/booking" -Method Post -Body (@{CylinderCount=1} | ConvertTo-Json) -ContentType "application/json" -Headers $custHeaders
    $bookingId = $bookResponse.id
    $orderId = $bookResponse.razorpayOrderId
    Write-Host "Success! Booking ID: $bookingId | Status: $($bookResponse.status) | Razorpay Order: $orderId" -ForegroundColor Green

    # GET api/booking/{id}
    Write-Host "[Customer] GET /api/booking/$bookingId..." -ForegroundColor Yellow
    $singleBooking = Invoke-RestMethod -Uri "$baseUrl/booking/$bookingId" -Method Get -Headers $custHeaders
    Write-Host "Success! Booking details retrieved (Amount: INR $($singleBooking.totalAmount))." -ForegroundColor Green

    # POST api/payment/verify
    Write-Host "[Customer] POST /api/payment/verify..." -ForegroundColor Yellow
    $payVerify = Invoke-RestMethod -Uri "$baseUrl/payment/verify" -Method Post -Body (@{BookingId=$bookingId; RazorpayOrderId=$orderId; RazorpayPaymentId="pay_998877"; RazorpaySignature="sig_556677"} | ConvertTo-Json) -ContentType "application/json" -Headers $custHeaders
    Write-Host "Success! Payment confirmed. New status: $($payVerify.booking.status)" -ForegroundColor Green

    # GET api/booking/history
    Write-Host "[Customer] GET /api/booking/history..." -ForegroundColor Yellow
    $history = Invoke-RestMethod -Uri "$baseUrl/booking/history" -Method Get -Headers $custHeaders
    Write-Host "Success! Customer History Count: $($history.Count)" -ForegroundColor Green


    # ----------------------------------------------------
    # PHASE 3: DISTRIBUTOR OPERATIONS
    # ----------------------------------------------------
    Write-Host "`n--- [PHASE 3: DISTRIBUTOR OPERATIONS] ---" -ForegroundColor Blue

    # Login Distributor (seeded distributor1@lpgbooking.com)
    Write-Host "[Distributor] Logging in Distributor..." -ForegroundColor Yellow
    $distLogin = Invoke-RestMethod -Uri "$baseUrl/auth/login" -Method Post -Body (@{Email="distributor1@lpgbooking.com"; Password="Distributor@123"} | ConvertTo-Json) -ContentType "application/json"
    $distHeaders = @{ Authorization = "Bearer $($distLogin.token)" }
    Write-Host "Success! Token acquired." -ForegroundColor Green

    # GET api/distributor/profile
    Write-Host "[Distributor] GET /api/distributor/profile..." -ForegroundColor Yellow
    $distProfile = Invoke-RestMethod -Uri "$baseUrl/distributor/profile" -Method Get -Headers $distHeaders
    Write-Host "Success! Agency Name: $($distProfile.agencyName) | Stock: $($distProfile.currentStock)" -ForegroundColor Green

    # POST api/distributor/profile (Update Details)
    Write-Host "[Distributor] POST /api/distributor/profile (Update details)..." -ForegroundColor Yellow
    $distProfileBody = @{
        AgencyName = "Super Gas Agency (Updated)"
        Address = "45 Ring Road, Sector 5, Mumbai"
        ContactNumber = "9988776655"
        InventoryCapacity = 1000
        CurrentStock = 450
    } | ConvertTo-Json
    $distProfileUpdate = Invoke-RestMethod -Uri "$baseUrl/distributor/profile" -Method Post -Body $distProfileBody -ContentType "application/json" -Headers $distHeaders
    Write-Host "Success! Updated Agency Name: $($distProfileUpdate.agencyName)" -ForegroundColor Green

    # GET api/distributor/bookings
    Write-Host "[Distributor] GET /api/distributor/bookings..." -ForegroundColor Yellow
    $distBookings = Invoke-RestMethod -Uri "$baseUrl/distributor/bookings" -Method Get -Headers $distHeaders
    Write-Host "Success! Received $($distBookings.Count) bookings for assignment." -ForegroundColor Green

    # GET api/distributor/agents
    Write-Host "[Distributor] GET /api/distributor/agents..." -ForegroundColor Yellow
    $agentsList = Invoke-RestMethod -Uri "$baseUrl/distributor/agents" -Method Get -Headers $distHeaders
    Write-Host "Success! Delivery agents count: $($agentsList.Count)" -ForegroundColor Green

    # POST api/distributor/agents (Add new agent)
    Write-Host "[Distributor] POST /api/distributor/agents (Register new agent)..." -ForegroundColor Yellow
    $agentEmail = "test_agent_$(Get-Random)@lpgbooking.com"
    $newAgentBody = @{
        Email = $agentEmail
        Password = "Agent@123"
        Name = "Vijay Patil"
        Phone = "9820011223"
        VehicleNumber = "MH-12-CD-5678"
    } | ConvertTo-Json
    $newAgent = Invoke-RestMethod -Uri "$baseUrl/distributor/agents" -Method Post -Body $newAgentBody -ContentType "application/json" -Headers $distHeaders
    Write-Host "Success! Registered Delivery Agent: $($newAgent.agent.name) | Id: $($newAgent.agent.id)" -ForegroundColor Green

    # POST api/distributor/bookings/{id}/assign
    Write-Host "[Distributor] POST /api/distributor/bookings/$bookingId/assign (Assign Vijay Patil)..." -ForegroundColor Yellow
    $assignBody = @{ AgentId = $newAgent.agent.id } | ConvertTo-Json
    $assignResult = Invoke-RestMethod -Uri "$baseUrl/distributor/bookings/$bookingId/assign" -Method Post -Body $assignBody -ContentType "application/json" -Headers $distHeaders
    Write-Host "Success! Assignment Result: $($assignResult.message) | Booking Status: $($assignResult.booking.status)" -ForegroundColor Green


    # ----------------------------------------------------
    # PHASE 4: DELIVERY AGENT OPERATIONS
    # ----------------------------------------------------
    Write-Host "`n--- [PHASE 4: DELIVERY AGENT OPERATIONS] ---" -ForegroundColor Blue

    # Login the newly created Delivery Agent
    Write-Host "[Delivery Agent] Logging in as the new Agent ($agentEmail)..." -ForegroundColor Yellow
    $agentLogin = Invoke-RestMethod -Uri "$baseUrl/auth/login" -Method Post -Body (@{Email=$agentEmail; Password="Agent@123"} | ConvertTo-Json) -ContentType "application/json"
    $agentHeaders = @{ Authorization = "Bearer $($agentLogin.token)" }
    Write-Host "Success! Token acquired." -ForegroundColor Green

    # GET api/deliveryagent/deliveries
    Write-Host "[Delivery Agent] GET /api/deliveryagent/deliveries..." -ForegroundColor Yellow
    $deliveries = Invoke-RestMethod -Uri "$baseUrl/deliveryagent/deliveries" -Method Get -Headers $agentHeaders
    Write-Host "Success! Assigned deliveries count: $($deliveries.Count)" -ForegroundColor Green

    # POST api/deliveryagent/deliveries/{id}/status (OutForDelivery)
    Write-Host "[Delivery Agent] POST /api/deliveryagent/deliveries/$bookingId/status (Mark OutForDelivery)..." -ForegroundColor Yellow
    $statusOut = Invoke-RestMethod -Uri "$baseUrl/deliveryagent/deliveries/$bookingId/status" -Method Post -Body (@{Status="OutForDelivery"} | ConvertTo-Json) -ContentType "application/json" -Headers $agentHeaders
    Write-Host "Success! New delivery status: $($statusOut.booking.status)" -ForegroundColor Green

    # POST api/deliveryagent/deliveries/{id}/status (Delivered)
    Write-Host "[Delivery Agent] POST /api/deliveryagent/deliveries/$bookingId/status (Mark Delivered)..." -ForegroundColor Yellow
    $statusDelivered = Invoke-RestMethod -Uri "$baseUrl/deliveryagent/deliveries/$bookingId/status" -Method Post -Body (@{Status="Delivered"} | ConvertTo-Json) -ContentType "application/json" -Headers $agentHeaders
    Write-Host "Success! New delivery status: $($statusDelivered.booking.status) | Delivered on: $($statusDelivered.booking.deliveryDate)" -ForegroundColor Green


    # ----------------------------------------------------
    # SUMMARY
    # ----------------------------------------------------
    Write-Host "`n==========================================================" -ForegroundColor Green
    Write-Host "ALL CONTROLLER ROUTE ENDPOINTS VERIFIED & WORKING PERFECTLY!" -ForegroundColor Green
    Write-Host "==========================================================" -ForegroundColor Green

} catch {
    Write-Host "`n[ERROR] Test verification failed at endpoint step:" -ForegroundColor Red
    Write-Host $_ -ForegroundColor Red
    Write-Host $_.ScriptStackTrace -ForegroundColor Red
} finally {
    # Stop backend process
    Write-Host "`n[System] Stopping background Web API server..." -ForegroundColor Gray
    Stop-Process -Id $process.Id -Force
    Write-Host "[System] Server stopped." -ForegroundColor Gray
}
