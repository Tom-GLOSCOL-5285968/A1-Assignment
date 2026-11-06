using System;
using System.IO;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x0200004F RID: 79
	public class FixedReader : ConnectivityReader
	{
		// Token: 0x06000197 RID: 407 RVA: 0x00006E4F File Offset: 0x0000504F
		public FixedReader(IFactory<Fixed> factory)
		{
			this._factory = factory;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00006E5E File Offset: 0x0000505E
		public override Type[] ReadableTypes
		{
			get
			{
				return FixedReader.s_ReadableTypes;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00006E65 File Offset: 0x00005065
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return FixedReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00006E6C File Offset: 0x0000506C
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return FixedReader.s_OldReadableTypes;
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00006E74 File Offset: 0x00005074
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Fixed @fixed = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, @fixed))
			{
				return false;
			}
			physicsObject = @fixed;
			Fixed fixed2 = @fixed;
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			fixed2.Axes = int.Parse(tokens[currentIndex]);
			@fixed.Tag = readerData.Tokens[readerData.CurrentIndex];
			@fixed.ReadOnly = true;
			return true;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00006EE0 File Offset: 0x000050E0
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Fixed @fixed = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, @fixed))
			{
				return false;
			}
			physicsObject = @fixed;
			BinaryReader binaryReader = readerData.BinaryReader;
			@fixed.Axes = (int)binaryReader.ReadInt16();
			if (readerData.SerializationVersion > 0 && binaryReader.ReadBoolean())
			{
				@fixed.Tag = binaryReader.ReadString();
			}
			base.TryReadFileNameFromBinary(readerData, @fixed);
			@fixed.ReadOnly = true;
			return true;
		}

		// Token: 0x040000FC RID: 252
		private readonly IFactory<Fixed> _factory;

		// Token: 0x040000FD RID: 253
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Fixed)
		};

		// Token: 0x040000FE RID: 254
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Fixed
		};

		// Token: 0x040000FF RID: 255
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.Fixed
		};
	}
}
