using System;

namespace Studio.Connectivity
{
	// Token: 0x02000020 RID: 32
	public interface IPhysicsReader
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000054 RID: 84
		V0PhysicalType[] OldReadableTypes { get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000055 RID: 85
		Type[] ReadableTypes { get; }

		// Token: 0x06000056 RID: 86
		bool TryReadString(StringReaderData readerData, out IPhysics physicsObject);

		// Token: 0x06000057 RID: 87
		bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject);
	}
}
