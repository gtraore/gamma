import { NgModule, APP_INITIALIZER } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { EffectsModule } from '@ngrx/effects';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialogModule } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon'; 
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { MatSelectModule } from '@angular/material/select';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatTabsModule } from '@angular/material/tabs';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatMomentDateModule, MAT_MOMENT_DATE_FORMATS } from '@angular/material-moment-adapter';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { NgxPermissionsModule } from 'ngx-permissions';
import { DateAdapter, MAT_DATE_FORMATS } from '@angular/material/core';

import { NgScrollbarModule } from 'ngx-scrollbar';
import { AutoCompleteModule } from './components/autocomplete/';
import { PipesModule } from './pipes/pipes.module'; 
import { SnackBarModule } from './components/snackbar';

import { 
  DialogService, 
  ConfirmDialog, 
  InfoDialog,
  IngredientsDialog, 
  ModifyPasswordDialog,
  SingleInputTextDialog,
} from './components/dialogs';
import { BreadcrumbComponent } from './components/breadcrumb';
import { ContentHeaderComponent } from './components/content-header';
import { FullScreenComponent } from './components/fullscreen';
import { LoginComponent } from './components/login';
import { InstallPwaComponent } from './components/install-pwa';
import { HorizontalMenuComponent, VerticalMenuComponent } from './components/menu';
import { ProgressSpinnerComponent } from './components/progress-spinner';
import { PwaIosPromptComponent } from './components/bottom-sheet';
import { RetrievePasswordComponent } from './components/retrieve-password';
import { SidenavComponent } from './components/sidenav';
import { UserMenuComponent } from './components/user-menu';
import { DirtyCheckGuardService } from './components/dirty-check';
import { OverlayService } from './components/overlay';
import { PwaService } from './components/install-pwa';
import {
  AuthService,
  AuthRoleGuardService,
  PermissionService,
  ReferenceDataService,
  StorageService
} from './services';
import { CustomDateAdapter } from './adapters';
import { AuthEffects, NotificationEffects } from './store/effects';
import { 
  PagesComponent,
  PageErrorComponent, 
  PageNotFoundComponent,
  PublicLayoutComponent,
} from './pages';

import {
  appAddPersonIcon,
  appBackIcon,
  appCalendarIcon,
  appCameraIcon,
  appDeleteIcon,
  appEditIcon,
  appMenuAcademicYearIcon,
  appMenuAccountIcon, 
  appMenuBooksIcon,
  appMenuInstitutionIcon,
  appMenuClipboardIcon,
  appMenuCommandIcon,
  appMenuCommunicationIcon,
  appMenuConfigurationIcon,
  appMenuContractIcon,
  appMenuDiplomaIcon,
  appMenuDirectionIcon,
  appMenuDocumentsIcon,
  appMenuDossierStudentsIcon,
  appMenuDownloadIcon,
  appMenuFraisIcon,
  appMenuLevelsIcon,
  appMenuManagementIcon,
  appMenuOnlineLearningIcon,
  appMenuOpenBookIcon,
  appMenuParametersIcon,
  appMenuParameters1Icon,
  appMenuPaymentIcon,
  appMenuPermissionIcon,
  appMenuPriceIcon,
  appMenuProfilInstitutionIcon,
  appMenuReinscriptionIcon,
  appMenuSchool1Icon,
  appMenuSchoolIcon,
  appMenuSendIcon,
  appMenuStatisticsIcon,
  appMenuStudentIcon,
  appMenuStudentCardIcon,
  appMenuTargetIcon,
  appMenuTestIcon,
  appMenuTrackIcon,
  appMenuValidationIcon,
  appOrangeMoneyIcon,
  appReceiptIcon,
  appSaveIcon,
  appViewIcon,
} from './svg';

import { PreventDoubleClickDirective } from './directives/';
import { AppSettings } from './theme/app.settings';
import { MAT_TABS_CONFIG } from '@angular/material/tabs';

const initializer = (pwaService: PwaService) => () => pwaService.init();

@NgModule({
  declarations: [
    PreventDoubleClickDirective,
    ConfirmDialog,
    InfoDialog,
    IngredientsDialog,
    ModifyPasswordDialog,
    SingleInputTextDialog,
    BreadcrumbComponent,
    ContentHeaderComponent,
    FullScreenComponent,
    LoginComponent,
    InstallPwaComponent,
    HorizontalMenuComponent,
    VerticalMenuComponent,
    ProgressSpinnerComponent,
    PwaIosPromptComponent,
    RetrievePasswordComponent,
    SidenavComponent,
    UserMenuComponent,
    PagesComponent,
    PageErrorComponent,
    PageNotFoundComponent,
    PublicLayoutComponent,
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule,
    EffectsModule.forFeature([
      AuthEffects,
      NotificationEffects,
    ]),
    NgxPermissionsModule.forChild(),
    MatButtonModule,
    MatCardModule,
    MatCheckboxModule,
    MatDatepickerModule,
    MatDialogModule,
    MatDividerModule,
    MatExpansionModule,
    MatIconModule,
    MatInputModule,
    MatMenuModule,
    MatMomentDateModule,
    MatPaginatorModule,
    MatProgressBarModule,
    MatProgressSpinnerModule,
    MatRadioModule,
    MatSelectModule,
    MatSidenavModule,
    MatSlideToggleModule,
    MatTabsModule,
    MatToolbarModule,
    MatTooltipModule,
    NgxDatatableModule,
    NgScrollbarModule,
    AutoCompleteModule,
    PipesModule,
    SnackBarModule,
  ],
  exports: [
    PreventDoubleClickDirective,
    PipesModule,
    SnackBarModule,
    BreadcrumbComponent,
    ContentHeaderComponent,
    FullScreenComponent,
    LoginComponent,
    InstallPwaComponent,
    HorizontalMenuComponent,
    VerticalMenuComponent,
    ProgressSpinnerComponent,
    PwaIosPromptComponent,
    RetrievePasswordComponent,
    SidenavComponent,
    UserMenuComponent,
  ],
  providers: [
    AppSettings,
    DialogService,
    DirtyCheckGuardService,
    OverlayService,
    PwaService,
    AuthService,
    AuthRoleGuardService,
    PermissionService,
    ReferenceDataService,
    StorageService,
    { provide: APP_INITIALIZER, useFactory: initializer, deps: [PwaService], multi: true },
    { provide: DateAdapter, useClass: CustomDateAdapter },
    { provide: MAT_DATE_FORMATS, useValue: MAT_MOMENT_DATE_FORMATS },
    { provide: MAT_TABS_CONFIG, useValue: { animationDuration: '0ms' } },  
  ]
})
export class GammaLibModule { }
  