using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x02000059 RID: 89
	public class BallBaseWriter : ConnectivityBaseWriter
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x000081FE File Offset: 0x000063FE
		public override Type[] WritableTypes
		{
			get
			{
				return BallBaseWriter.s_WritableTypes;
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00008208 File Offset: 0x00006408
		protected override void WriteToString(Connectivity connectivity, StringBuilder sb)
		{
			Ball ball = connectivity as Ball;
			if (ball == null)
			{
				return;
			}
			float[] flexAttributes = ball.FlexAttributes;
			if (flexAttributes == null || flexAttributes.Length == 0)
			{
				return;
			}
			for (int i = 0; i < flexAttributes.Length; i++)
			{
				sb.Append(flexAttributes[i].ToString("0.#######") + ",");
			}
			sb.Length--;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00008270 File Offset: 0x00006470
		protected override void WriteToBinary(Connectivity connectivity, BinaryWriter bw)
		{
			Ball ball = connectivity as Ball;
			if (ball == null)
			{
				return;
			}
			float[] flexAttributes = ball.FlexAttributes;
			if (flexAttributes == null || flexAttributes.Length == 0)
			{
				bw.Write(false);
				return;
			}
			bw.Write(true);
			bw.Write((short)flexAttributes.Length);
			for (int i = 0; i < flexAttributes.Length; i++)
			{
				bw.Write(flexAttributes[i]);
			}
		}

		// Token: 0x0400011E RID: 286
		private static readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(Ball)
		};
	}
}
