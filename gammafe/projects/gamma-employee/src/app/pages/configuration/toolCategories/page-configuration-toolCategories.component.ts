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
import { ToolCategoryDetailDialog } from './toolCategory-detail.dialog';

@Component({
  templateUrl: './page-configuration-toolCategories.component.html',
  styleUrls: ['./page-configuration-toolCategories.component.scss']
})
export class PageConfigurationToolCategoriesComponent extends BaseTableComponent {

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
    return this._shoppingService.getToolCategoryList();
  }

  public create() {
    this._dialog.open(ToolCategoryDetailDialog, {
      width: '540px',
      data: {}
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }

  public edit(toolCategory: ShoppingServiceAgent.ToolCategory) {
    this._dialog.open(ToolCategoryDetailDialog, {
      width: '540px',
      data: {
        toolCategory: toolCategory
      }
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }
}