import { Component, HostListener, Input, ViewEncapsulation } from '@angular/core';
import { AppSettings, Settings } from '../../../theme';
import { StorageService } from '../../../services/storage.service';
import { MenuService } from '../menu.service';
import { Menu } from '../menu.model';



@Component({
  selector: 'app-vertical-menu',
  templateUrl: './vertical-menu.component.html',
  styleUrls: ['./vertical-menu.component.scss'],
  encapsulation: ViewEncapsulation.None,
})
export class VerticalMenuComponent {

  @Input('menuItems') menuItems: Array<Menu>;
  @Input('parentMenu') parentMenu:Array<any>;
  @Input('menuParentId') menuParentId: any;
  public settings: Settings;
  public fullDisplay : Boolean = false;
  
  constructor(
    public appSettings: AppSettings,
    private _storageService: StorageService,
    private _menuService: MenuService
  ) {
    this.settings = this.appSettings.settings;
  }

  ngOnInit() {
    if(window.innerWidth > 960){
      this.fullDisplay= true;
    }
  }

  onClick(menu: any) {
    this._storageService.store(menu.menuType + 'Link', menu.routerLink);
    this._menuService.toggleMenuItem(menu.id);
    this._menuService.closeOtherSubMenus(this.menuItems, menu.id);
    this.refreshMenu(menu);
  }

  private refreshMenu(selectedMenu: any){
    this.parentMenu.forEach((menu: any) => {
      menu.selected = menu.routerLink == selectedMenu.routerLink;
    });
  }

  @HostListener('window:resize')
  public onWindowResize():void {
    if(window.innerWidth > 960){
      this.fullDisplay= true;
    }
    else{
      this.fullDisplay= false;
    }
  }
}