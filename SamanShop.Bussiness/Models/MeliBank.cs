using System;

namespace SamanShop.Bussiness.Models
{
    public class MeliBank : Bank
    {
        public override User OpenAccount(string fullName, decimal balance = 0)
        {
            var newuser = new User()
            {

                ID = Karbaran.Count + 1,
                FullName = fullName,
                Balance = balance,
                //چت جی بیتی
                AccountNumber = $"MELI-{DateTime.Now.Ticks}"
            };

            Karbaran.Add(newuser);

            return newuser;
        }




        public override string Varizvajh(decimal amount, User user)
        {
            if (amount <= 0)
            {
                return "موجودی نداری داداش";
            }

            var existingUser = Karbaran.FirstOrDefault();
            if (existingUser == null)
            {
                return "کاربر یافت نشد داداش";
            }
            existingUser.Balance += amount;


            {

                return "انتقال وجه موفق";

            }
        }








        public override bool Bardashtvajh(decimal amount, User user)
        {
            if (amount <= 0)
            {

                return false;

            }
            var existinguser = Karbaran.FirstOrDefault();
            if (existinguser == null)
            {
                return false;//کاربر اگ نال بود نوکی باشه

            }
            if (existinguser.Balance <= amount)
                return false;
            else
            {

                return true;
            }
        }
        public override decimal Getbalance(User user)
        {
            var existingUser = Karbaran.FirstOrDefault();
            if (existingUser == null)
                return -1;//چون دسسیماله نمیتونیم پیغام بدیم استرینگه
            if (existingUser != null)
                return existingUser.Balance;

        }
        public override string Sms(User user, string message)
        {
            var existingUser = Karbaran.FirstOrDefault();

            if (existingUser == null)
                return " کاربر یافت نشد";

            else
            return"عملیات بانکی انجام شد" ;

        }
    }
}














    