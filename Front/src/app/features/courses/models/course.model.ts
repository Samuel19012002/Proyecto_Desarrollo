export interface Course {
  id: number;
  name: string;
  teacher: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export type SaveCourseRequest = Pick<Course, 'name' | 'teacher' | 'isActive'>;
