using System;
using Studio.Common.Factory;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x0200003F RID: 63
	public class BallFactory : BaseFactory<Ball>
	{
		// Token: 0x06000118 RID: 280 RVA: 0x000054AE File Offset: 0x000036AE
		public BallFactory(DiContainer container) : base(container)
		{
		}
	}
}
