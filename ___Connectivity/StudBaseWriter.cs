using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x02000061 RID: 97
	public class StudBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00008906 File Offset: 0x00006B06
		public override Type[] WritableTypes
		{
			get
			{
				return StudBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00008910 File Offset: 0x00006B10
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Stud stud = connectivity as Stud;
			if (stud == null)
			{
				return;
			}
			MatrixItemWriter.WriteMatrixItemsToString(stud.MatrixItems, sb);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00008934 File Offset: 0x00006B34
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Stud stud = connectivity as Stud;
			if (stud == null)
			{
				return;
			}
			MatrixItemWriter.WriteMatrixItemsToBinary(stud.MatrixItems, bw);
		}

		// Token: 0x04000126 RID: 294
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Stud)
		};
	}
}
