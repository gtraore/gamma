import {
  ChangeDetectorRef,
  ChangeDetectionStrategy,
  Component,
  ViewEncapsulation 
} from '@angular/core';
import { FormGroup, FormBuilder, Validators} from '@angular/forms';
import { Store } from '@ngrx/store';
import { IdentityServiceAgent } from '../../services';
import { showError, showSuccess } from '../../store/actions';

export interface RetrievePasswordEvent {
  identifier: string;
  email: string;
}

@Component({
  selector: 'app-retrieve-password',
  templateUrl: './retrieve-password.component.html',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RetrievePasswordComponent {

  loading: boolean;
  form: FormGroup;
  
  constructor(
    private _cd: ChangeDetectorRef,
    private _fb: FormBuilder,
    private _store: Store<any>,
    private _identityService: IdentityServiceAgent.HttpService
  ) {
    this.form = this._fb.group({
      'identifier': [null, Validators.required],
    });
  }

  onSubmit(): void {
    if (this.form.valid) {
      this.loading = true;
      this._identityService.resetPassword(this.form.get('identifier')!.value)
        .subscribe(
          () => this._store.dispatch(showSuccess({message: 'Un e-mail ou SMS vous a été envoyé avec votre nouveau mot de passe.'})),
          error => this._store.dispatch(showError({message: error}))
        )
        .add(() => {
          this.loading = false;
          this._cd.markForCheck();
        });
    }
  }
}