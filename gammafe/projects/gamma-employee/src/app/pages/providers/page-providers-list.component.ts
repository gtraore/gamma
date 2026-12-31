import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  ViewChild
} from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, combineLatest, debounceTime, distinctUntilChanged, fromEvent, startWith } from 'rxjs';
import { ShoppingServiceAgent } from 'GammaLib';
import { BaseTableComponent } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-providers-list.component.html',
  styleUrls: ['./page-providers-list.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PageProvidersListComponent extends BaseTableComponent {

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
    return this._shoppingService.getProviderList(
      ShoppingServiceAgent.PagingSearch.fromJS(criteria));
  }

  public create() {
    this._router.navigate([UiPath.employee.providers.creation]);
  }

  public edit(provider: any) {
    this._router.navigate([UiPath.employee.providers.edition + '/' + provider.id]);
  }
}