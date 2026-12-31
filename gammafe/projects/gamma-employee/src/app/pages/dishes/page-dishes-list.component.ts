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
  templateUrl: './page-dishes-list.component.html',
  styleUrls: ['./page-dishes-list.component.scss']
})
export class PageDishesListComponent extends BaseTableComponent {

  @ViewChild('searchEmail') searchEmail: ElementRef;
  @ViewChild('searchPhone') searchPhone: ElementRef; 
  public processOptionList = CommandProcessOptionList;
  public measureUnitList = MeasureUnitList;
  public providers: Array<ShoppingServiceAgent.ProviderItem>;
  public dishCategories: Array<ShoppingServiceAgent.DishCategory>;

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
    this._shoppingService.getDishCategoryList().subscribe((data: any) => {
      this.dishCategories = data;
      var all = new ShoppingServiceAgent.DishCategory();
      all.id = 'all';
      all.name = 'Toutes les catégories';
      this.dishCategories.splice(0, 0, all);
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
      this.searchForm.get('dishCategoryId').valueChanges.pipe(startWith(null))
    )
    .subscribe((
      [
        eventSearchEmail,
        eventSearchPhone,
        providerId,
        dishCategoryId
      ]) => {
      this.searchForm.patchValue({
        email: eventSearchEmail ? eventSearchEmail['target'].value : null,
        phone: eventSearchPhone ? eventSearchPhone['target'].value : null,
        providerId,
        dishCategoryId
      }, {emitEvent: false});
      this.triggerSearch();
    });
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      email: null,
      phone: null,
      providerId: null,
      dishCategoryId: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._shoppingService.getDishList(
        ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
    if (criteria.providerId == 'all') {
        criteria.providerId = null;
    }
    if (criteria.dishCategoryId == 'all') {
        criteria.dishCategoryId = null;
    }
  }

  public create() {
    this._router.navigate([UiPath.employee.dishes.creation]);
  }

  public edit(dish: any) {
    this._router.navigate([UiPath.employee.dishes.edition + '/' + dish.id]);
  }
}