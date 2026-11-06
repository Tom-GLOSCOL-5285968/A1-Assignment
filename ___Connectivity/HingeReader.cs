using System;
using System.IO;
using Studio.Common;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000050 RID: 80
	public class HingeReader : ConnectivityReader
	{
		// Token: 0x0600019E RID: 414 RVA: 0x00006F87 File Offset: 0x00005187
		public HingeReader(IFactory<Hinge> factory)
		{
			this._factory = factory;
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00006F96 File Offset: 0x00005196
		public override Type[] ReadableTypes
		{
			get
			{
				return HingeReader.s_ReadableTypes;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00006F9D File Offset: 0x0000519D
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return HingeReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00006FA4 File Offset: 0x000051A4
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return HingeReader.s_OldReadableTypes;
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00006FAC File Offset: 0x000051AC
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Hinge hinge = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, hinge))
			{
				return false;
			}
			physicsObject = hinge;
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			hinge.FlipLimitMax = float.Parse(tokens[currentIndex++]);
			hinge.FlipLimitMin = float.Parse(tokens[currentIndex++]);
			hinge.LimitMax = float.Parse(tokens[currentIndex++]);
			hinge.LimitMin = float.Parse(tokens[currentIndex++]);
			hinge.IsOriented = BoolUtility.Parse(tokens[currentIndex++]);
			hinge.Tag = tokens[currentIndex++];
			readerData.CurrentIndex = currentIndex;
			hinge.ReadOnly = true;
			return true;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000705C File Offset: 0x0000525C
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Hinge hinge = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, hinge))
			{
				return false;
			}
			physicsObject = hinge;
			BinaryReader binaryReader = readerData.BinaryReader;
			hinge.FlipLimitMax = binaryReader.ReadSingle();
			hinge.FlipLimitMin = binaryReader.ReadSingle();
			hinge.LimitMax = binaryReader.ReadSingle();
			hinge.LimitMin = binaryReader.ReadSingle();
			hinge.IsOriented = binaryReader.ReadBoolean();
			if (readerData.SerializationVersion > 0 && binaryReader.ReadBoolean())
			{
				hinge.Tag = binaryReader.ReadString();
			}
			base.TryReadFileNameFromBinary(readerData, hinge);
			hinge.ReadOnly = true;
			return true;
		}

		// Token: 0x04000100 RID: 256
		private readonly IFactory<Hinge> _factory;

		// Token: 0x04000101 RID: 257
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Hinge)
		};

		// Token: 0x04000102 RID: 258
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Hinge
		};

		// Token: 0x04000103 RID: 259
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.Hinge
		};
	}
}
