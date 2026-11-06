using System;

namespace Studio.Connectivity
{
	// Token: 0x02000057 RID: 87
	public class Stud : Connectivity<Stud>, IMatrixConnectivity
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00007FDE File Offset: 0x000061DE
		public int Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00007FE6 File Offset: 0x000061E6
		public int Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00007FEE File Offset: 0x000061EE
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00007FF8 File Offset: 0x000061F8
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00008075 File Offset: 0x00006275
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Stud;
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000807C File Offset: 0x0000627C
		public Stud()
		{
			this.MatrixItems = new MatrixItem[0, 0];
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00008094 File Offset: 0x00006294
		public override bool CopyInto(Stud destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			int height = this.Height;
			int width = this.Width;
			destination.MatrixItems = new MatrixItem[height + 1, width + 1];
			for (int i = 0; i < height + 1; i++)
			{
				for (int j = 0; j < width + 1; j++)
				{
					destination._matrixItemArray[i, j] = new MatrixItem(this._matrixItemArray[i, j], destination);
				}
			}
			return true;
		}

		// Token: 0x0400011A RID: 282
		private int _height;

		// Token: 0x0400011B RID: 283
		private int _width;

		// Token: 0x0400011C RID: 284
		private MatrixItem[,] _matrixItemArray;
	}
}
