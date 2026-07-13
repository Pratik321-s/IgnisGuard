# LPG Cylinder Booking & Distribution Management System

A modern, responsive, and secure Web application for managing gas cylinder bookings, payment validation, and agent dispatch logs. The backend is built using ASP.NET Core Web API (.NET 9), and the frontend client is built using ReactJS (Vite, React Router, Axios, and Bootstrap 5).

---

## 🛠️ Project Structure
```text
mini-project/
├── LpgBookingApi-backend/    <-- ASP.NET Core Web API Project
├── lpg-booking-frontend/    <-- ReactJS Client App
├── README.md                 <-- Run instructions (This file)
├── architecture.md           <-- Layered architecture & schemas
└── brain.md                  <-- Session state context logs
```

---

## ⚙️ Prerequisites
Ensure the following tools are installed on your system:
*   **Backend**: [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
*   **Database**: [MS SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb) (comes pre-bundled with Visual Studio / SSMS)
*   **Frontend**: [Node.js](https://nodejs.org/) (v18 or higher) & NPM

---

## 🚀 How to Run the Application

### 1. Database Setup & Migrations
Before launching, compile the backend and generate the local SQL database schema:
1. Open your terminal and navigate to the backend folder:
   ```bash
   cd LpgBookingApi-backend
   ```
2. Apply database migrations to create tables in SQL Server LocalDB:
   ```bash
   dotnet ef database update
   ```
   *(Note: This creates a database named `LpgBookingDb` on your `(localdb)\MSSQLLocalDB` server).*

---

### 2. Start the Backend API
In the same backend terminal (`LpgBookingApi-backend/`), run the startup command:
```bash
dotnet run
```
*   The server will bootstrap, run the data seeder to create roles and initial distributor accounts, and begin listening on **`http://localhost:5047`**.
*   You can access the interactive Swagger documentation page at **`http://localhost:5047/swagger`**.

---

### 3. Start the Frontend Client
1. Open a new terminal and navigate to the frontend folder:
   ```bash
   cd lpg-booking-frontend
   ```
2. Install npm package dependencies:
   ```bash
   npm install
   ```
3. Start the Vite React development server:
   ```bash
   npm run dev
   ```
*   Vite will boot and host the site. Click the local link **`http://localhost:5173/`** to view the application in your browser.

---

## 🔑 Default Test Accounts & Passwords

The system database is pre-seeded with standard roles. You can log in immediately using these credentials:

| Role | Username (Email) | Password | Features |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@lpgbooking.com` | `Admin@123` | Top-up distributor cylinder reserves, inspect connections list. |
| **Distributor** | `distributor1@lpgbooking.com` | `Distributor@123` | Manage stock level gauges, register agents, dispatch delivery runs. |
| **Delivery Agent** | `agent1@lpgbooking.com` | `Agent@123` | Coordinate runs, switch status (`OutForDelivery` ➔ `Delivered`). |
| **Customer** | *Register a new account* | *Your choice* | Setup connection CN profiles, book cylinders, simulate card checkouts. |
