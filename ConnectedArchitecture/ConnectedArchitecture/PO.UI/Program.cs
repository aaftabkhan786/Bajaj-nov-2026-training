using PO.Dal;
using PO.Models;

namespace PO.UI;

class Program
{
    public static void Main(string[] args)
    {
        CustomerCrudOperations customerCrud = new CustomerCrudOperations();
        var customers = customerCrud.GetAllCustomers();
        foreach (var customer in customers)
        {
            Console.WriteLine($"Customer Id {customer.CustomerId}, Contact Name is {customer.ContactName} lives in city {customer.City}!");
        }
        Console.WriteLine();
        var customerDetail = customerCrud.GetCustomerDetails(3);
        Console.WriteLine($"Customer Id {customerDetail.CustomerId}, Contact Name is {customerDetail.ContactName} lives in city {customerDetail.City}!");
        
        
// Console.WriteLine("Register New Customer");
// Customer cust1 = new Customer()
// {
//     ContactName = "John Mark",
//     City = "Berlin"
// };
// int result = customerCrud.InsertCustomer(cust1);
// if (result>0)
// {
//     Console.WriteLine("Customer Registration Successful!");
// }
// else
// {
//     Console.WriteLine("Customer Registration unsuccessful!");
// }

//
// Console.WriteLine("Modify Customer Information!");
// Customer cust2 = new Customer()
// {
//     CustomerId=7,
//     ContactName = "John Mark",
//     City = "Delhi"
// };
// int updateResult = customerCrud.UpdateCustomer(cust2);
// if (updateResult > 0)
// {
//     Console.WriteLine("Customer Update Successful!");
// }
// else
// {
//     Console.WriteLine("Customer Update unsuccessful!");
// }

        Console.WriteLine("Delete Customer Information!");
        
        int updateResult = customerCrud.DeleteCustomer(7);
        if (updateResult > 0)
        {
            Console.WriteLine("Customer Removed Successful!");
        }
        else
        {
            Console.WriteLine("Customer Not Removed!");
        }
    }
}