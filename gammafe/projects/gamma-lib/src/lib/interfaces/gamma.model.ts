import { InteractionServiceAgent } from '../services/';

export enum EmployeeAccess {
  Administrator = 1,
  Agent = 2
}

export enum TemplateType {
  Email = 1,
  Sms = 2,
}

export enum TimeUnitsEnum {
  Seconds = 1,
  Minutes = 2,
  Hours = 3,
  Days = 4,
  Weeks = 5,
  Months = 6,
  Years = 7,
}

export enum PromotionType {
  Amount = 1,
  Rate = 2,
  Quantity = 3
}

export enum ArticleType {
  Dish = 1,
  Product = 2,
  Tool = 3
}

export enum DelivrerType {
  Bike = 1,
  Motorbike = 2,
  TricycleCargo = 3,
  Car = 4,
  Truck = 5
}

export enum DelivrerRateOption {
  Distance = 1,
  Time = 2
}

export enum Currency {
  CFA = 1,
  EUR = 2
}

export enum IngredientType {
  Meat = 1,
  Fruit = 2,
  Vegetable = 3,
  Cheese = 4,
  Sauce = 5,
  Spice = 6,
  PizzaBase = 7
}

export enum CommandProcessOption {
  PickUp = 1,
  Delivery = 2,
  PickUpDelivery = 3
}

export enum MeasureUnit {
  Quantity = 1,
  Weight = 2,
  Size = 3,
  Volume = 4
}

export enum IncludeIngredientOption {
  Free = 1,
  Pricing = 2
}

export enum PublicationVisibility {
  Public = 1,
  Linked = 2,
  Selected = 3
}

export enum CommunityVisibility {
  Public = 1,
  Linked = 2,
  Selected = 3
}

export enum AuthorityEnum {
  Employee = 'employee',
  Person = 'person',
  Delivrer = 'delivrer',
  Provider = 'provider'
}

export enum LoginTypeEnum {
  Employee = 'employee',
  Person = 'person',
  Delivrer = 'delivrer',
  Provider = 'provider'
}

export enum MenuTypeEnum {
  Interaction = 'interactionMenu',
  Shopping = 'shoppingMenu',
  Administration = 'administrationMenu'
}

export enum DefaultInteractionEnum {
  Employee = 'persons',
  Person = 'publications',
  Delivrer = 'persons',
  Provider = 'persons'
}

export enum DefaultShoppingEnum {
  Employee = 'persons',
  Person = 'providers-dish',
  Delivrer = 'persons',
  Provider = 'persons'
}

export enum DefaultAdministrationEnum {
  Employee = 'persons',
  Person = 'contracts',
  Delivrer = 'persons',
  Provider = 'persons'
}

export const EmployeeAccessValues = [
  {value : EmployeeAccess.Administrator, name : 'Administrateur'},
  {value : EmployeeAccess.Agent, name : 'Agent'}
];

export const EmployeeAccessMap = EmployeeAccessValues.reduce((acc: any, cur: any) => {
  acc[cur.value] = cur.name;
  return acc;
}, {});

export const TemplateTypeValues = [
  {value : TemplateType.Email, name : 'Email'},
  {value : TemplateType.Sms, name : 'Sms'},
];

export const PromotionTypeList = [
  { name: 'Montant', value: PromotionType.Amount},
  { name: 'Pourcentage', value: PromotionType.Rate},
  { name: 'Quantité', value: PromotionType.Quantity},
];

export const ArticleTypeList = [
  { name: 'Plat', value: ArticleType.Dish},
  { name: 'Produit', value: ArticleType.Product},
  { name: 'Outil', value: ArticleType.Tool},
];

export const DelivrerTypeList = [
  { name: 'Vélo', value: DelivrerType.Bike},
  { name: 'Moto', value: DelivrerType.Motorbike},
  { name: 'Tricyle à chargement', value: DelivrerType.TricycleCargo},
  { name: 'Voiture', value: DelivrerType.Car},
  { name: 'Camion', value: DelivrerType.Truck},
];

export const DelivrerRateOptionList = [
  { name: 'Distance', value: DelivrerRateOption.Distance},
  { name: 'Temps', value: DelivrerRateOption.Time},
];

export const IngredientTypeList = [
  { name: 'Viande', value: IngredientType.Meat},
  { name: 'Fruit', value: IngredientType.Fruit},
  { name: 'Légume', value: IngredientType.Vegetable},
  { name: 'Fromage', value: IngredientType.Cheese},
  { name: 'Sauce', value: IngredientType.Sauce},
  { name: 'Épice', value: IngredientType.Spice},
  { name: 'Base de pizza', value: IngredientType.PizzaBase},
];

export const CommandProcessOptionList = [
  { name: 'À emporter ou livrer', value: CommandProcessOption.PickUpDelivery},
  { name: 'À emporter', value: CommandProcessOption.PickUp},
  { name: 'À livrer', value: CommandProcessOption.Delivery},
];

export const MeasureUnitList = [
  { name: 'Quantité', value: MeasureUnit.Quantity},
  { name: 'Poids', value: MeasureUnit.Weight},
  { name: 'Dimension', value: MeasureUnit.Size},
  { name: 'Volume', value: MeasureUnit.Volume},
];

export const IncludeIngredientOptionList = [
  { name: 'Gratuit', value: IncludeIngredientOption.Free},
  { name: 'Payant', value: IncludeIngredientOption.Pricing},
];

export const PublicationVisibilityList = [
  { name: 'Publique', value: PublicationVisibility.Public},
  { name: 'Mon réseau', value: PublicationVisibility.Linked}
  //,{ name: 'Sélection', value: PublicationVisibility.Selected}
];

export const CommunityVisibilityList = [
  { name: 'Publique', value: CommunityVisibility.Public},
  { name: 'Membres', value: CommunityVisibility.Linked}
  //,{ name: 'Sélection', value: CommunityVisibility.Selected}
];

export const DaysOfWeek = [
  { name: 'Lundi', value: 1},
  { name: 'Mardi', value: 2},
  { name: 'Mercredi', value: 3},
  { name: 'Jeudi', value: 4},
  { name: 'Vendredi', value: 5},
  { name: 'Samedi', value: 6},
  { name: 'Dimanche', value: 7},
];

export const CurrencyList = [
  { name: 'F CFA', value: 1},
  { name: 'EUR', value: 2},
];

export const TimeUnits = [
  { name: 'Secondes', value: TimeUnitsEnum.Seconds},
  { name: 'Minutes', value: TimeUnitsEnum.Minutes},
  { name: 'Heures', value: TimeUnitsEnum.Hours},
  { name: 'Jours', value: TimeUnitsEnum.Days},
  { name: 'Semaines', value: TimeUnitsEnum.Weeks},
  { name: 'Mois', value: TimeUnitsEnum.Months},
  { name: 'Années', value: TimeUnitsEnum.Years},
];

export const CivilityValues = [
  { name: 'Monsieur', value: '1'},
  { name: 'Madame', value: '2'},
  { name: 'Mademoiselle', value: '3'}
];

export const TemplateTypeMap = TemplateTypeValues.reduce((acc: any, cur: any) => {
  acc[cur.value] = cur.name;
  return acc;
}, {});

export interface IUser {
  id?: string;
  referenceId?: string;
  identifier?: string;
  name?: string;
  firstName?: string;
  email?: string;
  photo?: string;
  type?: string; 
}

export interface IAppState {
  loggedInPerson?: IUser;
  loading?: boolean;
  person?: InteractionServiceAgent.PersonDetail,
  searchState?: any;
}
