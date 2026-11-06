using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x02000036 RID: 54
	public class ColliderBoxWriter : ColliderBaseWriter
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00003B24 File Offset: 0x00001D24
		public override Type[] WritableTypes
		{
			get
			{
				return this.s_WritableTypes;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003B2C File Offset: 0x00001D2C
		protected override void WriteToString(ColliderBase collider, StringBuilder sb)
		{
			ColliderBox colliderBox = collider as ColliderBox;
			if (colliderBox == null)
			{
				return;
			}
			sb.AppendFormat("{0:0.#######} {1:0.#######} {2:0.#######} ", colliderBox.Extents.x, colliderBox.Extents.y, colliderBox.Extents.z);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003B80 File Offset: 0x00001D80
		protected override void WriteToBinary(ColliderBase collider, BinaryWriter bw)
		{
			ColliderBox colliderBox = collider as ColliderBox;
			if (colliderBox == null)
			{
				return;
			}
			bw.Write(colliderBox.Extents.x);
			bw.Write(colliderBox.Extents.y);
			bw.Write(colliderBox.Extents.z);
		}

		// Token: 0x040000B4 RID: 180
		protected readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(ColliderBox)
		};

		// Token: 0x040000B5 RID: 181
		private const string k_Format = "{0:0.#######} {1:0.#######} {2:0.#######} ";
	}
}
