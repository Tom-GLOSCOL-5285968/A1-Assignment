using System;

namespace Studio.Connectivity
{
	// Token: 0x02000033 RID: 51
	public abstract class ColliderBaseReader : PhysicsBaseReader
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A3 RID: 163
		public abstract ColliderType[] ReadableColliderTypes { get; }

		// Token: 0x060000A4 RID: 164 RVA: 0x0000380B File Offset: 0x00001A0B
		protected override bool TryReadBaseDataFromBinary(BinaryReaderData readerData, IPhysics physicsObject)
		{
			return readerData.SerializationVersion >= 1 && base.TryReadBaseDataFromBinary(readerData, physicsObject);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00003820 File Offset: 0x00001A20
		protected override bool TryReadBaseDataFromString(StringReaderData readerData, IPhysics physicsObject)
		{
			readerData.CurrentIndex++;
			return base.TryReadBaseDataFromString(readerData, physicsObject);
		}
	}
}
