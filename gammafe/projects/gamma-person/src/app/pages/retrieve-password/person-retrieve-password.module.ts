import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { RetrievePasswordComponent } from 'GammaLib';

export const routes = [
  { path: '', component: RetrievePasswordComponent, pathMatch: 'full' as const }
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
  ]
})
export class PersonRetrievePasswordModule { }