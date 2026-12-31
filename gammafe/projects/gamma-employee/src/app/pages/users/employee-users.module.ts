import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { UsersTabComponent } from './users-tab.component';
import { UsersComponent } from './users.component';
import { UserComponent } from './user.component';

export const routes = [
  { 
    path: '', 
    component: UsersTabComponent,
    children: 
      [
        { 
          path: '', 
          component: UsersComponent, 
          data: { breadcrumb: 'Utilisateurs' }  
        },
        { 
          path: 'view/:id', 
          component: UserComponent, 
          data: { breadcrumb: 'Consultation' }  
        },
        { 
          path: 'new', 
          component: UserComponent, 
          data: { breadcrumb: 'Nouveau' }  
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
    SharedModule,
  ],
  declarations: [
    UsersTabComponent,
    UsersComponent,
    UserComponent,
  ]
})
export class EmployeeUsersModule {}
