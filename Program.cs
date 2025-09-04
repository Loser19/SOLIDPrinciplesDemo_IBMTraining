using SOLIDPrinciplesDemo;
using SOLIDPrinciplesDemo.SOLIDExamples;

SOLIDDEmo();

static void SOLIDDEmo()
{
    Console.WriteLine("===== SINGLE RESPONSIBILITY PRINCIPLE =====");
    SRP.Single_Responsibility_Principle();

    Console.WriteLine("\n===== OPEN/CLOSED PRINCIPLE =====");
    OCP.Open_Closed_Principle();

    Console.WriteLine("\n===== LISKOV SUBSTITUTION PRINCIPLE =====");
    LSP.Liskov_Substitution_Principle();

    Console.WriteLine("\n===== INTERFACE SEGREGATION PRINCIPLE =====");
    ISP.Interface_Segregation_Principle();

    Console.WriteLine("\n===== DEPENDENCY INVERSION PRINCIPLE =====");
    DIP.Dependency_Inversion_Principle();
}



