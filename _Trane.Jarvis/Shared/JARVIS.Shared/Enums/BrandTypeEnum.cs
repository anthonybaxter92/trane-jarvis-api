using System.ComponentModel;
using System.Reflection;

namespace JARVIS.Shared.Enums
{
    public enum BrandTypeEnum
    {
        [Description("Celulares")]
        MobilePhone,

        [Description("Computadoras")]
        Computer,

        [Description("Impresoras")]
        Printer
    }

    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }
    }





}
