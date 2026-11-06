using System;

namespace Studio.Connectivity
{
	// Token: 0x0200000D RID: 13
	[Flags]
	public enum ColliderType
	{
		// Token: 0x04000034 RID: 52
		ReservedV0CT9 = 9,
		// Token: 0x04000035 RID: 53
		ReservedV0CT10 = 10,
		// Token: 0x04000036 RID: 54
		ReservedV0CT13 = 13,
		// Token: 0x04000037 RID: 55
		ReservedV0CT14 = 14,
		// Token: 0x04000038 RID: 56
		EndOfV0 = 14,
		// Token: 0x04000039 RID: 57
		AABB = 256,
		// Token: 0x0400003A RID: 58
		Box = 4096,
		// Token: 0x0400003B RID: 59
		OrientedBox = 8192,
		// Token: 0x0400003C RID: 60
		Sphere = 65536,
		// Token: 0x0400003D RID: 61
		Cylinder = 1048576
	}
}
