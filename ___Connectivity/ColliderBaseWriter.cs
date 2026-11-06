using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000035 RID: 53
	public abstract class ColliderBaseWriter : PhysicsBaseWriter
	{
		// Token: 0x060000AD RID: 173 RVA: 0x000039BC File Offset: 0x00001BBC
		public override void WriteToString(object physicsObject, StringBuilder sb)
		{
			ColliderBase colliderBase = physicsObject as ColliderBase;
			if (colliderBase == null)
			{
				return;
			}
			sb.Append(string.Format("{0} ", (int)colliderBase.ColliderType));
			sb.Append("0 ");
			Matrix4x4 transformMatrix = colliderBase.TransformMatrix;
			sb.AppendFormat("{0:0.#######} {1:0.#######} {2:0.#######} {3:0.#######} {4:0.#######} {5:0.#######} {6:0.#######} {7:0.#######} {8:0.#######} {9:0.#######} {10:0.#######} {11:0.#######} ", new object[]
			{
				transformMatrix.m00,
				transformMatrix.m10,
				-transformMatrix.m20,
				transformMatrix.m01,
				transformMatrix.m11,
				-transformMatrix.m21,
				-transformMatrix.m02,
				-transformMatrix.m12,
				transformMatrix.m22,
				transformMatrix.m03,
				transformMatrix.m13,
				-transformMatrix.m23
			});
			this.WriteToString(colliderBase, sb);
			if (sb[sb.Length - 1] != ' ')
			{
				sb.Append(" ");
			}
			sb.AppendLine();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003AF4 File Offset: 0x00001CF4
		public override void WriteToBinary(object physicsObject, BinaryWriter bw)
		{
			ColliderBase colliderBase = physicsObject as ColliderBase;
			if (colliderBase == null)
			{
				return;
			}
			base.WriteToBinary(physicsObject, bw);
			this.WriteToBinary(colliderBase, bw);
		}

		// Token: 0x060000AF RID: 175
		protected abstract void WriteToString(ColliderBase collider, StringBuilder sb);

		// Token: 0x060000B0 RID: 176
		protected abstract void WriteToBinary(ColliderBase collider, BinaryWriter bw);

		// Token: 0x040000B3 RID: 179
		private const string k_Format = "{0:0.#######} {1:0.#######} {2:0.#######} {3:0.#######} {4:0.#######} {5:0.#######} {6:0.#######} {7:0.#######} {8:0.#######} {9:0.#######} {10:0.#######} {11:0.#######} ";
	}
}
