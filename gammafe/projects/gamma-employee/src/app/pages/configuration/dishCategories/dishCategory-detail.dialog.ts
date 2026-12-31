import { Component, Inject } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { finalize } from 'rxjs';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, emailValidator, amountValidator, requireAtLeastOne } from 'GammaLib';

@Component({
  templateUrl: './dishCategory-detail.dialog.html',
})
export class DishCategoryDetailDialog {

  public form: FormGroup;
  public dishCategory: ShoppingServiceAgent.DishCategory;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<DishCategoryDetailDialog>,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _shoppingService: ShoppingServiceAgent.HttpService    
  ) {
    this.dishCategory = data ? data.dishCategory : {};
    this.form = this._formBuilder.group({
      isActive: null,
      name: [null, Validators.required],
    });

    if (this.dishCategory) {
      this.form.patchValue({
        isActive: this.dishCategory.status == ShoppingServiceAgent.DishCategoryStatus.Active,
        name: this.dishCategory.name,
      });
    }
  }

  onConfirm(): void {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(!this.dishCategory){
        this.dishCategory = new ShoppingServiceAgent.DishCategory();
        this.dishCategory.status = ShoppingServiceAgent.DishCategoryStatus.Active;
      }
      else{
        if(this.form.value.isActive){
          this.dishCategory.status = ShoppingServiceAgent.DishCategoryStatus.Active;
        }
        else{
          this.dishCategory.status = ShoppingServiceAgent.DishCategoryStatus.Inactive;
        }
      }

      this.dishCategory.name = this.form.value.name;

      let observable;
      if (!this.dishCategory.id) {
        observable = this._shoppingService.createDishCategory(this.dishCategory);

      } else {
        observable = this._shoppingService.updateDishCategory(this.dishCategory);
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
    return !this.dishCategory || !this.dishCategory.id;
  }

  onClose(): void {
    this._dialogRef.close();
  }
}