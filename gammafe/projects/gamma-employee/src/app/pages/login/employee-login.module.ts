import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { EmployeeLoginComponent } from './employee-login.component';
import { SharedModule } from '../../shared/shared.module';

export const routes = [
  { path: '', component: EmployeeLoginComponent, pathMatch: 'full' as const }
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
    EmployeeLoginComponent
  ]

})
export class EmployeeLoginModule { }