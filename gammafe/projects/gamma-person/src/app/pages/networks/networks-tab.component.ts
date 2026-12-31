import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { UiPath } from '../ui-path';

export const Tabs = [
  { 
    routerLink: '/' + UiPath.person.networks.suggestion, 
    label: 'Le monde' 
  },
  {
    routerLink: '/' + UiPath.person.networks.list, 
    label: 'Mon réseau' 
  },
  {
    routerLink: '/' + UiPath.person.networks.request, 
    label: 'Demandes' 
  }
];

@Component({
  templateUrl: './networks-tab.component.html',
})
export class NetworksTabComponent {

  navs = Tabs;
  title: string;
  routerEventSubscription: Subscription;
  
  constructor(private router: Router) {
    this.title = 'Le monde';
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
}
