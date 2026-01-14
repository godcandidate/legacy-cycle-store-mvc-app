using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;



public static class UrlExtensions
{
    //URL Helper to return webresource.axd link to embedded resources in an assembly
    public static string WebResource(this IUrlHelper urlHelper, Type type, string resourcePath)
    {
        //ASP.NET Core uses static file serving instead of WebResource.axd
        //Convert embedded resource path to static file path
        var assemblyName = type.Assembly.GetName().Name;
        var cleanPath = resourcePath.Replace(".", "/");
        return $"/resources/{assemblyName}/{cleanPath}";
    }
}
