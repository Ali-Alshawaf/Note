import { authGuard, permissionGuard } from '@abp/ng.core';
import { Routes } from '@angular/router';
export const APP_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./home/home.component').then(c => c.HomeComponent),
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(c => c.createRoutes()),
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(c => c.createRoutes()),
  },
  {
    path: 'tenant-management',
    loadChildren: () => import('@abp/ng.tenant-management').then(c => c.createRoutes()),
  },
  {
    path: 'setting-management',
    loadChildren: () => import('@abp/ng.setting-management').then(c => c.createRoutes()),
  },
  {
    path: 'notes/:id',
    title: '::NoteDetails',
    loadComponent: () => import('./note/note-detail.component').then(c => c.NoteDetailComponent),
    canActivate: [authGuard, permissionGuard],
  },
  {
    path: 'notes',
    title: '::Menu:Notes',
    loadComponent: () => import('./note/note.component').then(c => c.NoteComponent),
    canActivate: [authGuard, permissionGuard],
  },
];
