import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  ViewChild
} from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MatTab } from '@angular/material/tabs';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { BaseTableComponent } from 'GammaLib';
import { AdministrationServiceAgent } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-proposals-list.component.html',
  styleUrls: ['./page-proposals-list.component.scss']
})
export class PageProposalsListComponent extends BaseTableComponent {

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
    return this._administrationService.getRevisionList(
        AdministrationServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._router.navigate([UiPath.person.proposals.creation]);
  }

  public edit(proposal: any) {
    this._router.navigate([UiPath.person.proposals.edition + '/' + proposal.id]);
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
  }
}