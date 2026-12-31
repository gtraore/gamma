import { Injectable } from '@angular/core';
import { MomentDateAdapter } from '@angular/material-moment-adapter';
import { Moment } from 'moment';
import * as moment_ from 'moment';

const moment = moment_;

@Injectable()
export class CustomDateAdapter extends MomentDateAdapter {

	public dateFormat = 'DD/MM/YYYY HH:mm:ss';

	override parse(value: any, parseFormat: string): Moment | null {
		let dateFormat: string | string[] = this.dateFormat || parseFormat;
		if (value && typeof value == 'string') {
			if (moment(value, dateFormat).format(dateFormat) !== value) {
				return null;
			}
			return moment.utc(value, dateFormat).locale(this.locale);
		}
		return value ? moment(value).locale(this.locale) : null;
	}

	override format(date: Moment): string {
		return super.format(date, this.dateFormat);
	}

	override createDate(year: number, month: number, date: number): Moment {
		if (month < 0 || month > 11) {
			throw Error(`Invalid month index "${month}". Month index has to be between 0 and 11.`);
		}

		if (date < 1) {
			throw Error(`Invalid date "${date}". Date has to be greater than 0.`);
		}

		let result = moment.utc({ year, month, date }).locale(this.locale);

		if (!result.isValid()) {
			throw Error(`Invalid date "${date}" for month with index "${month}".`);
		}

		return result;
	}

	getDateDelta( fromDate: Date, toDate: Date ) : string {
		var fromMs = Date.parse( fromDate.toISOString() );
		var toMs = Date.parse( toDate.toISOString() );
		var deltaSeconds = ( ( toMs - fromMs ) / 1000 );

		var deltas = [
			this.formatDelta( this.calculateSeconds( deltaSeconds ) ),
			this.formatDelta( this.calculateMinutesSeconds( deltaSeconds ) ),
			this.formatDelta( this.calculateHoursMinutesSeconds( deltaSeconds ) ),
			this.formatDelta( this.calculateDaysHoursMinutesSeconds( deltaSeconds ) ),
			this.formatDelta( this.calculateWeeksDaysHoursMinutesSeconds( deltaSeconds ) ),
			this.calculateMonthsWeeksDaysHoursMinutesSeconds( fromDate, toDate ),
			this.calculateYearsMonthsWeeksDaysHoursMinutesSeconds( fromDate, toDate )
		];

		deltas = deltas.filter(
			( value, index ) => {
				return( ! index || (! value.startsWith( "0" ) && ! value.startsWith( "-" )) );
			}
		);

		var delta = deltas.pop();

		if(delta){
			if(delta.startsWith( "0" ) || delta.startsWith( "-" )){
				return "il y a moins de 1 sec.";
			}
			else{
				return "il y a " + delta;
			}
		}
		else{
			return "il y a moins de 1 sec.";
		}
	}

	private calculateYearsMonthsWeeksDaysHoursMinutesSeconds( fromDate: Date, toDate: Date ) : string {
		var months;

		months = (toDate.getFullYear() - fromDate.getFullYear()) * 12;
		months -= fromDate.getMonth();
		months += toDate.getMonth();
		months = months <= 0 ? 0 : months;

		var years = Math.floor( months / 12 );
    
		return( years + " a." );
	}

	private calculateMonthsWeeksDaysHoursMinutesSeconds( fromDate: Date, toDate: Date ) : string {
		var months;

		months = (toDate.getFullYear() - fromDate.getFullYear()) * 12;
		months -= fromDate.getMonth();
		months += toDate.getMonth();
		months = months <= 0 ? 0 : months;

		return( months + " mois" );
	}

	private calculateWeeksDaysHoursMinutesSeconds( delta: number ) : number[] {
		var weeks = Math.floor( delta / 60 / 60 / 24 / 7 );
		var remainder = ( delta - ( weeks * 60 * 60 * 24 * 7 ) );

		return( [ weeks, ...this.calculateDaysHoursMinutesSeconds( remainder ) ] );
	}

	private calculateDaysHoursMinutesSeconds( delta: number ) : number[] {
		var days = Math.floor( delta / 60 / 60 / 24 );
		var remainder = ( delta - ( days * 60 * 60 * 24 ) );

		return( [ days, ...this.calculateHoursMinutesSeconds( remainder ) ] );
	}

	private calculateHoursMinutesSeconds( delta: number ) : number[] {
		var hours = Math.floor( delta / 60 / 60 );
		var remainder = ( delta - ( hours * 60 * 60 ) );

		return( [ hours, ...this.calculateMinutesSeconds( remainder ) ] );
	}

	private calculateMinutesSeconds( delta: number ) : number[] {
		var minutes = Math.floor( delta / 60 );
		var remainder = ( delta - ( minutes * 60 ) );

		return( [ minutes, ...this.calculateSeconds( remainder ) ] );
	}

	private calculateSeconds( delta: number ) : number[] {
		return( [ Math.floor(delta) ] );
	}

	private formatDelta( values: number[] ) : string {
		var units: string[] = [ "sem.", "j.", "h.", "min.", "sec." ];
		var parts: string[] = [];
    
		for ( var value of values.slice().reverse() ) {
			parts.unshift( value.toLocaleString() + " " + units.pop() );
		}

		return( parts[0] );

	}
}