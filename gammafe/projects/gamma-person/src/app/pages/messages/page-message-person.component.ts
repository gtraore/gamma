import { ChangeDetectorRef, Component, ElementRef, ViewChild, AfterViewInit, AfterViewChecked } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MatList } from '@angular/material/list';
import { of as observableOf, map, switchMap } from 'rxjs';
import { NgScrollbar } from 'ngx-scrollbar';
import { Store } from '@ngrx/store';
import * as moment_ from 'moment';
import { AuthService, InteractionServiceAgent, CustomDateAdapter } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { UiPath } from '../ui-path';
import { MessagingService } from '../../service/messaging.service';

const moment = moment_;

@Component({
  templateUrl: './page-message-person.component.html',
  styleUrls: ['./page-messages.component.scss'],
})
export class PageMessagePersonComponent implements AfterViewInit, AfterViewChecked {
  @ViewChild(NgScrollbar, { static: true }) scrollbar: NgScrollbar;
  @ViewChild('messageList', { static: false }) messageList: MatList;

  private scrolledToBottom = false;
  private scrollEndReached = false;
  private eventsToRefresh = false;
  private total: number = 0;
  private pageSize: number = 20;
  private pageOffset: number = 1;
  public show = false;
  public form: FormGroup;
  public contents: Array<InteractionServiceAgent.MessageItem>;
  public newContent: string;
  public personConversation: InteractionServiceAgent.ConversationItem;
  public openHandler = this.openContent.bind(this);
  public closeHandler = this.closeContent.bind(this);
  public canPublish: boolean = false;
  message;

  constructor(
    protected _cd: ChangeDetectorRef,
    private _messagingService: MessagingService,
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _elementRef: ElementRef,
    private _dateAdapter: CustomDateAdapter,
    private _authService: AuthService,
    private _interactionService: InteractionServiceAgent.HttpService 
  ) {
    this.form = this._formBuilder.group({
    });
  }

  ngOnInit() {
    this._route.params
      .pipe(
        map((params: Params) => params['id']),
        switchMap((id: string) => {
          if (id) {
            return this._interactionService.getPersonConversation(id);
          } else {
            return observableOf(new InteractionServiceAgent.ConversationItem());
          }
        })
      )
      .subscribe((conversation : InteractionServiceAgent.ConversationItem) => {
        this.personConversation = conversation;
        this._getMessageList();
      });
  }

  ngAfterViewInit(){
    this.scrollbar.scrolled.subscribe(() => {
      this.scrolledToBottom = true;
    });
  }

  ngAfterViewChecked(){
    if (this.messageList && !this.scrolledToBottom) {
      this.scrollbar.scrollTo({ bottom: 0 });
      var moreLessActions = this._elementRef.nativeElement.querySelectorAll(`[class*="message-listener-"]`);
      moreLessActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openHandler);
      });
      var container = this._elementRef.nativeElement.querySelector("#message-container");
      container.addEventListener('ps-y-reach-start', (event) => {
        if(!this.scrollEndReached){
          this.scrollEndReached = true;
          this._getMoreMessage();
        }
      });
    }
    if (this.eventsToRefresh){
      var moreLessActions = this._elementRef.nativeElement.querySelectorAll(`[class*="message-listener-"]`);
      moreLessActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openHandler);
      });
      this.eventsToRefresh = false;
    }
  }

  public sendMessage() {
    if (this.newContent != null && this.newContent != "") {
      this._store.dispatch(showLoading());

      let newMessage = new InteractionServiceAgent.MessageDetail();
  
      newMessage.type = InteractionServiceAgent.MessageType.Person;
      newMessage.status = InteractionServiceAgent.MessageStatus.Active;
      newMessage.senderUserId = this._authService.getUserId();
      newMessage.personConversationId = this.personConversation.id;
      newMessage.content = this.newContent;
  
      this._interactionService.createMessage(newMessage).subscribe((messageItem) => {
            this.scrolledToBottom = false;
            this.canPublish = false;
            this.contents.push(messageItem);
            this.newContent = "";
            this._cd.detectChanges();
            this._store.dispatch(hideLoading());
          },
          (error) => {
            this._store.dispatch(NotificationActions.showError({message: error.message}));
            this._store.dispatch(hideLoading());
          }
        );
    }
  }

  public openPerson(){
    this._router.navigate([UiPath.person.networks.person + '/' + this.personConversation.personId]);
  }

  public switchFormat(elementId : string){
    let element = document.getElementById(elementId);  
    if(element && elementId.startsWith("message-info-")){
      var modifiedMessage = this.contents.find(x => x.id === elementId.replace("message-info-",""));
      if(element.innerText.startsWith("il")){
        element.innerText = this._dateAdapter.format(moment(modifiedMessage.creationTime));
      }
      else{
        element.innerText = this.toDisplayFormat(modifiedMessage.creationTime);
      }
    }
  }

  public toDisplayFormat(date : Date) {
    var now = new Date();
    var now_utc = Date.UTC(now.getUTCFullYear(), now.getUTCMonth(),
                    now.getUTCDate(), now.getUTCHours(),
                    now.getUTCMinutes(), now.getUTCSeconds());
    return this._dateAdapter.getDateDelta(date, new Date(now_utc));
  }

  public toDisplayContent(content : string, messageElementId : string) {
    if(content.length <= 200){
      return content;
    }
    else{
      return content.substring(0, 200) + `... <a id="message-listener-` + messageElementId.replace("message-content-","") + `" class="message-listener-` + messageElementId.replace("message-content-","") + `">plus</a>`;
    }
  }

  public openContent(event) {
    var messageId = event.target.getAttribute('class').replace("message-listener-","");
    var messageContentElement = document.getElementById("message-content-" + messageId);
    if(messageContentElement){
      var modifiedMessage = this.contents.find(x => x.id === messageId);
      messageContentElement.innerHTML = modifiedMessage.content + ` <a id="message-listener-` + messageId + `" class="message-listener-` + messageId + `">moins</a>`;
      event.target.removeEventListener('click', this.openHandler);
      var messageListenerElement = document.getElementById("message-listener-" + messageId);
      if(messageListenerElement){
        messageListenerElement.addEventListener('click', this.closeHandler);
      }
    }
  }

  public closeContent(event) {
    var messageId = event.target.getAttribute('class').replace("message-listener-","");
    var messageContentElement = document.getElementById("message-content-" + messageId);
    if(messageContentElement){
      var modifiedMessage = this.contents.find(x => x.id === messageId);
      messageContentElement.innerHTML = modifiedMessage.content.substring(0, 200) + `... <a id="message-listener-` + messageId + `" class="message-listener-` + messageId + `">plus</a>`;
      event.target.removeEventListener('click', this.closeHandler);
      var messageListenerElement = document.getElementById("message-listener-" + messageId);
      if(messageListenerElement){
        messageListenerElement.addEventListener('click', this.openHandler);
      }
    }
  }
  
  public onNewContentChange(event: any) {
    this.canPublish = event.length > 0;
  }

  public isSender(senderUserId: string) {
    return this._authService.getUserId() == senderUserId;
  }

  public goBack() {
    this._router.navigate([UiPath.person.messages.persons]);
  }

  private _getMessageList(){
    let pagingSearch = new InteractionServiceAgent.PagingSearch();
    pagingSearch.pageIndex = this.pageOffset - 1;
    pagingSearch.pageSize = this.pageSize;
    pagingSearch.messageType = InteractionServiceAgent.MessageType.Person;
    pagingSearch.filters = { personConversationId: this.personConversation.id };
    this._interactionService.getMessageList(pagingSearch).subscribe((searchResult) => {
        this.contents = searchResult.results;
        this.total = searchResult.totalCount;
        //this._messagingService.requestPermission();
        //this._messagingService.receiveMessage();
        this.newContent = "";
        //this.message = this._messagingService.currentMessage;
      });
  }

  public _getMoreMessage(){
    if(this.total > (this.pageOffset * this.pageSize)){
      this._store.dispatch(showLoading());
      this.pageOffset++;
      let pagingSearch = new InteractionServiceAgent.PagingSearch();
      pagingSearch.pageIndex = this.pageOffset - 1;
      pagingSearch.pageSize = this.pageSize;
      pagingSearch.messageType = InteractionServiceAgent.MessageType.Person;
      pagingSearch.filters = { personConversationId: this.personConversation.id };
      this._interactionService.getMessageList(pagingSearch).subscribe((searchResult) => {
          this.contents = searchResult.results.concat(this.contents);
          this.total = searchResult.totalCount;
          this.eventsToRefresh = true;
          this.scrollEndReached = false;
          this._store.dispatch(hideLoading());
        });
    }
  }
}