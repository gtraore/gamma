import {
  ChangeDetectorRef,
  Component
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { BaseTableComponent } from 'GammaLib';
import { AdministrationServiceAgent } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-contracts-list.component.html',
  styleUrls: ['./page-contracts-list.component.scss']
})
export class PageContractsListComponent extends BaseTableComponent {

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _administrationService: AdministrationServiceAgent.HttpService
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
    return this._administrationService.getContractList(
        AdministrationServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._router.navigate([UiPath.person.contracts.creation]);
  }

  public edit(contract: any) {
    this._router.navigate([UiPath.person.contracts.edition + '/' + contract.id]);
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
  }
}