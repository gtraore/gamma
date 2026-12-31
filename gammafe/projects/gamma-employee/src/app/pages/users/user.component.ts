import {
  ChangeDetectionStrategy, 
  ChangeDetectorRef, 
  Component, 
  OnInit,
  ViewEncapsulation,
} from '@angular/core';
import { Location } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormGroup, FormBuilder, Validators} from '@angular/forms';
import { Observable } from 'rxjs';
import { 
  AppSettings,
  Settings,
  EmployeeAccessValues,
  emailValidator,
  validateForm,
  showSuccess,
  showError,
  showLoading,
  hideLoading,
  EmployeeServiceAgent,
} from 'GammaLib';
import { Store } from '@ngrx/store';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './user.component.html',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserComponent implements OnInit {

  form: FormGroup;
  settings: Settings;
  title: string;
  isCreation: boolean = true;
  accessList = EmployeeAccessValues;
  public _model: EmployeeServiceAgent.Employee;

  constructor(
    public appSettings: AppSettings,
    private _cd: ChangeDetectorRef,
    private _fb: FormBuilder,
    private _location: Location,
    private _router: Router,
    private _route: ActivatedRoute, 
    private _store: Store<any>,
    private _employeService: EmployeeServiceAgent.HttpService
  ) {
    this.settings = this.appSettings.settings;
    this.form = this._fb.group({
      'name': [null, Validators.compose([Validators.required, Validators.minLength(2)])],
      'firstName': [null, Validators.compose([Validators.required, Validators.minLength(2)])],
      'email': [null, Validators.compose([Validators.required, emailValidator])],
      'access': [null, Validators.compose([Validators.required])],
    });
  }

  ngOnInit() {
    this._route.params.subscribe(params => {
      let id = params['id'];
      this.isCreation = !id;

      if(!this.isCreation) {
        this._employeService.getEmployee(id).subscribe((data: any) => {
          this._model = data;
          this.title = this._model.user.firstName + ' ' + this._model.user.name;
          this.form.controls['name'].setValue(this._model.user.name);
          this.form.controls['firstName'].setValue(this._model.user.firstName);
          this.form.controls['email'].setValue(this._model.user.email);
          this.form.controls['access'].setValue(this._model.access);
          this._cd.markForCheck();
        });
      }
    });
  }

  public onSubmit(): void {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());
      var saveUser$: Observable<any>;

      if (this.isCreation) {
        saveUser$= this._employeService.registerEmployee(EmployeeServiceAgent.RegisterEmployeeRequest.fromJS(
          Object.assign({}, this._model, this.form.value)
        ));
      } else {
        saveUser$ = this._employeService.updateEmployee(EmployeeServiceAgent.Employee.fromJS(
          Object.assign({}, this._model, this.form.value)
        ));
      }

      saveUser$
        .subscribe(
          () =>  {
            this._store.dispatch(showSuccess({}));
            this._router.navigate([UiPath.employee.users]);
          },
          error => this._store.dispatch(showError({message: error}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  goBack() {
    this._location.back();
  }
}