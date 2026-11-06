using System;

namespace Studio.Connectivity
{
	// Token: 0x0200000E RID: 14
	[Flags]
	public enum ConnectivityType
	{
		// Token: 0x0400003F RID: 63
		ReservedV0PT0 = 0,
		// Token: 0x04000040 RID: 64
		ReservedV0PT1 = 1,
		// Token: 0x04000041 RID: 65
		ReservedV0PT2 = 2,
		// Token: 0x04000042 RID: 66
		ReservedV0PT3 = 3,
		// Token: 0x04000043 RID: 67
		ReservedV0PT4 = 4,
		// Token: 0x04000044 RID: 68
		ReservedV0PT6 = 6,
		// Token: 0x04000045 RID: 69
		ReservedV0PT7 = 7,
		// Token: 0x04000046 RID: 70
		ReservedV0PT8 = 8,
		// Token: 0x04000047 RID: 71
		EndOfV0 = 8,
		// Token: 0x04000048 RID: 72
		Axle = 16,
		// Token: 0x04000049 RID: 73
		Ball = 128,
		// Token: 0x0400004A RID: 74
		Hole = 1024,
		// Token: 0x0400004B RID: 75
		Stud = 8192,
		// Token: 0x0400004C RID: 76
		Fixed = 32768,
		// Token: 0x0400004D RID: 77
		Hinge = 262144,
		// Token: 0x0400004E RID: 78
		Rail = 2097152,
		// Token: 0x0400004F RID: 79
		Slider = 16777216
	}
}
