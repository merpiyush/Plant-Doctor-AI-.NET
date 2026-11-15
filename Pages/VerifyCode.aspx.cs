using System;

namespace PlantDoctorAI.Pages
{
    public partial class VerifyCode : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = Session["ResetEmail"] as string;
                if (string.IsNullOrEmpty(email))
                {
                    Response.Redirect("ForgotPassword.aspx");
                    return;
                }

                string code = Session["GeneratedCode"] as string;
                if (!string.IsNullOrEmpty(code))
                {
                    lblMessage.CssClass = "alert alert-info";
                    lblMessage.Text = "Code sent to <strong>" + Server.HtmlEncode(email) + "</strong>.<br/>(For demo/testing: code is <strong>" + code + "</strong>)";
                }
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            string email = Session["ResetEmail"] as string;
            string code = txtCode.Text.Trim();
            string error;

            if (DbHelper.VerifyPasswordResetCode(email, code, out error))
            {
                Session["ResetCodeVerified"] = code;
                Response.Redirect("ResetPassword.aspx");
            }
            else
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = error;
            }
        }
    }
}
