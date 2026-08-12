<%@ Page Title="" Language="C#" MasterPageFile="~/gulfjobsvisas.master" AutoEventWireup="true" EnableViewState="false" CodeFile="job-details.aspx.cs" Inherits="job_details" %>

<%@ Register Src="~/Controls/LetMenuWithAdsControl.ascx" TagPrefix="uc1" TagName="LetMenuWithAdsControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="site-container site-shell jobs-page-layout tw-content-layout job-detail-page">
        <section class="jobs-main-content tw-main-content">
            <div class="easy-ad-wrapper">
                <asp:Literal ID="JobTopAdsLiteral" runat="server" />
            </div>
            <asp:Repeater ID="rtpjobdetails" runat="server" OnItemDataBound="rtpjobdetails_ItemDataBound">
                <ItemTemplate>
                    <article class="content-section site-card job-detail-header-card">
                        <div class="job-detail-heading-row">
                            <div>
                                <nav class="archive-breadcrumb" aria-label="Breadcrumb">
                                    <a href="/">Home</a>
                                    <span aria-hidden="true">/</span>
                                    <span runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("countries"))) %>'><%# Eval("countries") %> Jobs</span>
                                    <span runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("countries"))) %>' aria-hidden="true">/</span>
                                    <span><%# Eval("Title") %></span>
                                </nav>
                                <h1 class="page-title job-detail-title"><%# Eval("Title") %></h1>
                            </div>
                        </div>
                    </article>
                    <section class="content-section site-card job-details-content" aria-labelledby="job-description-title">
                        <h2 id="job-description-title">Job Description</h2>
                        <div class="easy-ad-wrapper">
                            <asp:Literal ID="JobMiddleAdsLiteral" runat="server" />
                        </div>
                        <p runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("CountryName"))) %>'>
                            Here is a wonderful job opportunity for you in <%# Eval("countries") %>. <%# Eval("Title") %> has been announced in <%# Eval("NewsPapers") %> on <strong><%# Eval("PostedOn") %></strong>.
                            <%# Vacancies(Convert.ToString(Eval("Vacancies"))) %> Requirements of these jobs and the applying procedure is mentioned below:
                        </p>
                        <div class="job-detail-description"><%# Eval("Description") %></div>
                    </section>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Repeater ID="rtpdetails1" runat="server">
                <ItemTemplate>
                    <section class="content-section site-card job-requirements-section" aria-labelledby="job-requirements-title">
                        <h2 id="job-requirements-title">Job Requirements</h2>
                        <ul class="job-detail-bullet-list">
                            <li><%# Qualification(Convert.ToString(Eval("Education")), Convert.ToString(Eval("Education"))) %></li>
                            <li><%# Experience(Convert.ToString(Eval("Experience")), Convert.ToString(Eval("Experience"))) %></li>
                        </ul>
                        <h3 runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("Skills"))) %>'>Primary Skills</h3>
                        <ul runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("Skills"))) %>' class="job-detail-bullet-list">
                            <li><%# Eval("Skills") %></li>
                        </ul>
                        <h3 runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("Responsibilities"))) %>'>Primary Responsibilities</h3>
                        <ul runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("Responsibilities"))) %>' class="job-detail-bullet-list">
                            <li><%# Eval("Responsibilities") %></li>
                        </ul>
                    </section>
                    <div class="content-section site-card job-detail-image" id="asdfg" runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("ImageUrl"))) %>'>
                        <img src="https://gulfjobsvisas.com/image/Jobs/<%# Eval("ImageUrl") %>" loading="lazy" alt="<%# Eval("Title") %> advertisement" id="image" />
                    </div>
                    <div class="content-section site-card archive-copy" runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("RequiredLink"))) %>'>
                        <p><%# Eval("RequiredLink") %></p>
                    </div>
                    <section class="content-section site-card job-apply-section" aria-labelledby="how-to-apply-title">
                        <h2 id="how-to-apply-title">How to Apply</h2>
                        <p>If you are interested in this position, use the official employer or job-source details below.</p>
                        <ul class="job-detail-info-list">
                            <li visible='<%# GetVisibleAd(Convert.ToString(Eval("SourceTitle"))) %>' runat="server"><strong>Source</strong><span><%# Eval("SourceTitle") %></span></li>
                            <li visible='<%# GetVisibleAd(Convert.ToString(Eval("Email"))) %>' runat="server"><strong>Email</strong><a href="mailto:<%# Eval("Email") %>?subject=<%# Eval("Title") %>&cc=asifkhan43@outlook.com;&body=Dear Sir: %0D%0A%0D%0AI was keenly interested in reading the job posting for the position of <%# Eval("Title") %> on Gulfjobsvisas.com. I believe my experience is a strong match for the responsibilities pertaining to this role, and I am pleased to submit my application for the position.%0D%0A%0D%0AI have attached my resume in this letter. Through it, I hope you will learn more about my background, education, achievements, and awards.%0D%0A%0D%0AIf I can provide you with any further information, please let me know. I look forward to hearing from you about this opportunity.%0D%0A%0D%0AThank you for your consideration.%0D%0A%0D%0AName%0D%0A%0D%0AEmail%0D%0A%0D%0APhone Number%0D%0A%0D%0A"><%# Eval("Email") %></a></li>
                            <li visible='<%# GetVisibleAd(Convert.ToString(Eval("Contact_Number_1"))) %>' runat="server"><strong>Contact Number 1</strong><span><%# Eval("Contact_Number_1") %></span></li>
                            <li visible='<%# GetVisibleAd(Convert.ToString(Eval("Contact_Number_2"))) %>' runat="server"><strong>Contact Number 2</strong><span><%# Eval("Contact_Number_2") %></span></li>
                            <li visible='<%# GetVisibleAd(Convert.ToString(Eval("PhysicalAddress"))) %>' runat="server"><strong>Office Location</strong><span><%# Eval("PhysicalAddress") %></span></li>
                            <li visible='<%# GetVisibleAd(Convert.ToString(Eval("SourceLink"))) %>' runat="server"><strong>Website Link</strong><a href='<%# NormalizeExternalUrl(Convert.ToString(Eval("SourceLink"))) %>' target="_blank" rel="noopener noreferrer nofollow">Visit the official application page</a></li>
                        </ul>
                        <div class="job-action-row">
                            <a runat="server" visible='<%# HasApplicationLink(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email"))) %>' href='<%# GetApplicationUrl(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email")), Convert.ToString(Eval("Title"))) %>' target='<%# GetApplicationTarget(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email"))) %>' rel='<%# GetApplicationRel(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email"))) %>' class="job-apply-button job-detail-apply-button" aria-label='<%# "Apply now for " + Eval("Title") %>'>Apply Now <i class="bx bx-link-external" aria-hidden="true"></i></a>
                            <a runat="server" visible='<%# GetVisibleAd(Convert.ToString(Eval("Contact_Number_1"))) %>' href='<%# "tel:" + Eval("Contact_Number_1") %>' class="default-btn btn-two">Call to Agent</a>
                        </div>
                        <p class="job-apply-notice">Applications are submitted on the employer or original job-source website.</p>
                    </section>
                </ItemTemplate>
            </asp:Repeater>
            <section class="content-section site-card related-jobs-section" aria-labelledby="similar-jobs-title">
                <div class="section-heading-row">
                    <h2 class="section-title" id="similar-jobs-title">Related Jobs</h2>
                </div>
                <ul class="related-jobs-list">
                    <asp:Repeater ID="rtpposts" runat="server">
                        <ItemTemplate>
                            <li><a href="<%# "/"+ Eval("SlugUrl").ToString()+"/job/"+Eval("SearchedEngineID").ToString() %>" title='<%# Eval("Title") %>'><span><%# Eval("Title") %></span><i class="bx bx-chevron-right" aria-hidden="true"></i></a></li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
                <div class="easy-ad-wrapper">
                    <asp:Literal ID="JobBottomAdsLiteral" runat="server" />
                </div>
            </section>

        </section>

        <aside class="jobs-sidebar tw-sidebar">
            <uc1:LetMenuWithAdsControl runat="server" ID="LetMenuWithAdsControl1" />
        </aside>
    </main>

    <asp:Repeater ID="rtpMobileApply" runat="server">
        <ItemTemplate>
            <div class="mobile-apply-bar" role="region" aria-label="Apply for this job" runat="server" visible='<%# HasApplicationLink(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email"))) %>'>
                <span class="mobile-apply-title"><%# ShortTitle(Convert.ToString(Eval("Title"))) %></span>
                <a href='<%# GetApplicationUrl(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email")), Convert.ToString(Eval("Title"))) %>' target='<%# GetApplicationTarget(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email"))) %>' rel='<%# GetApplicationRel(Convert.ToString(Eval("SourceLink")), Convert.ToString(Eval("Email"))) %>' class="job-apply-button mobile-apply-button" aria-label='<%# "Apply now for " + Eval("Title") %>'>Apply Now</a>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="foot" runat="Server">
</asp:Content>
