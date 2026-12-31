import { 
  ChangeDetectorRef,
  Component, ElementRef, AfterViewInit, AfterViewChecked, 
  HostListener 
} from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { of as observableOf, map, switchMap } from 'rxjs';
import { Store } from '@ngrx/store';
import * as moment_ from 'moment';
import { AuthService, InteractionServiceAgent, CustomDateAdapter } from 'GammaLib';
import { PublicationVisibilityList } from 'GammaLib';
import { IAppState } from 'GammaLib';
import { validateForm } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { UiPath } from '../ui-path';
import { SharePublicationDialog } from './share-publication.dialog';

const moment = moment_;

@Component({
  templateUrl: './page-publication-detail.component.html',
  styleUrls: ['./page-publications.component.scss']
})
export class PagePublicationDetailComponent implements AfterViewInit, AfterViewChecked {
  private initialisedCommentListeners = false;
  private initialisedResponseListeners = false;
  public form: FormGroup;
  public publicationDetail: InteractionServiceAgent.PublicationDetail;
  public publication: InteractionServiceAgent.PublicationDetail;
  public visibilityList = PublicationVisibilityList;
  public likeReaction = InteractionServiceAgent.ReactionType.Like;
  public loveReaction = InteractionServiceAgent.ReactionType.Love;
  public hahaReaction = InteractionServiceAgent.ReactionType.Haha;
  public careReaction = InteractionServiceAgent.ReactionType.Care;
  public wowReaction = InteractionServiceAgent.ReactionType.Wow;
  public sadReaction = InteractionServiceAgent.ReactionType.Sad;
  public angryReaction = InteractionServiceAgent.ReactionType.Angry;
  public fullDisplay: boolean = false;
  public openCommentHandler = this.openCommentContent.bind(this);
  public closeCommentHandler = this.closeCommentContent.bind(this);
  public openResponseHandler = this.openResponseContent.bind(this);
  public closeResponseHandler = this.closeResponseContent.bind(this);
  public canPublish: boolean = false;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _elementRef: ElementRef,
    private _dialog: MatDialog,
    private _dateAdapter: CustomDateAdapter,
    private _authService: AuthService,
    private _cd: ChangeDetectorRef,
    private _interactionService: InteractionServiceAgent.HttpService 
  ) {
    this.form = this._formBuilder.group({
      newComment: null
    });
  }
  
  ngOnInit() {
    if(window.innerWidth > 960){
      this.fullDisplay= true;
    }
    this._route.params
      .pipe(
        map((params: Params) => params['id']),
        switchMap((id: string) => {
          if (id) {
            let publicationReq = new InteractionServiceAgent.PublicationRequest();
            publicationReq.id = id;
            publicationReq.type = InteractionServiceAgent.PublicationType.Person;
            return this._interactionService.getPublication(publicationReq);
          } else {
            return observableOf(new InteractionServiceAgent.PublicationDetail());
          }
        })
      )
      .subscribe((publicationDetail: InteractionServiceAgent.PublicationDetail) => {
        this.publicationDetail = publicationDetail;
        this.publication = InteractionServiceAgent.PublicationDetail.fromJS(publicationDetail);
        this.form.patchValue({
        });
      });
  }

  ngAfterViewInit(){

  }

  ngAfterViewChecked(){
    var moreLessCommentActions = this._elementRef.nativeElement.querySelectorAll(`[class*="comment-listener-"]`);
    if (moreLessCommentActions.length > 0 && !this.initialisedCommentListeners) {
      moreLessCommentActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openCommentHandler);
      });
      this.initialisedCommentListeners = true;
    }
    var moreLessResponseActions = this._elementRef.nativeElement.querySelectorAll(`[class*="response-listener-"]`);
    if (moreLessResponseActions.length > 0 && !this.initialisedResponseListeners) {
      moreLessResponseActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openResponseHandler);
      });
      this.initialisedResponseListeners = true;
    }
  }

  public get isCreation() {
    return !this.publication || !this.publication.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      let observable;
      if (!this.publication.id) {
        observable = this._interactionService.createPublication(this.publication);

      } else {
        observable = this._interactionService.updatePublication(this.publication);
      }

      observable
        .subscribe(
          () => {
            this._router.navigate([UiPath.person.publications.list]);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public onNewCommentCancel(){
    this._router.navigate([UiPath.person.publications.list]);
  }

  public onNewCommentSend(){
    this._store.dispatch(showLoading());
  
    let newComment = new InteractionServiceAgent.CommentDetail();
  
	  newComment.type = InteractionServiceAgent.InteractionReferenceType.UserPublication;
    newComment.userId = this._authService.getUserId();
    newComment.personId = this._authService.getUserReferenceId();
    newComment.userPublicationId = this.publicationDetail.id;
    newComment.content = this.form.value.newComment;
	
    this._interactionService.createComment(newComment).subscribe(
        (publicationDetail) => {
          this.publicationDetail = publicationDetail;
          this.publication = InteractionServiceAgent.PublicationDetail.fromJS(publicationDetail);
          this._initForm();
        },
        (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
      )
      .add(() => this._store.dispatch(hideLoading()));
  }

  public onPublicationReaction(reaction : string){
    this._store.dispatch(showLoading());
  
    let newReaction = new InteractionServiceAgent.ReactionDetail();
  
	  newReaction.referenceType = InteractionServiceAgent.InteractionReferenceType.UserPublication;
    newReaction.userId = this._authService.getUserId();
    newReaction.personId = this._authService.getUserReferenceId();
    newReaction.userPublicationId = this.publicationDetail.id;
	
    if(reaction == 'like'){
      newReaction.type = InteractionServiceAgent.ReactionType.Like;
    }
    else if(reaction == 'love'){
      newReaction.type = InteractionServiceAgent.ReactionType.Love;
    }
    else if(reaction == 'haha'){
      newReaction.type = InteractionServiceAgent.ReactionType.Haha;
    }
    else if(reaction == 'wow'){
      newReaction.type = InteractionServiceAgent.ReactionType.Wow;
    }
    else if(reaction == 'care'){
      newReaction.type = InteractionServiceAgent.ReactionType.Care;
    }
    else if(reaction == 'sad'){
      newReaction.type = InteractionServiceAgent.ReactionType.Sad;
    }
    else if(reaction == 'angry'){
      newReaction.type = InteractionServiceAgent.ReactionType.Angry;
    }
	
    this._interactionService.createReaction("PublicationDetail", newReaction).subscribe(
        (publicationDetail) => {
          if (publicationDetail) {
            this.publicationDetail = publicationDetail;
            this.publication = InteractionServiceAgent.PublicationDetail.fromJS(this.publicationDetail);
          }
        },
        (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
      )
      .add(() => this._store.dispatch(hideLoading()));
  }

  public onPublicationShare(){
    this._dialog.open(SharePublicationDialog, {
      width: '400px',
      data: { publicationId : this.publicationDetail.id, returnType : "PublicationDetail" }
    }).afterClosed().subscribe(publicationDetail => {
      if (publicationDetail) {
        this.publicationDetail = publicationDetail;
        this.publication = InteractionServiceAgent.PublicationDetail.fromJS(this.publicationDetail);
      }
    });
  }

  public onCommentReaction(reaction : string, commentId : string){
    this._store.dispatch(showLoading());
  
    let newReaction = new InteractionServiceAgent.ReactionDetail();
  
	  newReaction.referenceType = InteractionServiceAgent.InteractionReferenceType.Comment;
    newReaction.reactionReferenceType = InteractionServiceAgent.ReactionReferenceType.UserPublicationComment;
    newReaction.userId = this._authService.getUserId();
    newReaction.personId = this._authService.getUserReferenceId();
    newReaction.referenceId = commentId;
	
    if(reaction == 'like'){
      newReaction.type = InteractionServiceAgent.ReactionType.Like;
    }
    else if(reaction == 'love'){
      newReaction.type = InteractionServiceAgent.ReactionType.Love;
    }
    else if(reaction == 'haha'){
      newReaction.type = InteractionServiceAgent.ReactionType.Haha;
    }
    else if(reaction == 'wow'){
      newReaction.type = InteractionServiceAgent.ReactionType.Wow;
    }
    else if(reaction == 'care'){
      newReaction.type = InteractionServiceAgent.ReactionType.Care;
    }
    else if(reaction == 'sad'){
      newReaction.type = InteractionServiceAgent.ReactionType.Sad;
    }
    else if(reaction == 'angry'){
      newReaction.type = InteractionServiceAgent.ReactionType.Angry;
    }
	
    this._interactionService.createReaction("CommentItem", newReaction).subscribe(
        (commentItem) => {
          if (commentItem) {
            this._refreshCommentItem(commentItem);
          }
        },
        (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
      )
      .add(() => this._store.dispatch(hideLoading()));
  }

  public openPerson(personId : string){
    this._router.navigate([UiPath.person.networks.person + '/' + personId]);
  }

  public switchFormat(elementId : string){
    let element = document.getElementById(elementId);  
    if(element && elementId == "publisher-info"){
      if(element.innerText.startsWith("il")){
        element.innerText = this._dateAdapter.format(moment(this.publicationDetail.creationTime));
      }
      else{
        element.innerText = this.toDisplayFormat(this.publicationDetail.creationTime);
      }
    }
    else if(element && elementId == "shared-publisher-info"){
      if(element.innerText.startsWith("il")){
        element.innerText = this._dateAdapter.format(moment(this.publicationDetail.sharedCreationTime));
      }
      else{
        element.innerText = this.toDisplayFormat(this.publicationDetail.sharedCreationTime);
      }
    }
    else if(element && elementId.startsWith("comment-info-")){
      var modifiedComment = this.publicationDetail.comments.find(x => x.id === elementId.replace("comment-info-",""));
      if(element.innerText.startsWith("il")){
        element.innerText = this._dateAdapter.format(moment(modifiedComment.creationTime));
      }
      else{
        element.innerText = this.toDisplayFormat(modifiedComment.creationTime);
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

  public toDisplayCommentContent(content : string, commentElementId : string) {
    if(!content){
      return content;
    }
    if(content.length <= 200){
      return content;
    }
    else{
      return content.substring(0, 200) + `... <a id="comment-listener-` + commentElementId.replace("comment-content-","") + `" class="comment-listener-` + commentElementId.replace("comment-content-","") + `">plus</a>`;
    }
  }

  public toDisplayResponseContent(content : string, responseElementId : string) {
    /*if(!content){
      return content;
    }
    if(content.length <= 200){
      return content;
    }
    else{
      return content.substring(0, 200) + `... <a id="response-listener-` + responseElementId.replace("response-content-","") + `" class="response-listener-` + responseElementId.replace("response-content-","") + `">plus</a>`;
    }*/
  }

  public openCommentContent(event) {
    var commentId = event.target.getAttribute('class').replace("comment-listener-","");
    var commentContentElement = document.getElementById("comment-content-" + commentId);
    if(commentContentElement){
      var modifiedComment = this.publicationDetail.comments.find(x => x.id === commentId);
      commentContentElement.innerHTML = modifiedComment.content + ` <a id="comment-listener-` + commentId + `" class="comment-listener-` + commentId + `">moins</a>`;
      event.target.removeEventListener('click', this.openCommentHandler);
      var commentListenerElement = document.getElementById("comment-listener-" + commentId);
      if(commentListenerElement){
        commentListenerElement.addEventListener('click', this.closeCommentHandler);
      }
    }
  }

  public openResponseContent(event) {
    /*var responseId = event.target.getAttribute('class').replace("response-listener-","");
    var responseContentElement = document.getElementById("response-content-" + responseId);
    if(responseContentElement){
      var modifiedResponse = this.publicationDetail.responses.find(x => x.id === responseId);
      responseContentElement.innerHTML = modifiedResponse.content + ` <a id="response-listener-` + responseId + `" class="response-listener-` + responseId + `">moins</a>`;
      event.target.removeEventListener('click', this.openResponseHandler);
      var responseListenerElement = document.getElementById("response-listener-" + responseId);
      if(responseListenerElement){
        responseListenerElement.addEventListener('click', this.closeResponseHandler);
      }
    }*/
  }

  public closeCommentContent(event) {
    var commentId = event.target.getAttribute('class').replace("comment-listener-","");
    var commentContentElement = document.getElementById("comment-content-" + commentId);
    if(commentContentElement){
      var modifiedComment = this.publicationDetail.comments.find(x => x.id === commentId);
      commentContentElement.innerHTML = modifiedComment.content.substring(0, 200) + `... <a id="comment-listener-` + commentId + `" class="comment-listener-` + commentId + `">plus</a>`;
      event.target.removeEventListener('click', this.closeCommentHandler);
      var commentListenerElement = document.getElementById("comment-listener-" + commentId);
      if(commentListenerElement){
        commentListenerElement.addEventListener('click', this.openCommentHandler);
      }
    }
  }

  public closeResponseContent(event) {
    /*var responseId = event.target.getAttribute('class').replace("response-listener-","");
    var responseContentElement = document.getElementById("response-content-" + responseId);
    if(responseContentElement){
      var modifiedResponse = this.publicationDetail.responses.find(x => x.id === responseId);
      responseContentElement.innerHTML = modifiedResponse.content.substring(0, 200) + `... <a id="response-listener-` + responseId + `" class="response-listener-` + responseId + `">plus</a>`;
      event.target.removeEventListener('click', this.closeResponseHandler);
      var responseListenerElement = document.getElementById("response-listener-" + responseId);
      if(responseListenerElement){
        responseListenerElement.addEventListener('click', this.openResponseHandler);
      }
    }*/
  }
  
  public onNewContentChange(event: any) {
    this.canPublish = event.length > 0;
  }
  
  public goBack() {
    this._router.navigate([UiPath.person.publications.list]);
  }

  private _refreshCommentItem(commentItem){
    let reactionButton = document.getElementById('reaction-button-'+commentItem.id);  
    if(reactionButton){
      if(commentItem.userReacted){
        reactionButton.classList.add('active'); 
      }
      else{
        reactionButton.classList.remove('active'); 
      }
    }
    /*let responseButton = document.getElementById('response-button-'+commentItem.id);  
    if(responseButton){
      if(commentItem.userResponded){
        responseButton.classList.add('active'); 
      }
      else{
        responseButton.classList.remove('active'); 
      }
    }*/
    var modifiedComment = this.publicationDetail.comments.find(x => x.id === commentItem.id);
    modifiedComment.userReactionType = commentItem.userReactionType;
    modifiedComment.totalReactions = commentItem.totalReactions;
    modifiedComment.totalResponses = commentItem.totalResponses;
  }

  private _initForm(){
    this.form.get('newComment').setValue(null);
    this.canPublish = false;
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