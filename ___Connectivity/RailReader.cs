using System;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000053 RID: 83
	public class RailReader : ConnectivityReader
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x0000755F File Offset: 0x0000575F
		public RailReader(IFactory<Rail> factory)
		{
			this._factory = factory;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000756E File Offset: 0x0000576E
		public override Type[] ReadableTypes
		{
			get
			{
				return RailReader.s_ReadableTypes;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00007575 File Offset: 0x00005775
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return RailReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000757C File Offset: 0x0000577C
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return RailReader.s_OldReadableTypes;
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00007584 File Offset: 0x00005784
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Rail rail = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, rail))
			{
				return false;
			}
			physicsObject = rail;
			Connectivity connectivity = rail;
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			connectivity.Length = float.Parse(tokens[currentIndex]);
			rail.ReadOnly = true;
			return true;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000075DC File Offset: 0x000057DC
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Rail rail = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, rail))
			{
				return false;
			}
			physicsObject = rail;
			rail.Length = readerData.BinaryReader.ReadSingle();
			base.TryReadFileNameFromBinary(readerData, rail);
			rail.ReadOnly = true;
			return true;
		}

		// Token: 0x0400010B RID: 267
		private readonly IFactory<Rail> _factory;

		// Token: 0x0400010C RID: 268
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Rail)
		};

		// Token: 0x0400010D RID: 269
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Rail
		};

		// Token: 0x0400010E RID: 270
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.Rail
		};
	}
}
