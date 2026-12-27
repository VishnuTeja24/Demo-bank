
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank
{
    internal class Account
    {
        const string ban_founder = "tarun";
        const short bank_esta = 1990;
        static ulong bank_ph = 7863476328;
        readonly ulong acc_no;
        readonly string acc_name;
        byte acc_age;
        readonly ulong acc_aadhar;
        readonly string acc_pan;
        ulong acc_ph;
        string acc_loc;

        double bal;
        double total;

        static Account()
        {

            Console.WriteLine("Bank Name is : SBI");
            Console.WriteLine("Bank Location is : Ameerpet");
            Console.WriteLine("Bank phno  is : " + bank_ph);
            Console.WriteLine("Bank founder is : " + ban_founder);
            Console.WriteLine("Bank established  is : " + bank_esta);
        }

        internal double Bal

        {
            get { return bal; }
            set
            {
                while (value < 500)
                {
                    Console.WriteLine("Minimum balance should be 500");
                    value = double.Parse(Console.ReadLine());
                }
                bal = value;

            }
        }
        internal byte Acc_age
        {

            set
            {
                while (value < 18 || value > 100)
                {
                    Console.WriteLine("Age should be in between 18 and 100");
                    value = byte.Parse(Console.ReadLine());
                }
                value = acc_age;


            }
        }
        internal Account(ulong acc_no, string acc_name, ulong acc_aadhar, string acc_pan, string acc_loc)
        {
            this.acc_no = acc_no;
            this.acc_name = acc_name;
            this.acc_aadhar = acc_aadhar;
            this.acc_pan = acc_pan;
            this.acc_loc = acc_loc;

        }

        internal void DisplayAccontInfo()
        {
            Console.WriteLine("Account number is                : " + acc_no);
            Console.WriteLine("Account Holder name is           : " + acc_name);
            Console.WriteLine("Account Holder aadhar number is  : " + acc_aadhar);
            Console.WriteLine("Account Holder pan number is     : " + acc_pan);
            Console.WriteLine("Account Address is               : " + acc_loc);
        }
        internal void withdraw(double amt)
        {
            if (bal < 500)
            {
                Console.WriteLine("Minimum is 500");
                return;
            }
            if (bal < amt)
            {
                Console.WriteLine("insufficent balance");
                return;
            }
            total = bal - amt;
            if (total < 500)
            {
                Console.WriteLine("Won't withdraw less than 500");
                total = bal;
            }
            Console.WriteLine("Total amt is " + total);


        }
        internal void Deposit(double amt)
        {
            total = total + amt;
            Console.WriteLine(" after deposit Total amt is " + total);

        }




    }
    class Program
    {
        static void Main(string[] args)
        {
            Account o1 = new Account(125261, "tarun", 89733289, "uigew7634n", "hyd");
            o1.Bal = 100;
            o1.Acc_age = 17;
            o1.DisplayAccontInfo();
            o1.withdraw(298);
            o1.Deposit(2000);
            Console.ReadKey();
        }
    }
}
