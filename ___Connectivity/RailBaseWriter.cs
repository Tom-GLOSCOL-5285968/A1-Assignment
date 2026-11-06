using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x0200005F RID: 95
	public class RailBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000879F File Offset: 0x0000699F
		public override Type[] WritableTypes
		{
			get
			{
				return RailBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000087A8 File Offset: 0x000069A8
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Rail rail = connectivity as Rail;
			if (rail == null)
			{
				return;
			}
			sb.AppendFormat(rail.Length.ToString("0.####") ?? "", Array.Empty<object>());
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000087E8 File Offset: 0x000069E8
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Rail rail = connectivity as Rail;
			if (rail == null)
			{
				return;
			}
			bw.Write(rail.Length);
		}

		// Token: 0x04000123 RID: 291
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Rail)
		};
	}
}
