using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000065 RID: 101
	public abstract class PhysicsBaseWriter : IPhysicsWriter
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000217 RID: 535
		public abstract Type[] WritableTypes { get; }

		// Token: 0x06000218 RID: 536 RVA: 0x00008C68 File Offset: 0x00006E68
		public virtual void WriteToString(object obj, StringBuilder sb)
		{
			IPhysics physics = obj as IPhysics;
			if (physics == null)
			{
				return;
			}
			Matrix4x4 transformMatrix = physics.TransformMatrix;
			string value = string.Format("{0:f6} {1:f6} {2:f6} {3:f6} {4:f6} {5:f6} {6:f6} {7:f6} {8:f6} {9:f6} {10:f6} {11:f6}", new object[]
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
			sb.Append(value);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00008D54 File Offset: 0x00006F54
		public virtual void WriteToBinary(object obj, BinaryWriter bw)
		{
			IPhysics physics = obj as IPhysics;
			if (physics == null)
			{
				return;
			}
			Matrix4x4 transformMatrix = physics.TransformMatrix;
			bw.Write(transformMatrix.m00);
			bw.Write(transformMatrix.m10);
			bw.Write(-transformMatrix.m20);
			bw.Write(transformMatrix.m01);
			bw.Write(transformMatrix.m11);
			bw.Write(-transformMatrix.m21);
			bw.Write(-transformMatrix.m02);
			bw.Write(-transformMatrix.m12);
			bw.Write(transformMatrix.m22);
			bw.Write(transformMatrix.m03);
			bw.Write(transformMatrix.m13);
			bw.Write(-transformMatrix.m23);
		}
	}
}
