import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AppSettings, Settings } from 'GammaLib';
import { UiPath } from '../ui-path';

@Component({
  templateUrl:'./person-home.component.html',
  styleUrls: ['./person-home.component.scss']
})
export class PersonHomeComponent {

  public settings: Settings;
  public title: string;

  constructor(
    public appSettings: AppSettings, 
    private _router: Router
  ) {
    this.settings = this.appSettings.settings;
    this.title = 'Bienvenue sur votre espace';
  }

  ngAfterViewInit() {
    setTimeout(() => this.settings.loadingSpinner = false);
  }
}
