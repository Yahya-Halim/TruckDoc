using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DataDomain;
using DataAccessInterface;

namespace DataAccessLayer
{
    public class ExpenseAccessor : IExpenseAccessor
    {
        private const string ConnectionString = @"Data Source=localhost;Initial Catalog=TruckDB;Integrated Security=True";

        public int InsertExpense(Expense expense)
        {
            int result = 0;
            using (var conn = new SqlConnection(ConnectionString))
            {
                var cmd = new SqlCommand("sp_InsertExpense", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DriverName", expense.DriverName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", expense.Category ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FileName", (object)expense.FileName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FilePath", (object)expense.FilePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateAdded", expense.DateAdded);
                cmd.Parameters.AddWithValue("@Company", expense.Company ?? (object)DBNull.Value);

                try
                {
                    conn.Open();
                    result = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (SqlException ex)
                {
                    throw new ApplicationException($"SQL Error inserting expense: {ex.Message}. Number: {ex.Number}", ex);
                }
                catch (Exception ex)
                {
                    throw new ApplicationException($"Error inserting expense: {ex.Message}", ex);
                }
            }
            return result;
        }

        public IEnumerable<Expense> SelectAllExpenses()
        {
            var expenses = new List<Expense>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                var cmd = new SqlCommand("sp_SelectAllExpenses", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    conn.Open();
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        expenses.Add(new Expense
                        {
                            ExpenseId = reader.GetInt32(0),
                            DriverName = reader.GetString(1),
                            Category = reader.GetString(2),
                            FileName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            FilePath = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            DateAdded = reader.GetDateTime(5),
                            Company = reader.GetString(6),
                            IsActive = reader.GetBoolean(7)
                        });
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return expenses;
        }

        public int UpdateExpense(Expense expense)
        {
            int result = 0;
            using (var conn = new SqlConnection(ConnectionString))
            {
                var cmd = new SqlCommand("sp_UpdateExpense", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ExpenseId", expense.ExpenseId);
                cmd.Parameters.AddWithValue("@DriverName", expense.DriverName);
                cmd.Parameters.AddWithValue("@Category", expense.Category);
                cmd.Parameters.AddWithValue("@FileName", expense.FileName);
                cmd.Parameters.AddWithValue("@FilePath", expense.FilePath);
                cmd.Parameters.AddWithValue("@DateAdded", expense.DateAdded);
                cmd.Parameters.AddWithValue("@Company", expense.Company);

                try
                {
                    conn.Open();
                    result = cmd.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return result;
        }

        public int DeactivateExpense(int expenseId)
        {
            int result = 0;
            using (var conn = new SqlConnection(ConnectionString))
            {
                var cmd = new SqlCommand("sp_DeactivateExpense", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ExpenseId", expenseId);

                try
                {
                    conn.Open();
                    result = cmd.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return result;
        }
    }
}
