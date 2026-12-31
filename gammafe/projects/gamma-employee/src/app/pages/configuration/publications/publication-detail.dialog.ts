import { Component, Inject  } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';

@Component({
  templateUrl: './publication-detail.dialog.html',
})
export class PublicationDetailDialog {
  
  public title: string;
  public form: FormGroup;
  private _publication: any;
  
  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<PublicationDetailDialog>,
    private _formBuilder: FormBuilder
  ) {
    this._publication = data ? data.publication : {};
    this.title = this._publication.id ? 'Modifier la publication' : 'Nouvelle publication';
    this.form = this._formBuilder.group({
      sender: null,
      location: null,
      publicationDate: null,
      publicationTime: null,
      publicationLink: null,
      message: null,
    });

    if (this._publication) {
      this.form.patchValue({
        sender: this._publication.sender,
        location: this._publication.location,
        publicationDate: this._publication.publicationDate,
        publicationTime: this._publication.publicationTime  ?? null,
        publicationLink: this._publication.publicationLink,
        message: this._publication.message,
      });
    }
  }

  public onConfirm() {
    validateForm(this.form);
    alert('todo');
  }

  public onClose(): void {
    this._dialogRef.close();
  }
}
