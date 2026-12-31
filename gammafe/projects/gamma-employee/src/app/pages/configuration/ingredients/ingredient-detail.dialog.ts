import { Component, ChangeDetectorRef, Inject } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { finalize } from 'rxjs';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent, InteractionServiceAgent } from 'GammaLib';
import { IAppState, IngredientTypeList } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';

@Component({
  templateUrl: './ingredient-detail.dialog.html',
})
export class IngredientDetailDialog {

  public form: FormGroup;
  public ingredient: ShoppingServiceAgent.Ingredient;
  public typeList = IngredientTypeList;
  public hasPhoto: boolean;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private _dialogRef: MatDialogRef<IngredientDetailDialog>,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _shoppingService: ShoppingServiceAgent.HttpService,
    private _interactionService: InteractionServiceAgent.HttpService    
  ) {
    this.ingredient = data ? data.ingredient : {};
    this.form = this._formBuilder.group({
      isActive: null,
      type: [null, Validators.required],
      name: [null, Validators.required],
    });

    if (this.ingredient) {
      if(this.ingredient.photoPath){
        this.hasPhoto = true;
      }
      else{
        this.ingredient.photoPath = "/assets/img/default.png";
        this.hasPhoto = true;
      }
      this.form.patchValue({
        isActive: this.ingredient.status == ShoppingServiceAgent.IngredientStatus.Active,
        type: this.ingredient.type,
        name: this.ingredient.name,
      });
    }
  }

  onConfirm(): void {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(!this.ingredient){
        this.ingredient = new ShoppingServiceAgent.Ingredient();
        this.ingredient.status = ShoppingServiceAgent.IngredientStatus.Active;
      }
      else{
        if(this.form.value.isActive){
          this.ingredient.status = ShoppingServiceAgent.IngredientStatus.Active;
        }
        else{
          this.ingredient.status = ShoppingServiceAgent.IngredientStatus.Inactive;
        }
      }

      this.ingredient.type = this.form.value.type;
      this.ingredient.name = this.form.value.name;

      let observable;
      if (!this.ingredient.id) {
        observable = this._shoppingService.createIngredient(this.ingredient);

      } else {
        observable = this._shoppingService.updateIngredient(this.ingredient);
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
    return !this.ingredient || !this.ingredient.id;
  }

  public onFileUpload(event) {
    if (event.target.files && event.target.files.length > 0) {
      this._store.dispatch(showLoading());

      let file : Blob = event.target.files[0];
      var fileReader = new FileReader();
      fileReader.onloadend = function () {
        
      }
      fileReader.readAsBinaryString(file);
      
      let fileParameter : InteractionServiceAgent.FileParameter = 
      {
        data : file,
        fileName : event.target.fileName
      };
      
      this._interactionService.uploadPhoto(InteractionServiceAgent.PhotoType.Ingredient, fileParameter, this.ingredient.id)
        .subscribe(
          (result) => {
            this.ingredient.photoPath = result;
            this._cd.markForCheck();
            this._store.dispatch(NotificationActions.showSuccess({}));
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
  }

  public openFile(){
    document.getElementById('photoSelector').click();
  }

  onClose(): void {
    this._dialogRef.close();
  }
}