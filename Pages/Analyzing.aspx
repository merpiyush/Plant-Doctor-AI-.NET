<%@ Page Title="Analyzing" Language="C#" MasterPageFile="~/Site.Master" %>
<script runat="server">
    protected string TargetUrl = "HealthyResult.aspx";

    protected void Page_Load(object sender, EventArgs e)
    {
        string scanIdStr = Request.QueryString["scanId"];
        long scanId = 0;
        if (!string.IsNullOrEmpty(scanIdStr) && long.TryParse(scanIdStr, out scanId))
        {
            System.Data.DataRow scan = PlantDoctorAI.DbHelper.GetScanDetails(scanId);
            if (scan != null)
            {
                string status = scan["health_status"] != DBNull.Value ? scan["health_status"].ToString() : "Healthy";
                if (status == "Healthy")
                {
                    TargetUrl = "HealthyResult.aspx?scanId=" + scanId;
                }
                else
                {
                    TargetUrl = "DiseaseResult.aspx?scanId=" + scanId;
                }
                return;
            }
        }
        TargetUrl = "HealthyResult.aspx";
    }
</script>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="analyze-card">
    <div class="ring">
        <svg viewBox="0 0 150 150">
            <circle class="ring-bg" cx="75" cy="75" r="60" />
            <circle id="ringFill" class="ring-fill" cx="75" cy="75" r="60" />
        </svg>
        <div class="ring-text"><span id="ringPercent">0%</span><small>Analyzing</small></div>
    </div>
    <div class="steps">
        <div class="step now"><span class="step-dot">&#10003;</span> Detecting leaf</div>
        <div class="step"><span class="step-dot">&#10003;</span> Analyzing texture &amp; color</div>
        <div class="step"><span class="step-dot">&#10003;</span> Querying plant diagnostic model</div>
    </div>
    <p style="font-size:13px;opacity:.85">Almost there... our AI model is analyzing leaf tissue health against MySQL database records.</p>
</div>
</asp:Content>

<asp:Content ID="Scripts" ContentPlaceHolderID="ScriptContent" runat="server">
<script>
    var pct = 0;
    var timer = setInterval(function () {
        pct += 4;
        document.getElementById('ringFill').style.strokeDashoffset = 377 - (377 * pct / 100);
        document.getElementById('ringPercent').textContent = pct + '%';
        var steps = document.querySelectorAll('.step');
        for (var i = 0; i < steps.length; i++) {
            steps[i].className = 'step' + (pct >= (i + 1) * 33 ? ' done' : (pct >= i * 33 ? ' now' : ''));
        }
        if (pct >= 100) { 
            clearInterval(timer); 
            window.location.href = '<%= TargetUrl %>'; 
        }
    }, 60);
</script>
</asp:Content>
