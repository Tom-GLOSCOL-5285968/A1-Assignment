using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x02000026 RID: 38
	public class ColliderFileWriter : IPhysicsWriter
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002D09 File Offset: 0x00000F09
		public Type[] WritableTypes
		{
			get
			{
				return this.s_WritableTypes;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002D11 File Offset: 0x00000F11
		public ColliderFileWriter(PhysicsWriterMap writerMap)
		{
			this._writerMap = writerMap;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002D3C File Offset: 0x00000F3C
		public void WriteToString(object obj, StringBuilder sb)
		{
			ColliderFile colliderFile = obj as ColliderFile;
			if (colliderFile == null)
			{
				return;
			}
			List<ICollider> colliderList = colliderFile.ColliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				ICollider collider = colliderList[i];
				IPhysicsWriter physicsWriter;
				if (this._writerMap.TryGetWriter(collider.GetType(), out physicsWriter))
				{
					physicsWriter.WriteToString(collider, sb);
				}
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002D94 File Offset: 0x00000F94
		public void WriteToBinary(object obj, BinaryWriter bw)
		{
			ColliderFile colliderFile = obj as ColliderFile;
			if (colliderFile == null)
			{
				return;
			}
			List<ICollider> colliderList = colliderFile.ColliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				ICollider collider = colliderList[i];
				IPhysicsWriter physicsWriter;
				if (this._writerMap.TryGetWriter(collider.GetType(), out physicsWriter))
				{
					physicsWriter.WriteToBinary(collider, bw);
				}
			}
		}

		// Token: 0x0400009B RID: 155
		protected readonly Type[] s_WritableTypes = new Type[]
		{
			typeof(ColliderFile)
		};

		// Token: 0x0400009C RID: 156
		private readonly PhysicsWriterMap _writerMap;
	}
}
