# Task Manager MCP Server

## Model Context Protocol (MCP) Integration

This application includes a Model Context Protocol (MCP) server that exposes task management operations as tools that can be called by AI assistants and other MCP clients.

## Available MCP Tools

### 1. **get_all_tasks**

Get all tasks from the task manager.

```json
No parameters required
```

### 2. **get_task_by_id**

Get a specific task by its ID.

```json
{
  "taskId": 1
}
```

### 3. **create_task**

Create a new task.

```json
{
  "taskDescription": "Task description here",
  "isActive": true // optional, default: true
}
```

### 4. **complete_task** ⭐

Mark a task as complete. This tool:

- Sets `IsComplete` to `true`
- Updates `CompletedDateTime` to current UTC time

```json
{
  "taskId": 1
}
```

**Response Example:**

```
Task 1 marked as complete. IsComplete: True, CompletedDateTime: 2025-10-20T12:30:00Z
```

### 5. **update_task**

Update an existing task with all fields.

```json
{
  "taskId": 1,
  "taskDescription": "Updated description",
  "isActive": true,
  "isComplete": false
}
```

### 6. **delete_task**

Delete a task by its ID.

```json
{
  "taskId": 1
}
```

### 7. **get_incomplete_tasks**

Get all incomplete tasks (where `IsComplete = false`).

```json
No parameters required
```

### 8. **get_completed_tasks**

Get all completed tasks (where `IsComplete = true`).

```json
No parameters required
```

## REST API Endpoints for MCP

### Get Available Tools

```http
GET /api/mcp/tools
```

**Response:**

```json
[
  {
    "name": "get_all_tasks",
    "description": "Get all tasks from the task manager",
    "parameters": {}
  },
  {
    "name": "complete_task",
    "description": "Mark a task as complete (sets IsComplete to true and updates CompletedDateTime)",
    "parameters": {
      "taskId": "integer"
    }
  }
  // ... other tools
]
```

### Execute a Tool

```http
POST /api/mcp/tools/{toolName}
Content-Type: application/json

{
  "parameter1": "value1",
  "parameter2": "value2"
}
```

**Example - Complete Task:**

```http
POST /api/mcp/tools/complete_task
Content-Type: application/json

{
  "taskId": 3
}
```

**Response:**

```json
{
  "success": true,
  "toolName": "complete_task",
  "result": "Task 3 marked as complete. IsComplete: True, CompletedDateTime: 2025-10-20T12:30:00Z"
}
```

**Example - Create Task:**

```http
POST /api/mcp/tools/create_task
Content-Type: application/json

{
  "taskDescription": "Deploy to production",
  "isActive": true
}
```

**Response:**

```json
{
  "success": true,
  "toolName": "create_task",
  "result": "Task created successfully with ID: 11"
}
```

## Task Completion Workflow

The `complete_task` action performs the following operations:

1. Retrieves the task by ID from the repository
2. Sets `task.IsComplete = true`
3. Sets `task.CompletedDateTime = DateTime.UtcNow`
4. Updates the task in the database
5. Returns the updated task with confirmation

This ensures that when a task is marked as complete:

- The `IsComplete` flag is set to `true`
- The exact completion timestamp is recorded in `CompletedDateTime`
- The task status is persisted to the SQLite database

## Integration with AI Assistants

The MCP server can be used by AI assistants like Claude Desktop, ChatGPT with custom actions, or any MCP-compatible client to manage tasks through natural language:

**Example AI Interactions:**

- "Show me all my tasks" → calls `get_all_tasks`
- "Mark task 5 as done" → calls `complete_task` with taskId: 5
- "What tasks do I still need to finish?" → calls `get_incomplete_tasks`
- "Create a task to review the PR" → calls `create_task`

## Technical Implementation

- **Package:** ModelContextProtocol (0.4.0-preview.3)
- **Server Class:** `TaskMcpServer`
- **Hosted Service:** `McpHostedService` (runs on application startup)
- **Controller:** `McpController` (exposes REST endpoints)
- **Integration:** Fully integrated with existing TaskService layer

## Logging

The MCP server logs all available tools on startup:

```
MCP Server for Task Management is ready
Available Tools: 8
  - get_all_tasks: Get all tasks from the task manager
  - complete_task: Mark a task as complete (sets IsComplete to true and updates CompletedDateTime)
  ...
```
