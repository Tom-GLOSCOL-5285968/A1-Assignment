using System;

namespace Studio.Common
{
	// Token: 0x02000004 RID: 4
	public interface ICopier<in T> where T : class
	{
		// Token: 0x06000003 RID: 3
		bool CopyInto(T destination);
	}
}
