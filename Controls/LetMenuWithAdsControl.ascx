<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LetMenuWithAdsControl.ascx.cs" Inherits="LetMenuWithAdsControl1" %>

<div class="easy-ad-wrapper">
    <asp:Literal ID="SidebarTopAdsLiteral" runat="server" />
</div>

<div class="sidebar-card tw-sidebar-card quick-links-card">
    <h2 class="sidebar-title tw-sidebar-title">Quick Links</h2>
    <nav class="sidebar-link-list" aria-label="Quick links">
        <a href="/about-us">About Us <i class="bx bx-chevron-right" aria-hidden="true"></i></a>
        <a href="/contact-us">Contact Us <i class="bx bx-chevron-right" aria-hidden="true"></i></a>
        <a href="/privacy-policy">Privacy Policy <i class="bx bx-chevron-right" aria-hidden="true"></i></a>
        <a href="/term-and-condition">Terms and Conditions <i class="bx bx-chevron-right" aria-hidden="true"></i></a>
        <a href="/disclaimer">Disclaimer <i class="bx bx-chevron-right" aria-hidden="true"></i></a>
    </nav>
</div>

<div class="sidebar-card tw-sidebar-card">
    <h2 class="sidebar-title tw-sidebar-title">Jobs by Country</h2>
    <div class="sidebar-list">
        <asp:Repeater ID="rtpcites" runat="server">
            <ItemTemplate>
                <a class="sidebar-list-item sidebar-country-item" href="<%# Eval("Slug") %>" title="Jobs in <%# Eval("name") %>">
                    <img src="https://gulfjobsvisas.com/image/countries/24X24/<%# Eval("ICON_IMAGE") %>" width="24" height="24" loading="lazy" alt="" />
                    <span><%# Eval("name") %></span>
                </a>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <a class="sidebar-more-link" href="/jobs-in/gulf-countries">View All Countries</a>
</div>

<div class="easy-ad-wrapper">
    <asp:Literal ID="SidebarMiddleAdsLiteral" runat="server" />
</div>

<div class="sidebar-card tw-sidebar-card">
    <h2 class="sidebar-title tw-sidebar-title">Jobs by Category</h2>
    <div class="sidebar-list">
        <asp:Repeater ID="rtpcategores" runat="server">
            <ItemTemplate>
                <a class="sidebar-list-item sidebar-category-item" href="<%# Eval("SlugUrl") %>" title="<%# Eval("CategoryTitle") %>">
                    <span><%# Eval("CategoryTitle") %></span>
                </a>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <a class="sidebar-more-link" href="/jobs-by-category">View All Categories</a>
</div>

<div class="easy-ad-wrapper">
    <asp:Literal ID="SidebarBottomAdsLiteral" runat="server" />
</div>
