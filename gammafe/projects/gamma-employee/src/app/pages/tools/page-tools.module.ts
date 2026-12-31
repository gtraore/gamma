import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageToolDetailComponent,
  PageToolsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageToolsListComponent,
    data: { breadcrumb: 'Gestion des outils' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageToolDetailComponent,
    data: { breadcrumb: 'Ajout d\'un outil' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageToolDetailComponent,
    data: { breadcrumb: 'Outil' },
  },
];

@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(routes),
    FormsModule,
    ReactiveFormsModule,
    SharedModule
  ],
  declarations: [
    PageToolDetailComponent,
    PageToolsListComponent,
  ]
})
export class PageToolsModule { }