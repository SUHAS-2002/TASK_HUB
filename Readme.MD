# 🧩 TaskHub API

A **.NET 8 Web API** project implementing clean architecture with Repository and Service patterns, Dependency Injection, AutoMapper, and Validation.  
TaskHub provides RESTful endpoints for managing **Users** and **Tasks**, along with business rules, validation, and proper status transition enforcement.

---

## 🚀 Getting Started

Follow these steps to build and run the project locally.

### **Step 1: Build the Project**

```bash
dotnet build
Step 2: Run the Application
bash
Copy code
dotnet run
Once started, the API will be available at:

HTTPS: https://localhost:5001

HTTP: http://localhost:5000

Step 3: Access Swagger Documentation
Open your browser and navigate to:
👉 https://localhost:5001/swagger/index.html

Swagger UI allows you to test all endpoints interactively.

📘 API Documentation
🧑‍💼 Users Endpoints
➕ Create User
POST /api/users
Content-Type: application/json

json
Copy code
{
  "name": "Alice Johnson",
  "email": "alice@example.com"
}
📄 Get All Users
GET /api/users

🔍 Get User by ID
GET /api/users/1

✏️ Update User
PUT /api/users/1
Content-Type: application/json

json
Copy code
{
  "name": "Alice Updated",
  "email": "alice.updated@example.com"
}
❌ Delete User
DELETE /api/users/1

✅ Tasks Endpoints
➕ Create Task
POST /api/tasks
Content-Type: application/json

json
Copy code
{
  "title": "Complete Project Documentation",
  "description": "Write comprehensive documentation for the API",
  "priority": 1,
  "dueDate": "2025-12-31T10:00:00",
  "userId": 1
}
📄 Get All Tasks
GET /api/tasks

🔍 Get Task by ID
GET /api/tasks/1

👤 Get Tasks by User
GET /api/tasks/user/1

🧮 Filter Tasks
GET /api/tasks/filter?userId=1&status=0&priority=1&sortBy=duedate

✏️ Update Task
PUT /api/tasks/1
Content-Type: application/json

json
Copy code
{
  "title": "Updated Task Title",
  "priority": 2,
  "dueDate": "2025-12-25T15:00:00"
}
🔄 Update Task Status
PATCH /api/tasks/1/status
Content-Type: application/json

json
Copy code
{
  "status": 1
}
❌ Delete Task
DELETE /api/tasks/1

🏗️ Architecture Overview
TaskHub follows Clean Architecture principles ensuring scalability, testability, and maintainability.

OOP Concepts Applied
Encapsulation: DTOs encapsulate data transfer; Entities handle domain logic

Inheritance: Common base classes for reusable patterns in Services/Repositories

Polymorphism: Interface-driven design for flexible implementation swapping

Abstraction: Business and data layers separated through interfaces

Design Patterns Used
🧱 Repository Pattern: Isolates data access logic

🧠 Service Pattern: Handles business logic and validation

💉 Dependency Injection: Built-in DI for decoupled components

📨 DTO Pattern: Separates API payloads from internal entities

⚙️ Business Rules & Validation
Task Status Transition Rules
From	To	Allowed
Pending	InProgress	✅
InProgress	Completed	✅
Any	Same Status	✅
Completed → InProgress/Pending	❌

Validation Rules
⏳ Due dates must be in the future

📧 Email must be unique

🧾 Name and title have character length limits

👤 User must exist before assigning tasks

🆕 Tasks always start with Pending status

🧰 Project Checklist
✅ Feature	Description
✅ RESTful API Endpoints	Users & Tasks CRUD operations
✅ Repository Pattern	Clean data access separation
✅ Service Layer	Centralized business logic
✅ Dependency Injection	Constructor-based injection
✅ Entity Relationships	One-to-Many (User–Tasks)
✅ DTOs	Data transfer abstraction
✅ Input Validation	Data annotations & logic checks
✅ Status Transitions	Enforced workflow rules
✅ Async/Await	Full async implementation
✅ HTTP Codes	Proper response mapping
✅ AutoMapper	Model ↔ DTO mapping
✅ Swagger Docs	Interactive API docs
✅ Error Handling	Global exception management
✅ Logging	Built-in logging setup
✅ CORS Support	Cross-origin resource sharing enabled

🧱 Folder Structure
bash
Copy code
TaskHub/
│
├── Controllers/         # API Controllers (UsersController, TasksController)
├── Data/                # ApplicationDbContext (EF Core setup)
├── DTOs/                # Data Transfer Objects
├── Enums/               # TaskStatus, TaskPriority enums
├── Mappings/            # AutoMapper profiles
├── Models/              # Entity Models (User, TaskItem)
├── Repositories/        # Interfaces & Implementations
├── Services/            # Business Logic layer
├── Program.cs           # Application entry point
├── appsettings.json     # Configuration file
└── TaskHub.csproj       # Project configuration
```
