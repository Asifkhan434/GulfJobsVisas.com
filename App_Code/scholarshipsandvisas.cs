using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
public class gulfvisajobs
{
    private readonly string conn = ConfigurationManager.ConnectionStrings["RJ_CS"].ConnectionString;

    public void Applied_Students(string Title, string Fname, string Lname, string DOB, string BOP, string EmailAddress, string CellNumber, string PossportCNIC, string PhysicalAddress)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(EmailAddress) || string.IsNullOrWhiteSpace(Fname))
        {
            throw new ArgumentException("Email and first name are required");
        }

        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            Applied_Student em = new Applied_Student();
            em.Title = System.Web.HttpUtility.HtmlEncode(Title);
            em.FirstName = System.Web.HttpUtility.HtmlEncode(Fname);
            em.LastName = System.Web.HttpUtility.HtmlEncode(Lname);
            em.DateOfBrith = System.Web.HttpUtility.HtmlEncode(DOB);
            em.DateOfPlace = System.Web.HttpUtility.HtmlEncode(BOP);
            em.EmailAddress = System.Web.HttpUtility.HtmlEncode(EmailAddress);
            em.CellNumber = System.Web.HttpUtility.HtmlEncode(CellNumber);
            em.PossportCNIC = System.Web.HttpUtility.HtmlEncode(PossportCNIC);
            em.Address = System.Web.HttpUtility.HtmlEncode(PhysicalAddress);
            db.GetTable<Applied_Student>().InsertOnSubmit(em);
            db.SubmitChanges();
        }
    }
    public int Session_ID(string email)
    {
        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            int? id = (from p in db.Applied_Students where p.EmailAddress == email orderby p.ID descending select p.ID).FirstOrDefault();
            return Convert.ToInt32(id);
        }
    }

    public bool Update_Applied_Students_Setup_1(int ID, string ApplyForCounry, string ApplyForVisas)
    {
        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            var item = (from p in db.Applied_Students where p.ID == ID orderby p.ID descending select p).FirstOrDefault();
            if (item == null)
            {
                return false;
            }

            item.ApplyForCountry = ApplyForCounry;
            item.ApplyForVisas = ApplyForVisas;
            db.SubmitChanges();
            return true;
        }
    }


    public bool Update_Applied_Students_Setup_2(int ID,
        string education,
        string percentage,
        string MainSubject,
        string certification,
        string isTraveled,
        string IsAddicted,
        string Expericecs,
        string Expence,
        string Income,
        string Source,
        string AboutU)
    {
        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            var item = (from p in db.Applied_Students where p.ID == ID orderby p.ID descending select p).FirstOrDefault();
            if (item == null)
            {
                return false;
            }

            item.LastDegree = education;
            item.PercentageLastDegree = percentage;
            item.StudentOf = MainSubject;
            item.IELTS = certification;
            item.Haveyoutraveled = isTraveled;
            item.Areyoudrugaddicted = IsAddicted;
            item.Haveyouanyworkexperience = Expericecs;
            item.Canyouaffordyourextraexpenses = Expence;
            item.Whatisthemonthlyin = Income;
            item.WhatisthesourceofIncome = Source;
            item.AboutYou = AboutU;
            db.SubmitChanges();
            return true;
        }
    }

    public List<Applied_Student> Applied_Student_Detail(int ID)
    {
        using (var db = new JobPostsDataClassesDataContext(conn))
        {
            return (from p in db.Applied_Students where p.ID == ID select p).ToList();
        }
    }
}

public class clsCountry
{
    public string Title { get; set; }
    public int ID { get; set; }
}


public class clsCountry1
{
    public string name { get; set; }
    public string id { get; set; }
}
