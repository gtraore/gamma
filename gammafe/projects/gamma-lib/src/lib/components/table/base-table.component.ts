import { ChangeDetectorRef, Directive, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MatMenu } from '@angular/material/menu';
import { Observable, takeUntil, Subject, Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';
import { BaseReactiveComponent } from './base-reactive.component';
import { saveSearchState } from '../../store/actions';
import { selectSearchState } from '../../store/selectors';

@Directive()
export abstract class BaseTableComponent extends BaseReactiveComponent {

  total: number;
  pageSize?: number = 20;
  pageOffset?: number = 0;
  pageRows: any[] = [];
  searchForm: FormGroup;
  loadingIndicator: boolean = true;
  sort: any;
  isFirstSearch: boolean = true;
  eventsToRefresh: boolean = false;
  initCompleted: boolean = false;
  searchState: any;
  defaultSearchFormValue = {};
  @ViewChild('filterMenu') filterMenu: MatMenu;

  constructor(
    protected _cd: ChangeDetectorRef,
    protected _formBuilder: FormBuilder, 
    protected _router: Router,
    protected _store: Store<any>
  ) {
    super();
    this._createSearchForm();
  }

  ngOnInit() {
    this._store.pipe(select(selectSearchState)).subscribe(
      (searchState: any) => {
        if (searchState && searchState[this._router.url]) {
          let criteria = searchState[this._router.url];
          this.pageSize = criteria.pageSize;
          this.pageOffset = criteria.pageIndex;
          this.sort = criteria.sort;
          this.searchForm.patchValue({...criteria.filters}, {emitEvent: false});
          this._cd.markForCheck();
        }
      }
    );
  }

  // This method is to be overriden by the sub-class to build search form
  protected _createSearchForm() {
    this.searchForm = this._formBuilder.group({});
  }

  public onChangePage(pageInfo: {pageSize?: number, offset?: number}): void {
    this.isFirstSearch = false;
    this.pageSize = pageInfo.pageSize;
    this.pageOffset = pageInfo.offset;
    this.pageRows = [];
    const container = document.querySelector('#main');
    container!.scrollTop = 0;

    let criteria = Object.assign({}, {
      pageSize: this.pageSize,
      pageIndex: this.pageOffset,
      filters: this.searchForm.value,
      sort: this._sortBy()
    });

    this.loadingIndicator = true;
    this._cd.markForCheck();
    this._search(criteria).pipe(takeUntil(this.ngDestroyed$))
      .subscribe((data: any) => {
        if (Array.isArray(data)) {
          this.pageRows = data;
          this.total = data.length;
        } else {
          this.pageRows = data.results;
          this.total = data.totalCount;
        }
      })
      .add(() => {
        this.searchState = Object.assign({}, this.searchState);
        this.searchState[this._router.url] = criteria;
        this._store.dispatch(saveSearchState({searchState: this.searchState}));
        this.loadingIndicator = false;
        this.initCompleted = true;
        this._cd.markForCheck();
      });
  }

  public onLoadMore(pageInfo: {pageSize?: number, offset?: number}): void {
    this.isFirstSearch = false;
    this.pageSize = pageInfo.pageSize;
    this.pageOffset = pageInfo.offset;

    let criteria = Object.assign({}, {
      pageSize: this.pageSize,
      pageIndex: this.pageOffset,
      filters: this.searchForm.value,
      sort: this._sortBy()
    });

    this.loadingIndicator = true;
    this._cd.markForCheck();
    this._search(criteria).pipe(takeUntil(this.ngDestroyed$))
      .subscribe((data: any) => {
        if (Array.isArray(data)) {
          this.pageRows = this.pageRows.concat(data);
          this.total = data.length;
        } else {
          this.pageRows = this.pageRows.concat(data.results);
          this.total = data.totalCount;
        }
      })
      .add(() => {
        this.searchState = Object.assign({}, this.searchState);
        this.searchState[this._router.url] = criteria;
        this._store.dispatch(saveSearchState({searchState: this.searchState}));
        this.loadingIndicator = false;
        this.eventsToRefresh = true;
        this.initCompleted = true;
        this._cd.markForCheck();
      });
  }

  public triggerSearch() {
    let offset = this.isFirstSearch ? this.pageOffset : 0;
    this.onChangePage({pageSize: this.pageSize, offset});
  }

  public loadMore() {
    this.pageOffset!++;
    let offset = this.pageOffset;
    this.onLoadMore({pageSize: this.pageSize, offset});
  }

  public resetSearchForm() {
    this.searchForm.reset(this.defaultSearchFormValue, {emitEvent: false});
    this.onChangePage({pageSize: this.pageSize, offset: 0});
  }

  // This method is to be overriden by the sub-class to fetch data
  protected abstract _search(criteria: any): Observable<any>;

  // This method is to be overriden by the sub-class to provide Sorting
  private _sortBy(): any {
    return this.sort ? {
      nameKey: this.sort.prop,
      isAscending: this.sort.dir === 'asc'
    } : null;
  }

  public onSort(event: any): any {
    this.sort = event.sorts[0];
    this.triggerSearch();
  }

  ngAfterViewInit() {
    if (this.filterMenu) {
      // Inject our custom logic of menu close
      //(this.filterMenu as any).closed = this.filterMenu.close = this._configureMenuClose(this.filterMenu.close);
    }
  }

  /*private _configureMenuClose(old: MatMenu['close']): any {
    const upd = new EventEmitter();
    feed(upd.pipe(
      filter((event: any) => {
        if (event === 'click') {
          // Ignore clicks inside the menu 
          return false;
        }
        return true;
      }),
    ), old);
    return upd;
  }*/
}

function feed<T>(from: any, to: Subject<T>): Subscription {
  return from.subscribe(
    (data: any) => to.next(data),
    (err: any) => to.error(err),
    () => to.complete(),
  );
}
