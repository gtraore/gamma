import { Component, OnInit, ViewChild, HostListener, ViewChildren, QueryList, ChangeDetectorRef } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { NgScrollbar } from 'ngx-scrollbar';
//import { PerfectScrollbarDirective, PerfectScrollbarConfigInterface } from 'ngx-perfect-scrollbar';
import { Store, select } from '@ngrx/store';
import { AppSettings, Settings } from '../theme';
import { IAppState, LoginTypeEnum, MenuTypeEnum, DefaultInteractionEnum, DefaultShoppingEnum, DefaultAdministrationEnum } from '../interfaces';
import { MenuService } from '../components/menu';
import { 
  AuthService,
  EmployeeInteractionMenus,
  EmployeeShoppingMenus,
  EmployeeAdministrationMenus,
  PersonInteractionMenus,
  PersonShoppingMenus,
  PersonAdministrationMenus,
  StorageService
 } from '../services';
import { rotate } from '../utils';
import { selectLoading, selectLoggedInPerson } from '../store/selectors';

@Component({
  selector: 'app-pages',
  templateUrl: './pages.component.html',
  styleUrls: ['./pages.component.scss'],
  animations: [ rotate ]
})
export class PagesComponent implements OnInit { 
  @ViewChild('sidenav') sidenav:any;  
  @ViewChild('backToTop') backToTop:any;  
  //@ViewChildren(PerfectScrollbarDirective) pss: QueryList<PerfectScrollbarDirective>;

  //public optionsPsConfig: PerfectScrollbarConfigInterface = {};
  public settings:Settings;
  public showInfoContent:boolean = false;
  public toggleSearchBar:boolean = false;
  private defaultMenu:string; //declared for return default menu when window resized 
  public menus = ['Verticale', 'Horizontale'];
  public menuOption:string;
  public menuTypes = ['default', 'compact', 'mini'];
  public menuTypeOption:string;
  public loading: boolean;
  public user: any;
  public selectedMenu: any;
  public selectedParent: any;
  public fullDisplay: boolean = false;

  constructor(
    public appSettings:AppSettings, 
    public router:Router,
    private _cd: ChangeDetectorRef,
    private _store: Store<IAppState>,
    private _menuService: MenuService,
    private _authService: AuthService,
    private _storageService: StorageService
  ){
    this.settings = this.appSettings.settings;
    this._store.pipe(select(selectLoading)).subscribe(
      (loading: boolean) => setTimeout(() => this.loading = loading)
    );

    this._store.pipe(select(selectLoggedInPerson)).subscribe(
      (person: any) => this.user = person
    );

    if(this._authService.getUserType() == LoginTypeEnum.Employee){
      this.selectedMenu = EmployeeInteractionMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Delivrer){
      this.selectedMenu = EmployeeInteractionMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Provider){
      this.selectedMenu = EmployeeInteractionMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Person){
      this.selectedMenu = PersonInteractionMenus;
    }
    this.selectedParent = this.selectedMenu.filter((item: any) => item.parentId == 0);
  }
  
  ngOnInit() {
    this.settings.menu = 'vertical';
    this.menuOption = this.settings.menu; 
    this.menuTypeOption = this.settings.menuType; 
    this.defaultMenu = this.settings.menu;
    if(window.innerWidth > 960){
      this.fullDisplay= true;
    }
  }

  ngAfterViewInit(){
    setTimeout(() => { 
      this.sidenav.open(); 
      this.settings.loadingSpinner = false;
      this.refreshMenu();
     }, 500); 
    this.backToTop.nativeElement.style.display = 'none'; 
    this.router.events.subscribe((event: any) => {
      this.refreshMenu();
      if (event instanceof NavigationEnd) {
        this.scrollToTop();
      }   
    });
    this._menuService.expandActiveSubMenu(this._menuService.getVerticalMenuItems());
  }

  private refreshMenu(){
    var selectedMenuType = MenuTypeEnum.Interaction;
    let interactionMenu = document.getElementById(MenuTypeEnum.Interaction);
    let administrationMenu = document.getElementById(MenuTypeEnum.Administration);

    if(this.router.url.startsWith('/publications')
    || this.router.url.startsWith('/messages')
    || this.router.url.startsWith('/communities')
    || this.router.url.startsWith('/networks')){
      this.loadInteractionMenus(false);
      selectedMenuType = MenuTypeEnum.Interaction;
    }
    else if(this.router.url.startsWith('/contracts')
    || this.router.url.startsWith('/events')
    || this.router.url.startsWith('/proposals')){
      this.loadAdministrationMenus(false);
      selectedMenuType = MenuTypeEnum.Administration;
    }
    else{
      this.loadInteractionMenus(false);
      selectedMenuType = MenuTypeEnum.Interaction;
    }

    if(interactionMenu){
      if(selectedMenuType == MenuTypeEnum.Interaction){
        interactionMenu.classList.add('selected'); 
      }
      else{
        interactionMenu.classList.remove('selected'); 
      }
    }
    if(administrationMenu){
      if(selectedMenuType == MenuTypeEnum.Administration){
        administrationMenu.classList.add('selected'); 
      }
      else{
        administrationMenu.classList.remove('selected'); 
      }
    }

    this.selectedParent.forEach((menu: any) => {
      menu.selected = this.router.url.startsWith('/'+ menu.routerLink);
    });  
  }

  public closeInfoContent(showInfoContent: any){
    this.showInfoContent = !showInfoContent;
  }

  public toogleSideNav(){
    this.sidenav.toggle();
  }
  
  @HostListener('window:resize')
  public onWindowResize():void {
    this.settings.menu = 'vertical';
    if(window.innerWidth > 960){
      this.fullDisplay = true;
    }
    else{
      this.fullDisplay = false;
    }
    this.sidenav.open(); 
  }

  public onPsScrollY(event: any){
    (event.target.scrollTop > 300) ? this.backToTop.nativeElement.style.display = 'flex' : this.backToTop.nativeElement.style.display = 'none';
  }

  public scrollToTop() {
    
  }
  
  public closeSubMenus(){
    if(this.settings.menu == 'vertical'){
      this._menuService.closeAllSubMenus();
    }      
  }

  public isEmployeeUser(){
    return this._authService.getUserType() == LoginTypeEnum.Employee;
  }

  public isDelivrerUser(){
    return this._authService.getUserType() == LoginTypeEnum.Delivrer;
  }

  public isProviderUser(){
    return this._authService.getUserType() == LoginTypeEnum.Provider;
  }

  public isPersonUser(){
    return this._authService.getUserType() == LoginTypeEnum.Person;
  }

  public loadInteractionMenus(loadSelected : boolean){
    if(this._authService.getUserType() == LoginTypeEnum.Employee){
      this.selectedMenu = EmployeeInteractionMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Delivrer){
      this.selectedMenu = EmployeeInteractionMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Provider){
      this.selectedMenu = EmployeeInteractionMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Person){
      this.selectedMenu = PersonInteractionMenus;
    }

    this.selectedParent = this.selectedMenu.filter((item: any) => item.parentId == 0);

    if(loadSelected){
      var selectedInteractionLink = this._storageService.retrieve(MenuTypeEnum.Interaction + 'Link');
      
      if(selectedInteractionLink){
        this.router.navigate([selectedInteractionLink]);
      }
      else{
        if(this._authService.getUserType() == LoginTypeEnum.Employee){
          this.router.navigate([DefaultInteractionEnum.Employee]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Delivrer){
          this.router.navigate([DefaultInteractionEnum.Delivrer]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Provider){
          this.router.navigate([DefaultInteractionEnum.Provider]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Person){
          this.router.navigate([DefaultInteractionEnum.Person]);
        }
      }
    }
    
    let interactionMenu = document.getElementById('interactionMenu');
    let administrationMenu = document.getElementById('administrationMenu');
    let shoppingMenu = document.getElementById('shoppingMenu');

    if(interactionMenu){
      interactionMenu.classList.add('selected'); 
    }
    if(administrationMenu){
      administrationMenu.classList.remove('selected'); 
    }
    if(shoppingMenu){
      shoppingMenu.classList.remove('selected'); 
    }
  }

  public loadShoppingMenus(loadSelected : boolean){
    if(this._authService.getUserType() == LoginTypeEnum.Employee){
      this.selectedMenu = EmployeeShoppingMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Delivrer){
      this.selectedMenu = EmployeeShoppingMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Provider){
      this.selectedMenu = EmployeeShoppingMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Person){
      this.selectedMenu = PersonShoppingMenus;
    }

    this.selectedParent = this.selectedMenu.filter((item: any) => item.parentId == 0);
    
    if(loadSelected){
      var selectedShoppingLink = this._storageService.retrieve(MenuTypeEnum.Shopping + 'Link');
      
      if(selectedShoppingLink){
        this.router.navigate([selectedShoppingLink]);
      }
      else{
        if(this._authService.getUserType() == LoginTypeEnum.Employee){
          this.router.navigate([DefaultShoppingEnum.Employee]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Delivrer){
          this.router.navigate([DefaultShoppingEnum.Delivrer]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Provider){
          this.router.navigate([DefaultShoppingEnum.Provider]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Person){
          this.router.navigate([DefaultShoppingEnum.Person]);
        }
      }
    }

    let interactionMenu = document.getElementById('interactionMenu');
    let administrationMenu = document.getElementById('administrationMenu');
    let shoppingMenu = document.getElementById('shoppingMenu');

    if(interactionMenu){
      interactionMenu.classList.remove('selected'); 
    }
    if(administrationMenu){
      administrationMenu.classList.remove('selected'); 
    }
    if(shoppingMenu){
      shoppingMenu.classList.add('selected'); 
    }
  }

  public loadAdministrationMenus(loadSelected : boolean){
    if(this._authService.getUserType() == LoginTypeEnum.Employee){
      this.selectedMenu = EmployeeAdministrationMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Delivrer){
      this.selectedMenu = EmployeeAdministrationMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Provider){
      this.selectedMenu = EmployeeAdministrationMenus;
    }
    else if(this._authService.getUserType() == LoginTypeEnum.Person){
      this.selectedMenu = PersonAdministrationMenus;
    }

    this.selectedParent = this.selectedMenu.filter((item: any) => item.parentId == 0);
    
    if(loadSelected){
      var selectedAdministrationLink = this._storageService.retrieve(MenuTypeEnum.Administration + 'Link');
      
      if(selectedAdministrationLink){
        this.router.navigate([selectedAdministrationLink]);
      }
      else{
        if(this._authService.getUserType() == LoginTypeEnum.Employee){
          this.router.navigate([DefaultAdministrationEnum.Employee]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Delivrer){
          this.router.navigate([DefaultAdministrationEnum.Delivrer]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Provider){
          this.router.navigate([DefaultAdministrationEnum.Provider]);
        }
        else if(this._authService.getUserType() == LoginTypeEnum.Person){
          this.router.navigate([DefaultAdministrationEnum.Person]);
        }
      }
    }

    let interactionMenu = document.getElementById('interactionMenu');
    let administrationMenu = document.getElementById('administrationMenu');
    let shoppingMenu = document.getElementById('shoppingMenu');

    if(interactionMenu){
      interactionMenu.classList.remove('selected'); 
    }
    if(administrationMenu){
      administrationMenu.classList.add('selected'); 
    }
    if(shoppingMenu){
      shoppingMenu.classList.remove('selected'); 
    }
  }
}