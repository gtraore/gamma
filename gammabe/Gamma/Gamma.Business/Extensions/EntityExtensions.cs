using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Gamma.Business.Extensions
{
    public static class EntityExtensions
    {
        /// <summary>
        /// Generic method to get the description from an enum
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="val"></param>
        /// <returns></returns>
        public static string ToDescriptionString<TEntity>(this TEntity val)
            where TEntity : struct, IConvertible
        {
            DescriptionAttribute[] attributes = (DescriptionAttribute[])val
               .GetType()
               .GetField(val.ToString())
               .GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : string.Empty;
        }

        public static T GetValueFromDescription<T>(this string description)
            where T : struct, IConvertible
        {
            foreach (var field in typeof(T).GetFields())
            {
                if (Attribute.GetCustomAttribute(field,
                typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                {
                    if (attribute.Description == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name == description)
                        return (T)field.GetValue(null);
                }
            }
            return default;
        }

        /// <summary>
        /// Generic method to produce DTOs. (Every DTO Property has to be present in the BASE entity)
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <typeparam name="TDTO"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static TDTO ToDetail<TEntity, TDTO>(this TEntity entity)
            where TEntity : class
            where TDTO : class
        {
            try
            {
                if (entity == null) throw new Exception(nameof(TEntity));

                TDTO dto = Activator.CreateInstance<TDTO>();

                //Set value if the entity has a property with the SAME NAME and that property is NOT NULL
                foreach (PropertyInfo dtoPropertyInfo in typeof(TDTO).GetProperties().Where(x => typeof(TEntity).GetProperty(x.Name) != null))
                {
                    var entityPropertyInfo = typeof(TEntity).GetProperty(dtoPropertyInfo.Name);
                    dtoPropertyInfo.SetValue(dto, entityPropertyInfo.GetValue(entity));
                }

                return dto;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Generic method to patch DTOs. (Every DTO Property has to be present in the BASE entity)
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <typeparam name="TDTO"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static TEntity PatchEntity<TEntity, TDTO>(this TEntity entity, TDTO dto, bool overrideValues = false)
            where TEntity : class
            where TDTO : class
        {
            try
            {
                if (dto == null) throw new Exception(nameof(TDTO));

                foreach (PropertyInfo entityPropertyInfo in typeof(TEntity).GetProperties().Where(x => typeof(TDTO).GetProperty(x.Name) != null && (overrideValues || x.GetValue(entity) == null)))
                {
                    var dtoPropertyInfo = typeof(TDTO).GetProperty(entityPropertyInfo.Name);
                    entityPropertyInfo.SetValue(entity, dtoPropertyInfo.GetValue(dto));
                }

                return entity;
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static TEntity ToNewEntity<TDTO, TEntity>(this TDTO dto)
            where TEntity : class
            where TDTO : class
        {
            TEntity entity;
            try
            {
                if (dto == null) throw new Exception(nameof(TEntity));

                entity = Activator.CreateInstance<TEntity>();

                foreach (PropertyInfo dtoProperty in (typeof(TDTO)).GetProperties())
                {
                    if (typeof(TEntity).GetProperty(dtoProperty.Name) != null && dtoProperty.GetValue(dto) != null)
                    {
                        PropertyInfo entityProperty = typeof(TEntity).GetProperty(dtoProperty.Name);
                        entityProperty.SetValue(entity, dtoProperty.GetValue(dto));
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return entity;
        }

        public static TEntity CreateEmpty<TEntity>()
            where TEntity : class
        {
            TEntity entity;
            try
            {
                entity = Activator.CreateInstance<TEntity>();
                foreach (PropertyInfo property in typeof(TEntity).GetProperties())
                {
                    var propertyType = property.PropertyType;

                    if (property.GetValue(entity) != null) continue;

                    if (propertyType == typeof(string))
                    {
                        property.SetValue(entity, "");
                    }
                    else if (propertyType == typeof(int))
                    {
                        property.SetValue(entity, 0);
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return entity;
        }

        public static void EmptyNullables<TEntity>(this TEntity entity)
            where TEntity : class
        {
            try
            {
                foreach (PropertyInfo property in (typeof(TEntity)).GetProperties())
                {
                    var propertyType = property.PropertyType;

                    if (property.GetValue(entity) != null) continue;

                    if (propertyType == typeof(string))
                    {
                        property.SetValue(entity, "");
                    }
                    else if (propertyType == typeof(int))
                    {
                        property.SetValue(entity, 0);
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
