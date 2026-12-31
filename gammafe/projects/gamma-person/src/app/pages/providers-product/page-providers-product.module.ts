import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageProviderProductDetailComponent,
  PageProvidersProductListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageProvidersProductListComponent,
    data: { breadcrumb: 'Fournisseurs' },
    pathMatch: 'full' as const
  },
  {
    path: 'view/:id',
    component: PageProviderProductDetailComponent,
    data: { breadcrumb: 'Fournisseur' },
  }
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
    PageProviderProductDetailComponent,
    PageProvidersProductListComponent,
  ]
})
export class PageProvidersProductModule { }