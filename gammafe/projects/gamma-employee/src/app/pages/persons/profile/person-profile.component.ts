import { Component, Input } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CivilityValues } from 'GammaLib';
import { InteractionServiceAgent, ReferenceDataService } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';

@Component({
  selector: 'app-person-profile',
  templateUrl: './person-profile.component.html',
})
export class PersonProfileComponent {

  public form: FormGroup;
  public civilityList = CivilityValues;
  public countriesList: Array<any>;
  public _personDetail: InteractionServiceAgent.PersonDetail;

  @Input('personDetail')
  get personDetail() {
    return this._personDetail;
  }

  set personDetail(personDetail: InteractionServiceAgent.PersonDetail) {
    this._personDetail = personDetail;
    if (personDetail) {
      this.form.patchValue({
        'isActive': personDetail.status == InteractionServiceAgent.UserStatus.Active,
        'name': personDetail.name,
        'firstName': personDetail.firstName,
        'civility': personDetail.civility,
        'email': personDetail.email,
        'phone': personDetail.phone,
        'address': personDetail.address,
        'birthDate': personDetail.birthDate
      });
    }
  }

  constructor(
    private _formBuilder: FormBuilder,
    private _referenceDataService: ReferenceDataService
  ) {
    this.form = this._formBuilder.group({
      'isActive': null,
      'name': [null, Validators.required],
      'firstName': [null, Validators.required],
      'civility': [null, Validators.required],
      'birthDate': [null, Validators.required],
      'email': [null, emailValidator],
      'phone': null,
      'address': null
    }, {
      validator: requireAtLeastOne('email', 'phone')
    });
  }

  ngAfterViewInit() {
    this._referenceDataService.getListCountries((data: any) => this.countriesList = data);
  }

  public get isCreation() {
    return !this._personDetail || !this._personDetail.id;
  }
}