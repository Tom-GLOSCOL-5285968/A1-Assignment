using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x0200005A RID: 90
	public abstract class ConnectivityBaseWriter : PhysicsBaseWriter
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x000082E8 File Offset: 0x000064E8
		public override void WriteToString(object physicsObject, StringBuilder sb)
		{
			Connectivity connectivity = physicsObject as Connectivity;
			if (connectivity == null)
			{
				return;
			}
			sb.Append((int)connectivity.ConnectivityType);
			sb.Append(connectivity.SubType);
			base.WriteToString(physicsObject, sb);
			this.WriteToString(connectivity, sb);
			bool flag = !string.IsNullOrEmpty(connectivity.FileName);
			sb.Append(flag);
			if (flag)
			{
				sb.Append(connectivity.FileName);
			}
			sb.AppendLine();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00008358 File Offset: 0x00006558
		public override void WriteToBinary(object physicsObject, BinaryWriter bw)
		{
			Connectivity connectivity = physicsObject as Connectivity;
			if (connectivity == null)
			{
				return;
			}
			bw.Write((int)connectivity.ConnectivityType);
			bw.Write(connectivity.SubType);
			base.WriteToBinary(physicsObject, bw);
			this.WriteToBinary(connectivity, bw);
			bool flag = !string.IsNullOrEmpty(connectivity.FileName);
			bw.Write(flag);
			if (flag)
			{
				bw.Write(connectivity.FileName);
			}
		}

		// Token: 0x060001EB RID: 491
		protected abstract void WriteToString(Connectivity connectivity, StringBuilder sb);

		// Token: 0x060001EC RID: 492
		protected abstract void WriteToBinary(Connectivity connectivity, BinaryWriter bw);
	}
}
