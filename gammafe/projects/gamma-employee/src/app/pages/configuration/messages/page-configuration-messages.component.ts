import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, of as observableOf } from 'rxjs';
import { BaseTableComponent, CommunicationServiceAgent } from 'GammaLib';
import { MessageDetailDialog } from './message-detail.dialog';

@Component({
  templateUrl: './page-configuration-messages.component.html',
  styleUrls: ['./page-configuration-messages.component.scss']
})
export class PageConfigurationMessagesComponent extends BaseTableComponent {

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _dialog: MatDialog,
    private _communicationService: CommunicationServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
    this.pageSize = 1000;
  }

  override ngOnInit() {
    this._loadData();
  }

  private _loadData() {
    this.onChangePage({pageSize: this.pageSize, offset: 0});
  }

  protected _search(criteria: any): Observable<any> {
    return this._communicationService.getTemplateListPage(criteria);
  }

  edit(template: CommunicationServiceAgent.Template) {
    this._dialog.open(MessageDetailDialog, {
      width: '540px',
      data: {
        template: template
      }
    }).afterClosed().subscribe(saveSuccess => {
      if (saveSuccess) {
        this._loadData();
      }
    });
  }
}