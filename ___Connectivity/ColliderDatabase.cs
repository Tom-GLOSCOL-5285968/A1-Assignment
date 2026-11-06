using System;
using System.Collections.Generic;

namespace Studio.Connectivity
{
	// Token: 0x02000005 RID: 5
	public class ColliderDatabase : PhysicsBaseDatabase<ICollider, ColliderFile>
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002400 File Offset: 0x00000600
		public ColliderDatabase(PhysicsFileReaderQueue readerQueue) : base(readerQueue)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002409 File Offset: 0x00000609
		protected override List<ICollider> GetListFromFile(ColliderFile file)
		{
			if (file == null)
			{
				return null;
			}
			return file.ColliderList;
		}
	}
}
