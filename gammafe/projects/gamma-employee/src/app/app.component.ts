import { Component } from '@angular/core';
import { AppSettings, Settings } from 'GammaLib';

@Component({
  selector: 'app-root',
  templateUrl: 'app.component.html',
  styles: []
})
export class AppComponent {
  
  public title = 'Gamma - Employé';
  public settings: Settings;

  constructor(public appSettings: AppSettings) {
    this.settings = this.appSettings.settings;
  }
}
