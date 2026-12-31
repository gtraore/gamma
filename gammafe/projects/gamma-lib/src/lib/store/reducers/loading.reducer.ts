import { Action, createReducer, on } from '@ngrx/store';
import { LoadingActions } from '../actions';

export const loadingReducer = createReducer(
  false,

  on(LoadingActions.showLoading, (state: any, action: any) => {
    return true;
  }),

  on(LoadingActions.hideLoading, (state: any, action: any) => {
    return false;
  })
);