using System;

namespace Studio.Connectivity
{
	// Token: 0x02000016 RID: 22
	public interface ICollider : IPhysics
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000023 RID: 35
		ColliderType ColliderType { get; }
	}
}
