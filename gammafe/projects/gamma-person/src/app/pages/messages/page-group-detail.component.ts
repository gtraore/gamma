import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { Store } from '@ngrx/store';
import { InteractionServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-group-detail.component.html',
  styleUrls: ['./page-messages.component.scss']
})
export class PageGroupDetailComponent {

  public form: FormGroup;
  public _model: InteractionServiceAgent.GroupDetail;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _interactionService: InteractionServiceAgent.HttpService 
  ) {
    this.form = this._formBuilder.group({
      name: [null, Validators.compose([Validators.required, Validators.minLength(2), Validators.maxLength(256)])],
      description: [null, Validators.maxLength(1024)]
    });
  }

  ngOnInit() {
    this._route.params.subscribe(params => {
      let id = params['id'];
      this._interactionService.getGroup(id).subscribe((data: any) => {
        this._model = data;
        this.form.patchValue({
          'name': this._model.name,
          'description': this._model.description
        });
        this._cd.markForCheck();
      });
    });
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());
      var saveGroup$: Observable<InteractionServiceAgent.GroupDetail>;

      saveGroup$ = this._interactionService.updateGroup(InteractionServiceAgent.GroupDetail.fromJS(
          Object.assign({}, 
            this._model, 
            this.form.value
          )
        ));

        saveGroup$
        .subscribe(
          () =>  {
            this._router.navigate([UiPath.person.messages.group + '/' + this._model.conversationId]);
          }
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }
  
  public onCancel() {
     this._router.navigate([UiPath.person.messages.group + '/' + this._model.conversationId]);
  }

  public openPerson(personId : string){
    this._router.navigate([UiPath.person.networks.person + '/' + personId]);
  }
}