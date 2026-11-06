using System;
using System.Collections.Generic;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000051 RID: 81
	public class HoleReader : ConnectivityReader
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00007133 File Offset: 0x00005333
		public HoleReader(IFactory<Hole> factory)
		{
			this._factory = factory;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00007142 File Offset: 0x00005342
		public override Type[] ReadableTypes
		{
			get
			{
				return HoleReader.s_ReadableTypes;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00007149 File Offset: 0x00005349
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return HoleReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00007150 File Offset: 0x00005350
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return HoleReader.s_OldReadableTypes;
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00007158 File Offset: 0x00005358
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Hole hole = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, hole))
			{
				return false;
			}
			this.CorrectSubType(hole);
			physicsObject = hole;
			MatrixItem[,] matrixItems;
			if (MatrixItemReader.TryParseMatrixItemArrayFromString(readerData, hole, out matrixItems))
			{
				hole.MatrixItems = matrixItems;
			}
			hole.ReadOnly = true;
			return true;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000071A4 File Offset: 0x000053A4
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Hole hole = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, hole))
			{
				return false;
			}
			physicsObject = hole;
			this.CorrectSubType(hole);
			MatrixItem[,] matrixItems;
			if (MatrixItemReader.TryParseMatrixItemsFromBinary(readerData, hole, out matrixItems))
			{
				hole.MatrixItems = matrixItems;
			}
			base.TryReadFileNameFromBinary(readerData, hole);
			hole.ReadOnly = true;
			return true;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000071F8 File Offset: 0x000053F8
		private void CorrectSubType(Hole hole)
		{
			if (hole.HoleType > HoleType.ReservedV0HT23)
			{
				return;
			}
			hole.HoleType = HoleReader.s_SubTypeMap[hole.HoleType];
		}

		// Token: 0x04000104 RID: 260
		private static readonly Dictionary<HoleType, HoleType> s_SubTypeMap = new Dictionary<HoleType, HoleType>
		{
			{
				HoleType.ReservedV0HT20,
				HoleType.Brick
			},
			{
				HoleType.ReservedV0HT21,
				HoleType.Plate
			},
			{
				HoleType.ReservedV0HT22,
				HoleType.TechPinSocket
			},
			{
				HoleType.ReservedV0HT23,
				HoleType.Bar
			}
		};

		// Token: 0x04000105 RID: 261
		private readonly IFactory<Hole> _factory;

		// Token: 0x04000106 RID: 262
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Hole)
		};

		// Token: 0x04000107 RID: 263
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Hole
		};

		// Token: 0x04000108 RID: 264
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.Hole
		};
	}
}
