using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

public partial class jobs_by_categories : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            return;
        }

        string slug = (RouteData.Values["Slug"] ?? String.Empty).ToString();
        string listingType = (RouteData.Values["jobstype"] ?? String.Empty).ToString();

        if (String.IsNullOrWhiteSpace(slug) || String.IsNullOrWhiteSpace(listingType))
        {
            Response.Redirect("~/error.html");
            return;
        }

        _MainClass mc = new _MainClass();
        string readableName = ToTitleCase(slug);
        string pageTitle = readableName + " | GULFJOBSVISAS.COM";
        string metaKeywords = "Latest Jobs, Gulf Jobs, Visa Jobs, Jobs by Country, Jobs by Category";
        string metaDescription = pageTitle + " | Find fresh Gulf jobs, overseas vacancies, and application details.";
        int totalJobs = 0;
        var jobs = mc.AllTypeSearched(slug);
        ArchiveTopAdsLiteral.Text = SafeRenderArchiveAds("top");
        ArchiveMiddleAdsLiteral.Text = SafeRenderArchiveAds("middle");
        ArchiveBottomAdsLiteral.Text = SafeRenderArchiveAds("bottom");

        if (listingType == "jobs-in")
        {
            totalJobs = GetTotal(mc.COUNTRYJOBSCOUNT(slug));
            pageTitle = "Jobs in " + readableName + " | GULFJOBSVISAS.COM";
            _jobsCount.InnerText = "Jobs in " + readableName;
            H2.InnerText = "Latest Jobs in " + readableName;
            BreadcrumbCurrent.InnerText = "Jobs in " + readableName;
            ArchiveArticleTitle.InnerText = "Jobs in " + readableName + " Guide";
            ArchiveSummary.InnerText = totalJobs > 0
                ? totalJobs + " available jobs found in " + readableName + "."
                : "Browse the latest available jobs in " + readableName + ".";

            var details = mc.CountriesDetails(slug).FirstOrDefault();
            if (details != null)
            {
                metaDescription = FirstNonEmpty(details.ShortDesc, metaDescription);
                metaKeywords = "Jobs in " + details.name + ", Gulf Jobs, Overseas Jobs, Visa Jobs";
                SetHtml(ArchiveLongLiteral, FirstNonEmpty(details.LongDesc, details.ShortDesc));
            }
        }
        else if (listingType == "jobs-published-in")
        {
            totalJobs = GetTotal(mc.SOURCEJOBSCOUNT(slug));
            pageTitle = "Jobs published in " + readableName + " | GULFJOBSVISAS.COM";
            _jobsCount.InnerText = "Jobs published in " + readableName;
            H2.InnerText = "Latest Jobs published in " + readableName;
            BreadcrumbCurrent.InnerText = "Jobs published in " + readableName;
            ArchiveArticleTitle.InnerText = "Jobs Published in " + readableName;
            ArchiveSummary.InnerText = totalJobs > 0
                ? totalJobs + " available jobs found from " + readableName + "."
                : "Browse jobs published from " + readableName + ".";

            var details = mc.sp_PostResourseDetails(slug).FirstOrDefault();
            if (details != null)
            {
                metaDescription = FirstNonEmpty(details.MetaDecriptionTag, metaDescription);
                metaKeywords = FirstNonEmpty(details.Title, readableName) + ", Gulf Jobs, Overseas Jobs, Visa Jobs";
                SetHtml(ArchiveLongLiteral, FirstNonEmpty(details.LongDesc, details.MetaDecriptionTag));
            }
        }
        else
        {
            totalJobs = GetTotal(mc.CATEGORYJOBSCOUNT(slug));
            pageTitle = readableName + " | GULFJOBSVISAS.COM";
            _jobsCount.InnerText = readableName;
            H2.InnerText = "Latest " + readableName;
            BreadcrumbCurrent.InnerText = readableName;
            ArchiveArticleTitle.InnerText = readableName + " Jobs Guide";
            ArchiveSummary.InnerText = totalJobs > 0
                ? totalJobs + " available jobs found in this category."
                : "Browse the latest jobs in this category.";

            var details = mc.CategoriesDetails(slug).FirstOrDefault();
            if (details != null)
            {
                metaDescription = FirstNonEmpty(details.DecriptionTag, metaDescription);
                metaKeywords = FirstNonEmpty(details.KeyWords, metaKeywords);
                SetHtml(ArchiveLongLiteral, FirstNonEmpty(details.LongDescription, details.DecriptionTag));
            }
        }

        lvjobs.DataSource = jobs;
        lvjobs.DataBind();
        NoJobsPanel.Visible = jobs == null || jobs.Count == 0;
        if (NoJobsPanel.Visible && HttpContext.Current != null && HttpContext.Current.Items["DatabaseUnavailable"] != null)
        {
            NoJobsTitle.InnerText = "Jobs could not be loaded";
            NoJobsMessage.InnerText = "The database connection is not available right now. Please check the SQL Server connection and refresh this page.";
        }
        ArchiveLongContentPanel.Visible = !String.IsNullOrWhiteSpace(ArchiveLongLiteral.Text);

        this.Title = pageTitle;
        this.MetaKeywords = metaKeywords;
        this.MetaDescription = metaDescription;
        AddOpenGraph("og:title", pageTitle);
        AddOpenGraph("og:url", "https://gulfjobsvisas.com/" + listingType + "/" + slug);
        AddOpenGraph("og:description", metaDescription);
    }

    protected bool GetVisibleAd(string poshtedon)
    {
        return !String.IsNullOrWhiteSpace(poshtedon);
    }

    protected bool GetVisibleAd(int i)
    {
        return i % 10 == 0;
    }

    protected bool GetVisibleAdLinks(int i)
    {
        return i == 6 || i == 16 || i == 26 || i == 36 || i == 46 || i == 56;
    }

    protected string RenderArchiveAds(string position)
    {
        string listingType = (RouteData.Values["jobstype"] ?? String.Empty).ToString();
        string suffix = String.Equals(position, "middle", StringComparison.OrdinalIgnoreCase)
            ? "middle"
            : (String.Equals(position, "bottom", StringComparison.OrdinalIgnoreCase) ? "bottom" : "top");

        if (String.Equals(listingType, "jobs-in", StringComparison.OrdinalIgnoreCase))
        {
            return EasyAdsRepository.RenderActiveAdsByPlacement("category_" + suffix);
        }

        if (String.Equals(listingType, "jobs-published-in", StringComparison.OrdinalIgnoreCase))
        {
            return String.Empty;
        }

        return EasyAdsRepository.RenderActiveAdsByPlacement("category_" + suffix);
    }

    private static int GetTotal<T>(IEnumerable<T> results)
    {
        if (results == null)
        {
            return 0;
        }

        object first = results.Cast<object>().FirstOrDefault();
        if (first == null)
        {
            return 0;
        }

        var property = first.GetType().GetProperty("_TotalJobs");
        object value = property != null ? property.GetValue(first, null) : null;
        return value == null ? 0 : Convert.ToInt32(value);
    }

    private static string ToTitleCase(string slug)
    {
        return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
            (slug ?? String.Empty).Replace('-', ' ').Trim().ToLowerInvariant());
    }

    private static string FirstNonEmpty(string value, string fallback)
    {
        return String.IsNullOrWhiteSpace(value) ? fallback : value;
    }

    private static void SetHtml(System.Web.UI.WebControls.Literal literal, string value)
    {
        literal.Text = FormatArticleHtml(value);
    }

    private static string FormatArticleHtml(string value)
    {
        if (String.IsNullOrWhiteSpace(value))
        {
            return String.Empty;
        }

        string trimmed = value.Trim();
        if (System.Text.RegularExpressions.Regex.IsMatch(trimmed, @"</?(p|h[1-6]|ul|ol|li|div|section|article|blockquote|table|br)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
        {
            return trimmed;
        }

        string encoded = HttpUtility.HtmlEncode(trimmed);
        string[] paragraphs = System.Text.RegularExpressions.Regex.Split(encoded, @"(?:\r?\n){2,}");
        return String.Join(Environment.NewLine, paragraphs
            .Where(paragraph => !String.IsNullOrWhiteSpace(paragraph))
            .Select(paragraph => "<p>" + paragraph.Replace(Environment.NewLine, "<br />") + "</p>")
            .ToArray());
    }

    private void AddOpenGraph(string property, string content)
    {
        OpenGraphLiteral.Text += "<meta property=\"" + HttpUtility.HtmlAttributeEncode(property) + "\" content=\"" + HttpUtility.HtmlAttributeEncode(content ?? String.Empty) + "\" />" + Environment.NewLine;
    }

    private string SafeRenderArchiveAds(string position)
    {
        try
        {
            return RenderArchiveAds(position);
        }
        catch
        {
            return String.Empty;
        }
    }
}
