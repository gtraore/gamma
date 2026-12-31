import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { of as observableOf, map, switchMap } from 'rxjs';
import { Store } from '@ngrx/store';
import { AdministrationServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-contract-detail.component.html',
})
export class PageContractDetailComponent {

  public form: FormGroup;
  public contractDetail: AdministrationServiceAgent.ContractDetail;
  public contract: AdministrationServiceAgent.ContractDetail;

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
            return this._administrationService.getContract(id);
          } else {
            return observableOf(new AdministrationServiceAgent.ContractDetail());
          }
        })
      )
      .subscribe((contractDetail: AdministrationServiceAgent.ContractDetail) => {
        this.contractDetail = contractDetail;
        this.contract = AdministrationServiceAgent.ContractDetail.fromJS(contractDetail);

        this.form.patchValue({
        });
      });
  }

  public get isCreation() {
    return !this.contract || !this.contract.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      let observable;
      if (!this.contract.id) {
        observable = this._administrationService.createContract(this.contract);

      } else {
        observable = this._administrationService.updateContract(this.contract);
      }

      observable
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.person.contracts.list]);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public goBack() {
    this._router.navigate([UiPath.person.contracts.list]);
  }
}