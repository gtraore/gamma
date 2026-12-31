import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageItemDetailComponent,
  PageBasketListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageBasketListComponent,
    data: { breadcrumb: 'Réseaux' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageItemDetailComponent,
    data: { breadcrumb: 'Ajout d\'un réseau' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageItemDetailComponent,
    data: { breadcrumb: 'Réseau' },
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
    PageItemDetailComponent,
    PageBasketListComponent,
  ]
})
export class PageBasketModule { }