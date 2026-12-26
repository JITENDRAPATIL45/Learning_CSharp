using System;
using System.Web.UI;
using System.Xml.Linq;

namespace MyFirstWebForm
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Runs every time the page loads or posts back
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string userName = txtName.Text.Trim();

            if (!string.IsNullOrEmpty(userName))
            {
                lblResult.Text = $"Hello, {userName}! Welcome to ASP.NET Web Forms.";
            }
            else
            {
                lblResult.Text = "Please enter your name first.";
            }
        }
    }
}
