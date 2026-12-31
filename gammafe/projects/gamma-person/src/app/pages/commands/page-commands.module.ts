import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageCommandDetailComponent,
  PageCommandsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageCommandsListComponent,
    data: { breadcrumb: 'Commandes' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageCommandDetailComponent,
    data: { breadcrumb: 'Ajout d\'une commande' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageCommandDetailComponent,
    data: { breadcrumb: 'Commande' },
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
    PageCommandDetailComponent,
    PageCommandsListComponent,
  ]
})
export class PageCommandsModule { }