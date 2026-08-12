using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Caching;

public class EasyAd
{
    public int AdId { get; set; }
    public string AdTitle { get; set; }
    public string AdType { get; set; }
    public string Placement { get; set; }
    public string AdCode { get; set; }
    public bool IsEnabled { get; set; }
    public string AdxAdCode { get; set; }
    public string AdsenseAdCode { get; set; }
    public string AdxPlacement { get; set; }
    public bool IsAdxEnabled { get; set; }
    public bool IsAdsenseEnabled { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public class EasyAdSettings
{
    public int SettingId { get; set; }
    public bool EnableAllAds { get; set; }
    public string ActiveAdNetwork { get; set; }
    public bool EnableAdX { get; set; }
    public string AdxHeaderCode { get; set; }
    public string AdxBodyCode { get; set; }
    public string AdxFooterCode { get; set; }
    public bool EnableAdSense { get; set; }
    public string AdsenseHeaderCode { get; set; }
    public string AdsenseBodyCode { get; set; }
    public bool ShowAdHeadings { get; set; }
    public bool EnableOnDesktop { get; set; }
    public bool EnableOnMobile { get; set; }
    public bool CollapseEmptyContainers { get; set; }
    public bool EnableLazyLoading { get; set; }
    public bool EnableAsyncLoading { get; set; }
    public string AdsTxtContent { get; set; }
    public string CustomCss { get; set; }
    public string CustomJavaScript { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    public string AdXHeadCode { get { return AdxHeaderCode; } set { AdxHeaderCode = value; } }
    public string AdXBodyCode { get { return AdxBodyCode; } set { AdxBodyCode = value; } }
    public string AdSenseHeadCode { get { return AdsenseHeaderCode; } set { AdsenseHeaderCode = value; } }
    public string AdSenseBodyCode { get { return AdsenseBodyCode; } set { AdsenseBodyCode = value; } }
    public string ActiveAdProvider { get { return ActiveAdNetwork; } set { ActiveAdNetwork = value; } }
    public bool IsAdsEnabled { get { return EnableAllAds; } set { EnableAllAds = value; } }
    public bool IsAdxEnabled { get { return EnableAdX; } set { EnableAdX = value; } }
    public bool IsAdsenseEnabled { get { return EnableAdSense; } set { EnableAdSense = value; } }
}

public static class EasyAdsRepository
{
    private const string SettingsCacheKey = "EasyAds.Settings";
    private const string AdsCachePrefix = "EasyAds.Placement.";
    private const string RenderedPlacementsKey = "EasyAds.RenderedPlacements";
    private const string RenderedGlobalPartsKey = "EasyAds.RenderedGlobalParts";
    private const int CacheMinutes = 5;

    private static readonly string[] AllowedTypeValues = { "AdSense", "AdX", "Custom" };

    private static readonly KeyValuePair<string, string>[] PlacementValues =
    {
        new KeyValuePair<string, string>("Header", "header"),
        new KeyValuePair<string, string>("Body top", "body_top"),
        new KeyValuePair<string, string>("Body bottom", "body_bottom"),
        new KeyValuePair<string, string>("Footer", "footer"),
        new KeyValuePair<string, string>("Home top", "home_top"),
        new KeyValuePair<string, string>("Home middle", "home_middle"),
        new KeyValuePair<string, string>("Home bottom", "home_bottom"),
        new KeyValuePair<string, string>("Category top", "category_top"),
        new KeyValuePair<string, string>("Category middle", "category_middle"),
        new KeyValuePair<string, string>("Category bottom", "category_bottom"),
        new KeyValuePair<string, string>("Country top", "country_top"),
        new KeyValuePair<string, string>("Country middle", "country_middle"),
        new KeyValuePair<string, string>("Country bottom", "country_bottom"),
        new KeyValuePair<string, string>("Job details top", "job_top"),
        new KeyValuePair<string, string>("Job details middle", "job_middle"),
        new KeyValuePair<string, string>("Job details bottom", "job_bottom"),
        new KeyValuePair<string, string>("Sidebar top", "sidebar_top"),
        new KeyValuePair<string, string>("Sidebar middle", "sidebar_middle"),
        new KeyValuePair<string, string>("Sidebar bottom", "sidebar_bottom"),
        new KeyValuePair<string, string>("Article top", "article_top"),
        new KeyValuePair<string, string>("Article middle", "article_middle"),
        new KeyValuePair<string, string>("Article bottom", "article_bottom")
    };

    private static readonly HashSet<string> AllowedTypes = new HashSet<string>(AllowedTypeValues, StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> AllowedPlacements = BuildAllowedPlacements();
    private static readonly Dictionary<string, string> PlacementAliases = BuildPlacementAliases();

    public static string[] AdTypes
    {
        get { return (string[])AllowedTypeValues.Clone(); }
    }

    public static KeyValuePair<string, string>[] Placements
    {
        get { return (KeyValuePair<string, string>[])PlacementValues.Clone(); }
    }

    public static bool IsAllowedType(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && AllowedTypes.Contains(value.Trim());
    }

    public static bool IsAllowedPlacement(string value)
    {
        string placement = NormalizePlacement(value);
        return !string.IsNullOrWhiteSpace(placement) && AllowedPlacements.Contains(placement);
    }

    public static string NormalizePlacement(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        string lower = value.Trim().ToLowerInvariant();
        string normalized = Regex.Replace(lower, @"[^a-z0-9]+", "_").Trim('_');
        normalized = Regex.Replace(normalized, @"_+", "_");

        if (string.IsNullOrWhiteSpace(normalized))
        {
            return string.Empty;
        }

        string alias;
        if (PlacementAliases.TryGetValue(normalized, out alias))
        {
            return alias;
        }

        if (!Regex.IsMatch(normalized, @"^[a-z]"))
        {
            normalized = "ad_" + normalized;
        }

        return normalized.Length > 100 ? normalized.Substring(0, 100).TrimEnd('_') : normalized;
    }

    public static List<EasyAd> GetActiveAdsByPlacement(string placement)
    {
        placement = NormalizePlacement(placement);
        if (!IsAllowedPlacement(placement))
        {
            return new List<EasyAd>();
        }

        EasyAdSettings settings = GetSettings();
        if (!ShouldShowAds(settings))
        {
            return new List<EasyAd>();
        }

        string cacheKey = AdsCachePrefix + "All." + placement;
        List<EasyAd> cached = HttpRuntime.Cache[cacheKey] as List<EasyAd>;
        if (cached != null)
        {
            return new List<EasyAd>(cached);
        }

        List<EasyAd> ads = LoadActiveAdsByPlacement(placement, settings);
        HttpRuntime.Cache.Insert(cacheKey, ads, null, DateTime.UtcNow.AddMinutes(CacheMinutes), Cache.NoSlidingExpiration);
        return new List<EasyAd>(ads);
    }

    public static async Task<List<EasyAd>> GetActiveAdsByPlacementAsync(string placement)
    {
        await Task.Yield();
        return GetActiveAdsByPlacement(placement);
    }

    public static string GetAdCodeByPlacement(string placement)
    {
        return RenderAds(GetActiveAdsByPlacement(placement), GetSettings());
    }

    public static async Task<string> GetAdCodeByPlacementAsync(string placement)
    {
        List<EasyAd> ads = await GetActiveAdsByPlacementAsync(placement);
        return RenderAds(ads, GetSettings());
    }

    public static string RenderActiveAdsByPlacement(string placement)
    {
        return GetAdCodeByPlacement(placement);
    }

    public static IHtmlString RenderActiveAdsHtml(string placement)
    {
        return new HtmlString(RenderActiveAdsByPlacement(placement));
    }

    public static string RenderShortcodes(string content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return content;
        }

        string rendered = Regex.Replace(content, @"\[easy_?ads?\s+placement\s*=\s*['""]?([a-zA-Z0-9_\- ]+)['""]?\s*\]", ShortcodeMatch, RegexOptions.IgnoreCase);
        rendered = Regex.Replace(rendered, @"\[easy_?ads?:([a-zA-Z0-9_\- ]+)\]", ShortcodeMatch, RegexOptions.IgnoreCase);
        rendered = Regex.Replace(rendered, @"\{\{easy_?ads?:([a-zA-Z0-9_\- ]+)\}\}", ShortcodeMatch, RegexOptions.IgnoreCase);
        return rendered;
    }

    public static EasyAdSettings GetSettings()
    {
        Cache cache = HttpRuntime.Cache;
        EasyAdSettings cached = cache[SettingsCacheKey] as EasyAdSettings;
        if (cached != null)
        {
            return cached;
        }

        EnsureSettingsTable();
        EnsureSettingsColumns();
        EasyAdSettings settings = LoadSettings();
        cache.Insert(SettingsCacheKey, settings, null, DateTime.UtcNow.AddMinutes(CacheMinutes), Cache.NoSlidingExpiration);
        return settings;
    }

    public static Task<EasyAdSettings> GetSettingsAsync()
    {
        return Task.FromResult(GetSettings());
    }

    public static void SaveSettings(EasyAdSettings settings)
    {
        if (settings == null)
        {
            throw new ArgumentNullException("settings");
        }

        EnsureSettingsTable();
        EnsureSettingsColumns();
        EasyAdSettings existing = LoadSettings();
        settings.ActiveAdNetwork = NormalizeNetwork(settings.ActiveAdNetwork);

        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        using (SqlCommand cmd = new SqlCommand(existing.SettingId > 0 ? @"UPDATE dbo.EasyAdSettings
SET EnableAllAds = @EnableAllAds,
    ActiveAdNetwork = @ActiveAdNetwork,
    EnableAdX = @EnableAdX,
    AdXHeadCode = @AdXHeadCode,
    AdXBodyCode = @AdXBodyCode,
    AdxFooterCode = @AdxFooterCode,
    EnableAdSense = @EnableAdSense,
    AdSenseHeadCode = @AdSenseHeadCode,
    AdSenseBodyCode = @AdSenseBodyCode,
    ShowAdHeadings = @ShowAdHeadings,
    EnableOnDesktop = @EnableOnDesktop,
    EnableOnMobile = @EnableOnMobile,
    CollapseEmptyContainers = @CollapseEmptyContainers,
    EnableLazyLoading = @EnableLazyLoading,
    EnableAsyncLoading = @EnableAsyncLoading,
    AdsTxtContent = @AdsTxtContent,
    CustomCss = @CustomCss,
    CustomJavaScript = @CustomJavaScript,
    UpdatedOn = GETDATE()
WHERE SettingId = @SettingId" : @"INSERT INTO dbo.EasyAdSettings
(EnableAllAds, ActiveAdNetwork, EnableAdX, AdXHeadCode, AdXBodyCode, AdxFooterCode, EnableAdSense, AdSenseHeadCode, AdSenseBodyCode, ShowAdHeadings, EnableOnDesktop, EnableOnMobile, CollapseEmptyContainers, EnableLazyLoading, EnableAsyncLoading, AdsTxtContent, CustomCss, CustomJavaScript)
VALUES
(@EnableAllAds, @ActiveAdNetwork, @EnableAdX, @AdXHeadCode, @AdXBodyCode, @AdxFooterCode, @EnableAdSense, @AdSenseHeadCode, @AdSenseBodyCode, @ShowAdHeadings, @EnableOnDesktop, @EnableOnMobile, @CollapseEmptyContainers, @EnableLazyLoading, @EnableAsyncLoading, @AdsTxtContent, @CustomCss, @CustomJavaScript)", con))
        {
            AddSettingsParameters(cmd, settings);
            if (existing.SettingId > 0)
            {
                cmd.Parameters.Add("@SettingId", SqlDbType.Int).Value = existing.SettingId;
            }

            con.Open();
            cmd.ExecuteNonQuery();
        }

        ClearCache();
    }

    public static string GetHeadScripts()
    {
        if (!MarkGlobalPartRendered("head"))
        {
            return string.Empty;
        }

        EasyAdSettings settings = GetSettings();
        if (!ShouldShowAds(settings))
        {
            return string.Empty;
        }

        List<string> parts = new List<string>();
        string network = NormalizeNetwork(settings.ActiveAdNetwork);
        if (network == "AdX" && settings.EnableAdX)
        {
            string headerCode = CleanGlobalCode(settings.AdxHeaderCode);
            AddIfNotEmpty(parts, EnsureSharedNetworkScript(headerCode, network));
            AddIfNotEmpty(parts, headerCode);
        }
        else if (network == "AdSense" && settings.EnableAdSense)
        {
            string headerCode = CleanGlobalCode(settings.AdsenseHeaderCode);
            AddIfNotEmpty(parts, EnsureSharedNetworkScript(headerCode, network));
            AddIfNotEmpty(parts, headerCode);
        }

        AddIfNotEmpty(parts, RenderAds(GetActiveAdsByPlacement("header"), settings));
        return string.Join(Environment.NewLine, parts.ToArray());
    }

    public static string GetBodyScripts()
    {
        if (!MarkGlobalPartRendered("body"))
        {
            return string.Empty;
        }

        EasyAdSettings settings = GetSettings();
        if (!ShouldShowAds(settings))
        {
            return string.Empty;
        }

        List<string> parts = new List<string>();
        if (NormalizeNetwork(settings.ActiveAdNetwork) == "AdX" && settings.EnableAdX)
        {
            AddIfNotEmpty(parts, CleanGlobalCode(settings.AdxBodyCode));
        }
        else if (NormalizeNetwork(settings.ActiveAdNetwork) == "AdSense" && settings.EnableAdSense)
        {
            AddIfNotEmpty(parts, CleanGlobalCode(settings.AdsenseBodyCode));
        }

        AddIfNotEmpty(parts, RenderAds(GetActiveAdsByPlacement("body_top"), settings));
        return string.Join(Environment.NewLine, parts.ToArray());
    }

    public static string GetFooterScripts()
    {
        if (!MarkGlobalPartRendered("footer"))
        {
            return string.Empty;
        }

        EasyAdSettings settings = GetSettings();
        if (!ShouldShowAds(settings))
        {
            return string.Empty;
        }

        List<string> parts = new List<string>();
        if (NormalizeNetwork(settings.ActiveAdNetwork) == "AdX" && settings.EnableAdX)
        {
            AddIfNotEmpty(parts, CleanGlobalCode(settings.AdxFooterCode));
        }

        AddIfNotEmpty(parts, RenderAds(GetActiveAdsByPlacement("body_bottom"), settings));
        AddIfNotEmpty(parts, RenderAds(GetActiveAdsByPlacement("footer"), settings));
        return string.Join(Environment.NewLine, parts.ToArray());
    }

    public static IHtmlString RenderHeadScripts()
    {
        return new HtmlString(GetHeadScripts());
    }

    public static IHtmlString RenderBodyScripts()
    {
        return new HtmlString(GetBodyScripts());
    }

    public static IHtmlString RenderFooterScripts()
    {
        return new HtmlString(GetFooterScripts());
    }

    public static bool DeleteAd(int adId)
    {
        if (adId <= 0)
        {
            return false;
        }

        EnsureAdsTable();
        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.EasyAds WHERE AdId = @AdId", con))
        {
            cmd.Parameters.Add("@AdId", SqlDbType.Int).Value = adId;
            con.Open();
            bool deleted = cmd.ExecuteNonQuery() > 0;
            if (deleted)
            {
                ClearCache();
            }

            return deleted;
        }
    }

    public static void ClearCache()
    {
        HttpRuntime.Cache.Remove(SettingsCacheKey);
        foreach (string placement in AllowedPlacements)
        {
            HttpRuntime.Cache.Remove(AdsCachePrefix + "All." + placement);
            HttpRuntime.Cache.Remove(AdsCachePrefix + "AdSense." + placement);
            HttpRuntime.Cache.Remove(AdsCachePrefix + "AdX." + placement);
        }
    }

    public static string NormalizeNetwork(string value)
    {
        return string.Equals(value, "AdX", StringComparison.OrdinalIgnoreCase) ? "AdX" : "AdSense";
    }

    private static List<EasyAd> LoadActiveAdsByPlacement(string placement, EasyAdSettings settings)
    {
        EnsureAdsTable();
        EnsureAdsColumns();

        List<EasyAd> ads = new List<EasyAd>();

        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        using (SqlCommand cmd = new SqlCommand(@"SELECT AdId, AdTitle, AdType, Placement, AdCode, IsEnabled, AdxAdCode, AdsenseAdCode, Placement_Adx AS AdxPlacement, IsAdxEnabled, IsAdsenseEnabled, DisplayOrder, CreatedOn, UpdatedOn
FROM dbo.EasyAds
WHERE IsEnabled = 1
AND (
    (IsAdsenseEnabled = 1 AND COALESCE(NULLIF(LTRIM(RTRIM(AdsenseAdCode)), ''), CASE WHEN AdType IN ('AdSense', 'Custom') THEN NULLIF(LTRIM(RTRIM(AdCode)), '') END) IS NOT NULL)
    OR
    (IsAdxEnabled = 1 AND COALESCE(NULLIF(LTRIM(RTRIM(AdxAdCode)), ''), CASE WHEN AdType = 'AdX' THEN NULLIF(LTRIM(RTRIM(AdCode)), '') END) IS NOT NULL)
)
ORDER BY DisplayOrder ASC, AdId ASC", con))
        {
            con.Open();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    EasyAd ad = Map(reader);
                    if (MatchesPlacement(ad, placement))
                    {
                        ads.Add(ad);
                    }
                }
            }
        }

        return ads;
    }

    private static string RenderAds(IEnumerable<EasyAd> ads, EasyAdSettings settings)
    {
        if (!ShouldShowAds(settings))
        {
            return string.Empty;
        }

        StringBuilder html = new StringBuilder();
        foreach (EasyAd ad in ads)
        {
            string code = GetCodeForConfiguredPlacement(ad, settings);
            if (string.IsNullOrWhiteSpace(code))
            {
                continue;
            }

            code = CleanPlacementCode(code);
            if (string.IsNullOrWhiteSpace(code) || ContainsCorruptedServerErrorPage(code))
            {
                continue;
            }

            if (!MarkAdRendered(ad, settings))
            {
                continue;
            }

            if (settings.ShowAdHeadings && !string.IsNullOrWhiteSpace(ad.AdTitle))
            {
                html.Append("<div class=\"ad-heading\">");
                html.Append(HttpUtility.HtmlEncode(ad.AdTitle));
                html.AppendLine("</div>");
            }

            html.AppendLine(code);
        }

        return html.ToString();
    }

    private static string GetCodeForConfiguredPlacement(EasyAd ad, EasyAdSettings settings)
    {
        string adType = NormalizeAdType(ad.AdType);
        if (adType == "AdX")
        {
            if (settings.EnableAdX && ad.IsAdxEnabled)
            {
                return FirstNonEmpty(ad.AdxAdCode, ad.AdCode);
            }

            return string.Empty;
        }

        if (adType == "AdSense")
        {
            if (settings.EnableAdSense && ad.IsAdsenseEnabled)
            {
                return FirstNonEmpty(ad.AdsenseAdCode, ad.AdCode);
            }

            return string.Empty;
        }

        if (settings.EnableAdSense && ad.IsAdsenseEnabled && HasValue(ad.AdsenseAdCode))
        {
            return ad.AdsenseAdCode;
        }

        if (settings.EnableAdX && ad.IsAdxEnabled && HasValue(ad.AdxAdCode))
        {
            return ad.AdxAdCode;
        }

        return ad.AdCode ?? string.Empty;
    }

    private static bool MatchesPlacement(EasyAd ad, string placement)
    {
        if (ad == null)
        {
            return false;
        }

        string normalizedPlacement = NormalizePlacement(placement);
        if (string.Equals(NormalizePlacement(ad.Placement), normalizedPlacement, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(ad.AdxPlacement))
        {
            return false;
        }

        string[] adxPlacements = Regex.Split(ad.AdxPlacement, @"[,;\r\n|]+");
        foreach (string adxPlacement in adxPlacements)
        {
            if (string.Equals(NormalizePlacement(adxPlacement), normalizedPlacement, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ShouldShowAds(EasyAdSettings settings)
    {
        if (settings == null || !settings.EnableAllAds)
        {
            return false;
        }

        if (!settings.EnableOnDesktop && !IsMobileRequest())
        {
            return false;
        }

        if (!settings.EnableOnMobile && IsMobileRequest())
        {
            return false;
        }

        return settings.EnableAdX || settings.EnableAdSense;
    }

    private static bool IsMobileRequest()
    {
        HttpContext context = HttpContext.Current;
        if (context == null || context.Request == null || context.Request.Browser == null)
        {
            return false;
        }

        return context.Request.Browser.IsMobileDevice;
    }

    private static EasyAdSettings LoadSettings()
    {
        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 SettingId, EnableAllAds, ActiveAdNetwork, EnableAdX, AdXHeadCode, AdXBodyCode, AdxFooterCode, EnableAdSense, AdSenseHeadCode, AdSenseBodyCode, ShowAdHeadings, EnableOnDesktop, EnableOnMobile, CollapseEmptyContainers, EnableLazyLoading, EnableAsyncLoading, AdsTxtContent, CustomCss, CustomJavaScript, CreatedOn, UpdatedOn
FROM dbo.EasyAdSettings
ORDER BY SettingId ASC", con))
        {
            con.Open();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new EasyAdSettings
                    {
                        SettingId = ToInt(reader["SettingId"]),
                        EnableAllAds = ToBool(reader["EnableAllAds"]),
                        ActiveAdNetwork = NormalizeNetwork(ToStringValue(reader["ActiveAdNetwork"])),
                        EnableAdX = ToBool(reader["EnableAdX"]),
                        AdxHeaderCode = ToStringValue(reader["AdXHeadCode"]),
                        AdxBodyCode = ToStringValue(reader["AdXBodyCode"]),
                        AdxFooterCode = ToStringValue(reader["AdxFooterCode"]),
                        EnableAdSense = ToBool(reader["EnableAdSense"]),
                        AdsenseHeaderCode = ToStringValue(reader["AdSenseHeadCode"]),
                        AdsenseBodyCode = ToStringValue(reader["AdSenseBodyCode"]),
                        ShowAdHeadings = ToBool(reader["ShowAdHeadings"]),
                        EnableOnDesktop = ToBool(reader["EnableOnDesktop"]),
                        EnableOnMobile = ToBool(reader["EnableOnMobile"]),
                        CollapseEmptyContainers = ToBool(reader["CollapseEmptyContainers"]),
                        EnableLazyLoading = ToBool(reader["EnableLazyLoading"]),
                        EnableAsyncLoading = ToBool(reader["EnableAsyncLoading"]),
                        AdsTxtContent = ToStringValue(reader["AdsTxtContent"]),
                        CustomCss = ToStringValue(reader["CustomCss"]),
                        CustomJavaScript = ToStringValue(reader["CustomJavaScript"]),
                        CreatedOn = ToDateTime(reader["CreatedOn"]),
                        UpdatedOn = reader["UpdatedOn"] == DBNull.Value ? (DateTime?)null : ToDateTime(reader["UpdatedOn"])
                    };
                }
            }
        }

        return DefaultSettings();
    }

    private static EasyAdSettings DefaultSettings()
    {
        return new EasyAdSettings
        {
            EnableAllAds = true,
            ActiveAdNetwork = "AdSense",
            EnableAdX = true,
            EnableAdSense = true,
            EnableOnDesktop = true,
            EnableOnMobile = true,
            CollapseEmptyContainers = true,
            EnableAsyncLoading = true
        };
    }

    private static void EnsureSettingsTable()
    {
        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        using (SqlCommand cmd = new SqlCommand(@"IF OBJECT_ID('dbo.EasyAdSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EasyAdSettings
    (
        SettingId INT IDENTITY(1,1) PRIMARY KEY,
        EnableAllAds BIT NOT NULL DEFAULT(1),
        EnableAdX BIT NOT NULL DEFAULT(1),
        ActiveAdNetwork NVARCHAR(20) NOT NULL DEFAULT('AdSense'),
        AdXHeadCode NVARCHAR(MAX) NULL,
        AdXBodyCode NVARCHAR(MAX) NULL,
        AdxFooterCode NVARCHAR(MAX) NULL,
        EnableAdSense BIT NOT NULL DEFAULT(1),
        AdSenseHeadCode NVARCHAR(MAX) NULL,
        AdSenseBodyCode NVARCHAR(MAX) NULL,
        ShowAdHeadings BIT NOT NULL DEFAULT(0),
        EnableOnDesktop BIT NOT NULL DEFAULT(1),
        EnableOnMobile BIT NOT NULL DEFAULT(1),
        CollapseEmptyContainers BIT NOT NULL DEFAULT(1),
        EnableLazyLoading BIT NOT NULL DEFAULT(0),
        EnableAsyncLoading BIT NOT NULL DEFAULT(1),
        AdsTxtContent NVARCHAR(MAX) NULL,
        CustomCss NVARCHAR(MAX) NULL,
        CustomJavaScript NVARCHAR(MAX) NULL,
        CreatedOn DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedOn DATETIME NULL
    )
END", con))
        {
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    private static void EnsureSettingsColumns()
    {
        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        {
            con.Open();
            EnsureColumn(con, "dbo.EasyAdSettings", "EnableAllAds", "ALTER TABLE dbo.EasyAdSettings ADD EnableAllAds BIT NOT NULL CONSTRAINT DF_EasyAdSettings_EnableAllAds DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAdSettings", "EnableAdX", "ALTER TABLE dbo.EasyAdSettings ADD EnableAdX BIT NOT NULL CONSTRAINT DF_EasyAdSettings_EnableAdX DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAdSettings", "ActiveAdNetwork", "ALTER TABLE dbo.EasyAdSettings ADD ActiveAdNetwork NVARCHAR(20) NOT NULL CONSTRAINT DF_EasyAdSettings_ActiveAdNetwork DEFAULT('AdSense')");
            EnsureColumn(con, "dbo.EasyAdSettings", "AdXHeadCode", "ALTER TABLE dbo.EasyAdSettings ADD AdXHeadCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAdSettings", "AdXBodyCode", "ALTER TABLE dbo.EasyAdSettings ADD AdXBodyCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAdSettings", "AdxFooterCode", "ALTER TABLE dbo.EasyAdSettings ADD AdxFooterCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAdSettings", "EnableAdSense", "ALTER TABLE dbo.EasyAdSettings ADD EnableAdSense BIT NOT NULL CONSTRAINT DF_EasyAdSettings_EnableAdSense DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAdSettings", "AdSenseHeadCode", "ALTER TABLE dbo.EasyAdSettings ADD AdSenseHeadCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAdSettings", "AdSenseBodyCode", "ALTER TABLE dbo.EasyAdSettings ADD AdSenseBodyCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAdSettings", "ShowAdHeadings", "ALTER TABLE dbo.EasyAdSettings ADD ShowAdHeadings BIT NOT NULL CONSTRAINT DF_EasyAdSettings_ShowAdHeadings DEFAULT(0)");
            EnsureColumn(con, "dbo.EasyAdSettings", "EnableOnDesktop", "ALTER TABLE dbo.EasyAdSettings ADD EnableOnDesktop BIT NOT NULL CONSTRAINT DF_EasyAdSettings_EnableOnDesktop DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAdSettings", "EnableOnMobile", "ALTER TABLE dbo.EasyAdSettings ADD EnableOnMobile BIT NOT NULL CONSTRAINT DF_EasyAdSettings_EnableOnMobile DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAdSettings", "CollapseEmptyContainers", "ALTER TABLE dbo.EasyAdSettings ADD CollapseEmptyContainers BIT NOT NULL CONSTRAINT DF_EasyAdSettings_CollapseEmptyContainers DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAdSettings", "EnableLazyLoading", "ALTER TABLE dbo.EasyAdSettings ADD EnableLazyLoading BIT NOT NULL CONSTRAINT DF_EasyAdSettings_EnableLazyLoading DEFAULT(0)");
            EnsureColumn(con, "dbo.EasyAdSettings", "EnableAsyncLoading", "ALTER TABLE dbo.EasyAdSettings ADD EnableAsyncLoading BIT NOT NULL CONSTRAINT DF_EasyAdSettings_EnableAsyncLoading DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAdSettings", "AdsTxtContent", "ALTER TABLE dbo.EasyAdSettings ADD AdsTxtContent NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAdSettings", "CustomCss", "ALTER TABLE dbo.EasyAdSettings ADD CustomCss NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAdSettings", "CustomJavaScript", "ALTER TABLE dbo.EasyAdSettings ADD CustomJavaScript NVARCHAR(MAX) NULL");
        }
    }

    private static void EnsureAdsTable()
    {
        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        using (SqlCommand cmd = new SqlCommand(@"IF OBJECT_ID('dbo.EasyAds', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EasyAds
    (
        AdId INT IDENTITY(1,1) PRIMARY KEY,
        AdTitle NVARCHAR(200) NOT NULL,
        AdType NVARCHAR(20) NOT NULL DEFAULT('AdSense'),
        Placement NVARCHAR(100) NOT NULL,
        AdCode NVARCHAR(MAX) NULL,
        IsEnabled BIT NOT NULL DEFAULT(1),
        AdxAdCode NVARCHAR(MAX) NULL,
        AdsenseAdCode NVARCHAR(MAX) NULL,
        Placement_Adx NVARCHAR(MAX) NULL,
        IsAdxEnabled BIT NOT NULL DEFAULT(1),
        IsAdsenseEnabled BIT NOT NULL DEFAULT(1),
        DisplayOrder INT NOT NULL DEFAULT(0),
        CreatedOn DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedOn DATETIME NULL
    )
END", con))
        {
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public static void EnsureAdsColumns()
    {
        EnsureAdsTable();
        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        {
            con.Open();
            EnsureColumn(con, "dbo.EasyAds", "AdTitle", "ALTER TABLE dbo.EasyAds ADD AdTitle NVARCHAR(200) NOT NULL CONSTRAINT DF_EasyAds_AdTitle DEFAULT('Advertisement')");
            EnsureColumn(con, "dbo.EasyAds", "AdType", "ALTER TABLE dbo.EasyAds ADD AdType NVARCHAR(20) NOT NULL CONSTRAINT DF_EasyAds_AdType DEFAULT('AdSense')");
            EnsureColumn(con, "dbo.EasyAds", "Placement", "ALTER TABLE dbo.EasyAds ADD Placement NVARCHAR(100) NOT NULL CONSTRAINT DF_EasyAds_Placement DEFAULT('home_top')");
            EnsureColumn(con, "dbo.EasyAds", "AdCode", "ALTER TABLE dbo.EasyAds ADD AdCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAds", "IsEnabled", "ALTER TABLE dbo.EasyAds ADD IsEnabled BIT NOT NULL CONSTRAINT DF_EasyAds_IsEnabled DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAds", "AdxAdCode", "ALTER TABLE dbo.EasyAds ADD AdxAdCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAds", "AdsenseAdCode", "ALTER TABLE dbo.EasyAds ADD AdsenseAdCode NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAds", "Placement_Adx", "ALTER TABLE dbo.EasyAds ADD Placement_Adx NVARCHAR(MAX) NULL");
            EnsureColumn(con, "dbo.EasyAds", "IsAdxEnabled", "ALTER TABLE dbo.EasyAds ADD IsAdxEnabled BIT NOT NULL CONSTRAINT DF_EasyAds_IsAdxEnabled DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAds", "IsAdsenseEnabled", "ALTER TABLE dbo.EasyAds ADD IsAdsenseEnabled BIT NOT NULL CONSTRAINT DF_EasyAds_IsAdsenseEnabled DEFAULT(1)");
            EnsureColumn(con, "dbo.EasyAds", "DisplayOrder", "ALTER TABLE dbo.EasyAds ADD DisplayOrder INT NOT NULL CONSTRAINT DF_EasyAds_DisplayOrder DEFAULT(0)");
            EnsureColumn(con, "dbo.EasyAds", "CreatedOn", "ALTER TABLE dbo.EasyAds ADD CreatedOn DATETIME NOT NULL CONSTRAINT DF_EasyAds_CreatedOn DEFAULT(GETDATE())");
            EnsureColumn(con, "dbo.EasyAds", "UpdatedOn", "ALTER TABLE dbo.EasyAds ADD UpdatedOn DATETIME NULL");

            using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.EasyAds
SET Placement = LOWER(REPLACE(LTRIM(RTRIM(Placement)), '-', '_')),
    Placement_Adx = CASE WHEN Placement_Adx IS NULL THEN NULL ELSE LOWER(REPLACE(LTRIM(RTRIM(Placement_Adx)), '-', '_')) END,
    AdxAdCode = CASE WHEN NULLIF(LTRIM(RTRIM(AdxAdCode)), '') IS NULL AND AdType = 'AdX' THEN AdCode ELSE AdxAdCode END,
    AdsenseAdCode = CASE WHEN NULLIF(LTRIM(RTRIM(AdsenseAdCode)), '') IS NULL AND AdType IN ('AdSense', 'Custom') THEN AdCode ELSE AdsenseAdCode END,
    IsAdxEnabled = CASE WHEN COALESCE(NULLIF(LTRIM(RTRIM(AdxAdCode)), ''), CASE WHEN AdType = 'AdX' THEN NULLIF(LTRIM(RTRIM(AdCode)), '') END) IS NOT NULL THEN IsEnabled ELSE IsAdxEnabled END,
    IsAdsenseEnabled = CASE WHEN COALESCE(NULLIF(LTRIM(RTRIM(AdsenseAdCode)), ''), CASE WHEN AdType IN ('AdSense', 'Custom') THEN NULLIF(LTRIM(RTRIM(AdCode)), '') END) IS NOT NULL THEN IsEnabled ELSE IsAdsenseEnabled END", con))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }

    private static void EnsureColumn(SqlConnection con, string tableName, string columnName, string alterSql)
    {
        using (SqlCommand check = new SqlCommand("SELECT COL_LENGTH(@TableName, @ColumnName)", con))
        {
            check.Parameters.Add("@TableName", SqlDbType.NVarChar, 256).Value = tableName;
            check.Parameters.Add("@ColumnName", SqlDbType.NVarChar, 128).Value = columnName;
            object length = check.ExecuteScalar();
            if (length != null && length != DBNull.Value)
            {
                return;
            }
        }

        using (SqlCommand alter = new SqlCommand(alterSql, con))
        {
            alter.ExecuteNonQuery();
        }
    }

    private static EasyAd Map(IDataRecord record)
    {
        return new EasyAd
        {
            AdId = ToInt(record["AdId"]),
            AdTitle = ToStringValue(record["AdTitle"]),
            AdType = ToStringValue(record["AdType"]),
            Placement = ToStringValue(record["Placement"]),
            AdCode = ToStringValue(record["AdCode"]),
            IsEnabled = ToBool(record["IsEnabled"]),
            AdxAdCode = ToStringValue(record["AdxAdCode"]),
            AdsenseAdCode = ToStringValue(record["AdsenseAdCode"]),
            AdxPlacement = ToStringValue(record["AdxPlacement"]),
            IsAdxEnabled = ToBool(record["IsAdxEnabled"]),
            IsAdsenseEnabled = ToBool(record["IsAdsenseEnabled"]),
            DisplayOrder = ToInt(record["DisplayOrder"]),
            CreatedOn = ToDateTime(record["CreatedOn"]),
            UpdatedOn = record["UpdatedOn"] == DBNull.Value ? (DateTime?)null : ToDateTime(record["UpdatedOn"])
        };
    }

    private static void AddSettingsParameters(SqlCommand cmd, EasyAdSettings settings)
    {
        cmd.Parameters.Add("@EnableAllAds", SqlDbType.Bit).Value = settings.EnableAllAds;
        cmd.Parameters.Add("@ActiveAdNetwork", SqlDbType.NVarChar, 20).Value = settings.ActiveAdNetwork;
        cmd.Parameters.Add("@EnableAdX", SqlDbType.Bit).Value = settings.EnableAdX;
        cmd.Parameters.Add("@AdXHeadCode", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.AdxHeaderCode);
        cmd.Parameters.Add("@AdXBodyCode", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.AdxBodyCode);
        cmd.Parameters.Add("@AdxFooterCode", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.AdxFooterCode);
        cmd.Parameters.Add("@EnableAdSense", SqlDbType.Bit).Value = settings.EnableAdSense;
        cmd.Parameters.Add("@AdSenseHeadCode", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.AdsenseHeaderCode);
        cmd.Parameters.Add("@AdSenseBodyCode", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.AdsenseBodyCode);
        cmd.Parameters.Add("@ShowAdHeadings", SqlDbType.Bit).Value = settings.ShowAdHeadings;
        cmd.Parameters.Add("@EnableOnDesktop", SqlDbType.Bit).Value = settings.EnableOnDesktop;
        cmd.Parameters.Add("@EnableOnMobile", SqlDbType.Bit).Value = settings.EnableOnMobile;
        cmd.Parameters.Add("@CollapseEmptyContainers", SqlDbType.Bit).Value = settings.CollapseEmptyContainers;
        cmd.Parameters.Add("@EnableLazyLoading", SqlDbType.Bit).Value = settings.EnableLazyLoading;
        cmd.Parameters.Add("@EnableAsyncLoading", SqlDbType.Bit).Value = settings.EnableAsyncLoading;
        cmd.Parameters.Add("@AdsTxtContent", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.AdsTxtContent);
        cmd.Parameters.Add("@CustomCss", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.CustomCss);
        cmd.Parameters.Add("@CustomJavaScript", SqlDbType.NVarChar, -1).Value = EmptyToDbNull(settings.CustomJavaScript);
    }

    private static MatchEvaluator ShortcodeMatch
    {
        get
        {
            return delegate(Match match)
            {
                return match.Groups.Count > 1 ? RenderActiveAdsByPlacement(match.Groups[1].Value) : string.Empty;
            };
        }
    }

    private static HashSet<string> BuildAllowedPlacements()
    {
        HashSet<string> placements = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (KeyValuePair<string, string> placement in PlacementValues)
        {
            placements.Add(placement.Value);
        }

        return placements;
    }

    private static Dictionary<string, string> BuildPlacementAliases()
    {
        Dictionary<string, string> aliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        aliases["head"] = "header";
        aliases["page_head"] = "header";
        aliases["body"] = "body_top";
        aliases["top"] = "home_top";
        aliases["bottom"] = "home_bottom";
        aliases["home"] = "home_top";
        aliases["homepage"] = "home_top";
        aliases["home_page"] = "home_top";
        aliases["categories_top"] = "category_top";
        aliases["categories_middle"] = "category_middle";
        aliases["categories_bottom"] = "category_bottom";
        aliases["country"] = "country_top";
        aliases["country_page"] = "country_top";
        aliases["job"] = "job_top";
        aliases["job_details"] = "job_top";
        aliases["job_details_top"] = "job_top";
        aliases["job_details_middle"] = "job_middle";
        aliases["job_details_bottom"] = "job_bottom";
        aliases["right_menu"] = "sidebar_top";
        aliases["right_menu_top"] = "sidebar_top";
        aliases["right_menu_bottom"] = "sidebar_bottom";
        aliases["side_bar"] = "sidebar_top";
        aliases["sidebar"] = "sidebar_top";
        return aliases;
    }

    private static void AddIfNotEmpty(List<string> values, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values.Add(value);
        }
    }

    private static string CleanGlobalCode(string code)
    {
        return StripDocumentShellTags(code);
    }

    private static string CleanPlacementCode(string code)
    {
        return StripDocumentShellTags(code);
    }

    private static string StripDocumentShellTags(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return string.Empty;
        }

        string cleaned = Regex.Replace(code, @"<!doctype[^>]*>", string.Empty, RegexOptions.IgnoreCase);
        cleaned = Regex.Replace(cleaned, @"</?(?:html|head|body)\b[^>]*>", string.Empty, RegexOptions.IgnoreCase);
        return cleaned.Trim();
    }

    private static bool ContainsCorruptedServerErrorPage(string code)
    {
        return Regex.IsMatch(code, @"Server Error in\s+'/'\s+Application|Exception Details:|Stack Trace:", RegexOptions.IgnoreCase);
    }

    private static string EnsureSharedNetworkScript(string headerCode, string network)
    {
        if (HasSharedNetworkScript(headerCode, network))
        {
            return string.Empty;
        }

        if (network == "AdX")
        {
            return "<script async src=\"https://securepubads.g.doubleclick.net/tag/js/gpt.js\"></script>";
        }

        return "<script async src=\"https://pagead2.googlesyndication.com/pagead/js/adsbygoogle.js\"></script>";
    }

    private static bool HasSharedNetworkScript(string code, string network)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        string pattern = network == "AdX"
            ? @"securepubads\.g\.doubleclick\.net/tag/js/gpt\.js"
            : @"pagead2\.googlesyndication\.com/pagead/js/adsbygoogle\.js";
        return Regex.IsMatch(code, pattern, RegexOptions.IgnoreCase);
    }

    private static string FirstNonEmpty(string primary, string fallback)
    {
        return string.IsNullOrWhiteSpace(primary) ? (fallback ?? string.Empty) : primary;
    }

    private static bool HasValue(string value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    private static string NormalizeAdType(string adType)
    {
        if (string.Equals(adType, "AdX", StringComparison.OrdinalIgnoreCase))
        {
            return "AdX";
        }

        if (string.Equals(adType, "AdSense", StringComparison.OrdinalIgnoreCase))
        {
            return "AdSense";
        }

        return "Custom";
    }

    private static bool MarkGlobalPartRendered(string part)
    {
        HttpContext context = HttpContext.Current;
        if (context == null)
        {
            return true;
        }

        HashSet<string> rendered = context.Items[RenderedGlobalPartsKey] as HashSet<string>;
        if (rendered == null)
        {
            rendered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            context.Items[RenderedGlobalPartsKey] = rendered;
        }

        return rendered.Add(part);
    }

    private static bool MarkAdRendered(EasyAd ad, EasyAdSettings settings)
    {
        HttpContext context = HttpContext.Current;
        if (context == null)
        {
            return true;
        }

        HashSet<string> rendered = context.Items[RenderedPlacementsKey] as HashSet<string>;
        if (rendered == null)
        {
            rendered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            context.Items[RenderedPlacementsKey] = rendered;
        }

        string key = NormalizeNetwork(settings.ActiveAdNetwork) + ":" + NormalizePlacement(ad.Placement) + ":" + ad.AdId.ToString();
        return rendered.Add(key);
    }

    private static object EmptyToDbNull(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value;
    }

    private static string ToStringValue(object value)
    {
        return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
    }

    private static bool ToBool(object value)
    {
        return value != null && value != DBNull.Value && Convert.ToBoolean(value);
    }

    private static int ToInt(object value)
    {
        return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
    }

    private static DateTime ToDateTime(object value)
    {
        return value == null || value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
    }

    private static string GetConnectionString()
    {
        ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["GV_CS"];
        if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            settings = ConfigurationManager.ConnectionStrings["RJ_CS"];
        }

        if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            throw new ConfigurationErrorsException("Connection string 'GV_CS' or fallback 'RJ_CS' is missing or empty.");
        }

        return settings.ConnectionString;
    }
}
