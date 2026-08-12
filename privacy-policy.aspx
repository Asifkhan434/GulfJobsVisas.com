<%@ Page Title="" Language="C#" MasterPageFile="~/gulfjobsvisas.master" AutoEventWireup="true" CodeFile="privacy-policy.aspx.cs" Inherits="privacy_policy" %>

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
                                <h5 class="font-weight-700 pull-left text-uppercase" id="_jobsCount" runat="server">Privacy Policy</h5>

                            </div>
                            <p>&nbsp;</p>
                            <p>gulfjobsvisas.com is about providing job information in aboard countries. This information portal site has no registration and signs up pages where a user registered and could save their data. This site is an open-source for the user where no information will be collected in the database and some other way like cookies generated.</p>
                            <p>By retrieving our Web site or utilizing our assistance, you need to permit the cookies in conforming to the Privacy Policy. If a user wants to disable cookies, one can easily disable from their browser. We will take your information as long as we need to complete the purpose of collecting data to give you the best services for which you are deserved. Sometimes we retain user information after the user has been closed an account when ceased to provide the services for legal obligations, the requirement for regulatory, prevent a user from fraud and cheating to enforce the privacy policy due to an agreement which we have with users.</p>
                            <p>This site has no portal for saving usernames and emails. Through contact us page sent emails are deleted after a few days. The security of user personal information is important. We perform authenticated physical and technical safety to protect our important user information against loss and unlawful destruction, authorized access, and alteration. We use high-level skills to protect your personal information. But as you know, the internet is a global village; there is no secure environment that guarantees your own information safeguards, but the information which you transmit to our website portal not be disclosed, altered and destroyed our security safeguards.</p>
                            <p>Any case when site sale to other parties, no personal information about the user will transfer to other parties.</p>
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

