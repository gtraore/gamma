import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageProposalDetailComponent,
  PageProposalsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageProposalsListComponent,
    data: { breadcrumb: 'Proposals' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageProposalDetailComponent,
    data: { breadcrumb: 'Ajout d\'une proposal' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageProposalDetailComponent,
    data: { breadcrumb: 'Proposal' },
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
    PageProposalDetailComponent,
    PageProposalsListComponent,
  ]
})
export class PageProposalsModule { }