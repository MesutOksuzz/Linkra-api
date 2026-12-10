export interface CreateProjectRequest {
  name: string;
  code: string;
  description: string | null;
}

export interface UpdateProjectRequest {
  name: string;
  code: string;
  description: string | null;
}

export interface ProjectResponse {
  id: string;
  workspaceId: string;
  name: string;
  code: string;
  description: string | null;
  insertedDate: string;
}

export interface ProjectDetailResponse {
  id: string;
  workspaceId: string;
  workspaceName: string;
  name: string;
  code: string;
  description: string | null;
  myRole: string;
  insertedUser: string;
  insertedDate: string;
  updatedDate: string | null;
}
