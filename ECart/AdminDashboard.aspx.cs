
using System;
using System.Web.UI;

namespace ECart
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ADMIN_ID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
        }
    }
}
