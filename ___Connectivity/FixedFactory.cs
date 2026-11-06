using System;
using Studio.Common.Factory;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000041 RID: 65
	public class FixedFactory : BaseFactory<Fixed>
	{
		// Token: 0x0600011A RID: 282 RVA: 0x000054C0 File Offset: 0x000036C0
		public FixedFactory(DiContainer container) : base(container)
		{
		}
	}
}
