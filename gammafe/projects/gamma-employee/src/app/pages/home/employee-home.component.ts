import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AppSettings, Settings } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl:'./employee-home.component.html',
})
export class EmployeeHomeComponent {

  public settings: Settings;
  public title: string;

  constructor(
    public appSettings: AppSettings, 
    private _router: Router
  ) {
    this.settings = this.appSettings.settings;
    this.title = 'Accueil';
  }

  ngAfterViewInit(){
    setTimeout(() => this.settings.loadingSpinner = false);
  }
}
