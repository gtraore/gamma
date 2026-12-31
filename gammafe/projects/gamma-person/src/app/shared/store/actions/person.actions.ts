import { createAction, props } from '@ngrx/store';
import { InteractionServiceAgent } from 'GammaLib';

export const getCurrentPerson = createAction(
  '[Person] GetCurrentPerson'
);

export const getCurrentPersonSuccess = createAction(
  '[Person] GetCurrentPersonSuccess',
  props<{person: InteractionServiceAgent.PersonDetail}>()
);

