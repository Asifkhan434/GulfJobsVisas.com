<%@ Application Language="C#" %>
<%@ Import Namespace="System.Web.Routing" %>

<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        RegisterRoutes(RouteTable.Routes);
    }

    static void RegisterRoutes(RouteCollection routes)
    {
        routes.Ignore("{resource}.axd/{*pathInfo}");
        routes.MapPageRoute("", "home", "~/Default.aspx");
        routes.MapPageRoute("", "contact-us", "~/contact-us.aspx");
        routes.MapPageRoute("", "about-us", "~/about-us.aspx");
        routes.MapPageRoute("", "disclaimer", "~/disclaimer.aspx");
        routes.MapPageRoute("", "term-and-condition", "~/term-and-condition.aspx");
        routes.MapPageRoute("", "privacy-policy", "~/privacy-policy.aspx");
        // routes.MapPageRoute("", "jobs/{*Slug}", "~/jobs-by-categories.aspx");
        routes.MapPageRoute("", "{Slug}/job/{*SearchedEngineID}", "~/job-details.aspx");
        routes.MapPageRoute("", "{jobstype}/{*Slug}", "~/jobs-by-categories.aspx");


    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    void Application_Error(object sender, EventArgs e)
    {
        Exception ex = Server.GetLastError();

        try
        {
            string logPath = Server.MapPath("~/App_Data/error-log.txt");
            string message = String.Format(
                "{0:u}\r\nURL: {1}\r\nMessage: {2}\r\n{3}\r\n\r\n",
                DateTime.UtcNow,
                Request.RawUrl,
                ex != null ? ex.GetBaseException().Message : "Unknown error",
                ex);
            System.IO.File.AppendAllText(logPath, message);
        }
        catch
        {
            // Avoid masking the original exception if logging fails.
        }
    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }

</script>
