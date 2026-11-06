using System;
using System.Collections.Generic;
using System.IO;
using Studio.Common;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x0200004C RID: 76
	public class AxleReader : ConnectivityReader
	{
		// Token: 0x06000181 RID: 385 RVA: 0x0000683A File Offset: 0x00004A3A
		public AxleReader(IFactory<Axle> factory)
		{
			this._factory = factory;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00006849 File Offset: 0x00004A49
		public override Type[] ReadableTypes
		{
			get
			{
				return AxleReader.s_ReadableTypes;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00006850 File Offset: 0x00004A50
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return AxleReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00006857 File Offset: 0x00004A57
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return AxleReader.s_OldReadableTypes;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006860 File Offset: 0x00004A60
		public static int GetV0AxleType(int connSubType)
		{
			AxleType result;
			if (!AxleReader.s_ReservedV0SubTypeMap.TryGetValue((AxleType)connSubType, out result))
			{
				throw new Exception("Invalid axle type.");
			}
			return (int)result;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006888 File Offset: 0x00004A88
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Axle axle = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, axle))
			{
				return false;
			}
			physicsObject = axle;
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			axle.IsStartCapped = BoolUtility.Parse(tokens[currentIndex++]);
			axle.IsEndCapped = BoolUtility.Parse(tokens[currentIndex++]);
			axle.Length = float.Parse(tokens[currentIndex++]) * 25f;
			axle.IsGrabbing = BoolUtility.Parse(tokens[currentIndex++]);
			axle.IsGrabbingRequired = BoolUtility.Parse(tokens[currentIndex++]);
			this.CorrectSubType(axle);
			axle.IsGrabbing = (axle.AxleType == AxleType.Clip);
			axle.IsCrossType = this.IsCrossType(axle);
			axle.ReadOnly = true;
			readerData.CurrentIndex = currentIndex;
			return true;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006958 File Offset: 0x00004B58
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Axle axle = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, axle))
			{
				return false;
			}
			physicsObject = axle;
			BinaryReader binaryReader = readerData.BinaryReader;
			axle.IsStartCapped = binaryReader.ReadBoolean();
			axle.IsEndCapped = binaryReader.ReadBoolean();
			axle.Length = Studio.Common.Math.RoundFloat(binaryReader.ReadSingle(), 0.0001f);
			axle.IsGrabbing = binaryReader.ReadBoolean();
			axle.IsGrabbingRequired = binaryReader.ReadBoolean();
			this.CorrectSubType(axle);
			axle.IsGrabbing = (axle.AxleType == AxleType.Clip);
			axle.IsCrossType = this.IsCrossType(axle);
			base.TryReadFileNameFromBinary(readerData, axle);
			axle.ReadOnly = true;
			return true;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006A07 File Offset: 0x00004C07
		private void CorrectSubType(Axle axle)
		{
			if (axle.AxleType > AxleType.ReservedV0AT17)
			{
				return;
			}
			axle.AxleType = AxleReader.s_SubTypeMap[axle.AxleType];
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006A2A File Offset: 0x00004C2A
		private bool IsCrossType(Axle axle)
		{
			return (axle.AxleType & (AxleType.AxleSocket | AxleType.Axle | AxleType.AxleWithGuard)) > (AxleType)0;
		}

		// Token: 0x040000F0 RID: 240
		private const float k_LengthPrecision = 0.0001f;

		// Token: 0x040000F1 RID: 241
		private static readonly Dictionary<AxleType, AxleType> s_SubTypeMap = new Dictionary<AxleType, AxleType>
		{
			{
				AxleType.ReservedV0AT2,
				AxleType.TechnicPinSocket
			},
			{
				AxleType.ReservedV0AT3,
				AxleType.TechnicPin
			},
			{
				AxleType.ReservedV0AT5,
				AxleType.TechnicPinWOHole
			},
			{
				AxleType.ReservedV0AT6,
				AxleType.AxleSocket
			},
			{
				AxleType.ReservedV0AT7,
				AxleType.Axle
			},
			{
				AxleType.ReservedV0AT9,
				AxleType.AxleWithGuard
			},
			{
				AxleType.ReservedV0AT10,
				AxleType.RoundHole
			},
			{
				AxleType.ReservedV0AT11,
				AxleType.BarForRoundHole
			},
			{
				AxleType.ReservedV0AT12,
				AxleType.Clip
			},
			{
				AxleType.ReservedV0AT13,
				AxleType.Bar
			},
			{
				AxleType.ReservedV0AT14,
				AxleType.PinSocket
			},
			{
				AxleType.ReservedV0AT15,
				AxleType.BarWithPinSocket
			},
			{
				AxleType.ReservedV0AT17,
				AxleType.Pin
			}
		};

		// Token: 0x040000F2 RID: 242
		private static readonly Dictionary<AxleType, AxleType> s_ReservedV0SubTypeMap = new Dictionary<AxleType, AxleType>
		{
			{
				AxleType.TechnicPinSocket,
				AxleType.ReservedV0AT2
			},
			{
				AxleType.TechnicPin,
				AxleType.ReservedV0AT3
			},
			{
				AxleType.TechnicPinWOHole,
				AxleType.ReservedV0AT5
			},
			{
				AxleType.AxleSocket,
				AxleType.ReservedV0AT6
			},
			{
				AxleType.Axle,
				AxleType.ReservedV0AT7
			},
			{
				AxleType.AxleWithGuard,
				AxleType.ReservedV0AT9
			},
			{
				AxleType.RoundHole,
				AxleType.ReservedV0AT10
			},
			{
				AxleType.BarForRoundHole,
				AxleType.ReservedV0AT11
			},
			{
				AxleType.Clip,
				AxleType.ReservedV0AT12
			},
			{
				AxleType.Bar,
				AxleType.ReservedV0AT13
			},
			{
				AxleType.PinSocket,
				AxleType.ReservedV0AT14
			},
			{
				AxleType.BarWithPinSocket,
				AxleType.ReservedV0AT15
			},
			{
				AxleType.Pin,
				AxleType.ReservedV0AT17
			}
		};

		// Token: 0x040000F3 RID: 243
		private readonly IFactory<Axle> _factory;

		// Token: 0x040000F4 RID: 244
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Axle)
		};

		// Token: 0x040000F5 RID: 245
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Axle
		};

		// Token: 0x040000F6 RID: 246
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[1];
	}
}
