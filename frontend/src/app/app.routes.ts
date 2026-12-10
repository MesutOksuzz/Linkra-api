import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { guestGuard } from './core/guards/guest-guard';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { Home } from './features/home/home';
import { Profile } from './features/profile/profile';
import { ProjectDetail } from './features/projects/project-detail/project-detail';
import { WorkspaceDetail } from './features/workspaces/workspace-detail/workspace-detail';
import { WorkspaceList } from './features/workspaces/workspace-list/workspace-list';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login , canActivate: [guestGuard]},
  { path: 'register', component: Register ,canActivate: [guestGuard]},
  { path: 'profile', component: Profile, canActivate: [authGuard] },
  { path: 'workspaces', component: WorkspaceList, canActivate: [authGuard] },
  { path: 'workspaces/:id', component: WorkspaceDetail, canActivate: [authGuard] },
  { path: 'projects/:id', component: ProjectDetail, canActivate: [authGuard] },
  { path: '**', redirectTo: '' },
];
