using Gamma.Data.Entities.Enums;
using System;
using System.Reflection;

namespace Gamma.Business.Utils
{
    public static class DateUtils
    {

        public static TEntity ShiftAllDateTimes<TEntity>(this TEntity entity, int minuteShift)
            where TEntity : class
        {
            try
            {
                if (entity == null) throw new Exception(nameof(TEntity));

                foreach (PropertyInfo property in typeof(TEntity).GetProperties())
                {
                    var propertyType = property.PropertyType;

                    if (property.GetValue(entity) == null)
                    {
                        continue;
                    }

                    if (propertyType == typeof(DateTime))
                    {
                        DateTime dt = (DateTime)property.GetValue(entity);
                        dt = dt.AddMinutes(minuteShift);
                        property.SetValue(entity, dt);
                    }
                    else if (propertyType.Assembly != typeof(int).Assembly)
                    {
                        var a = Convert.ChangeType(property.GetValue(entity), propertyType);
                        property.SetValue(entity, a.ShiftAllDateTimes(minuteShift));
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return entity;
        }
    }
}
