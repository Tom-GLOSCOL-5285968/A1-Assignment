using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x02000021 RID: 33
	public interface IPhysicsWriter
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000058 RID: 88
		Type[] WritableTypes { get; }

		// Token: 0x06000059 RID: 89
		void WriteToString(object obj, StringBuilder sb);

		// Token: 0x0600005A RID: 90
		void WriteToBinary(object obj, BinaryWriter bw);
	}
}
