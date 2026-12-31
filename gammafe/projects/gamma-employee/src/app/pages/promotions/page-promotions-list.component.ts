import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  ViewChild
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, combineLatest, startWith, tap } from 'rxjs';
import { ShoppingServiceAgent } from 'GammaLib';
import { BaseTableComponent } from 'GammaLib';
import { CommandProcessOptionList, MeasureUnitList } from 'GammaLib'; 
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-promotions-list.component.html',
  styleUrls: ['./page-promotions-list.component.scss']
})
export class PagePromotionsListComponent extends BaseTableComponent {

  @ViewChild('searchEmail') searchEmail: ElementRef;
  @ViewChild('searchPhone') searchPhone: ElementRef; 
  public processOptionList = CommandProcessOptionList;
  public measureUnitList = MeasureUnitList;
  public providers: Array<ShoppingServiceAgent.ProviderItem>;
  public dishes: Array<ShoppingServiceAgent.DishItem>;
  public products: Array<ShoppingServiceAgent.ProductItem>;
  public tools: Array<ShoppingServiceAgent.ToolItem>;

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _shoppingService: ShoppingServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }
  
  override ngOnInit() {
    this.searchForm.get('providerId').valueChanges.pipe(
        startWith(null),
        tap(providerId => {
          this.dishes = [];
          this.products = [];
          this.tools = [];
          this.searchForm.get('dishId').setValue(null);
          this.searchForm.get('productId').setValue(null);
          this.searchForm.get('toolId').setValue(null);
          if (providerId) {
            if(providerId == 'all'){
              this._shoppingService.getDishList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
                  this.dishes = data.results;
                  var all = new ShoppingServiceAgent.DishItem();
                  all.id = 'all';
                  all.name = 'Tous les plats';
                  this.dishes.splice(0, 0, all);
              });
              this._shoppingService.getProductList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
                  this.products = data.results;
                  var all = new ShoppingServiceAgent.ProductItem();
                  all.id = 'all';
                  all.name = 'Tous les produits';
                  this.products.splice(0, 0, all);
              });
              this._shoppingService.getToolList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
                  this.tools = data.results;
                  var all = new ShoppingServiceAgent.ToolItem();
                  all.id = 'all';
                  all.name = 'Tous les outils';
                  this.tools.splice(0, 0, all);
              });
            }
            else{
              this._shoppingService.getDishList(ShoppingServiceAgent.PagingSearch.fromJS({providerId : providerId})).subscribe((data: any) => {
                  this.dishes = data.results;
                  var all = new ShoppingServiceAgent.DishItem();
                  all.id = 'all';
                  all.name = 'Tous les plats';
                  this.dishes.splice(0, 0, all);
              });
              this._shoppingService.getProductList(ShoppingServiceAgent.PagingSearch.fromJS({providerId : providerId})).subscribe((data: any) => {
                  this.products = data.results;
                  var all = new ShoppingServiceAgent.ProductItem();
                  all.id = 'all';
                  all.name = 'Tous les produits';
                  this.products.splice(0, 0, all);
              });
              this._shoppingService.getToolList(ShoppingServiceAgent.PagingSearch.fromJS({providerId : providerId})).subscribe((data: any) => {
                  this.tools = data.results;
                  var all = new ShoppingServiceAgent.ToolItem();
                  all.id = 'all';
                  all.name = 'Tous les outils';
                  this.tools.splice(0, 0, all);
              });
            }
          }
        })
    ).subscribe();
  }

  override ngAfterViewInit() {
    this._shoppingService.getProviderList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
        this.providers = data.results;
        var all = new ShoppingServiceAgent.ProviderItem();
        all.id = 'all';
        all.name = 'Tous les fournisseurs';
        this.providers.splice(0, 0, all);
    });
    this._shoppingService.getDishList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
        this.dishes = data.results;
        var all = new ShoppingServiceAgent.DishItem();
        all.id = 'all';
        all.name = 'Tous les plats';
        this.dishes.splice(0, 0, all);
    });
    this._shoppingService.getProductList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
        this.products = data.results;
        var all = new ShoppingServiceAgent.ProductItem();
        all.id = 'all';
        all.name = 'Tous les produits';
        this.products.splice(0, 0, all);
    });
    this._shoppingService.getToolList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
        this.tools = data.results;
        var all = new ShoppingServiceAgent.ToolItem();
        all.id = 'all';
        all.name = 'Tous les outils';
        this.tools.splice(0, 0, all);
    });
    combineLatest(
      this.searchForm.get('providerId').valueChanges.pipe(startWith(null)),
      this.searchForm.get('dishId').valueChanges.pipe(startWith(null)),
      this.searchForm.get('productId').valueChanges.pipe(startWith(null)),
      this.searchForm.get('toolId').valueChanges.pipe(startWith(null))
    )
    .subscribe((
      [
        providerId,
        dishId,
        productId,
        toolId
      ]) => {
      this.searchForm.patchValue({
        providerId,
        dishId,
        productId,
        toolId
      }, {emitEvent: false});
      this.triggerSearch();
    });
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      providerId: null,
      dishId: null,
      productId: null,
      toolId: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._shoppingService.getPromotionList(
        ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._router.navigate([UiPath.employee.promotions.creation]);
  }

  public edit(promotion: any) {
    this._router.navigate([UiPath.employee.promotions.edition + '/' + promotion.id]);
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
    if (criteria.providerId == 'all') {
        criteria.providerId = null;
    }
    if (criteria.dishId == 'all') {
        criteria.dishId = null;
    }
    if (criteria.productId == 'all') {
        criteria.productId = null;
    }
    if (criteria.toolId == 'all') {
        criteria.toolId = null;
    }
  }
}