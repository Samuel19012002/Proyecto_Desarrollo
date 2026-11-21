import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../../../core/config/api-url.token';
import { Course, SaveCourseRequest } from '../models/course.model';

@Injectable({ providedIn: 'root' })
export class CourseService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = `${inject(API_URL)}/cursos`;

  getAll(search = ''): Observable<Course[]> {
    const params = search.trim() ? new HttpParams().set('search', search.trim()) : undefined;
    return this.http.get<Course[]>(this.endpoint, { params });
  }

  getById(id: number): Observable<Course> {
    return this.http.get<Course>(`${this.endpoint}/${id}`);
  }

  create(request: SaveCourseRequest): Observable<Course> {
    return this.http.post<Course>(this.endpoint, request);
  }

  update(id: number, request: SaveCourseRequest): Observable<Course> {
    return this.http.put<Course>(`${this.endpoint}/${id}`, request);
  }

  updateStatus(id: number, isActive: boolean): Observable<Course> {
    return this.http.patch<Course>(`${this.endpoint}/${id}/estado`, { isActive });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.endpoint}/${id}`);
  }
}
