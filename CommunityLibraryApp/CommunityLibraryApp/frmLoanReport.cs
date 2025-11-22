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
    public partial class frmLoanReport: Form
    {
        public frmLoanReport()
        {
            InitializeComponent();
        }

        private void frmLoanReport_Load(object sender, EventArgs e)
        {
            cmbMembers.Items.Clear();

            foreach (var member in LibraryData.Members)
            {
                cmbMembers.Items.Add($"{member.MemberId} - {member.FirstName} {member.LastName}");
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (cmbMembers.SelectedItem == null)
            {
                MessageBox.Show("Please select a member.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Get MemberId from ComboBox item
            string selected = cmbMembers.SelectedItem.ToString();
            int memberId = int.Parse(selected.Split('-')[0].Trim());

            // Filter loans
            var memberLoans = LibraryData.Loans.Where(l => l.MemberId == memberId).ToList();

            lstLoanTitles.Items.Clear();
            dgvLoanDetails.DataSource = null;

            foreach (var loan in memberLoans)
            {
                lstLoanTitles.Items.Add(loan.BookTitle);
            }

            dgvLoanDetails.DataSource = memberLoans;

            MessageBox.Show($"Total books borrowed: {memberLoans.Count}", "Loan Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    
}
