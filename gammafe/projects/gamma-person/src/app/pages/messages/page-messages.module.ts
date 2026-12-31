import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgScrollbarModule } from 'ngx-scrollbar';
import { SharedModule } from '../../shared/shared.module';
import { MessagesTabComponent } from './messages-tab.component';
import {
  PageMessagePersonComponent,
  PageMessageGroupComponent,
  PageMessageCommunityComponent,
  PageMessagesPersonComponent,
  PageMessagesGroupComponent,
  PageMessagesCommunityComponent,
  PageMessageSelectionComponent,
  PageGroupDetailComponent
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'persons',
    pathMatch: 'full' as const
  },
  {
    path: 'persons',
    component: PageMessagesPersonComponent,
    data: { breadcrumb: 'Messages' },
  },
  {
    path: 'groups',
    component: PageMessagesGroupComponent,
    data: { breadcrumb: 'Messages' },
  },
  {
    path: 'communities',
    component: PageMessagesCommunityComponent,
    data: { breadcrumb: 'Messages' },
  },
  {
    path: 'selection',
    component: PageMessageSelectionComponent,
    data: { breadcrumb: 'Sélection de personnes' },
    pathMatch: 'full' as const
  },
  {
    path: 'person/:id',
    component: PageMessagePersonComponent,
    data: { breadcrumb: 'Message' },
  },
  {
    path: 'group/:id',
    component: PageMessageGroupComponent,
    data: { breadcrumb: 'Message' },
  },
  {
    path: 'community/:id',
    component: PageMessageCommunityComponent,
    data: { breadcrumb: 'Message' },
  },
  {
    path: 'view-group/:id',
    component: PageGroupDetailComponent,
    data: { breadcrumb: 'Groupe' },
    pathMatch: 'full' as const
  },
];

@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(routes),
    FormsModule,
    ReactiveFormsModule,
    NgScrollbarModule,
    SharedModule
  ],
  declarations: [
    MessagesTabComponent,
    PageMessagePersonComponent,
    PageMessageGroupComponent,
    PageMessageCommunityComponent,
    PageMessageSelectionComponent,
    PageMessagesPersonComponent,
    PageMessagesGroupComponent,
    PageMessagesCommunityComponent,
    PageGroupDetailComponent
  ],
  providers: [
  ]
})
export class PageMessagesModule { }