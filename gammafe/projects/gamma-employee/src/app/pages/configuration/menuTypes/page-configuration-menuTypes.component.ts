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
import { MenuTypeDetailDialog } from './menuType-detail.dialog';

@Component({
  templateUrl: './page-configuration-menuTypes.component.html',
  styleUrls: ['./page-configuration-menuTypes.component.scss']
})
export class PageConfigurationMenuTypesComponent extends BaseTableComponent {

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
    return this._shoppingService.getMenuTypeList();
  }

  public create() {
    this._dialog.open(MenuTypeDetailDialog, {
      width: '540px',
      data: {}
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }

  public edit(menuType: ShoppingServiceAgent.MenuType) {
    this._dialog.open(MenuTypeDetailDialog, {
      width: '540px',
      data: {
        menuType: menuType
      }
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }
}