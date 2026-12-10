import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import {
  CreateProjectRequest,
  ProjectDetailResponse,
  ProjectResponse,
  UpdateProjectRequest,
} from '../models/project.models';

@Service()
export class Projects {
  private readonly http = inject(HttpClient);

  getByWorkspace(workspaceId: string): Observable<ApiResponse<ProjectResponse[]>> {
    return this.http.get<ApiResponse<ProjectResponse[]>>(`/api/Workspaces/${workspaceId}/projects`);
  }

  create(workspaceId: string, request: CreateProjectRequest): Observable<ApiResponse<ProjectResponse>> {
    return this.http.post<ApiResponse<ProjectResponse>>(`/api/Workspaces/${workspaceId}/projects`, request);
  }

  getById(projectId: string): Observable<ApiResponse<ProjectDetailResponse>> {
    return this.http.get<ApiResponse<ProjectDetailResponse>>(`/api/Projects/${projectId}`);
  }

  update(projectId: string, request: UpdateProjectRequest): Observable<ApiResponse<ProjectDetailResponse>> {
    return this.http.put<ApiResponse<ProjectDetailResponse>>(`/api/Projects/${projectId}`, request);
  }
}
