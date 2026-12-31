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
  templateUrl: './page-tool-detail.component.html',
})
export class PageToolDetailComponent {

  public form: FormGroup;
  public toolDetail: ShoppingServiceAgent.ToolDetail;
  public tool: ShoppingServiceAgent.ToolDetail;
  public processOptionList = CommandProcessOptionList;
  public measureUnitList = MeasureUnitList;
  public currencyList = CurrencyList;
  public providers: Array<ShoppingServiceAgent.ProviderItem>;
  public toolCategories: Array<ShoppingServiceAgent.ToolCategory>;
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
      toolCategoryId: [null, Validators.required],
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
          this._shoppingService.getToolCategoryList().subscribe((data: any) => {
              this.toolCategories = data;
          });
          if (id) {
            return this._shoppingService.getTool(id);
          } else {
            return observableOf(new ShoppingServiceAgent.ToolDetail());
          }
        })
      )
      .subscribe((toolDetail: ShoppingServiceAgent.ToolDetail) => {
        this.toolDetail = toolDetail;
        if(toolDetail.photoPath){
          this.hasPhoto = true;
        }
        else{
          this.toolDetail.photoPath = "/assets/img/default.png";
          this.hasPhoto = true;
        }
        this.tool = ShoppingServiceAgent.ToolDetail.fromJS(toolDetail);

        this.form.patchValue({
          isActive: toolDetail.status == ShoppingServiceAgent.ToolStatus.Active,
          providerId: toolDetail.providerId,
          toolCategoryId: toolDetail.toolCategoryId,
          name: toolDetail.name,
          description: toolDetail.description,
          weight: toolDetail.weight,
          dimension: toolDetail.dimension,
          price: toolDetail.price,
          currency: toolDetail.currency? toolDetail.currency: 'CFA',
          processOption: toolDetail.processOption,
          measureUnit: toolDetail.measureUnit,
          measureValue: toolDetail.measureValue
        });
      });
  }

  public get isCreation() {
    return !this.tool || !this.tool.id;
  }

  public submit() {
    validateForm(this.form);
    if (this.form.valid) {
      this._store.dispatch(showLoading());

      if(this.form.value.isActive){
        this.tool.status = ShoppingServiceAgent.ToolStatus.Active;
      }
      else{
        this.tool.status = ShoppingServiceAgent.ToolStatus.Inactive;
      }

      this.tool.providerId = this.form.value.providerId;
      this.tool.toolCategoryId = this.form.value.toolCategoryId;
      this.tool.name = this.form.value.name;
      this.tool.description = this.form.value.description;
      this.tool.weight = this.form.value.weight;
      this.tool.dimension = this.form.value.dimension;
      this.tool.price = this.form.value.price;
      this.tool.currency = this.form.value.currency;
      this.tool.processOption = this.form.value.processOption;
      this.tool.measureUnit = this.form.value.measureUnit;
      this.tool.measureValue = this.form.value.measureValue;

      let observable;
      if (!this.tool.id) {
        observable = this._shoppingService.createTool(this.tool);

      } else {
        observable = this._shoppingService.updateTool(this.tool);
      }

      observable
        .subscribe(
          () => {
            this._store.dispatch(NotificationActions.showSuccess({}));
            this._router.navigate([UiPath.employee.tools.list]);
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
      
      this._interactionService.uploadPhoto(InteractionServiceAgent.PhotoType.Tool, fileParameter, this.toolDetail.id)
        .subscribe(
          (result) => {
            this.toolDetail.photoPath = result;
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
    this._router.navigate([UiPath.employee.tools.list]);
  }
}