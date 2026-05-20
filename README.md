# Smart Cash Management System

A sleek, lightweight, and modern **Windows Forms (WinForms) desktop application** written in **C#** and powered by a local **SQLite database**. This application is designed to help users track and manage their personal cash flow, savings, and expenses efficiently.

---

## 🚀 Features

- **Secure User Authentication**: Complete user registration (Signup) and login (Authentication) system to protect personal financial data.
- **Dynamic Balance Dashboard**: Real-time summary displaying total savings, total expenses, and calculated net balance immediately upon logging in.
- **Smart Transaction Management**: Easily record financial movements categorized as either **Savings** or **Expenses** with customizable descriptions and amounts.
- **Robust Database Integrity**: Powered by **SQLite** with ACID-compliant transaction blocks (`DbTransaction`) ensuring data consistency when adding entries and updating aggregate user accounts.
- **Detailed History Log**: Browse your complete transaction history sorted chronologically (latest first) to audit your spending habits.
- **Automated Database Setup**: Automatic database creation (`app.db`) and table initialization at startup.

---

## 🛠️ Tech Stack

- **Frontend & UI**: C# Windows Forms (WinForms)
- **Backend Runtime**: .NET Framework / .NET Core
- **Database**: SQLite (via `Microsoft.Data.Sqlite`)
- **Architecture**: Model-View-Controller (MVC) style folder structure (`Models`, `Forms`, `Database`)

---

## 📁 Project Structure

```bash
├── Database/
│   └── DatabaseHelper.cs      # SQLite connection, schema generation, authentication & transaction queries
├── Forms/
│   ├── AuthForm.cs            # User login interface
│   ├── SignupForm.cs          # User registration interface
│   ├── BalanceForm.cs         # Main dashboard & wallet balance display
│   ├── TransactionForm.cs     # Form to insert income/expense entries
│   └── TransactionHistoryForm.cs # Chronological transaction log screen
├── Models/
│   ├── User.cs                # User data model (ID, Name, Username, Savings, Expenses)
│   └── Transaction.cs         # Transaction data model (ID, Type, Amount, Description, Timestamp)
├── Program.cs                 # Main application entry point
├── SmartCashManagementSystem.csproj # Project configuration file
└── .gitignore                 # Standard visual studio Git exclusions
```

---

## 🗄️ Database Schema

The local SQLite database (`app.db`) is automatically initialized with the following structure:

### 1. `Users` Table
Holds registration information and cached aggregate cash flow data.

| Column | Type | Constraints | Description |
| :--- | :--- | :--- | :--- |
| `Id` | INTEGER | PRIMARY KEY AUTOINCREMENT | Unique user identifier |
| `Name` | TEXT | NOT NULL DEFAULT '' | Full name of the user |
| `Username` | TEXT | NOT NULL | Unique login ID |
| `Password` | TEXT | NOT NULL | User password |
| `Savings` | DECIMAL | NOT NULL DEFAULT 0 | Accumulated savings/income |
| `Expenses` | DECIMAL | NOT NULL DEFAULT 0 | Accumulated expenses |

### 2. `Transactions` Table
Tracks chronological income and expense records.

| Column | Type | Constraints | Description |
| :--- | :--- | :--- | :--- |
| `Id` | INTEGER | PRIMARY KEY AUTOINCREMENT | Unique transaction identifier |
| `UserId` | INTEGER | NOT NULL, FOREIGN KEY | Links to the `Users` table |
| `Type` | TEXT | NOT NULL | "Saving" or "Expense" |
| `Amount` | DECIMAL | NOT NULL | Transaction value |
| `Description` | TEXT | NOT NULL | Short summary of the item |
| `Timestamp` | DATETIME | NOT NULL | Date and time of transaction |

---

## ⚙️ Getting Started

### Prerequisites

Make sure you have the following installed on your machine:
- **.NET SDK** (matching your targeting version)
- **Visual Studio 2022** (with *.NET Desktop Development* workload checked) or **VS Code** (with C# Dev Kit extension).

### Setup and Running

1. **Clone the repository**:
   ```bash
   git clone https://github.com/muhammad-sohaib5393/smart-cash-management-system.git
   cd smart-cash-management-system
   ```

2. **Open in Visual Studio**:
   - Double-click the `SmartCashManagementSystem.csproj` file or open the root folder in VS/VS Code.

3. **Restore Dependencies**:
   Visual Studio should restore packages automatically. Alternatively, run:
   ```bash
   dotnet restore
   ```

4. **Build & Run**:
   - Click the **Start / Run** button in Visual Studio, or run in your terminal:
     ```bash
     dotnet run
     ```
   - On first launch, the local SQLite database (`app.db`) is automatically created in the application build directory (`/bin/...`).

---

## 🤝 Contribution

Contributions are welcome! If you'd like to improve the user interface, add visual analytics/graphs, or implement extra security features:
1. Fork the project.
2. Create your feature branch (`git checkout -b feature/AmazingFeature`).
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

---

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.
