import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PersonIdentificationSendDialog,
  PersonProfileComponent,
  PagePersonCreationComponent,
  PagePersonDetailComponent,
  PagePersonsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PagePersonsListComponent,
    data: { breadcrumb: 'Dossier personnes' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PagePersonCreationComponent,
    data: { breadcrumb: 'Ajout personne' },
    pathMatch: 'full' as const
  },
  {
    path: 'profile/:id',
    component: PagePersonDetailComponent,
    data: { breadcrumb: 'Personne' },
  },
];

@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(routes),
    FormsModule,
    ReactiveFormsModule,
    SharedModule,
  ],
  declarations: [
    PersonIdentificationSendDialog,
    PersonProfileComponent,
    PagePersonCreationComponent,
    PagePersonDetailComponent,
    PagePersonsListComponent
  ]
})
export class PagePersonsModule { }