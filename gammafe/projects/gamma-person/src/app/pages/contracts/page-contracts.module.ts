import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageContractDetailComponent,
  PageContractsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageContractsListComponent,
    data: { breadcrumb: 'Contracts' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageContractDetailComponent,
    data: { breadcrumb: 'Ajout d\'une contract' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageContractDetailComponent,
    data: { breadcrumb: 'Contract' },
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
    PageContractDetailComponent,
    PageContractsListComponent,
  ]
})
export class PageContractsModule { }