using System;
using Studio.Common;
using UnityEngine;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000034 RID: 52
	public class ColliderBoxReader : ColliderBaseReader
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x00003840 File Offset: 0x00001A40
		public ColliderBoxReader(IFactory<ColliderBox> factory)
		{
			this._factory = factory;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000038A0 File Offset: 0x00001AA0
		public override Type[] ReadableTypes
		{
			get
			{
				return this.s_ReadableTypes;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000038A8 File Offset: 0x00001AA8
		public override ColliderType[] ReadableColliderTypes
		{
			get
			{
				return this.s_ReadableColliderTypes;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000038B0 File Offset: 0x00001AB0
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return this.s_OldReadableTypes;
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000038B8 File Offset: 0x00001AB8
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			ColliderBox colliderBox = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, colliderBox))
			{
				return false;
			}
			physicsObject = colliderBox;
			ColliderBox colliderBox2 = colliderBox;
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			float x = Studio.Common.Math.ParseFloat(tokens[currentIndex], 1E-05f);
			string[] tokens2 = readerData.Tokens;
			currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			float y = Studio.Common.Math.ParseFloat(tokens2[currentIndex], 1E-05f);
			string[] tokens3 = readerData.Tokens;
			currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			colliderBox2.Extents = new Vector3(x, y, Studio.Common.Math.ParseFloat(tokens3[currentIndex], 1E-05f));
			return true;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003958 File Offset: 0x00001B58
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			ColliderBox colliderBox = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, colliderBox))
			{
				return false;
			}
			if (readerData.SerializationVersion < 1)
			{
				return false;
			}
			physicsObject = colliderBox;
			colliderBox.Extents = new Vector3(readerData.BinaryReader.ReadSingle(), readerData.BinaryReader.ReadSingle(), readerData.BinaryReader.ReadSingle());
			return true;
		}

		// Token: 0x040000AF RID: 175
		private readonly IFactory<ColliderBox> _factory;

		// Token: 0x040000B0 RID: 176
		protected readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(ColliderBox)
		};

		// Token: 0x040000B1 RID: 177
		protected readonly ColliderType[] s_ReadableColliderTypes = new ColliderType[]
		{
			ColliderType.Box,
			ColliderType.OrientedBox
		};

		// Token: 0x040000B2 RID: 178
		protected readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.ColliderBox
		};
	}
}
