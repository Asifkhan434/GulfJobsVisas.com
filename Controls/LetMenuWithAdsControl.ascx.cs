using System;
using System.Web.UI;
using System.Web;
using System.Linq;

public partial class LetMenuWithAdsControl1 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SidebarTopAdsLiteral.Text = SafeRenderAds("sidebar_top");
        SidebarMiddleAdsLiteral.Text = SafeRenderAds("sidebar_middle");
        SidebarBottomAdsLiteral.Text = SafeRenderAds("sidebar_bottom");

        if (IsPostBack)
        {
            return;
        }

        // Use cached data from master page if available, otherwise load fresh
        var jobCategories = HttpContext.Current.Items["JobCategories"] as System.Collections.Generic.List<Sp_JobsCategoriesResult>;
        var countries = HttpContext.Current.Items["Countries"] as System.Collections.Generic.List<Sp_Jobs_CountriesResult>;

        if (jobCategories != null)
        {
            rtpcategores.DataSource = jobCategories;
            rtpcategores.DataBind();
        }
        else
        {
            // Fallback if cache not available
            _MainClass mc = new _MainClass();
            rtpcategores.DataSource = mc.ActiveJobCategories();
            rtpcategores.DataBind();
        }

        if (countries != null)
        {
            rtpcites.DataSource = countries;
            rtpcites.DataBind();
        }
        else
        {
            // Fallback if cache not available
            _MainClass mc = new _MainClass();
            rtpcites.DataSource = mc.Countrywise();
            rtpcites.DataBind();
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
