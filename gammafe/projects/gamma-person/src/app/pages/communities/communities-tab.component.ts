import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { UiPath } from '../ui-path';

export const Tabs = [
  { 
    routerLink: '/' + UiPath.person.communities.suggestion, 
    label: 'À découvrir' 
  },
  {
    routerLink: '/' + UiPath.person.communities.list, 
    label: 'Mon univers' 
  },
  {
    routerLink: '/' + UiPath.person.communities.invitation, 
    label: 'Invitations' 
  }
];

@Component({
  templateUrl: './communities-tab.component.html',
})
export class CommunitiesTabComponent {

  navs = Tabs;
  title: string;
  routerEventSubscription: Subscription;
  
  constructor(private router: Router) {
    this.title = 'À découvrir';
  }

  ngOnInit(): void {
    this.routerEventSubscription =  this.router.events.subscribe((res) => {
      let selectedTab = this.navs.find(tab => this.router.url.endsWith(tab.routerLink));
      if (selectedTab) {
       this.title = selectedTab.label;
      }
     });
  }
    
  ngOnDestroy(): void {
    if (this.routerEventSubscription) {
      this.routerEventSubscription.unsubscribe();
    }
  }

  public create(): void{

  }
}
