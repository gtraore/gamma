import { 
  ChangeDetectionStrategy, 
  ChangeDetectorRef, 
  Component, 
  ViewEncapsulation
} from '@angular/core';
import { Router } from '@angular/router';
import { FormGroup, FormBuilder, Validators} from '@angular/forms';
import {
  AppSettings,
  Settings,
  emailValidator, 
  mustEqual,  
  passwordValidator, 
  validateForm,
  DialogService, 
  SeverityEnum,
  InteractionServiceAgent,
} from 'GammaLib';

@Component({
  templateUrl: './person-inscription.component.html',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PersonInscriptionComponent {

  form: FormGroup;
  settings: Settings;
  loading: boolean;
  
  constructor(
    public appSettings: AppSettings, 
    private _cdRef: ChangeDetectorRef,
    private _fb: FormBuilder, 
    private _router: Router,
    private _dialogService: DialogService,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {

    this.settings = this.appSettings.settings;
    this.form = this._fb.group({
      'name': [null, Validators.compose([Validators.required, Validators.minLength(2), Validators.maxLength(256)])],
      'firstName': [null, Validators.compose([Validators.required, Validators.minLength(2), Validators.maxLength(256)])],
      'email': [null, Validators.compose([Validators.required, Validators.maxLength(256), emailValidator])],
      'civility': [null, Validators.required],
      'birthDate': [null, Validators.required],
      'password': [null, Validators.compose([Validators.required, Validators.maxLength(32), passwordValidator])],
      'confirmPassword': [null, Validators.compose([Validators.required, mustEqual('password')])],
    });
  }

  ngOnInit() {
	  
  }

  ngAfterViewInit() {
    
  }

  public onSubmit(): void {
    validateForm(this.form);
    if (this.form.valid) {
      var valid = true;
	  
      if(valid){
        this.loading = true;
        var user = new InteractionServiceAgent.User();
        user.name = this.form.value.name;
        user.firstName = this.form.value.firstName;
        user.email = this.form.value.email;
        var person = new InteractionServiceAgent.Person();
        person.birthDate = this.form.value.birthDate;
        person.civility = this.form.value.civility;
        person.user = user;
        var request = new InteractionServiceAgent.RegisterPersonRequest();
        request.password = this.form.value.password;
        request.person = person;
        this._interactionService.registerPerson(request)
          .subscribe(
            () =>  {
              this._dialogService.openInfoDialog({
                width: '600px',
                data: {
                  title: 'Inscription effectuée',
                  severity: SeverityEnum.INFO, 
                  message: `
                    <p>Votre inscription sur la plateforme est effectuée. </p> 
                    <p>Vous pouvez désormais vous connecter à la plateforme au moyen des renseignements fournis. </p>
                  `
                }
              })
              .afterClosed().subscribe(() => this._router.navigate(['/login']));
            }
          )
          .add(() => {
            this.loading = false;
            this._cdRef.markForCheck();
          });
      }
    } else {
      this._dialogService.openInfoDialog({
        data: {
          severity: SeverityEnum.ERROR, 
          message: 'Veuillez compléter correctement les informations soulignées en rouge'
        }
      });
    }
  }
}