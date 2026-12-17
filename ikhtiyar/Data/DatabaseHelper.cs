
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ikhtiyar.Data
{
    public class CustomerSummary
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public decimal TotalDebt { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Remaining { get { return TotalDebt - TotalPaid; } }
        public bool IsOverLimit { get { return Remaining > 50000; } }
    }

    public static class DatabaseHelper
    {
        private static readonly string MasterConn = @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;";
        private static readonly string DbConn = @"Server=(localdb)\MSSQLLocalDB;Database=IkhtiyarDB;Trusted_Connection=True;";

        public static void InitializeDatabase()
        {
            using (var conn = new SqlConnection(MasterConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand("IF DB_ID('IkhtiyarDB') IS NULL CREATE DATABASE IkhtiyarDB;", conn))
                    cmd.ExecuteNonQuery();
            }

            using (var conn = new SqlConnection(DbConn))
            {
                conn.Open();
                string sql = @"
                    IF OBJECT_ID('dbo.Customers', 'U') IS NULL
                    CREATE TABLE Customers (
                        CustomerId INT PRIMARY KEY IDENTITY(1,1),
                        CustomerName NVARCHAR(150) NOT NULL,
                        Phone NVARCHAR(50),
                        Note NVARCHAR(MAX)
                    );
                    IF OBJECT_ID('dbo.Debts', 'U') IS NULL
                    CREATE TABLE Debts (
                        DebtId INT PRIMARY KEY IDENTITY(1,1),
                        CustomerId INT NOT NULL FOREIGN KEY REFERENCES Customers(CustomerId) ON DELETE CASCADE,
                        Amount DECIMAL(18,2) NOT NULL,
                        Date NVARCHAR(20) NOT NULL,
                        Note NVARCHAR(MAX)
                    );
                    IF OBJECT_ID('dbo.Payments', 'U') IS NULL
                    CREATE TABLE Payments (
                        PaymentId INT PRIMARY KEY IDENTITY(1,1),
                        CustomerId INT NOT NULL FOREIGN KEY REFERENCES Customers(CustomerId) ON DELETE CASCADE,
                        PaidAmount DECIMAL(18,2) NOT NULL,
                        Date NVARCHAR(20) NOT NULL
                    );";
                using (var cmd = new SqlCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public static List<CustomerSummary> GetCustomersReport(string search = "", bool onlyOverdue = false)
        {
            var list = new List<CustomerSummary>();
            using (var conn = new SqlConnection(DbConn))
            {
                conn.Open();
                string sql = @"
                    SELECT c.CustomerId, c.CustomerName, c.Phone,
                           ISNULL((SELECT SUM(Amount) FROM Debts WHERE CustomerId = c.CustomerId), 0),
                           ISNULL((SELECT SUM(PaidAmount) FROM Payments WHERE CustomerId = c.CustomerId), 0)
                    FROM Customers c
                    WHERE c.CustomerName LIKE @s OR c.Phone LIKE @s
                    ORDER BY c.CustomerId DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@s", "%" + search + "%");
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var item = new CustomerSummary
                            {
                                CustomerId = r.GetInt32(0),
                                CustomerName = r.GetString(1),
                                Phone = r.IsDBNull(2) ? "" : r.GetString(2),
                                TotalDebt = r.GetDecimal(3),
                                TotalPaid = r.GetDecimal(4)
                            };
                            if (!onlyOverdue || item.IsOverLimit)
                                list.Add(item);
                        }
                    }
                }
            }
            return list;
        }

        public static void AddCustomer(string name, string phone, string note)
        {
            using (var conn = new SqlConnection(DbConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO Customers (CustomerName, Phone, Note) VALUES (@n, @p, @nt)", conn))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", phone ?? "");
                    cmd.Parameters.AddWithValue("@nt", note ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void AddDebt(int customerId, decimal amount, string note)
        {
            using (var conn = new SqlConnection(DbConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO Debts (CustomerId, Amount, Date, Note) VALUES (@cid, @amt, @dt, @nt)", conn))
                {
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    cmd.Parameters.AddWithValue("@amt", amount);
                    cmd.Parameters.AddWithValue("@dt", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@nt", note ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void AddPayment(int customerId, decimal paidAmount)
        {
            using (var conn = new SqlConnection(DbConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO Payments (CustomerId, PaidAmount, Date) VALUES (@cid, @amt, @dt)", conn))
                {
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    cmd.Parameters.AddWithValue("@amt", paidAmount);
                    cmd.Parameters.AddWithValue("@dt", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteCustomer(int id)
        {
            using (var conn = new SqlConnection(DbConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

