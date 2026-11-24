<%@ Page Title="Disease Result" Language="C#" MasterPageFile="~/Site.Master" %>
<script runat="server">
    protected string PlantName = "Rose";
    protected string ConditionTitle = "Black Spot";
    protected string ConditionType = "Fungal infection";
    protected string Severity = "Moderate";
    protected string Symptoms = "Dark circular necrotic lesions with yellow halos (Black Spot).";
    protected string Treatment = "Remove and bin all spotted leaves. Spray copper fungicide every 7 days.";
    protected string Summary = "Fungal infection detected. Spore proliferation observed across leaf tissue.";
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

                string status = scan["health_status"] != DBNull.Value ? scan["health_status"].ToString() : "Diseased";
                Severity = status == "Needs Attention" ? "Moderate" : "High";
                ConditionTitle = status == "Needs Attention" ? "Bacterial Leaf Spot" : "Black Spot (Fungus)";

                if (scan["image_url"] != DBNull.Value)
                {
                    ImageUrl = scan["image_url"].ToString();
                }
                if (scan["symptoms"] != DBNull.Value)
                {
                    Symptoms = scan["symptoms"].ToString();
                }
                if (scan["ai_summary"] != DBNull.Value)
                {
                    Summary = scan["ai_summary"].ToString();
                }
                if (scan["treatment_advice"] != DBNull.Value)
                {
                    Treatment = scan["treatment_advice"].ToString();
                }
            }
        }
    }
</script>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-head">
    <h1 class="page-title">Scan Result</h1>
    <p class="page-sub">Diagnosis complete — foliar stress detected. Follow the treatment steps below.</p>
</div>

<div class="result-grid">
    <div class="result-visual disease">
        <span class="big-icon"><img src="<%= ImageUrl %>" alt="<%= PlantName %>" style="width:72px; height:72px; object-fit:contain; border-radius:50%;" /></span>
        <h2><%= PlantName %></h2>
        <span class="pill"><%= Severity %> &middot; Issue Identified</span>
    </div>
    <div class="card card-pad">
        <div class="diag-title">
            <span class="tile-icon" style="margin:0;background:var(--red-soft)"><span class="ico">🐛</span></span>
            <div><h3><%= ConditionTitle %></h3><span class="page-sub"><%= ConditionType %></span></div>
        </div>
        <div class="sev-meta"><span>Severity</span><strong><%= Severity %></strong></div>
        <div class="severity"><span></span></div>
        <div class="tags" style="margin-bottom:12px;">
            <span class="tag"><%= Severity %></span>
            <span class="tag">Contagious</span>
            <span class="tag tag-green">Treatable</span>
        </div>
        
        <p style="font-size:13px; margin-bottom:12px; color:var(--text); line-height:1.5;">
            <strong>AI Diagnosis:</strong> <%= Summary %>
        </p>

        <h4 style="font-size:13px; margin-bottom:8px;">Recommended Treatment Steps:</h4>
        <ul class="check-list" style="margin:0;">
            <li><span class="ico">✅</span><span><%= Treatment %></span></li>
            <li><span class="ico">✅</span><span>Remove and safely dispose of all symptomatic leaves</span></li>
            <li><span class="ico">✅</span><span>Water strictly at root base; avoid splashing foliage</span></li>
            <li><span class="ico">✅</span><span>Improve airflow and isolate from neighbouring plants</span></li>
        </ul>
    </div>
</div>

<div class="tile-grid cols-2" style="margin-top:16px;">
    <div class="tile left"><span class="tile-icon"><span class="ico">⚠️</span></span><div><div class="tile-value">Isolate Plant</div><div class="tile-label">Keep apart from healthy plants</div></div></div>
    <div class="tile left"><span class="tile-icon"><span class="ico">🕘</span></span><div><div class="tile-value">Daily Inspection</div><div class="tile-label">Monitor new leaf growth daily</div></div></div>
</div>

<div class="btn-row" style="margin-top:20px;">
    <a href="ScanPlant.aspx" class="btn btn-outline">Scan Another Leaf</a>
    <a href='CareGuide.aspx?plant=<%= Server.UrlEncode(PlantName) %>' class="btn btn-primary">View Full Care Guide</a>
    <a href="ScanHistory.aspx" class="btn btn-soft">Scan History</a>
</div>
</asp:Content>
