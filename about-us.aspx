<%@ Page Title="" Language="C#" MasterPageFile="~/gulfjobsvisas.master" AutoEventWireup="true" CodeFile="about-us.aspx.cs" Inherits="about_us" %>

<%@ Register Src="~/Controls/LetMenuWithAdsControl.ascx" TagPrefix="uc1" TagName="LetMenuWithAdsControl" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">





    <div class="page-content bg-white">
        <!-- contact area -->
        <div class="content-block">
            <!-- Browse Jobs -->
            <div class="section-full bg-white p-t50 p-b20">
                <div class="container">
                    <div class="row">

                        <div class="col-xl-8 col-lg-8 m-b30 job-bx job-profile">
                            <div class="job-bx-title clearfix">
                                <h5 class="font-weight-700 pull-left text-uppercase" id="_jobsCount" runat="server">About Us</h5>

                            </div>
                            <p>gulfjobsvisas.com is an informative website for users to explore the latest jobs in gulf Counties. This website successfully eliminates the gap between job seekers and recruiting companies. We try to bring them to one station. We provide information regarding job opportunities all over the world. We share all types of job information for People who are willing to work in UAE, Qatar, and Saudi Arabia. This job portal has a systematic method to apply for the required jobs. We focus on premium methods to guide users in a simple way to the right path. Applicants are provided with a completed application form that includes all the required information to apply for any job wherever in the world they wish to.</p>
                            <p>gulfjobsvisas.com is a blend of passionate and hard-working professionals who complete the assignment of providing a timeline on a daily bases, which contributes to a bright future. It helps stunning services for their respected customers to be considered. It is a platform for all job seekers and employers.</p>
                            <p>We define the right path for talented candidates to connect with the best recruiter. At gulfjobsvisas.com, our mission is to assist the users in meeting their dream jobs and for employers to find skilled candidates who may more productive for their business growth.</p>
                            <p>Applicants from around the globe can gain information regarding jobs, scholarships, immigration laws, and visas for those countries where applicants seek jobs. The best opportunity is available, especially for those who would like to work aboard. Complete guidance is provided for getting the visa for the desired jobs quickly.</p>
                            <p>Our information guides users to the right lines. Most of the time, our website advises the users to get complete details about the desired jobs by going direct to their websites by using the link to find relevant websites. When the users need complete information about jobs, some type we have limited, so in this case, the full link of websites given to the users for detail information of jobs.</p>
                        </div>
                        <div class="col-xl-4 col-lg-4 m-b30">
                            <uc1:LetMenuWithAdsControl runat="server" ID="LetMenuWithAdsControl1" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>






</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="foot" runat="Server">
</asp:Content>

