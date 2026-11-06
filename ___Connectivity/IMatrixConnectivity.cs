using System;

namespace Studio.Connectivity
{
	// Token: 0x0200001A RID: 26
	public interface IMatrixConnectivity
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000046 RID: 70
		int Height { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000047 RID: 71
		int Width { get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000048 RID: 72
		// (set) Token: 0x06000049 RID: 73
		MatrixItem[,] MatrixItems { get; set; }
	}
}
