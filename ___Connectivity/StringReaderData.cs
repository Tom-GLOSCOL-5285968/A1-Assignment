using System;

namespace Studio.Connectivity
{
	// Token: 0x02000024 RID: 36
	public class StringReaderData : ISerializationVersionInfo
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002BA8 File Offset: 0x00000DA8
		public int SerializationVersion { get; }

		// Token: 0x0600005F RID: 95 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public StringReaderData(int serializationVersion, string[] tokens, int startIndex = 0)
		{
			this.SerializationVersion = serializationVersion;
			this.Tokens = tokens;
			this.CurrentIndex = startIndex;
		}

		// Token: 0x04000097 RID: 151
		public readonly string[] Tokens;

		// Token: 0x04000098 RID: 152
		public int CurrentIndex;
	}
}
