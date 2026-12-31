import { Component, Inject } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { finalize } from 'rxjs';
import { Store } from '@ngrx/store';
import { CommunicationServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';

@Component({
  templateUrl: './message-detail.dialog.html',
})
export class MessageDetailDialog {

  public form: FormGroup;
  public _template: CommunicationServiceAgent.Template;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<MessageDetailDialog>,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _communicationService: CommunicationServiceAgent.HttpService    
  ) {
    this._template = data ? data.template : {};
    this.form = this._formBuilder.group({
      subject: [null, Validators.required],
      message: [null, Validators.required],
    });

    if (this._template) {
      this.form.patchValue({
        subject: this._template.subject,
        message: this._template.message,
      });
    }
  }

  onConfirm(): void {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());
      this._communicationService.updateTemplate(this._template.id, 
        Object.assign({}, this._template, this.form.value))
        .pipe(
          finalize(() => this._store.dispatch(hideLoading()))
        )
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._dialogRef.close(true);
          },
          error => this._store.dispatch(NotificationActions.showError({message: error}))
        );
    }
  }

  onClose(): void {
    this._dialogRef.close();
  }

}