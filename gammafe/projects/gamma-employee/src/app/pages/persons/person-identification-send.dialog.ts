import { Component, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { InteractionServiceAgent } from 'GammaLib';

@Component({
  templateUrl: './person-identification-send.dialog.html'
})
export class PersonIdentificationSendDialog {

  constructor(
    @Inject(MAT_DIALOG_DATA) public person: InteractionServiceAgent.Person,
    private _dialogRef: MatDialogRef<PersonIdentificationSendDialog>
  ) {

  }

  public onClose(): void {
    this._dialogRef.close();
  }
}