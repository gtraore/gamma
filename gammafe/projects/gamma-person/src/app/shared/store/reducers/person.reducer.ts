import { createReducer, on } from '@ngrx/store';
import { PersonActions } from '../actions/';

export const personReducer = createReducer(
  null,

  on(PersonActions.getCurrentPersonSuccess, (state: any, action: any) => {
    return action.person;
  })
);