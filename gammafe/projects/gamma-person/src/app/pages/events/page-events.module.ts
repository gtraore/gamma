import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import {
  PageEventDetailComponent,
  PageEventsListComponent,
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageEventsListComponent,
    data: { breadcrumb: 'Events' },
    pathMatch: 'full' as const
  },
  {
    path: 'creation',
    component: PageEventDetailComponent,
    data: { breadcrumb: 'Ajout d\'une event' },
    pathMatch: 'full' as const
  },
  {
    path: 'edition/:id',
    component: PageEventDetailComponent,
    data: { breadcrumb: 'Event' },
  },
];

@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(routes),
    FormsModule,
    ReactiveFormsModule,
    SharedModule
  ],
  declarations: [
    PageEventDetailComponent,
    PageEventsListComponent,
  ]
})
export class PageEventsModule { }