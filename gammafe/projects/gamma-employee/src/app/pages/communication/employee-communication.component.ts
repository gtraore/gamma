import { 
  ChangeDetectionStrategy, 
  ChangeDetectorRef, 
  Component, 
  ViewChild, 
  ViewEncapsulation, 
  ElementRef 
} from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Observable, 
  combineLatest, 
  fromEvent,
  debounceTime, 
  distinctUntilChanged,
  startWith, 
  tap } from 'rxjs';
import { SelectionType } from '@swimlane/ngx-datatable';
import { UserIdleService } from 'angular-user-idle'; 
import { Store } from '@ngrx/store';
import {
  AppSettings,
  Settings,
  BaseTableComponent,
  CommunicationServiceAgent,
  InteractionServiceAgent,
  TemplateType,
  TemplateTypeMap,
  showLoading,
  hideLoading,
  showSuccess,
  showError,
  validateForm,
  TemplateTypeValues,
} from 'GammaLib';

@Component({
  templateUrl: './employee-communication.component.html',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EmployeeCommunicationComponent extends BaseTableComponent {

  @ViewChild('searchName', {static: true}) searchName: ElementRef;
  @ViewChild('searchFirstname', {static: true}) searchFirstname: ElementRef;

  settings: Settings;
  title: string;
  loading: boolean;
  notificationTemplates: Array<CommunicationServiceAgent.Template>;
  communicationModes: Array<any>;
  step: string;
  selectedRows: Array<InteractionServiceAgent.PersonItem>;
  SelectionType = SelectionType;
  form: FormGroup;
  templateTypeMap = TemplateTypeMap;
  
  constructor(
    public appSettings: AppSettings,
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _communicationService: CommunicationServiceAgent.HttpService,
    private _gammaService: InteractionServiceAgent.HttpService,
    private _interactionServiceAgent: InteractionServiceAgent.HttpService,
    private _userIdleService: UserIdleService
  ) {
    super(_cd, _formBuilder, _router,_store);
    this.sort = {prop: 'name', dir: 'asc'};
    this.settings = this.appSettings.settings;
    this.title = 'Communication';
    this.step = 'stepSearchPersons';

    this.communicationModes = [
      ...TemplateTypeValues,
      { value: 0, name: 'Les deux'}
    ];

    this.form = this._formBuilder.group({
      'communicationMode': [null, Validators.required],
      'template': [null, Validators.required],
      'saveTemplate': null,
      'subject': [null, Validators.required],
      'emailMessage': null,
      'smsMessage': null,
    });

    this.selectedRows = [];

    this.form.get('template').valueChanges
      .pipe(
        tap((template: CommunicationServiceAgent.Template) => {
          if (template) {
            this.form.get('subject').setValue(template.subject);
            if (template.type === <any>TemplateType.Email) {
              this.form.get('communicationMode').setValue(TemplateType.Email);
              this.form.get('emailMessage').setValue(template.message);
              this.form.get('smsMessage').setValue(null);
            } else {
              this.form.get('communicationMode').setValue(TemplateType.Sms);
              this.form.get('smsMessage').setValue(template.message);
              this.form.get('emailMessage').setValue(null);
            }
          }
        })
      ).subscribe();
  }

  override ngOnInit() {
    super.ngOnInit();

    this._communicationService.getTemplateListPage(InteractionServiceAgent.PagingSearch.fromJS({
      pageSize: 1000, filters: {}
    })).subscribe((data: any) => {
      this.notificationTemplates = data.results;
      this._cd.markForCheck();
    });

    combineLatest([
      fromEvent(this.searchName.nativeElement,'keyup')
        .pipe(
          debounceTime(800), 
          distinctUntilChanged(), 
          startWith({
            target: {value: this.searchForm.get('name').value}
          })
        ),
      fromEvent(this.searchFirstname.nativeElement,'keyup')
        .pipe(
          debounceTime(800), 
          distinctUntilChanged(), 
          startWith({
            target: {value: this.searchForm.get('firstName').value}
          })
        )
    ])
    .subscribe((
      [
        eventSearchName, 
        eventFirstname,
      ]) => {
      this.searchForm.patchValue({
        name: eventSearchName ? eventSearchName['target'].value : null, 
        firstName: eventFirstname ? eventFirstname['target'].value : null, 
      }, {emitEvent: false});
      this.triggerSearch();
    });
  }

  protected  override _createSearchForm() {
    this.defaultSearchFormValue = {
      name: null,
      firstName: null
    };

    this.searchForm = this._formBuilder.group(this.defaultSearchFormValue);
  }

  protected _search(criteria: any): Observable<any> {
    return this._interactionServiceAgent.getPersonList(criteria);
  }

  sendNotification() {
    let sendRequest = new CommunicationServiceAgent.SendManyCommunicationsRequest();

    sendRequest.mode = this.form.get('communicationMode').value;
    sendRequest.userIds = this.selectedRows.map(x => x.userId);

    let templateCode = this.form.get('template').value.code;
    if (this.form.get('saveTemplate').value) {
      sendRequest.saveTemplate = true;
      templateCode = 'new';

      let emailTemplate = new CommunicationServiceAgent.Template();
      emailTemplate.type = CommunicationServiceAgent.TemplateType.Email;
      emailTemplate.subject = this.form.get('subject').value;
      emailTemplate.message = this.form.get('emailMessage').value;
      sendRequest.newEmailTemplate = emailTemplate;
      
      let smsTemplate = new CommunicationServiceAgent.Template();
      smsTemplate.type = CommunicationServiceAgent.TemplateType.SMS;
      smsTemplate.subject = this.form.get('subject').value;
      smsTemplate.message = this.form.get('smsMessage').value;
      sendRequest.newSMSTemplate = smsTemplate;

    } else {
      sendRequest.saveTemplate = false;
    }

    this._store.dispatch(showLoading());
    //this._userIdleService.stopWatching();

    this._communicationService.sendManyCommunications(sendRequest, templateCode)
      .subscribe(
        () => {
          this._store.dispatch(showSuccess({message: 'Messages envoyés'}));
          this.returnMainPage();
        },
        (error) => this._store.dispatch(showError({message: error.response}))
      )
      .add(() => {
        this._store.dispatch(hideLoading());
        //this._userIdleService.startWatching();
      });
  }

  onSelect({ selected }) {
    this.selectedRows.splice(0, this.selectedRows.length);
    this.selectedRows.push(...selected);
  }

  onNext() {
    switch(this.step) {
      case 'stepSearchPersons': {
        this.step = 'stepSelectPersons';
        break;
      }
      case 'stepSelectPersons': {
        this.step = 'stepEnterMessage';
        break;
      }
      case 'stepEnterMessage': {
        validateForm(this.form);
        if (this.form.valid) {
          this.step = 'stepConfirm';
        }
        
        break;
      }
      case 'stepConfirm': {
        this.sendNotification();
      }
    }
  }

  onCancel() {
    this.returnMainPage();
  }

  returnMainPage() {
    this.selectedRows = [];
    this.step = 'stepSearchPersons';
    this.form.reset();
  }

  get stepNumber() {
    switch(this.step) {
      case 'stepSelectPersons': {
        return 1;
      }
      case 'stepEnterMessage': {
        return 2;
      }
      case 'stepConfirm': {
        return 3;
      }
    }
  }
}