using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

class BaseOsm
{
    protected T GetAttribute<T>(string attrName, XmlAttributeCollection attributes)
    {
        string str = attributes[attrName].Value;
        return (T)Convert.ChangeType(str, typeof(T));
    }
}
