import { BrowserModule } from '@angular/platform-browser';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { NgModule, ErrorHandler, LOCALE_ID } from '@angular/core';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { OverlayContainer } from '@angular/cdk/overlay';
import { DatePipe } from '@angular/common'

/*import { PERFECT_SCROLLBAR_CONFIG } from 'ngx-perfect-scrollbar';
import { PerfectScrollbarConfigInterface } from 'ngx-perfect-scrollbar';
const DEFAULT_PERFECT_SCROLLBAR_CONFIG: PerfectScrollbarConfigInterface = {
  wheelPropagation: true,
  suppressScrollX: true
};*/
import { NG_SCROLLBAR_OPTIONS } from 'ngx-scrollbar';
import { ServiceWorkerModule } from '@angular/service-worker'; 

import { SharedModule } from './shared/shared.module';
import { StoreModule } from '@ngrx/store';
import { EffectsModule } from '@ngrx/effects';
import { NgxPermissionsModule } from 'ngx-permissions';
import { routing } from './app.routing';
import { AppComponent } from './app.component';

import { APP_CONFIG, APP_DI_CONFIG } from './app.config';
import { UserIdleModule } from 'angular-user-idle';
import { registerLocaleData } from '@angular/common';
import localeFr from '@angular/common/locales/fr';
registerLocaleData(localeFr, 'fr');
import { environment } from '../environments/environment';
import { rootReducer, metaReducers } from './shared/store/reducers/';
import { PersonEffects, UserEffects } from './shared/store/effects/';
import { 
  AuthenticationInterceptor,
  CustomOverlayContainer,
  GlobalErrorsHandler,
  AdministrationServiceAgent,
  CommunicationServiceAgent, 
  IdentityServiceAgent, 
  InteractionServiceAgent, 
  PaymentServiceAgent,
  ShoppingServiceAgent
} from 'GammaLib';
/*import { AngularFireMessagingModule } from '@angular/fire/messaging';
import { AngularFireDatabaseModule } from '@angular/fire/database';
import { AngularFireAuthModule } from '@angular/fire/auth';
import { AngularFireModule } from '@angular/fire';*/
import { MessagingService } from './service/messaging.service';

@NgModule({
  imports: [
    BrowserModule,
    HttpClientModule,
    BrowserAnimationsModule,
    FormsModule,
    ReactiveFormsModule,
    ServiceWorkerModule.register('ngsw-worker.js', { enabled: environment.production }),
    SharedModule,
    UserIdleModule.forRoot({idle: 600, timeout: 1, ping: 120}),
    routing,
    StoreModule.forRoot(rootReducer, { metaReducers }),
    EffectsModule.forRoot([
      PersonEffects,
      UserEffects,
    ]),
    NgxPermissionsModule.forRoot(),
    /*AngularFireDatabaseModule,
    AngularFireAuthModule,
    AngularFireMessagingModule,
    AngularFireModule.initializeApp(environment.firebase),*/
  ],
  declarations: [
    AppComponent,
  ],
  providers: [
    DatePipe,
    MessagingService,
    AdministrationServiceAgent.HttpService,
    CommunicationServiceAgent.HttpService,
    IdentityServiceAgent.HttpService,
    InteractionServiceAgent.HttpService,
    PaymentServiceAgent.HttpService,
    ShoppingServiceAgent.HttpService,
    { provide: APP_CONFIG, useValue: APP_DI_CONFIG },
    { provide: ErrorHandler, useClass: GlobalErrorsHandler },
    { provide: HTTP_INTERCEPTORS, useClass: AuthenticationInterceptor, multi: true },
    { provide: AdministrationServiceAgent.ADMINISTRATION_BASE_URL, useValue: environment.apiEndPoint },
    { provide: CommunicationServiceAgent.COMMUNICATION_BASE_URL, useValue: environment.apiEndPoint },
    { provide: IdentityServiceAgent.IDENTITY_BASE_URL, useValue: environment.apiEndPoint },
    { provide: InteractionServiceAgent.INTERACTION_BASE_URL, useValue: environment.apiEndPoint },
    { provide: PaymentServiceAgent.PAYMENT_BASE_URL, useValue: environment.apiEndPoint },
    { provide: ShoppingServiceAgent.SHOPPING_BASE_URL, useValue: environment.apiEndPoint },
    { provide: LOCALE_ID, useValue: 'fr-FR' },
    { provide: OverlayContainer, useClass: CustomOverlayContainer },
    //{ provide: PERFECT_SCROLLBAR_CONFIG, useValue: DEFAULT_PERFECT_SCROLLBAR_CONFIG },
    { provide: NG_SCROLLBAR_OPTIONS, useValue: { scrollAuditTime: 20 }},
  ],
  bootstrap: [
    AppComponent
  ]
})
export class AppModule { }
