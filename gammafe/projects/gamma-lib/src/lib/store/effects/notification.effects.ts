import { Injectable } from '@angular/core';
import { map, tap } from 'rxjs';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { MatSnackBar} from '@angular/material/snack-bar';
import { SnackBarComponent } from '../../components/snackbar';
import { NotificationActions } from '../actions';

@Injectable()
export class NotificationEffects {

  private _commonConfig = {
    duration: 5000,
    verticalPosition: 'top' as const
  };

  constructor(
    private _actions$: Actions,
    private _matSnackBar: MatSnackBar
  ) { }

  showSuccess$ = createEffect(() =>
    this._actions$.pipe(
      ofType(NotificationActions.showSuccess),
      map((action: any) => action.message),
      tap((message: string) => 
        this._matSnackBar.openFromComponent(SnackBarComponent, Object.assign({}, this._commonConfig, {
          duration: 5000,
          data: {'message': message ? message : 'Modifications enregistrées avec succès', 'className': 'success'}
        }))
      )
    ), {dispatch: false}
  );

  showError$ = createEffect(() =>
    this._actions$.pipe(
      ofType(NotificationActions.showError),
      map((action: any) => action.message),
      tap((message: string) => 
        this._matSnackBar.openFromComponent(SnackBarComponent, Object.assign({}, this._commonConfig, {
          duration: 5000,
          data: {'message': message ? message : 'Erreur de serveur', 'className': 'error'}
        }))
      )
    ), {dispatch: false}
  );
}
