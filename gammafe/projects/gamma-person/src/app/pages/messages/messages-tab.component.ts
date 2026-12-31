import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { UiPath } from '../ui-path';

export const Tabs = [
  { 
    routerLink: '/' + UiPath.person.messages.persons, 
    label: 'Personnes' 
  },
  {
    routerLink: '/' + UiPath.person.messages.groups, 
    label: 'Groupes' 
  },
  {
    routerLink: '/' + UiPath.person.messages.communities, 
    label: 'Communautés' 
  }
];

@Component({
  templateUrl: './messages-tab.component.html',
})
export class MessagesTabComponent {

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
