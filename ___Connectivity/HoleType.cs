using System;

namespace Studio.Connectivity
{
	// Token: 0x02000012 RID: 18
	[Flags]
	public enum HoleType
	{
		// Token: 0x0400006B RID: 107
		ReservedV0HT20 = 0,
		// Token: 0x0400006C RID: 108
		ReservedV0HT21 = 1,
		// Token: 0x0400006D RID: 109
		ReservedV0HT22 = 2,
		// Token: 0x0400006E RID: 110
		ReservedV0HT23 = 3,
		// Token: 0x0400006F RID: 111
		EndOfV0 = 3,
		// Token: 0x04000070 RID: 112
		Brick = 64,
		// Token: 0x04000071 RID: 113
		Plate = 4096,
		// Token: 0x04000072 RID: 114
		TechPinSocket = 262144,
		// Token: 0x04000073 RID: 115
		Bar = 16777216
	}
}
