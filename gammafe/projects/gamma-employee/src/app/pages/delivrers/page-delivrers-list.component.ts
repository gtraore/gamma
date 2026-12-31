import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  ViewChild
} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, startWith, combineLatest, fromEvent, debounceTime, distinctUntilChanged } from 'rxjs';
import { ShoppingServiceAgent } from 'GammaLib';
import { BaseTableComponent } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-delivrers-list.component.html',
  styleUrls: ['./page-delivrers-list.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PageDelivrersListComponent extends BaseTableComponent {

  @ViewChild('searchEmail') searchEmail: ElementRef;
  @ViewChild('searchPhone') searchPhone: ElementRef;

  constructor(
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _shoppingService: ShoppingServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
  }

  override ngAfterViewInit() {
    combineLatest(
      fromEvent(this.searchEmail.nativeElement, 'keyup').pipe(debounceTime(800), distinctUntilChanged(), startWith(null)),
      fromEvent(this.searchPhone.nativeElement, 'keyup').pipe(debounceTime(800), distinctUntilChanged(), startWith(null))
    )
    .subscribe((
      [
        eventSearchEmail,
        eventSearchPhone
      ]) => {
      this.searchForm.patchValue({
        email: eventSearchEmail ? eventSearchEmail['target'].value : null,
        phone: eventSearchPhone ? eventSearchPhone['target'].value : null
      }, {emitEvent: false});
      this.triggerSearch();
    });
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      email: null,
      phone: null
    });
  }

  protected _search(criteria: any): Observable<any> {
    return this._shoppingService.getDelivrerList(
      ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._router.navigate([UiPath.employee.delivrers.creation]);
  }

  public edit(delivrer: any) {
    this._router.navigate([UiPath.employee.delivrers.edition + '/' + delivrer.id]);
  }
}