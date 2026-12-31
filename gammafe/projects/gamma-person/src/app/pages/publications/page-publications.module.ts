import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PagePublicationDetailComponent,
  PagePublicationsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PagePublicationsListComponent,
    data: { breadcrumb: 'Publications' },
    pathMatch: 'full' as const
  },
  {
    path: 'view/:id',
    component: PagePublicationDetailComponent,
    data: { breadcrumb: 'Publication' },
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
    PagePublicationDetailComponent,
    PagePublicationsListComponent,
  ]
})
export class PagePublicationsModule { }