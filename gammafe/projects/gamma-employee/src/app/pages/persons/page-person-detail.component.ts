import { Component, ViewChild } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { Store } from '@ngrx/store';
import { map, switchMap } from 'rxjs';
import { InteractionServiceAgent } from 'GammaLib';
import { MatTab } from '@angular/material/tabs';
import { PersonProfileComponent } from './profile/person-profile.component';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-person-detail.component.html',
})
export class PagePersonDetailComponent {

  @ViewChild('profileComponent') profileComponent: PersonProfileComponent;
  public currentTab: number;
  public personDetail: InteractionServiceAgent.PersonDetail;
  public person: InteractionServiceAgent.PersonDetail;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _store: Store<IAppState>,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
    this.currentTab = 0;
  }

  ngOnInit() {
    this._route.params
      .pipe(
        map((params: Params) => params['id']),
        switchMap((id: string) => {
          if (!id) {
            throw new Error('Person \'s id is not provided');
          }
          return this._interactionService.getPerson(id);
        })
      )
      .subscribe((personDetail: InteractionServiceAgent.PersonDetail) => {

        this.personDetail = personDetail;

        this.person = new InteractionServiceAgent.PersonDetail();

        this.person.id = this.personDetail.id;
        this.person.name = this.personDetail.name;
        this.person.firstName = this.personDetail.firstName;
        this.person.email = this.personDetail.email;
        this.person.phone = this.personDetail.phone;
        this.person.userType = this.personDetail.userType;
        this.person.status = this.personDetail.status;

        this.person.civility = this.personDetail.civility;
        this.person.birthDate = this.personDetail.birthDate;
        this.person.address = this.personDetail.address;
        this.person.coordinate = this.personDetail.coordinate;
      });
  }

  public onTabChange(event: {index: number, tab: MatTab}) {
    this.currentTab = event.index;

    switch(this.currentTab) {
    }
  }

  public saveProfile() {
    validateForm(this.profileComponent.form);
    if (this.profileComponent.form.valid) {
      this._store.dispatch(showLoading());
      
      if(this.profileComponent.form.value.isActive){
        this.person.status = InteractionServiceAgent.UserStatus.Active;
      }
      else{
        this.person.status = InteractionServiceAgent.UserStatus.Inactive;
      }

      this.person.name = this.profileComponent.form.value.name;
      this.person.firstName = this.profileComponent.form.value.firstName;
      this.person.email = this.profileComponent.form.value.email;
      this.person.phone = this.profileComponent.form.value.phone;
      
      this.person.civility = this.profileComponent.form.value.civility;
      this.person.birthDate = this.profileComponent.form.value.birthDate;
      this.person.address = this.profileComponent.form.value.address;

      this._interactionService.updatePerson(this.person)
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    } else {
      this._store.dispatch(NotificationActions.showError({message: 'Il y a des erreurs dans le formulaire'}));
    }
  }

  public goBack() {
    this._router.navigate([UiPath.employee.persons.list]);
  }
}