# 📚 Online Bookstore System (Readopia)

A full-stack, end-to-end web application for browsing, managing, purchasing, and reviewing books. This application features robust role-based access control, real-time backend synchronization indicators, and a modern dynamically styled UI.

## 🚀 Technologies Used

### Frontend
- **Angular 18** (Standalone Components)
- **TypeScript** & **RxJS**
- **Vanilla CSS** with Glassmorphism and modern UI elements

### Backend
- **ASP.NET Core Web API** (C# 10+)
- **ADO.NET** & **SQL Server** (Raw SQL Queries, no ORM)
- **BCrypt.Net-Next** for secure secure password hashing
- **JWT (JSON Web Tokens)** for stateless authentication and Role-Based Access Control

---

## 🌟 Key Features

### 1. 🔐 Robust Authentication & Role-Based Access Control (RBAC)
- **Registration**: Users choose to register as a "Regular User" or "Administrator" (for demonstration purposes).
- **Security Check**: Backend API verifies the JWT token signature and the encoded `Role` claim (`[Authorize(Roles="Admin")]`).
- **Dynamic UI**: Angular uses an `AuthInterceptor` to automatically inject JWTs, and the UI dynamically hides or shows the "Admin Dashboard".

### 2. 🛡️ Admin Dashboard (CRUD Operations)
- **Book Management**: Admins can Create, Read, Update, and Delete books directly from a visual interface without requiring SQL access.
- **User Management**: Admins have a dedicated tab to view all registered users, promote users to Admins, or delete accounts permanently.

### 3. ⏳ Visual Backend Synchronization Indicator
- A global Angular `HttpInterceptor` hooks into every HTTP request made by the client.
- When a request is actively communicating with the backend API, a sleek "Syncing with Backend API..." glass popup dynamically slides into the viewport to provide immediate UI feedback to the user. 
- Fully resolves the need to watch the network tab to prove operations are running end-to-end.

---

## 🛠 Project Structure

- `OnlineBookstore.Api/`: The C# ASP.NET Core Backend API. Handles database interactions via `DatabaseService` using SQL Server.
- `OnlineBookstore-Client/`: The Angular 18 Frontend. Uses modular components and services (`AuthService`, `BookService`, `UserService`).

---

## 🚦 How to Run Locally

### Prerequisites
1. **Node.js & npm** (To run the Angular app)
2. **.NET 8 SDK** (To run the backend API)
3. **SQL Server Express** (Local Database)

### 1. Setup the Database
The backend connects to `localhost\SQLEXPRESS`. Ensure you have SQL Server Express running and create the `OnlineBookstoreDb` database containing the `Users`, `Books`, `Reviews`, and `CartItems` tables.

### 2. Run the Backend API
```bash
cd OnlineBookstore.Api
dotnet restore
dotnet run
```
_The API will start running on `http://localhost:5112`._

### 3. Run the Frontend Angular App
```bash
cd OnlineBookstore-Client
npm install
npm run start
```
_The frontend will be available at `http://localhost:4200`._

---

> _Developed by [@divyrakshit](https://github.com/divyrakshit)_
