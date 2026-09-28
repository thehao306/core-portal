using System.Collections.Generic;
using System.Collections.Specialized;

namespace TSFramework.Core.Helpers
{
    public static class FormHelper
    {
         public static Dictionary<string, object> NameValueCollectionToDictionary(NameValueCollection nvc, bool handleMultipleValuesPerKey = true)
        {
            var result = new Dictionary<string, object>();
            foreach (string key in nvc.Keys)
            {
                if (handleMultipleValuesPerKey)
                {
                    string[] values = nvc.GetValues(key);
                    if (values?.Length == 1)
                    {
                        result.Add(key, values[0]);
                    }
                    else
                    {
                        result.Add(key, values);
                    }
                }
                else
                {
                    result.Add(key, nvc[key]);
                }
            }

            return result;
        }
    }
}