using LibraryManagementSystem_LLD.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Services.Managers
{
    public class MemberManager
    {
        private readonly ConcurrentDictionary<int, Member> _members = new();

        public void RegisterMember(Member member)
        {
            _members[member.MemberId] = member;
        }

        public Member GetMember(int id) => _members[id];
    }
}
