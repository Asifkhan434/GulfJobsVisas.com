using System;
using System.Net.Mail;
using System.Web.UI;

public partial class contact_us : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Page.Validate("email");
        if (!Page.IsValid)
        {
            return;
        }

        string name = TextBox5.Text.Trim();
        string email = TextBox1.Text.Trim();
        string cellnumber = TextBox2.Text.Trim();
        string messge = TextBox3.Text.Trim();

        // Additional validation
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || 
            string.IsNullOrWhiteSpace(cellnumber) || string.IsNullOrWhiteSpace(messge))
        {
            return;
        }

        try
        {
            new MailAddress(email);
        }
        catch (FormatException)
        {
            RegularExpressionValidator1.IsValid = false;
            return;
        }

        _MainClass mc = new _MainClass();
        if (mc.SendEmails(name, email, cellnumber, messge))
        {
            success.Visible = true;
            _divcontact.Visible = false;
        }
    }
}
