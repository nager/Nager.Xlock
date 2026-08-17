using System.ComponentModel;

namespace Nager.Xlock.Helpers
{
    public static class ObjectToDictionaryHelper
    {
        public static IDictionary<string, object> ToDictionary(this object source)
        {
            return source.ToDictionary<object>();
        }

        public static IDictionary<string, T> ToDictionary<T>(this object source)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source", "Unable to convert object to a dictionary. The source object is null.");
            }

            var dictionary = new Dictionary<string, T>();
            foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(source))
            {
                AddPropertyToDictionary(property, source, dictionary);
            }

            return dictionary;
        }

        private static void AddPropertyToDictionary<T>(PropertyDescriptor property, object source, Dictionary<string, T> dictionary)
        {
            object? value = property.GetValue(source);
            if (value != null && IsOfType<T>(value))
            {
                dictionary.Add(property.Name.ToCamelCase(), (T)value);
            }
        }

        private static bool IsOfType<T>(object value)
        {
            return value is T;
        }

        private static string ToCamelCase(this string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            var chars = text.ToCharArray();
            chars[0] = char.ToLower(text[0]);

            return new string(chars);
        }
    }
}
