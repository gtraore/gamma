import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, of as observableOf } from 'rxjs';
import { ShoppingServiceAgent } from 'GammaLib';
import { BaseTableComponent } from 'GammaLib';
import { DishCategoryDetailDialog } from './dishCategory-detail.dialog';

@Component({
  templateUrl: './page-configuration-dishCategories.component.html',
  styleUrls: ['./page-configuration-dishCategories.component.scss']
})
export class PageConfigurationDishCategoriesComponent extends BaseTableComponent {

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _shoppingService: ShoppingServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
    this.pageSize = 1000;
  }

  override ngOnInit() {
    this._loadData();
  }

  private _loadData() {
    this.onChangePage({pageSize: this.pageSize, offset: 0});
  }

  protected _search(criteria: any): Observable<any> {
    return this._shoppingService.getDishCategoryList();
  }

  public create() {
    this._dialog.open(DishCategoryDetailDialog, {
      width: '540px',
      data: {}
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }

  public edit(dishCategory: ShoppingServiceAgent.DishCategory) {
    this._dialog.open(DishCategoryDetailDialog, {
      width: '540px',
      data: {
        dishCategory: dishCategory
      }
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }
}