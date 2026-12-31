import {
  AfterViewChecked,
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  ElementRef,
  OnInit,
  ViewChild
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { NgScrollbar } from 'ngx-scrollbar';
import { BaseTableComponent } from 'GammaLib';
import { AuthService, InteractionServiceAgent } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { Tabs } from './communities-tab.component';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-communities-invitation.component.html',
  styleUrls: ['./page-communities.component.scss']
})
export class PageCommunitiesInvitationComponent extends BaseTableComponent implements AfterViewChecked, AfterViewInit, OnInit {
  @ViewChild(NgScrollbar, { static: true }) scrollbar: NgScrollbar;
  @ViewChild('communityList', { static: false }) communityList: any;

  navs = Tabs;
  public openHandler = this.openCommunityDescription.bind(this);

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _elementRef: ElementRef,
    private _authService: AuthService,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngAfterViewInit() {
    this.triggerSearch();
  }

  ngAfterViewChecked(){
    if (this.communityList && this.initCompleted) {
      var moreLessActions = this._elementRef.nativeElement.querySelectorAll(`[class*="description-listener-"]`);
      moreLessActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openHandler);
      });
      var container = this._elementRef.nativeElement.querySelector("#community-container");
      container.addEventListener('ps-y-reach-end', (event) => {
        if(event.target.scrollTop != 0){
          this._getMoreCommunities();
        }
      });
      this.initCompleted = false;
    }
    
    if (this.eventsToRefresh){
      var moreLessActions = this._elementRef.nativeElement.querySelectorAll(`[class*="description-listener-"]`);
      moreLessActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openHandler);
      });
      this.eventsToRefresh = false;
    }
  }

  declineInvitation(communityId: string) {
    this._interactionService.declineInvitation(InteractionServiceAgent.CommunityRequest.fromJS({
      id: this._authService.getUserId(), communityId: communityId
    })).subscribe((data: any) => {
      this.triggerSearch();
      this._cd.markForCheck();
    });
  }

  openConversation(communityId: string) {
      this._interactionService.searchCommunityConversation(communityId).subscribe((conversation) => {
        this._router.navigate([UiPath.person.messages.community + '/' + conversation.id]);
      },
      (error) => {
        this._store.dispatch(NotificationActions.showError({message: error.message}));
      }
    );
  }

  acceptInvitation(communityId: string) {
    this._interactionService.acceptInvitation(InteractionServiceAgent.CommunityRequest.fromJS({
      id: this._authService.getUserId(), communityId: communityId
    })).subscribe((data: any) => {
      this.triggerSearch();
      this._cd.markForCheck();
    });
  }

  create(){
    this._router.navigate([UiPath.person.communities.new]);
  }

  openCommunity(communityId : string){
    this._router.navigate([UiPath.person.communities.view + '/' + communityId]);
  }

  public openCommunityDescription(event){
    var communityId = event.target.getAttribute('class').replace("description-listener-","");
    this._router.navigate([UiPath.person.communities.view + '/' + communityId]);
  }

  public toDisplayDescription(description : string, communityElementId : string) {
    if(!description){
      return description;
    }
    if(description.length <= 100){
      return description;
    }
    else{
      return description.substring(0, 100) + `... <a id="description-listener-` + communityElementId.replace("community-description-","") + `" class="description-listener-` + communityElementId.replace("community-description-","") + `">plus</a>`;
    }
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      keywords: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._interactionService.getCommunityInvitationList(
        InteractionServiceAgent.PagingSearch.fromJS(criteria));
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
  }

  private _getMoreCommunities(){
    if(this.total > ((this.pageOffset + 1) * this.pageSize)){
      this.loadMore();
    }
  }
}