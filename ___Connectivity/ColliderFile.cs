using System;
using System.Collections.Generic;
using Studio.Common;

namespace Studio.Connectivity
{
	// Token: 0x0200002F RID: 47
	public class ColliderFile : PhysicsFile, ICopier<ColliderFile>
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000036B5 File Offset: 0x000018B5
		// (set) Token: 0x06000096 RID: 150 RVA: 0x000036BD File Offset: 0x000018BD
		public List<ICollider> ColliderList
		{
			get
			{
				return this._colliderList;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._colliderList = value;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000036CF File Offset: 0x000018CF
		public ColliderFile()
		{
			this._fileType = PhysicsType.Collider;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000036DE File Offset: 0x000018DE
		public bool CopyInto(ColliderFile destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			destination._colliderList = new List<ICollider>(this._colliderList);
			return true;
		}

		// Token: 0x040000AD RID: 173
		private List<ICollider> _colliderList;
	}
}
