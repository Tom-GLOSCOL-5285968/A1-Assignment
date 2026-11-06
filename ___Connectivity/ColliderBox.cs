using System;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200002E RID: 46
	public class ColliderBox : ColliderBase
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000364F File Offset: 0x0000184F
		public float Volume
		{
			get
			{
				return 2f * this.Extents.x * (2f * this.Extents.y) * (2f * this.Extents.z);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003686 File Offset: 0x00001886
		public override ColliderType ColliderType
		{
			get
			{
				return ColliderType.Box;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000368D File Offset: 0x0000188D
		public ColliderBox()
		{
			this.Extents = Vector3.zero;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000036A0 File Offset: 0x000018A0
		public ColliderBox(ColliderBox original) : base(original)
		{
			this.Extents = original.Extents;
		}

		// Token: 0x040000AC RID: 172
		public Vector3 Extents;
	}
}
