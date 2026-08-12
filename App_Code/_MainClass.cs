using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Caching;

/// <summary>
/// Summary description for _MainClass
/// </summary>
public class _MainClass
{
    private readonly string conn = ConfigurationManager.ConnectionStrings["RJ_CS"].ConnectionString;

    public void AddSubrciber(string name, string email, string cellnumber, string message, string Target, string city, string Address, string Experience, string Education)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Email and name are required");
        }

        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            SubscribeR em = new SubscribeR();
            em.Name = System.Web.HttpUtility.HtmlEncode(name);
            em.Email = System.Web.HttpUtility.HtmlEncode(email);
            em.Cellno = System.Web.HttpUtility.HtmlEncode(cellnumber);
            em.Mesages = System.Web.HttpUtility.HtmlEncode(message);
            em.TargetedJobs = System.Web.HttpUtility.HtmlEncode(Target);
            em.City = System.Web.HttpUtility.HtmlEncode(city);
            em.Address = System.Web.HttpUtility.HtmlEncode(Address);
            em.Education = System.Web.HttpUtility.HtmlEncode(Education);
            em.Experience = System.Web.HttpUtility.HtmlEncode(Experience);
            db.GetTable<SubscribeR>().InsertOnSubmit(em);
            db.SubmitChanges();
        }
    }

    public int subscriber(string email)
    {
        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            return db.SubscribeRs.Any(item => item.Email == email) ? 1 : 0;
        }
    }

    public void detsubscriber(string email)
    {
        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            var result = from item in db.SubscribeRs where item.Email == email select item;
            if (result.Any())
            {
                db.SubscribeRs.DeleteAllOnSubmit(result);
                db.SubmitChanges();
            }
        }
    }


    public List<SP_TOP_POSTSResult> TOP_POSTS()
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_TOP_POSTS().ToList();
            }
        });
    }

    public List<Sp_JobsCategoriesResult> JobCategories()
    {
        // Check cache first (only if HttpContext is available)
        if (HttpContext.Current != null)
        {
            var cacheKey = "JobCategories";
            var cachedData = HttpContext.Current.Cache[cacheKey] as List<Sp_JobsCategoriesResult>;
            
            if (cachedData != null)
            {
                return cachedData;
            }
        }

        // Load from database and cache for 1 hour (if HttpContext is available)
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                var data = db.Sp_JobsCategories().ToList();
                if (HttpContext.Current != null)
                {
                    HttpContext.Current.Cache.Insert("JobCategories", data, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration);
                }
                return data;
            }
        });
    }

    public List<Sp_JobsCategoriesResult> ActiveJobCategories()
    {
        if (HttpContext.Current != null)
        {
            var cacheKey = "ActiveJobCategories";
            var cachedData = HttpContext.Current.Cache[cacheKey] as List<Sp_JobsCategoriesResult>;

            if (cachedData != null)
            {
                return cachedData;
            }
        }

        var activeCategories = new List<Sp_JobsCategoriesResult>();
        foreach (var category in JobCategories())
        {
            string slug = ExtractCategorySlug(category.SlugUrl);
            if (String.IsNullOrWhiteSpace(slug))
            {
                continue;
            }

            var count = CATEGORYJOBSCOUNT(slug).FirstOrDefault();
            if (count != null && count._TotalJobs.GetValueOrDefault() > 0)
            {
                activeCategories.Add(category);
            }
        }

        if (HttpContext.Current != null)
        {
            HttpContext.Current.Cache.Insert("ActiveJobCategories", activeCategories, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration);
        }

        return activeCategories;
    }

    public List<SP_SEARCHED_POSTSResult> JobCategories(string Slug, string Location)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_SEARCHED_POSTS(Slug, Location).ToList();
            }
        });
    }
    public List<SP_ALL_SEARCHED_POSTSResult> AllTypeSearched(string Slug)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_ALL_SEARCHED_POSTS(Slug).ToList();
            }
        });
    }
    public List<Sp_JobsCitiesResult>  JobsCities()
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.Sp_JobsCities().ToList();
            }
        });
    }
    public List<Sp_Jobs_CountriesResult> Countrywise()
    {
        // Check cache first (only if HttpContext is available)
        if (HttpContext.Current != null)
        {
            var cacheKey = "Countries";
            var cachedData = HttpContext.Current.Cache[cacheKey] as List<Sp_Jobs_CountriesResult>;
            
            if (cachedData != null)
            {
                return cachedData;
            }
        }

        // Load from database and cache for 1 hour (if HttpContext is available)
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                var data = db.Sp_Jobs_Countries().ToList();
                if (HttpContext.Current != null)
                {
                    HttpContext.Current.Cache.Insert("Countries", data, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration);
                }
                return data;
            }
        });
    }


    public List<SP_Post_ResourcesResult> JobPostResources()
    {
        // Check cache first (only if HttpContext is available)
        if (HttpContext.Current != null)
        {
            var cacheKey = "JobResources";
            var cachedData = HttpContext.Current.Cache[cacheKey] as List<SP_Post_ResourcesResult>;
            
            if (cachedData != null)
            {
                return cachedData;
            }
        }

        // Load from database and cache for 1 hour (if HttpContext is available)
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                var data = db.SP_Post_Resources().ToList();
                if (HttpContext.Current != null)
                {
                    HttpContext.Current.Cache.Insert("JobResources", data, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration);
                }
                return data;
            }
        });
    }
    public List<SP_SEARCHED_JOB_DETAILSResult> SP_SEARCHED_JOB_DETAILS(string url, string SearchedEngineID)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_SEARCHED_JOB_DETAILS(url, SearchedEngineID).ToList();
            }
        });
    }

    public List<SP_SIMILAR_JOBSResult> SP_SIMILAR_JOB_(string SearchedEngineID)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_SIMILAR_JOBS(SearchedEngineID).ToList();
            }
        });
    }

    public int COUNTJOBS()
    {
        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            return db.SP_COUNT_JOBS();
        }
    }

    public List<SP_COUNTRYJOBSCOUNTResult> COUNTRYJOBSCOUNT(string Slug)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_COUNTRYJOBSCOUNT(Slug).ToList();
            }
        });
    }
    public List<SP_SOURCEJOBSCOUNTResult> SOURCEJOBSCOUNT(string Slug)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_SOURCEJOBSCOUNT(Slug).ToList();
            }
        });
    }



    public List<SP_CATEGORYJOBSCOUNTResult> CATEGORYJOBSCOUNT(string Slug)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.SP_CATEGORYJOBSCOUNT(Slug).ToList();
            }
        });
    }

    public List<CategoriesDetailsResult> CategoriesDetails(string Slug)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.CategoriesDetails(Slug).ToList();
            }
        });
    }

    public List<CountriesDetailsResult> CountriesDetails(string Slug)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.CountriesDetails(Slug).ToList();
            }
        });
    }
    public List<sp_PostResourseDetailsResult> sp_PostResourseDetails(string Slug)
    {
        return SafeDbList(delegate
        {
            using (var db = new JobPostsDataClassesDataContext(conn))
            {
                return db.sp_PostResourseDetails(Slug).ToList();
            }
        });
    }

    public bool SendEmails(string name, string email, string cellnumber, string message)
    {
        try
        {
            MailAddress replyTo = new MailAddress(email);
            string host = GetSetting("SMTP_HOST", "SmtpHost", "mail.gulfjobsvisas.com");
            int port = GetIntSetting("SMTP_PORT", "SmtpPort", 25);
            string user = GetSetting("SMTP_USER", "SmtpUser", String.Empty);
            string pass = GetSetting("SMTP_PASSWORD", "SmtpPassword", String.Empty);
            string fromAddress = GetSetting("SMTP_FROM", "SmtpFromAddress", "noreply@gulfjobsvisas.com");
            string toAddress = GetSetting("CONTACT_NOTIFICATION_ADDRESS", "ContactNotificationAddress", "m.asifkhan43@gmail.com");
            string subject = "The Right Jobs for you - gulfjobsvisas";
            string body = "Name: " + HttpUtility.HtmlEncode(name) +
                          "<br />Email: " + HttpUtility.HtmlEncode(email) +
                          "<br />Cell: " + HttpUtility.HtmlEncode(cellnumber) +
                          "<br /><br />" + HttpUtility.HtmlEncode(message).Replace(Environment.NewLine, "<br />");

            using (SmtpClient emailClient = new SmtpClient(host, port))
            using (MailMessage msg = new MailMessage(fromAddress, toAddress, subject, body))
            {
                if (!String.IsNullOrWhiteSpace(user))
                {
                    emailClient.UseDefaultCredentials = false;
                    emailClient.Credentials = new System.Net.NetworkCredential(user, pass);
                }

                msg.ReplyToList.Add(replyTo);
                msg.IsBodyHtml = true;
                emailClient.Send(msg);
            }
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (SmtpException)
        {
            return false;
        }
    }

    private static string GetSetting(string environmentName, string appSettingName, string defaultValue)
    {
        string value = Environment.GetEnvironmentVariable(environmentName);
        if (String.IsNullOrWhiteSpace(value))
        {
            value = ConfigurationManager.AppSettings[appSettingName];
        }

        return String.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }

    private static int GetIntSetting(string environmentName, string appSettingName, int defaultValue)
    {
        int parsed;
        return Int32.TryParse(GetSetting(environmentName, appSettingName, defaultValue.ToString()), out parsed)
            ? parsed
            : defaultValue;
    }

    private static string ExtractCategorySlug(string slugUrl)
    {
        if (String.IsNullOrWhiteSpace(slugUrl))
        {
            return String.Empty;
        }

        string cleaned = slugUrl.Trim().Trim('/');
        int slashIndex = cleaned.LastIndexOf('/');
        return slashIndex >= 0 ? cleaned.Substring(slashIndex + 1) : cleaned;
    }

    private static List<T> SafeDbList<T>(Func<List<T>> load)
    {
        try
        {
            return load();
        }
        catch (System.Data.SqlClient.SqlException ex)
        {
            MarkDatabaseUnavailable(ex);
            return new List<T>();
        }
        catch (InvalidOperationException ex)
        {
            MarkDatabaseUnavailable(ex);
            return new List<T>();
        }
    }

    private static void MarkDatabaseUnavailable(Exception ex)
    {
        if (HttpContext.Current == null)
        {
            return;
        }

        HttpContext.Current.Items["DatabaseUnavailable"] = true;
        HttpContext.Current.Items["DatabaseUnavailableMessage"] = ex.GetBaseException().Message;
    }
}
