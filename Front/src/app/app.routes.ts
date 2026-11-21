import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'courses' },
  {
    path: 'courses',
    loadComponent: () =>
      import('./features/courses/pages/course-list-page/course-list-page').then(
        (component) => component.CourseListPage,
      ),
    title: 'Cursos | NODO',
  },
  {
    path: 'courses/new',
    loadComponent: () =>
      import('./features/courses/pages/course-form-page/course-form-page').then(
        (component) => component.CourseFormPage,
      ),
    title: 'Nuevo curso | NODO',
  },
  {
    path: 'courses/:id/edit',
    loadComponent: () =>
      import('./features/courses/pages/course-form-page/course-form-page').then(
        (component) => component.CourseFormPage,
      ),
    title: 'Editar curso | NODO',
  },
  { path: '**', redirectTo: 'courses' },
];
