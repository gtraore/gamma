import { Component, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ShoppingServiceAgent } from 'GammaLib';

@Component({
  templateUrl: './provider-identification-send.dialog.html'
})
export class ProviderIdentificationSendDialog {

  constructor(
    @Inject(MAT_DIALOG_DATA) public provider: ShoppingServiceAgent.Provider,
    private _dialogRef: MatDialogRef<ProviderIdentificationSendDialog>
  ) {

  }

  public onClose(): void {
    this._dialogRef.close();
  }
}