using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Store
{
	public  class RoleNames
	{
		public const string Member = "Member";
		public const string Coach = "Coach";
		public const string Admin = "Admin";

		public const string MemberOrCoach = Member + "," + Coach;
		public const string MemberOrAdmin = Member + "," + Admin;
		public const string CoachOrAdmin = Coach + "," + Admin;
	}
}
