import {
  ChangeDetectorRef,
  Component,
  HostListener,
  OnInit
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { BaseTableComponent } from 'GammaLib';
import { InteractionServiceAgent } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-message-selection.component.html',
  styleUrls: ['./page-messages.component.scss']
})
export class PageMessageSelectionComponent extends BaseTableComponent implements OnInit  {
  public userImage = 'assets/img/users/default-user.jpg';
  public selectedItems: any;
  public fullDisplay: boolean = false;
  public canContinue: boolean = false;

  constructor(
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
  }

  override ngAfterViewInit() {
    this.triggerSearch();
  }

  public onContinue() {
    if(this.selectedItems.length > 1){
      this._interactionService.searchGroupConversation(this.selectedItems).subscribe((conversation) => {
            this._router.navigate([UiPath.person.messages.group + '/' + conversation.id]);
          },
          (error) => {
            this._store.dispatch(NotificationActions.showError({message: error.message}));
          }
        );
    }
    else{
      this._interactionService.searchPersonConversation(this.selectedItems[0]).subscribe((conversation) => {
            this._router.navigate([UiPath.person.messages.person + '/' + conversation.id]);
          },
          (error) => {
            this._store.dispatch(NotificationActions.showError({message: error.message}));
          }
        );
    }
  }

  public onCancel(){
    this._router.navigate([UiPath.person.messages.persons]);
  }
  
  public onListSelectionChange(event: any) {
    this.canContinue = event.source.selectedOptions.selected.length > 0;
    this.selectedItems = event.source.selectedOptions.selected.filter(o => o.selected).map(o => o.value);
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      keywords: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    this._setCriteriaEmptyWhenSelectAll(criteria);
	  criteria.pageIndex = -1;
    return this._interactionService.getNetworkList(
        InteractionServiceAgent.PagingSearch.fromJS(criteria));
  }
  
  private _setCriteriaEmptyWhenSelectAll(criteria: any) {
	  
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