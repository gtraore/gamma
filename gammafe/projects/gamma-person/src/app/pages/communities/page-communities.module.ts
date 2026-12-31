import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { CommunitiesTabComponent } from './communities-tab.component';
import {
  PageCommunityDetailComponent,
  PageCommunitiesSuggestionComponent,
  PageCommunitiesListComponent,
  PageCommunitiesInvitationComponent,
  PageCommunitySelectionComponent
} from '.';

export const routes = [
  {
    path: '',
    redirectTo: 'suggestion',
    pathMatch: 'full' as const
  },
  {
    path: 'suggestion',
    component: PageCommunitiesSuggestionComponent,
    data: { breadcrumb: 'Suggestions' },
    pathMatch: 'full' as const
  },
  {
    path: 'list',
    component: PageCommunitiesListComponent,
    data: { breadcrumb: 'Communautés' },
    pathMatch: 'full' as const
  },
  {
    path: 'invitation',
    component: PageCommunitiesInvitationComponent,
    data: { breadcrumb: 'Invitations' },
    pathMatch: 'full' as const
  },
  {
    path: 'selection/:id',
    component: PageCommunitySelectionComponent,
    data: { breadcrumb: 'Sélection de personnes' },
    pathMatch: 'full' as const
  },
  {
    path: 'view/:id',
    component: PageCommunityDetailComponent,
    data: { breadcrumb: 'Communauté' },
  },
  {
    path: 'new',
    component: PageCommunityDetailComponent,
    data: { breadcrumb: 'Communauté' },
  }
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
    CommunitiesTabComponent,
    PageCommunityDetailComponent,
    PageCommunitiesSuggestionComponent,
    PageCommunitiesListComponent,
    PageCommunitiesInvitationComponent,
    PageCommunitySelectionComponent
  ]
})
export class PageCommunitiesModule { }