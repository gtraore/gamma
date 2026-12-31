import { Component, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ShoppingServiceAgent } from 'GammaLib';

@Component({
  templateUrl: './delivrer-identification-send.dialog.html'
})
export class DelivrerIdentificationSendDialog {

  constructor(
    @Inject(MAT_DIALOG_DATA) public delivrer: ShoppingServiceAgent.Delivrer,
    private _dialogRef: MatDialogRef<DelivrerIdentificationSendDialog>
  ) {

  }

  public onClose(): void {
    this._dialogRef.close();
  }
}