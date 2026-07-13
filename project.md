# LPG Cylinder Booking & Distribution System - Project Report & Workflows

A state-of-the-art Web Application for managing consumer LPG cylinder bookings, agency inventories, driver allocations, payments, and doorstep deliveries.

---

## 1. System Architecture

The application is built on a modern decoupled architecture:

```mermaid
graph TD
    Client[React Frontend / Vite] <-->|JSON Web Tokens / HTTPS| API[ASP.NET Core Web API]
    API <-->|Entity Framework Core| DB[(MS SQL Server)]
    API <-->|Simulated SDK| Razorpay[Payment Gateway]
```

### Backend Stack
- **Framework**: ASP.NET Core Web API (.NET 9.0)
- **ORM & Database**: Entity Framework Core using SQL Server LocalDB / MSSQL database.
- **Security & Authorization**: ASP.NET Core Identity with role-based JWT Authentication. Role-based claims secure controllers for **Admin**, **Customer**, **Distributor**, and **DeliveryAgent** roles.
- **Payment Processing**: Integrated Razorpay API (operating in mock simulation sandbox mode).

### Frontend Stack
- **Framework**: React.js with Vite builder.
- **Styling**: Vanilla CSS with custom Volcanic/Charcoal theme colors, modern Glassmorphic widgets, and fully responsive Bootstrap 5 utility frames.
- **HTTP client**: Axios with interceptors for attaching JWT tokens dynamically.

---

## 2. Database Entity Schema & Relationships

The relational database is configured with the following core entity definitions:

```mermaid
erDiagram
    AspNetUsers ||--o| CustomerProfiles : "Has Profile"
    AspNetUsers ||--o| Distributors : "Has Agency"
    AspNetUsers ||--o| DeliveryAgents : "Has Driver Account"
    CustomerProfiles ||--o| Bookings : "Creates Order"
    Distributors ||--o| Bookings : "Fulfills Order"
    DeliveryAgents ||--o| Bookings : "Delivers Order"
    Bookings ||--o| Payments : "Logs Payment"
```

### Entity Specifications
1. **`ApplicationUser`** (Extends `IdentityUser`)
   - Core details: `FirstName`, `LastName`, `Role` (Admin, Customer, Distributor, DeliveryAgent), `IsActive` (boolean).
2. **`CustomerProfile`**
   - Holds the consumer connection: `ConnectionNumber`, `Address`, `City`, `State`, `PinCode`, and `PreferredDistributorId` (foreign key linking the chosen Distributor).
3. **`Distributor`**
   - Holds agency details: `AgencyName`, `Address`, `ContactNumber`, `CurrentStock`, and `InventoryCapacity`.
4. **`DeliveryAgent`**
   - Holds driver details: `Name`, `Phone`, `VehicleNumber`, `IsAvailable`, and `DistributorId` (foreign key grouping drivers under a specific distributor).
5. **`Booking`**
   - Holds order details: `BookingDate`, `DeliveryDate`, `CylinderCount` (Policy: exactly 1), `TotalAmount`, `Status` (PendingPayment, Paid, Assigned, OutForDelivery, Delivered, DeliveryFailed, Cancelled), `DeliveryOtp`, and `RazorpayOrderId`.

---

## 3. Core Business Policies & Validations

The application enforces critical business integrity checks at both the database and service layers:

| Policy | Description | Enforced Location |
| :--- | :--- | :--- |
| **Refill Booking Gap** | Restricts customers from booking a cylinder if they have an active booking created within the last 25 days. | `BookingService.cs` |
| **Booking Refill Size** | Limits order size to exactly 1 cylinder per check-out transaction. | `BookingService.cs` |
| **Replenishment Guard** | Prevents distributors from adding stock that would cause their `CurrentStock` to exceed their `InventoryCapacity`. | `DistributorService.cs` |
| **Active Delivery Guard** | Blocks the deletion of delivery agents or distributors if they are associated with active deliveries (`Assigned` or `OutForDelivery`). | `DistributorService.cs` / `AdminController.cs` |
| **Doorstep Verification** | Blocks drivers from completing a delivery unless they provide the correct 6-digit OTP code displayed on the customer's profile. | `BookingService.cs` |

---

## 4. Key Workflows & Process Flows

### A. Customer Booking & Checkout Flow
```mermaid
sequenceDiagram
    participant C as Customer
    participant F as Frontend
    participant B as Backend API
    participant R as Razorpay Sandbox

    C->>F: Click "Book Cylinder"
    F->>B: POST api/booking (Validation Checks)
    B->>R: Initiate Order Request
    R-->>B: Return Order ID
    B-->>F: Created Booking (PendingPayment status)
    F->>C: Display Payment Checkout Dialog
    C->>F: Input Card & Pay
    F->>B: POST api/payment/verify (Signature verify)
    B->>B: Update Booking to 'Paid' status
    B-->>F: Success Response
    F->>C: Show Receipt Confirmation
```

### B. Distributor Fulfillment & Assignment Flow
```mermaid
sequenceDiagram
    participant D as Distributor
    participant B as Backend API
    participant A as Delivery Agent

    D->>B: GET api/distributor/bookings (Paid Status)
    B-->>D: Return Order List
    D->>B: POST api/distributor/assign (Assign Agent ID)
    B->>B: Update status to 'Assigned' & deduct 1 cylinder from Distributor Stock
    B-->>D: Agent Assigned successfully
    A->>B: GET api/deliveryagent/deliveries
    B-->>A: Shows assigned delivery runs
```

### C. Doorstep OTP Delivery Verification Flow
```mermaid
sequenceDiagram
    participant A as Delivery Agent
    participant B as Backend API
    participant C as Customer

    A->>B: POST deliveries/{id}/status (OutForDelivery)
    B->>B: Generate secure 6-Digit OTP and store on booking
    C->>B: GET api/booking/history
    B-->>C: Returns OTP code on customer card
    A->>C: Request doorstep verification code
    C->>A: Provide 6-Digit OTP code
    A->>B: POST deliveries/{id}/status (Delivered, with Otp)
    B->>B: Validate OTP
    alt OTP matches
        B->>B: Set Status: Delivered & DeliveryDate: DateTime.UtcNow
        B-->>A: Delivery Verified!
    else OTP mismatch
        B-->>A: Error: Invalid Verification Code
    end
```
