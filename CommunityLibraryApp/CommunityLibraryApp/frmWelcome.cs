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
    public partial class frmWelcome: Form
    {
        public frmWelcome()
        {
            InitializeComponent();
        }

        private void btnRegisterMember_Click(object sender, EventArgs e)
        {
            frmRegisterMember registerForm = new frmRegisterMember();
            registerForm.ShowDialog();
        }

        private void btnLendBook_Click(object sender, EventArgs e)
        {
            frmLendBook lendForm = new frmLendBook();
            lendForm.ShowDialog();
        }

        private void btnLoanReport_Click(object sender, EventArgs e)
        {
            frmLoanReport reportForm = new frmLoanReport();
            reportForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
        
    }
}
