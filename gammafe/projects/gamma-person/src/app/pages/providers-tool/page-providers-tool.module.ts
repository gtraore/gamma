import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageProviderToolDetailComponent,
  PageProvidersToolListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageProvidersToolListComponent,
    data: { breadcrumb: 'Fournisseurs' },
    pathMatch: 'full' as const
  },
  {
    path: 'view/:id',
    component: PageProviderToolDetailComponent,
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
    PageProviderToolDetailComponent,
    PageProvidersToolListComponent,
  ]
})
export class PageProvidersToolModule { }