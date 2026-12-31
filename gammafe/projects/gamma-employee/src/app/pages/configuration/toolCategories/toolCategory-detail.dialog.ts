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
  templateUrl: './toolCategory-detail.dialog.html',
})
export class ToolCategoryDetailDialog {

  public form: FormGroup;
  public toolCategory: ShoppingServiceAgent.ToolCategory;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<ToolCategoryDetailDialog>,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _shoppingService: ShoppingServiceAgent.HttpService    
  ) {
    this.toolCategory = data ? data.toolCategory : {};
    this.form = this._formBuilder.group({
      isActive: null,
      name: [null, Validators.required],
    });

    if (this.toolCategory) {
      this.form.patchValue({
        isActive: this.toolCategory.status == ShoppingServiceAgent.ToolCategoryStatus.Active,
        name: this.toolCategory.name,
      });
    }
  }

  onConfirm(): void {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(!this.toolCategory){
        this.toolCategory = new ShoppingServiceAgent.ToolCategory();
        this.toolCategory.status = ShoppingServiceAgent.ToolCategoryStatus.Active;
      }
      else{
        if(this.form.value.isActive){
          if(this.form.value.isActive){
            this.toolCategory.status = ShoppingServiceAgent.ToolCategoryStatus.Active;
          }
          else{
            this.toolCategory.status = ShoppingServiceAgent.ToolCategoryStatus.Inactive;
          }
        }
      }

      this.toolCategory.name = this.form.value.name;

      let observable;
      if (!this.toolCategory.id) {
        observable = this._shoppingService.createToolCategory(this.toolCategory);

      } else {
        observable = this._shoppingService.updateToolCategory(this.toolCategory);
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
    return !this.toolCategory || !this.toolCategory.id;
  }

  onClose(): void {
    this._dialogRef.close();
  }
}