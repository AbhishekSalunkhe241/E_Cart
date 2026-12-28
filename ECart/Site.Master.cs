
using System;
using System.Web;
using System.Web.UI;

namespace ECart
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isAdmin = Session["ADMIN_ID"] != null;
            bool isCustomer = Session["USER_ID"] != null;

            if (isAdmin)
            {
                phCustomerMenu.Visible = false;
                phCustomerActions.Visible = false;
                phAdminActions.Visible = true;

                footerSection.Visible = false;

                lblAdminWelcome.Text = HttpUtility.HtmlEncode(
                    Convert.ToString(Session["FULL_NAME"])
                );
            }
            else
            {
                phCustomerMenu.Visible = true;
                phCustomerActions.Visible = true;
                phAdminActions.Visible = false;

                footerSection.Visible = true;

                phGuest.Visible = !isCustomer;
                phUser.Visible = isCustomer;

                if (isCustomer)
                {
                    lblWelcome.Text = HttpUtility.HtmlEncode(
                        Convert.ToString(Session["FULL_NAME"])
                    );
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
