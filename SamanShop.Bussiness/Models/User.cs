using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamanShop.Bussiness.Models
{
    public class User
    {
        public string? NationalID { get; set; }
        public string Name { get; set; }
        public decimal Balance { get;  set; }
        public string AccountNumber { get;  set; }
        public string FullName { get;  set; }
        public int ID { get;  set; }
        public User()
        {


        }

        public User(string nationalID, string name, char userName, string password, string email)
        {


            NationalID = nationalID;
            Name = name;
         userName = userName;
            email = email;

            //یادت باشه واسه این کلاس چنتا متد بنویسی مثلا نمایش اطلاعات کاربر 
        }
    }


    }
    
