import {
  ChangeDetectorRef,
  Component
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { BaseTableComponent } from 'GammaLib';
import { InteractionServiceAgent } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-basket-list.component.html',
  styleUrls: ['./page-basket-list.component.scss']
})
export class PageBasketListComponent extends BaseTableComponent {

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngAfterViewInit() {
	  
  }

  openUserDialog() {
	  
  }

  deleteUser() {
	  
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._interactionService.getMessageList(
        InteractionServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._router.navigate([UiPath.person.basket.creation]);
  }

  public edit(item: any) {
    this._router.navigate([UiPath.person.basket.edition + '/' + item.id]);
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
  }
}