import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { ConfirmDialog } from '../../../../shared/ui/confirm-dialog/confirm-dialog';
import { NotificationService } from '../../../../shared/services/notification.service';
import { CourseCard } from '../../components/course-card/course-card';
import { CourseDetail } from '../../components/course-detail/course-detail';
import { CourseService } from '../../data-access/course.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-course-list-page',
  imports: [FormsModule, CourseCard, CourseDetail, ConfirmDialog],
  templateUrl: './course-list-page.html',
  styleUrl: './course-list-page.css',
})
export class CourseListPage {
  private readonly courseService = inject(CourseService);
  private readonly notification = inject(NotificationService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly courses = signal<Course[]>([]);
  protected readonly selectedCourse = signal<Course | null>(null);
  protected readonly courseToDelete = signal<Course | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected searchTerm = '';

  constructor() {
    this.loadCourses();
  }

  protected search(): void {
    this.loadCourses(this.searchTerm);
  }

  protected select(course: Course): void {
    this.selectedCourse.set(course);
  }

  protected toggleStatus(course: Course): void {
    this.courseService
      .updateStatus(course.id, !course.isActive)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.courses.update((courses) => courses.map((item) => (item.id === updated.id ? updated : item)));
          this.selectedCourse.set(updated);
          this.notification.show(`Curso ${updated.isActive ? 'activado' : 'desactivado'} correctamente`);
        },
        error: () => this.notification.show('No se pudo cambiar el estado del curso', 'error'),
      });
  }

  protected confirmDelete(): void {
    const course = this.courseToDelete();
    if (!course) return;

    this.courseService
      .delete(course.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.courseToDelete.set(null);
          this.selectedCourse.set(null);
          this.notification.show('Curso eliminado correctamente');
          this.loadCourses(this.searchTerm);
        },
        error: () => this.notification.show('No se pudo eliminar el curso', 'error'),
      });
  }

  private loadCourses(search = ''): void {
    this.loading.set(true);
    this.error.set(false);
    this.courseService
      .getAll(search)
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (courses) => {
          this.courses.set(courses);
          const selected = this.selectedCourse();
          if (selected) {
            this.selectedCourse.set(courses.find((course) => course.id === selected.id) ?? null);
          }
        },
        error: () => this.error.set(true),
      });
  }
}
