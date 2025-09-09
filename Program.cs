using System;
using EF_datase_first.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_datase_first
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
           StoreDbContext context = new StoreDbContext();
            
       
            //Brands
            var Brands = context.Brands.Where(b=> b.BrandId==2);
        
            foreach (var brand in Brands)
            {
                Console.WriteLine($"{brand.BrandId} , {brand.BrandName} ");                  
            }
            //include

            var Customer = context.Customers.Include(c=> c.Orders).ToList();
            foreach (var customer in Customer)
            {
                Console.WriteLine($"customer Name: {customer.FirstName} ");

              //customer.order

                foreach (var order in customer.Orders)
                {
                    Console.WriteLine($"   Order Id: {order.OrderId}, Date: {order.OrderDate}");
                }
                Console.WriteLine("==========================================");
            }
          
             
            //select
            var Staff = context.Staffs.Select(s => new { s.StaffId, s.FirstName, s.Phone }).ToList();
            foreach (var s in Staff) 
            {
                Console.WriteLine($"ID: {s.StaffId} , Name: {s.FirstName}, Phone: {s.Phone}");
            }
          
            /*
            //staff
            var Staff = context.Staffs.Find(3);
            Staff.FirstName = "Martina";
            Console.WriteLine(Staff.FirstName);
            context.SaveChanges();
            */
            


            //Add_record_To_database
            Customer c1 = new Customer() { FirstName = "Ahmed", LastName = "Ashraf", City = "sheeben", Email = "Ahmesashraf@gmail.com" };
            context.Customers.Add(c1);
            context.SaveChanges();





        }
    }
}
