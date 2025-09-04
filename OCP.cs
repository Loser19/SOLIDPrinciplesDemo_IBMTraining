using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDPrinciplesDemo
{
    
        public class OCP
        {
            public static void Open_Closed_Principle() // Its open for extension but closed for modification
        {
                double amount;
                Console.Write("Enter amount: ");
                amount = Convert.ToDouble(Console.ReadLine());
                Discount student = new StudentDiscount();
                Discount senior = new SeniorDiscount();

                Console.WriteLine("Student discount on 1000: " + student.Apply(amount));
                Console.WriteLine("Senior discount on 1000: " + senior.Apply(amount));
            }
        }

        public abstract class Discount
        {
            public abstract double Apply(double amount);
        }

        public class StudentDiscount : Discount
        {
            public override double Apply(double amount) => amount * 0.9; // 10% off
        }

        public class SeniorDiscount : Discount
        {
            public override double Apply(double amount) => amount * 0.8; // 20% off
        }


}
