using System;
using System.Collections.Generic;
using System.Data;

namespace PlantDoctorAI.Pages
{
    public partial class PlantGuides : System.Web.UI.Page
    {
        // CLASS: Domain model for one plant in the guide
        public class Plant
        {
            public long PlantId { get; set; }
            public string Name { get; set; }
            public string Latin { get; set; }
            public string Category { get; set; }
            public string Image { get; set; }
            public string Difficulty { get; set; }
            public string WaterFrequency { get; set; }

            public Plant(long id, string name, string latin, string category, string imageUrl, string difficulty, string water)
            {
                PlantId = id;
                Name = name;
                Latin = latin;
                Category = category;
                Image = !string.IsNullOrEmpty(imageUrl) ? imageUrl : "../Assets/Images/plants/rose.svg";
                Difficulty = difficulty ?? "Easy";
                WaterFrequency = water ?? "Regular";
            }
        }

        // DELEGATE: Demonstrates OOP Delegate filtering rule
        public delegate bool PlantRule(Plant plant);

        protected string Selected = "All";
        protected string SearchKeyword = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            Selected = Request.QueryString["cat"] ?? "All";
            if (!IsPostBack)
            {
                SearchKeyword = Request.QueryString["q"] ?? "";
                if (!string.IsNullOrEmpty(SearchKeyword))
                {
                    txtSearch.Text = SearchKeyword;
                    btnReset.Visible = true;
                }
                LoadPlants();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SearchKeyword = txtSearch.Text.Trim();
            btnReset.Visible = !string.IsNullOrEmpty(SearchKeyword);
            LoadPlants();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            SearchKeyword = "";
            btnReset.Visible = false;
            LoadPlants();
        }

        private void LoadPlants()
        {
            List<Plant> plantList = new List<Plant>();

            // Fetch live plant records from MySQL database
            DataTable dt = DbHelper.GetPlants(Selected == "All" ? null : Selected, SearchKeyword);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    long id = Convert.ToInt64(row["plant_id"]);
                    string name = row["common_name"] != DBNull.Value ? row["common_name"].ToString() : "";
                    string latin = row["scientific_name"] != DBNull.Value ? row["scientific_name"].ToString() : "";
                    string category = row["category_name"] != DBNull.Value ? row["category_name"].ToString() : "General";
                    string image = row["image_url"] != DBNull.Value ? row["image_url"].ToString() : "";
                    string diff = row["difficulty_level"] != DBNull.Value ? row["difficulty_level"].ToString() : "Easy";
                    string water = row["watering_frequency"] != DBNull.Value ? row["watering_frequency"].ToString() : "";

                    plantList.Add(new Plant(id, name, latin, category, image, diff, water));
                }
            }

            // Using Delegate / OOP rule filtering
            PlantRule rule = delegate (Plant p)
            {
                bool categoryMatch = Selected == "All" || p.Category.Equals(Selected, StringComparison.OrdinalIgnoreCase);
                bool searchMatch = string.IsNullOrEmpty(SearchKeyword) ||
                                   p.Name.IndexOf(SearchKeyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                   p.Latin.IndexOf(SearchKeyword, StringComparison.OrdinalIgnoreCase) >= 0;
                return categoryMatch && searchMatch;
            };

            List<Plant> filtered = Filter(plantList, rule);

            if (filtered.Count == 0)
            {
                rptPlants.Visible = false;
                pnlNoResults.Visible = true;
            }
            else
            {
                rptPlants.Visible = true;
                pnlNoResults.Visible = false;
                rptPlants.DataSource = filtered;
                rptPlants.DataBind();
            }
        }

        // METHOD: keeps only the plants that pass the delegate rule
        private List<Plant> Filter(List<Plant> list, PlantRule rule)
        {
            List<Plant> result = new List<Plant>();
            foreach (Plant p in list)
            {
                if (rule(p)) { result.Add(p); }
            }
            return result;
        }

        protected string Tab(string category)
        {
            return category == Selected ? "tab active" : "tab";
        }
    }
}
