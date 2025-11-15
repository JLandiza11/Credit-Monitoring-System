using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlServerCe;
using System.Windows.Forms;
using System.IO;
using System.Data;
using System.Drawing;

namespace RVM_CMS
{
    class DBconn
    {
        private static string strcon =
            ConfigurationManager.ConnectionStrings["MyConstring"].ConnectionString;

        public static string ConnectMe
        {
            get { return strcon; }
            set { strcon = value; }
        }
    }

    public class Database
    {
        public SqlCeConnection Connection { get; private set; }

        public Database()
        {
            string connStr = DBconn.ConnectMe;
            Connection = new SqlCeConnection(connStr);
        }
    }

    
    class Classification
    {
        private Database db = new Database();

        public bool InsertClass(Entities data)
        {
            try
            {
                db.Connection.Open();

                if (string.IsNullOrWhiteSpace(data.Name))
                {
                    MessageBox.Show("Please insert proper data for the Category.", "Incorrect Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string sql = "INSERT INTO Classification_tb (c_Name) VALUES (@name)";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    //cmd.Parameters.AddWithValue("@id", data.ID);
                    cmd.Parameters.AddWithValue("@name", data.Name);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Insert Error: " + ex.Message);

                  
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void LoadClass(DataGridView dgv)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"SELECT c_ID, c_Name
                        FROM Classification_tb
                        ORDER BY c_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["c_ID"].ToString(),
                                dr["c_Name"].ToString()
                            );
                        }
                        dr.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool UpdateClass(string id, Entities E)
        {
            try
            {
                db.Connection.Open();
                string sql = "UPDATE Classification_tb SET c_Name=@name WHERE c_ID = @id";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", E.ID);
                    cmd.Parameters.AddWithValue("@name", E.Name);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No record found to update. Please check the Class ID.",
                                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool DeleteClass(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Invalid ID. Cannot delete.");
                return false;
            }

            try
            {
                db.Connection.Open();
                string sql = "DELETE FROM Classification_tb WHERE c_ID = @id"; // fixed here

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No record found to delete.");
                        return false;
                    }

                    MessageBox.Show("Record deleted successfully.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public List<Tuple<string, string>> GetClassifications()
        {
            List<Tuple<string, string>> classifications = new List<Tuple<string, string>>();
            try
            {
                db.Connection.Open();

                string sql = "SELECT c_ID, c_Name FROM Classification_tb ORDER BY c_Name DESC";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string id = dr["c_ID"].ToString();
                            string name = dr["c_Name"].ToString();
                            classifications.Add(new Tuple<string, string>(id, name));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load classification error: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }

            return classifications;
        }

        public List<Category> GetActiveCategories()
        {
            List<Category> categories = new List<Category>();

            try
            {
                db.Connection.Open();

                string query = "SELECT c_ID, c_Name FROM Classification_tb";
                using (SqlCeCommand cmd = new SqlCeCommand(query, db.Connection))
                {
                    using (SqlCeDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                           // MessageBox.Show("loading Classification: ");
                            categories.Add(new Category
                            {
                                ID = reader["c_ID"].ToString(),
                                Name = reader["c_Name"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Classification: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }

            return categories;
        }

    }

    class Role
    {
        private Database db = new Database();

        public bool InsertRole(Entities data)
        {
            try
            {
                db.Connection.Open();

                if (string.IsNullOrWhiteSpace(data.Name))
                {
                    MessageBox.Show("Please insert proper data for the Category.", "Incorrect Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Insert new record
                string sql = "INSERT INTO Role_tb (r_Name) VALUES (@name)";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@name", data.Name);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Insert Error: " + ex.Message);


                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void LoadRole(DataGridView dgv)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"SELECT r_ID, r_Name
                        FROM Role_tb
                        ORDER BY r_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["r_ID"].ToString(),
                                dr["r_Name"].ToString()
                            );
                        }
                        dr.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool UpdateRole(string id, Entities E)
        {
            try
            {
                db.Connection.Open();
                string sql = "UPDATE Role_tb SET r_Name=@name WHERE r_ID = @id";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", E.ID);
                    cmd.Parameters.AddWithValue("@name", E.Name);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No record found to update. Please check the Role ID.",
                                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool DeleteRole(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Invalid ID. Cannot delete.");
                return false;
            }

            try
            {
                db.Connection.Open();
                string sql = "DELETE FROM Role_tb WHERE r_ID = @id"; // fixed here

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No record found to delete.");
                        return false;
                    }

                    MessageBox.Show("Record deleted successfully.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public List<role> GetActiveRoles()
        {
            List<role> roles = new List<role>();

            try
            {
                db.Connection.Open();

                string query = "SELECT r_ID, r_Name FROM Role_tb";

                using (SqlCeCommand cmd = new SqlCeCommand(query, db.Connection))
                {
                    using (SqlCeDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(new role
                            {
                                ID = reader["r_ID"].ToString(),
                                Name = reader["r_Name"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Roles: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }

            return roles;
        }
    }

    class Department
    {
        private Database db = new Database();

        public bool InsertDepartment(Entities data)
        {
            try
            {
                db.Connection.Open();

                if (string.IsNullOrWhiteSpace(data.Name))
                {
                    MessageBox.Show("Please insert proper data for the Department.", "Incorrect Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Insert new record
                string sql = "INSERT INTO Department_tb (d_ID,d_Name) VALUES (@id,@name)";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", data.Name);
                    cmd.Parameters.AddWithValue("@name", data.Name);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Insert Error: " + ex.Message);


                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void LoadDepartment(DataGridView dgv)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"SELECT d_ID, d_Name
                        FROM Department_tb
                        ORDER BY d_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["d_ID"].ToString(),
                                dr["d_Name"].ToString()
                            );
                        }
                        dr.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool UpdateDepartment(string id, Entities E)
        {
            try
            {
                db.Connection.Open();
                string sql = "UPDATE Department_tb SET d_Name=@name WHERE d_ID = @id";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", E.ID);
                    cmd.Parameters.AddWithValue("@name", E.Name);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No record found to update. Please check the Role ID.",
                                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool DeleteDepartment(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Invalid ID. Cannot delete.");
                return false;
            }

            try
            {
                db.Connection.Open();
                string sql = "DELETE FROM Department_tb WHERE d_ID = @id"; // fixed here

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No record found to delete.");
                        return false;
                    }

                    MessageBox.Show("Record deleted successfully.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public List<Dept> GetActiveCategories()
        {
            List<Dept> categories = new List<Dept>();

            try
            {
                db.Connection.Open();

                string query = "SELECT d_ID, d_Name FROM Department_tb";
                using (SqlCeCommand cmd = new SqlCeCommand(query, db.Connection))
                {
                    using (SqlCeDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // MessageBox.Show("loading Classification: ");
                            categories.Add(new Dept
                            {
                                ID = reader["d_ID"].ToString(),
                                Name = reader["d_Name"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Classification: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }

            return categories;
        }

    }

    class Product
    {
        private Database db = new Database();

        public bool InsertProduct(Item data)
        {
            try
            {
                db.Connection.Open();
               
                // Basic validation
                if (string.IsNullOrWhiteSpace(data.Name) ||
                    string.IsNullOrWhiteSpace(data.Category))
                {
                    MessageBox.Show("Please fill in all required fields before saving.",
                        "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Insert new product record
                string sql = @"INSERT INTO Item_Display_tb 
                        (i_Name, c_ID, i_Stocks, i_Price, i_Purchased_at, i_IMG,i_Desc) 
                       VALUES 
                        (@name, @cid, @stocks, @price, @purchased, @img,@description)";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    //cmd.Parameters.AddWithValue("@id", data.ID);
                    cmd.Parameters.AddWithValue("@name", data.Name);
                    cmd.Parameters.AddWithValue("@cid", data.c_ID);
                    cmd.Parameters.AddWithValue("@stocks", data.Stocks);
                    cmd.Parameters.AddWithValue("@price", data.Price);
                    cmd.Parameters.AddWithValue("@purchased", data.Purchased_At);
                    cmd.Parameters.AddWithValue("@description", data.Description);
                    cmd.Parameters.AddWithValue("@img", data.ImgPath);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Product inserted successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void LoadProduct(DataGridView dgv)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"
            SELECT 
                i.i_ID,
                i.i_Name,
                c.c_ID,
                c.c_Name AS Category,
                i.i_Stocks,
                i.i_Price,
                i.i_IMG,
                i_Desc
            FROM Item_Display_tb AS i
            LEFT JOIN Classification_tb AS c
                ON i.c_ID = c.c_ID
            ORDER BY i.i_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["i_ID"].ToString(),
                                dr["i_Name"].ToString(),
                                dr["c_ID"].ToString(),
                                dr["Category"].ToString(),// from Classification
                                dr["i_Stocks"].ToString(),
                                dr["i_Price"].ToString(),
                                dr["i_IMG"].ToString(),
                                dr["i_Desc"].ToString()
                            );
                        }
                        dr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool UpdateProduct(string id, Item data)
        {
            try
            {
                db.Connection.Open();

                // Basic validation
                if (string.IsNullOrWhiteSpace(data.Name) ||
                    string.IsNullOrWhiteSpace(data.Category))
                {
                    MessageBox.Show("Please fill in all required fields before updating.",
                        "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Update query
                string sql = @"UPDATE Item_Display_tb 
                       SET 
                           i_Name = @name,
                           c_ID = @cid,
                           i_Stocks = @stocks,
                           i_Price = @price,
                           i_Purchased_at = @purchased,
                           i_IMG = @img,
                           i_Desc = @description
                       WHERE i_ID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", data.Name);
                    cmd.Parameters.AddWithValue("@cid", data.c_ID);
                    cmd.Parameters.AddWithValue("@stocks", data.Stocks);
                    cmd.Parameters.AddWithValue("@price", data.Price);
                    cmd.Parameters.AddWithValue("@purchased", data.Purchased_At);
                    cmd.Parameters.AddWithValue("@description", data.Description);
                    cmd.Parameters.AddWithValue("@img", data.ImgPath);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No product found to update. Please check the Product ID.",
                                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                MessageBox.Show("Product updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool DeleteProduct(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Invalid ID. Cannot delete.",
                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                db.Connection.Open();

                string sql = "DELETE FROM Item_Display_tb WHERE i_ID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No product found to delete.",
                            "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    MessageBox.Show("Product deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void SearchProduct(DataGridView dgv, string keyword)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"
            SELECT 
                i.i_ID,
                i.i_Name,
                c.c_ID,
                c.c_Name AS Category,
                i.i_Stocks,
                i.i_Price,
                i.i_IMG,
                i.i_Desc
            FROM Item_Display_tb AS i
            LEFT JOIN Classification_tb AS c
                ON i.c_ID = c.c_ID
            WHERE 1 = 1"; // ✅ base filter

                List<string> conditions = new List<string>();
                List<SqlCeParameter> parameters = new List<SqlCeParameter>();

                if (!string.IsNullOrEmpty(keyword))
                {
                    conditions.Add("i.i_Name LIKE @keyword");
                    parameters.Add(new SqlCeParameter("@keyword", "%" + keyword + "%"));
                }

                if (conditions.Count > 0)
                    sql += " AND " + string.Join(" AND ", conditions.ToArray());

                sql += " ORDER BY i.i_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    if (parameters.Count > 0)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();

                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["i_ID"].ToString(),
                                dr["i_Name"].ToString(),
                                dr["c_ID"].ToString(),
                                dr["Category"].ToString(),
                                dr["i_Stocks"].ToString(),
                                dr["i_Price"].ToString(),
                                dr["i_IMG"].ToString(),
                                dr["i_Desc"].ToString()
                            );
                        }

                        dr.Close();
                    }
                }

                // ✅ If no record found
                if (i == 0)
                {
                    dgv.Rows.Clear();
                    int rowIndex = dgv.Rows.Add("", "", "No Record Found", "", "", "", "","","");
                    DataGridViewRow row = dgv.Rows[rowIndex];
                    row.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    row.DefaultCellStyle.Font = new Font(dgv.Font.FontFamily, 14, FontStyle.Bold);
                    row.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public List<Item> GetProductsByCategory(string c_ID)
        {
            List<Item> products = new List<Item>();

            try
            {
                db.Connection.Open();
                string sql = @"SELECT 
                        i.i_ID,
                        i.i_Name, 
                        c.c_ID,
                        c.c_Name AS Category, 
                        i.i_Desc, 
                        i.i_Price, 
                        i.i_IMG,
                        i.i_Stocks
                    FROM Item_Display_tb AS i
                    LEFT JOIN Classification_tb AS c 
                    ON i.c_ID = c.c_ID
                    WHERE c.c_ID = @c_ID AND i.i_Stocks > 0";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@c_ID", c_ID);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            products.Add(new Item
                            {
                                iID = Convert.ToInt32(dr["i_ID"]),
                                c_ID = dr["c_ID"].ToString(),
                                Category = dr["Category"].ToString(),
                                Name = dr["i_Name"].ToString(),
                                Description = dr["i_Desc"].ToString(),
                                Price = Convert.ToDouble(dr["i_Price"]),
                                ImgPath = dr["i_IMG"].ToString(),
                                Stocks = Convert.ToInt32(dr["i_Stocks"]) // ✅ add this
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products by category: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }

            return products;
        }

        public List<Item> GetAllProducts()
        {
            List<Item> products = new List<Item>();

            try
            {
                db.Connection.Open();
                string sql = @"SELECT
                        i.i_ID, 
                        i.i_Name, 
                        c.c_ID,
                        c.c_Name AS Category, 
                        i.i_Desc, 
                        i.i_Price, 
                        i.i_IMG,
                        i.i_Stocks
                    FROM Item_Display_tb AS i
                    LEFT JOIN Classification_tb AS c 
                    ON i.c_ID = c.c_ID
                    WHERE i.i_Stocks > 0";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            products.Add(new Item
                            {
                                iID = Convert.ToInt32(dr["i_ID"]),
                                c_ID = dr["c_ID"].ToString(),
                                Category = dr["Category"].ToString(),
                                Name = dr["i_Name"].ToString(),
                                Description = dr["i_Desc"].ToString(),
                                Price = Convert.ToDouble(dr["i_Price"]),
                                ImgPath = dr["i_IMG"].ToString(),
                                Stocks = Convert.ToInt32(dr["i_Stocks"]) // ✅ add this
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading all products: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }

            return products;
        }
    }

    class Transaction
    {
        private Database db = new Database();

        public bool InsertTransaction(int pID, int iID, int qty, decimal amount, DateTime createdAt)
        {
            bool isSuccess = false;
            string finalMessage = "";
            string finalTitle = "";
            MessageBoxIcon finalIcon = MessageBoxIcon.Information;

            try
            {
                db.Connection.Open();

                // Step 1: Get item name and stock
                string itemName = "";
                int availableStock = 0;

                string checkSql = "SELECT i_Name, i_Stocks FROM Item_Display_tb WHERE i_ID = @iID";
                using (SqlCeCommand cmd = new SqlCeCommand(checkSql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@iID", iID);
                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            itemName = dr["i_Name"].ToString();
                            availableStock = Convert.ToInt32(dr["i_Stocks"]);
                        }
                        else
                        {
                            finalMessage = "Item not found in database.";
                            finalTitle = "Error";
                            finalIcon = MessageBoxIcon.Error;
                            return false;
                        }
                    }
                }

                // Step 2: Validate stock
                if (availableStock <= 0)
                {
                    finalMessage = "The item '" + itemName + "' is currently out of stock.";
                    finalTitle = "Out of Stock";
                    finalIcon = MessageBoxIcon.Warning;
                    return false;
                }

                // Step 3: Handle insufficient stock
                if (qty > availableStock)
                {
                    DialogResult res = MessageBox.Show(
                        "Only " + availableStock + " item(s) of '" + itemName + "' are available.\n" +
                        "Do you want to buy all remaining stocks?",
                        "Insufficient Stock",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (res == DialogResult.No)
                    {
                        finalMessage = "Transaction cancelled for '" + itemName + "'.\n" +
                                       "You may adjust or remove it from the cart.";
                        finalTitle = "Transaction Cancelled";
                        finalIcon = MessageBoxIcon.Information;
                        return false;
                    }

                    // User agrees to buy remaining
                    amount = (amount / qty) * availableStock;
                    qty = availableStock;
                }

                // Step 4: Insert transaction
                string insertSql = "INSERT INTO Canteen_Transcation_tb " +
                                   "(p_ID, i_ID, t_Qty, t_Amount, t_Created_At) " +
                                   "VALUES (@pid, @iid, @qty, @amount, @createdAt)";

                using (SqlCeCommand insertCmd = new SqlCeCommand(insertSql, db.Connection))
                {
                    insertCmd.Parameters.AddWithValue("@pid", pID);
                    insertCmd.Parameters.AddWithValue("@iid", iID);
                    insertCmd.Parameters.AddWithValue("@qty", qty);
                    insertCmd.Parameters.AddWithValue("@amount", amount);
                    insertCmd.Parameters.AddWithValue("@createdAt", createdAt);
                    insertCmd.ExecuteNonQuery();
                }

                // Step 5: Update stock
                int newStock = availableStock - qty;
                string updateSql = "UPDATE Item_Display_tb SET i_Stocks = @newStock WHERE i_ID = @iID";
                using (SqlCeCommand updateCmd = new SqlCeCommand(updateSql, db.Connection))
                {
                    updateCmd.Parameters.AddWithValue("@newStock", newStock);
                    updateCmd.Parameters.AddWithValue("@iID", iID);
                    updateCmd.ExecuteNonQuery();
                }

                // Success message
                isSuccess = true;
                finalMessage = "Transaction for '" + itemName + "' completed successfully!";
                finalTitle = "Success";
                finalIcon = MessageBoxIcon.Information;
            }
            catch (Exception ex)
            {
                finalMessage = "Insert Transaction Error: " + ex.Message;
                finalTitle = "Database Error";
                finalIcon = MessageBoxIcon.Error;
            }
            finally
            {
                db.Connection.Close();
                // Always show one final message
                MessageBox.Show(finalMessage, finalTitle, MessageBoxButtons.OK, finalIcon);
            }

            return isSuccess;
        }
        public void LoadReport(DataGridView dgv, DateTime date1, DateTime date2)
        {
            try
            {
                db.Connection.Open();

                string sql = @"
            SELECT 
                t.t_ID,
                t.p_ID,
                p.p_FName, p.p_MName, p.p_LName,
                i.i_Name,
                c.c_Name AS Category,
                t.t_Qty,
                t.t_Amount,
                t.t_Created_At
            FROM 
                Canteen_Transcation_tb t
            INNER JOIN 
                Personnel_tb p ON t.p_ID = p.p_ID
            INNER JOIN 
                Item_Display_tb i ON t.i_ID = i.i_ID
            LEFT JOIN
                Classification_tb c ON i.c_ID = c.c_ID
            WHERE 
                t.t_Created_At >= @date1 AND t.t_Created_At < @date2
            ORDER BY 
                t.t_Created_At ASC
        ";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@date1", date1);
                    cmd.Parameters.AddWithValue("@date2", date2);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        // Group by personnel
                        Dictionary<string, List<Dictionary<string, object>>> grouped = new Dictionary<string, List<Dictionary<string, object>>>();

                        while (dr.Read())
                        {
                            string personnelID = dr["p_ID"].ToString();

                            if (!grouped.ContainsKey(personnelID))
                                grouped[personnelID] = new List<Dictionary<string, object>>();

                            decimal qty = Convert.ToDecimal(dr["t_Qty"]);
                            decimal amount = Convert.ToDecimal(dr["t_Amount"]);
                            decimal totalPerItem = qty * amount;

                            Dictionary<string, object> record = new Dictionary<string, object>();
                            record["TransactionID"] = dr["t_ID"].ToString();
                            record["Fullname"] = (dr["p_FName"].ToString() + " " + dr["p_MName"].ToString() + " " + dr["p_LName"].ToString()).Trim();
                            record["ItemName"] = dr["i_Name"].ToString();
                            record["Category"] = dr["Category"] != DBNull.Value ? dr["Category"].ToString() : "Uncategorized";
                            record["Qty"] = qty;
                            record["TotalPerItem"] = totalPerItem;

                            grouped[personnelID].Add(record);
                        }

                        dgv.Rows.Clear();
                        int i = 0;

                        foreach (KeyValuePair<string, List<Dictionary<string, object>>> personnelGroup in grouped)
                        {
                            List<Dictionary<string, object>> records = personnelGroup.Value;
                            if (records.Count == 0) continue;

                            // Summaries
                            Dictionary<string, decimal> itemSummary = new Dictionary<string, decimal>();
                            Dictionary<string, decimal> categorySummary = new Dictionary<string, decimal>(); // <-- NEW
                            List<string> transactionIDs = new List<string>();
                            decimal total = 0;

                            foreach (Dictionary<string, object> r in records)
                            {
                                string itemName = r["ItemName"].ToString();
                                string category = r["Category"].ToString();
                                decimal qty = Convert.ToDecimal(r["Qty"]);
                                decimal totalPerItem = Convert.ToDecimal(r["TotalPerItem"]);

                                // Summarize items
                                if (!itemSummary.ContainsKey(itemName))
                                    itemSummary[itemName] = 0;
                                itemSummary[itemName] += qty;

                                // Summarize categories (NEW)
                                if (!categorySummary.ContainsKey(category))
                                    categorySummary[category] = 0;
                                categorySummary[category] += qty;

                                // Total
                                total += totalPerItem;

                                transactionIDs.Add(r["TransactionID"].ToString());
                            }

                            // Build item list
                            List<string> items = new List<string>();
                            foreach (var kvp in itemSummary)
                                items.Add(kvp.Value.ToString("0") + "-" + kvp.Key);

                            // Build category list like: Snacks - 6, Drinks - 3
                            List<string> categoryList = new List<string>();
                            foreach (var kvp in categorySummary)
                                categoryList.Add(kvp.Key + " - " + kvp.Value.ToString("0"));

                            string personnelID = personnelGroup.Key;
                            string fullname = records[0]["Fullname"].ToString();
                            i++;

                            dgv.Rows.Add(
                                i,
                                date1.ToString("yyyy-MM-dd") + " → " + date2.ToString("yyyy-MM-dd"),
                                string.Join(", ", transactionIDs.ToArray()),
                                personnelID,
                                fullname,
                                string.Join(", ", items.ToArray()),           // consolidated items
                                total.ToString("N2"),
                                string.Join(", ", categoryList.ToArray())     // <-- NOW CATEGORY SUMMARY!
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Report Error: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public Dictionary<string, int> CountCategoryItemTable(DateTime date1, DateTime date2)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            try
            {
                db.Connection.Open();

                string sql = @"
                    SELECT 
                        ISNULL(c.c_Name, 'Uncategorized') AS Category,
                        SUM(t.t_Qty) AS TotalQty
                    FROM 
                        Canteen_Transcation_tb t
                    INNER JOIN 
                        Item_Display_tb i ON t.i_ID = i.i_ID
                    LEFT JOIN
                        Classification_tb c ON i.c_ID = c.c_ID
                    WHERE 
                        t.t_Created_At >= @date1
                        AND t.t_Created_At < @date2
                    GROUP BY 
                        ISNULL(c.c_Name, 'Uncategorized')
                    ORDER BY 
                        Category ASC
                ";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@date1", date1.Date);
                    cmd.Parameters.AddWithValue("@date2", date2.Date);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string category = dr["Category"].ToString();
                            int qty = Convert.ToInt32(dr["TotalQty"]);

                            result.Add(category, qty);
                        }
                    }
                }
            }
            catch { }
            finally { db.Connection.Close(); }

            return result;
        }


//        public List<ReportRow> LoadReport(DateTime date1, DateTime date2)
//        {
//            List<ReportRow> reportRows = new List<ReportRow>();

//            try
//            {
//                db.Connection.Open();

//                string sql = @"
//                    SELECT 
//                        t.t_ID,
//                        t.p_ID,
//                        p.p_FName, p.p_MName, p.p_LName,
//                        i.i_Name,
//                        t.t_Qty,
//                        t.t_Amount,
//                        t.t_Created_At
//                    FROM 
//                        Canteen_Transcation_tb t
//                    INNER JOIN 
//                        Personnel_tb p ON t.p_ID = p.p_ID
//                    INNER JOIN 
//                        Item_Display_tb i ON t.i_ID = i.i_ID
//                    WHERE 
//                        t.t_Created_At >= @date1 AND t.t_Created_At < @date2
//                    ORDER BY 
//                        t.t_Created_At ASC
//                ";

//                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
//                {
//                    cmd.Parameters.AddWithValue("@date1", date1);
//                    cmd.Parameters.AddWithValue("@date2", date2);

//                    using (SqlCeDataReader dr = cmd.ExecuteReader())
//                    {
//                        // Group by personnel
//                        Dictionary<string, List<ReportRow>> grouped = new Dictionary<string, List<ReportRow>>();

//                        while (dr.Read())
//                        {
//                            string personnelID = dr["p_ID"].ToString();

//                            decimal qty = Convert.ToDecimal(dr["t_Qty"]);
//                            decimal amount = Convert.ToDecimal(dr["t_Amount"]);

//                            ReportRow record = new ReportRow
//                            {
//                                TransactionID = dr["t_ID"].ToString(),
//                                PersonnelID = personnelID,
//                                Fullname = (dr["p_FName"] + " " + dr["p_MName"] + " " + dr["p_LName"]).ToString().Trim(),
//                                ItemName = dr["i_Name"].ToString(),
//                                Qty = qty,
//                                TotalPerItem = amount
//                            };

//                            if (!grouped.ContainsKey(personnelID))
//                                grouped[personnelID] = new List<ReportRow>();

//                            grouped[personnelID].Add(record);
//                        }

//                        // Consolidate data per personnel
//                        int i = 0;
//                        foreach (var personnelGroup in grouped)
//                        {
//                            List<ReportRow> records = personnelGroup.Value;
//                            if (records.Count == 0) continue;

//                            // Sum qty per item and collect Transaction IDs
//                            Dictionary<string, decimal> itemSummary = new Dictionary<string, decimal>();
//                            List<string> transactionIDs = new List<string>();
//                            decimal total = 0;

//                            foreach (var r in records)
//                            {
//                                if (!itemSummary.ContainsKey(r.ItemName))
//                                    itemSummary[r.ItemName] = 0;

//                                itemSummary[r.ItemName] += r.Qty;
//                                total += r.TotalPerItem;
//                                transactionIDs.Add(r.TransactionID);
//                            }

//                            List<string> itemsList = new List<string>();
//                            foreach (var kvp in itemSummary)
//                                itemsList.Add(kvp.Value.ToString("0") + "-" + kvp.Key);

//                            i++;
//                            reportRows.Add(new ReportRow
//                            {
//                                No = i,
//                                TransactionID = string.Join(", ", transactionIDs),
//                                PersonnelID = personnelGroup.Key,
//                                Fullname = records[0].Fullname,
//                                ItemName = string.Join(", ", itemsList),
//                                Total = total
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Load Report Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                db.Connection.Close();
//            }

//            return reportRows;
//        }

        public void SaveCombinedExport(string combinedOrderIDs, decimal Total)
        {
            try
            {
                db.Connection.Open();
                string sql = "INSERT INTO Final_Report_tb (t_ID, f_Exported_At,f_Amount) VALUES (@tID, @exportedAt,@Total)";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@tID", combinedOrderIDs);
                    cmd.Parameters.AddWithValue("@exportedAt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Total", Total);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving final report: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void LoadFinalReportLogs(DataGridView dgv)
        {
            try
            {
                db.Connection.Open();

                // We already have f_Amount stored, so no need to recalculate
                string sql = "SELECT f_ID, t_ID, f_Exported_At, f_Amount FROM Final_Report_tb ORDER BY f_Exported_At ASC";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        int no = 1;

                        while (dr.Read())
                        {
                            string tIDs = dr["t_ID"].ToString();
                            string ID = dr["f_ID"].ToString();
                            DateTime exportedAt = Convert.ToDateTime(dr["f_Exported_At"]);
                            decimal totalAmount = dr["f_Amount"] != DBNull.Value ? Convert.ToDecimal(dr["f_Amount"]) : 0;

                            // Split the transaction IDs (e.g., "T001, T002")
                            string[] transactionIDs = tIDs.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                            
                            // Collect unique personnel names (each only once)
                            List<string> personnelNames = new List<string>();

                            foreach (string tID in transactionIDs)
                            {
                                using (SqlCeCommand cmdTrans = new SqlCeCommand(
                                    "SELECT DISTINCT p.p_FName, p.p_MName, p.p_LName " +
                                    "FROM Canteen_Transcation_tb t " +
                                    "INNER JOIN Personnel_tb p ON t.p_ID = p.p_ID " +
                                    "WHERE t.t_ID = @tID", db.Connection))
                                {
                                    cmdTrans.Parameters.AddWithValue("@tID", tID);

                                    using (SqlCeDataReader rdrTrans = cmdTrans.ExecuteReader())
                                    {
                                        if (rdrTrans.Read())
                                        {
                                            string fullname = rdrTrans["p_FName"].ToString() + " " +
                                                              rdrTrans["p_MName"].ToString() + " " +
                                                              rdrTrans["p_LName"].ToString();

                                            if (!personnelNames.Contains(fullname.Trim()))
                                                personnelNames.Add(fullname.Trim());
                                        }
                                    }
                                }
                            }

                            // Add row to DataGridView
                            dgv.Rows.Add(
                                no++,
                                exportedAt.ToString("yyyy-MM-dd HH:mm"),
                                ID,
                                tIDs,
                                string.Join(", ", personnelNames),
                                totalAmount.ToString("N2")
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Final Report Logs Error: " + ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public List<FinalReportLog> GetFinalReportDetailsByID(int fID)
        {
            List<FinalReportLog> logs = new List<FinalReportLog>();

            try
            {
                db.Connection.Open();

                // Get the transaction IDs for this f_ID
                string sql = "SELECT t_ID, f_Amount FROM Final_Report_tb WHERE f_ID = @fID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@fID", fID);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string tIDs = dr["t_ID"].ToString();
                            string[] transactionIDs = tIDs.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

                            // Collect personnel totals
                            Dictionary<string, decimal> personnelTotals = new Dictionary<string, decimal>();

                            foreach (string tID in transactionIDs)
                            {
                                using (SqlCeCommand cmdTrans = new SqlCeCommand(
                                    "SELECT p.p_FName, p.p_MName, p.p_LName, t.t_Amount " +
                                    "FROM Canteen_Transcation_tb t " +
                                    "INNER JOIN Personnel_tb p ON t.p_ID = p.p_ID " +
                                    "WHERE t.t_ID = @tID", db.Connection))
                                {
                                    cmdTrans.Parameters.AddWithValue("@tID", tID);

                                    using (SqlCeDataReader rdrTrans = cmdTrans.ExecuteReader())
                                    {
                                        if (rdrTrans.Read())
                                        {
                                            string fullname = (rdrTrans["p_FName"].ToString() + " " +
                                                               rdrTrans["p_MName"].ToString() + " " +
                                                               rdrTrans["p_LName"].ToString()).Trim();
                                            decimal amount = rdrTrans["t_Amount"] != DBNull.Value
                                                ? Convert.ToDecimal(rdrTrans["t_Amount"])
                                                : 0;

                                            if (personnelTotals.ContainsKey(fullname))
                                                personnelTotals[fullname] += amount;
                                            else
                                                personnelTotals.Add(fullname, amount);
                                        }
                                    }
                                }
                            }

                            // Build final list
                            foreach (var kvp in personnelTotals)
                            {
                                logs.Add(new FinalReportLog
                                {
                                    TransactionIDs = tIDs,
                                    PersonnelName = kvp.Key,
                                    CreditedAmount = kvp.Value
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading final report details: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }

            return logs;
        }

        public DataTable GetCategorySummary(DataTable transactionTable)
        {
            DataTable summaryTable = new DataTable("CategorySummary");
            summaryTable.Columns.Add("Category", typeof(string));
            summaryTable.Columns.Add("Qty", typeof(int));

            var grouped = transactionTable.AsEnumerable()
                          .GroupBy(r => r.Field<string>("Category"))
                          .Select(g => new
                          {
                              Category = g.Key ?? "Uncategorized",
                              Qty = g.Sum(r => r.Field<int>("Qty"))
                          });

            foreach (var item in grouped)
                summaryTable.Rows.Add(item.Category, item.Qty);

            return summaryTable;
        }
    }

    class Personnels
    {
        private Database db = new Database();

        public bool InsertPersonnel(Person data)
        {
            try
            {
                db.Connection.Open();

                // Basic validation
                if (string.IsNullOrWhiteSpace(data.FName) || string.IsNullOrWhiteSpace(data.LName))
                {
                    MessageBox.Show("Please fill in all required fields before saving.",
                        "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(data.SchoolID))
                {
                    MessageBox.Show("Please enter a School ID before saving.",
                        "Missing School ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // ✅ Check for duplicate SchoolID
                string checkSql = "SELECT COUNT(*) FROM Personnel_tb WHERE p_SchoolID = @schoolID";
                using (SqlCeCommand checkCmd = new SqlCeCommand(checkSql, db.Connection))
                {
                    checkCmd.Parameters.AddWithValue("@schoolID", data.SchoolID);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("This School ID already exists. Please use a different School ID.",
                            "Duplicate School ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                // Insert new personnel record
                string sql = @"INSERT INTO Personnel_tb 
                       (p_SchoolID,p_FName,p_MName,p_LName,d_ID,p_Contact,p_GenerativeID,p_Created_at) 
                       VALUES 
                       (@schoolID,@FName,@MName,@LName,@departmentID,@Contact,@GeneratedID,@DateCreated)";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@schoolID", data.SchoolID);
                    cmd.Parameters.AddWithValue("@FName", data.FName);
                    cmd.Parameters.AddWithValue("@MName", data.MName);
                    cmd.Parameters.AddWithValue("@LName", data.LName);
                    cmd.Parameters.AddWithValue("@departmentID", data.d_ID);
                    cmd.Parameters.AddWithValue("@Contact", data.Contact);
                    cmd.Parameters.AddWithValue("@GeneratedID", data.GeneratedID);
                    cmd.Parameters.AddWithValue("@DateCreated", data.CreatedAt);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Personnel inserted successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void LoadPersonnel(DataGridView dgv)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"
            SELECT 
                p.p_ID,
                p.p_SchoolID,
                p.p_FName,
                p.p_MName,
                p.p_LName,
                d.d_ID,
                d.d_Name AS Department,
                p.p_Contact,
                
                p.p_Created_at
            FROM Personnel_tb AS p
            LEFT JOIN Department_tb AS d
                ON p.d_ID = d.d_ID
            ORDER BY p.p_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["p_ID"].ToString(),
                                dr["p_SchoolID"].ToString(),
                                dr["p_FName"].ToString()+" "+
                                dr["p_MName"].ToString() + " " +
                                dr["p_LName"].ToString(),
                                dr["d_ID"].ToString(),
                                dr["Department"].ToString(),
                                dr["p_Contact"].ToString(),
                                Convert.ToDateTime(dr["p_Created_at"]).ToString("yyyy-MM-dd")
                            );
                        }
                        dr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Personnel Error: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public Person GetPersonnelById(string id)
        {
            Person person = null;

            try
            {
                db.Connection.Open();

                string sql = @"
            SELECT 
                p.p_ID,
                p.p_SchoolID,
                p.p_FName,
                p.p_MName,
                p.p_LName,
                d.d_ID,
                d.d_Name AS Department,
                p.p_Contact,
                p.p_GenerativeID,
                p.p_Created_at
            FROM Personnel_tb AS p
            LEFT JOIN Department_tb AS d
                ON p.d_ID = d.d_ID
            WHERE p.p_ID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            person = new Person
                            {
                                ID = dr["p_ID"].ToString(),
                                SchoolID = dr["p_SchoolID"].ToString(),
                                FName = dr["p_FName"].ToString(),
                                MName = dr["p_MName"].ToString(),
                                LName = dr["p_LName"].ToString(),
                                Contact = dr["p_Contact"].ToString(),
                                Department = dr["Department"].ToString(),
                                d_ID = dr["d_ID"].ToString(),
                                GeneratedID = dr["p_GenerativeID"].ToString(),
                                CreatedAt = Convert.ToDateTime(dr["p_Created_at"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Get Personnel Error: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }

            return person;
        }

        public bool UpdatePersonnel(string id, Person data)
        {
            try
            {
                db.Connection.Open();

                // Basic validation
                if (string.IsNullOrWhiteSpace(data.FName) ||
                    string.IsNullOrWhiteSpace(data.LName))
                {
                    MessageBox.Show("Please fill in all required fields before updating.",
                        "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Update query
                string sql = @"UPDATE Personnel_tb 
                           SET 
                           p_SchoolID = @schoolID,
                           p_FName = @FName,
                           p_MName = @MName,
                           p_LName = @LName,
                           d_ID = @departmentID,
                           p_Contact = @Contact,
                           p_Created_at = @DateUpdated,
                           p_GenerativeID = @GenID
                       WHERE p_ID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@schoolID", data.SchoolID);
                    cmd.Parameters.AddWithValue("@FName", data.FName);
                    cmd.Parameters.AddWithValue("@MName", data.MName);
                    cmd.Parameters.AddWithValue("@LName", data.LName);
                    cmd.Parameters.AddWithValue("@departmentID", data.d_ID);
                    cmd.Parameters.AddWithValue("@Contact", data.Contact);
                    cmd.Parameters.AddWithValue("@DateUpdated", DateTime.Now);
                    cmd.Parameters.AddWithValue("@GenID", data.GeneratedID);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No personnel record found to update. Please check the Personnel ID.",
                                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                MessageBox.Show("Personnel updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public bool DeletePersonnel(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Invalid ID. Cannot delete.",
                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                db.Connection.Open();

                string sql = "DELETE FROM Personnel_tb WHERE p_ID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No personnel record found to delete.",
                            "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    MessageBox.Show("Personnel deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void SearchPersonnel(DataGridView dgv, string keyword)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"
        SELECT 
            p.p_ID,
            p.p_SchoolID,
            p.p_FName,
            p.p_MName,
            p.p_LName,
            d.d_ID,
            d.d_Name AS Department,
            p.p_Contact,
            p.p_Created_at
        FROM Personnel_tb AS p
        LEFT JOIN Department_tb AS d
            ON p.d_ID = d.d_ID
        WHERE 1 = 1"; // ✅ base filter for adding conditions

                List<string> conditions = new List<string>();
                List<SqlCeParameter> parameters = new List<SqlCeParameter>();

                // ✅ Filter by name or school ID if keyword provided
                if (!string.IsNullOrEmpty(keyword))
                {
                    conditions.Add("(p.p_FName LIKE @keyword OR p.p_LName LIKE @keyword OR p.p_SchoolID LIKE @keyword)");
                    parameters.Add(new SqlCeParameter("@keyword", "%" + keyword + "%"));
                }

                if (conditions.Count > 0)
                    sql += " AND " + string.Join(" AND ", conditions.ToArray());

                sql += " ORDER BY p.p_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    if (parameters.Count > 0)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();

                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["p_ID"].ToString(),
                                dr["p_SchoolID"].ToString(),
                                dr["p_FName"].ToString() + " " +
                                dr["p_MName"].ToString() + " " +
                                dr["p_LName"].ToString(),
                                dr["d_ID"].ToString(),
                                dr["Department"].ToString(),
                                dr["p_Contact"].ToString(),
                                Convert.ToDateTime(dr["p_Created_at"]).ToString("yyyy-MM-dd")
                            );
                        }

                        dr.Close();
                    }
                }

                // ✅ If no record found
                if (i == 0)
                {
                    dgv.Rows.Clear();
                    int rowIndex = dgv.Rows.Add("", "", "","No Record Found", "", "", "");
                    DataGridViewRow row = dgv.Rows[rowIndex];
                    row.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    row.DefaultCellStyle.Font = new Font(dgv.Font.FontFamily, 14, FontStyle.Bold);
                    row.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }
        }

    }

    class Users
    {
        private Database db = new Database();

        public bool InsertUser(User data)
        {
            try
            {
                db.Connection.Open();

                // Basic validation
                if (string.IsNullOrWhiteSpace(data.FName) ||
                    string.IsNullOrWhiteSpace(data.LName) ||
                    string.IsNullOrWhiteSpace(data.Username))
                {
                    MessageBox.Show("Please fill in all required fields before saving.",
                        "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // 🔍 Check if username already exists
                string checkSql = "SELECT COUNT(*) FROM User_tb WHERE u_Username = @Username";
                using (SqlCeCommand checkCmd = new SqlCeCommand(checkSql, db.Connection))
                {
                    checkCmd.Parameters.AddWithValue("@Username", data.Username);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("The username '" + data.Username + "' already exists. Please choose another one.",
                            "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                // ☎️ Validate contact number format
                if (!string.IsNullOrWhiteSpace(data.Contact))
                {
                    string contact = data.Contact.Trim();

                    if (contact.StartsWith("+63"))
                    {
                        if (contact.Length != 13)
                        {
                            MessageBox.Show("Invalid contact number length. It should be 13 digits when starting with '+63'.",
                                "Invalid Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                    else if (contact.StartsWith("09"))
                    {
                        if (contact.Length != 11)
                        {
                            MessageBox.Show("Invalid contact number length. It should be 11 digits when starting with '09'.",
                                "Invalid Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid contact number. It must start with '+63' or '09'.",
                            "Invalid Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                // ✅ Insert new user record
                string sql = @"INSERT INTO User_tb 
                       (u_Username, u_FName, u_MName, u_LName, r_ID, u_Contact, u_Created_at, u_Password) 
                       VALUES 
                       (@Username, @FName, @MName, @LName, @RoleID, @Contact, @CreatedAt, @Password)";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@Username", data.Username);
                    cmd.Parameters.AddWithValue("@FName", data.FName);
                    cmd.Parameters.AddWithValue("@MName", data.MName);
                    cmd.Parameters.AddWithValue("@LName", data.LName);
                    cmd.Parameters.AddWithValue("@RoleID", data.r_ID);
                    cmd.Parameters.AddWithValue("@Contact", data.Contact);
                    cmd.Parameters.AddWithValue("@CreatedAt", data.CreatedAt);
                    cmd.Parameters.AddWithValue("@Password", data.Password);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User inserted successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void LoadUser(DataGridView dgv)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"
        SELECT 
            u.u_ID,
            u.u_Username,
            u.u_FName,
            u.u_MName,
            u.u_LName,
            r.r_ID,
            r.r_Name AS Role,
            u.u_Contact,
            u.u_Created_at
        FROM User_tb AS u
        LEFT JOIN Role_tb AS r
            ON u.r_ID = r.r_ID
        ORDER BY u.u_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["u_ID"].ToString(),
                                dr["u_Username"].ToString(),
                                //dr["r_ID"].ToString(),
                                dr["Role"].ToString(),
                                dr["u_FName"].ToString() + " " +
                                dr["u_MName"].ToString() + " " +
                                dr["u_LName"].ToString(),
                                dr["u_Contact"].ToString(),
                                Convert.ToDateTime(dr["u_Created_at"]).ToString("yyyy-MM-dd")
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load User Error: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public User GetUserId(string id)
        {
            User user = null;

            try
            {
                db.Connection.Open();

                string sql = @"
        SELECT 
            u.u_ID,
            u.u_Username,
            u.u_FName,
            u.u_MName,
            u.u_LName,
            r.r_ID,
            r.r_Name AS Role,
            u.u_Contact,
            u.u_Created_at,
            u.u_Password
        FROM User_tb AS u
        LEFT JOIN Role_tb AS r
            ON u.r_ID = r.r_ID
        WHERE u.u_ID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            user = new User
                            {
                                ID = dr["u_ID"].ToString(),
                                Username = dr["u_Username"].ToString(),
                                FName = dr["u_FName"].ToString(),
                                MName = dr["u_MName"].ToString(),
                                LName = dr["u_LName"].ToString(),
                                Contact = dr["u_Contact"].ToString(),
                                r_ID = dr["r_ID"].ToString(),
                                Name = dr["Role"].ToString(),
                                Password = dr["u_Password"].ToString(),
                                CreatedAt = Convert.ToDateTime(dr["u_Created_at"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Get User Error: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }

            return user;
        }

        public bool UpdateUser(string id, User data)
        {
            bool result = false;

            try
            {
                db.Connection.Open();

                // Base SQL: always update username, name, contact, password
                string sql = @"
            UPDATE User_tb SET
                u_Username = @Username,
                u_FName = @FName,
                u_MName = @MName,
                u_LName = @LName,
                u_Contact = @Contact,
                u_Password = @Password";

                // Only include Role update if role is provided (admin mode)
                if (!string.IsNullOrEmpty(data.r_ID))
                {
                    sql += ", r_ID = @RoleID";
                }

                sql += " WHERE u_ID = @ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    // Always add the basic parameters
                    cmd.Parameters.AddWithValue("@Username", data.Username);
                    cmd.Parameters.AddWithValue("@FName", data.FName);
                    cmd.Parameters.AddWithValue("@MName", data.MName);
                    cmd.Parameters.AddWithValue("@LName", data.LName);
                    cmd.Parameters.AddWithValue("@Contact", data.Contact);
                    cmd.Parameters.AddWithValue("@Password", data.Password);
                    cmd.Parameters.AddWithValue("@ID", id);

                    // Add Role parameter only if it exists (admin mode)
                    if (!string.IsNullOrEmpty(data.r_ID))
                        cmd.Parameters.AddWithValue("@RoleID", data.r_ID);

                    int rows = cmd.ExecuteNonQuery();
                    result = (rows > 0); // Returns true if at least one row was updated
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }

            return result;
        }

        public bool DeleteUser(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Invalid ID. Cannot delete.",
                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                db.Connection.Open();

                string sql = "DELETE FROM User_tb WHERE u_ID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No user record found to delete.",
                            "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    MessageBox.Show("User deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public void SearchUser(DataGridView dgv, string keyword)
        {
            int i = 0;
            try
            {
                db.Connection.Open();

                string sql = @"
        SELECT 
            u.u_ID,
            u.u_Username,
            u.u_FName,
            u.u_MName,
            u.u_LName,
            r.r_ID,
            r.r_Name AS Role,
            u.u_Contact,
            u.u_Created_at
        FROM User_tb AS u
        LEFT JOIN Role_tb AS r
            ON u.r_ID = r.r_ID
        WHERE 1 = 1"; // Base filter

                List<string> conditions = new List<string>();
                List<SqlCeParameter> parameters = new List<SqlCeParameter>();

                if (!string.IsNullOrEmpty(keyword))
                {
                    conditions.Add("(u.u_Username LIKE @keyword OR u.u_FName LIKE @keyword OR u.u_LName LIKE @keyword OR r.r_Name LIKE @keyword)");
                    parameters.Add(new SqlCeParameter("@keyword", "%" + keyword + "%"));
                }

                if (conditions.Count > 0)
                    sql += " AND " + string.Join(" AND ", conditions);

                sql += " ORDER BY u.u_ID";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    if (parameters.Count > 0)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();

                        while (dr.Read())
                        {
                            i++;
                            dgv.Rows.Add(
                                i,
                                dr["u_ID"].ToString(),
                                dr["u_Username"].ToString(),
                                dr["u_FName"].ToString() + " " +
                                dr["u_MName"].ToString() + " " +
                                dr["u_LName"].ToString(),
                                dr["r_ID"].ToString(),
                                dr["Role"].ToString(),
                                dr["u_Contact"].ToString(),
                                Convert.ToDateTime(dr["u_Created_at"]).ToString("yyyy-MM-dd")
                            );
                        }
                    }
                }

                // If no record found
                if (i == 0)
                {
                    dgv.Rows.Clear();
                    int rowIndex = dgv.Rows.Add("", "", "", "No Record Found", "", "", "");
                    DataGridViewRow row = dgv.Rows[rowIndex];
                    row.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    row.DefaultCellStyle.Font = new Font(dgv.Font.FontFamily, 14, FontStyle.Bold);
                    row.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }
        }

        public User ValidateLogin(string username, string password)
        {
            try
            {
                db.Connection.Open();

                string sql = @"
                    SELECT 
                        u.u_ID,
                        u.u_Username,
                        u.u_FName,
                        u.u_MName,
                        u.u_LName,
                        r.r_Name AS Role,
                        u.u_Contact
                    FROM User_tb AS u
                    LEFT JOIN Role_tb AS r ON u.r_ID = r.r_ID
                    WHERE u.u_Username = @username AND u.u_Password = @password
                ";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new User
                            {
                                ID = dr["u_ID"].ToString(),
                                Username = dr["u_Username"].ToString(),
                                FName = dr["u_FName"].ToString(),
                                MName = dr["u_MName"].ToString(),
                                LName = dr["u_LName"].ToString(),
                                Role = dr["Role"].ToString(),
                                Contact = dr["u_Contact"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Login Error: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }

            return null;
        }

    }

    class Dashboard
    {
        private Database db = new Database();

        public List<CategoryInfo> GetCategorySummary()
        {
            List<CategoryInfo> list = new List<CategoryInfo>();

            try
            {
                db.Connection.Open();

                string sql = @"
                    SELECT 
                        c.c_ID,
                        c.c_Name AS Category,
                        COUNT(i.i_ID) AS TotalItems
                    FROM Classification_tb AS c
                    LEFT JOIN Item_Display_tb AS i ON c.c_ID = i.c_ID
                    GROUP BY c.c_ID, c.c_Name";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                using (SqlCeDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new CategoryInfo
                        {
                            CategoryID = dr["c_ID"].ToString(),
                            Category = dr["Category"].ToString(),
                            Count = Convert.ToInt32(dr["TotalItems"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading category summary: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }

            return list;
        }

        public int GetPersonnelCount()
        {
            int count = 0;
            try
            {
                db.Connection.Open(); // ✅ must open before use
                string sql = "SELECT COUNT(*) FROM Personnel_tb";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading personnel count: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }
            return count;
        }

        public int GetUserCount()
        {
            int count = 0;
            try
            {
                db.Connection.Open(); // ✅ FIXED — open it here
                string sql = "SELECT COUNT(*) FROM User_tb";
                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading user count: " + ex.Message);
            }
            finally
            {
                db.Connection.Close();
            }
            return count;
        }
    }

    public class CategoryInfo
    {
        public string CategoryID { get; set; }
        public string Category { get; set; }
        public int Count { get; set; }
    }


    class QRLoginHelper
    {
        private Database db = new Database(); // same as your other methods

        public Person ValidateQR(string encryptedQrData)
        {
            Person person = null;

            try
            {
                db.Connection.Open();

                string sql = @"
            SELECT 
                p.p_ID,
                p.p_SchoolID,
                p.p_FName,
                p.p_MName,
                p.p_LName,
                d.d_ID,
                d.d_Name AS Department,
                p.p_Contact,
                p.p_GenerativeID,
                p.p_Created_at
            FROM Personnel_tb AS p
            LEFT JOIN Department_tb AS d
                ON p.d_ID = d.d_ID
            WHERE p.p_GenerativeID = @id";

                using (SqlCeCommand cmd = new SqlCeCommand(sql, db.Connection))
                {
                    // **Use the encrypted QR code directly**, do NOT decrypt
                    cmd.Parameters.AddWithValue("@id", encryptedQrData);

                    using (SqlCeDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            person = new Person
                            {
                                ID = dr["p_ID"].ToString(),
                                SchoolID = dr["p_SchoolID"].ToString(),
                                FName = dr["p_FName"].ToString(),
                                MName = dr["p_MName"].ToString(),
                                LName = dr["p_LName"].ToString(),
                                Contact = dr["p_Contact"].ToString(),
                                Department = dr["Department"].ToString(),
                                d_ID = dr["d_ID"].ToString(),
                                GeneratedID = dr["p_GenerativeID"].ToString(),
                                CreatedAt = Convert.ToDateTime(dr["p_Created_at"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("QR Validation Error: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Connection.Close();
            }

            return person;
        }
    }
    
}
