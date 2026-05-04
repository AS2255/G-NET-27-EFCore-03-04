using BankSystem.Data;
using BankSystem.UI;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BankDbContext();

            var menu = new Menu(context);
            menu.Start();
        }
    }
}
