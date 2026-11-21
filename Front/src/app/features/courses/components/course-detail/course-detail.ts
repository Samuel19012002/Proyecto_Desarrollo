import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Course } from '../../models/course.model';
import { StatusBadge } from '../status-badge/status-badge';

@Component({
  selector: 'app-course-detail',
  imports: [RouterLink, StatusBadge],
  templateUrl: './course-detail.html',
  styleUrl: './course-detail.css',
})
export class CourseDetail {
  readonly course = input.required<Course>();
  readonly closeDetail = output<void>();
  readonly changeStatus = output<Course>();
  readonly deleteCourse = output<Course>();

  protected formattedId(id: number): string {
    return id.toString().padStart(2, '0');
  }
}
