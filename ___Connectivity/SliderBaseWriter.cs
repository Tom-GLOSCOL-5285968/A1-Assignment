using System;
using System.IO;
using System.Text;
using Studio.Common;

namespace Studio.Connectivity
{
	// Token: 0x02000060 RID: 96
	public class SliderBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000882E File Offset: 0x00006A2E
		public override Type[] WritableTypes
		{
			get
			{
				return SliderBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00008838 File Offset: 0x00006A38
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Slider slider = connectivity as Slider;
			if (slider == null)
			{
				return;
			}
			sb.AppendFormat("{0} {1} {2:0.####} {3}", new object[]
			{
				BoolUtility.BoolToIntString(slider.IsStartCapped),
				BoolUtility.BoolToIntString(slider.IsEndCapped),
				slider.Length,
				BoolUtility.BoolToIntString(slider.IsCylindrical)
			});
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000889C File Offset: 0x00006A9C
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Slider slider = connectivity as Slider;
			if (slider == null)
			{
				return;
			}
			bw.Write(slider.IsStartCapped);
			bw.Write(slider.IsEndCapped);
			bw.Write(slider.Length);
			bw.Write(slider.IsCylindrical);
		}

		// Token: 0x04000124 RID: 292
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Slider)
		};

		// Token: 0x04000125 RID: 293
		private const string k_Format = "{0} {1} {2:0.####} {3}";
	}
}
