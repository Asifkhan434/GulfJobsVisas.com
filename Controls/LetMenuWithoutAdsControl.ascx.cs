using System;
using System.Web.UI;
using System.Web;
using System.Linq;

public partial class Controls_LetMenuWithoutAdsControl : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            return;
        }

        // Use cached data from master page if available, otherwise load fresh
        var countries = HttpContext.Current.Items["Countries"] as System.Collections.Generic.List<Sp_Jobs_CountriesResult>;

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
}
