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
import { BaseTableComponent } from 'GammaLib';
import { PublicationDetailDialog } from './publication-detail.dialog';

@Component({
  templateUrl: './page-configuration-publications.component.html',
  styleUrls: ['./page-configuration-publications.component.scss']
})
export class PageConfigurationPublicationsComponent extends BaseTableComponent {

  public title = 'Publications officielles';

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _dialog: MatDialog
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngOnInit() {
    this.onChangePage({pageSize: this.pageSize, offset: 0});
  }

  protected _search(criteria: any): Observable<any> {
    let rows : any[] = [];
    const today = new Date();
    for (let i = 0; i < 30; i++) {
      const tomorrow = new Date(today);
      tomorrow.setDate(today.getDate() + i);
      rows.push({
        id: i,
        sender: 'ANSS' + i,
        publicationDate: tomorrow,
        location: 'Conakry',
        message: 'Lorem Ipsum is simply dummy text of the printing and typesetting industry. ',
      });
    }
    return observableOf(rows);
  }

  public create(): void {
    const dialogRef = this._dialog.open(PublicationDetailDialog, {
      width: '780px',
    });
  }

  public edit(item: any): void {
    const dialogRef = this._dialog.open(PublicationDetailDialog, {
      width: '780px',
      data: {
        publication: item,
      },
    });
  }

  public remove(item: any): void {
    alert('todo');
  }
}
