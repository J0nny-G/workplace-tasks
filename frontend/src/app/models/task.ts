export type TaskStatus = 'Pending' | 'InProgress' | 'Done';

export interface TaskItem {
  id: string;
  title: string;
  description?: string | null;
  status: TaskStatus;
  createdByUserId: string;
  createdAt: string;
  updatedAt: string;
}
