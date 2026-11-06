using System;
using Studio.Common.IO;

namespace Studio.Connectivity
{
	// Token: 0x02000009 RID: 9
	public class PhysicsDatabaseSettings : IPhysicsDatabaseSettings
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002564 File Offset: 0x00000764
		public IFileSystem FileSystem { get; }

		// Token: 0x06000014 RID: 20 RVA: 0x0000256C File Offset: 0x0000076C
		public PhysicsDatabaseSettings(IFileSystem fileSystem)
		{
			this.FileSystem = fileSystem;
		}
	}
}
