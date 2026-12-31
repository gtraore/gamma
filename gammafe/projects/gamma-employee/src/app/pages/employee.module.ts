import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxPermissionsGuard } from 'ngx-permissions';
import { 
  AuthorityEnum, 
  PagesComponent, 
  RoutesByPermissionsConfiguration,
  AuthRoleGuardService,
  PublicLayoutComponent
} from 'GammaLib';
import { SharedModule } from '../shared/shared.module';
import { EmployeeHomeComponent } from './home/employee-home.component';
import { EmployeeProfileDialog } from './profile';

export const routes = [
  { 
    path: 'login', 
    component: PublicLayoutComponent,
    loadChildren: () => import('./login/employee-login.module').then(m => m.EmployeeLoginModule),
  },
  { 
    path: 'retrieve-password', 
    component: PublicLayoutComponent,
    loadChildren: () => import('./retrieve-password/employee-retrieve-password.module').then(m => m.EmployeeRetrievePasswordModule), 
  },
  {
    path: '',
    component: PagesComponent,
    canActivate: [ AuthRoleGuardService ],
    children: [
      {
        path: '',
        component: EmployeeHomeComponent,
        data: { breadcrumb: 'Accueil'  },
      },
      { 
        path: 'delivrers', 
        loadChildren: () => import('./delivrers/page-delivrers.module').then(m => m.PageDelivrersModule),
        data: { 
          breadcrumb: 'Livreurs',
          permissions: {
            only: RoutesByPermissionsConfiguration['delivrers'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      { 
        path: 'dishes', 
        loadChildren: () => import('./dishes/page-dishes.module').then(m => m.PageDishesModule),
        data: { 
          breadcrumb: 'Plats',
          permissions: {
            only: RoutesByPermissionsConfiguration['dishes'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      { 
        path: 'persons', 
        loadChildren: () => import('./persons/page-persons.module').then(m => m.PagePersonsModule),
        data: { 
          breadcrumb: 'Personnes',
          permissions: {
            only: RoutesByPermissionsConfiguration['persons'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      { 
        path: 'products', 
        loadChildren: () => import('./products/page-products.module').then(m => m.PageProductsModule),
        data: { 
          breadcrumb: 'Produits',
          permissions: {
            only: RoutesByPermissionsConfiguration['products'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      { 
        path: 'promotions', 
        loadChildren: () => import('./promotions/page-promotions.module').then(m => m.PagePromotionsModule),
        data: { 
          breadcrumb: 'Promotions',
          permissions: {
            only: RoutesByPermissionsConfiguration['promotions'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      { 
        path: 'providers', 
        loadChildren: () => import('./providers/page-providers.module').then(m => m.PageProvidersModule),
        data: { 
          breadcrumb: 'Fournisseurs',
          permissions: {
            only: RoutesByPermissionsConfiguration['providers'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      { 
        path: 'tools', 
        loadChildren: () => import('./tools/page-tools.module').then(m => m.PageToolsModule),
        data: { 
          breadcrumb: 'Outils',
          permissions: {
            only: RoutesByPermissionsConfiguration['tools'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      { 
        path: 'users', 
        loadChildren: () => import('./users/employee-users.module').then(m => m.EmployeeUsersModule),
        data: { 
          permissions: {
            only: RoutesByPermissionsConfiguration['users'],
            redirectTo: 'login'
          } 
        }, 
        canActivate: [ NgxPermissionsGuard ] 
      },
      {
        path: 'configuration',
        loadChildren: () => import('./configuration/page-configuration.module').then(m => m.PageConfigurationModule),
        data: { 
          breadcrumb: 'Configuration', 
          permissions: {
            only: RoutesByPermissionsConfiguration['configuration'],
            redirectTo: 'login'
          } 
        },
        canActivate: [ NgxPermissionsGuard ]
      },
      {
        path: 'communication',
        loadChildren: () => import('./communication/employee-communication.module').then(m => m.EmployeeCommunicationModule),
        data: { 
          breadcrumb: 'Communication', 
          permissions: {
            only: RoutesByPermissionsConfiguration['communication'],
            redirectTo: 'login'
          } 
        },
        canActivate: [ NgxPermissionsGuard ]
      }
    ]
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
    EmployeeProfileDialog,
    EmployeeHomeComponent
  ]
})
export class EmployeeModule { }