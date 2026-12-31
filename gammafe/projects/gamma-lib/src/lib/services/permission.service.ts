import { Injectable } from '@angular/core';
import { NgxPermissionsService } from 'ngx-permissions';
import { MenuService, Menu } from '../components/menu';
import { AuthorityEnum, MenuTypeEnum } from '../interfaces';

export const RoutesByPermissionsConfiguration = {
  ['communication']:
    [
      AuthorityEnum.Employee
    ],

  ['configuration']:
    [
      AuthorityEnum.Employee
    ],
    
  ['delivrers']: 
    [
      AuthorityEnum.Employee
    ],

  ['dishes']:
    [
      AuthorityEnum.Employee
    ],

  ['payments']: 
    [
      AuthorityEnum.Employee
    ],
  
  ['persons']:
    [
      AuthorityEnum.Employee
    ],
  
  ['products']:
    [
      AuthorityEnum.Employee
    ],
  
  ['promotions']:
    [
      AuthorityEnum.Employee
    ],
  
  ['providers']:
    [
      AuthorityEnum.Employee
    ],

  ['tools']:
    [
      AuthorityEnum.Employee, 
    ],

  ['users']:
    [
      AuthorityEnum.Employee, 
    ],
    
  ['publications']:
    [
      AuthorityEnum.Person, 
    ],

  ['messages']:
    [
      AuthorityEnum.Person, 
    ],

  ['communities']:
    [
      AuthorityEnum.Person, 
    ],

  ['networks']:
    [
      AuthorityEnum.Person, 
    ],

  ['buy-dishes']:
    [
      AuthorityEnum.Person, 
    ],

  ['buy-products']:
    [
      AuthorityEnum.Person, 
    ],

  ['buy-tools']:
    [
      AuthorityEnum.Person, 
    ],

  ['commands']:
    [
      AuthorityEnum.Person, 
    ],

  ['basket']:
    [
      AuthorityEnum.Person, 
    ],

  ['contracts']:
    [
      AuthorityEnum.Person, 
    ],

  ['events']:
    [
      AuthorityEnum.Person, 
    ],

  ['proposals']:
    [
      AuthorityEnum.Person, 
    ],
};

export const EmployeeInteractionMenus = [
  new Menu (10,   'Personnes', 'persons', null, 'folder_shared', null, false, 0, MenuTypeEnum.Interaction, true, RoutesByPermissionsConfiguration['persons']),
  new Menu (20,   'Communication', 'communication', null, 'mail', null, false, 0, MenuTypeEnum.Interaction, false, RoutesByPermissionsConfiguration['communication']),
  new Menu (30,   'Utilisateurs', 'users', null, 'person', null, false, 0, MenuTypeEnum.Interaction, false, RoutesByPermissionsConfiguration['users']),
];

export const EmployeeShoppingMenus = [
  new Menu (10,   'Personnes', 'persons', null, 'folder_shared', null, false, 0, MenuTypeEnum.Shopping, true, RoutesByPermissionsConfiguration['persons']),
  new Menu (20,   'Fournisseurs', 'providers', null, 'store', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['providers']),
  new Menu (30,   'Livreurs', 'delivrers', null, 'local_shipping', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['delivrers']),
  new Menu (40,   'Plats', 'dishes', null, 'restaurant', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['dishes']),
  new Menu (50,   'Produits', 'products', null, 'shopping_bag', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['products']),
  new Menu (60,   'Outils', 'tools', null, 'handyman', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['tools']),
  new Menu (70,   'Promotions', 'promotions', null, 'percent', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['promotions']),
  new Menu (80,   'Paiements', 'payments', null, 'payments', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['payments']),
  new Menu (90,   'Communication', 'communication', null, 'mail', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['communication']),
  new Menu (100,  'Utilisateurs', 'users', null, 'person', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['users']),
  new Menu (110,  'Configuration', 'configuration/ingredients', null, 'settings', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['configuration']),
];

export const EmployeeAdministrationMenus = [
  new Menu (10,   'Personnes', 'persons', null, 'folder_shared', null, false, 0, MenuTypeEnum.Administration, true, RoutesByPermissionsConfiguration['persons']),
  new Menu (20,   'Communication', 'communication', null, 'mail', null, false, 0, MenuTypeEnum.Administration, false, RoutesByPermissionsConfiguration['communication']),
  new Menu (30,   'Utilisateurs', 'users', null, 'person', null, false, 0, MenuTypeEnum.Administration, false, RoutesByPermissionsConfiguration['users']),
];

export const PersonInteractionMenus = [
  new Menu (10,   'Publications', 'publications', null, 'list_alt', null, false, 0, MenuTypeEnum.Interaction, true, RoutesByPermissionsConfiguration['publications']),
  new Menu (20,   'Messages', 'messages', null, 'forum', null, false, 0, MenuTypeEnum.Interaction, false, RoutesByPermissionsConfiguration['messages']),
  new Menu (30,   'Communautés', 'communities', null, 'group', null, false, 0, MenuTypeEnum.Interaction, false, RoutesByPermissionsConfiguration['communities']),
  new Menu (40,   'Réseautage', 'networks', null, 'hub', null, false, 0, MenuTypeEnum.Interaction, false, RoutesByPermissionsConfiguration['networks']),
];

export const PersonShoppingMenus = [
  new Menu (10,   'Restauration', 'providers-dish', null, 'restaurant', null, false, 0, MenuTypeEnum.Shopping, true, RoutesByPermissionsConfiguration['buy-dishes']),
  new Menu (20,   'Alimentation', 'providers-product', null, 'shopping_bag', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['buy-products']),
  new Menu (30,   'Outillage', 'providers-tool', null, 'handyman', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['buy-tools']),
  new Menu (40,   'Commandes', 'commands', null, 'fact_check', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['commands']),
  new Menu (50,   'Panier', 'basket', null, 'shopping_cart_checkout', null, false, 0, MenuTypeEnum.Shopping, false, RoutesByPermissionsConfiguration['basket']),
];

export const PersonAdministrationMenus = [
  new Menu (10,   'Contrats', 'contracts', null, 'workspace_premium', null, false, 0, MenuTypeEnum.Administration, true, RoutesByPermissionsConfiguration['contracts']),
  new Menu (20,   'Événements', 'events', null, 'campaign', null, false, 0, MenuTypeEnum.Administration, false, RoutesByPermissionsConfiguration['events']),
  new Menu (30,   'Mes propostions', 'proposals', null, 'lightbulb', null, false, 0, MenuTypeEnum.Administration, false, RoutesByPermissionsConfiguration['proposals']),
];

@Injectable()
export class PermissionService {

  constructor(
    private _menuService: MenuService,
    private _ngxPermissionsService: NgxPermissionsService
  ) {
    this._menuService.loadMenus(PersonInteractionMenus);
  }

  public loadPermissions(userType: string) {
    this._ngxPermissionsService.loadPermissions([userType]);
  }
}