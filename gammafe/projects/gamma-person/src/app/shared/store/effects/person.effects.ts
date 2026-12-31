import { Injectable } from '@angular/core';
import { map, switchMap } from 'rxjs';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { PersonActions } from '../actions/';
import { AuthService, InteractionServiceAgent } from 'GammaLib';

@Injectable()
export class PersonEffects {

  constructor(
    private _actions$: Actions,
    private _authService: AuthService,
    private _interactionService: InteractionServiceAgent.HttpService
  ) {
  }

  getCurrentPerson$ = createEffect(() => 
    this._actions$.pipe(
      ofType(PersonActions.getCurrentPerson),
      switchMap(() => 
        this._interactionService.getPerson(this._authService.getUserId())
          .pipe(
            map((person: InteractionServiceAgent.PersonDetail) => PersonActions.getCurrentPersonSuccess({person}))
          )
      )
    ), { dispatch: true }
  );
}