using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HomeTopAdsLiteral.Text = SafeRenderAds("home_top");
        HomeMiddleAdsLiteral.Text = SafeRenderAds("home_middle");
        HomeBottomAdsLiteral.Text = SafeRenderAds("home_bottom");

        if (!IsPostBack)
        {
            _MainClass mc = new _MainClass();
            var countries = mc.Countrywise();
            var categories = mc.ActiveJobCategories().Take(10).ToList();
            var latestJobs = mc.TOP_POSTS();

            rptHomeCountries.DataSource = countries;
            rptHomeCountries.DataBind();
            NoCountriesPanel.Visible = countries == null || countries.Count == 0;

            rptHomeCategories.DataSource = categories;
            rptHomeCategories.DataBind();
            NoCategoriesPanel.Visible = categories == null || categories.Count == 0;

            rtpposts.DataSource = latestJobs;
            rtpposts.DataBind();
            NoLatestJobsPanel.Visible = latestJobs == null || latestJobs.Count == 0;

            this.Title = "LATEST JOBS IN GULF COUNTRIES | GULFJOBSVISAS.COM";
            this.MetaDescription = "?? Latest Gulf Countrie. ?? Looking for Latest Jobs in Gulf Countries? Find a wide range of jobs in UAE. Fresh jobs vacancies in IT, Engineering, Accountancy &amp; more.";
            this.MetaKeywords = "Latest Jobs,Popular Jobs, Cleaner Jobs, Driver Jobs, Engineering Jobs, General Workers, Govt Jobs, Hotel Jobs, IT jobs, Labour Jobs, Management Jobs, Marketing Jobs, Medical Jobs,Office Jobs,Packing Workers,Plumber Jobs,Security Gaurds Jobs,Skilled Labour Jobs,Teaching Jobs,Technical Jobs,Waiter Jobs &amp; more";
            _jobsCount.InnerText = "LATEST JOBS IN GULF COUNTRIES | GULFJOBSVISAS.COM";

            HtmlMeta tag = new HtmlMeta();
            tag.Attributes.Add("property", "og:title");
            tag.Content = "LATEST JOBS IN GULF COUNTRIES | GULFJOBSVISAS.COM";
            Page.Header.Controls.Add(tag);

            HtmlMeta tag1 = new HtmlMeta();
            tag1.Attributes.Add("property", "og:description");
            tag1.Content = "?? Latest Gulf Countrie. ?? Looking for Latest Jobs in Gulf Countries? Find a wide range of jobs in UAE. Fresh jobs vacancies in IT, Engineering, Accountancy &amp; more.";
            Page.Header.Controls.Add(tag1);

            HtmlMeta tagurl = new HtmlMeta();
            tagurl.Attributes.Add("property", "og:url");
            tagurl.Content = "https://gulfjobsvisas.com";
            Page.Header.Controls.Add(tagurl);
        }
        else
        {
            _jobsCount.InnerText = "LATEST JOBS IN GULF COUNTRIES | GULFJOBSVISAS.COM";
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
