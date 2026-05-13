# TPEdu - Academic Education Management System (Backend)

TPEdu is a robust, scalable educational management platform designed to bridge the gap between tutors, students, and parents. The system automates complex academic workflows, from intelligent scheduling to secure multi-channel payments.

## 🚀 Key Technical Highlights
* **Intelligent Scheduling Engine:** Developed complex logic to handle recurring classes, availability blocks, and conflict resolution for hundreds of users.
* **Advanced Data Consistency:** Implemented **Unit of Work** and **Repository Patterns** to manage database transactions effectively, ensuring ACID compliance across multi-step processes (e.g., class booking & payment).
* **Real-time Communication:** Leveraged **SignalR** to build an instant messaging system and real-time notification service.
* **Financial Integrity:** Integrated **Momo** and **PayOS** gateways with a custom **Escrow & Wallet system** to secure payments and automate commission calculations.
* **AI-Ready Infrastructure:** Modularized services for **Video Analysis** and **Auto-generated Academic Reports** using Background Services.

## 🛠 Tech Stack
* **Framework:** .NET 7/8 (ASP.NET Core Web API)
* **Language:** C#
* **Database:** SQL Server & Entity Framework Core (Code First)
* **Architecture:** N-Tier Architecture (API -> Business Layer -> Data Access Layer)
* **Real-time:** Microsoft SignalR
* **Third-party APIs:** Momo, PayOS, Cloudinary (Media Storage)
* **Tools:** Swagger/OpenAPI, JWT Authentication, AutoMapper

## 🏗 System Architecture
The project follows a clean **N-Tier Architecture** to ensure separation of concerns and maintainability:
1.  **TPEdu_API:** Handles HTTP requests, JWT Authentication, and Middleware.
2.  **BusinessLayer:** Contains all core business logic, DTOs, and Services.
3.  **DataLayer:** Manages DB Context, Entities, Migrations, and the Repository/Unit of Work implementation.

## 📥 Getting Started

### Prerequisites
* .NET SDK (7.0 or higher)
* SQL Server
* Visual Studio 2022 or JetBrains Rider

### Setup
1. Clone the repository:
   ```bash
   git clone [https://github.com/huynh5079/TPEdu.git](https://github.com/huynh5079/TPEdu.git)
2. Update the connection string in appsettings.json (TPEdu_API project).
3. Apply migrations to create the database:
   ```bash
   dotnet ef database update --project DataLayer --startup-project TPEdu_API
4. Run the application:
   ```bash
   dotnet run --project TPEdu_API
This project was developed as a Graduation Capstone Project.
