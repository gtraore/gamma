import {
  ChangeDetectorRef,
  Component
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { ShoppingServiceAgent } from 'GammaLib';
import { BaseTableComponent } from 'GammaLib'; 
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-commands-list.component.html',
  styleUrls: ['./page-commands-list.component.scss']
})
export class PageCommandsListComponent extends BaseTableComponent {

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
    this.triggerSearch();
  }
  
  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._shoppingService.getCommandList(
        ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }

  public edit(command: any) {
    this._router.navigate([UiPath.person.commands.edition + '/' + command.id]);
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
  }
}