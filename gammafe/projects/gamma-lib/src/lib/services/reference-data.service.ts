import { Injectable } from '@angular/core';

@Injectable()
export class ReferenceDataService {

  public fetchListDistricts(onLoadFunction: any): void {
    const req = new XMLHttpRequest();
    req.open('GET', 'assets/data/district.json');
    req.onload = () => onLoadFunction(JSON.parse(req.response));
    req.send();
  }
  
  public getListCountries(onLoadFunction: any, sortBy: string = 'fr_short_name'): void {
    const req = new XMLHttpRequest();
    req.open('GET', 'assets/data/country.json', true);
    req.onload = () => {
      const countries: any[] = JSON.parse(req.response);
      if (sortBy) {
        countries.sort(((a, b) => a[sortBy].localeCompare(b[sortBy])))
      }
      onLoadFunction(countries);
    }
    req.send();
  }
}