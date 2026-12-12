import { Routes } from '@angular/router';
import { adminGuard } from './auth/admin.guard';
import { authGuard } from './auth/auth.guard';
import { LoginPage } from './pages/login';
import { ToolDetailPage } from './pages/tool-detail';
import { ToolFormPage } from './pages/tool-form';
import { ToolListPage } from './pages/tool-list';

export const routes: Routes = [
  { path: '', redirectTo: 'tools', pathMatch: 'full' },
  { path: 'login', component: LoginPage },
  { path: 'tools', component: ToolListPage, canActivate: [authGuard] },
  { path: 'tools/new', component: ToolFormPage, canActivate: [authGuard, adminGuard] },
  { path: 'tools/:id', component: ToolDetailPage, canActivate: [authGuard] },
  { path: 'tools/:id/edit', component: ToolFormPage, canActivate: [authGuard, adminGuard] },
  { path: '**', redirectTo: 'tools' }
];
