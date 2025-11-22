using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityLibraryApp
{
    public static class LibraryData
    {
        public static List<Member> Members = new List<Member>();
        public static List<BookLoan> Loans = new List<BookLoan>();

        public static void PopulateLists()
        {
            Members.Add(new Member(1, "John", "Doe", "john@example.com", "1234567890"));
            Members.Add(new Member(2, "Jane", "Smith", "jane@example.com", "0987654321"));

            Loans.Add(new BookLoan(1, "The Great Gatsby", DateTime.Today, DateTime.Today.AddDays(14), 1));
            Loans.Add(new BookLoan(2, "1984", DateTime.Today, DateTime.Today.AddDays(7), 2));
        }
    }

}
