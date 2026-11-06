using System;
using System.Collections.Generic;
using System.IO;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000025 RID: 37
	public class ColliderFileReader : IPhysicsFileReader
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002BCD File Offset: 0x00000DCD
		public Type ReadableType
		{
			get
			{
				return typeof(ColliderFile);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002BD9 File Offset: 0x00000DD9
		public PhysicsType ReadableFileType
		{
			get
			{
				return PhysicsType.Collider;
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002BDC File Offset: 0x00000DDC
		public ColliderFileReader(IFactory<ColliderFile> factory, ColliderReaderMap readerMap)
		{
			this._factory = factory;
			this._readerMap = readerMap;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002BF4 File Offset: 0x00000DF4
		public bool TryReadFile(BinaryReaderData readerData, out PhysicsFile physicsFile)
		{
			ColliderFile colliderFile = this._factory.Create();
			physicsFile = colliderFile;
			List<ICollider> list = new List<ICollider>();
			BinaryReader binaryReader = readerData.BinaryReader;
			while (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length)
			{
				int colliderTypeInt = binaryReader.ReadInt32();
				IPhysicsReader physicsReader;
				IPhysics physics;
				if (this._readerMap.TryGetColliderReader(colliderTypeInt, out physicsReader) && physicsReader.TryReadBinary(readerData, out physics))
				{
					ColliderBase colliderBase = physics as ColliderBase;
					if (colliderBase != null)
					{
						list.Add(colliderBase);
					}
				}
			}
			colliderFile.ColliderList = list;
			return true;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002C78 File Offset: 0x00000E78
		public bool TryReadFile(StringReaderData readerData, out PhysicsFile physicsFile)
		{
			ColliderFile colliderFile = this._factory.Create();
			physicsFile = colliderFile;
			List<ICollider> list = new List<ICollider>();
			string[] tokens = readerData.Tokens;
			for (int i = 0; i < tokens.Length; i++)
			{
				string[] array = tokens[i].Split(null, StringSplitOptions.RemoveEmptyEntries);
				IPhysicsReader physicsReader;
				IPhysics physics;
				if (array.Length != 0 && this._readerMap.TryGetColliderReader(int.Parse(array[0]), out physicsReader) && physicsReader.TryReadString(new StringReaderData(0, array, 1), out physics))
				{
					ColliderBase colliderBase = physics as ColliderBase;
					if (colliderBase != null)
					{
						list.Add(colliderBase);
					}
				}
			}
			colliderFile.ColliderList = list;
			return true;
		}

		// Token: 0x04000099 RID: 153
		private readonly IFactory<ColliderFile> _factory;

		// Token: 0x0400009A RID: 154
		private readonly ColliderReaderMap _readerMap;
	}
}
