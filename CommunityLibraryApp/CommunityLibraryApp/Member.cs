using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityLibraryApp
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public Member(int memberId, string firstName, string lastName, string email, string phone)
        {
            MemberId = memberId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phone;
        }

        public string OutputObject()
        {
            return $"ID: {MemberId} - {FirstName} {LastName} - {Email} - {PhoneNumber}";
        }
    }

}
