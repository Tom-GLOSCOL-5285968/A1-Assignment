using System;
using System.Collections.Generic;
using System.IO;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000027 RID: 39
	public class ConnectivityFileReader : IPhysicsFileReader
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002DEA File Offset: 0x00000FEA
		public Type ReadableType
		{
			get
			{
				return typeof(ConnectivityFile);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002DF6 File Offset: 0x00000FF6
		public PhysicsType ReadableFileType
		{
			get
			{
				return PhysicsType.Connectivity;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002DF9 File Offset: 0x00000FF9
		public ConnectivityFileReader(IFactory<ConnectivityFile> factory, ConnectivityReaderMap readersMap)
		{
			this._factory = factory;
			this._readerMap = readersMap;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002E10 File Offset: 0x00001010
		public bool TryReadFile(StringReaderData readerData, out PhysicsFile physicsFile)
		{
			ConnectivityFile connectivityFile = this._factory.Create();
			physicsFile = connectivityFile;
			List<IConnectivity> list = new List<IConnectivity>();
			string[] tokens = readerData.Tokens;
			for (int i = 0; i < tokens.Length; i++)
			{
				string[] array = tokens[i].Split(null, StringSplitOptions.RemoveEmptyEntries);
				IPhysicsReader physicsReader;
				IPhysics physics;
				if (this._readerMap.TryGetConnectivityReader(int.Parse(array[0]), out physicsReader) && physicsReader.TryReadString(new StringReaderData(0, array, 0), out physics))
				{
					Connectivity connectivity = physics as Connectivity;
					if (connectivity != null)
					{
						list.Add(connectivity);
					}
				}
			}
			connectivityFile.ConnectivityList = list;
			return true;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002E9C File Offset: 0x0000109C
		public bool TryReadFile(BinaryReaderData readerData, out PhysicsFile physicsFile)
		{
			ConnectivityFile connectivityFile = this._factory.Create();
			physicsFile = connectivityFile;
			List<IConnectivity> list = new List<IConnectivity>();
			BinaryReader binaryReader = readerData.BinaryReader;
			while (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length)
			{
				int connectivityTypeInt = (readerData.SerializationVersion >= 1) ? readerData.BinaryReader.ReadInt32() : ((int)readerData.BinaryReader.ReadInt16());
				IPhysicsReader physicsReader;
				IPhysics physics;
				if (this._readerMap.TryGetConnectivityReader(connectivityTypeInt, out physicsReader) && physicsReader.TryReadBinary(readerData, out physics))
				{
					Connectivity connectivity = physics as Connectivity;
					if (connectivity != null)
					{
						list.Add(connectivity);
					}
				}
			}
			connectivityFile.ConnectivityList = list;
			return true;
		}

		// Token: 0x0400009D RID: 157
		private readonly IFactory<ConnectivityFile> _factory;

		// Token: 0x0400009E RID: 158
		private readonly ConnectivityReaderMap _readerMap;
	}
}
