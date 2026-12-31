import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ViewEncapsulation
} from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder } from '@angular/forms';
import { Observable } from 'rxjs';
import { Store } from '@ngrx/store';
import {
  AppSettings,
  Settings, 
  BaseTableComponent,
  DialogService,
  showSuccess,
  showError,
  showLoading,
  hideLoading,
  CommunicationServiceAgent,
  TemplateTypeMap,
} from 'GammaLib';
import { NotificationTemplateDialog } from './notification-template.dialog';

@Component({
  templateUrl: './employee-communication-parameters.html',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EmployeeCommunicationParametersComponent extends BaseTableComponent {

  settings: Settings; 
  loading: boolean;
  title: string;
  templateTypeMap = TemplateTypeMap;

  constructor(
    public appSettings: AppSettings,
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _dialogService: DialogService,
    private _communicationService: CommunicationServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
    this.settings = this.appSettings.settings;
    this.title = 'Paramètres';
    this.sort = {prop: 'subject', dir: 'asc'};
  }

  override ngOnInit() {
    super.ngOnInit();
    this.triggerSearch();
  }

  protected  override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      notificationMode: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    return this._communicationService.getTemplateListPage(criteria);
  }

  newTemplate() {
    this._dialogService.openDialog(
      NotificationTemplateDialog,
      {
        width: '540px',
        data: {}
      }
    ).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this.triggerSearch();
      }
    });
  }

  editTemplate(template: CommunicationServiceAgent.Template) {
    this._dialogService.openDialog(
      NotificationTemplateDialog,
      {
        width: '540px',
        data: {...template}
      }
    ).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this.triggerSearch();
      }
    });
  }

  deleteTemplate(template: CommunicationServiceAgent.Template) {
    this._dialogService.openConfirmDialog({
      width: '420px',
      data: {
        title: "Attention", 
        message: "Voulez-vous définitivement supprimer ce modèle ?", 
        confirmBtnText: 'Oui'
      }
    }).afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this._store.dispatch(showLoading());
        this._communicationService.deleteTemplate(template.id)
          .subscribe(
            () => {
              this._store.dispatch(showSuccess({message: 'Le modèle a été supprimée'}));
              this.triggerSearch();
            },
            (error) => this._store.dispatch(showError({message: error.response}))
        )
        .add(() => this._store.dispatch(hideLoading()));
      }
    });
  }
}