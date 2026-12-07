export interface CreateWorkspaceRequest {
  name: string;
  description: string | null;
}

export interface AddWorkspaceMemberRequest {
  email: string;
}

export interface WorkspaceResponse {
  id: string;
  name: string;
  description: string | null;
  myRole: string;
  insertedDate: string;
}

export interface WorkspaceDetailResponse {
  id: string;
  name: string;
  description: string | null;
  myRole: string;
  memberCount: number;
  insertedUser: string;
  insertedDate: string;
}

export interface WorkspaceMemberResponse {
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  joinedDate: string;
}
