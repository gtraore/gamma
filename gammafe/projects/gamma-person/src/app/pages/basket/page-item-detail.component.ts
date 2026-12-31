import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { Store } from '@ngrx/store';
import { InteractionServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import { validateForm } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-item-detail.component.html',
})
export class PageItemDetailComponent {

  public form: FormGroup;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _interactionService: InteractionServiceAgent.HttpService 
  ) {
    this.form = this._formBuilder.group({
    });
  }

  ngOnInit() {
	  
  }

  public get isCreation() {
    //return !this.item || !this.item.id;
    return true;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
    }
  }

  public goBack() {
    this._router.navigate([UiPath.person.basket.list]);
  }
}