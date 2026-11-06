using System;

namespace Studio.Connectivity
{
	// Token: 0x0200001F RID: 31
	public interface IPhysicsFileReader
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000050 RID: 80
		Type ReadableType { get; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000051 RID: 81
		PhysicsType ReadableFileType { get; }

		// Token: 0x06000052 RID: 82
		bool TryReadFile(BinaryReaderData readerData, out PhysicsFile physicsFile);

		// Token: 0x06000053 RID: 83
		bool TryReadFile(StringReaderData readerData, out PhysicsFile physicsFile);
	}
}
