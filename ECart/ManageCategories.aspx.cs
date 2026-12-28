
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class ManageCategories : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ADMIN_ID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblMessage.Text = "";
                LoadCategories();
            }
        }

        // Load all categories.
        private void LoadCategories()
        {
            using (OracleConnection con = DBConnection.GetConnection())
            {
                string query = @"
                    SELECT CATEGORY_ID, CATEGORY_NAME, DESCRIPTION
                    FROM EC_CATEGORIES
                    ORDER BY CATEGORY_ID";

                using (OracleDataAdapter da =
                    new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvCategories.DataSource = dt;
                    gvCategories.DataBind();
                }
            }
        }

        // Add new category.
        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            string categoryName = txtCategoryName.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                ShowMessage("Please enter a category name.", false);
                return;
            }

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                using (OracleTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Prevent simultaneous category ID generation conflicts.
                        using (OracleCommand lockCmd = new OracleCommand(
                            "LOCK TABLE EC_CATEGORIES IN EXCLUSIVE MODE", con))
                        {
                            lockCmd.Transaction = transaction;
                            lockCmd.ExecuteNonQuery();
                        }

                        // Check duplicate category name.
                        string checkQuery = @"
                            SELECT COUNT(*)
                            FROM EC_CATEGORIES
                            WHERE LOWER(CATEGORY_NAME) = LOWER(:categoryName)";

                        using (OracleCommand cmd =
                            new OracleCommand(checkQuery, con))
                        {
                            cmd.Transaction = transaction;

                            cmd.Parameters.Add(
                                "categoryName",
                                OracleDbType.Varchar2).Value = categoryName;

                            int count = Convert.ToInt32(
                                cmd.ExecuteScalar());

                            if (count > 0)
                            {
                                transaction.Rollback();

                                ShowMessage(
                                    "This category already exists.", false);
                                return;
                            }
                        }

                        // Generate next category ID.
                        int categoryId;

                        string idQuery = @"
                            SELECT NVL(MAX(CATEGORY_ID), 0) + 1
                            FROM EC_CATEGORIES";

                        using (OracleCommand cmd =
                            new OracleCommand(idQuery, con))
                        {
                            cmd.Transaction = transaction;

                            categoryId = Convert.ToInt32(
                                cmd.ExecuteScalar());
                        }

                        // Insert category.
                        string insertQuery = @"
                            INSERT INTO EC_CATEGORIES
                            (
                                CATEGORY_ID,
                                CATEGORY_NAME,
                                DESCRIPTION,
                                CREATED_AT
                            )
                            VALUES
                            (
                                :categoryId,
                                :categoryName,
                                :description,
                                CURRENT_TIMESTAMP
                            )";

                        using (OracleCommand cmd =
                            new OracleCommand(insertQuery, con))
                        {
                            cmd.Transaction = transaction;
                            cmd.BindByName = true;

                            cmd.Parameters.Add(
                                "categoryId",
                                OracleDbType.Int32).Value = categoryId;

                            cmd.Parameters.Add(
                                "categoryName",
                                OracleDbType.Varchar2).Value = categoryName;

                            cmd.Parameters.Add(
                                "description",
                                OracleDbType.Varchar2).Value =
                                string.IsNullOrWhiteSpace(description)
                                    ? (object)DBNull.Value
                                    : description;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        txtCategoryName.Text = "";
                        txtDescription.Text = "";

                        LoadCategories();

                        ShowMessage(
                            "Category added successfully.", true);
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Ignore rollback errors.
                        }

                        ShowMessage(
                            "Unable to add category. Please check the database and try again.",
                            false);
                    }
                }
            }
        }

        // Enter edit mode.
        protected void gvCategories_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvCategories.EditIndex = e.NewEditIndex;
            LoadCategories();
        }

        // Cancel editing.
        protected void gvCategories_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvCategories.EditIndex = -1;
            LoadCategories();
        }

        // Update category.
        protected void gvCategories_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            int categoryId = Convert.ToInt32(
                gvCategories.DataKeys[e.RowIndex].Value);

            GridViewRow row = gvCategories.Rows[e.RowIndex];

            TextBox txtName =
                row.Cells[1].Controls[0] as TextBox;

            TextBox txtDescription =
                row.Cells[2].Controls[0] as TextBox;

            if (txtName == null ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowMessage(
                    "Category name cannot be empty.", false);
                return;
            }

            string categoryName = txtName.Text.Trim();

            string description = txtDescription == null
                ? ""
                : txtDescription.Text.Trim();

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                // Check duplicate category name.
                string duplicateQuery = @"
                    SELECT COUNT(*)
                    FROM EC_CATEGORIES
                    WHERE LOWER(CATEGORY_NAME) = LOWER(:categoryName)
                    AND CATEGORY_ID <> :categoryId";

                using (OracleCommand cmd =
                    new OracleCommand(duplicateQuery, con))
                {
                    cmd.Parameters.Add(
                        "categoryName",
                        OracleDbType.Varchar2).Value = categoryName;

                    cmd.Parameters.Add(
                        "categoryId",
                        OracleDbType.Int32).Value = categoryId;

                    int count = Convert.ToInt32(
                        cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        ShowMessage(
                            "Another category already uses this name.",
                            false);
                        return;
                    }
                }

                // Update category.
                string updateQuery = @"
                    UPDATE EC_CATEGORIES
                    SET CATEGORY_NAME = :categoryName,
                        DESCRIPTION = :description
                    WHERE CATEGORY_ID = :categoryId";

                using (OracleCommand cmd =
                    new OracleCommand(updateQuery, con))
                {
                    cmd.Parameters.Add(
                        "categoryName",
                        OracleDbType.Varchar2).Value = categoryName;

                    cmd.Parameters.Add(
                        "description",
                        OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(description)
                            ? (object)DBNull.Value
                            : description;

                    cmd.Parameters.Add(
                        "categoryId",
                        OracleDbType.Int32).Value = categoryId;

                    cmd.ExecuteNonQuery();
                }
            }

            gvCategories.EditIndex = -1;

            LoadCategories();

            ShowMessage(
                "Category updated successfully.", true);
        }

        // Delete category only if no products are linked.
        protected void gvCategories_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            int categoryId = Convert.ToInt32(
                gvCategories.DataKeys[e.RowIndex].Value);

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                // Check whether products are linked.
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM EC_PRODUCTS
                    WHERE CATEGORY_ID = :categoryId";

                using (OracleCommand cmd =
                    new OracleCommand(checkQuery, con))
                {
                    cmd.Parameters.Add(
                        "categoryId",
                        OracleDbType.Int32).Value = categoryId;

                    int productCount = Convert.ToInt32(
                        cmd.ExecuteScalar());

                    if (productCount > 0)
                    {
                        ShowMessage(
                            "This category cannot be deleted because products are linked to it.",
                            false);

                        return;
                    }
                }

                // Delete category.
                string deleteQuery = @"
                    DELETE FROM EC_CATEGORIES
                    WHERE CATEGORY_ID = :categoryId";

                using (OracleCommand cmd =
                    new OracleCommand(deleteQuery, con))
                {
                    cmd.Parameters.Add(
                        "categoryId",
                        OracleDbType.Int32).Value = categoryId;

                    cmd.ExecuteNonQuery();
                }
            }

            LoadCategories();

            ShowMessage(
                "Category deleted successfully.", true);
        }

        // Display toast notification without full-page refresh.
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            string title = success ? "Success" : "Error";
            string type = success ? "success" : "error";

            string script =
                "showManageCategoryToast('" +
                title + "', '" + type + "');";

            ScriptManager.RegisterStartupScript(
                upManageCategories,
                upManageCategories.GetType(),
                "ManageCategoryToast_" +
                    Guid.NewGuid().ToString("N"),
                script,
                true);
        }
    }
}
