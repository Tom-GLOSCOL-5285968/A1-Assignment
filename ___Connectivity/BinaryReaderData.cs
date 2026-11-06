using System;
using System.IO;

namespace Studio.Connectivity
{
	// Token: 0x02000023 RID: 35
	public class BinaryReaderData : ISerializationVersionInfo
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002B8A File Offset: 0x00000D8A
		public int SerializationVersion { get; }

		// Token: 0x0600005D RID: 93 RVA: 0x00002B92 File Offset: 0x00000D92
		public BinaryReaderData(int serializationVersion, BinaryReader binaryReader)
		{
			this.SerializationVersion = serializationVersion;
			this.BinaryReader = binaryReader;
		}

		// Token: 0x04000095 RID: 149
		public readonly BinaryReader BinaryReader;
	}
}
