using System;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000063 RID: 99
	public struct ConnectivityTestResult
	{
		// Token: 0x0400012B RID: 299
		public IConnectivity ConnectedFrom;

		// Token: 0x0400012C RID: 300
		public IConnectivity ConnectedTo;

		// Token: 0x0400012D RID: 301
		public Matrix4x4 NewTransform;

		// Token: 0x0400012E RID: 302
		public bool IsSuccess;
	}
}
