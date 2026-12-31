import { Component, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';
import { DelivrerProfileComponent } from './profile/delivrer-profile.component';
import { DelivrerIdentificationSendDialog } from './delivrer-identification-send.dialog';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-delivrer-creation.component.html'
})
export class PageDelivrerCreationComponent {

  @ViewChild('profileComponent') profileComponent: DelivrerProfileComponent;

  constructor(
    private _dialog: MatDialog,
    private _router: Router,
    private _store: Store<IAppState>,
    private _shoppingService: ShoppingServiceAgent.HttpService
  ) {
  }

  public submit() {
    validateForm(this.profileComponent.form);
    if (this.profileComponent.form.valid) {
      this._store.dispatch(showLoading());

      let delivrer = new ShoppingServiceAgent.DelivrerDetail();

      delivrer.name = this.profileComponent.form.value.name;
      delivrer.firstName = this.profileComponent.form.value.firstName;
      delivrer.email = this.profileComponent.form.value.email;
      delivrer.phone = this.profileComponent.form.value.phone;
      
      delivrer.civility = this.profileComponent.form.value.civility;
      delivrer.birthDate = this.profileComponent.form.value.birthDate;
      
      delivrer.type = this.profileComponent.form.value.type;
      delivrer.rateOption = this.profileComponent.form.value.rateOption;
      delivrer.rateValue = this.profileComponent.form.value.rateValue;
      delivrer.rateCurrency = this.profileComponent.form.value.rateCurrency;

      this._shoppingService.createDelivrer(delivrer)
        .subscribe(
          (result) => {
            this._store.dispatch(NotificationActions.showSuccess({}));

            this._dialog.open(DelivrerIdentificationSendDialog, {
              width: '640px',
              data: result
            }).afterClosed().subscribe(() => {
              this._router.navigate([UiPath.employee.delivrers.list]);
            });
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }
}