import { Component, input, output } from '@angular/core';
import { Course } from '../../models/course.model';
import { StatusBadge } from '../status-badge/status-badge';

@Component({
  selector: 'app-course-card',
  imports: [StatusBadge],
  templateUrl: './course-card.html',
  styleUrl: './course-card.css',
})
export class CourseCard {
  readonly course = input.required<Course>();
  readonly selected = input(false);
  readonly selectCourse = output<Course>();

  protected formattedId(id: number): string {
    return id.toString().padStart(2, '0');
  }
}
