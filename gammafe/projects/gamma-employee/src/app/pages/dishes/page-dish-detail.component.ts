import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { of as observableOf, map, switchMap } from 'rxjs';
import { Store } from '@ngrx/store';
import { ShoppingServiceAgent, InteractionServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm, amountValidator } from 'GammaLib';
import { DialogService } from 'GammaLib';
import { CommandProcessOptionList, MeasureUnitList, CurrencyList } from 'GammaLib'; 
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-dish-detail.component.html',
  styleUrls: ['./page-dish-detail.component.scss']
})
export class PageDishDetailComponent {

  public form: FormGroup;
  public dishDetail: ShoppingServiceAgent.DishDetail;
  public dish: ShoppingServiceAgent.DishDetail;
  public processOptionList = CommandProcessOptionList;
  public measureUnitList = MeasureUnitList;
  public currencyList = CurrencyList;
  public providers: Array<ShoppingServiceAgent.ProviderItem>;
  public dishCategories: Array<ShoppingServiceAgent.DishCategory>;
  public ingredients: Array<ShoppingServiceAgent.DishIngredient>;
  public hasPhoto: boolean;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _dialogService: DialogService,
    private _shoppingService: ShoppingServiceAgent.HttpService,
    private _interactionService: InteractionServiceAgent.HttpService 
  ) {
    this.form = this._formBuilder.group({
      isActive: null,
      providerId: [null, Validators.required],
      dishCategoryId: [null, Validators.required],
      name: [null, Validators.required],
      description: null,
      price: [null, amountValidator],
      currency: ['CFA'/*, disabled: true */, Validators.required],
      processOption: [null, Validators.required],
      isCustomizable: null
    });
  }

  ngOnInit() {
    this._route.params
      .pipe(
        map((params: Params) => params['id']),
        switchMap((id: string) => {
          this._shoppingService.getProviderList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
              this.providers = data.results;
          });
          this._shoppingService.getDishCategoryList().subscribe((data: any) => {
              this.dishCategories = data;
          });
          if (id) {
            return this._shoppingService.getDish(id);
          } else {
            return observableOf(new ShoppingServiceAgent.DishDetail());
          }
        })
      )
      .subscribe((dishDetail: ShoppingServiceAgent.DishDetail) => {
        this.dishDetail = dishDetail;
        if(dishDetail.photoPath){
          this.hasPhoto = true;
        }
        else{
          this.dishDetail.photoPath = "/assets/img/default.png";
          this.hasPhoto = true;
        }
        this.dish = ShoppingServiceAgent.DishDetail.fromJS(dishDetail);
        this.ingredients = dishDetail.possibleIngredients;

        this.form.patchValue({
          isActive: dishDetail.status == ShoppingServiceAgent.DishStatus.Active,
          providerId: dishDetail.providerId,
          dishCategoryId: dishDetail.dishCategoryId,
          name: dishDetail.name,
          description: dishDetail.description,
          price: dishDetail.price,
          currency: dishDetail.currency? dishDetail.currency: 'CFA',
          processOption: dishDetail.processOption,
          isCustomizable: dishDetail.customizable,
        });
      });
  }

  public get isCreation() {
    return !this.dish || !this.dish.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(this.form.value.isActive){
        this.dish.status = ShoppingServiceAgent.DishStatus.Active;
      }
      else{
        this.dish.status = ShoppingServiceAgent.DishStatus.Inactive;
      }

      this.dish.providerId = this.form.value.providerId;
      this.dish.dishCategoryId = this.form.value.dishCategoryId;
      this.dish.name = this.form.value.name;
      this.dish.description = this.form.value.description;
      this.dish.price = this.form.value.price;
      this.dish.currency = this.form.value.currency;
      this.dish.processOption = this.form.value.processOption;
      this.dish.customizable = this.form.value.isCustomizable;

      let observable;
      if (!this.dish.id) {
        observable = this._shoppingService.createDish(this.dish);

      } else {
        observable = this._shoppingService.updateDish(this.dish);
      }

      observable
        .subscribe(
          (dish) => {
            this.dish = dish;
            var request = new ShoppingServiceAgent.UpdateDishIngredientsRequest();
            request.id = dish.id;
            request.ingredients = new Array<ShoppingServiceAgent.DishIngredient>();

            if(!this.ingredients){
              this.ingredients = Array<ShoppingServiceAgent.DishIngredient>();
            }
            
            this.ingredients.forEach(element => {
              if(element){
                element.dishId = this.dish.id;
                element.dish = null;
                element.ingredient = null;
                request.ingredients.push(element);
              }
            });

            this._shoppingService.updateDishIngredients(request)
              .subscribe(
                (result) => {
                  this._cd.markForCheck();
                },
                (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
              );
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.employee.dishes.list]);
          },
          (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
        )
        .add(() => this._store.dispatch(hideLoading()));
    }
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
      
      this._interactionService.uploadPhoto(InteractionServiceAgent.PhotoType.Dish, fileParameter, this.dishDetail.id)
        .subscribe(
          (result) => {
            this.dishDetail.photoPath = result;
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

  public updateIngredients(){
    var selection = new Array<string>();

    this.ingredients.forEach(element => {
      if(element.ingredientId){
        selection.push(element.ingredientId);
      }
    });

    this._dialogService.openIngredientsDialog({
        title: "Choisir les ingrédients à inclure",
        selection: selection
        }).afterClosed().subscribe((data: any) => {
            if (!data || !data.ingredients) {            
                return;
            }

            var idsList = new Array<string>();

            data.ingredients.forEach(element => {
              if(element){
                idsList.push(element);
              }
            });
            
            this._shoppingService.getIngredientListFromIds(this.dish.id, idsList)
              .subscribe(
                (result) => {
                  this.ingredients = result;
                  this._cd.markForCheck();
                },
                (error) => this._store.dispatch(NotificationActions.showError({message: error.message}))
              );
    });
  }

  public goBack() {
    this._router.navigate([UiPath.employee.dishes.list]);
  }
}