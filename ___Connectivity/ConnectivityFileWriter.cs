using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x02000028 RID: 40
	public class ConnectivityFileWriter : IPhysicsWriter
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002F3A File Offset: 0x0000113A
		public Type[] WritableTypes
		{
			get
			{
				return this.s_WritableTypes;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002F42 File Offset: 0x00001142
		public ConnectivityFileWriter(PhysicsWriterMap writerMap)
		{
			this._writerMap = writerMap;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002F6C File Offset: 0x0000116C
		public void WriteToString(object obj, StringBuilder sb)
		{
			ConnectivityFile connectivityFile = obj as ConnectivityFile;
			if (connectivityFile == null)
			{
				return;
			}
			List<IConnectivity> connectivityList = connectivityFile.ConnectivityList;
			for (int i = 0; i < connectivityList.Count; i++)
			{
				IConnectivity connectivity = connectivityList[i];
				IPhysicsWriter physicsWriter;
				if (this._writerMap.TryGetWriter(connectivity.GetType(), out physicsWriter))
				{
					physicsWriter.WriteToString(connectivity, sb);
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002FC4 File Offset: 0x000011C4
		public void WriteToBinary(object obj, BinaryWriter bw)
		{
			ConnectivityFile connectivityFile = obj as ConnectivityFile;
			if (connectivityFile == null)
			{
				return;
			}
			List<IConnectivity> connectivityList = connectivityFile.ConnectivityList;
			for (int i = 0; i < connectivityList.Count; i++)
			{
				IConnectivity connectivity = connectivityList[i];
				IPhysicsWriter physicsWriter;
				if (this._writerMap.TryGetWriter(connectivity.GetType(), out physicsWriter))
				{
					physicsWriter.WriteToBinary(connectivity, bw);
				}
			}
		}

		// Token: 0x0400009F RID: 159
		protected readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(ConnectivityFile)
		};

		// Token: 0x040000A0 RID: 160
		private readonly PhysicsWriterMap _writerMap;
	}
}
