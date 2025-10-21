import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface McpTool {
  name: string;
  description: string;
  inputSchema: {
    type: string;
    properties: Record<string, any>;
    required?: string[];
  };
}

export interface McpToolsResponse {
  tools: McpTool[];
}

export interface McpCallToolRequest {
  name: string;
  arguments: Record<string, any>;
}

export interface McpCallToolResponse {
  content: Array<{
    type: string;
    text: string;
  }>;
  error?: string;
}

@Injectable({
  providedIn: 'root',
})
export class McpClient {
  private apiUrl = '/api/mcp';

  constructor(private http: HttpClient) {}

  /**
   * List all available MCP tools
   */
  listTools(): Observable<McpToolsResponse> {
    return this.http.get<McpToolsResponse>(`${this.apiUrl}/tools`);
  }

  /**
   * Call an MCP tool with arguments
   */
  callTool(request: McpCallToolRequest): Observable<McpCallToolResponse> {
    return this.http.post<McpCallToolResponse>(
      `${this.apiUrl}/call-tool`,
      request
    );
  }

  /**
   * Helper method to get all tasks via MCP
   */
  getAllTasks(): Observable<McpCallToolResponse> {
    return this.callTool({
      name: 'get_all_tasks',
      arguments: {},
    });
  }

  /**
   * Helper method to get incomplete tasks via MCP
   */
  getIncompleteTasks(): Observable<McpCallToolResponse> {
    return this.callTool({
      name: 'get_incomplete_tasks',
      arguments: {},
    });
  }

  /**
   * Helper method to get completed tasks via MCP
   */
  getCompletedTasks(): Observable<McpCallToolResponse> {
    return this.callTool({
      name: 'get_completed_tasks',
      arguments: {},
    });
  }

  /**
   * Helper method to complete a task via MCP
   */
  completeTask(taskId: number): Observable<McpCallToolResponse> {
    return this.callTool({
      name: 'complete_task',
      arguments: { taskId },
    });
  }

  /**
   * Helper method to create a task via MCP
   */
  createTask(
    taskDescription: string,
    isActive: boolean = true
  ): Observable<McpCallToolResponse> {
    return this.callTool({
      name: 'create_task',
      arguments: { taskDescription, isActive },
    });
  }
}
