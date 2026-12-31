import { Component, Input } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CivilityValues } from 'GammaLib';
import { ShoppingServiceAgent, ReferenceDataService } from 'GammaLib';
import { Store } from '@ngrx/store';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';

@Component({
  selector: 'app-provider-profile',
  templateUrl: './provider-profile.component.html',
})
export class ProviderProfileComponent {

  public form: FormGroup;
  public civilityList = CivilityValues;
  public countriesList: Array<any>;
  public _providerDetail: ShoppingServiceAgent.ProviderDetail;

  @Input('providerDetail')
  get providerDetail() {
    return this._providerDetail;
  }

  set providerDetail(providerDetail: ShoppingServiceAgent.ProviderDetail) {
    this._providerDetail = providerDetail;
    if (providerDetail) {
      this.form.patchValue({
        'isActive': providerDetail.status == ShoppingServiceAgent.UserStatus.Active,
        'providerName': providerDetail.name,
        'address': providerDetail.address,
        'name': providerDetail.userName,
        'firstName': providerDetail.userFirstName,
        'email': providerDetail.email,
        'phone': providerDetail.phone
      });
    }
  }

  constructor(
    private _formBuilder: FormBuilder,
    private _referenceDataService: ReferenceDataService,
    private _store: Store<IAppState>,
    private _shoppingService: ShoppingServiceAgent.HttpService
  ) {
    this.form = this._formBuilder.group({
      'isActive': null,
      'providerName': [null, Validators.required],
      'address': null,
      'name': [null, Validators.required],
      'firstName': [null, Validators.required],
      'email': [null, emailValidator],
      'phone': null,
    }, {
      validator: requireAtLeastOne('email', 'phone')
    });
  }

  ngAfterViewInit() {
    this._referenceDataService.getListCountries((data: any) => this.countriesList = data);
  }

  public get isCreation() {
    return !this._providerDetail || !this._providerDetail.id;
  }
}