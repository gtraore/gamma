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

const moment = moment_;

@Component({
  templateUrl: './page-message-group.component.html',
  styleUrls: ['./page-messages.component.scss'],
})
export class PageMessageGroupComponent implements AfterViewInit, AfterViewChecked {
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
  public groupConversation: InteractionServiceAgent.ConversationItem;
  public openSenderHandler = this.openSenderContent.bind(this);
  public closeSenderHandler = this.closeSenderContent.bind(this);
  public openHandler = this.openContent.bind(this);
  public closeHandler = this.closeContent.bind(this);
  public openPersonEventHandler = this.openPersonEvent.bind(this);
  public canPublish: boolean = false;

  constructor(
    protected _cd: ChangeDetectorRef,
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
            return this._interactionService.getGroupConversation(id);
          } else {
            return observableOf(new InteractionServiceAgent.ConversationItem());
          }
        })
      )
      .subscribe((conversation : InteractionServiceAgent.ConversationItem) => {
        this.groupConversation = conversation;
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
      var moreLessSenderActions = this._elementRef.nativeElement.querySelectorAll(`[class*="message-sender-listener-"]`);
      moreLessSenderActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openSenderHandler);
      });
      var moreLessActions = this._elementRef.nativeElement.querySelectorAll(`[class*="message-listener-"]`);
      moreLessActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openHandler);
      });
      var personActions = this._elementRef.nativeElement.querySelectorAll(`[class*="person-listener-"]`);
      personActions.forEach((person) => {
        person.addEventListener('click', this.openPersonEventHandler);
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
      var moreLessSenderActions = this._elementRef.nativeElement.querySelectorAll(`[class*="message-sender-listener-"]`);
      moreLessSenderActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openSenderHandler);
      });
      var moreLessActions = this._elementRef.nativeElement.querySelectorAll(`[class*="message-listener-"]`);
      moreLessActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openHandler);
      });
      var personActions = this._elementRef.nativeElement.querySelectorAll(`[class*="person-listener-"]`);
      personActions.forEach((person) => {
        person.addEventListener('click', this.openPersonEventHandler);
      });
      this.eventsToRefresh = false;
    }
  }

  public openGroup(){
    this._router.navigate([UiPath.person.messages.viewGroup + '/' + this.groupConversation.groupId]);
  }

  public sendMessage() {
    if (this.newContent != null && this.newContent != "") {
      this._store.dispatch(showLoading());

      let newMessage = new InteractionServiceAgent.MessageDetail();
  
      newMessage.type = InteractionServiceAgent.MessageType.Group;
      newMessage.status = InteractionServiceAgent.MessageStatus.Active;
      newMessage.senderUserId = this._authService.getUserId();
      newMessage.groupConversationId = this.groupConversation.id;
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
      return content.substring(0, 200) + `... <a id="message-sender-listener-` + messageElementId.replace("message-content-","") + `" class="message-sender-listener-` + messageElementId.replace("message-content-","") + `">plus</a>`;
    }
  }

  public toDisplayContentWithName(userId : string, userName : string, content : string, messageElementId : string) {
    if(content.length <= 200){
      return `<h4 class="person-name"><a id="person-listener-` + messageElementId.replace("message-content-","") + `" class="person-listener-` + userId + `">` + userName + `</a></h4>` + content;
    }
    else{
      return `<h4 class="person-name"><a id="person-listener-` + messageElementId.replace("message-content-","") + `" class="person-listener-` + userId + `">` + userName + `</a></h4>` + content.substring(0, 200) + `... <a id="message-listener-` + messageElementId.replace("message-content-","") + `" class="message-listener-` + messageElementId.replace("message-content-","") + `">plus</a>`;
    }
  }
  
  public openPerson(personId : string){
    this._router.navigate([UiPath.person.networks.person + '/' + personId]);
  }

  public openPersonEvent(event){
    var personId = event.target.getAttribute('class').replace("person-listener-","");
    this._router.navigate([UiPath.person.networks.person + '/' + personId]);
  }

  public openSenderContent(event) {
    var messageId = event.target.getAttribute('class').replace("message-sender-listener-","");
    var messageContentElement = document.getElementById("message-content-" + messageId);
    if(messageContentElement){
      var modifiedMessage = this.contents.find(x => x.id === messageId);
      messageContentElement.innerHTML = modifiedMessage.content + ` <a id="message-sender-listener-` + messageId + `" class="message-sender-listener-` + messageId + `">moins</a>`;
      event.target.removeEventListener('click', this.openSenderHandler);
      var messageListenerElement = document.getElementById("message-sender-listener-" + messageId);
      if(messageListenerElement){
        messageListenerElement.addEventListener('click', this.closeSenderHandler);
      }
    }
  }

  public closeSenderContent(event) {
    var messageId = event.target.getAttribute('class').replace("message-sender-listener-","");
    var messageContentElement = document.getElementById("message-content-" + messageId);
    if(messageContentElement){
      var modifiedMessage = this.contents.find(x => x.id === messageId);
      messageContentElement.innerHTML = modifiedMessage.content.substring(0, 200) + `... <a id="message-sender-listener-` + messageId + `" class="message-sender-listener-` + messageId + `">plus</a>`;
      event.target.removeEventListener('click', this.closeSenderHandler);
      var messageListenerElement = document.getElementById("message-sender-listener-" + messageId);
      if(messageListenerElement){
        messageListenerElement.addEventListener('click', this.openSenderHandler);
      }
    }
  }

  public openContent(event) {
    var messageId = event.target.getAttribute('class').replace("message-listener-","");
    var messageContentElement = document.getElementById("message-content-" + messageId);
    if(messageContentElement){
      var modifiedMessage = this.contents.find(x => x.id === messageId);
      messageContentElement.innerHTML = `<h4 class="person-name"><a id="person-listener-` + messageId + `" class="person-listener-` + modifiedMessage.senderUserId + `">` + modifiedMessage.senderUserName + `</a></h4>` + modifiedMessage.content + ` <a id="message-listener-` + messageId + `" class="message-listener-` + messageId + `">moins</a>`;
      event.target.removeEventListener('click', this.openHandler);
      var messageListenerElement = document.getElementById("message-listener-" + messageId);
      if(messageListenerElement){
        messageListenerElement.addEventListener('click', this.closeHandler);
      }
      var personListenerElement = document.getElementById("person-listener-" + messageId);
      if(personListenerElement){
        personListenerElement.addEventListener('click', this.openPersonEventHandler);
      }
    }
  }

  public closeContent(event) {
    var messageId = event.target.getAttribute('class').replace("message-listener-","");
    var messageContentElement = document.getElementById("message-content-" + messageId);
    if(messageContentElement){
      var modifiedMessage = this.contents.find(x => x.id === messageId);
      messageContentElement.innerHTML = `<h4 class="person-name"><a id="person-listener-` + messageId + `" class="person-listener-` + modifiedMessage.senderUserId + `">` + modifiedMessage.senderUserName + `</a></h4>` + modifiedMessage.content.substring(0, 200) + `... <a id="message-listener-` + messageId + `" class="message-listener-` + messageId + `">plus</a>`;
      event.target.removeEventListener('click', this.closeHandler);
      var messageListenerElement = document.getElementById("message-listener-" + messageId);
      if(messageListenerElement){
        messageListenerElement.addEventListener('click', this.openHandler);
      }
      var personListenerElement = document.getElementById("person-listener-" + messageId);
      if(personListenerElement){
        personListenerElement.addEventListener('click', this.openPersonEventHandler);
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
    this._router.navigate([UiPath.person.messages.groups]);
  }
  
  private _getMessageList(){
    let pagingSearch = new InteractionServiceAgent.PagingSearch();
    pagingSearch.pageIndex = this.pageOffset - 1;
    pagingSearch.pageSize = this.pageSize;
    pagingSearch.messageType = InteractionServiceAgent.MessageType.Group;
    pagingSearch.filters = { groupConversationId: this.groupConversation.id };
    this._interactionService.getMessageList(pagingSearch).subscribe((searchResult) => {
        this.contents = searchResult.results;
        this.newContent = "";
      });
  }

  public _getMoreMessage(){
    if(this.total > (this.pageOffset * this.pageSize)){
      this._store.dispatch(showLoading());
      this.pageOffset++;
      let pagingSearch = new InteractionServiceAgent.PagingSearch();
      pagingSearch.pageIndex = this.pageOffset - 1;
      pagingSearch.pageSize = this.pageSize;
      pagingSearch.messageType = InteractionServiceAgent.MessageType.Group;
      pagingSearch.filters = { groupConversationId: this.groupConversation.id };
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