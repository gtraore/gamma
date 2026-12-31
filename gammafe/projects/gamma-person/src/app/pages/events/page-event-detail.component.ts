import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { map, switchMap, of as observableOf } from 'rxjs';
import { Store } from '@ngrx/store';
import { AdministrationServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-event-detail.component.html',
})
export class PageEventDetailComponent {

  public form: FormGroup;
  public eventDetail: AdministrationServiceAgent.EventDetail;
  public event: AdministrationServiceAgent.EventDetail;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _administrationService: AdministrationServiceAgent.HttpService 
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
            return this._administrationService.getEvent(id);
          } else {
            return observableOf(new AdministrationServiceAgent.EventDetail());
          }
        })
      )
      .subscribe((eventDetail: AdministrationServiceAgent.EventDetail) => {
        this.eventDetail = eventDetail;
        this.event = AdministrationServiceAgent.EventDetail.fromJS(eventDetail);

        this.form.patchValue({
        });
      });
  }

  public get isCreation() {
    return !this.event || !this.event.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      let observable;
      if (!this.event.id) {
        observable = this._administrationService.createEvent(this.event);

      } else {
        observable = this._administrationService.updateEvent(this.event);
      }

      observable
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.person.events.list]);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public goBack() {
    this._router.navigate([UiPath.person.events.list]);
  }
}