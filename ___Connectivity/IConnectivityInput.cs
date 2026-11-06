using System;

namespace Studio.Connectivity
{
	// Token: 0x02000018 RID: 24
	public interface IConnectivityInput
	{
		// Token: 0x06000041 RID: 65
		bool IsShiftPressed();

		// Token: 0x06000042 RID: 66
		bool IsCmdPressed();

		// Token: 0x06000043 RID: 67
		bool IsCtrlPressed();
	}
}
