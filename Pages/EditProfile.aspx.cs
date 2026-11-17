using System;

namespace PlantDoctorAI.Pages
{
    public partial class EditProfile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFullName.Text = (Session["FullName"] ?? "Arjun Patel").ToString();
                txtEmail.Text = (Session["Email"] ?? "arjun@example.com").ToString();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { return; }

            string newName = txtFullName.Text.Trim();
            string newEmail = txtEmail.Text.Trim();
            int userId = Session["UserId"] != null ? Convert.ToInt32(Session["UserId"]) : 1;
            string error;

            if (DbHelper.UpdateUserProfile(userId, newName, newEmail, out error))
            {
                Session["FullName"] = newName;
                Session["UserName"] = newName.Split(' ')[0];
                Session["Email"] = newEmail;

                lblMessage.CssClass = "alert alert-success";
                lblMessage.Text = "Profile updated successfully in the database.";
            }
            else
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = error;
            }
        }
    }
}
