using System;
using System.Collections.Generic;

namespace Studio.Connectivity
{
	// Token: 0x02000006 RID: 6
	public class ConnectivityDatabase : PhysicsBaseDatabase<IConnectivity, ConnectivityFile>
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002416 File Offset: 0x00000616
		public ConnectivityDatabase(PhysicsFileReaderQueue readerQueue) : base(readerQueue)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000241F File Offset: 0x0000061F
		protected override List<IConnectivity> GetListFromFile(ConnectivityFile file)
		{
			if (file == null)
			{
				return null;
			}
			return file.ConnectivityList;
		}
	}
}
