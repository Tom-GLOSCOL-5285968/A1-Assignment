using System;
using Studio.Common;

namespace Studio.Connectivity
{
	// Token: 0x02000039 RID: 57
	public abstract class Connectivity<T> : Connectivity, ICopier<T> where T : Connectivity<T>
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00004AA0 File Offset: 0x00002CA0
		public sealed override bool CopyInto(IConnectivity destination)
		{
			T t = destination as T;
			return t != null && this.CopyInto(t);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004ACA File Offset: 0x00002CCA
		public virtual bool CopyInto(T destination)
		{
			return base.CopyInto(destination);
		}
	}
}
