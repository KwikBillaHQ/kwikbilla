using System.ComponentModel;
using System.Reflection;

namespace KwikBilla.Domain.Common.Extensions
{
    public static class EnumExtension
    {
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            if (Attribute.GetCustomAttribute(field!, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
            {
                return attribute.Description;
            }
            throw new ArgumentException("Item not found.", nameof(value));
        }

        public static T? FromDescription<T>(this string? value) where T : struct, Enum
        {
            foreach (var item in Enum.GetValues<T>())
            {
                if (string.Equals(item.GetDescription(), value, StringComparison.OrdinalIgnoreCase))
                    return item;
            }

            return null;
        }

        public static bool TryParse<TEnum>(this string value, out TEnum? @enum)
            where TEnum : Enum
        {
            @enum = default;
            if (Enum.TryParse(typeof(TEnum), value, out var result))
            {
                @enum = (TEnum)result;
                return true;
            }

            return false;
        }
    }
}