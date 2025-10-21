import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { McpClient, McpTool } from '../../services/mcp-client';

interface TaskItem {
  taskId: number;
  task: string;
  isActive?: boolean;
  isComplete?: boolean;
  completedDateTime?: string;
}

interface ChatMessage {
  role: 'user' | 'assistant' | 'system';
  content: string;
  timestamp: Date;
  messageType?: 'text' | 'tasks';
  tasks?: TaskItem[];
  tasksTitle?: string;
}

@Component({
  selector: 'app-chat-widget',
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
  ],
  templateUrl: './chat-widget.html',
  styleUrl: './chat-widget.css',
})
export class ChatWidgetComponent implements OnInit {
  messages: ChatMessage[] = [];
  userInput: string = '';
  isLoading: boolean = false;
  availableTools: McpTool[] = [];
  isMinimized: boolean = false;

  constructor(private mcpClient: McpClient) {}

  ngOnInit(): void {
    this.addSystemMessage(
      'Welcome! I can help you manage tasks using MCP tools.'
    );
    this.loadAvailableTools();
  }

  loadAvailableTools(): void {
    this.mcpClient.listTools().subscribe({
      next: (response) => {
        this.availableTools = response.tools;
        this.addSystemMessage(
          `Available tools: ${this.availableTools
            .map((t) => t.name)
            .join(', ')}`
        );
      },
      error: (err) => {
        console.error('Error loading tools:', err);
        this.addSystemMessage(
          'Note: MCP server connection not available. Using direct API.'
        );
      },
    });
  }

  sendMessage(): void {
    if (!this.userInput.trim() || this.isLoading) return;

    const message = this.userInput.trim();
    this.addUserMessage(message);
    this.userInput = '';
    this.isLoading = true;

    // Parse user intent and call appropriate MCP tool
    this.processUserIntent(message);
  }

  processUserIntent(message: string): void {
    const lowerMessage = message.toLowerCase();

    if (
      lowerMessage.includes('all tasks') ||
      lowerMessage.includes('list tasks') ||
      lowerMessage.includes('show tasks')
    ) {
      this.getAllTasks();
    } else if (
      lowerMessage.includes('incomplete') ||
      lowerMessage.includes('pending')
    ) {
      this.getIncompleteTasks();
    } else if (
      lowerMessage.includes('completed') ||
      lowerMessage.includes('done')
    ) {
      this.getCompletedTasks();
    } else if (lowerMessage.includes('complete task')) {
      // Extract task ID
      const match = message.match(/\d+/);
      if (match) {
        this.completeTask(parseInt(match[0]));
      } else {
        this.addAssistantMessage(
          'Please specify a task ID to complete (e.g., "complete task 5")'
        );
        this.isLoading = false;
      }
    } else if (
      lowerMessage.includes('create') ||
      lowerMessage.includes('add task')
    ) {
      // Extract task description
      const description = message
        .replace(/create|add task|task/gi, '')
        .replace(/[\"\'\']/g, '')
        .trim();
      if (description) {
        this.createTask(description);
      } else {
        this.addAssistantMessage(
          'Please provide a task description (e.g., "create task Buy groceries")'
        );
        this.isLoading = false;
      }
    } else if (
      lowerMessage.includes('help') ||
      lowerMessage === 'what can you do'
    ) {
      this.showHelp();
    } else {
      this.addAssistantMessage(
        'I can help you with:\n- List all tasks\n- Show incomplete tasks\n- Show completed tasks\n- Complete task [id]\n- Create task [description]'
      );
      this.isLoading = false;
    }
  }

  getAllTasks(): void {
    this.mcpClient.getAllTasks().subscribe({
      next: (response) => {
        if (response.error) {
          this.addAssistantMessage(`Error: ${response.error}`);
        } else {
          const tasks = JSON.parse(response.content[0].text);
          this.formatTasksResponse(tasks, 'All Tasks');
        }
        this.isLoading = false;
      },
      error: (err) => {
        this.addAssistantMessage('Error loading tasks from MCP server.');
        this.isLoading = false;
      },
    });
  }

  getIncompleteTasks(): void {
    this.mcpClient.getIncompleteTasks().subscribe({
      next: (response) => {
        if (response.error) {
          this.addAssistantMessage(`Error: ${response.error}`);
        } else {
          const tasks = JSON.parse(response.content[0].text);
          this.formatTasksResponse(tasks, 'Incomplete Tasks');
        }
        this.isLoading = false;
      },
      error: (err) => {
        this.addAssistantMessage('Error loading incomplete tasks.');
        this.isLoading = false;
      },
    });
  }

  getCompletedTasks(): void {
    this.mcpClient.getCompletedTasks().subscribe({
      next: (response) => {
        if (response.error) {
          this.addAssistantMessage(`Error: ${response.error}`);
        } else {
          const tasks = JSON.parse(response.content[0].text);
          this.formatTasksResponse(tasks, 'Completed Tasks');
        }
        this.isLoading = false;
      },
      error: (err) => {
        this.addAssistantMessage('Error loading completed tasks.');
        this.isLoading = false;
      },
    });
  }

  completeTask(taskId: number): void {
    this.mcpClient.completeTask(taskId).subscribe({
      next: (response) => {
        if (response.error) {
          this.addAssistantMessage(`Error: ${response.error}`);
        } else {
          this.addAssistantMessage(response.content[0].text);
        }
        this.isLoading = false;
      },
      error: (err) => {
        this.addAssistantMessage(`Error completing task ${taskId}.`);
        this.isLoading = false;
      },
    });
  }

  createTask(description: string): void {
    this.mcpClient.createTask(description, true).subscribe({
      next: (response) => {
        if (response.error) {
          this.addAssistantMessage(`Error: ${response.error}`);
        } else {
          this.addAssistantMessage(response.content[0].text);
        }
        this.isLoading = false;
      },
      error: (err) => {
        this.addAssistantMessage('Error creating task.');
        this.isLoading = false;
      },
    });
  }

  formatTasksResponse(tasks: any[], title: string): void {
    if (tasks.length === 0) {
      this.addAssistantMessage(`${title}: No tasks found.`);
      return;
    }

    // Add interactive task message
    this.messages.push({
      role: 'assistant',
      content: '',
      timestamp: new Date(),
      messageType: 'tasks',
      tasks: tasks as TaskItem[],
      tasksTitle: `${title} (${tasks.length})`,
    });
    this.scrollToBottom();
  }

  showHelp(): void {
    const help = `I can help you manage tasks using these commands:

📋 List Commands:
• "show all tasks" - Display all tasks
• "show incomplete tasks" - Display pending tasks
• "show completed tasks" - Display completed tasks

✅ Action Commands:
• "complete task [id]" - Mark a task as complete
• "create task [description]" - Add a new task

Available MCP Tools:
${this.availableTools.map((t) => `• ${t.name}: ${t.description}`).join('\n')}`;

    this.addAssistantMessage(help);
    this.isLoading = false;
  }

  addUserMessage(content: string): void {
    this.messages.push({
      role: 'user',
      content,
      timestamp: new Date(),
    });
    this.scrollToBottom();
  }

  addAssistantMessage(content: string): void {
    this.messages.push({
      role: 'assistant',
      content,
      timestamp: new Date(),
    });
    this.scrollToBottom();
  }

  addSystemMessage(content: string): void {
    this.messages.push({
      role: 'system',
      content,
      timestamp: new Date(),
    });
    this.scrollToBottom();
  }

  scrollToBottom(): void {
    setTimeout(() => {
      const chatMessages = document.querySelector('.chat-messages');
      if (chatMessages) {
        chatMessages.scrollTop = chatMessages.scrollHeight;
      }
    }, 100);
  }

  toggleMinimize(): void {
    this.isMinimized = !this.isMinimized;
  }

  clearChat(): void {
    this.messages = [];
    this.addSystemMessage('Chat cleared. How can I help you?');
  }

  onCompleteTask(taskId: number): void {
    this.isLoading = true;
    this.completeTask(taskId);
  }
}
