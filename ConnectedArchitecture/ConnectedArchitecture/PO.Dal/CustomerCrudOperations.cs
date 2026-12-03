using System.Data;
using Microsoft.Data.SqlClient;
using PO.Models;

namespace PO.Dal;

public class CustomerCrudOperations
{
    private readonly string _connectionString = "Server=localhost,1433; Database=AdoDotNetDb;User Id=sa; Password = Nishant@Sql12345; TrustServerCertificate=True;";

    public List<Customer> GetAllCustomers()
    {
        List<Customer> customers = new List<Customer>();
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllCustomers";
                SqlDataReader DR = CMD.ExecuteReader();
                while (DR.Read())
                {
                    Customer customer = new Customer()
                    {
                        CustomerId = Convert.ToInt32(DR[0]),
                        ContactName = Convert.ToString(DR[1]),
                        City = Convert.ToString(DR[2])
                    };
                    customers.Add(customer);
                }

                DR.Close();
            }

            CN.Close();
        }

        return customers;
    }

    public Customer? GetCustomerDetails(int customerId)
    {
        Customer customer = null;
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetCustomerDetails";
                CMD.Parameters.AddWithValue("@p_CustomerId", customerId);
                SqlDataReader DR = CMD.ExecuteReader();
                while (DR.Read())
                {
                    customer = new Customer()
                    {
                        CustomerId = Convert.ToInt32(DR[0]),
                        ContactName = Convert.ToString(DR[1]),
                        City = Convert.ToString(DR[2])
                    };
                }

                DR.Close();
            }

            CN.Close();
        }

        return customer;
    }
    
    public int InsertCustomer(Customer customer)
{
    using (SqlConnection CN = new SqlConnection(_connectionString))
    {
        CN.Open();
        using (SqlCommand CMD = new SqlCommand())
        {
            CMD.Connection = CN;
            CMD.CommandType = CommandType.StoredProcedure;
            CMD.CommandText = "InsertCustomer";
            CMD.Parameters.AddWithValue("@p_ContactName", customer.ContactName);
            CMD.Parameters.AddWithValue("@p_City", customer.City);
            int result = CMD.ExecuteNonQuery();
            CN.Close();
            if (result>0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
public int UpdateCustomer(Customer customer)
{
    using (SqlConnection CN = new SqlConnection(_connectionString))
    {
        CN.Open();
        using (SqlCommand CMD = new SqlCommand())
        {
            CMD.Connection = CN;
            CMD.CommandType = CommandType.StoredProcedure;
            CMD.CommandText = "UpdateCustomer";
            CMD.Parameters.AddWithValue("@p_CustomerId", customer.CustomerId);
            CMD.Parameters.AddWithValue("@p_ContactName", customer.ContactName);
            CMD.Parameters.AddWithValue("@p_City", customer.City);
            int result = CMD.ExecuteNonQuery();
            CN.Close();
            if (result > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
public int DeleteCustomer(int customerId)
{
    using (SqlConnection CN = new SqlConnection(_connectionString))
    {
        CN.Open();
        using (SqlCommand CMD = new SqlCommand())
        {
            CMD.Connection = CN;
            CMD.CommandType = CommandType.StoredProcedure;
            CMD.CommandText = "DeleteCustomer";
            CMD.Parameters.AddWithValue("@p_CustomerId", customerId);
            
            int result = CMD.ExecuteNonQuery();
            CN.Close();
            if (result > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}

}