using System;
using System.Collections.Generic;
using Studio.Common;

namespace Studio.Connectivity
{
	// Token: 0x0200003B RID: 59
	public class ConnectivityFile : PhysicsFile, ICopier<ConnectivityFile>
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000052EA File Offset: 0x000034EA
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000052F2 File Offset: 0x000034F2
		public List<IConnectivity> ConnectivityList
		{
			get
			{
				return this._connectivityList;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._connectivityList = value;
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005304 File Offset: 0x00003504
		public ConnectivityFile()
		{
			this._fileType = PhysicsType.Connectivity;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005313 File Offset: 0x00003513
		public bool CopyInto(ConnectivityFile destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			destination._connectivityList = new List<IConnectivity>(this._connectivityList);
			return true;
		}

		// Token: 0x040000D4 RID: 212
		private List<IConnectivity> _connectivityList;
	}
}
