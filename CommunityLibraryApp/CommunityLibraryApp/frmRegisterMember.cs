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
    public partial class frmRegisterMember: Form
    {
        public frmRegisterMember()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            int newId = LibraryData.Members.Count + 1;
            Member newMember = new Member(newId, txtFirstName.Text, txtLastName.Text, txtEmail.Text, txtPhone.Text);
            LibraryData.Members.Add(newMember);

            MessageBox.Show("Member registered successfully!");
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
       }

        
    }
}
