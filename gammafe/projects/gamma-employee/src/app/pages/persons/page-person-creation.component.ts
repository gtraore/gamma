import { Component, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { InteractionServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';
import { PersonProfileComponent } from './profile/person-profile.component';
import { PersonIdentificationSendDialog } from './person-identification-send.dialog';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-person-creation.component.html'
})
export class PagePersonCreationComponent {

  @ViewChild('profileComponent') profileComponent: PersonProfileComponent;

  constructor(
    private _dialog: MatDialog,
    private _router: Router,
    private _store: Store<IAppState>,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
  }

  public submit() {
    validateForm(this.profileComponent.form);
    if (this.profileComponent.form.valid) {
      this._store.dispatch(showLoading());

      let person = new InteractionServiceAgent.PersonDetail();

      person.name = this.profileComponent.form.value.name;
      person.firstName = this.profileComponent.form.value.firstName;
      person.email = this.profileComponent.form.value.email;
      person.phone = this.profileComponent.form.value.phone;
      
      person.civility = this.profileComponent.form.value.civility;
      person.birthDate = this.profileComponent.form.value.birthDate;
      person.address = this.profileComponent.form.value.address;

      this._interactionService.createPerson(person)
        .subscribe(
          (result) => {
            this._store.dispatch(NotificationActions.showSuccess({}));

            this._dialog.open(PersonIdentificationSendDialog, {
              width: '640px',
              data: result
            }).afterClosed().subscribe(() => {
              this._router.navigate([UiPath.employee.persons.list]);
            });
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }
}