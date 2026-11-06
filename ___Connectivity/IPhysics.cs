using System;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200001B RID: 27
	public interface IPhysics
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004A RID: 74
		PhysicsType PhysicsType { get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004B RID: 75
		// (set) Token: 0x0600004C RID: 76
		Matrix4x4 TransformMatrix { get; set; }
	}
}
