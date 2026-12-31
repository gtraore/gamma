import {
  AfterViewChecked,
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  ElementRef,
  HostListener,
  OnInit,
  ViewChild
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { MatList } from '@angular/material/list';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { NgScrollbar } from 'ngx-scrollbar';
import { BaseTableComponent } from 'GammaLib';
import { InteractionServiceAgent } from 'GammaLib';
import { Tabs } from './messages-tab.component';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-messages-community.component.html',
  styleUrls: ['./page-messages.component.scss']
})
export class PageMessagesCommunityComponent extends BaseTableComponent implements AfterViewChecked, AfterViewInit, OnInit  {
  @ViewChild(NgScrollbar, { static: true }) scrollbar: NgScrollbar;
  @ViewChild('messageList', { static: false }) messageList: MatList;

  navs = Tabs;
  private eventInitialised = false;
  public userImage = 'assets/img/users/default-user.jpg';
  public fullDisplay: boolean = false;

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _elementRef: ElementRef,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngOnInit() {
    if(window.innerWidth > 960){
      this.fullDisplay= true;
    }
  }

  override ngAfterViewInit() {
    this.triggerSearch();
  }

  ngAfterViewChecked(){
    if (this.messageList && !this.eventInitialised) {
      var container = this._elementRef.nativeElement.querySelector("#message-container");
      container.addEventListener('ps-y-reach-end', (event) => {
        if(event.target.scrollTop != 0){
          this._getMoreMessage();
        }
      });
      this.eventInitialised = true;
    }
  }

  public create() {
    this._router.navigate([UiPath.person.messages.selection]);
  }

  public open(conversation : any) {
    this._router.navigate([UiPath.person.messages.community + '/' + conversation.id]);
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      keywords: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    return this._interactionService.getCommunityConversationList(
        InteractionServiceAgent.PagingSearch.fromJS(criteria));
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
  }

  private _getMoreMessage(){
    if(this.total > ((this.pageOffset + 1) * this.pageSize)){
      this.loadMore();
    }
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