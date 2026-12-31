import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageProductDetailComponent,
  PageProductsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageProductsListComponent,
    data: { breadcrumb: 'Gestion des produits' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageProductDetailComponent,
    data: { breadcrumb: 'Ajout d\'un produit' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageProductDetailComponent,
    data: { breadcrumb: 'Produit' },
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
    PageProductDetailComponent,
    PageProductsListComponent,
  ]
})
export class PageProductsModule { }