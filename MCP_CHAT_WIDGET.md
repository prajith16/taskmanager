# MCP Chat Widget

A conversational chat interface for managing tasks through the Model Context Protocol (MCP) server.

## Features

- **Conversational UI**: Natural language interface for task management
- **Real-time Communication**: Direct integration with MCP server endpoints
- **Quick Actions**: Pre-defined chips for common operations
- **Message History**: Persistent chat history during session
- **Minimizable**: Floating widget that can be minimized to save space
- **Material Design**: Beautiful UI with Angular Material components

## Available Commands

### List Commands

- `"show all tasks"` - Display all tasks
- `"show incomplete tasks"` - Display pending tasks
- `"show completed tasks"` - Display completed tasks

### Action Commands

- `"complete task [id]"` - Mark a task as complete (e.g., "complete task 5")
- `"create task [description]"` - Add a new task (e.g., "create task Buy groceries")
- `"help"` - Show available commands

## MCP Tools Integration

The chat widget communicates with the following MCP tools:

1. **get_all_tasks** - Retrieves all tasks with full details
2. **get_incomplete_tasks** - Filters and shows only pending tasks
3. **get_completed_tasks** - Shows tasks that have been completed
4. **complete_task** - Marks a specific task as complete by ID
5. **create_task** - Creates a new task with description and active status

## Architecture

### Frontend (Angular)

- **ChatWidgetComponent** (`/src/app/components/chat-widget/`)
  - Main chat interface component
  - Message rendering and user input handling
  - Intent parsing and command processing
- **McpClient Service** (`/src/app/services/mcp-client.ts`)
  - HTTP client for MCP endpoints
  - Type-safe interfaces for requests/responses
  - Helper methods for each MCP tool

### Backend (ASP.NET Core)

- **McpController** (`/TaskManager.Api/Controllers/McpController.cs`)
  - `GET /api/mcp/tools` - Lists available MCP tools
  - `POST /api/mcp/call-tool` - Executes MCP tool with arguments
  - Formats responses in MCP protocol format

## Usage

1. Click the chat widget in the bottom-right corner
2. Type natural language commands or click quick action chips
3. View formatted task responses with status indicators
4. Use the clear button to reset conversation
5. Minimize when not in use

## Response Format

Tasks are displayed with emoji indicators:

- 🔹 Task bullet point
- ✅ Active status
- ⛔ Inactive status
- ✔️ Complete
- ⏳ Pending

## Technical Details

### Message Types

- **User**: Commands entered by the user (pink background)
- **Assistant**: MCP tool responses (white background)
- **System**: Status messages and notifications (gray background)

### Communication Flow

```
User Input → ChatWidget → McpClient → McpController → TaskService → Database
                                                           ↓
User Display ← ChatWidget ← McpClient ← McpController ← Task Data
```

### Proxy Configuration

The Angular app proxies `/api` requests to the ASP.NET Core backend at `http://localhost:5150`.

## Error Handling

- Connection errors fallback gracefully
- Invalid commands show helpful error messages
- Missing parameters prompt for required information
- API errors are logged and displayed to user
