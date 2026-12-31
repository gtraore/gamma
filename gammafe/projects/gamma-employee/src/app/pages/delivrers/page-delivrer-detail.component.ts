import { Component, ViewChild } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { Store } from '@ngrx/store';
import { map, switchMap } from 'rxjs';
import { ShoppingServiceAgent } from 'GammaLib';
import { MatTab } from '@angular/material/tabs';
import { DelivrerProfileComponent } from './profile/delivrer-profile.component';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-delivrer-detail.component.html',
})
export class PageDelivrerDetailComponent {

  @ViewChild('profileComponent') profileComponent: DelivrerProfileComponent;
  public currentTab: number;
  public delivrerDetail: ShoppingServiceAgent.DelivrerDetail;
  public delivrer: ShoppingServiceAgent.DelivrerDetail;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _store: Store<IAppState>,
    private _shoppingService: ShoppingServiceAgent.HttpService
  ) {
    this.currentTab = 0;
  }

  ngOnInit() {
    this._route.params
      .pipe(
        map((params: Params) => params['id']),
        switchMap((id: string) => {
          if (!id) {
            throw new Error('Delivrer \'s id is not provided');
          }
          return this._shoppingService.getDelivrer(id);
        })
      )
      .subscribe((delivrerDetail: ShoppingServiceAgent.DelivrerDetail) => {
        this.delivrerDetail = delivrerDetail;

        this.delivrer = new ShoppingServiceAgent.DelivrerDetail();

        this.delivrer.id = this.delivrerDetail.id;
        this.delivrer.name = this.delivrerDetail.name;
        this.delivrer.firstName = this.delivrerDetail.firstName;
        this.delivrer.email = this.delivrerDetail.email;
        this.delivrer.phone = this.delivrerDetail.phone;
        this.delivrer.userType = this.delivrerDetail.userType;
        this.delivrer.status = this.delivrerDetail.status;
        this.delivrer.civility = this.delivrerDetail.civility;
        this.delivrer.birthDate = this.delivrerDetail.birthDate;
        this.delivrer.type = this.delivrerDetail.type;
        this.delivrer.rateOption = this.delivrerDetail.rateOption;
        this.delivrer.rateValue = this.delivrerDetail.rateValue;
        this.delivrer.rateCurrency = this.delivrerDetail.rateCurrency;
        this.delivrer.positiveCount = this.delivrerDetail.positiveCount;
        this.delivrer.negativeCount = this.delivrerDetail.negativeCount;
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
        this.delivrer.status = ShoppingServiceAgent.UserStatus.Active;
      }
      else{
        this.delivrer.status = ShoppingServiceAgent.UserStatus.Inactive;
      }

      this.delivrer.name = this.profileComponent.form.value.name;
      this.delivrer.firstName = this.profileComponent.form.value.firstName;
      this.delivrer.email = this.profileComponent.form.value.email;
      this.delivrer.phone = this.profileComponent.form.value.phone;
      
      this.delivrer.civility = this.profileComponent.form.value.civility;
      this.delivrer.birthDate = this.profileComponent.form.value.birthDate;
      
      this.delivrer.type = this.profileComponent.form.value.type;
      this.delivrer.rateOption = this.profileComponent.form.value.rateOption;
      this.delivrer.rateValue = this.profileComponent.form.value.rateValue;
      this.delivrer.rateCurrency = this.profileComponent.form.value.rateCurrency;

      this._shoppingService.updateDelivrer(this.delivrer)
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
    this._router.navigate([UiPath.employee.delivrers.list]);
  }
}