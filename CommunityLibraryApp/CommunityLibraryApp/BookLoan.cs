using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityLibraryApp
{
    public class BookLoan
    {
        public int LoanId { get; set; }
        public string BookTitle { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int MemberId { get; set; }

        public BookLoan(int loanId, string bookTitle, DateTime loanDate, DateTime returnDate, int memberId)
        {
            LoanId = loanId;
            BookTitle = bookTitle;
            LoanDate = loanDate;
            ReturnDate = returnDate;
            MemberId = memberId;
        }

        public override bool Equals(object obj)
        {
            if (obj is BookLoan otherLoan)
            {
                return LoanId == otherLoan.LoanId;
            }
            return false;
        }

        public override string ToString()
        {
            return $"LoanID: {LoanId} | Title: {BookTitle} | Loaned: {LoanDate.ToShortDateString()} | Return: {ReturnDate.ToShortDateString()}";
        }
    }

}
