import { Component, OnInit, Input, ViewEncapsulation } from '@angular/core';
import { AppSettings, Settings } from '../../../theme';
import { MenuService } from '../menu.service';

@Component({
  selector: 'app-horizontal-menu',
  templateUrl: './horizontal-menu.component.html',
  styleUrls: ['./horizontal-menu.component.scss'],
  encapsulation: ViewEncapsulation.None,
})
export class HorizontalMenuComponent implements OnInit {

  @Input('menuParentId') menuParentId: any;
  public menuItems:Array<any>;
  public settings: Settings;

  constructor(
    public appSettings:AppSettings, 
    public menuService:MenuService) { 
    this.settings = this.appSettings.settings;
  }

  ngOnInit() {
    this.menuItems = this.menuService.getHorizontalMenuItems();
    this.menuItems = this.menuItems.filter((item: any) => item.parentId == this.menuParentId);
  }

}