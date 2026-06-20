# 🌱 FAMS — Fertilizer Account Management System

<div align="center">

```
  ███████╗ █████╗ ███╗   ███╗███████╗
  ██╔════╝██╔══██╗████╗ ████║██╔════╝
  █████╗  ███████║██╔████╔██║███████╗
  ██╔══╝  ██╔══██║██║╚██╔╝██║╚════██║
  ██║     ██║  ██║██║ ╚═╝ ██║███████║
  ╚═╝     ╚═╝  ╚═╝╚═╝     ╚═╝╚══════╝
```

**Complete Factory & Account Management System for a Fertilizer Business — v1.0**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Status](https://img.shields.io/badge/Status-Active-brightgreen?style=for-the-badge)

</div>

---

## 📖 About

**FAMS** is a desktop application built in C# (Windows Forms) that manages the complete day-to-day operations of a fertilizer business — from raw material purchases and production, to sales, payments, salaries, and reporting. Built using a clean **layered OOP architecture** (Business Logic / Data Layer / UI), it's designed to replace manual register-based bookkeeping with a structured, auditable digital system.

---

## ✨ Features

### 🧾 Sales & Purchases
- Record sales transactions with customers
- Track purchases from vendors
- Auto-linked stock updates on every transaction

### 💰 Payments & Expenses
- Log incoming/outgoing payments
- Track general business expenses
- Maintain vendor & customer payment history

### 🏭 Production Management
- Track raw material consumption
- Log production batches/output
- Material-to-product flow tracking

### 📦 Stock & Inventory
- Real-time stock levels for raw materials & finished products
- Low-stock visibility
- Material service for inventory operations

### 👥 People Management
- Customer & vendor records (CRUD)
- Salary management for staff/employees
- User management with role-based access

### 🔐 Security & Audit
- Login/authentication via `AuthManager`
- Full **audit logging** (`AuditService`) — tracks who did what, when
- Database backup service for data safety

### 📊 Reporting
- Centralized `ReportService` for business reports
- Dedicated Reports form in the UI

---

## 🛠️ Tech Stack

| Component | Technology |
|---|---|
| Language | C# |
| UI Framework | Windows Forms |
| Architecture | Layered (BL / DL / UI / Models) |
| Database | SQL-based (via `DatabaseManager`) |
| Auth | Custom `AuthManager` service |

---

## 📂 Project Structure

```
FAMS/
├── BL/                      # Business Logic Layer
│   ├── AuthManager.cs
│   ├── AuditService.cs
│   ├── CustomerService.cs
│   ├── DatabaseBackupService.cs
│   ├── ExpenseService.cs
│   ├── MaterialService.cs
│   ├── PaymentService.cs
│   ├── ProductionService.cs
│   ├── ProductService.cs
│   ├── PurchaseService.cs
│   ├── ReportService.cs
│   ├── SalaryService.cs
│   ├── SalesService.cs
│   ├── StockService.cs
│   └── VendorService.cs
├── DL/                       # Data Layer
│   └── DatabaseManager.cs
├── UI/                       # Windows Forms screens
│   ├── SalesForm.cs
│   ├── VendorForm.cs
│   ├── SalaryForm.cs
│   ├── StockTrackingForm.cs
│   ├── UserManagementForm.cs
│   ├── ReportsForm.cs
│   ├── RawMaterialForm.cs
│   ├── WelcomeForm.cs
│   └── ...
├── Models/                   # Domain models
├── Helpers/                  # Utility classes
├── Properties/
├── Program.cs
├── FAMS.csproj
└── FAMS.sln
```

---

## 🚀 Getting Started

### Prerequisites
- Windows OS
- [Visual Studio](https://visualstudio.microsoft.com/)
- .NET Framework

### Run the App

1. Clone the repository
   ```bash
   git clone https://github.com/AliAbdullahHub01/Fertilizer-Account-Management-System.git
   ```
2. Open `FAMS.sln` in Visual Studio
3. Restore NuGet packages
4. Press `F5` or click **Run**

---

## 🧑‍💻 Author

**Ali Abdullah**
- GitHub: [@AliAbdullahHub01](https://github.com/AliAbdullahHub01)
- BSCS Student — University of Engineering & Technology (UET), Lahore
- Location: Lahore, Pakistan 🇵🇰

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

<div align="center">
  <sub>Built with ♥ by <a href="https://github.com/AliAbdullahHub01">AliAbdullahHub01</a></sub>
</div>
