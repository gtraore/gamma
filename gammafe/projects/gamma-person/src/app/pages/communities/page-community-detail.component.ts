import { 
  ChangeDetectorRef,
  Component, ElementRef, ViewChild, AfterViewInit, AfterViewChecked 
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { Store } from '@ngrx/store';
import * as moment_ from 'moment';
import { InteractionServiceAgent, CustomDateAdapter} from 'GammaLib';
import { AuthService } from 'GammaLib'; 
import { BaseTableComponent } from 'GammaLib';
import { CommunityVisibility, CommunityVisibilityList } from 'GammaLib';
import { PublicationVisibility, PublicationVisibilityList } from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { UiPath } from '../ui-path';
import { SharePublicationDialog } from '../publications/share-publication.dialog';

const moment = moment_;

@Component({
  templateUrl: './page-community-detail.component.html',
  styleUrls: ['./page-communities.component.scss']
})
export class PageCommunityDetailComponent extends BaseTableComponent implements AfterViewInit, AfterViewChecked {

  private initialisedListeners = false;
  private initialisedSharedListeners = false;
  public createForm: FormGroup;
  public form: FormGroup;
  public isCreation: boolean = true;
  public displayNewPublicationControl : boolean = false;
  public publicationVisibilityList = PublicationVisibilityList;
  public communityVisibilityList = CommunityVisibilityList;
  public likeReaction = InteractionServiceAgent.ReactionType.Like;
  public loveReaction = InteractionServiceAgent.ReactionType.Love;
  public hahaReaction = InteractionServiceAgent.ReactionType.Haha;
  public careReaction = InteractionServiceAgent.ReactionType.Care;
  public wowReaction = InteractionServiceAgent.ReactionType.Wow;
  public sadReaction = InteractionServiceAgent.ReactionType.Sad;
  public angryReaction = InteractionServiceAgent.ReactionType.Angry;
  public _model: InteractionServiceAgent.CommunityDetail;
  public communityId : string;
  public openHandler = this.openContent.bind(this);
  public closeHandler = this.closeContent.bind(this);
  public openSharedHandler = this.openSharedContent.bind(this);
  public closeSharedHandler = this.closeSharedContent.bind(this);
  public canPublish: boolean = false;

  constructor(
    private _route: ActivatedRoute,
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _elementRef: ElementRef,
    private _dialog: MatDialog,
    private _dateAdapter: CustomDateAdapter,
    private _authService: AuthService,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
    this.createForm = this._formBuilder.group({
      newContent: null,
      visibility: [PublicationVisibility.Public]
    });
    this.form = this._formBuilder.group({
      name: [null, Validators.compose([Validators.required, Validators.minLength(2), Validators.maxLength(256)])],
      description: [null, Validators.maxLength(1024)],
      visibility: [CommunityVisibility.Public]
    });
  }

  override ngOnInit() {
    this._route.params.subscribe(params => {
      this.communityId = params['id'];
      this.isCreation = !this.communityId;

      if (!this.isCreation) {
        this._interactionService.getCommunity(this.communityId).subscribe((data: any) => {
          this._model = data;
          this.form.patchValue({
            'name': this._model.name,
            'description': this._model.description,
            'visibility': this.getVisibility(this._model.visibility)
          });
          this._cd.markForCheck();
        });
      }
    });
  }

  override ngAfterViewInit() {
    this.triggerSearch();
  }

  ngAfterViewChecked(){
    var moreLessActions = this._elementRef.nativeElement.querySelectorAll(`[class*="publication-listener-"]`);
    if (moreLessActions.length > 0 && !this.initialisedListeners) {
      moreLessActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openHandler);
      });
      this.initialisedListeners = true;
    }
    var moreLessSharedActions = this._elementRef.nativeElement.querySelectorAll(`[class*="publication-shared-listener-"]`);
    if (moreLessSharedActions.length > 0 && !this.initialisedSharedListeners) {
      moreLessSharedActions.forEach((moreLess) => {
        moreLess.addEventListener('click', this.openSharedHandler);
      });
      this.initialisedSharedListeners = true;
    }
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());
      var saveCommunity$: Observable<InteractionServiceAgent.CommunityDetail>;

      if (this.isCreation) {
        saveCommunity$= this._interactionService.createCommunity(InteractionServiceAgent.CommunityDetail.fromJS(
          Object.assign({}, 
            this._model, 
            this.form.value
          )
        ));
      } else {
        saveCommunity$ = this._interactionService.updateCommunity(InteractionServiceAgent.CommunityDetail.fromJS(
          Object.assign({}, 
            this._model, 
            this.form.value
          )
        ));
      }

      saveCommunity$
        .subscribe(
          () =>  {
            this._router.navigate([`${UiPath.person.communities.list}`]);
          }
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public onCancel() {
    this._router.navigate([UiPath.person.communities.list]);
  }

  public viewPublication(publication: any) {
    this._router.navigate([UiPath.person.publications.view + '/' + publication.id]);
  }

  public onNewContentFocus(){
    this.displayNewPublicationControl = true;
  }
  
  public onNewContentChange(event: any) {
    this.canPublish = event.length > 0;
  }

  public onNewPublicationCancel(){
    this.displayNewPublicationControl = false;
    this._initPublicationControl();
  }

  public onNewPublicationPublish(){
    this._store.dispatch(showLoading());
  
    let newPublication = new InteractionServiceAgent.PublicationDetail();
  
    newPublication.type = InteractionServiceAgent.PublicationType.Community;
    newPublication.status = InteractionServiceAgent.PublicationStatus.Active;
    newPublication.userId = this._authService.getUserId();
    newPublication.personId = this._authService.getUserReferenceId();
    newPublication.content = this.createForm.value.newContent;
    newPublication.visibility = this.createForm.value.visibility;
  
    this._interactionService.createPublication(newPublication).subscribe(
        (publication) => {
          this.displayNewPublicationControl = false;
          this._initPublicationControl();
          this.triggerSearch();
        },
        (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
      )
      .add(() => this._store.dispatch(hideLoading()));
  }

  public onPublicationReaction(reaction : string, publicationId : string){
    this._store.dispatch(showLoading());
  
    let newReaction = new InteractionServiceAgent.ReactionDetail();
  
	  newReaction.referenceType = InteractionServiceAgent.InteractionReferenceType.UserPublication;
    newReaction.userId = this._authService.getUserId();
    newReaction.personId = this._authService.getUserReferenceId();
    newReaction.userPublicationId = publicationId;
	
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
	
    this._interactionService.createReaction("PublicationItem", newReaction).subscribe(
        (publicationItem) => {
          if (publicationItem) {
            this._refreshPublicationItem(publicationItem);
          }
        },
        (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
      )
      .add(() => this._store.dispatch(hideLoading()));
  }

  public onPublicationShare(publicationId : string){
    this._dialog.open(SharePublicationDialog, {
      width: '400px',
      data: { publicationId : publicationId, returnType : "PublicationItem" }
    }).afterClosed().subscribe((publicationItem: any) => {
      if (publicationItem) {
        this._refreshPublicationItem(publicationItem);
      }
    });
  }
  
  public openPerson(personId : string){
    this._router.navigate([UiPath.person.networks.person + '/' + personId]);
  }

  public switchFormat(elementId : string){
    let element = document.getElementById(elementId);  
    if(element && elementId.startsWith("publisher-info-")){
      var modifiedPublication = this.pageRows.find(x => x.id === elementId.replace("publisher-info-",""));
      if(element.innerText.startsWith("il")){
        element.innerText = this._dateAdapter.format(moment(modifiedPublication.creationTime));
      }
      else{
        element.innerText = this.toDisplayFormat(modifiedPublication.creationTime);
      }
    }
    else if(element && elementId.startsWith("shared-publisher-info-")){
      var modifiedPublication = this.pageRows.find(x => x.id === elementId.replace("shared-publisher-info-",""));
      if(element.innerText.startsWith("il")){
        element.innerText = this._dateAdapter.format(moment(modifiedPublication.sharedCreationTime));
      }
      else{
        element.innerText = this.toDisplayFormat(modifiedPublication.sharedCreationTime);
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

  public toDisplayContent(content : string, publicationElementId : string) {
    if(!content){
      return content;
    }
    if(content.length <= 200){
      return content;
    }
    else{
      return content.substring(0, 200) + `... <a id="publication-listener-` + publicationElementId.replace("publication-content-","") + `" class="publication-listener-` + publicationElementId.replace("publication-content-","") + `">plus</a>`;
    }
  }

  public toDisplaySharedContent(content : string, publicationElementId : string) {
    if(!content){
      return content;
    }
    if(content.length <= 200){
      return content;
    }
    else{
      return content.substring(0, 200) + `... <a id="publication-shared-listener-` + publicationElementId.replace("publication-shared-content-","") + `" class="publication-shared-listener-` + publicationElementId.replace("publication-shared-content-","") + `">plus</a>`;
    }
  }

  public openContent(event) {
    var publicationId = event.target.getAttribute('class').replace("publication-listener-","");
    var publicationContentElement = document.getElementById("publication-content-" + publicationId);
    if(publicationContentElement){
      var modifiedPublication = this.pageRows.find(x => x.id === publicationId);
      publicationContentElement.innerHTML = modifiedPublication.content + ` <a id="publication-listener-` + publicationId + `" class="publication-listener-` + publicationId + `">moins</a>`;
      event.target.removeEventListener('click', this.openHandler);
      var publicationListenerElement = document.getElementById("publication-listener-" + publicationId);
      if(publicationListenerElement){
        publicationListenerElement.addEventListener('click', this.closeHandler);
      }
    }
  }

  public openSharedContent(event) {
    var publicationId = event.target.getAttribute('class').replace("publication-shared-listener-","");
    var publicationContentElement = document.getElementById("publication-shared-content-" + publicationId);
    if(publicationContentElement){
      var modifiedPublication = this.pageRows.find(x => x.id === publicationId);
      publicationContentElement.innerHTML = modifiedPublication.sharedContent + ` <a id="publication-shared-listener-` + publicationId + `" class="publication-shared-listener-` + publicationId + `">moins</a>`;
      event.target.removeEventListener('click', this.openSharedHandler);
      var publicationListenerElement = document.getElementById("publication-shared-listener-" + publicationId);
      if(publicationListenerElement){
        publicationListenerElement.addEventListener('click', this.closeSharedHandler);
      }
    }
  }

  public closeContent(event) {
    var publicationId = event.target.getAttribute('class').replace("publication-listener-","");
    var publicationContentElement = document.getElementById("publication-content-" + publicationId);
    if(publicationContentElement){
      var modifiedPublication = this.pageRows.find(x => x.id === publicationId);
      publicationContentElement.innerHTML = modifiedPublication.content.substring(0, 200) + `... <a id="publication-listener-` + publicationId + `" class="publication-listener-` + publicationId + `">plus</a>`;
      event.target.removeEventListener('click', this.closeHandler);
      var publicationListenerElement = document.getElementById("publication-listener-" + publicationId);
      if(publicationListenerElement){
        publicationListenerElement.addEventListener('click', this.openHandler);
      }
    }
  }

  public closeSharedContent(event) {
    var publicationId = event.target.getAttribute('class').replace("publication-shared-listener-","");
    var publicationContentElement = document.getElementById("publication-shared-content-" + publicationId);
    if(publicationContentElement){
      var modifiedPublication = this.pageRows.find(x => x.id === publicationId);
      publicationContentElement.innerHTML = modifiedPublication.sharedContent.substring(0, 200) + `... <a id="publication-shared-listener-` + publicationId + `" class="publication-shared-listener-` + publicationId + `">plus</a>`;
      event.target.removeEventListener('click', this.closeSharedHandler);
      var publicationListenerElement = document.getElementById("publication-shared-listener-" + publicationId);
      if(publicationListenerElement){
        publicationListenerElement.addEventListener('click', this.openSharedHandler);
      }
    }
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      communityId: this.communityId
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
    this.searchForm.patchValue(criteria);
    criteria = {
      pageSize: 0,
      pageIndex: -1,
      publicationType: InteractionServiceAgent.PublicationType.Community,
      filters: this.searchForm.value,
      sort: null
    };
    return this._interactionService.getPublicationList(
        InteractionServiceAgent.PagingSearch.fromJS(criteria));
  }

  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
    criteria.communityId = this.communityId;
  }
  
  private _initPublicationControl(){
    this.createForm.get('newContent').setValue(null);
    this.createForm.get('visibility').setValue(PublicationVisibility.Public);
    this.canPublish = false;
  }

  private _refreshPublicationItem(publicationItem){
    let reactionButton = document.getElementById('reaction-button-'+publicationItem.id);  
    if(reactionButton){
      if(publicationItem.userReacted){
        reactionButton.classList.add('active'); 
      }
      else{
        reactionButton.classList.remove('active'); 
      }
    }
    let commentButton = document.getElementById('comment-button-'+publicationItem.id);  
    if(commentButton){
      if(publicationItem.userCommented){
        commentButton.classList.add('active'); 
      }
      else{
        commentButton.classList.remove('active'); 
      }
    }
    let shareButton = document.getElementById('share-button-'+publicationItem.id);  
    if(shareButton){
      if(publicationItem.userShared){
        shareButton.classList.add('active'); 
      }
      else{
        shareButton.classList.remove('active'); 
      }
    }
    var modifiedPublication = this.pageRows.find(x => x.id === publicationItem.id);
    modifiedPublication.userReactionType = publicationItem.userReactionType;
    modifiedPublication.totalReactions = publicationItem.totalReactions;
    modifiedPublication.totalComments = publicationItem.totalComments;
    modifiedPublication.totalShares = publicationItem.totalShares;
  }

  private getVisibility(visibility : InteractionServiceAgent.CommunityVisibility){
    if(visibility == InteractionServiceAgent.CommunityVisibility.Public){
      return CommunityVisibility.Public;
    }
    else if(visibility == InteractionServiceAgent.CommunityVisibility.Linked){
      return CommunityVisibility.Linked;
    }
    /*else if(visibility == InteractionServiceAgent.CommunityVisibility.Selected){
      return CommunityVisibility.Selected;
    }*/
    else{
      return 0;
    }
  }
}