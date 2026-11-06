using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200003C RID: 60
	public struct ConnectivityInfo : IEquatable<ConnectivityInfo>
	{
		// Token: 0x0600010C RID: 268 RVA: 0x00005332 File Offset: 0x00003532
		public bool Equals(ConnectivityInfo other)
		{
			return object.Equals(this.Connectivity, other.Connectivity) && this.ScreenPositionRounded == other.ScreenPositionRounded && Studio.Common.Math.IsApproximate(this.Depth, other.Depth);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005370 File Offset: 0x00003570
		public override bool Equals(object obj)
		{
			if (obj is ConnectivityInfo)
			{
				ConnectivityInfo other = (ConnectivityInfo)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005395 File Offset: 0x00003595
		public override int GetHashCode()
		{
			IConnectivity connectivity = this.Connectivity;
			if (connectivity == null)
			{
				return 0;
			}
			return connectivity.GetHashCode();
		}

		// Token: 0x040000D5 RID: 213
		public IConnectivity Connectivity;

		// Token: 0x040000D6 RID: 214
		public Vector2Int ScreenPositionRounded;

		// Token: 0x040000D7 RID: 215
		public float Depth;

		// Token: 0x040000D8 RID: 216
		public bool IsConnectingToOther;

		// Token: 0x040000D9 RID: 217
		public bool IsHollowStudConnectingToBar;

		// Token: 0x040000DA RID: 218
		public bool IsHollowStudConnectingToHole;
	}
}
