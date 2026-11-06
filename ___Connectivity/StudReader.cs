using System;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000055 RID: 85
	public class StudReader : ConnectivityReader
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x000077CE File Offset: 0x000059CE
		public StudReader(IFactory<Stud> factory)
		{
			this._factory = factory;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x000077DD File Offset: 0x000059DD
		public override Type[] ReadableTypes
		{
			get
			{
				return StudReader.s_ReadableTypes;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000077E4 File Offset: 0x000059E4
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return StudReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x000077EB File Offset: 0x000059EB
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return StudReader.s_OldReadableTypes;
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000077F4 File Offset: 0x000059F4
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Stud stud = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, stud))
			{
				return false;
			}
			physicsObject = stud;
			MatrixItem[,] matrixItems;
			if (MatrixItemReader.TryParseMatrixItemArrayFromString(readerData, stud, out matrixItems))
			{
				stud.MatrixItems = matrixItems;
			}
			stud.ReadOnly = true;
			return true;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000783C File Offset: 0x00005A3C
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Stud stud = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, stud))
			{
				return false;
			}
			physicsObject = stud;
			MatrixItem[,] matrixItems;
			if (MatrixItemReader.TryParseMatrixItemsFromBinary(readerData, stud, out matrixItems))
			{
				stud.MatrixItems = matrixItems;
			}
			base.TryReadFileNameFromBinary(readerData, stud);
			stud.ReadOnly = true;
			return true;
		}

		// Token: 0x04000113 RID: 275
		private readonly IFactory<Stud> _factory;

		// Token: 0x04000114 RID: 276
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Stud)
		};

		// Token: 0x04000115 RID: 277
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Stud
		};

		// Token: 0x04000116 RID: 278
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.Stud
		};
	}
}
