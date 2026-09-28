using System;

namespace CenIT.CMS.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class PluginControlAttribute : Attribute
    {
        public PluginControlAttribute(string controlKey, string controlName, string description)
        {
            ControlKey = controlKey;
            ControlName = controlName;
            Description = description;
        }

        public string ControlKey { get; }

        public string ControlName { get; }

        public string Description { get; }
    }
}