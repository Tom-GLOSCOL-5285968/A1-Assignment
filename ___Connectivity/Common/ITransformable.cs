using System;
using UnityEngine;

namespace Studio.Common
{
	// Token: 0x02000005 RID: 5
	public interface ITransformable
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4
		// (set) Token: 0x06000005 RID: 5
		Matrix4x4 TransformMatrix { get; set; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000006 RID: 6
		// (remove) Token: 0x06000007 RID: 7
		event Action TransformChanged;
	}
}
