import { Component } from '@angular/core';
import { UiPath } from '../ui-path';

export const Tabs = [
  { 
    routerLink: '/' + UiPath.employee.users, 
    label: 'Utilisateurs' 
  }
];

@Component({
  templateUrl: './users-tab.component.html',
})
export class UsersTabComponent {

  navs = Tabs;
  title: string;

  constructor() {
    this.title = '';
  }
}
