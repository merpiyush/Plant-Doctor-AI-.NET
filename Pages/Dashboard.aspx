<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" %>
<script runat="server">
    protected System.Data.DataTable RecentScans;
    protected System.Data.DataTable PopularPlants;

    protected void Page_Load(object sender, EventArgs e)
    {
        long userId = 1;
        if (Session["UserId"] != null)
        {
            long.TryParse(Session["UserId"].ToString(), out userId);
        }

        try
        {
            RecentScans = PlantDoctorAI.DbHelper.GetUserScans(userId);
            PopularPlants = PlantDoctorAI.DbHelper.GetPlants();
        }
        catch { }
    }
</script>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-head">
    <h1 class="page-title">Hi, <%= Session["UserName"] ?? "Arjun" %>!</h1>
    <p class="page-sub">Here is how your garden and plant health diagnostics are doing today.</p>
</div>

<div class="search-bar" style="display:flex; gap:10px;">
    <div class="input-wrap" style="flex:1;">
        <span class="input-icon"><span class="ico">🔍</span></span>
        <input type="text" id="txtDashSearch" class="pd-input has-icon" placeholder="Search plants, diseases, care tips in database..." onkeydown="if(event.key==='Enter'){window.location.href='PlantGuides.aspx?q='+encodeURIComponent(this.value);}" />
    </div>
    <button type="button" class="btn btn-primary" onclick="var q=document.getElementById('txtDashSearch').value; window.location.href='PlantGuides.aspx?q='+encodeURIComponent(q);">Search</button>
</div>

<div class="banner">
    <div>
        <h2>Scan your plant with AI</h2>
        <p>Take a photo of a leaf and get an instant health check, disease identification, and care steps saved to your MySQL database.</p>
        <a href="ScanPlant.aspx" class="btn btn-white btn-sm"><span class="ico">📷</span> Scan Now</a>
    </div>
    <div class="banner-bubble"><span class="ico ico-xl">🌱</span></div>
</div>

<div class="section-head">
    <h2 class="section-title">Popular Plants</h2>
    <a href="PlantGuides.aspx" class="section-link">View all &rsaquo;</a>
</div>

<div class="plant-grid cols-5">
    <% if (PopularPlants != null && PopularPlants.Rows.Count > 0) { 
        int pCount = 0;
        foreach (System.Data.DataRow r in PopularPlants.Rows) { 
            if (pCount++ >= 5) break;
            string pName = r["common_name"].ToString();
            string pLatin = r["scientific_name"] != DBNull.Value ? r["scientific_name"].ToString() : "";
            string pCat = r["category_name"] != DBNull.Value ? r["category_name"].ToString() : "Plant";
            string pWater = r["watering_frequency"] != DBNull.Value ? r["watering_frequency"].ToString() : "Regular";
            string pImg = r["image_url"] != DBNull.Value ? r["image_url"].ToString() : "../Assets/Images/plants/rose.svg";
    %>
        <a class="plant-card" href='PlantDetails.aspx?plant=<%= Server.UrlEncode(pName) %>'>
            <img src='<%= pImg %>' alt='<%= pName %>' />
            <div class="plant-card-body">
                <div class="plant-card-name"><%= pName %></div>
                <div class="plant-card-sub"><%= pLatin %></div>
                <div class="plant-card-meta"><%= pCat %> &middot; <%= pWater %></div>
            </div>
        </a>
    <% } } else { %>
        <a class="plant-card" href="PlantDetails.aspx?plant=Rose">
            <img src="../Assets/Images/plants/rose.svg" alt="Rose" />
            <div class="plant-card-body"><div class="plant-card-name">Rose</div><div class="plant-card-sub">Rosa rubiginosa</div><div class="plant-card-meta">Flowering &middot; Every 2-3 days</div></div>
        </a>
        <a class="plant-card" href="PlantDetails.aspx?plant=Aloe+Vera">
            <img src="../Assets/Images/plants/aloe-vera.svg" alt="Aloe Vera" />
            <div class="plant-card-body"><div class="plant-card-name">Aloe Vera</div><div class="plant-card-sub">Aloe barbadensis</div><div class="plant-card-meta">Succulents &middot; Every 2 weeks</div></div>
        </a>
    <% } %>
</div>

<div class="section-head">
    <h2 class="section-title">Recent Scans</h2>
    <a href="ScanHistory.aspx" class="section-link">Full history &rsaquo;</a>
</div>

<div class="row-list">
    <% if (RecentScans != null && RecentScans.Rows.Count > 0) { 
        int sCount = 0;
        foreach (System.Data.DataRow s in RecentScans.Rows) { 
            if (sCount++ >= 3) break;
            long sId = Convert.ToInt64(s["scan_id"]);
            string sName = s["identified_plant_name"] != DBNull.Value ? s["identified_plant_name"].ToString() : (s["uploaded_plant_name"] != DBNull.Value ? s["uploaded_plant_name"].ToString() : "Plant");
            string sStatus = s["health_status"] != DBNull.Value ? s["health_status"].ToString() : "Healthy";
            DateTime sDate = s["scanned_at"] != DBNull.Value ? Convert.ToDateTime(s["scanned_at"]) : DateTime.Now;
            string sImg = s["image_url"] != DBNull.Value ? s["image_url"].ToString() : "../Assets/Images/plants/rose.svg";
            string badgeCls = sStatus == "Healthy" ? "badge badge-healthy" : (sStatus == "Needs Attention" ? "badge badge-warning" : "badge badge-disease");
            string resUrl = sStatus == "Healthy" ? "HealthyResult.aspx?scanId=" + sId : "DiseaseResult.aspx?scanId=" + sId;
    %>
        <div class="row-card">
            <div class="row-left">
                <img class="row-thumb" src='<%= sImg %>' alt='<%= sName %>' />
                <div>
                    <div class="row-title"><%= sName %></div>
                    <div class="row-sub"><%= sDate.ToString("dd MMM, hh:mm tt") %></div>
                </div>
            </div>
            <div class="row-right">
                <span class='<%= badgeCls %>'><%= sStatus %></span>
                <a class="btn btn-outline btn-sm" href='<%= resUrl %>'>View</a>
            </div>
        </div>
    <% } } else { %>
        <div class="card card-pad" style="text-align:center; padding:20px;">
            <p style="margin:0 0 10px; color:var(--text-soft);">No recent scans found for your profile.</p>
            <a href="ScanPlant.aspx" class="btn btn-primary btn-sm">Scan a Plant Now</a>
        </div>
    <% } %>
</div>
</asp:Content>
