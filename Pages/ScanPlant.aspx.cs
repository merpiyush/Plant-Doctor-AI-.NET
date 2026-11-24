using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlantDoctorAI.Pages
{
    public partial class ScanPlant : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulatePlantsDropdown();

                string preselectedPlant = Request.QueryString["plant"];
                if (!string.IsNullOrEmpty(preselectedPlant) && ddlPlant.Items.FindByValue(preselectedPlant) != null)
                {
                    ddlPlant.SelectedValue = preselectedPlant;
                }
            }
        }

        private void PopulatePlantsDropdown()
        {
            ddlPlant.Items.Clear();
            try
            {
                DataTable dt = DbHelper.GetPlants();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        string name = r["common_name"].ToString();
                        string category = r["category_name"] != DBNull.Value ? r["category_name"].ToString() : "Plant";
                        ddlPlant.Items.Add(new ListItem(name + " (" + category + ")", name));
                    }
                    return;
                }
            }
            catch { }

            // Fallback list
            string[] fallbackPlants = { "Rose", "Basil", "Snake Plant", "Money Plant", "Aloe Vera", "Tulsi", "Mint", "Hibiscus", "Marigold", "Lavender", "Jade Plant", "Peace Lily" };
            foreach (var p in fallbackPlants)
            {
                ddlPlant.Items.Add(new ListItem(p, p));
            }
        }

        protected void btnScanNow_Click(object sender, EventArgs e)
        {
            long userId = 1;
            if (Session["UserId"] != null)
            {
                long.TryParse(Session["UserId"].ToString(), out userId);
            }

            string plantName = ddlPlant.SelectedValue;
            string slug = plantName.Trim().ToLower().Replace(" ", "-");
            string imageUrl = "../Assets/Images/plants/" + slug + ".svg";
            string originalFileName = slug + "_leaf_scan.jpg";
            string mimeType = "image/jpeg";
            long sizeBytes = 250000;
            string source = "Camera";

            // 1. Handle file upload if present
            if (fileUpload.HasFile)
            {
                try
                {
                    string ext = Path.GetExtension(fileUpload.FileName).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp" || ext == ".svg")
                    {
                        string uploadFolder = Server.MapPath("~/Assets/Uploads/");
                        if (!Directory.Exists(uploadFolder))
                        {
                            Directory.CreateDirectory(uploadFolder);
                        }

                        string uniqueName = "scan_" + userId + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ext;
                        string savePath = Path.Combine(uploadFolder, uniqueName);
                        fileUpload.SaveAs(savePath);

                        imageUrl = "../Assets/Uploads/" + uniqueName;
                        originalFileName = fileUpload.FileName;
                        mimeType = fileUpload.PostedFile.ContentType;
                        sizeBytes = fileUpload.PostedFile.ContentLength;
                        source = "Gallery";
                    }
                    else
                    {
                        lblAlert.Visible = true;
                        lblAlert.CssClass = "alert alert-error";
                        lblAlert.Text = "Please upload an image file (.jpg, .png, .webp).";
                        return;
                    }
                }
                catch (Exception ex)
                {
                    lblAlert.Visible = true;
                    lblAlert.CssClass = "alert alert-error";
                    lblAlert.Text = "Error saving uploaded leaf photo: " + ex.Message;
                    return;
                }
            }

            // 2. Determine diagnosis outcome
            string mode = ddlCondition.SelectedValue;
            string healthStatus = "Healthy";
            decimal confidence = 98.2m;
            string symptoms = "None detected. Vibrant emerald green leaves with strong cell structure.";
            string summary = "Plant shows excellent health, strong cell turgor, and zero pathogen indicators.";
            string treatment = "Maintain regular watering and appropriate sunlight.";

            if (mode == "Needs Attention")
            {
                healthStatus = "Needs Attention";
                confidence = 88.5m;
                symptoms = "Early leaf spot with minor water-soaked brown lesions on lower leaf margins.";
                summary = "Early bacterial or fungal leaf stress identified. Prompt care will prevent spread.";
                treatment = "Remove spotted leaves, improve aeration, water only at the root base, and apply organic neem oil.";
            }
            else if (mode == "Diseased")
            {
                healthStatus = "Diseased";
                confidence = 94.0m;
                symptoms = "Dark circular necrotic lesions with yellow halos (Black Spot / Fungal blight).";
                summary = "Fungal infection detected. High spore density observed across leaf blade.";
                treatment = "Prune and dispose of infected leaves immediately. Spray organic copper fungicide every 7 days.";
            }
            else if (mode == "Auto")
            {
                // Auto AI logic based on plant species
                if (plantName.Equals("Rose", StringComparison.OrdinalIgnoreCase))
                {
                    healthStatus = "Diseased";
                    confidence = 93.5m;
                    symptoms = "Circular dark purple/black necrotic lesions with yellow halos (Black Spot).";
                    summary = "Diplocarpon rosae fungal infection confirmed on rose leaf blade.";
                    treatment = "Remove diseased leaves, spray copper fungicide, and water at soil base early in the morning.";
                }
                else if (plantName.Equals("Basil", StringComparison.OrdinalIgnoreCase))
                {
                    healthStatus = "Needs Attention";
                    confidence = 89.0m;
                    symptoms = "Yellowing leaf margins and small brown water-soaked specks.";
                    summary = "Early bacterial leaf spot detected on outer lower leaves.";
                    treatment = "Isolate plant, avoid wetting leaves during watering, and apply organic copper spray.";
                }
                else
                {
                    healthStatus = "Healthy";
                    confidence = 97.8m;
                    symptoms = "Foliage displays optimal chlorophyll pigmentation with no fungal or bacterial lesions.";
                    summary = "Your " + plantName + " appears healthy and vibrant.";
                    treatment = "Continue current watering routine and provide adequate sunlight.";
                }
            }

            // 3. Persist scan into MySQL plant_scans & scan_results tables
            long scanId = 0;
            string dbError = string.Empty;
            bool saved = DbHelper.SavePlantScan(
                userId,
                plantName,
                imageUrl,
                originalFileName,
                mimeType,
                sizeBytes,
                source,
                healthStatus,
                confidence,
                symptoms,
                summary,
                treatment,
                out scanId,
                out dbError
            );

            if (!saved)
            {
                lblAlert.Visible = true;
                lblAlert.CssClass = "alert alert-error";
                lblAlert.Text = "Database error saving scan: " + dbError;
                return;
            }

            // 4. Save to session and redirect to analyzing animation
            Session["CurrentScanId"] = scanId;
            Response.Redirect("Analyzing.aspx?scanId=" + scanId);
        }
    }
}
