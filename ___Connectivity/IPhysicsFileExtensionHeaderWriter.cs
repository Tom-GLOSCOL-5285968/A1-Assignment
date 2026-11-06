using System;
using System.IO;

namespace Studio.Connectivity
{
	// Token: 0x0200001E RID: 30
	public interface IPhysicsFileExtensionHeaderWriter
	{
		// Token: 0x0600004F RID: 79
		void WriteHeader(PhysicsFile file, BinaryWriter writer);
	}
}
