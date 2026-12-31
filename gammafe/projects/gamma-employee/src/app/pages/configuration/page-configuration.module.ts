import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { AuthorityEnum, AuthRoleGuardService } from 'GammaLib';
import {
  MessageDetailDialog,
  PublicationDetailDialog,
  MenuTypeDetailDialog,
  IngredientDetailDialog,
  DishCategoryDetailDialog,
  ProductCategoryDetailDialog,
  ToolCategoryDetailDialog,
  PageConfigurationMessagesComponent,
  PageConfigurationPublicationsComponent,
  PageConfigurationMenuTypesComponent,
  PageConfigurationIngredientsComponent,
  PageConfigurationDishCategoriesComponent,
  PageConfigurationProductCategoriesComponent,
  PageConfigurationToolCategoriesComponent
} from './';

import { CalendarModule, DateAdapter, CalendarDateFormatter } from 'angular-calendar';
import { adapterFactory } from 'angular-calendar/date-adapters/moment';
import * as moment_ from 'moment';
import { CustomCalendarDateFormatter } from '../../shared/custom-calendar-date-formatter.provider';

const moment = moment_;

export function momentAdapterFactory() {
  return adapterFactory(moment);
};

export const routes = [
  { 
    path: 'messages',
    component: PageConfigurationMessagesComponent,
  },
  { 
    path: 'menuTypes',
    component: PageConfigurationMenuTypesComponent,
  },
  { 
    path: 'ingredients',
    component: PageConfigurationIngredientsComponent,
  },
  { 
    path: 'dishCategories',
    component: PageConfigurationDishCategoriesComponent,
  },
  { 
    path: 'productCategories',
    component: PageConfigurationProductCategoriesComponent,
  },
  { 
    path: 'toolCategories',
    component: PageConfigurationToolCategoriesComponent,
  },
];

@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(routes),
    FormsModule, 
    ReactiveFormsModule,
    SharedModule,
    CalendarModule.forRoot({ provide: DateAdapter, useFactory: momentAdapterFactory })
  ],
  declarations: [
    MessageDetailDialog,
    PublicationDetailDialog,
    MenuTypeDetailDialog,
    IngredientDetailDialog,
    DishCategoryDetailDialog,
    ProductCategoryDetailDialog,
    ToolCategoryDetailDialog,
    PageConfigurationMessagesComponent,
    PageConfigurationPublicationsComponent,
    PageConfigurationMenuTypesComponent,
    PageConfigurationIngredientsComponent,
    PageConfigurationDishCategoriesComponent,
    PageConfigurationProductCategoriesComponent,
    PageConfigurationToolCategoriesComponent
  ],
  providers: [
    { provide: CalendarDateFormatter, useClass: CustomCalendarDateFormatter },
  ],
})
export class PageConfigurationModule { }
