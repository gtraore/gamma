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
import { IngredientDetailDialog } from './ingredient-detail.dialog';

@Component({
  templateUrl: './page-configuration-ingredients.component.html',
  styleUrls: ['./page-configuration-ingredients.component.scss']
})
export class PageConfigurationIngredientsComponent extends BaseTableComponent {

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _dialog: MatDialog,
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
    return this._shoppingService.getIngredientList(
        ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._dialog.open(IngredientDetailDialog, {
      width: '540px',
      data: {}
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }

  public edit(ingredient: ShoppingServiceAgent.Ingredient) {
    this._dialog.open(IngredientDetailDialog, {
      width: '540px',
      data: {
        ingredient: ingredient
      }
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }
}