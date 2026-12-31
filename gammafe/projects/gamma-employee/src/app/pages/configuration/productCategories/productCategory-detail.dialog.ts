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
  templateUrl: './productCategory-detail.dialog.html',
})
export class ProductCategoryDetailDialog {

  public form: FormGroup;
  public productCategory: ShoppingServiceAgent.ProductCategory;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<ProductCategoryDetailDialog>,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _shoppingService: ShoppingServiceAgent.HttpService    
  ) {
    this.productCategory = data ? data.productCategory : {};
    this.form = this._formBuilder.group({
      isActive: null,
      name: [null, Validators.required],
    });

    if (this.productCategory) {
      this.form.patchValue({
        isActive: this.productCategory.status == ShoppingServiceAgent.ProductCategoryStatus.Active,
        name: this.productCategory.name,
      });
    }
  }

  onConfirm(): void {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(!this.productCategory){
        this.productCategory = new ShoppingServiceAgent.ProductCategory();
        this.productCategory.status = ShoppingServiceAgent.ProductCategoryStatus.Active;
      }
      else{
        if(this.form.value.isActive){
          this.productCategory.status = ShoppingServiceAgent.ProductCategoryStatus.Active;
        }
        else{
          this.productCategory.status = ShoppingServiceAgent.ProductCategoryStatus.Inactive;
        }
      }

      this.productCategory.name = this.form.value.name;

      let observable;
      if (!this.productCategory.id) {
        observable = this._shoppingService.createProductCategory(this.productCategory);

      } else {
        observable = this._shoppingService.updateProductCategory(this.productCategory);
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
    return !this.productCategory || !this.productCategory.id;
  }

  onClose(): void {
    this._dialogRef.close();
  }
}