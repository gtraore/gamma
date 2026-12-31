import { Component, Inject } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { finalize } from 'rxjs';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';

@Component({
  templateUrl: './menuType-detail.dialog.html',
})
export class MenuTypeDetailDialog {

  public form: FormGroup;
  public menuType: ShoppingServiceAgent.MenuType;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<MenuTypeDetailDialog>,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _shoppingService: ShoppingServiceAgent.HttpService    
  ) {
    this.menuType = data ? data.menuType : {};
    this.form = this._formBuilder.group({
      isActive: null,
      name: [null, Validators.required],
    });

    if (this.menuType) {
      this.form.patchValue({
        isActive: this.menuType.status == ShoppingServiceAgent.MenuTypeStatus.Active,
        name: this.menuType.name,
      });
    }
  }

  onConfirm(): void {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(!this.menuType){
        this.menuType = new ShoppingServiceAgent.MenuType();
        this.menuType.status = ShoppingServiceAgent.MenuTypeStatus.Active;
      }
      else{
        if(this.form.value.isActive){
          if(this.form.value.isActive){
            this.menuType.status = ShoppingServiceAgent.MenuTypeStatus.Active;
          }
          else{
            this.menuType.status = ShoppingServiceAgent.MenuTypeStatus.Inactive;
          }
        }
      }

      this.menuType.name = this.form.value.name;

      let observable;
      if (!this.menuType.id) {
        observable = this._shoppingService.createMenuType(this.menuType);

      } else {
        observable = this._shoppingService.updateMenuType(this.menuType);
      }

      observable
        .pipe(
          finalize(() => this._store.dispatch(hideLoading()))
        )
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._dialogRef.close(true);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public get isCreation() {
    return !this.menuType || !this.menuType.id;
  }

  onClose(): void {
    this._dialogRef.close();
  }
}