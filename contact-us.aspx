<%@ Page Title="" Language="C#" MasterPageFile="~/gulfjobsvisas.master" AutoEventWireup="true" EnableViewState="false" CodeFile="contact-us.aspx.cs" Inherits="contact_us" %>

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
                                <h5 class="font-weight-700 pull-left text-uppercase" id="_jobsCount" runat="server">Get in Touch</h5>

                                </div>

                                <div class="row">
                                    <div class="container main-container" id="form-style-2">
                                        <div class="col-lg-12 col-lg-push-1">
                                            <div class="alert alert-success" runat="server" visible="false" id="success">
                                                Your email has been sent successfully. One of our team member will reply you shortly.
                                            </div>
                                            <div class="contact_us" runat="server" id="_divcontact">
                                                <div class="form-group">
                                                    <div class="col-lg-2 col-md-2 col-sm-2 col-xs-12">
                                                        <label>Name:</label>
                                                    </div>
                                                    <div class="col-lg-10 col-md-10 col-sm-10 col-xs-12">
                                                        <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control" Width="100%" placeholder="Your Name"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox5"
                                                            ErrorMessage="Please Enter Your Sweet Name" ValidationGroup="email" Display="Dynamic"
                                                            ForeColor="#FF3300"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="form-group">
                                                    <div class="col-lg-2 col-md-2 col-sm-2 col-xs-12">
                                                        <label>Email:</label>
                                                    </div>
                                                    <div class="col-lg-10 col-md-10 col-sm-10 col-xs-12">
                                                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" Width="100%" placeholder="Email"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBox1"
                                                            ErrorMessage="Please Enter Your  E-mail" ValidationGroup="email" Display="Dynamic"
                                                            ForeColor="#FF3300"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="TextBox1"
                                                            ErrorMessage="Please Enter a Valid Email Address" Display="Dynamic" ValidationGroup="email" ForeColor="#FF3300"
                                                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>

                                                    </div>
                                                </div>
                                                <div class="form-group">
                                                    <div class="col-lg-2 col-md-2 col-sm-2 col-xs-12">
                                                        <label>Mobile:</label>
                                                    </div>
                                                    <div class="col-lg-10 col-md-10 col-sm-10 col-xs-12">
                                                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" Width="100%" placeholder="Subject"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TextBox2"
                                                            ErrorMessage="Please Enter Your  Mobile Number" ValidationGroup="email" Display="Dynamic"
                                                            ForeColor="#FF3300"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="form-group">
                                                    <div class="col-lg-2 col-md-2 col-sm-2 col-xs-12">
                                                        <label>Mobile:</label>
                                                    </div>
                                                    <div class="col-lg-10 col-md-10 col-sm-10 col-xs-12">
                                                        <asp:TextBox ID="TextBox3" runat="server" TextMode="MultiLine" Height="100px" Width="99%"
                                                            CssClass="form-control" placeholder="Your Message"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TextBox3"
                                                            ErrorMessage="Please Enter Your Message" ValidationGroup="email" Display="Dynamic"
                                                            ForeColor="#FF3300"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="form-group submit">
                                                    <div class="col-lg-10 col-lg-push-2 col-md-10 col-md-push-2 col-sm-10 col-sm-push-2 col-xs-12">

                                                        <asp:Button ID="Button1" runat="server" ValidationGroup="email"
                                                            Text="Submit" OnClick="Button1_Click"></asp:Button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>




                                    </div>
                                </div>

                            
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

