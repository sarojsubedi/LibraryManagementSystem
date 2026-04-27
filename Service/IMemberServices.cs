using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Service
{
    internal interface IMemberServices
    {
        public void AddMembers();
        public void EditMembers();
        public void DeleteMembers();
        public void ViewAllMembers();
        public void RenewMembers();
        public void MembershipDuration();
        public void MembershipType();
    }
}
