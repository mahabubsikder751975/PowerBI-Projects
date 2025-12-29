using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace PowerstationsCountryWise
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Attribute routing.
            config.MapHttpAttributeRoutes();
            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.PreserveReferencesHandling = Newtonsoft.Json.PreserveReferencesHandling.None;
            //json.SerializerSettings.TypeNameHandling = Newtonsoft.Json.TypeNameHandling.Objects;
            //json.SerializerSettings.TypeNameAssemblyFormat = System.Runtime.Serialization.Formatters.FormatterAssemblyStyle.Simple  ;
            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }
    }
}
