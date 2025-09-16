using SamanShop.Bussiness.Models;
using System.Security.Cryptography.X509Certificates;

namespace SamanShop.Bussiness.Models
{
    public abstract class Bank
    {
        public int Id { get; set; }
        public string BankName { get; set; }
        public string AccontingNumber { get; set; }
        public List<User> Karbaran { get; set; }

        //سیتور مقدار دهی کاربر
        public void AddCustomer(User user)
        {
            if (Karbaran == null)
                Karbaran = new List<User>();

            Karbaran.Add(user);
        }
        public abstract User OpenAccount(string fullName, decimal Balance = 0);
        public  abstract bool Varizvajh(decimal amount, User user);
        public abstract bool Bardashtvajh(decimal amount, User user);
        public abstract decimal Getbalance(User user);
        public abstract string Sms(User user,string message);
    }
}

