import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { EmployeeCommunicationComponent } from './employee-communication.component';
import { EmployeeCommunicationParametersComponent } from './employee-communication-parameters.component';
import { SharedModule } from '../../shared/shared.module';
import { NotificationTemplateDialog } from './notification-template.dialog';

export const routes = [
  { path: '', component: EmployeeCommunicationComponent, pathMatch: 'full' as const },
  { path: 'parameters', component: EmployeeCommunicationParametersComponent, data: { breadcrumb: 'Paramètres' } },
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
    NotificationTemplateDialog,
    EmployeeCommunicationComponent,
    EmployeeCommunicationParametersComponent
  ]
})
export class EmployeeCommunicationModule {}
