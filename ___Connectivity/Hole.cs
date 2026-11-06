using System;

namespace Studio.Connectivity
{
	// Token: 0x02000049 RID: 73
	public class Hole : Connectivity<Hole>, IMatrixConnectivity
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00005B16 File Offset: 0x00003D16
		public int Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00005B1E File Offset: 0x00003D1E
		public int Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00005B26 File Offset: 0x00003D26
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00005B30 File Offset: 0x00003D30
		public MatrixItem[,] MatrixItems
		{
			get
			{
				return this._matrixItemArray;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._matrixItemArray = value;
				MatrixItem[,] matrixItemArray = this._matrixItemArray;
				this._height = ((matrixItemArray != null) ? matrixItemArray.GetLength(0) : 0);
				MatrixItem[,] matrixItemArray2 = this._matrixItemArray;
				this._width = ((matrixItemArray2 != null) ? matrixItemArray2.GetLength(1) : 0);
				if (this._height > 0)
				{
					this._height--;
				}
				if (this._width > 0)
				{
					this._width--;
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005BAD File Offset: 0x00003DAD
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00005BB5 File Offset: 0x00003DB5
		public HoleType HoleType
		{
			get
			{
				return this._holeType;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._holeType = value;
				this._subType = (int)this._holeType;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00005BD3 File Offset: 0x00003DD3
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00005BDB File Offset: 0x00003DDB
		public override int SubType
		{
			get
			{
				return this._subType;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._subType = value;
				this._holeType = (HoleType)this._subType;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00005BF9 File Offset: 0x00003DF9
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Hole;
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005C00 File Offset: 0x00003E00
		public Hole()
		{
			this.MatrixItems = new MatrixItem[0, 0];
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00005C18 File Offset: 0x00003E18
		public override bool CopyInto(Hole destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			int height = this.Height;
			int width = this.Width;
			destination.MatrixItems = new MatrixItem[height + 1, width + 1];
			destination._holeType = this._holeType;
			for (int i = 0; i < height + 1; i++)
			{
				for (int j = 0; j < width + 1; j++)
				{
					destination._matrixItemArray[i, j] = new MatrixItem(this._matrixItemArray[i, j], destination);
				}
			}
			return true;
		}

		// Token: 0x040000E4 RID: 228
		private int _height;

		// Token: 0x040000E5 RID: 229
		private int _width;

		// Token: 0x040000E6 RID: 230
		private MatrixItem[,] _matrixItemArray;

		// Token: 0x040000E7 RID: 231
		private HoleType _holeType;
	}
}
