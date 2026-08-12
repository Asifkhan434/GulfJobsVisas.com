<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LetMenuWithoutAdsControl.ascx.cs" Inherits="Controls_LetMenuWithoutAdsControl" %>
<div class="job-bx job-profile">
    <div class="candidate-info">


       <%-- <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="tag popular-company">
                <h3>Advertisement</h3>
               
            </div>
        </div>--%>
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="tag popular-company">
                <h3>Browse Jobs by Location</h3>
                <ul class="">
                    <asp:Repeater ID="rtpcites" runat="server">
                        <ItemTemplate>
                            <li><a href="<%# Eval("Slug")  %>" title="<%# Eval("name") %>">
                                <img src="https://gulfjobsvisas.com/image/countries/24X24/<%# Eval("ICON_IMAGE") %>" width="24" height="24" alt="<%# Eval("name") %>">
                                <%# Eval("name") %> </a></li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
            </div>
        </div>

        <%--<div class="col-lg-12 col-md-12 col-sm-12 col-xs-12" >
            <div class="tag popular-company">
                <h3>Browse Jobs by Source</h3>
                <ul class="">
                    <asp:Repeater ID="rptresposts" runat="server">
                        <ItemTemplate>
                            <li><a href="<%# Eval("SlugUrl")  %>" title="<%# Eval("Title") %>"><%# Eval("Title") %> </a></li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
            </div>
        </div>
         --%>

    </div>
</div>
