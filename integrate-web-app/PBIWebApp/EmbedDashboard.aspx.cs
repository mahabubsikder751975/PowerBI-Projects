
using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using System.Collections.Specialized;
using Newtonsoft.Json;
using PBIWebApp.Properties;
using Microsoft.Rest;
using Microsoft.PowerBI.Api.V2;
using Microsoft.PowerBI.Api.V2.Models;
using System.Web.Services;
using System.Web.UI.WebControls;

namespace PBIWebApp
{
    /* NOTE: This sample is to illustrate how to authenticate a Power BI web app. 
    * In a production application, you should provide appropriate exception handling and refactor authentication settings into 
    * a configuration. Authentication settings are hard-coded in the sample to make it easier to follow the flow of authentication. */
    public partial class EmbedDashboard : Page
    {
        private string baseUri = Settings.Default.PowerBiDataset;
        private static string accessToken = string.Empty;
        private static string _embedURL = string.Empty;
        private static string _reportId = string.Empty;
        private static string _reportName = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {

            //Test for AuthenticationResult
            if (Session[Utils.authResultString] != null)
            {
                //Show Power BI Panel
                signInStatus.Visible = true;
                signInButton.Visible = false;

                //Set user and token from authentication result
                userLabel.Text = Utils.authResult.UserInfo.DisplayableId;
                accessTokenTextbox.Text = Utils.authResult.AccessToken;
                accessToken = Utils.authResult.AccessToken;
            }
        }

        protected void signInButton_Click(object sender, EventArgs e)
        {
            //Redirect to Azure AD to get an authorization code
            Utils.EmbedType = "EmbedDashboard";
            var urlToRedirect = Utils.GetAuthorizationCode();
            Response.Redirect(urlToRedirect);
        }

        protected void getDashboardsButton_Click(object sender, EventArgs e)
        {
            string responseContent = string.Empty;

            //Configure dashboards request
            System.Net.WebRequest request = System.Net.WebRequest.Create($"{baseUri}groups/{Settings.Default.WorkspaceId}/dashboards") as System.Net.HttpWebRequest;
            request.Method = "GET";
            request.ContentLength = 0;
            request.Headers.Add("Authorization", $"Bearer {Utils.authResult.AccessToken}");

            //Get dashboards response from request.GetResponse()
            using (var response = request.GetResponse() as System.Net.HttpWebResponse)
            {
                //Get reader from response stream
                using (var reader = new System.IO.StreamReader(response.GetResponseStream()))
                {
                    responseContent = reader.ReadToEnd();

                    //Deserialize JSON string
                    PBIDashboards PBIDashboards = JsonConvert.DeserializeObject<PBIDashboards>(responseContent);

                    if (PBIDashboards != null)
                    {
                        var gridViewDashboards = PBIDashboards.value.Select(dashboard => new {
                            Id = dashboard.id,
                            DisplayName = dashboard.displayName,
                            EmbedUrl = dashboard.embedUrl
                        });

                        this.GridView1.DataSource = gridViewDashboards;
                        this.GridView1.DataBind();
                    }
                }
            }
        }

        [WebMethod]
        //protected string GetReport(string rptId)
        public static string GetReport(string rptId)
        {     
            var WorkspaceId = Settings.Default.WorkspaceId;
            var reportId = rptId;
            var powerBiApiUrl = Settings.Default.PowerBiApiUrl;

            using (var client = new Microsoft.PowerBI.Api.V2.PowerBIClient(new Uri(powerBiApiUrl), new TokenCredentials(accessToken, "Bearer")))
            {
               Report report = null;

                // Settings' workspace ID is not empty
                if (!string.IsNullOrEmpty(WorkspaceId))
                {
                    // Gets a report from the workspace.
                    report = GetReportFromWorkspace(client, WorkspaceId, reportId);
                }

                if (report != null)
                {
                    _embedURL = report.EmbedUrl;
                    _reportId = report.Id;
                    _reportName = report.Name;
                }

                return _embedURL;
            }
        }

        private static Report GetReportFromWorkspace(PowerBIClient client, string WorkspaceId, string reportId)
        {
            // Gets the workspace by WorkspaceId.
            var workspaces = client.Groups.GetGroups();
            var sourceWorkspace = workspaces.Value.FirstOrDefault(g => g.Id == WorkspaceId);

            // No workspace with the workspace ID was found.
            if (sourceWorkspace == null)
            {
//                errorLabel.Text = $"Workspace with id: '{WorkspaceId}' not found. Please validate the provided workspace ID.";
                return null;
            }

            Report report = null;
          
            try
            {
                // retrieve a report by the workspace ID and report ID.
                report = client.Reports.GetReportInGroup(WorkspaceId, reportId);
            }

            catch (HttpOperationException)
            {
               // errorLabel.Text = $"Report with ID: '{reportId}' not found in the workspace with ID: '{WorkspaceId}', Please check the report ID.";

            }
          

            return report;
        }      
    }
}