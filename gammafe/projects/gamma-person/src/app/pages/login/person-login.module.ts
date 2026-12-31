import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
//import { RECAPTCHA_V3_SITE_KEY, RecaptchaV3Module } from 'ng-recaptcha';
import { environment } from '../../../environments/environment';
import { PersonLoginComponent } from './person-login.component';

export const routes = [
  { path: '', component: PersonLoginComponent, pathMatch: 'full' as const },
  { path: 'login', component: PersonLoginComponent, pathMatch: 'full' as const }
];

@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(routes),
    FormsModule, 
    ReactiveFormsModule,
    SharedModule,
    //RecaptchaV3Module
  ],
  declarations: [
    PersonLoginComponent
  ],
  providers: [
    //{ provide: RECAPTCHA_V3_SITE_KEY, useValue: environment.recaptchaPublicKey },
  ]
})
export class PersonLoginModule { }