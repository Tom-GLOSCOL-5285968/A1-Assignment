using System;
using System.IO;
using System.Text;
using Studio.Common;

namespace Studio.Connectivity
{
	// Token: 0x0200005C RID: 92
	public class HingeBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000846B File Offset: 0x0000666B
		public override Type[] WritableTypes
		{
			get
			{
				return HingeBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00008474 File Offset: 0x00006674
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Hinge hinge = connectivity as Hinge;
			if (hinge == null)
			{
				return;
			}
			sb.AppendFormat("{0:0.#######} {1:0.#######} {2:0.#######} {3:0.#######} {4} {5}", new object[]
			{
				hinge.FlipLimitMax,
				hinge.FlipLimitMin,
				hinge.LimitMax,
				hinge.LimitMin,
				BoolUtility.BoolToIntString(hinge.IsOriented),
				hinge.Tag
			});
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000084F0 File Offset: 0x000066F0
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Hinge hinge = connectivity as Hinge;
			if (hinge == null)
			{
				return;
			}
			bw.Write(hinge.FlipLimitMax);
			bw.Write(hinge.FlipLimitMin);
			bw.Write(hinge.LimitMax);
			bw.Write(hinge.LimitMin);
			bw.Write(hinge.IsOriented);
			bool flag = hinge.Tag != null;
			bw.Write(flag);
			if (flag)
			{
				bw.Write(hinge.Tag);
			}
		}

		// Token: 0x04000120 RID: 288
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Hinge)
		};

		// Token: 0x04000121 RID: 289
		private const string k_Format = "{0:0.#######} {1:0.#######} {2:0.#######} {3:0.#######} {4} {5}";
	}
}
