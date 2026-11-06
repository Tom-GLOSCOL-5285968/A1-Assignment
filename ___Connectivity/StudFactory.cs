using System;
using Studio.Common.Factory;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000046 RID: 70
	public class StudFactory : BaseFactory<Stud>
	{
		// Token: 0x0600011F RID: 287 RVA: 0x000054ED File Offset: 0x000036ED
		public StudFactory(DiContainer container) : base(container)
		{
		}
	}
}
