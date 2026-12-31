import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageDishDetailComponent,
  PageDishesListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageDishesListComponent,
    data: { breadcrumb: 'Gestion des plats' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageDishDetailComponent,
    data: { breadcrumb: 'Ajout d\'un plat' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageDishDetailComponent,
    data: { breadcrumb: 'Plat' },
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
    PageDishDetailComponent,
    PageDishesListComponent,
  ]
})
export class PageDishesModule { }