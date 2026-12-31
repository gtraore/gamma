import { Component, ChangeDetectorRef, ViewChild } from '@angular/core';
import { MatTab } from '@angular/material/tabs';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { Store } from '@ngrx/store';
import { map, switchMap } from 'rxjs';
import { ShoppingServiceAgent, InteractionServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';
import { ProviderProfileComponent } from './profile/provider-profile.component';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-provider-detail.component.html',
})
export class PageProviderDetailComponent {

  @ViewChild('profileComponent') profileComponent: ProviderProfileComponent;
  public currentTab: number;
  public providerDetail: ShoppingServiceAgent.ProviderDetail;
  public provider: ShoppingServiceAgent.ProviderDetail;
  public hasPhoto: boolean;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _shoppingService: ShoppingServiceAgent.HttpService,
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
            throw new Error('Provider \'s id is not provided');
          }
          return this._shoppingService.getProvider(id);
        })
      )
      .subscribe((providerDetail: ShoppingServiceAgent.ProviderDetail) => {
        this.providerDetail = providerDetail;
        if(providerDetail.photoPath){
          this.hasPhoto = true;
        }
        else{
          this.providerDetail.photoPath = "/assets/img/default.png";
          this.hasPhoto = true;
        }

        this.provider = new ShoppingServiceAgent.ProviderDetail();

        this.provider.id = this.providerDetail.id;
        this.provider.userName = this.providerDetail.userName;
        this.provider.userFirstName = this.providerDetail.userFirstName;
        this.provider.email = this.providerDetail.email;
        this.provider.phone = this.providerDetail.phone;
        this.provider.userType = this.providerDetail.userType;
        this.provider.status = this.providerDetail.status;
        
        this.provider.name = this.providerDetail.name;
        this.provider.coordinate = this.providerDetail.coordinate;
        this.provider.address = this.providerDetail.address;
        this.provider.photoPath = this.providerDetail.photoPath;
        this.provider.positiveCount = this.providerDetail.positiveCount;
        this.provider.negativeCount = this.providerDetail.negativeCount;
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
        this.provider.status = ShoppingServiceAgent.UserStatus.Active;
      }
      else{
        this.provider.status = ShoppingServiceAgent.UserStatus.Inactive;
      }

      this.provider.userName = this.profileComponent.form.value.name;
      this.provider.userFirstName = this.profileComponent.form.value.firstName;
      this.provider.email = this.profileComponent.form.value.email;
      this.provider.phone = this.profileComponent.form.value.phone;
      
      this.provider.name = this.profileComponent.form.value.providerName;
      this.provider.address = this.profileComponent.form.value.address;

      this._shoppingService.updateProvider(this.provider)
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

  public onFileUpload(event) {
    if (event.target.files && event.target.files.length > 0) {
      this._store.dispatch(showLoading());

      let file : Blob = event.target.files[0];
      var fileReader = new FileReader();
      fileReader.onloadend = function () {
        
      }
      fileReader.readAsBinaryString(file);
      
      let fileParameter : InteractionServiceAgent.FileParameter = 
      {
        data : file,
        fileName : event.target.fileName
      };
      
      this._interactionService.uploadPhoto(InteractionServiceAgent.PhotoType.Provider, fileParameter, this.providerDetail.id)
        .subscribe(
          (result) => {
            this.providerDetail.photoPath = result;
            this._cd.markForCheck();
            this._store.dispatch(NotificationActions.showSuccess({}));
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public openFile(){
    document.getElementById('photoSelector').click();
  }

  public goBack() {
    this._router.navigate([UiPath.employee.providers.list]);
  }
}