import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { NetworksTabComponent } from './networks-tab.component';
import {
  PagePersonProfileComponent,
  PageNetworksSuggestionComponent,
  PageNetworksListComponent,
  PageNetworksRequestComponent
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'suggestion',
    pathMatch: 'full' as const
  },
  {
    path: 'suggestion',
    component: PageNetworksSuggestionComponent,
    data: { breadcrumb: 'Suggestions' },
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageNetworksListComponent,
    data: { breadcrumb: 'Réseaux' },
    pathMatch: 'full' as const
  },
  {
    path: 'request',
    component: PageNetworksRequestComponent,
    data: { breadcrumb: 'Demandes' },
    pathMatch: 'full' as const
  },
  {
    path: 'person/:id',
    component: PagePersonProfileComponent,
    data: { breadcrumb: 'Personne' },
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
    NetworksTabComponent,
    PagePersonProfileComponent,
    PageNetworksSuggestionComponent,
    PageNetworksListComponent,
    PageNetworksRequestComponent,
  ]
})
export class PageNetworksModule { }