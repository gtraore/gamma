import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { of as observableOf, map, switchMap } from 'rxjs';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-provider-product-detail.component.html',
})
export class PageProviderProductDetailComponent {

  public form: FormGroup;
  public providerDetail: ShoppingServiceAgent.ProviderDetail;
  public provider: ShoppingServiceAgent.ProviderDetail;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _shoppingServiceAgent: ShoppingServiceAgent.HttpService 
  ) {
    this.form = this._formBuilder.group({
    });
  }

  ngOnInit() {
    this._route.params
      .pipe(
        map((params: Params) => params['id']),
        switchMap((id: string) => {
          if (id) {
            return this._shoppingServiceAgent.getProvider(id);
          } else {
            return observableOf(new ShoppingServiceAgent.ProviderDetail());
          }
        })
      )
      .subscribe((providerDetail: ShoppingServiceAgent.ProviderDetail) => {
        this.providerDetail = providerDetail;
        this.provider = ShoppingServiceAgent.ProviderDetail.fromJS(providerDetail);

        this.form.patchValue({
        });
      });
  }

  public submit() {
	  
  }

  public goBack() {
    this._router.navigate([UiPath.person.providersProduct.list]);
  }
}