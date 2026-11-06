using System;
using System.Collections.Generic;

namespace Studio.Connectivity
{
	// Token: 0x0200003D RID: 61
	public class ConnectivityReaderMap
	{
		// Token: 0x0600010F RID: 271 RVA: 0x000053A8 File Offset: 0x000035A8
		public ConnectivityReaderMap(List<ConnectivityReader> connectivityReaderList)
		{
			this._connectivityReadersMap = new Dictionary<int, IPhysicsReader>(connectivityReaderList.Count * 2);
			for (int i = 0; i < connectivityReaderList.Count; i++)
			{
				ConnectivityReader connectivityReader = connectivityReaderList[i];
				ConnectivityType[] readableConnectivityTypes = connectivityReader.ReadableConnectivityTypes;
				for (int j = 0; j < readableConnectivityTypes.Length; j++)
				{
					this._connectivityReadersMap[(int)readableConnectivityTypes[j]] = connectivityReader;
				}
				V0PhysicalType[] oldReadableTypes = connectivityReader.OldReadableTypes;
				for (int k = 0; k < oldReadableTypes.Length; k++)
				{
					this._connectivityReadersMap[(int)oldReadableTypes[k]] = connectivityReader;
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005439 File Offset: 0x00003639
		public void RegisterConnectivityReader(int connectivityTypeInt, IPhysicsReader reader)
		{
			this._connectivityReadersMap[connectivityTypeInt] = reader;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005448 File Offset: 0x00003648
		public void RegisterConnectivityReader(ConnectivityType type, IPhysicsReader reader)
		{
			this.RegisterConnectivityReader((int)type, reader);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005452 File Offset: 0x00003652
		public void DeregisterConnectivityReader(int connectivityTypeInt)
		{
			this._connectivityReadersMap.Remove(connectivityTypeInt);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005461 File Offset: 0x00003661
		public void DeregisterConnectivityReader(ConnectivityType type)
		{
			this._connectivityReadersMap.Remove((int)type);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005470 File Offset: 0x00003670
		public IPhysicsReader GetConnectivityReader(int connectivityTypeInt)
		{
			IPhysicsReader result;
			this._connectivityReadersMap.TryGetValue(connectivityTypeInt, out result);
			return result;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000548D File Offset: 0x0000368D
		public IPhysicsReader GetConnectivityReader(ConnectivityType type)
		{
			return this.GetConnectivityReader((int)type);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005496 File Offset: 0x00003696
		public bool TryGetConnectivityReader(int connectivityTypeInt, out IPhysicsReader reader)
		{
			return this._connectivityReadersMap.TryGetValue(connectivityTypeInt, out reader);
		}

		// Token: 0x040000DB RID: 219
		private readonly Dictionary<int, IPhysicsReader> _connectivityReadersMap;
	}
}
