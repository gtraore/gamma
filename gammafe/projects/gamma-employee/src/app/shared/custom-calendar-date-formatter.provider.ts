import { CalendarDateFormatter, DateFormatterParams } from 'angular-calendar';
import { formatDate } from '@angular/common';
import { Injectable } from '@angular/core';
import * as moment_ from 'moment-timezone';

const moment = moment_;

@Injectable()
export class CustomCalendarDateFormatter extends CalendarDateFormatter {

  // you can override any of the methods defined in the parent class

  public monthViewColumnHeader({ date, locale }: DateFormatterParams): string {
    return moment(date).locale(locale).format('dddd');
  }

  public monthViewDayNumber({ date, locale }: DateFormatterParams): string {
    return moment(date).locale(locale).format('D');
  }

}