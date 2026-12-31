import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AuthRoleGuardService, PagesComponent, PublicLayoutComponent } from 'GammaLib';
import { SharedModule } from '../shared/shared.module';
import { PersonHomeComponent } from './home/person-home.component';
import { SharePublicationDialog } from './publications/share-publication.dialog';

export const routes = [
  { 
    path: 'login', 
    component: PublicLayoutComponent,
    loadChildren: () => import('./login/person-login.module').then(m => m.PersonLoginModule),
  },
  { 
    path: 'inscription', 
    component: PublicLayoutComponent,
    loadChildren: () => import('./inscription/person-inscription.module').then(m => m.PersonInscriptionModule),
  },
  { 
    path: 'retrieve-password', 
    component: PublicLayoutComponent,
    loadChildren: () => import('./retrieve-password/person-retrieve-password.module').then(m => m.PersonRetrievePasswordModule),
  },
  {
    path: '',
    component: PagesComponent,
    canActivate: [ AuthRoleGuardService ],
    children: [
      {
        path: '',
        redirectTo: 'publications',
        pathMatch: 'full' as const
      },
      { 
        path: 'publications', 
        loadChildren: () => import('./publications/page-publications.module').then(m => m.PagePublicationsModule),
      },
      { 
        path: 'messages', 
        loadChildren: () => import('./messages/page-messages.module').then(m => m.PageMessagesModule),
      },
      { 
        path: 'communities', 
        loadChildren: () => import('./communities/page-communities.module').then(m => m.PageCommunitiesModule),
      },
      { 
        path: 'networks', 
        loadChildren: () => import('./networks/page-networks.module').then(m => m.PageNetworksModule),
      },
      { 
        path: 'contracts', 
        loadChildren: () => import('./contracts/page-contracts.module').then(m => m.PageContractsModule),
      },
      { 
        path: 'events', 
        loadChildren: () => import('./events/page-events.module').then(m => m.PageEventsModule),
      },
      { 
        path: 'proposals', 
        loadChildren: () => import('./proposals/page-proposals.module').then(m => m.PageProposalsModule),
      },
      { 
        path: 'providers-dish', 
        loadChildren: () => import('./providers-dish/page-providers-dish.module').then(m => m.PageProvidersDishModule),
      },
      { 
        path: 'providers-product', 
        loadChildren: () => import('./providers-product/page-providers-product.module').then(m => m.PageProvidersProductModule),
      },
      { 
        path: 'providers-tool', 
        loadChildren: () => import('./providers-tool/page-providers-tool.module').then(m => m.PageProvidersToolModule),
      },
      { 
        path: 'commands', 
        loadChildren: () => import('./commands/page-commands.module').then(m => m.PageCommandsModule),
      }
    ]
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
    PersonHomeComponent,
    SharePublicationDialog
  ]
})
export class PersonModule { }