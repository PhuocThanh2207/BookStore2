using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

/// <summary>
/// Cau hinh ASP.NET Web API 2. Goi 1 lan trong Global.asax.
///  - Route bang attribute: [RoutePrefix("api/...")] + [Route(...)]
///  - Chi tra JSON camelCase, bo XML
///  - Moi request ghi phai co header X-Requested-With (chong CSRF)
/// </summary>
public static class WebApiConfig
{
    public static void Register(HttpConfiguration config)
    {
        config.MapHttpAttributeRoutes();

        config.Formatters.Remove(config.Formatters.XmlFormatter);
        JsonSerializerSettings json = config.Formatters.JsonFormatter.SerializerSettings;
        json.ContractResolver = new CamelCasePropertyNamesContractResolver();
        json.DateFormatString = "yyyy-MM-ddTHH:mm:ss";

        config.Filters.Add(new ValidateAjaxRequestFilter());
        config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.LocalOnly;
    }
}
