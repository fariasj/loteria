using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace LoteriaMexicanaWeb
{
    public static class DAExtensions
    {
        public static T Parse<T>(this string value)
        {
            T result = default(T);

            if (!string.IsNullOrEmpty(value))
            {
                TypeConverter tc = TypeDescriptor.GetConverter(typeof(T));
                result = (T)tc.ConvertFrom(value);
            }

            return result;
        }

        public static bool IsNumber(this string x)
        {
            try
            {
                int.Parse(x);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNullOrEmpty(this string x)
        {
            return string.IsNullOrEmpty(x);
        }

        public static bool IsDateTime(this string x)
        {
            try
            {
                DateTime.Parse(x);
                return true;
            }
            catch
            {
                return false;
            }
        }

       
        public static string ToBase64(this string x)
        {
            return DAUtileriasSistema.EncodeToBase64(x);
        }

        public static string FromBase64(this string x)
        {
            return DAUtileriasSistema.DecodeFromBase64(x, true);
        }

        public static string ToTitleCase(this string mText)
        {
            if (mText == null) return mText;

            System.Globalization.CultureInfo cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Globalization.TextInfo textInfo = cultureInfo.TextInfo;

            // TextInfo.ToTitleCase only operates on the string if is all lower case, otherwise it returns the string unchanged.
            return textInfo.ToTitleCase(mText.ToLower());
        }

        public static bool IsBetween<T>(this T number, T minNumber, T maxNumber) where T : IComparable<T>
        {
            return number.CompareTo(minNumber) >= 0 && number.CompareTo(maxNumber) < 0;
        }

        public static XmlDocument ToXml<T>(this T obj)
        {
            return DAUtileriasSistema.ObjectToXml(obj, null, true);
        }

        public static T ToObject<T>(this string x)
        {
            return DAUtileriasSistema.XmlToObject<T>(x);
        }

        public static XmlDocument ToXml<T>(this T obj, XmlSerializerNamespaces nameSpaces)
        {
            return DAUtileriasSistema.ObjectToXml(obj, nameSpaces);
        }

        public static string Transform(this XmlDocument xmlDocument, string stringXSLT)
        {
            return DAUtileriasSistema.TransformXml(stringXSLT, xmlDocument.OuterXml);
        }

        //public static string Transform(this XmlDocument xmlDocument, string stringXSLT)
        //{
        //    return "";
        //}

        public static string ToJSon<T>(this T obj)
        {
            return DAUtileriasSistema.ObjectToJson(obj);
        }
    }

}