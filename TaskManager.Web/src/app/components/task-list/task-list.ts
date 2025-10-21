import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { TaskService } from '../../services/task';
import { TaskItem } from '../../models/task.model';
import { TaskDialogComponent } from '../task-dialog/task-dialog';

@Component({
  selector: 'app-task-list',
  imports: [
    CommonModule,
    MatTableModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatChipsModule,
    MatTooltipModule,
  ],
  templateUrl: './task-list.html',
  styleUrl: './task-list.css',
})
export class TaskListComponent implements OnInit {
  tasks: TaskItem[] = [];
  displayedColumns: string[] = [
    'task',
    'status',
    'completedDateTime',
    'actions',
  ];

  constructor(private taskService: TaskService, private dialog: MatDialog) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.taskService.getAllTasks().subscribe({
      next: (data) => (this.tasks = data),
      error: (err) => console.error('Error loading tasks:', err),
    });
  }

  openAddDialog(): void {
    const dialogRef = this.dialog.open(TaskDialogComponent, {
      width: '500px',
      data: null,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.taskService.createTask(result).subscribe({
          next: () => this.loadTasks(),
          error: (err) => console.error('Error creating task:', err),
        });
      }
    });
  }

  openEditDialog(task: TaskItem): void {
    const dialogRef = this.dialog.open(TaskDialogComponent, {
      width: '500px',
      data: task,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.taskService.updateTask(task.taskId, result).subscribe({
          next: () => this.loadTasks(),
          error: (err) => console.error('Error updating task:', err),
        });
      }
    });
  }

  completeTask(task: TaskItem): void {
    this.taskService.completeTask(task.taskId).subscribe({
      next: () => this.loadTasks(),
      error: (err) => console.error('Error completing task:', err),
    });
  }

  deleteTask(task: TaskItem): void {
    if (confirm(`Are you sure you want to delete "${task.task}"?`)) {
      this.taskService.deleteTask(task.taskId).subscribe({
        next: () => this.loadTasks(),
        error: (err) => console.error('Error deleting task:', err),
      });
    }
  }
}
