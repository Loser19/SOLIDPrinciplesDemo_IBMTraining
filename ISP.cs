using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDPrinciplesDemo
{
    using System;

    namespace SOLIDExamples
    {
        public class ISP
        {
            public static void Interface_Segregation_Principle() // Clients should not be forced to depend on interfaces they do not use
            {
                ICoder dev = new Developer();
                ITester tester = new Tester();
                IManager mgr = new Manager();

                dev.Code();
                tester.Test();
                mgr.Manage();
            }
        }

        public interface ICoder
        {
            void Code();
        }

        public interface ITester
        {
            void Test();
        }

        public interface IManager
        {
            void Manage();
        }

        public class Developer : ICoder
        {
            public void Code() => Console.WriteLine("Developer writes backend & frontend code.");
        }

        public class Tester : ITester
        {
            public void Test() => Console.WriteLine("Tester runs test cases.");
        }

        public class Manager : IManager
        {
            public void Manage() => Console.WriteLine("Manager assigns tasks and tracks progress.");
        }
    }

}
