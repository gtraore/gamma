import { Injectable } from '@angular/core';
import { Location } from '@angular/common';
import { BehaviorSubject } from 'rxjs';
import { Menu } from './menu.model';
import { StorageService } from '../../services/storage.service';

@Injectable({providedIn: 'root'})
export class MenuService {

  private _menus$: BehaviorSubject<Array<Menu>> = new BehaviorSubject<Array<Menu>>([]);

  constructor(private location: Location,
    private _storageService: StorageService) {

  }

  public loadMenus(menus: Array<Menu>): void {
    this._menus$.next(menus);
  }

  public getVerticalMenuItems(): Array<Menu> {
    return this._menus$.value;
  }

  public getHorizontalMenuItems(): Array<Menu> {
    return this._menus$.value;
  }

  public expandActiveSubMenu(menu:Array<Menu>) {
    if (!menu) {
      return;
    }
    let url = this.location.path();
    let routerLink = url;
    let activeMenuItem = menu.filter((item: any) => item.routerLink === routerLink);
    if(activeMenuItem[0]){
      let menuItem = activeMenuItem[0];
      while (menuItem.parentId != 0){  
        let parentMenuItem = menu.filter((item: any) => item.id == menuItem.parentId)[0];
        menuItem = parentMenuItem;
        this.toggleMenuItem(menuItem.id);
      }
    }
  }

  public toggleMenuItem(menuId: any){
    let menuItem = document.getElementById('menu-item-'+menuId);
    let subMenu = document.getElementById('sub-menu-'+menuId);  
    if(subMenu){
      if(subMenu.classList.contains('show')){
        subMenu.classList.remove('show');
        menuItem!.classList.remove('expanded');
      }
      else{
        subMenu.classList.add('show');
        menuItem!.classList.add('expanded');
      }      
    }
  }

  public closeOtherSubMenus(menu:Array<Menu>, menuId:any){
    let currentMenuItem = menu.filter((item: any) => item.id == menuId)[0];
    if(currentMenuItem.parentId == 0 && !currentMenuItem.target){
      menu.forEach((item: any) => {
        if(item.id != menuId){
          let subMenu = document.getElementById('sub-menu-'+item.id);
          let menuItem = document.getElementById('menu-item-'+item.id);
          if(subMenu){
            if(subMenu.classList.contains('show')){
              subMenu.classList.remove('show');
              menuItem!.classList.remove('expanded');
            } 
          }
        } 
      });
    }
  }

  public closeAllSubMenus(){
    let menu = document.getElementById('vertical-menu');
    if(menu){
      for (let i = 0; i < menu.children[0].children.length; i++) {
        let child = menu.children[0].children[i];
        if(child && child.children[0]){
          if(child.children[0].classList.contains('expanded')){
              child.children[0].classList.remove('expanded');
              child.children[1].classList.remove('show');
          }
        }
      }
    }
  }
}
