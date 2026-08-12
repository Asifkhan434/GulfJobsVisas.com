using System;
using System.Web.UI;
using System.Web;
public partial class gulfjobsvisas : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        EasyAdsHeadScriptsLiteral.Text = SafeRenderAds(EasyAdsRepository.GetHeadScripts);
        EasyAdsBodyScriptsLiteral.Text = SafeRenderAds(EasyAdsRepository.GetBodyScripts);
        EasyAdsFooterScriptsLiteral.Text = SafeRenderAds(EasyAdsRepository.GetFooterScripts);

        if (IsPostBack)
        {
            return;
        }

        _MainClass mc = new _MainClass();

        // Load data once and store in request-level cache for reuse by controls
        var jobCategories = mc.ActiveJobCategories();
        var countries = mc.Countrywise();

        // Store in HttpContext.Items for request-level caching
        HttpContext.Current.Items["JobCategories"] = jobCategories;
        HttpContext.Current.Items["Countries"] = countries;

        // Bind master page controls using cached data
        _footerCategories.DataSource = jobCategories;
        _footerCategories.DataBind();
        _footerCategories2.DataSource = jobCategories;
        _footerCategories2.DataBind();
        _footerrtpcountries.DataSource = countries;
        _footerrtpcountries.DataBind();
        rtpcategories1.DataSource = jobCategories;
        rtpcategories1.DataBind();

        rtpcites.DataSource = countries;
        rtpcites.DataBind();
    }

    protected bool ShowTopCategories(int i)
    {
        return i > 2;
    }

    protected bool FirstMenu(int i)
    {
        return i < 5;
    }

    protected bool SecondMenu(int i)
    {
        return i > 5 && i < 10;
    }

    protected bool ProfileImage(string imglink)
    {
        return !String.IsNullOrWhiteSpace(imglink);
    }

    protected bool ProfileButton(string imglink)
    {
        return String.IsNullOrWhiteSpace(imglink);
    }

    private static string SafeRenderAds(Func<string> renderer)
    {
        try
        {
            return renderer();
        }
        catch
        {
            return String.Empty;
        }
    }
}
