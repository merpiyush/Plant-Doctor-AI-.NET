using System;

namespace PlantDoctorAI.Pages
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            string email = Session["Email"] as string;
            if (string.IsNullOrEmpty(email))
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = "Please log in first to change your password.";
                return;
            }

            string current = txtCurrent.Text;
            string newPass = txtNew.Text;
            string error;

            if (DbHelper.ChangeUserPassword(email, current, newPass, out error))
            {
                lblMessage.CssClass = "alert alert-success";
                lblMessage.Text = "Your password has been updated successfully in the database.";
                txtCurrent.Text = "";
                txtNew.Text = "";
                txtConfirm.Text = "";
            }
            else
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = error;
            }
        }
    }
}
