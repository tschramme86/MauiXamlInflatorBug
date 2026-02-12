using System;
using System.Collections.Generic;
using System.Text;

namespace MauiXamlInflatorBug
{
    internal class MyDataObject<T> where T: Enum
    {
        public T? EnumValue { get; set; }
    }
}
