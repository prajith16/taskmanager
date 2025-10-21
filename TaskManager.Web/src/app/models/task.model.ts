export interface TaskItem {
  taskId: number;
  task: string;
  isActive: boolean;
  isComplete: boolean;
  completedDateTime?: string | null;
}

export interface CreateTaskRequest {
  task: string;
  isActive: boolean;
}

export interface UpdateTaskRequest {
  taskId: number;
  task: string;
  isActive: boolean;
  isComplete: boolean;
}
