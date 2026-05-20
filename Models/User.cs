#nullable disable
using System;

namespace SmartCashManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public decimal Savings { get; set; }
        public decimal Expenses { get; set; }
    }
}
