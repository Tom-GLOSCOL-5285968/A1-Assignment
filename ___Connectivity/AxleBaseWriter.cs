using System;
using System.IO;
using System.Text;
using Studio.Common;

namespace Studio.Connectivity
{
	// Token: 0x02000058 RID: 88
	public class AxleBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00008108 File Offset: 0x00006308
		public override Type[] WritableTypes
		{
			get
			{
				return AxleBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00008110 File Offset: 0x00006310
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Axle axle = connectivity as Axle;
			if (axle == null)
			{
				return;
			}
			sb.AppendFormat("{0} {1} {2} {3} {4}", new object[]
			{
				BoolUtility.BoolToIntString(axle.IsStartCapped),
				BoolUtility.BoolToIntString(axle.IsEndCapped),
				axle.Length / 25f,
				BoolUtility.BoolToIntString(axle.IsGrabbing),
				BoolUtility.BoolToIntString(axle.IsGrabbingRequired)
			});
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00008188 File Offset: 0x00006388
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Axle axle = connectivity as Axle;
			if (axle == null)
			{
				return;
			}
			bw.Write(axle.IsStartCapped);
			bw.Write(axle.IsEndCapped);
			bw.Write(axle.Length);
			bw.Write(axle.IsGrabbing);
			bw.Write(axle.IsGrabbingRequired);
		}

		// Token: 0x0400011D RID: 285
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Axle)
		};
	}
}
