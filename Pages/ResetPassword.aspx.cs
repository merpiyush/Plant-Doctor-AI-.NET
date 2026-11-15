using System;

namespace PlantDoctorAI.Pages
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["ResetEmail"] == null || Session["ResetCodeVerified"] == null)
                {
                    Response.Redirect("ForgotPassword.aspx");
                }
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            string email = Session["ResetEmail"] as string;
            string code = Session["ResetCodeVerified"] as string;
            string newPassword = txtNewPassword.Text;
            string error;

            if (DbHelper.ResetPasswordWithCode(email, code, newPassword, out error))
            {
                Session.Remove("ResetEmail");
                Session.Remove("ResetCodeVerified");
                Session.Remove("GeneratedCode");
                Response.Redirect("Login.aspx?reset=1");
            }
            else
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = error;
            }
        }
    }
}
