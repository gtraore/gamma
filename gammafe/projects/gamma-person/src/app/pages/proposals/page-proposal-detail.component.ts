import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { map, switchMap, of as observableOf } from 'rxjs';
import { Store } from '@ngrx/store';
import { IdentityServiceAgent } from 'GammaLib';
import { AdministrationServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';
import { DialogService, SeverityEnum } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-proposal-detail.component.html',
})
export class PageProposalDetailComponent {

  public form: FormGroup;
  public revisionDetail: AdministrationServiceAgent.RevisionDetail;
  public revision: AdministrationServiceAgent.RevisionDetail;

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
            return this._administrationService.getRevision(id);
          } else {
            return observableOf(new AdministrationServiceAgent.RevisionDetail());
          }
        })
      )
      .subscribe((revisionDetail: AdministrationServiceAgent.RevisionDetail) => {
        this.revisionDetail = revisionDetail;
        this.revision = AdministrationServiceAgent.RevisionDetail.fromJS(revisionDetail);

        this.form.patchValue({
        });
      });
  }

  public get isCreation() {
    return !this.revision || !this.revision.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      let observable;
      if (!this.revision.id) {
        observable = this._administrationService.createRevision(this.revision);

      } else {
        observable = this._administrationService.updateRevision(this.revision);
      }

      observable
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.person.proposals.list]);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public goBack() {
    this._router.navigate([UiPath.person.proposals.list]);
  }
}