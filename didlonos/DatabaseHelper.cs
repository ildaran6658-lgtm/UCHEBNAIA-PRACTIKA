using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DBShopShoes.ApplicationData;

namespace DBShopShoes
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=localhost;Initial Catalog=Vasiajopkin;User Id=sa;Password=123456;";


        public List<Tovar> GetTovars()
        {
            List<Tovar> tovars = new List<Tovar>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Tovar";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Tovar tovar = new Tovar
                        {
                            Article = reader["Article"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            MeasurementUnit = reader["MeasurementUnit"].ToString(),
                            Price = Convert.ToInt32(reader["Price"]),
                            Supplier = reader["Supplier"].ToString(),
                            Manufacturer = reader["Manufacturer"].ToString(),
                            ProductCategory = reader["ProductCategory"].ToString(),
                            CurrentDiscount = Convert.ToInt32(reader["CurrentDiscount"]),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            ProductDescription = reader["ProductDescription"].ToString(),
                            Photo = reader["Photo"] != DBNull.Value ? (byte[])reader["Photo"] : null
                        };
                        tovars.Add(tovar);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки товаров: {ex.Message}");
            }

            return tovars;
        }

        // === ДОБАВЛЕНИЕ ===
        public bool AddTovar(Tovar tovar)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Tovar (Article, ProductName, MeasurementUnit, Price, Supplier, 
                                    Manufacturer, ProductCategory, CurrentDiscount, Quantity, ProductDescription, Photo) 
                                    VALUES (@Article, @ProductName, @MeasurementUnit, @Price, @Supplier, 
                                    @Manufacturer, @ProductCategory, @CurrentDiscount, @Quantity, @ProductDescription, @Photo)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Article", tovar.Article ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ProductName", tovar.ProductName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@MeasurementUnit", tovar.MeasurementUnit ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", tovar.Price);
                    cmd.Parameters.AddWithValue("@Supplier", tovar.Supplier ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Manufacturer", tovar.Manufacturer ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ProductCategory", tovar.ProductCategory ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CurrentDiscount", tovar.CurrentDiscount);
                    cmd.Parameters.AddWithValue("@Quantity", tovar.Quantity);
                    cmd.Parameters.AddWithValue("@ProductDescription", tovar.ProductDescription ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Photo", tovar.Photo ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления: {ex.Message}");
            }
        }

        // === ОБНОВЛЕНИЕ ===
        public bool UpdateTovar(Tovar tovar)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Tovar SET ProductName = @ProductName, MeasurementUnit = @MeasurementUnit, 
                                    Price = @Price, Supplier = @Supplier, Manufacturer = @Manufacturer, 
                                    ProductCategory = @ProductCategory, CurrentDiscount = @CurrentDiscount, 
                                    Quantity = @Quantity, ProductDescription = @ProductDescription, Photo = @Photo 
                                    WHERE Article = @Article";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Article", tovar.Article);
                    cmd.Parameters.AddWithValue("@ProductName", tovar.ProductName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@MeasurementUnit", tovar.MeasurementUnit ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", tovar.Price);
                    cmd.Parameters.AddWithValue("@Supplier", tovar.Supplier ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Manufacturer", tovar.Manufacturer ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ProductCategory", tovar.ProductCategory ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CurrentDiscount", tovar.CurrentDiscount);
                    cmd.Parameters.AddWithValue("@Quantity", tovar.Quantity);
                    cmd.Parameters.AddWithValue("@ProductDescription", tovar.ProductDescription ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Photo", tovar.Photo ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления: {ex.Message}");
            }
        }

        // === УДАЛЕНИЕ ===
        public bool DeleteTovar(string article)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Tovar WHERE Article = @Article";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Article", article);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}