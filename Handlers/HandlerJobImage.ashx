<%@ WebHandler Language="C#" Class="HandlerJobImage" %>

using System;
using System.Web;
using System.Linq;
using System.Text.RegularExpressions;

public class HandlerJobImage : IHttpHandler {

    public void ProcessRequest (HttpContext context) {
        context.Response.ContentType = "image/jpg";

        var Id = context.Request.QueryString["SearchedEngineID"];

        // SQL Injection Prevention: Validate input format
        if (string.IsNullOrWhiteSpace(Id) || !IsValidId(Id))
        {
            context.Response.StatusCode = 400;
            context.Response.End();
            return;
        }

        using (var dc= new JobPostsDataClassesDataContext())
        {
            var file=dc.Jobs.Where(x => x.SearchedEngineID == Id).Select(s=>s.ImageFiles).FirstOrDefault();
            if (file != null)
            {
                context.Response.BinaryWrite(file.ToArray());
            }
        }
    }

    private bool IsValidId(string id)
    {
        // Allow only alphanumeric characters and common separators
        return Regex.IsMatch(id, @"^[a-zA-Z0-9\-_]+$");
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}