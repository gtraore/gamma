import { Component, Input, ViewEncapsulation } from '@angular/core';
import { AppSettings, Settings } from '../../theme';
import { MenuService, Menu } from '../menu';
import { IUser } from '../../interfaces';

@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.scss'],
  encapsulation: ViewEncapsulation.None,
})
export class SidenavComponent {

  @Input() user: IUser;
  @Input() selectedMenu: Array<Menu>;
  @Input() selectedParent: Array<any>;
  
  public settings: Settings;

  constructor(
    public appSettings: AppSettings, 
    public menuService: MenuService,
  ) {
    this.settings = this.appSettings.settings;
  }

  ngDoCheck() {

  }

  public closeSubMenus() {
    let menu = document.getElementById("vertical-menu");
    if (menu){
      for (let i = 0; i < menu.children[0].children.length; i++) {
        let child = menu.children[0].children[i];
        if (child){
          if (child.children[0].classList.contains('expanded')) {
              child.children[0].classList.remove('expanded');
              child.children[1].classList.remove('show');
          }
        }
      }
    }
  }
}
