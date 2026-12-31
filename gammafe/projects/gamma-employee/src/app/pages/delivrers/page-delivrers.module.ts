import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  DelivrerIdentificationSendDialog,
  DelivrerProfileComponent,
  PageDelivrerCreationComponent,
  PageDelivrerDetailComponent,
  PageDelivrersListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageDelivrersListComponent,
    data: { breadcrumb: 'Dossier livreurs' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageDelivrerCreationComponent,
    data: { breadcrumb: 'Ajout livreur' },
    pathMatch: 'full' as const
  },
  {
    path: 'profile/:id',
    component: PageDelivrerDetailComponent,
    data: { breadcrumb: 'Livreur' },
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
    DelivrerIdentificationSendDialog,
    DelivrerProfileComponent,
    PageDelivrerCreationComponent,
    PageDelivrerDetailComponent,
    PageDelivrersListComponent
  ]
})
export class PageDelivrersModule { }