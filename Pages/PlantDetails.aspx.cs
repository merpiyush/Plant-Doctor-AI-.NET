using System;

namespace PlantDoctorAI.Pages
{
    public partial class PlantDetails : System.Web.UI.Page
    {
        protected PlantCareBase Plant;

        protected void Page_Load(object sender, EventArgs e)
        {
            string plantParam = Request.QueryString["plant"] ?? Request.QueryString["slug"] ?? Request.QueryString["id"];
            Plant = PlantCareRepository.GetPlantCare(plantParam);

            if (Plant == null)
            {
                Response.Redirect("PlantGuides.aspx");
            }
        }
    }
}
