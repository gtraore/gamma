import { Component, Inject, ViewChild } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormControl } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from "@angular/material/dialog";
import { ShoppingServiceAgent } from '../../services';

@Component({
  templateUrl: './ingredients.dialog.html',
})

export class IngredientsDialog {

  @ViewChild('allSelected') private allSelected: any;
    
  public form: FormGroup;
  public title: string;
  public selection: Array<string>;
  public isCreation: boolean;
  public ingredients: Array<ShoppingServiceAgent.Ingredient>;

  constructor(
      public dialogRef: MatDialogRef<IngredientsDialog>,
      @Inject(MAT_DIALOG_DATA) public data: any, 
      private _formBuilder: FormBuilder,
      private _shoppingService: ShoppingServiceAgent.HttpService ) {
      this.title = data.title;
      this.selection = data.selection;

      this.form = this._formBuilder.group({
          'ingredients': [null, Validators.required],
      });
      
      this._shoppingService.getIngredientList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}}))
          .subscribe((data : any) => {
              this.ingredients = data.results;
      });
  }

  ngOnInit() {
      this.form = this._formBuilder.group({
        ingredients: new FormControl('')
      });
      this.form.controls['ingredients'].setValue(this.selection);
  }

  tosslePerOneIngredient(all: any){
     if (this.allSelected.selected) {  
          this.allSelected.deselect();
          return false;
      }
    if(this.form.controls['ingredients'].value.length==this.ingredients.length)
          this.allSelected.select();
  }
  
  toggleAllIngredientsSelection(){
    if (this.allSelected.selected) {
      this.form.controls['ingredients']
        .patchValue([...this.ingredients.map((item: any) => item.id), 0]);
    } else {
      this.form.controls['ingredients'].patchValue([]);
    }
  }

  onClose(): void {
      this.dialogRef.close();
  }

  public onConfirm(): void {
      if (this.form.valid && this.form.controls['ingredients'].value) {
          this.data.ingredients = this.form.controls['ingredients'].value;
          this.dialogRef.close(this.data);
      }
  }
}