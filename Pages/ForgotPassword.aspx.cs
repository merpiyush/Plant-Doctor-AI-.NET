using System;

namespace PlantDoctorAI.Pages
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            string email = txtEmail.Text.Trim().ToLower();
            string code;
            string error;

            if (DbHelper.CreatePasswordResetCode(email, out code, out error))
            {
                Session["ResetEmail"] = email;
                Session["GeneratedCode"] = code;
                Response.Redirect("VerifyCode.aspx");
            }
            else
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = error;
            }
        }
    }
}
