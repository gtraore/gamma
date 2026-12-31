import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  HostListener,
  OnInit,
  ViewChild
} from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MatTab } from '@angular/material/tabs';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, of as observableOf, combineLatest, fromEvent } from 'rxjs';
import { BaseTableComponent } from 'GammaLib';
import { InteractionServiceAgent } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-community-selection.component.html',
  styleUrls: ['./page-communities.component.scss']
})
export class PageCommunitySelectionComponent extends BaseTableComponent implements OnInit  {
  public userImage = 'assets/img/users/default-user.jpg';
  public communityId : string;
  public selectedItems: any;
  public fullDisplay: boolean = false;
  public canContinue: boolean = false;

  constructor(
    private _route: ActivatedRoute,
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngOnInit() {
    if(window.innerWidth > 960){
      this.fullDisplay= true;
    }
    this._route.params.subscribe(params => {
      this.communityId = params['id'];
    });
  }

  override ngAfterViewInit() {
    this.triggerSearch();
  }

  public onContinue() {
    let request = new InteractionServiceAgent.CommunityInvitationRequest();

    request.communityId = this.communityId;
    request.userIds = this.selectedItems;

    this._interactionService.sendInvitations(request).subscribe((community) => {
          this._router.navigate([UiPath.person.communities.view + '/' + community.id]);
        },
        (error) => {
          this._store.dispatch(NotificationActions.showError({message: error.message}));
        }
      );
  }

  public onCancel(){
    this._router.navigate([UiPath.person.communities.list]);
  }
  
  onListSelectionChange(event: any) {
    this.canContinue = event.source.selectedOptions.selected.length > 0;
    this.selectedItems = event.source.selectedOptions.selected.filter(o => o.selected).map(o => o.value);
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      keywords: null,
      excludeCommunityId: this.communityId
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    this.searchForm.patchValue(criteria);
    criteria = {
      pageSize: 0,
      pageIndex: -1,
      filters: this.searchForm.value,
      sort: null
    };
    return this._interactionService.getNetworkList(
        InteractionServiceAgent.PagingSearch.fromJS(criteria));
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
    criteria.excludeCommunityId = this.communityId;
  }
  
  @HostListener('window:resize')
  public onWindowResize():void {
    if(window.innerWidth > 960){
      this.fullDisplay = true;
    }
    else{
      this.fullDisplay = false;
    }
  }
}