using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace velik
{
    internal class DB : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                $"Host=localhost;" +
                $"Database=postgres;" +
                $"Username=postgres;" +
                $"Password=123123;"
                );
        }
        public DbSet<Pvz> pvzs { get; set; }
        public DbSet<Users> users { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Orders> orders { get; set; }
    }
    public class Pvz 
    {
        [Key]
        public int id { get; set; }
        public string address { get; set; }
    }
    [Keyless]
    public class Users
    {
        public string role{ get; set; }
        public string name { get; set; }
        public string login { get; set; }
        public string password { get; set; }
    }
    public class Product
    {
        [Key]
        public string articul { get; set; }
        public string name { get; set; }
        public string unit { get; set; }
        public int price { get; set; }
        public string supplier { get; set; }
        public string manufacturer{ get; set; }
        public string category { get; set; }
        public int sale { get; set; }
        public int amount { get; set; }
        public string description { get; set; }
        public string photo { get; set; }
    }
    public class Orders
    {
        public int id { get; set; }
        public string articul { get; set; }
        public string order_date { get; set; }
        public string delivery_date { get; set; }
        [ForeignKey("pvz_link")]
        public int pvz_address { get; set; }
        public string client_name { get; set; }
        public int code { get; set; }
        public string status { get; set; }
    }
}
