import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { NotificationService } from '../../../../shared/services/notification.service';
import { StatusBadge } from '../../components/status-badge/status-badge';
import { CourseService } from '../../data-access/course.service';
import { SaveCourseRequest } from '../../models/course.model';

@Component({
  selector: 'app-course-form-page',
  imports: [ReactiveFormsModule, RouterLink, StatusBadge],
  templateUrl: './course-form-page.html',
  styleUrl: './course-form-page.css',
})
export class CourseFormPage {
  private readonly formBuilder = inject(FormBuilder);
  private readonly courseService = inject(CourseService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly notification = inject(NotificationService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly courseId = signal<number | null>(null);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly loadError = signal(false);
  protected readonly isEditing = computed(() => this.courseId() !== null);

  protected readonly form = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    teacher: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    isActive: [true],
  });

  constructor() {
    const idParameter = this.route.snapshot.paramMap.get('id');
    if (idParameter) {
      const id = Number(idParameter);
      if (!Number.isInteger(id) || id <= 0) {
        this.router.navigate(['/courses']);
        return;
      }
      this.courseId.set(id);
      this.loadCourse(id);
    }
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request: SaveCourseRequest = this.form.getRawValue();
    const id = this.courseId();
    const operation = id === null
      ? this.courseService.create(request)
      : this.courseService.update(id, request);

    this.saving.set(true);
    operation
      .pipe(
        finalize(() => this.saving.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.notification.show(id === null ? 'Curso guardado correctamente' : 'Curso actualizado correctamente');
          this.router.navigate(['/courses']);
        },
        error: () => this.notification.show('No se pudo guardar el curso', 'error'),
      });
  }

  private loadCourse(id: number): void {
    this.loading.set(true);
    this.courseService
      .getById(id)
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (course) => this.form.setValue({
          name: course.name,
          teacher: course.teacher,
          isActive: course.isActive,
        }),
        error: () => this.loadError.set(true),
      });
  }

  protected fieldHasError(field: 'name' | 'teacher'): boolean {
    const control = this.form.controls[field];
    return control.invalid && (control.touched || control.dirty);
  }

  protected previewId(): string {
    return (this.courseId() ?? 7).toString().padStart(2, '0');
  }
}
