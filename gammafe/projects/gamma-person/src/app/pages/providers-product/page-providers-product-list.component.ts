import {
  ChangeDetectorRef,
  Component
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { BaseTableComponent } from 'GammaLib';
import { ShoppingServiceAgent } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-providers-product-list.component.html',
  styleUrls: ['./page-providers-product-list.component.scss']
})
export class PageProvidersProductListComponent extends BaseTableComponent {

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _shoppingServiceAgent: ShoppingServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngAfterViewInit() {
	  
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._shoppingServiceAgent.getProviderList(
        ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }

  public view(provider: any) {
    this._router.navigate([UiPath.person.providersProduct.view + '/' + provider.id]);
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
  }
}