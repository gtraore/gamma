import {
  ChangeDetectionStrategy, 
  ChangeDetectorRef, 
  Component, 
  ViewEncapsulation 
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { FormBuilder } from '@angular/forms';
import { Observable, combineLatest, startWith } from 'rxjs';
import { 
  AppSettings,
  Settings,
  EmployeeAccessMap,
  BaseTableComponent, 
  EmployeeServiceAgent,
} from 'GammaLib';
import { Tabs } from './users-tab.component';

@Component({
  templateUrl: './users.component.html',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UsersComponent extends BaseTableComponent {

  settings: Settings;
  title: string;
  navs = Tabs;
  accessMap = EmployeeAccessMap;

  constructor(
    public appSettings: AppSettings,
    protected override _cd: ChangeDetectorRef,
    protected override _formBuilder: FormBuilder,
    protected override _router: Router,
    protected override _store: Store<any>,
    private _route: ActivatedRoute, 
    private _employeeService: EmployeeServiceAgent.HttpService
  ) {
    super(_cd, _formBuilder, _router, _store);
    this.settings = this.appSettings.settings;
    this.title = 'Utilisateurs';
    this.sort = {prop: 'name', dir: 'desc'};
  }

  override ngAfterViewInit() {
    combineLatest([
      this.searchForm.get('name').valueChanges.pipe(startWith(this.searchForm.get('name').value)),
    ])
    .subscribe(([name]) => {
      this.searchForm.patchValue({name}, {emitEvent: false});
      this.triggerSearch();
    });
  }

  protected override _createSearchForm() {
    this.searchForm = this._formBuilder.group({
      name: null,
    });
  }

  protected _search(criteria: any): Observable<any> {
    return this._employeeService.getEmployeeList(EmployeeServiceAgent.PagingSearch.fromJS(criteria));
  }

  create() {
    this._router.navigate([`new`], {relativeTo: this._route});
  }

  open(selectedRow) {
    this._router.navigate([`view/${selectedRow.id}`], {relativeTo: this._route});
  }
}
