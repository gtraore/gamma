import { Component, Renderer2, Inject } from '@angular/core';
import { DOCUMENT } from '@angular/common';
import { Store } from '@ngrx/store';
import { environment } from '../environments/environment';
import { AppSettings, Settings, AuthService } from 'GammaLib';
import { PersonActions } from './shared/store/actions/';

@Component({
  selector: 'app-root',
  templateUrl: 'app.component.html',
})
export class AppComponent {
  
  title = 'Gamma - Personne';
  settings: Settings;

  constructor(
    public appSettings: AppSettings,
    @Inject(DOCUMENT) private _document: Document,
    private _renderer2: Renderer2, 
    private _store: Store<any>,
    private _authService: AuthService
  ) {
    this.settings = this.appSettings.settings;
  }

  ngOnInit() {
    if (this._authService.isAuthenticated()) {
      this._store.dispatch(PersonActions.getCurrentPerson());
    }
  }
}
