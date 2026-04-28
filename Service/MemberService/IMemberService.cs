using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Service.MemberService
{
    public interface IMemberService
    {
        void AddMembers(Member member);
        void EditMembers(Member member);
        void DeleteMembers(Member member);
        List<Member> ViewAllMembers();
        List<Member> SearchMember(string searchParam);
        void RenewMembership(Member member);
    }
}
