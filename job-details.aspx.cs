using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;

public partial class job_details : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        JobTopAdsLiteral.Text = SafeRenderAds("job_top");
        JobBottomAdsLiteral.Text = SafeRenderAds("job_bottom");

        string url = (RouteData.Values["Slug"] ?? String.Empty).ToString();
        string SearchedEngineID = (RouteData.Values["SearchedEngineID"] ?? String.Empty).ToString();

        // Validate route parameters
        //if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(SearchedEngineID))
       // {
           // Response.Redirect("~/error.html");
           // return;
       // }

        _MainClass mc = new _MainClass();
        var jobDetails = mc.SP_SEARCHED_JOB_DETAILS(url, SearchedEngineID);

        if (jobDetails != null && jobDetails.Any())
        {
            rtpjobdetails.DataSource = jobDetails;
            rtpjobdetails.DataBind();

            rtpdetails1.DataSource = jobDetails;
            rtpdetails1.DataBind();
            rtpMobileApply.DataSource = jobDetails;
            rtpMobileApply.DataBind();
            rtpposts.DataSource = mc.SP_SIMILAR_JOB_(SearchedEngineID);
            rtpposts.DataBind();
            
            // Set page metadata from first result
            var firstItem = jobDetails.First();
            this.Title = firstItem.Title + "| Jobs Found in Gulf Countries  2019-2020 - gulfjobsvisas.com";
            this.MetaKeywords = firstItem.Categories + " , Jobs in Gulf countries, available Jops and Visas, new jobs, visas jobs, abroad jobs, high paying jobs";
            this.MetaDescription = firstItem.Title + " , Find Jobs in Gulf countries. Thousands of Jobs Currently available and more being added Everyday.";
            if (HasApplicationLink(firstItem.SourceLink, firstItem.Email))
            {
                var body = Master.FindControl("bg") as System.Web.UI.HtmlControls.HtmlGenericControl;
                if (body != null)
                {
                    body.Attributes["class"] = (body.Attributes["class"] + " has-mobile-apply-bar").Trim();
                }
            }
        }

    }


    protected bool displayimage(object poshtedon)
    {
        return poshtedon != null && poshtedon.ToString().Length > 10;
    }
    protected bool GetVisibleAd(string poshtedon)
    {
        return !String.IsNullOrWhiteSpace(poshtedon);
    }
    protected bool HasApplicationLink(string sourceLink, string email)
    {
        return !String.IsNullOrWhiteSpace(sourceLink) || !String.IsNullOrWhiteSpace(email);
    }
    protected string NormalizeExternalUrl(string url)
    {
        if (String.IsNullOrWhiteSpace(url))
        {
            return String.Empty;
        }

        string cleanUrl = url.Trim();
        if (cleanUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            cleanUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return cleanUrl;
        }

        return "https://" + cleanUrl;
    }
    protected string GetApplicationUrl(string sourceLink, string email, string title)
    {
        if (!String.IsNullOrWhiteSpace(sourceLink))
        {
            return NormalizeExternalUrl(sourceLink);
        }

        if (!String.IsNullOrWhiteSpace(email))
        {
            return "mailto:" + email.Trim() + "?subject=" + HttpUtility.UrlEncode(title ?? "Job Application");
        }

        return String.Empty;
    }
    protected string GetApplicationTarget(string sourceLink, string email)
    {
        return !String.IsNullOrWhiteSpace(sourceLink) ? "_blank" : String.Empty;
    }
    protected string GetApplicationRel(string sourceLink, string email)
    {
        return !String.IsNullOrWhiteSpace(sourceLink) ? "noopener noreferrer nofollow" : String.Empty;
    }
    protected string ShortTitle(string title)
    {
        if (String.IsNullOrWhiteSpace(title))
        {
            return "Interested in this job?";
        }

        string cleanTitle = title.Trim();
        return cleanTitle.Length > 42 ? cleanTitle.Substring(0, 39) + "..." : cleanTitle;
    }
    protected string Vacancies(string novVacancies)
    {
        return !String.IsNullOrWhiteSpace(novVacancies)
            ? "Total number of vacancies are " + novVacancies + " as per advertisement."
            : "Number of vacancies are not shown in the advertisement.";
    }
    protected string Experience(string experiences, string newspaper)
    {
        return !String.IsNullOrWhiteSpace(experiences)
            ? "The ideal candidate must have at least " + experiences + " of proven work experience in the similar field."
            : "Experience is not mentioned in the " + newspaper + ".";
    }
    protected string Qualification(string edu, string newspaper)
    {
        return !String.IsNullOrWhiteSpace(edu)
            ? "The ideal candidate should possess minimum " + edu + " from a recognized institute."
            : "Minimum education requirements are not mentioned in the job advertisement by the employer however a well educated person is always prioritized.";
    }
    protected string JobType(string JT, string newspaper)
    {
        return !String.IsNullOrWhiteSpace(JT)
            ? "This is a " + JT
            : "Job Type is not mentioned in the " + newspaper + " advertisement.";
    }

    protected void rtpjobdetails_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
        {
            return;
        }

        Literal literal = e.Item.FindControl("JobMiddleAdsLiteral") as Literal;
        if (literal != null)
        {
            literal.Text = SafeRenderAds("job_middle");
        }
    }

    private static string SafeRenderAds(string placement)
    {
        try
        {
            return EasyAdsRepository.RenderActiveAdsByPlacement(placement);
        }
        catch
        {
            return String.Empty;
        }
    }

}
