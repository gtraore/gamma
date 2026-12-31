import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  ProviderIdentificationSendDialog,
  ProviderProfileComponent,
  PageProviderCreationComponent,
  PageProviderDetailComponent,
  PageProvidersListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageProvidersListComponent,
    data: { breadcrumb: 'Dossier fournisseurs' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageProviderCreationComponent,
    data: { breadcrumb: 'Ajout fournisseur' },
    pathMatch: 'full' as const
  },
  {
    path: 'profile/:id',
    component: PageProviderDetailComponent,
    data: { breadcrumb: 'Fournisseur' },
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
    ProviderIdentificationSendDialog,
    ProviderProfileComponent,
    PageProviderCreationComponent,
    PageProviderDetailComponent,
    PageProvidersListComponent
  ]
})
export class PageProvidersModule { }