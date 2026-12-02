import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { guestGuard } from './core/guards/guest-guard';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { Home } from './features/home/home';
import { Profile } from './features/profile/profile';


export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login , canActivate: [guestGuard]},
  { path: 'register', component: Register ,canActivate: [guestGuard]},
  { path: 'profile', component: Profile, canActivate: [authGuard] },
  { path: '**', redirectTo: '' },
];
