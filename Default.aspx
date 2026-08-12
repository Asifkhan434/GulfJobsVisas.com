<%@ Page Title="" Language="C#" MasterPageFile="~/gulfjobsvisas.master" AutoEventWireup="true" EnableViewState="false" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<%@ Register Src="~/Controls/LetMenuWithAdsControl.ascx" TagPrefix="uc1" TagName="LetMenuWithAdsControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="site-container site-shell jobs-page-layout tw-content-layout">
        <div class="jobs-main-content tw-main-content">
            <h1 class="page-title text-2xl font-bold leading-tight text-navy-800 md:text-3xl" id="_jobsCount" runat="server">LATEST JOBS IN GULF COUNTRIES | GULFJOBSVISAS.COM</h1>

            <div class="easy-ad-wrapper">
                <asp:Literal ID="HomeTopAdsLiteral" runat="server" />
            </div>
            <section class="content-section site-card p-4 home-country-section" aria-labelledby="home-countries-title">
                <div class="section-heading-row">
                    <h2 class="section-title" id="home-countries-title">Top Countries Jobs</h2>
                    <a class="section-view-link" href="/jobs-in/gulf-countries">View All Countries</a>
                </div>
                <div class="country-grid">
                    <asp:Repeater ID="rptHomeCountries" runat="server">
                        <ItemTemplate>
                            <a class="country-card tw-country-card" href="<%# Eval("Slug") %>" title="Jobs in <%# Eval("name") %>">
                                <img src="../image/countries/64X64/<%# Eval("ICON_IMAGE") %>" width="32" height="32" loading="lazy" alt="Jobs in <%# Eval("name") %>" />
                                <span class="country-card-title"><%# Eval("name") %></span>
                            </a>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Panel ID="NoCountriesPanel" runat="server" CssClass="empty-state" Visible="false">
                    <h3>Countries could not be loaded</h3>
                    <p>Please check the database connection and refresh this page.</p>
                </asp:Panel>
            </section>

            <section class="content-section site-card p-4" aria-labelledby="home-categories-title">
                <div class="section-heading-row">
                    <h2 class="section-title" id="home-categories-title">Top Categories Jobs</h2>
                    <a class="section-view-link" href="/jobs-by-category">View All Categories</a>
                </div>
                <div class="category-grid">
                    <asp:Repeater ID="rptHomeCategories" runat="server">
                        <ItemTemplate>
                            <a class="category-card tw-category-card" href="<%# Eval("SlugUrl") %>" title="<%# Eval("CategoryTitle") %>">
                                <span class="category-card-icon" aria-hidden="true"><i class="bx bx-briefcase-alt-2"></i></span>
                                <span class="category-card-title"><%# Eval("CategoryTitle") %></span>
                            </a>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Panel ID="NoCategoriesPanel" runat="server" CssClass="empty-state" Visible="false">
                    <h3>Categories could not be loaded</h3>
                    <p>Please check the database connection and refresh this page.</p>
                </asp:Panel>
            </section>

            <div class="easy-ad-wrapper">
                <asp:Literal ID="HomeMiddleAdsLiteral" runat="server" />
            </div>

            <section class="content-section site-card latest-jobs-section" aria-labelledby="latest-jobs-title">
                <div class="section-heading-row">
                    <h2 class="section-title" id="latest-jobs-title">Latest Jobs</h2>
                </div>
                <div class="job-list">
                    <asp:Repeater ID="rtpposts" runat="server">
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
                <asp:Panel ID="NoLatestJobsPanel" runat="server" CssClass="empty-state" Visible="false">
                    <h3>Latest jobs could not be loaded</h3>
                    <p>Please check the database connection and refresh this page.</p>
                </asp:Panel>
            </section>

            <div class="easy-ad-wrapper">
                <asp:Literal ID="HomeBottomAdsLiteral" runat="server" />
            </div>



        </div>
        <aside class="jobs-sidebar tw-sidebar">
            <uc1:LetMenuWithAdsControl runat="server" ID="LetMenuWithAdsControl1" />
        </aside>
    </main>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="foot" runat="Server">
</asp:Content>

