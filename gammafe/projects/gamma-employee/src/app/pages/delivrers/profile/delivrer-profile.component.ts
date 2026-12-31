import { Component, Input } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CivilityValues, DelivrerTypeList, DelivrerRateOptionList, CurrencyList } from 'GammaLib';
import { ShoppingServiceAgent, ReferenceDataService } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';

@Component({
  selector: 'app-delivrer-profile',
  templateUrl: './delivrer-profile.component.html',
})
export class DelivrerProfileComponent {

  public form: FormGroup;
  public civilityList = CivilityValues;
  public delivrerTypeList = DelivrerTypeList;
  public delivrerRateOptionList = DelivrerRateOptionList;
  public currencyList = CurrencyList;
  public countriesList: Array<any>;
  public _delivrerDetail: ShoppingServiceAgent.DelivrerDetail;

  @Input('delivrerDetail')
  get delivrerDetail() {
    return this._delivrerDetail;
  }

  set delivrerDetail(delivrerDetail: ShoppingServiceAgent.DelivrerDetail) {
    this._delivrerDetail = delivrerDetail;
    if (delivrerDetail) {
      this.form.patchValue({
        'isActive': delivrerDetail.status == ShoppingServiceAgent.UserStatus.Active,
        'name': delivrerDetail.name,
        'firstName': delivrerDetail.firstName,
        'civility': delivrerDetail.civility,
        'email': delivrerDetail.email,
        'phone': delivrerDetail.phone,
        'birthDate': delivrerDetail.birthDate,
        'type': delivrerDetail.type,
        'rateOption': delivrerDetail.rateOption,
        'rateValue': delivrerDetail.rateValue,
        'rateCurrency': delivrerDetail.rateCurrency? delivrerDetail.rateCurrency : 'CFA'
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
      'type': [null, Validators.required],
      'rateOption': [null, Validators.required],
      'rateValue': [null, amountValidator],
      'rateCurrency': ['CFA'/*, disabled: true */, Validators.required],
    }, {
      validator: requireAtLeastOne('email', 'phone')
    });
  }

  ngAfterViewInit() {
    this._referenceDataService.getListCountries((data: any) => this.countriesList = data);
  }

  public get isCreation() {
    return !this._delivrerDetail || !this._delivrerDetail.id;
  }
}