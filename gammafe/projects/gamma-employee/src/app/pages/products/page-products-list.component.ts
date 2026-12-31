import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  ViewChild
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, combineLatest, debounceTime, distinctUntilChanged, fromEvent, startWith } from 'rxjs';
import { ShoppingServiceAgent } from 'GammaLib';
import { BaseTableComponent } from 'GammaLib';
import { CommandProcessOptionList, MeasureUnitList } from 'GammaLib'; 
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-products-list.component.html',
  styleUrls: ['./page-products-list.component.scss']
})
export class PageProductsListComponent extends BaseTableComponent {

  @ViewChild('searchEmail') searchEmail: ElementRef;
  @ViewChild('searchPhone') searchPhone: ElementRef; 
  public processOptionList = CommandProcessOptionList;
  public measureUnitList = MeasureUnitList;
  public providers: Array<ShoppingServiceAgent.ProviderItem>;
  public productCategories: Array<ShoppingServiceAgent.ProductCategory>;

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _shoppingService: ShoppingServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngAfterViewInit() {
    this._shoppingService.getProductCategoryList().subscribe((data: any) => {
        this.productCategories = data;
        var all = new ShoppingServiceAgent.ProductCategory();
        all.id = 'all';
        all.name = 'Toutes les catégories';
        this.productCategories.splice(0, 0, all);
    });
    this._shoppingService.getProviderList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
        this.providers = data.results;
        var all = new ShoppingServiceAgent.ProviderItem();
        all.id = 'all';
        all.name = 'Tous les fournisseurs';
        this.providers.splice(0, 0, all);
    });
    combineLatest(
      fromEvent(this.searchEmail.nativeElement, 'keyup').pipe(debounceTime(800), distinctUntilChanged(), startWith(null)),
      fromEvent(this.searchPhone.nativeElement, 'keyup').pipe(debounceTime(800), distinctUntilChanged(), startWith(null)),
      this.searchForm.get('providerId').valueChanges.pipe(startWith(null)),
      this.searchForm.get('productCategoryId').valueChanges.pipe(startWith(null))
    )
    .subscribe((
      [
        eventSearchEmail,
        eventSearchPhone,
        providerId,
        productCategoryId
      ]) => {
      this.searchForm.patchValue({
        email: eventSearchEmail ? eventSearchEmail['target'].value : null,
        phone: eventSearchPhone ? eventSearchPhone['target'].value : null,
        providerId,
        productCategoryId
      }, {emitEvent: false});
      this.triggerSearch();
    });
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      email: null,
      phone: null,
      providerId: null,
      productCategoryId: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._shoppingService.getProductList(
        ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._router.navigate([UiPath.employee.products.creation]);
  }

  public edit(product: any) {
    this._router.navigate([UiPath.employee.products.edition + '/' + product.id]);
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
    if (criteria.providerId == 'all') {
        criteria.providerId = null;
    }
    if (criteria.productCategoryId == 'all') {
        criteria.productCategoryId = null;
    }
  }
}