# System Flow & Architecture Specification
## LPG Cylinder Booking & Distribution Management System

This document provides a single-source-of-truth blueprint for the layered architecture, database entities, state machine transitions, and API routing structures.

---

## 1. System Technology Stack
The application is structured into a 3-tier architecture with a clean separation of presentation, business logic, and data storage.

```text
       ReactJS Frontend Client (Vite + Bootstrap 5)
                            │
              Axios Services + JWT Interceptors
                            │
           [HTTP Requests / bearer authentication]
                            │
               ASP.NET Core Web API (Port 5047)
                            │
                      Controllers (HTTP Routes)
                            │
               Services (Business Core Rules)
                            │
                   Repositories (DB Operations)
                            │
                   Entity Framework Core 9.0
                            │
                  LocalDB (MSSQLLocalDB)
```

---

## 2. Relational Database Schema Model
The database is built on **Entity Framework Core Code-First**. Below is the relational mapping of system entities:

```text
  [AspNetUsers] (Core Login)
        │
        ├─ (1-to-1) ── [CustomerProfiles] (Consumer connection #, Preferred Distributor)
        │
        ├─ (1-to-1) ── [Distributors] (Agency Name, Stock Inventory capacity)
        │                     │
        │                     ├─ (1-to-Many) ── [DeliveryAgents] (Vehicles, Availability status)
        │                     │
        │                     └─ (1-to-Many) ── [Bookings]
        │                                           │
        └─ (1-to-Many) ─────────────────────────────┼─ [Payments] (Razorpay ID, check signatures)
```

---

## 3. Cylinder Booking Lifecycle (State Machine)
Every order flows strictly through the following state transitions:

```text
 [Customer places order]
           │
           ▼
    PendingPayment  ◄─── (Booking created with Razorpay Order ID)
           │
           ▼ [Verify payment signatures]
         Paid       ◄─── (Payment received)
           │
           ▼ [Distributor assigns delivery agent]
       Assigned     ◄─── (Cylinder stock deducted from Distributor)
           │
           ▼ [Agent flags run start]
     OutForDelivery
           │
           ▼ [Agent delivers to home]
       Delivered    ◄─── (Delivery Date timestamped)
```

---

## 4. API Endpoints Inventory

### **A. Authentication & Session**
*   `POST /api/auth/register` - Registers system users (Customer, Distributor, Admin).
*   `POST /api/auth/login` - Validates credentials and returns JWT bearer tokens.
*   `GET /api/auth/me` - Validates current token active state and returns user role payload.

### **B. Customer Management**
*   `GET /api/customer/profile` - Reads active customer connection details.
*   `POST /api/customer/profile` - Sets up or edits consumer address and selects distributor.
*   `GET /api/customer/distributors` - Lists all registered distribution agencies.

### **C. Cylinder Bookings & Payments**
*   `POST /api/booking` - Places a new refill order. Creates a Razorpay checkout reference.
*   `GET /api/booking/history` - Returns list of bookings placed by the current customer.
*   `GET /api/booking/{id}` - Returns audit log details for a single booking ID.
*   `POST /api/payment/verify` - Verifies Razorpay checkout transaction signatures.

### **D. Distributor Management**
*   `GET /api/distributor/profile` - Retrieves distributor warehouse stock metrics.
*   `POST /api/distributor/profile` - Creates or edits distributor parameters.
*   `GET /api/distributor/bookings` - Lists all customer orders placed with the agency.
*   `POST /api/distributor/bookings/{id}/assign` - Dispatches an agent to fulfill a `Paid` order.
*   `GET /api/distributor/agents` - Lists delivery drivers linked to the agency.
*   `POST /api/distributor/agents` - Registers a new delivery agent credential.

### **E. Delivery Agent Runs**
*   `GET /api/deliveryagent/deliveries` - Lists active orders assigned to the logged-in agent.
*   `POST /api/deliveryagent/deliveries/{id}/status` - Sets delivery status (`OutForDelivery` or `Delivered`).

### **F. Admin Panels**
*   `GET /api/admin/distributors` - Lists all distribution centers on the platform.
*   `GET /api/admin/customers` - Lists all consumer profiles.
*   `GET /api/admin/bookings` - Returns platform-wide transaction records.
*   `POST /api/admin/distributors/{id}/stock` - Replenishes distributor cylinder reserves.

---

## 5. Frontend Routing Layouts

*   **Public Routes**:
    *   `/` -> Landing Page (Product highlights & features)
    *   `/login` -> User Login Form (Client validations)
    *   `/register` -> Account Registration (Role assignments)
    *   `/forgot-password` -> Password Reset Form (Simulated recovery)
*   **Customer Routes (Protected)**:
    *   `/customer/dashboard` -> Connection summaries & active dispatches
    *   `/customer/complete-profile` -> Mandatory profile settings
    *   `/customer/edit-profile` -> Address edits & preferred distributor settings
    *   `/customer/book` -> Refill order page & payment simulation
    *   `/customer/history` -> Order lists & receipt invoice layouts
*   **Distributor Routes (Protected)**:
    *   `/distributor/dashboard` -> Stock chart counters & agency profiles
    *   `/distributor/bookings` -> Booking list and assignment modal
    *   `/distributor/agents` -> Delivery agent registration forms
*   **Delivery Agent Routes (Protected)**:
    *   `/deliveryagent/dashboard` -> Driver dispatches and status actions
*   **Admin Routes (Protected)**:
    *   `/admin/dashboard` -> Inventory allocation form and statistic metrics
    *   `/admin/customers` -> Global customer registry list
    *   `/admin/distributors` -> Global distributor stock status
    *   `/admin/bookings` -> Platform audit transaction records

---

## 6. Request-Response Lifecycle Flow
Below is the sequence describing how a request travels from the React UI to the backend database, and how the response travels back:

```text
 [React Component (UI)]
   │
   ▼ 1. User action triggers event
 [Axios Service Call (api.js)] 
   │
   ▼ 2. Reads JWT from LocalStorage; injects 'Authorization: Bearer <token>' header
 [HTTP Request (JSON Payload)] 
   │
   ▼ 3. Sent to backend Web API (Port 5047)
 [API Controllers / Model Binding]
   │
   ▼ 4. [Authorize] validates JWT; binds JSON payload to C# DTOs
 [Business Services Layer]
   │
   ▼ 5. Validates business logic (e.g., checking stock capacity)
 [Repositories & DB Context]
   │
   ▼ 6. EF Core converts queries to T-SQL; updates SQL Server LocalDB
 [SQL Server LocalDB]
   │
   ▼ 7. Records transaction and returns affected rows
 [API Controllers / DTO Return]
   │
   ▼ 8. Maps DB entity outputs to Response DTOs; returns HTTP Status (e.g. 200 OK / 201 Created)
 [HTTP Response (JSON Payload)]
   │
   ▼ 9. Transmitted back to Axios client
 [React Component (UI State)]
   │
   ▼ 10. setState() triggers re-rendering with new database updates
 [Updated UI Display]
```

### Concrete Example: Creating a Booking Refill
To illustrate the lifecycle, here is the concrete execution trace when a Customer orders a cylinder:

1. **Frontend Call**: In `BookCylinder.jsx`, clicking "Proceed to Checkout" triggers `bookingService.createBooking(1)`.
2. **Axios Interceptor**: `api.js` intercepts the request, reads `lpg_token` from `localStorage`, and appends `Authorization: Bearer eyJhbGci...`.
3. **HTTP POST Request**: Sends payload `{ cylinderCount: 1 }` to `POST /api/booking`.
4. **Backend Routing**: ASP.NET Core maps the request to `BookingController.CreateBooking([FromBody] CreateBookingDto dto)`.
5. **Claims Validation**: The `[Authorize(Roles = "Customer")]` filter validates the JWT bearer signature and extracts the logged-in customer's `UserId` (using `User.FindFirstValue(ClaimTypes.NameIdentifier)`).
6. **Service Execution**: The controller calls `_bookingService.CreateBookingAsync(userId, dto)`.
7. **Business Rules**: `BookingService` verifies that the customer has an active connection profile, retrieves their preferred distributor's ID, computes the total cost (x950.00 INR), and initializes the booking entity with a `PendingPayment` status.
8. **DB Operations**: The `BookingRepository` performs `context.Bookings.AddAsync(booking)` and executes `context.SaveChangesAsync()`. EF Core generates the SQL command:
   ```sql
   INSERT INTO [Bookings] ([CustomerProfileId], [CylinderCount], [TotalAmount], [Status], ...) 
   VALUES (@p0, @p1, @p2, @p3, ...);
   ```
9. **Return DTO Mapping**: The backend maps the newly created booking record to a `BookingResponseDto` containing the database-assigned ID, status, amount, and the mock Razorpay order ID.
10. **HTTP Response**: Returns `201 Created` with the JSON response payload.
11. **UI Update**: `BookCylinder.jsx` catches the response, populates `bookingDetails`, and displays the mock Razorpay credit card payment form modal.

---

## 7. Core System Functionalities (How They Work)

### 🔑 A. User Authentication & Authorization (JWT & Identity)
*   **Backend Mechanism**: ASP.NET Core Identity hashes passwords via `IPasswordHasher<ApplicationUser>`. Upon logging in, `AuthService` generates a symmetric security key token using `System.IdentityModel.Tokens.Jwt`. The token contains the user's ID and role claim.
*   **Frontend Mechanism**: `AuthContext.jsx` acts as the global state wrapper. Upon receiving the token, it stores it in `localStorage` under `lpg_token`. Axios interceptors automatically bind this token as a `Bearer` header on all protected endpoint paths.

### 👤 B. Connection Profile Completion
*   **Backend Mechanism**: Customers have profile records stored inside the `CustomerProfiles` table which is separate from their Identity table. The table binds a unique connection number (e.g., `CN-123456`) and the preferred distributor ID.
*   **Frontend Mechanism**: If a user logs in and their profile query (`GET /api/customer/profile`) returns `404 Not Found`, the dashboard displays a warning layout forcing the user to complete their details before ordering.

### 🛒 C. Refill Cylinder Booking
*   **Backend Mechanism**: `BookingService` verifies that the profile status is `Active` and computes costs based on the quantity requested ($N \times 950.00$). The service initiates a transaction and sets the booking state to `PendingPayment`.
*   **Frontend Mechanism**: The booking screen restricts order quantities to a maximum of 5. It shows a summary layout reflecting exact costs before checkout.

### 💳 D. Secure Payment Checkout (Razorpay)
*   **Backend Mechanism**: Razorpay SDK initiates orders returning order IDs. When a callback is triggered via `PaymentController.VerifyPayment()`, the system performs cryptographic verification using HMAC SHA256 checksums matching:
    ```text
    generated_signature = hmac_sha256(razorpay_order_id + "|" + razorpay_payment_id, secret_key)
    ```
    If matching, the booking is updated to `Paid`.
*   **Frontend Mechanism**: Displays an interactive Credit Card checkout simulator that collects mock inputs, runs card number format checks, and submits verification callbacks to the API.

### 📦 E. Stock Assignment & Agent Dispatch
*   **Backend Mechanism**: The Distributor assigns a delivery agent. `BookingService` performs an atomic transaction checking distributor inventory:
    *   If `CurrentStock` is sufficient: Deducts $N$ cylinders and sets the booking status to `Assigned`.
    *   If `CurrentStock` is insufficient: Aborts transaction and throws a stock capacity warning.
*   **Frontend Mechanism**: The distributor bookings tab shows paid orders and displays driver list dropdowns showing driver availability states.

### 🚚 F. Doorstep Deliveries & Tracking
*   **Backend Mechanism**: The assigned driver transitions the delivery state to `OutForDelivery` (loading) and ultimately to `Delivered`. Setting the status to `Delivered` sets the delivery date to `DateTime.UtcNow`.
*   **Frontend Mechanism**: The delivery agent dashboard displays custom buttons depending on the current shipment state, enabling status tracking.

---

## 8. Guide: How to Make UI Changes

If you want to modify or restyle the user interface, here is what you need to do:

### A. Restyle the Theme (Colors, Gradients, Fonts, Animations)
Open the custom stylesheet: **[src/index.css](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/index.css)**
*   **Change Colors**: Modify HSL variables inside the `:root` block (e.g. `--primary-color`, `--bg-primary` for background, etc.).
*   **Change Typography**: Alter the `--font-primary` or `--font-display` font-families.
*   **Modify Badges & Cards**: Scroll down to restyle the `.glass-card` classes or the `.badge-status` colors.

### B. Modify Global Layouts (Top Header, Side Navigation)
Navigate to the components layout directory: **[src/components/layout/](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/components/layout/)**
*   **Top Navbar**: Edit **[Navbar.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/components/layout/Navbar.jsx)** to update branding titles, navigation menus, or auth badge designs.
*   **Sidebar Navigation**: Edit **[Sidebar.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/components/layout/Sidebar.jsx)** to add menu links, modify labels, or swap icons (using standard **Bootstrap Icons** classes).

### C. Change Page Content or Form Fields
Navigate to the pages directory: **[src/pages/](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/)**
*   **Public Landing Page**: Edit **[Home.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/public/Home.jsx)** to modify greeting slogans, promotional blurbs, or visual feature columns.
*   **Booking Refills Form**: Edit **[BookCylinder.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/customer/BookCylinder.jsx)** to customize the cylinder count limits, price calculations, or customize card payment checkout input forms.
*   **Distributor Dashboards**: Edit **[DistributorDashboard.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/distributor/DistributorDashboard.jsx)** to customize agency setup fields or inventory stock progress bars.

### D. Run the App with Hot-Reloading (HMR)
Vite automatically listens to save events:
1. Ensure the development server is active (`npm run dev` inside the `lpg-booking-frontend` directory).
2. Open the page inside your browser at **`http://localhost:5173`**.
3. When you make changes to any `.jsx` or `.css` files and click **Save** inside your editor, Vite will hot-reload the changes instantly on your screen without requiring manual browser page refreshes!

---

## 9. Playbook: How to Explore the Running UI

Follow this sequence to test all features and see how the components work together:

### Step 1: Landing Page & Customer Registration
1. Open **`http://localhost:5173/`** in your browser. You will see the dark-themed glassmorphism home page.
2. Click **Register** in the top navigation bar.
3. Fill in the form:
   *   *Email*: `john.doe@example.com` (or any email format)
   *   *Role*: Select **Customer**
   *   *Password*: `Password@123`
4. Click **Sign Up**. You will be auto-logged in and redirected to the Customer Dashboard.

### Step 2: Connection Profile & Cylinder Booking
1. On the dashboard, you will see a warning banner: **"Profile Incomplete"**.
2. Click **Complete Profile Now**.
3. Enter profile details:
   *   *Connection Number*: `CN-554433`
   *   *Distributor*: Choose **Super Gas Agency** (seeded default)
   *   *Address*: Enter your billing/delivery address
   *   *Pin Code*: Enter `400001` (exactly 6 digits)
4. Click **Save Connection Profile**. The warning banner disappears, and your connection account details are displayed in cards.
5. Click **Book Cylinder** (top right).
6. Use the `+` / `-` buttons to choose cylinder quantity (e.g. 2 cylinders) and look at the cost calculation (x950 INR = 1900 INR).
7. Click **Proceed to Checkout**. An interactive payment modal pops up.
8. Enter simulated card details (16-digit card number, MM/YY expiry, and CVV).
9. Click **Authorize Mock Payment**. The booking transitions to `Paid` state, and you are redirected to the dashboard.
10. Click **Booking History** (sidebar) and click **Invoice** to view/print the order receipt.

### Step 3: Distributor Management & Driver Assignment
1. Click **Logout** (top right).
2. Go to the login page and sign in as the seeded Distributor:
   *   *Email*: `distributor1@lpgbooking.com`
   *   *Password*: `Distributor@123`
3. Review the inventory gauges. The available stock should be 450 cylinders.
4. Click **Bookings Queue** in the sidebar. You will see the `Paid` order placed by John Doe.
5. Click **Assign Driver**.
6. Select the driver **Ramesh Kumar** and click **Confirm Assignment**.
7. Observe that the status transitions to `Assigned`, and the Distributor's available stock automatically reduces from 450 to 448 (accounting for the 2 cylinders ordered).

### Step 4: Doorstep Delivery Handover
1. Click **Logout**.
2. Sign in as the seeded Delivery Agent:
   *   *Email*: `agent1@lpgbooking.com`
   *   *Password*: `Agent@123`
3. On the dashboard, you will see the active run assigned to you: Order ID `#2`, Address, and status `Assigned`.
4. Click **Out For Delivery** as the driver sets off. The status updates to `OutForDelivery`.
5. Click **Confirm Delivery** once the cylinder is handed over. The status updates to `Delivered`.

### Step 5: System Admin Audit Control
1. Click **Logout**.
2. Sign in as the System Administrator:
   *   *Email*: `admin@lpgbooking.com`
   *   *Password*: `Admin@123`
3. View stats for total customers, distributors, bookings, and revenue collected.
4. Click **Customer Registry**, **Distributor Registry**, or **Booking Logs** in the sidebar to run audit lists.
5. Use the **Replenish Distributor Stock** panel on the main dashboard to select "Super Gas Agency" and add stock (e.g., add 200 cylinders) to increase distributor stock capacity.

---

## 10. Guide: How to Make Backend Changes

If you need to extend features, add database fields, or change business logic in the backend, follow this developer workflow:

### A. Core File Structure Reference
All files are located in the **[LpgBookingApi-backend/](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/)** project folder:
*   **Database Schema & Seeders**: Modify **[ApplicationDbContext.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Data/ApplicationDbContext.cs)** to alter relationships or index bindings. Edit **[SeedData.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Data/SeedData.cs)** to add new default users or adjust starting stock levels.
*   **Domain Entities**: Edit C# classes in **[Entities/](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Entities/)** (e.g. `Booking.cs`, `CustomerProfile.cs`) to add columns or database fields.
*   **Controllers & APIs**: Edit files in **[Controllers/](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Controllers/)** to expose new endpoints or change route structures.
*   **Business Logic Layer**: Edit files in **[Services/](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Services/)** (e.g. `BookingService.cs`, `PaymentService.cs`) to adjust state transitions, cost calculators, or verification logic.

### B. Performing Database Migrations (EF Core)
If you add fields or delete columns in your C# entity files, you must update the SQL Server database. Run these commands inside the [LpgBookingApi-backend/](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/) directory:

1.  **Generate a new migration script**:
    ```cmd
    dotnet ef migrations add AddNewColumnToBooking
    ```
2.  **Apply migrations to the SQL Server LocalDB**:
    ```cmd
    dotnet ef database update
    ```

### C. Run with Automatic Recompilation (Hot-Reloading)
Instead of starting and stopping the project manually with `dotnet run`, you can launch the backend with the **watch compiler**:
1. Open your terminal inside the [LpgBookingApi-backend/](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/) folder.
2. Run the watch command:
   ```cmd
   dotnet watch run
   ```
3. Whenever you save a C# file, the compiler will instantly detect the changes, rebuild the Web API assembly, and restart the backend server automatically on port 5047!

---

## 11. Guide: How to Push Code to Git / GitHub (Team Collaboration)

If your team is working collaboratively, follow this standard Git workflow to coordinate changes and push them safely to GitHub.

### A. Initial Project Repository Setup
If your project folder does not have Git initialized yet, run these commands once from the root of your workspace:

1.  **Initialize Git**:
    ```cmd
    git init
    ```
2.  **Add Git Remote Origin Link**:
    ```cmd
    git remote add origin https://github.com/your-organization-or-user/your-repository-name.git
    ```

---

### B. Setup Git Ignore Settings (Crucial)
You must avoid pushing build directories and library dependencies to GitHub. Create a file named `.gitignore` in the root of your project workspace:

**Recommended Workspace `.gitignore`**:
```text
# --- C# / Dotnet Build Assets ---
**/bin/
**/obj/
**/App_Data/
*.db
*.mdf
*.ldf
.vs/
.idea/

# --- React / Frontend Dependencies ---
**/node_modules/
**/dist/
.env.local
.env.development.local
.env.test.local
.env.production.local
npm-debug.log*
```

---

### C. Daily Developer Git Workflow (Best Practices)

To avoid code conflicts, team members should work on separate **branches** rather than pushing directly to the `main` branch.

#### 1. Pull the Latest Code from the Team
Before starting new tasks, synchronize your local workspace with the latest version of the repository:
```cmd
git checkout main
git pull origin main
```

#### 2. Create your Feature Branch
Create and switch to a temporary development branch:
```cmd
git checkout -b feature/your-feature-name
```
*(Example: `git checkout -b feature/customer-invoice-print`)*

#### 3. Commit Local Progress
Once you complete your feature modifications and verify that the build is successful:
*   **Check modified files**:
    ```cmd
    git status
    ```
*   **Stage all changes**:
    ```cmd
    git add .
    ```
*   **Commit with a clear message**:
    ```cmd
    git commit -m "feat: added printable invoice receipts to customer booking history"
    ```

#### 4. Push branch to GitHub
Push your local branch to the remote GitHub repository:
```cmd
git push origin feature/your-feature-name
```

#### 5. Open a Pull Request (PR)
1. Navigate to your repository page on **GitHub.com**.
2. Click the green **"Compare & pull request"** button that automatically appears.
3. Review your diff logs, add a description, and click **"Create pull request"**.
4. Once your team members review and approve, click **"Merge pull request"** to merge it into the main repository.

---

## 12. Guide: Code & Task Distribution Among 5 Team Members

To work concurrently without overlapping changes or causing git merge conflicts, distribute system modules according to this role blueprint:

### 👤 Developer 1: Infrastructure & Auth Architect (Backend)
*   **Responsibility**: Database schemas, roles configuration, security routing, and user registration.
*   **Core Files**: 
    *   [ApplicationDbContext.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Data/ApplicationDbContext.cs), [SeedData.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Data/SeedData.cs)
    *   [AuthController.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Controllers/AuthController.cs), [AuthService.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Services/AuthService.cs)
    *   `Program.cs` (JWT and Swagger configurations)
*   **Collaborative Focus**: Generates base migrations and sets up remote repository origins for the team.

### 👤 Developer 2: Business Logic & Payment Integrations (Backend)
*   **Responsibility**: Core state-machine rules, stock capacities verification, and Razorpay webhook integrations.
*   **Core Files**:
    *   [BookingService.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Services/BookingService.cs), [PaymentService.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Services/PaymentService.cs)
    *   [BookingController.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Controllers/BookingController.cs), [PaymentController.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Controllers/PaymentController.cs)
    *   [DistributorService.cs](file:///d:/CDAC/dot%20net/mini%20project/LpgBookingApi-backend/Services/DistributorService.cs)
*   **Collaborative Focus**: Ensures the database updates correctly when states transition (e.g. subtracting stock upon driver dispatch).

### 👤 Developer 3: Public UI, Layouts & Session Context (Frontend)
*   **Responsibility**: Scaffolding directories, global context state, routing guards, and public forms.
*   **Core Files**:
    *   [AuthContext.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/context/AuthContext.jsx), [ProtectedRoute.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/components/route/ProtectedRoute.jsx)
    *   [Navbar.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/components/layout/Navbar.jsx), [Sidebar.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/components/layout/Sidebar.jsx), [LayoutWrapper.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/components/layout/LayoutWrapper.jsx)
    *   [Home.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/public/Home.jsx), [Login.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/public/Login.jsx), [Register.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/public/Register.jsx)
*   **Collaborative Focus**: Feeds verified login state information globally to protect subsequent user sub-portals.

### 👤 Developer 4: Customer Dashboard & Checkout Portals (Frontend)
*   **Responsibility**: Customer booking pages, profile completeness validation, and payment simulations.
*   **Core Files**:
    *   [CustomerDashboard.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/customer/CustomerDashboard.jsx), [CompleteProfile.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/customer/CompleteProfile.jsx), [EditProfile.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/customer/EditProfile.jsx)
    *   [BookCylinder.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/customer/BookCylinder.jsx) (includes credit card payment modal simulator)
    *   [BookingHistory.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/customer/BookingHistory.jsx) (includes printable invoice receipts)
*   **Collaborative Focus**: Bridges user refill bookings directly with the backend checkout controller routes.

### 👤 Developer 5: Distributor, Driver, & Admin Dashboards (Frontend)
*   **Responsibility**: Distributor bookings tables, delivery status maps, and administrative logs.
*   **Core Files**:
    *   [DistributorDashboard.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/distributor/DistributorDashboard.jsx), [BookingAssignment.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/distributor/BookingAssignment.jsx), [AgentManagement.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/distributor/AgentManagement.jsx)
    *   [DeliveryDashboard.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/delivery/DeliveryDashboard.jsx)
    *   [AdminDashboard.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/admin/AdminDashboard.jsx) (includes distributor stock adjustment forms), [CustomerList.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/admin/CustomerList.jsx), [DistributorList.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/admin/DistributorList.jsx), [AdminBookingList.jsx](file:///d:/CDAC/dot%20net/mini%20project/lpg-booking-frontend/src/pages/admin/AdminBookingList.jsx)
*   **Collaborative Focus**: Consumes distributor list arrays, allows agent assignment schedules, and triggers driver shipment completions.







