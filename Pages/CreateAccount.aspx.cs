using System;

namespace PlantDoctorAI.Pages
{
    public partial class CreateAccount : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLower();
            string password = txtPassword.Text;

            int newUserId;
            string error;

            if (DbHelper.RegisterUser(fullName, email, password, out newUserId, out error))
            {
                // Register success: initialize session
                Session["UserId"] = newUserId;
                Session["FullName"] = fullName;
                Session["UserName"] = fullName.Split(' ')[0];
                Session["Email"] = email;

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
