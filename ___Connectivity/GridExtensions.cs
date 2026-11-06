using System;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000010 RID: 16
	public static class GridExtensions
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00002654 File Offset: 0x00000854
		public static Vector3 UnitValue(this GridType grid)
		{
			Vector3 one;
			switch (grid)
			{
			case GridType.CoarseX15:
				one = GridExtensions.s_VectorCoarseX15;
				break;
			case GridType.CoarseX10:
				one = GridExtensions.s_VectorCoarseX10;
				break;
			case GridType.CoarseX3:
				one = GridExtensions.s_VectorCoarseX3;
				break;
			case GridType.CoarseX2:
				one = GridExtensions.s_VectorCoarseX2;
				break;
			case GridType.Coarse:
				one = GridExtensions.s_VectorCoarse;
				break;
			case GridType.Medium:
				one = GridExtensions.s_VectorMedium;
				break;
			case GridType.MediumPlate:
				one = GridExtensions.s_VectorMediumPlate;
				break;
			case GridType.MediumFine:
				one = GridExtensions.s_VectorMediumFine;
				break;
			case GridType.Fine:
				one = GridExtensions.s_VectorFine;
				break;
			default:
				one = Vector3.one;
				break;
			}
			return one;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026DC File Offset: 0x000008DC
		public static int UnitValueXZ(this GridType grid)
		{
			int result;
			switch (grid)
			{
			case GridType.CoarseX15:
				result = (int)GridExtensions.s_VectorCoarseX15.x;
				break;
			case GridType.CoarseX10:
				result = (int)GridExtensions.s_VectorCoarseX10.x;
				break;
			case GridType.CoarseX3:
				result = (int)GridExtensions.s_VectorCoarseX3.x;
				break;
			case GridType.CoarseX2:
				result = (int)GridExtensions.s_VectorCoarseX2.x;
				break;
			case GridType.Coarse:
				result = (int)GridExtensions.s_VectorCoarse.x;
				break;
			case GridType.Medium:
				result = (int)GridExtensions.s_VectorMedium.x;
				break;
			case GridType.MediumPlate:
				result = (int)GridExtensions.s_VectorMediumPlate.x;
				break;
			case GridType.MediumFine:
				result = (int)GridExtensions.s_VectorMediumFine.x;
				break;
			case GridType.Fine:
				result = (int)GridExtensions.s_VectorFine.x;
				break;
			default:
				result = 1;
				break;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002798 File Offset: 0x00000998
		public static int UnitValueY(this GridType grid)
		{
			int result;
			switch (grid)
			{
			case GridType.CoarseX15:
				result = (int)GridExtensions.s_VectorCoarseX15.y;
				break;
			case GridType.CoarseX10:
				result = (int)GridExtensions.s_VectorCoarseX10.y;
				break;
			case GridType.CoarseX3:
				result = (int)GridExtensions.s_VectorCoarseX3.y;
				break;
			case GridType.CoarseX2:
				result = (int)GridExtensions.s_VectorCoarseX2.y;
				break;
			case GridType.Coarse:
				result = (int)GridExtensions.s_VectorCoarse.y;
				break;
			case GridType.Medium:
				result = (int)GridExtensions.s_VectorMedium.y;
				break;
			case GridType.MediumPlate:
				result = (int)GridExtensions.s_VectorMediumPlate.y;
				break;
			case GridType.MediumFine:
				result = (int)GridExtensions.s_VectorMediumFine.y;
				break;
			case GridType.Fine:
				result = (int)GridExtensions.s_VectorFine.y;
				break;
			default:
				result = 1;
				break;
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002854 File Offset: 0x00000A54
		public static Vector3 RoundToGridUnit(this GridType grid, Vector3 pos)
		{
			Vector3 vector = default(Vector3);
			int num = grid.UnitValueXZ();
			int num2 = grid.UnitValueY();
			if (num >= GridType.Coarse.UnitValueXZ())
			{
				Vector3 b = GridType.Medium.UnitValue();
				b.y = 0f;
				Vector3 vector2 = pos - b;
				vector.x = (float)(Mathf.RoundToInt(vector2.x / (float)num) * num);
				vector.y = (float)(Mathf.RoundToInt(vector2.y / (float)num2) * num2);
				vector.z = (float)(Mathf.RoundToInt(vector2.z / (float)num) * num);
				vector += b;
			}
			else
			{
				vector.x = (float)(Mathf.RoundToInt(pos.x / (float)num + (float)num * 0.005f) * num);
				vector.y = (float)(Mathf.RoundToInt(pos.y / (float)num2 + (float)num2 * 0.005f) * num2);
				vector.z = (float)(Mathf.RoundToInt(pos.z / (float)num + (float)num * 0.005f) * num);
			}
			return vector;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002958 File Offset: 0x00000B58
		public static Vector2 RoundToGridUnit(this GridType grid, Vector2 pos)
		{
			int num = grid.UnitValueXZ();
			return new Vector2((float)(Mathf.RoundToInt(pos.x / (float)num) * num), (float)(Mathf.RoundToInt(pos.y / (float)num) * num));
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002994 File Offset: 0x00000B94
		public static int RoundToGridUnit(this GridType grid, float value)
		{
			int num = grid.UnitValueXZ();
			return Mathf.RoundToInt(value / (float)num) * num;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000029B4 File Offset: 0x00000BB4
		public static int RoundToGridUnitY(this GridType grid, float value)
		{
			int num = grid.UnitValueY();
			return Mathf.RoundToInt(value / (float)num) * num;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000029D4 File Offset: 0x00000BD4
		public static int CeilToGridUnitY(this GridType grid, float value)
		{
			int num = grid.UnitValueY();
			return Mathf.CeilToInt(value / (float)num) * num;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000029F4 File Offset: 0x00000BF4
		public static Vector3 FloorToGridUnit(this GridType grid, Vector3 pos)
		{
			int num = grid.UnitValueXZ();
			int num2 = grid.UnitValueY();
			return new Vector3((float)(Mathf.FloorToInt(pos.x / (float)num) * num), (float)(Mathf.FloorToInt(pos.y / (float)num2) * num2), (float)(Mathf.FloorToInt(pos.z / (float)num) * num));
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002A48 File Offset: 0x00000C48
		public static Vector3 CeilToGridUnit(this GridType grid, Vector3 pos)
		{
			int num = grid.UnitValueXZ();
			int num2 = grid.UnitValueY();
			return new Vector3((float)(Mathf.CeilToInt(pos.x / (float)num) * num), (float)(Mathf.CeilToInt(pos.y / (float)num2) * num2), (float)(Mathf.CeilToInt(pos.z / (float)num) * num));
		}

		// Token: 0x0400005A RID: 90
		private static readonly Vector3 s_VectorCoarseX15 = new Vector3(300f, 360f, 300f);

		// Token: 0x0400005B RID: 91
		private static readonly Vector3 s_VectorCoarseX10 = new Vector3(200f, 240f, 200f);

		// Token: 0x0400005C RID: 92
		private static readonly Vector3 s_VectorCoarseX3 = new Vector3(60f, 72f, 60f);

		// Token: 0x0400005D RID: 93
		private static readonly Vector3 s_VectorCoarseX2 = new Vector3(40f, 48f, 40f);

		// Token: 0x0400005E RID: 94
		private static readonly Vector3 s_VectorCoarse = new Vector3(20f, 24f, 20f);

		// Token: 0x0400005F RID: 95
		private static readonly Vector3 s_VectorMedium = new Vector3(10f, 12f, 10f);

		// Token: 0x04000060 RID: 96
		private static readonly Vector3 s_VectorMediumPlate = new Vector3(10f, 8f, 10f);

		// Token: 0x04000061 RID: 97
		private static readonly Vector3 s_VectorMediumFine = new Vector3(7f, 5f, 7f);

		// Token: 0x04000062 RID: 98
		private static readonly Vector3 s_VectorFine = new Vector3(1f, 1f, 1f);
	}
}
