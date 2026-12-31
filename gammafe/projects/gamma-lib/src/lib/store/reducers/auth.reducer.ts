import { createReducer, on } from '@ngrx/store';
import { AuthActions } from '../actions';

export const authReducer = createReducer(
  null,

  on(AuthActions.loginSuccess, (state: any, action: any) => {
    return action.user;
  }),

  on(AuthActions.getLoggedInPerson, (state: any, action: any) => {
    return state.loggedInPerson;
  })
);