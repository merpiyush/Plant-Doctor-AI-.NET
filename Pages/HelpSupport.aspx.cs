using System;

namespace PlantDoctorAI.Pages
{
    public partial class HelpSupport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Pre-fill user name and email from Session if logged in
                if (Session["FullName"] != null && string.IsNullOrEmpty(txtName.Text))
                {
                    txtName.Text = Session["FullName"].ToString();
                }
                if (Session["Email"] != null && string.IsNullOrEmpty(txtEmail.Text))
                {
                    txtEmail.Text = Session["Email"].ToString();
                }
            }
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            long? userId = null;
            if (Session["UserId"] != null)
            {
                long uid;
                if (long.TryParse(Session["UserId"].ToString(), out uid))
                {
                    userId = uid;
                }
            }

            string errorMsg;
            bool success = DbHelper.SaveSupportMessage(
                userId,
                txtName.Text,
                txtEmail.Text,
                "Plant Doctor Support Inquiry",
                txtMessage.Text,
                out errorMsg
            );

            if (success)
            {
                lblMessage.CssClass = "alert alert-success";
                lblMessage.Text = string.Format(
                    "<strong>Message sent successfully!</strong> Thank you, {0}. Your inquiry has been saved into our MySQL support database. Our gardening experts will respond to <strong>{1}</strong> soon.",
                    Server.HtmlEncode(txtName.Text),
                    Server.HtmlEncode(txtEmail.Text)
                );
                txtMessage.Text = "";
            }
            else
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = "Error saving message to database: " + Server.HtmlEncode(errorMsg);
            }
        }
    }
}
