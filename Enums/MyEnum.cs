using System;
using System.Collections.Generic;
using System.Text;

namespace MauiXamlInflatorBug.Enums
{
    public enum MyEnum
    {
        Value1,
        Value2,
        Value3
    }

    // Rename to any name except [NameOfEnum]Extension and the issue is resolved.
    internal static class MyEnumExtension
    {
        public static string ToFriendlyString(this MyEnum value)
        {
            return value switch
            {
                MyEnum.Value1 => "First Value",
                MyEnum.Value2 => "Second Value",
                MyEnum.Value3 => "Third Value",
                _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
            };
        }
    }
}
