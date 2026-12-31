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
import { CommandProcessOptionList, MeasureUnitList, CurrencyList } from 'GammaLib'; 
import { UiPath } from '../ui-path';

@Component({
  templateUrl: './page-product-detail.component.html',
})
export class PageProductDetailComponent {

  public form: FormGroup;
  public productDetail: ShoppingServiceAgent.ProductDetail;
  public product: ShoppingServiceAgent.ProductDetail;
  public processOptionList = CommandProcessOptionList;
  public measureUnitList = MeasureUnitList;
  public currencyList = CurrencyList;
  public providers: Array<ShoppingServiceAgent.ProviderItem>;
  public productCategories: Array<ShoppingServiceAgent.ProductCategory>;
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
      productCategoryId: [null, Validators.required],
      name: [null, Validators.required],
      description: null,
      weight: [null, Validators.required],
      dimension: [null, Validators.required],
      price: [null, amountValidator],
      currency: ['CFA'/*, disabled: true */, Validators.required],
      processOption: [null, Validators.required],
      measureUnit: [null, Validators.required],
      measureValue: null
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
          this._shoppingService.getProductCategoryList().subscribe((data: any) => {
              this.productCategories = data;
          });
          if (id) {
            return this._shoppingService.getProduct(id);
          } else {
            return observableOf(new ShoppingServiceAgent.ProductDetail());
          }
        })
      )
      .subscribe((productDetail: ShoppingServiceAgent.ProductDetail) => {
        this.productDetail = productDetail;
        if(productDetail.photoPath){
          this.hasPhoto = true;
        }
        else{
          this.productDetail.photoPath = "/assets/img/default.png";
          this.hasPhoto = true;
        }
        this.product = ShoppingServiceAgent.ProductDetail.fromJS(productDetail);

        this.form.patchValue({
          isActive: productDetail.status == ShoppingServiceAgent.ProductStatus.Active,
          providerId: productDetail.providerId,
          productCategoryId: productDetail.productCategoryId,
          name: productDetail.name,
          description: productDetail.description,
          weight: productDetail.weight,
          dimension: productDetail.dimension,
          price: productDetail.price,
          currency: productDetail.currency? productDetail.currency: 'CFA',
          processOption: productDetail.processOption,
          measureUnit: productDetail.measureUnit,
          measureValue: productDetail.measureValue
        });
      });
  }

  public get isCreation() {
    return !this.product || !this.product.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(this.form.value.isActive){
        this.product.status = ShoppingServiceAgent.ProductStatus.Active;
      }
      else{
        this.product.status = ShoppingServiceAgent.ProductStatus.Inactive;
      }

      this.product.providerId = this.form.value.providerId;
      this.product.productCategoryId = this.form.value.productCategoryId;
      this.product.name = this.form.value.name;
      this.product.description = this.form.value.description;
      this.product.weight = this.form.value.weight;
      this.product.dimension = this.form.value.dimension;
      this.product.price = this.form.value.price;
      this.product.currency = this.form.value.currency;
      this.product.processOption = this.form.value.processOption;
      this.product.measureUnit = this.form.value.measureUnit;
      this.product.measureValue = this.form.value.measureValue;

      let observable;
      if (!this.product.id) {
        observable = this._shoppingService.createProduct(this.product);

      } else {
        observable = this._shoppingService.updateProduct(this.product);
      }

      observable
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.employee.products.list]);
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
      
      this._interactionService.uploadPhoto(InteractionServiceAgent.PhotoType.Product, fileParameter, this.productDetail.id)
        .subscribe(
          (result) => {
            this.productDetail.photoPath = result;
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
    this._router.navigate([UiPath.employee.products.list]);
  }
}