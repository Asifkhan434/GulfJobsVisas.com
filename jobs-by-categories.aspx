<%@ Page Title="" Language="C#" MasterPageFile="~/gulfjobsvisas.master" AutoEventWireup="true" EnableViewState="false" CodeFile="jobs-by-categories.aspx.cs" Inherits="jobs_by_categories" %>

<%@ Register Src="~/Controls/LetMenuWithAdsControl.ascx" TagPrefix="uc1" TagName="LetMenuWithAdsControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <asp:Literal ID="OpenGraphLiteral" runat="server" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="site-container site-shell jobs-page-layout tw-content-layout archive-page">
        <section class="jobs-main-content tw-main-content">
            <div class="easy-ad-wrapper">
                <asp:Literal ID="ArchiveTopAdsLiteral" runat="server" />
            </div>

            <div class="content-section site-card archive-header-card archive-simple-header-card">
                <nav class="archive-breadcrumb" aria-label="Breadcrumb">
                    <a href="/">Home</a>
                    <span aria-hidden="true">/</span>
                    <span id="BreadcrumbCurrent" runat="server"></span>
                </nav>
                <h1 class="page-title text-2xl font-bold leading-tight text-navy-800 md:text-3xl" id="_jobsCount" runat="server"></h1>
                <p class="archive-summary" id="ArchiveSummary" runat="server"></p>
            </div>
            <div class="easy-ad-wrapper">
                <asp:Literal ID="ArchiveMiddleAdsLiteral" runat="server" />
            </div>
            <section class="content-section site-card latest-jobs-section" aria-labelledby="archive-jobs-title">
                <div class="section-heading-row">
                    <h2 class="section-title" id="H2" runat="server"></h2>
                </div>
                <div class="job-list">
                    <asp:Repeater ID="lvjobs" runat="server">
                        <ItemTemplate>
                            <article class="job-list-item tw-job-row">
                                <div class="job-list-flag">
                                    <img src="https://gulfjobsvisas.com/image/countries/36X36/<%# Eval("CountryFlag") %>" width="40" height="40" loading="lazy" alt="" />
                                </div>
                                <h3 class="job-list-title tw-job-title">
                                    <a href="<%# "/"+ Eval("SlugUrl").ToString()+"/job/"+Eval("SearchedEngineID").ToString() %>" title="<%# Eval("Title") %>"><%# Eval("Title") %></a>
                                </h3>
                                <time class="job-list-time tw-job-time"><%# Eval("PostedOn", "{0:dd-MMM-yyyy}") %></time>
                                <a class="job-apply-button tw-apply-button" href="<%# "/"+ Eval("SlugUrl").ToString()+"/job/"+Eval("SearchedEngineID").ToString() %>" title="Apply for <%# Eval("Title") %>">Apply Now</a>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Panel ID="NoJobsPanel" runat="server" CssClass="empty-state" Visible="false">
                    <h3 id="NoJobsTitle" runat="server">No jobs found</h3>
                    <p id="NoJobsMessage" runat="server">We could not find active jobs for this listing right now. Please check the latest jobs or browse another country or category.</p>
                    <a class="job-apply-button tw-apply-button" href="/">View Latest Jobs</a>
                </asp:Panel>
                <div class="easy-ad-wrapper">
                    <asp:Literal ID="ArchiveBottomAdsLiteral" runat="server" />
                </div>

            </section>



            <asp:Panel ID="ArchiveLongContentPanel" runat="server" CssClass="content-section site-card archive-copy" Visible="false">
                <h2 id="ArchiveArticleTitle" runat="server" class="archive-copy-title"></h2>
                <asp:Literal ID="ArchiveLongLiteral" runat="server" />
            </asp:Panel>
        </section>

        <aside class="jobs-sidebar tw-sidebar">
            <uc1:LetMenuWithAdsControl runat="server" ID="LetMenuWithAdsControl1" />
        </aside>
    </main>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="foot" runat="Server">
</asp:Content>

