import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Store } from '@ngrx/store';
import { of as observableOf, startWith, tap, map, switchMap } from 'rxjs';
import { ShoppingServiceAgent, InteractionServiceAgent } from 'GammaLib';
import { IAppState } from 'GammaLib';
import * as NotificationActions from 'GammaLib';
import { showLoading, hideLoading } from 'GammaLib';
import { validateForm } from 'GammaLib';
import { PromotionTypeList, ArticleTypeList } from 'GammaLib'; 
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-promotion-detail.component.html',
})
export class PagePromotionDetailComponent {

  public form: FormGroup;
  public promotionDetail: ShoppingServiceAgent.PromotionDetail;
  public promotion: ShoppingServiceAgent.PromotionDetail;
  public typeList = PromotionTypeList;
  public articleTypeList = ArticleTypeList;
  public providers: Array<ShoppingServiceAgent.ProviderItem>;
  public dishes: Array<ShoppingServiceAgent.DishItem>;
  public products: Array<ShoppingServiceAgent.ProductItem>;
  public tools: Array<ShoppingServiceAgent.ToolItem>;
  public hasPhoto: boolean;

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _formBuilder: FormBuilder,
    private _store: Store<IAppState>,
    private _cd: ChangeDetectorRef,
    private _shoppingService: ShoppingServiceAgent.HttpService,
    private _interactionService: InteractionServiceAgent.HttpService 
  ) {
    this.form = this._formBuilder.group({
      isActive: null,
      providerId: [null, Validators.required],
      type: [null, Validators.required],
      description: null,
      startTime: [null, Validators.required],
      endTime: null,
      articleType: [null, Validators.required],
      dishId: null,
      productId: null,
      toolId: null,
      discoutAmount: null,
      discoutRate: null,
      orderQuantity: null,
      offerQuantity: null
    });
  }

  ngOnInit() {
    this.form.get('providerId').valueChanges.pipe(
        startWith(null),
        tap(providerId => {
          this.dishes = [];
          this.products = [];
          this.tools = [];
          this.form.get('dishId').setValue(null);
          this.form.get('productId').setValue(null);
          this.form.get('toolId').setValue(null);
          if (providerId) {
            this._shoppingService.getDishList(ShoppingServiceAgent.PagingSearch.fromJS({providerId : providerId})).subscribe((data: any) => {
                this.dishes = data.results;
            });
            this._shoppingService.getProductList(ShoppingServiceAgent.PagingSearch.fromJS({providerId : providerId})).subscribe((data: any) => {
                this.products = data.results;
            });
            this._shoppingService.getToolList(ShoppingServiceAgent.PagingSearch.fromJS({providerId : providerId})).subscribe((data: any) => {
                this.tools = data.results;
            });
          }
        })
    ).subscribe();
    this._route.params
      .pipe(
        map((params: Params) => params['id']),
        switchMap((id: string) => {
          this._shoppingService.getProviderList(ShoppingServiceAgent.PagingSearch.fromJS({pageIndex:-1,pageSize:0,filters:{}})).subscribe((data: any) => {
              this.providers = data.results;
          });
          if (id) {
            return this._shoppingService.getPromotion(id);
          } else {
            return observableOf(new ShoppingServiceAgent.PromotionDetail());
          }
        })
      )
      .subscribe((promotionDetail: ShoppingServiceAgent.PromotionDetail) => {
        this.promotionDetail = promotionDetail;
        if(promotionDetail.photoPath){
          this.hasPhoto = true;
        }
        else{
          this.promotionDetail.photoPath = "/assets/img/default.png";
          this.hasPhoto = true;
        }
        this.promotion = ShoppingServiceAgent.PromotionDetail.fromJS(promotionDetail);

        let articleType = null;

        if(promotionDetail.dishId){
          articleType = ShoppingServiceAgent.ArticleType.Dish;
        }
        else if(promotionDetail.productId){
          articleType = ShoppingServiceAgent.ArticleType.Product;
        }
        else if(promotionDetail.toolId){
          articleType = ShoppingServiceAgent.ArticleType.Tool;
        }

        this.form.patchValue({
          isActive: promotionDetail.status == ShoppingServiceAgent.PromotionStatus.Active,
          providerId: promotionDetail.providerId,
          type: promotionDetail.type,
          description: promotionDetail.description,
          startTime: promotionDetail.startTime,
          endTime: promotionDetail.endTime,
          articleType: articleType,
          dishId: promotionDetail.dishId,
          productId: promotionDetail.productId,
          toolId: promotionDetail.toolId,
          discoutAmount: promotionDetail.discoutAmount,
          discoutRate: promotionDetail.discoutRate,
          orderQuantity: promotionDetail.orderQuantity,
          offerQuantity: promotionDetail.offerQuantity
        });
      });
  }

  public get isCreation() {
    return !this.promotion || !this.promotion.id;
  }

  public get isDishType() {
    return this.form.value.articleType && this.form.value.articleType == ShoppingServiceAgent.ArticleType.Dish;
  }

  public get isProductType() {
    return this.form.value.articleType && this.form.value.articleType == ShoppingServiceAgent.ArticleType.Product;
  }

  public get isToolType() {
    return this.form.value.articleType && this.form.value.articleType == ShoppingServiceAgent.ArticleType.Tool;
  }

  public get isAmountType() {
    return this.form.value.type && this.form.value.type == ShoppingServiceAgent.PromotionType.Amount;
  }

  public get isRateType() {
    return this.form.value.type && this.form.value.type == ShoppingServiceAgent.PromotionType.Rate;
  }

  public get isQuantityType() {
    return this.form.value.type && this.form.value.type == ShoppingServiceAgent.PromotionType.Quantity;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(this.form.value.isActive){
        this.promotion.status = ShoppingServiceAgent.PromotionStatus.Active;
      }
      else{
        this.promotion.status = ShoppingServiceAgent.PromotionStatus.Inactive;
      }

      if(this.form.value.articleType == ShoppingServiceAgent.ArticleType.Dish){
        this.promotion.dishId = this.form.value.dishId;
        this.promotion.productId = null;
        this.promotion.toolId = null;
      }
      else if(this.form.value.articleType == ShoppingServiceAgent.ArticleType.Product){
        this.promotion.dishId = null;
        this.promotion.productId = this.form.value.productId;
        this.promotion.toolId = null;
      }
      else if(this.form.value.articleType == ShoppingServiceAgent.ArticleType.Tool){
        this.promotion.dishId = null;
        this.promotion.productId = null;
        this.promotion.toolId = this.form.value.toolId;
      }

      this.promotion.providerId = this.form.value.providerId;
      this.promotion.type = this.form.value.type;
      this.promotion.description = this.form.value.description;
      this.promotion.startTime = this.form.value.startTime;
      this.promotion.endTime = this.form.value.endTime;

      if(this.form.value.type == ShoppingServiceAgent.PromotionType.Amount){
        this.promotion.discoutAmount = this.form.value.discoutAmount;
        this.promotion.discoutRate = null;
        this.promotion.orderQuantity = null;
        this.promotion.offerQuantity = null;
      }
      else if(this.form.value.type == ShoppingServiceAgent.PromotionType.Rate){
        this.promotion.discoutAmount = null;
        this.promotion.discoutRate = this.form.value.discoutRate;
        this.promotion.orderQuantity = null;
        this.promotion.offerQuantity = null;
      }
      else if(this.form.value.type == ShoppingServiceAgent.PromotionType.Quantity){
        this.promotion.discoutAmount = null;
        this.promotion.discoutRate = null;
        this.promotion.orderQuantity = this.form.value.orderQuantity;
        this.promotion.offerQuantity = this.form.value.offerQuantity;
      }
      
      let observable;
      if (!this.promotion.id) {
        observable = this._shoppingService.createPromotion(this.promotion);

      } else {
        observable = this._shoppingService.updatePromotion(this.promotion);
      }

      observable
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.employee.promotions.list]);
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
      
      this._interactionService.uploadPhoto(InteractionServiceAgent.PhotoType.Promotion, fileParameter, this.promotionDetail.id)
        .subscribe(
          (result) => {
            this.promotionDetail.photoPath = result;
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

  public goBack() {
    this._router.navigate([UiPath.employee.promotions.list]);
  }
}