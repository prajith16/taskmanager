# Task Manager MCP Server - Client Configuration

## Standalone MCP Server

A standalone MCP (Model Context Protocol) server has been created that can be used by MCP clients like Claude Desktop, ChatGPT, or other AI assistants.

## Project Structure

- **TaskManager.McpServer** - Standalone console application that implements MCP protocol
- Uses stdio (standard input/output) for communication with MCP clients
- Connects to the same SQLite database as the main API

## Available Tools for MCP Clients

### 1. **complete_task** ⭐

Mark a task as complete - sets `IsComplete` to `true` and updates `CompletedDateTime` to current UTC time.

**Input:**

```json
{
  "taskId": 1
}
```

**Output:**

```json
{
  "content": [
    {
      "type": "text",
      "text": "Task 1 marked as complete. IsComplete: True, CompletedDateTime: 2025-10-20T12:30:00Z"
    }
  ]
}
```

### 2. **get_all_tasks**

Get all tasks from the task manager.

### 3. **get_incomplete_tasks**

Get all tasks that are not yet completed.

### 4. **get_completed_tasks**

Get all tasks that have been completed.

### 5. **create_task**

Create a new task with description and optional isActive flag.

## Configuration for Claude Desktop

Add this to your Claude Desktop configuration file:

**macOS:** `~/Library/Application Support/Claude/claude_desktop_config.json`

```json
{
  "mcpServers": {
    "taskmanager": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/Users/prajith/Documents/Sandbox/DotNet/c#-sdk/simpletask/TaskManager.McpServer/TaskManager.McpServer.csproj"
      ]
    }
  }
}
```

**Or use the compiled executable:**

```json
{
  "mcpServers": {
    "taskmanager": {
      "command": "/Users/prajith/Documents/Sandbox/DotNet/c#-sdk/simpletask/TaskManager.McpServer/bin/Debug/net8.0/TaskManager.McpServer",
      "args": []
    }
  }
}
```

## Running the MCP Server

### Method 1: Using dotnet run

```bash
cd /Users/prajith/Documents/Sandbox/DotNet/c#-sdk/simpletask/TaskManager.McpServer
dotnet run
```

### Method 2: Using compiled executable

```bash
cd /Users/prajith/Documents/Sandbox/DotNet/c#-sdk/simpletask/TaskManager.McpServer
dotnet build
./bin/Debug/net8.0/TaskManager.McpServer
```

### Method 3: Publish as self-contained executable

```bash
cd /Users/prajith/Documents/Sandbox/DotNet/c#-sdk/simpletask/TaskManager.McpServer
dotnet publish -c Release -r osx-arm64 --self-contained
./bin/Release/net8.0/osx-arm64/publish/TaskManager.McpServer
```

## Testing the MCP Server

The server uses stdio for communication. You can test it manually:

```bash
cd /Users/prajith/Documents/Sandbox/DotNet/c#-sdk/simpletask/TaskManager.McpServer
dotnet run
```

Then type:

```
tools/list
```

Or complete a task:

```
{"tool": "complete_task", "taskId": 3}
```

## Using with Claude Desktop

1. Install Claude Desktop (if not already installed)
2. Add the configuration above to `claude_desktop_config.json`
3. Restart Claude Desktop
4. In a conversation, Claude will now have access to your task manager tools
5. Try prompts like:
   - "Show me all my incomplete tasks"
   - "Mark task 3 as complete"
   - "What tasks have I finished?"

## How Complete Task Works

When you ask Claude (or any MCP client) to complete a task:

1. **Client Request:** "Mark task 5 as complete"
2. **MCP Client** calls `complete_task` tool with `{"taskId": 5}`
3. **MCP Server** receives the request via stdio
4. **TaskService** executes:
   - Retrieves task with ID 5 from database
   - Sets `task.IsComplete = true`
   - Sets `task.CompletedDateTime = DateTime.UtcNow`
   - Saves changes to SQLite database
5. **Response** returned: "Task 5 marked as complete. IsComplete: True, CompletedDateTime: 2025-10-20T..."
6. **Claude** confirms to user: "I've marked task 5 as complete!"

## Database Location

The MCP server uses the same SQLite database as the Web API:

- Default: `taskmanager.db` in the McpServer directory
- You can specify a different path as a command-line argument

## Logging

Logs are written to the console (stderr) and include:

- Server startup
- Received requests
- Sent responses
- Any errors

## Example Usage in Claude Desktop

**User:** "What tasks do I need to complete?"

**Claude:** Uses `get_incomplete_tasks` tool and shows you the list.

**User:** "Mark task 2 as done"

**Claude:** Uses `complete_task` tool with taskId: 2, confirms completion with timestamp.

**User:** "Show me what I've completed today"

**Claude:** Uses `get_completed_tasks` tool and filters by today's date.
