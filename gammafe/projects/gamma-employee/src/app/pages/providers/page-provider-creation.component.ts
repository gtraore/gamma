import { Component, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';
import { ProviderProfileComponent } from './profile/provider-profile.component';
import { ProviderIdentificationSendDialog } from './provider-identification-send.dialog';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-provider-creation.component.html'
})
export class PageProviderCreationComponent {

  @ViewChild('profileComponent') profileComponent: ProviderProfileComponent;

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

      let provider = new ShoppingServiceAgent.ProviderDetail();

      provider.userName = this.profileComponent.form.value.name;
      provider.userFirstName = this.profileComponent.form.value.firstName;
      provider.email = this.profileComponent.form.value.email;
      provider.phone = this.profileComponent.form.value.phone;
      
      provider.name = this.profileComponent.form.value.providerName;
      provider.address = this.profileComponent.form.value.address;

      this._shoppingService.createProvider(provider)
        .subscribe(
          (result) => {
            this._store.dispatch(NotificationActions.showSuccess({}));

            this._dialog.open(ProviderIdentificationSendDialog, {
              width: '640px',
              data: result
            }).afterClosed().subscribe(() => {
              this._router.navigate([UiPath.employee.providers.list]);
            });
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }
}