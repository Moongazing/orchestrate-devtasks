# Task Agent Orchestrator

Task Agent Orchestrator is an AI-powered developer productivity and task-management backend built with .NET 10, Carter, MediatR, EF Core, PostgreSQL, and Microsoft.Extensions.AI. It enables natural-language control over developer tasks, allowing users to create tasks, list tasks, complete tasks, and generate daily or weekly summaries through a unified AI agent interface.

The project demonstrates how modern AI tool calling, Clean Architecture, vertical slices, and domain-driven design principles can be combined into a production-ready and extensible backend service.

---

## 1. Overview

Task Agent Orchestrator provides a natural-language task management workflow where users interact with an AI agent capable of interpreting English or Turkish input and routing commands to backend tools. This allows teams to manage work items without manually navigating UI screens or crafting structured requests.

The system uses:

- A vertical-slice API (Carter + MediatR)
- An AI agent built on Microsoft.Extensions.AI
- Tool calling mapped to backend C# functions
- PostgreSQL as the persistence layer

This architecture ensures a safe, predictable, and extensible interaction model where business rules always live within backend C# code rather than the LLM.

## 2. Key Features

- Natural-language task execution  
- Create, list, update, and complete tasks  
- Daily and weekly AI-generated summaries  
- Workspace-aware task management  
- PostgreSQL-backed persistence  
- Clean Architecture with vertical slices  
- AI agent powered by Microsoft.Extensions.AI  
- Structured tool calling with C# functions  
- Deterministic and fully testable backend workflows  

---

## 3. Architecture

The system brings together classical backend design and modern AI orchestration:

API Layer (Carter)
• /api/tasks
• /api/chat

Application Layer
• Features (Commands, Queries)
• Tools (TaskTools, ReportingTools, DateTimeTools)
• MediatR pipelines

Domain Layer
• Entities, Enums, Value Objects

Infrastructure Layer
• EF Core 10
• PostgreSQL
• Repositories

Agents Layer
• DevTaskPlanner (AI Agent)
• Function invocation pipeline


The AI agent processes natural-language input, infers intent, selects the appropriate backend tool, and executes backend C# code deterministically.
## 4. Folder Structure

    src/
     ├─ DevTaskOrchestrator.Api/
     │   ├─ Features/
     │   ├─ Program.cs
     │   └─ appsettings.json
     │
     ├─ DevTaskOrchestrator.Application/
     │   ├─ Features/
     │   ├─ Tools/
     │   ├─ Contracts/
     │   └─ DependencyInjection.cs
     │
     ├─ DevTaskOrchestrator.Domain/
     │   ├─ TaskItem.cs
     │   ├─ TaskPriority.cs
     │   └─ TaskTag.cs
     │
     ├─ DevTaskOrchestrator.Infrastructure/
     │   ├─ DevTaskDbContext.cs
     │   ├─ EfCoreTaskRepository.cs
     │   └─ Migrations/
     │
     └─ DevTaskOrchestrator.Agents/
         ├─ DevTaskPlanner.cs
         ├─ Configuration/
         └─ Extensions/


## 5. Technology Stack

The project uses a modern and production-grade backend technology stack:

- .NET 10  
- Carter for minimal and fast API routing  
- MediatR for CQRS and request handling pipeline  
- Entity Framework Core 10 for data access  
- PostgreSQL as the primary relational database  
- Mapster for lightweight object mapping  
- Microsoft.Extensions.AI for model-agnostic AI integration  
- Microsoft.Extensions.AI.OpenAI for OpenAI chat model support  
- Vertical Slice Architecture for feature-based modularity  
- Domain-driven design principles for clear separation of concerns

## 6. Installation and Setup

### Requirements
To run the project locally, ensure the following are installed:

- .NET 10 SDK  
- PostgreSQL (local or containerized)  
- OpenAI API Key  
- Docker (optional, for database setup)

---

### Clone the Repository

    git clone https://github.com/Moongazing/orchestrate-devtasks.git
    cd orchestrate-devtasks

---

### Start PostgreSQL (Optional via Docker)

    docker run --name devtasks-db ^
      -e POSTGRES_PASSWORD=devtasks ^
      -e POSTGRES_USER=devtasks ^
      -e POSTGRES_DB=devtasks ^
      -p 5432:5432 ^
      -d postgres

On Linux/macOS replace `^` with `\`.

---

### Apply Database Migrations

    dotnet ef database update --project src/DevTaskOrchestrator.Infrastructure

---

### Run the API

    dotnet run --project src/DevTaskOrchestrator.Api


## 7. Configuration

The application requires two main configuration sections:

1. OpenAI settings (for AI agent interaction)  
2. PostgreSQL connection string (for EF Core)

These are defined in `appsettings.json`:

{
"OpenAI": {
"ApiKey": "your-api-key",
"Model": "gpt-4o-mini"
},

"Database": {
"ConnectionString": "Host=localhost;Port=5432;Database=devtasks;Username=devtasks;Password=devtasks"
}
}


### Environment Variables (Optional)

You may override settings using environment variables:

- `OPENAI__APIKEY`
- `OPENAI__MODEL`
- `DATABASE__CONNECTIONSTRING`

This is recommended for production deployments.

## 8. API Endpoints

The system exposes a clean HTTP API for interacting with tasks and the AI agent.

---

### Create Task
Create a new task in a workspace.

    POST /api/tasks
    {
      "workspace": "Planovo",
      "title": "Refactor subscription module",
      "priority": "High",
      "dueDate": "2025-01-15"
    }

---

### List Tasks
List tasks by workspace.

    GET /api/tasks?workspace=Planovo

---

### Get Task by ID

    GET /api/tasks/{id}

---

### Complete Task

    POST /api/tasks/{id}/complete

---

### AI Chat Interface
Send a natural-language request to the AI planner agent.

    POST /api/chat
    {
      "message": "Create a high priority task for Planovo and summarize today's progress.",
      "workspace": "Planovo",
      "userId": "tunahan"
    }

The agent interprets user intent and invokes backend tools via function calling.
## 9. AI Agent Workflow

The AI agent acts as a natural-language orchestrator.  
When a user sends a message, the agent performs the following steps:

1. Parses the natural-language input  
2. Determines the underlying intent (create, list, complete, summarize, etc.)  
3. Selects the appropriate backend tool  
4. Executes the corresponding C# method  
5. Returns a structured, deterministic response  

The agent does **not**:
- Invent task IDs  
- Bypass business rules  
- Modify data directly  
- Produce synthetic objects  

All authority stays in the backend tools, ensuring predictable and safe behavior.

### Supported Operations

The agent understands and triggers:

- Task creation  
- Task listing  
- Fetching a single task  
- Completing tasks  
- Daily/weekly summary generation  
- Date/time queries  

Each operation corresponds to a backend method that the AI can call.

Example workflow:

User:
> “Create a high priority task for tomorrow in the Planovo workspace.”

Agent:
- Detects “create task”
- Calls `CreateTaskAsync`
- Returns the created task

User:
> “Give me today’s completed work summary.”

Agent:
- Detects “summary”
- Calls `GenerateDailySummaryAsync`
- Returns a markdown-style report

## 10. Tool Calling Architecture

The system uses Microsoft.Extensions.AI to expose backend C# methods as callable “tools” for the AI agent.  
This allows the model to interpret natural-language instructions and invoke strongly typed backend functions.

### Registered Tools

The following functions are made available to the agent:

- CreateTaskAsync  
- ListTasksAsync  
- GetTaskAsync  
- CompleteTaskAsync  
- GetCurrentTimeAsync  
- GenerateDailySummaryAsync  

These are registered using `AIFunctionFactory.Create(...)`:

AIFunctionFactory.Create(_taskTools.CreateTaskAsync)
AIFunctionFactory.Create(_taskTools.ListTasksAsync)
AIFunctionFactory.Create(_taskTools.GetTaskAsync)
AIFunctionFactory.Create(_taskTools.CompleteTaskAsync)
AIFunctionFactory.Create(_dateTimeTools.GetCurrentTimeAsync)
AIFunctionFactory.Create(_reportingTools.GenerateDailySummaryAsync)



### Runtime Flow

1. User sends a natural-language request  
2. The model analyzes intent  
3. The model emits a function call (tool call)  
4. The backend executes the corresponding C# method  
5. The method returns a structured result  
6. The agent formats a human-readable response  

### Why Tool Calling?

Tool calling ensures:

- Predictable output  
- Deterministic backend logic  
- No hallucinated task IDs  
- Cleaner separation between AI reasoning and business rules  
- Easy testability  

The agent becomes a *controller*, but never a *source of truth* — the backend remains authoritative.

