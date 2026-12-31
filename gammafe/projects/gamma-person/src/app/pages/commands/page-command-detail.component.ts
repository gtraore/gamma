import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { of as observableOf, map, switchMap } from 'rxjs';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent, InteractionServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-command-detail.component.html',
})
export class PageCommandDetailComponent {

  public form: FormGroup;
  public commandDetail: ShoppingServiceAgent.CommandDetail;
  public command: ShoppingServiceAgent.CommandDetail;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _shoppingService: ShoppingServiceAgent.HttpService,
    private _interactionService: InteractionServiceAgent.HttpService 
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
            return this._shoppingService.getCommand(id);
          } else {
            return observableOf(new ShoppingServiceAgent.CommandDetail());
          }
        })
      )
      .subscribe((commandDetail: ShoppingServiceAgent.CommandDetail) => {
        this.commandDetail = commandDetail;
        this.command = ShoppingServiceAgent.CommandDetail.fromJS(commandDetail);

        this.form.patchValue({
        });
      });
  }

  public get isCreation() {
    return !this.command || !this.command.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      let observable;
      if (!this.command.id) {
        observable = this._shoppingService.createCommand(this.command);

      } else {
        observable = this._shoppingService.updateCommand(this.command);
      }

      observable
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.person.commands.list]);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public goBack() {
    this._router.navigate([UiPath.person.commands.list]);
  }
}