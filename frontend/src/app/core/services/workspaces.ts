import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import {
  AddWorkspaceMemberRequest,
  CreateWorkspaceRequest,
  WorkspaceDetailResponse,
  WorkspaceMemberResponse,
  WorkspaceResponse,
} from '../models/workspace.models';

@Service()
export class Workspaces {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/Workspaces';

  getMine(): Observable<ApiResponse<WorkspaceResponse[]>> {
    return this.http.get<ApiResponse<WorkspaceResponse[]>>(this.baseUrl);
  }

  create(request: CreateWorkspaceRequest): Observable<ApiResponse<WorkspaceResponse>> {
    return this.http.post<ApiResponse<WorkspaceResponse>>(this.baseUrl, request);
  }

  getById(workspaceId: string): Observable<ApiResponse<WorkspaceDetailResponse>> {
    return this.http.get<ApiResponse<WorkspaceDetailResponse>>(`${this.baseUrl}/${workspaceId}`);
  }

  getMembers(workspaceId: string): Observable<ApiResponse<WorkspaceMemberResponse[]>> {
    return this.http.get<ApiResponse<WorkspaceMemberResponse[]>>(`${this.baseUrl}/${workspaceId}/members`);
  }

  addMember(workspaceId: string, request: AddWorkspaceMemberRequest): Observable<ApiResponse<WorkspaceMemberResponse>> {
    return this.http.post<ApiResponse<WorkspaceMemberResponse>>(`${this.baseUrl}/${workspaceId}/members`, request);
  }

  removeMember(workspaceId: string, userId: string): Observable<ApiResponse> {
    return this.http.delete<ApiResponse>(`${this.baseUrl}/${workspaceId}/members/${userId}`);
  }
}
