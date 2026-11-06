using System;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200002D RID: 45
	public abstract class ColliderBase : ICollider, IPhysics
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003614 File Offset: 0x00001814
		public PhysicsType PhysicsType
		{
			get
			{
				return PhysicsType.Collider;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008C RID: 140
		public abstract ColliderType ColliderType { get; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00003617 File Offset: 0x00001817
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000361F File Offset: 0x0000181F
		public Matrix4x4 TransformMatrix
		{
			get
			{
				return this._transformMatrix;
			}
			set
			{
				this._transformMatrix = value;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003628 File Offset: 0x00001828
		protected ColliderBase()
		{
			this._transformMatrix = Matrix4x4.identity;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000363B File Offset: 0x0000183B
		protected ColliderBase(ColliderBase original)
		{
			this._transformMatrix = original._transformMatrix;
		}

		// Token: 0x040000AB RID: 171
		private Matrix4x4 _transformMatrix;
	}
}
