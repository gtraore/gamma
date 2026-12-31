import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PagePromotionDetailComponent,
  PagePromotionsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PagePromotionsListComponent,
    data: { breadcrumb: 'Gestion des promotions' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PagePromotionDetailComponent,
    data: { breadcrumb: 'Ajout d\'une promotion' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PagePromotionDetailComponent,
    data: { breadcrumb: 'Promotion' },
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
    PagePromotionDetailComponent,
    PagePromotionsListComponent,
  ]
})
export class PagePromotionsModule { }