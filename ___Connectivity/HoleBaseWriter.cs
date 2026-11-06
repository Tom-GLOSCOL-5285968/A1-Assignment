using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x0200005D RID: 93
	public class HoleBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00008586 File Offset: 0x00006786
		public override Type[] WritableTypes
		{
			get
			{
				return HoleBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00008590 File Offset: 0x00006790
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Hole hole = connectivity as Hole;
			if (hole == null)
			{
				return;
			}
			MatrixItemWriter.WriteMatrixItemsToString(hole.MatrixItems, sb);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000085B4 File Offset: 0x000067B4
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Hole hole = connectivity as Hole;
			if (hole == null)
			{
				return;
			}
			MatrixItemWriter.WriteMatrixItemsToBinary(hole.MatrixItems, bw);
		}

		// Token: 0x04000122 RID: 290
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Hole)
		};
	}
}
