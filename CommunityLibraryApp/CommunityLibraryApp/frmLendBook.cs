using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommunityLibraryApp
{
    public partial class frmLendBook: Form
    {
        public frmLendBook()
        {
            InitializeComponent();
        }

        private void frmLendBook_Load(object sender, EventArgs e)
        {
            cmbMembers.Items.Clear();
            foreach (var member in LibraryData.Members)
            {
                cmbMembers.Items.Add($"{member.MemberId} - {member.FirstName} {member.LastName}");
            }
        }

        private void btnLendBook_Click(object sender, EventArgs e)
        {
            if (cmbMembers.SelectedItem == null || string.IsNullOrWhiteSpace(txtBookTitle.Text))
            {
                MessageBox.Show("Please select a member and enter a book title.");
                return;
            }

            int memberId = int.Parse(cmbMembers.SelectedItem.ToString().Split('-')[0].Trim());
            int newLoanId = LibraryData.Loans.Count + 1;

            BookLoan newLoan = new BookLoan(newLoanId, txtBookTitle.Text, DateTime.Today, dtpReturnDate.Value, memberId);
            LibraryData.Loans.Add(newLoan);

            MessageBox.Show("Book loan recorded successfully.");
            txtBookTitle.Clear();
        }
    }
}
