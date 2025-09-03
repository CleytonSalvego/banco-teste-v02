using System.ComponentModel;
using System;
using System.Collections.Generic;
using ManagementTestSystem.Domain.Enums;
using System.Linq;
using Janus.Windows.EditControls;

namespace ManagementTestSystem.App.Shared.Modules
{
    public static class modExtension
    {
        public static string GetEnumDescription(this Enum enumValue)
        {
            var field = enumValue.GetType().GetField(enumValue.ToString());
            if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
            {
                return attribute.Description;
            }
            throw new ArgumentException("Not found.", nameof(enumValue));
        }

        public static T GetEnumValueByDescription<T>(this string description) where T : Enum
        {
            foreach (Enum enumItem in Enum.GetValues(typeof(T)))
            {
                if (enumItem.GetEnumDescription() == description)
                {
                    return (T)enumItem;
                }
            }
            throw new ArgumentException("Not found.", nameof(description));
        }

        public static Dictionary<string, string> GetEnumList<T>() where T: Enum
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            var enumValues = Enum.GetValues(typeof(T)).Cast<T>().Select(x => new { Value = x, Name = x.ToString() });

            if (!enumValues.Any()) return null;

            foreach (var item in enumValues)
            {
                result.Add(key: item.Value.ToString(), value: item.Name);
            }

            return result;
        }

    }


}
