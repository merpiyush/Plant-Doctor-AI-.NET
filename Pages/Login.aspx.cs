using System;

namespace PlantDoctorAI.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["logout"] == "1")
                {
                    Session.Clear();
                    Session.Abandon();
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Text = "You have been logged out successfully.";
                }
                else if (Request.QueryString["reset"] == "1")
                {
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Text = "Password reset successful! Please log in with your new password.";
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            int userId;
            string fullName;
            string error;

            if (DbHelper.ValidateLogin(email, password, out userId, out fullName, out error))
            {
                // Successful database authentication: initialize user session
                Session["UserId"] = userId;
                Session["FullName"] = fullName;
                Session["UserName"] = fullName.Split(' ')[0];
                Session["Email"] = email.ToLower();

                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = error;
            }
        }
    }
}
