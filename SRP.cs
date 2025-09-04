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
        public class SRP
        {
            public static void Single_Responsibility_Principle() // Each class has a single responsibility
            {

                Invoice invoice = new Invoice(101, 5, 1000); // 5 items * 1000
                InvoiceCalculator calculator = new InvoiceCalculator();
                double total = calculator.CalculateTotal(invoice);

                InvoicePrinter printer = new InvoicePrinter();
                printer.Print(invoice, total);

                InvoiceSaver saver = new InvoiceSaver();
                saver.Save(invoice, total);
            }
        }

        public class Invoice
        {
            public int Id { get; }
            public int Quantity { get; }
            public double PricePerItem { get; }

            public Invoice(int id, int quantity, double pricePerItem)
            {
                Id = id;
                Quantity = quantity;
                PricePerItem = pricePerItem;
            }
        }

        public class InvoiceCalculator
        {
            public double CalculateTotal(Invoice invoice) =>
                invoice.Quantity * invoice.PricePerItem;
        }

        public class InvoicePrinter
        {
            public void Print(Invoice invoice, double total) =>
                Console.WriteLine($"Invoice {invoice.Id}: Quantity={invoice.Quantity}, " +
                                  $"Price={invoice.PricePerItem}, Total={total}");
        }

        public class InvoiceSaver
        {
            public void Save(Invoice invoice, double total) =>
                Console.WriteLine($"Invoice {invoice.Id} saved in DB with total {total}");
        }
    }

}
