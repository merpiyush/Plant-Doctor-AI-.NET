using System;
using System.Collections.Generic;
using System.Data;

namespace PlantDoctorAI.Pages
{
    public partial class ScanHistory : System.Web.UI.Page
    {
        // CLASS: Domain model for one row of scan history
        public class ScanRecord
        {
            public long ScanId { get; set; }
            public string PlantName { get; set; }
            public string Status { get; set; }       // Healthy, Needs Attention, or Diseased
            public string Diagnosis { get; set; }
            public string ScanDate { get; set; }
            public string Image { get; set; }
            public decimal Confidence { get; set; }

            public ScanRecord(long scanId, string plant, string imgUrl, string status, string diagnosis, string date, decimal confidence)
            {
                ScanId = scanId;
                PlantName = plant;
                Image = !string.IsNullOrEmpty(imgUrl) ? imgUrl : "../Assets/Images/plants/rose.svg";
                Status = status;
                Diagnosis = diagnosis;
                ScanDate = date;
                Confidence = confidence;
            }

            public string BadgeClass
            {
                get
                {
                    if (Status == "Healthy") return "badge-healthy";
                    if (Status == "Needs Attention" || Status == "Warning") return "badge-warning";
                    return "badge-disease";
                }
            }

            public string ResultPage
            {
                get
                {
                    return Status == "Healthy"
                        ? "HealthyResult.aspx?scanId=" + ScanId
                        : "DiseaseResult.aspx?scanId=" + ScanId;
                }
            }
        }

        // DELEGATE: Demonstrates OOP delegate filtering
        public delegate bool ScanRule(ScanRecord record);

        protected string Selected = "All";

        protected void Page_Load(object sender, EventArgs e)
        {
            Selected = Request.QueryString["status"] ?? "All";

            // Resolve User ID from session (fallback to User 1 so demo works even before login)
            long userId = 1;
            if (Session["UserId"] != null)
            {
                long.TryParse(Session["UserId"].ToString(), out userId);
            }

            LoadScanHistory(userId);
        }

        private void LoadScanHistory(long userId)
        {
            List<ScanRecord> allScans = new List<ScanRecord>();

            // Query live scan data from MySQL plant_scans & scan_results tables
            DataTable dt = DbHelper.GetUserScans(userId, Selected);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    long scanId = Convert.ToInt64(r["scan_id"]);
                    string plantName = r["identified_plant_name"] != DBNull.Value
                        ? r["identified_plant_name"].ToString()
                        : (r["uploaded_plant_name"] != DBNull.Value ? r["uploaded_plant_name"].ToString() : "Plant");

                    string status = r["health_status"] != DBNull.Value ? r["health_status"].ToString() : "Healthy";
                    decimal conf = r["confidence_score"] != DBNull.Value ? Convert.ToDecimal(r["confidence_score"]) : 95.0m;

                    string diagnosisText = status + " (" + conf.ToString("0") + "%)";
                    if (status != "Healthy" && r["symptoms"] != DBNull.Value)
                    {
                        string s = r["symptoms"].ToString();
                        if (s.Length > 32) s = s.Substring(0, 29) + "...";
                        diagnosisText = status + " - " + s;
                    }

                    DateTime dtScanned = r["scanned_at"] != DBNull.Value ? Convert.ToDateTime(r["scanned_at"]) : DateTime.Now;
                    string scanDate = dtScanned.ToString("dd MMM yyyy, hh:mm tt");
                    string img = r["image_url"] != DBNull.Value ? r["image_url"].ToString() : "../Assets/Images/plants/rose.svg";

                    allScans.Add(new ScanRecord(scanId, plantName, img, status, diagnosisText, scanDate, conf));
                }
            }

            // OOP Delegate filtering
            ScanRule rule = record =>
            {
                if (Selected == "All") return true;
                if (Selected == "Healthy") return record.Status == "Healthy";
                if (Selected == "Warning") return record.Status == "Needs Attention";
                if (Selected == "Disease") return record.Status == "Diseased";
                return true;
            };

            List<ScanRecord> filtered = Filter(allScans, rule);

            if (filtered.Count == 0)
            {
                rptScans.Visible = false;
                pnlNoScans.Visible = true;
            }
            else
            {
                rptScans.Visible = true;
                pnlNoScans.Visible = false;
                rptScans.DataSource = filtered;
                rptScans.DataBind();
            }
        }

        private List<ScanRecord> Filter(List<ScanRecord> list, ScanRule rule)
        {
            List<ScanRecord> result = new List<ScanRecord>();
            foreach (ScanRecord r in list)
            {
                if (rule(r)) { result.Add(r); }
            }
            return result;
        }

        protected string Tab(string status)
        {
            return status == Selected ? "tab active" : "tab";
        }
    }
}
