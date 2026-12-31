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
import { Tabs } from './networks-tab.component';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-networks-list.component.html',
  styleUrls: ['./page-networks.component.scss']
})
export class PageNetworksListComponent extends BaseTableComponent implements AfterViewChecked, AfterViewInit, OnInit {
  @ViewChild(NgScrollbar, { static: true }) scrollbar: NgScrollbar;
  @ViewChild('personList', { static: false }) personList: any;

  navs = Tabs;
  private eventInitialised = false;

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

  override ngOnInit() {
    
  }

  override ngAfterViewInit() {
    this.triggerSearch();
  }

  ngAfterViewChecked(){
    if (this.personList && !this.eventInitialised) {
      var container = this._elementRef.nativeElement.querySelector("#person-container");
      container.addEventListener('ps-y-reach-end', (event) => {
        if(event.target.scrollTop != 0){
          this._getMorePerson();
        }
      });
      this.eventInitialised = true;
    }
  }

  public deleteCircle(personId: string) {
    this._interactionService.deleteCircle(InteractionServiceAgent.CircleRequest.fromJS({
      id: this._authService.getUserReferenceId(), linkedId: personId
    })).subscribe((data: any) => {
      this.triggerSearch();
      this._cd.markForCheck();
    });
  }

  public openConversation(userId: string) {
      this._interactionService.searchPersonConversation(userId).subscribe((conversation) => {
        this._router.navigate([UiPath.person.messages.person + '/' + conversation.id]);
      },
      (error) => {
        this._store.dispatch(NotificationActions.showError({message: error.message}));
      }
    );
  }

  public openPerson(personId : string){
    this._router.navigate([UiPath.person.networks.person + '/' + personId]);
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      keywords: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._interactionService.getNetworkList(
        InteractionServiceAgent.PagingSearch.fromJS(criteria));
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
  }

  private _getMorePerson(){
    if(this.total > ((this.pageOffset + 1) * this.pageSize)){
      this.loadMore();
    }
  }
}