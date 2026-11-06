using System;

namespace Studio.Connectivity
{
	// Token: 0x0200001D RID: 29
	public interface IPhysicsFileExtensionHeaderReader
	{
		// Token: 0x0600004E RID: 78
		bool TryReadHeader(BinaryReaderData reader, out IPhysicsFileExtensionHeader header);
	}
}
