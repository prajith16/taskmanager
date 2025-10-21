# Task Manager API - AI Integration

## OpenAI Configuration

To use the AI features, you need to configure your OpenAI API key:

### Method 1: Environment Variable (Recommended for Development)

```bash
export OpenAI__ApiKey="your-openai-api-key"
dotnet run
```

### Method 2: User Secrets (Recommended for Development)

```bash
cd TaskManager.Api
dotnet user-secrets init
dotnet user-secrets set "OpenAI:ApiKey" "your-openai-api-key"
```

### Method 3: appsettings.Development.json

Update the `appsettings.Development.json` file with your actual API key:

```json
{
  "OpenAI": {
    "ApiKey": "sk-your-actual-api-key",
    "ModelId": "gpt-4o-mini"
  }
}
```

**Note:** Never commit your API key to source control!

## AI Endpoints

### 1. Simple Chat (without function calling)

```http
POST /api/ai/chat
Content-Type: application/json

{
  "message": "Hello, what can you help me with?"
}
```

### 2. Chat with Tools (with automatic function calling)

```http
POST /api/ai/chat-with-tools
Content-Type: application/json

{
  "message": "Show me all my incomplete tasks"
}
```

## Available AI Functions (Tools)

The AI can automatically call these functions when using the `/api/ai/chat-with-tools` endpoint:

1. **GetAllTasks** - Get all tasks from the task manager
2. **GetTaskById** - Get a specific task by its ID
3. **CreateTask** - Create a new task
4. **UpdateTask** - Update an existing task
5. **DeleteTask** - Delete a task by its ID
6. **CompleteTask** - Mark a task as complete
7. **GetIncompleteTasks** - Get all incomplete tasks
8. **GetCompletedTasks** - Get all completed tasks

## Example Prompts

Try these prompts with the `/api/ai/chat-with-tools` endpoint:

- "Show me all my tasks"
- "What tasks do I have left to complete?"
- "Create a new task: Deploy to production"
- "Mark task 3 as complete"
- "What tasks have I completed today?"
- "Delete task 5"
- "Update task 2 to say 'Review all pull requests'"

## Architecture

- **AIService** - Main service that handles AI interactions
- **TaskPlugin** - Plugin that exposes task management functions to the AI
- **AIController** - REST API endpoints for AI chat
- **Semantic Kernel** - Microsoft's SDK for integrating AI with your application
