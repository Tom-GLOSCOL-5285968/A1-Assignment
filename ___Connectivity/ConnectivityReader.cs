using System;

namespace Studio.Connectivity
{
	// Token: 0x0200004E RID: 78
	public abstract class ConnectivityReader : PhysicsBaseReader
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000192 RID: 402
		public abstract ConnectivityType[] ReadableConnectivityTypes { get; }

		// Token: 0x06000193 RID: 403 RVA: 0x00006D68 File Offset: 0x00004F68
		protected override bool TryReadBaseDataFromString(StringReaderData readerData, IPhysics physicsObject)
		{
			Connectivity connectivity = physicsObject as Connectivity;
			if (connectivity == null)
			{
				return false;
			}
			int num = readerData.CurrentIndex + 1;
			readerData.CurrentIndex = num;
			int currentIndex = num;
			string[] tokens = readerData.Tokens;
			connectivity.SubType = int.Parse(tokens[currentIndex++]);
			readerData.CurrentIndex = currentIndex;
			if (!base.TryReadBaseDataFromString(readerData, physicsObject))
			{
				return false;
			}
			connectivity.FileName = tokens[tokens.Length - 1];
			return true;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00006DD0 File Offset: 0x00004FD0
		protected override bool TryReadBaseDataFromBinary(BinaryReaderData readerData, IPhysics physicsObject)
		{
			Connectivity connectivity = physicsObject as Connectivity;
			if (connectivity == null)
			{
				return false;
			}
			connectivity.SubType = ((readerData.SerializationVersion > 0) ? readerData.BinaryReader.ReadInt32() : ((int)readerData.BinaryReader.ReadInt16()));
			return base.TryReadBaseDataFromBinary(readerData, physicsObject);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00006E1D File Offset: 0x0000501D
		protected void TryReadFileNameFromBinary(BinaryReaderData readerData, Connectivity connectivity)
		{
			if (readerData.SerializationVersion < 1)
			{
				return;
			}
			if (readerData.BinaryReader.ReadBoolean())
			{
				connectivity.FileName = readerData.BinaryReader.ReadString();
			}
		}
	}
}
