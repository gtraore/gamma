import * as moment_ from 'moment';

const moment = moment_;

export function setTime(date: Date, timeString: string) {
  if (!date) {
  	return null;
  }
  if (!timeString) {
    return date;
  }
  var time = moment(timeString, 'HH:mm');

  return moment(date).set({
    hour:   time.get('hour'),
    minute: time.get('minute'),
    second: time.get('second')
  }).toDate();
}

/**
 * isoweekday: Monday 1 --> Sunday 7
 */
export function findNextWeekDay(fromDate: Date, weekDayToFind: number): Date {
  let searchDate = moment(fromDate);
  while (searchDate.isoWeekday() !== weekDayToFind) {
    searchDate.add(1, 'day'); 
  }
  return searchDate.toDate();
}