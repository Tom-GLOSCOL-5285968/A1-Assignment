using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x0200005B RID: 91
	public class FixedBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001EE RID: 494 RVA: 0x000083C5 File Offset: 0x000065C5
		public override Type[] WritableTypes
		{
			get
			{
				return FixedBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x000083CC File Offset: 0x000065CC
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Fixed @fixed = connectivity as Fixed;
			if (@fixed == null)
			{
				return;
			}
			sb.AppendFormat("{0} {1}", @fixed.Axes, @fixed.Tag);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00008404 File Offset: 0x00006604
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Fixed @fixed = connectivity as Fixed;
			if (@fixed == null)
			{
				return;
			}
			bw.Write((short)@fixed.Axes);
			bool flag = @fixed.Tag != null;
			bw.Write(flag);
			if (flag)
			{
				bw.Write(@fixed.Tag);
			}
		}

		// Token: 0x0400011F RID: 287
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Fixed)
		};
	}
}
