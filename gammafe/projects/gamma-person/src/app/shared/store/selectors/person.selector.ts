import { IAppState } from 'GammaLib';

export const selectCurrentPerson = (state: IAppState) => 
  (state && state.person) ? state.person : null;
