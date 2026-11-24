<%@ Page Title="Healthy Result" Language="C#" MasterPageFile="~/Site.Master" %>
<script runat="server">
    protected string PlantName = "Rose";
    protected string Score = "98%";
    protected string Summary = "Your plant is thriving! Keep your regular watering routine and give it enough sunlight.";
    protected string Watering = "Every 2-3 days";
    protected string Sunlight = "Full sun";
    protected string Temperature = "18-24 C";
    protected string Humidity = "60%";
    protected string ImageUrl = "../Assets/Images/plants/rose.svg";

    protected void Page_Load(object sender, EventArgs e)
    {
        string scanIdStr = Request.QueryString["scanId"];
        long scanId = 0;
        if (!string.IsNullOrEmpty(scanIdStr) && long.TryParse(scanIdStr, out scanId))
        {
            System.Data.DataRow scan = PlantDoctorAI.DbHelper.GetScanDetails(scanId);
            if (scan != null)
            {
                PlantName = scan["identified_plant_name"] != DBNull.Value 
                    ? scan["identified_plant_name"].ToString() 
                    : (scan["uploaded_plant_name"] != DBNull.Value ? scan["uploaded_plant_name"].ToString() : "Rose");
                    
                if (scan["confidence_score"] != DBNull.Value)
                {
                    Score = Convert.ToDecimal(scan["confidence_score"]).ToString("0") + "%";
                }
                if (scan["ai_summary"] != DBNull.Value)
                {
                    Summary = scan["ai_summary"].ToString();
                }
                if (scan["image_url"] != DBNull.Value)
                {
                    ImageUrl = scan["image_url"].ToString();
                }

                // Also fetch care guide requirements from MySQL
                System.Data.DataRow guide = PlantDoctorAI.DbHelper.GetPlantDetails(PlantName);
                if (guide != null)
                {
                    Watering = guide["watering_frequency"] != DBNull.Value ? guide["watering_frequency"].ToString() : Watering;
                    Sunlight = guide["sunlight_requirement"] != DBNull.Value ? guide["sunlight_requirement"].ToString() : Sunlight;
                    if (guide["temperature_min_c"] != DBNull.Value && guide["temperature_max_c"] != DBNull.Value)
                        Temperature = string.Format("{0:0}-{1:0} C", guide["temperature_min_c"], guide["temperature_max_c"]);
                    if (guide["humidity_min_percent"] != DBNull.Value && guide["humidity_max_percent"] != DBNull.Value)
                        Humidity = string.Format("{0:0}-{1:0}%", guide["humidity_min_percent"], guide["humidity_max_percent"]);
                }
            }
        }
    }
</script>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-head">
    <h1 class="page-title">Scan Result</h1>
    <p class="page-sub">Great news - your plant looks healthy and disease-free!</p>
</div>

<div class="result-grid">
    <div class="result-visual healthy">
        <span class="big-icon"><img src="<%= ImageUrl %>" alt="<%= PlantName %>" style="width:72px; height:72px; object-fit:contain; border-radius:50%;" /></span>
        <h2><%= PlantName %></h2>
        <span class="pill">Healthy &middot; <%= Score %> confidence</span>
    </div>
    <div class="tile-grid cols-2" style="align-content:start">
        <div class="tile"><div class="tile-icon"><span class="ico">💧</span></div><div class="tile-value"><%= Watering %></div><div class="tile-label">Watering</div></div>
        <div class="tile"><div class="tile-icon"><span class="ico">☀️</span></div><div class="tile-value"><%= Sunlight %></div><div class="tile-label">Sunlight</div></div>
        <div class="tile"><div class="tile-icon"><span class="ico">🌡️</span></div><div class="tile-value"><%= Temperature %></div><div class="tile-label">Temperature</div></div>
        <div class="tile"><div class="tile-icon"><span class="ico">💦</span></div><div class="tile-value"><%= Humidity %></div><div class="tile-label">Humidity</div></div>
    </div>
</div>

<div class="info-line"><span class="ico">✅</span><span><%= Summary %></span></div>

<div class="btn-row" style="margin-top:20px;">
    <a href="ScanPlant.aspx" class="btn btn-outline">Scan Another Leaf</a>
    <a href='CareGuide.aspx?plant=<%= Server.UrlEncode(PlantName) %>' class="btn btn-primary">View Care Guide</a>
    <a href="ScanHistory.aspx" class="btn btn-soft">Scan History</a>
</div>
</asp:Content>
