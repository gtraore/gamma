import { Component, Inject  } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { finalize } from 'rxjs';
import { AuthService, InteractionServiceAgent } from 'GammaLib';
import { PublicationVisibility, PublicationVisibilityList } from 'GammaLib';
import { IAppState } from 'GammaLib';
import { validateForm } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';

@Component({
  templateUrl: './share-publication.dialog.html',
  styleUrls: ['./page-publications.component.scss']
})
export class SharePublicationDialog {
  
  public form: FormGroup;
  public publicationId: string;
  public returnType: string;
  public visibilityList = PublicationVisibilityList;
  
  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<SharePublicationDialog>,
    private _store: Store<IAppState>,
    private _authService: AuthService,
    private _interactionService: InteractionServiceAgent.HttpService,
    private _formBuilder: FormBuilder
  ) {
    this.publicationId = data ? data.publicationId : "";
    this.returnType = data ? data.returnType : "";
    this.form = this._formBuilder.group({
      shareContent: null,
      visibility: [PublicationVisibility.Public],
    });
  }

  public onConfirm() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());
      let newShare = new InteractionServiceAgent.ShareDetail();
  
      newShare.referenceType = InteractionServiceAgent.InteractionReferenceType.UserPublication;
      newShare.userId = this._authService.getUserId();
      newShare.personId = this._authService.getUserReferenceId();
      newShare.userPublicationId = this.publicationId;
      newShare.shareContent = this.form.value.shareContent;
      newShare.type = this.form.value.visibility;

      this._interactionService.createShare(this.returnType, newShare)
        .pipe(
          finalize(() => this._store.dispatch(hideLoading()))
        )
        .subscribe(
          (publicationItem) => {
            this._dialogRef.close(publicationItem);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public onClose(): void {
    this._dialogRef.close();
  }
}
