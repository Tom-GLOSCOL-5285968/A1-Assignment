using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Studio.Common
{
	// Token: 0x02000006 RID: 6
	public static class Math
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000020C0 File Offset: 0x000002C0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Max(double v1, double v2)
		{
			if (v1 >= v2)
			{
				return v1;
			}
			return v2;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020C9 File Offset: 0x000002C9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Max(double v1, double v2, double v3)
		{
			if (v1 >= v2)
			{
				if (v1 >= v3)
				{
					return v1;
				}
				return v3;
			}
			else
			{
				if (v2 >= v3)
				{
					return v2;
				}
				return v3;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020DE File Offset: 0x000002DE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Min(double v1, double v2)
		{
			if (v1 <= v2)
			{
				return v1;
			}
			return v2;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000020E7 File Offset: 0x000002E7
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Min(double v1, double v2, double v3)
		{
			if (v1 <= v2)
			{
				if (v1 <= v3)
				{
					return v1;
				}
				return v3;
			}
			else
			{
				if (v2 <= v3)
				{
					return v2;
				}
				return v3;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000020FC File Offset: 0x000002FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsApproximate(double lhs, double rhs)
		{
			return System.Math.Abs(lhs - rhs) < 1.000000013351432E-10;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002111 File Offset: 0x00000311
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double RoundDouble(double value, double precision = 1.000000013351432E-10)
		{
			return System.Math.Round(value / precision) * precision;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000211D File Offset: 0x0000031D
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Max(float v1, float v2)
		{
			if (v1 >= v2)
			{
				return v1;
			}
			return v2;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002126 File Offset: 0x00000326
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Max(float v1, float v2, float v3)
		{
			if (v1 >= v2)
			{
				if (v1 >= v3)
				{
					return v1;
				}
				return v3;
			}
			else
			{
				if (v2 >= v3)
				{
					return v2;
				}
				return v3;
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000213B File Offset: 0x0000033B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Min(float v1, float v2)
		{
			if (v1 <= v2)
			{
				return v1;
			}
			return v2;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002144 File Offset: 0x00000344
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Min(float v1, float v2, float v3)
		{
			if (v1 <= v2)
			{
				if (v1 <= v3)
				{
					return v1;
				}
				return v3;
			}
			else
			{
				if (v2 <= v3)
				{
					return v2;
				}
				return v3;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000215C File Offset: 0x0000035C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsApproximate(float lhs, float rhs)
		{
			float num = lhs - rhs;
			return (double)num * (double)num < 9.999999439624929E-11;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002180 File Offset: 0x00000380
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsApproximate(float lhs, float rhs, float precision)
		{
			float num = lhs - rhs;
			return (double)num * (double)num < (double)precision * (double)precision;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000021A0 File Offset: 0x000003A0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float ParseFloat(string str, float precision = 1E-05f)
		{
			float value;
			if (float.TryParse(str, out value))
			{
				return Math.RoundFloat(value, precision);
			}
			double num;
			if (double.TryParse(str, out num))
			{
				return Math.RoundFloat((float)num, precision);
			}
			return 0f;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000021D7 File Offset: 0x000003D7
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float RoundFloat(float value, float precision = 1E-05f)
		{
			return Mathf.Round(value / precision) * precision;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000021E4 File Offset: 0x000003E4
		public static Vector3 GetNormal(Vector3 p0, Vector3 p1, Vector3 p2)
		{
			return Vector3.Cross(p1 - p0, p2 - p0).normalized;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000220C File Offset: 0x0000040C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector4 Vector4Min(Vector4 lhs, Vector4 rhs)
		{
			return new Vector4
			{
				x = ((lhs.x < rhs.x) ? lhs.x : rhs.x),
				y = ((lhs.y < rhs.y) ? lhs.y : rhs.y),
				z = ((lhs.z < rhs.z) ? lhs.z : rhs.z),
				w = ((lhs.w < rhs.w) ? lhs.w : rhs.w)
			};
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000022B0 File Offset: 0x000004B0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector4 Vector4Max(Vector4 lhs, Vector4 rhs)
		{
			return new Vector4
			{
				x = ((lhs.x > rhs.x) ? lhs.x : rhs.x),
				y = ((lhs.y > rhs.y) ? lhs.y : rhs.y),
				z = ((lhs.z > rhs.z) ? lhs.z : rhs.z),
				w = ((lhs.w > rhs.w) ? lhs.w : rhs.w)
			};
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002354 File Offset: 0x00000554
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 Vector3Min(Vector3 lhs, Vector3 rhs)
		{
			return new Vector3
			{
				x = ((lhs.x < rhs.x) ? lhs.x : rhs.x),
				y = ((lhs.y < rhs.y) ? lhs.y : rhs.y),
				z = ((lhs.z < rhs.z) ? lhs.z : rhs.z)
			};
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000023D4 File Offset: 0x000005D4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 Vector3Max(Vector3 lhs, Vector3 rhs)
		{
			return new Vector3
			{
				x = ((lhs.x > rhs.x) ? lhs.x : rhs.x),
				y = ((lhs.y > rhs.y) ? lhs.y : rhs.y),
				z = ((lhs.z > rhs.z) ? lhs.z : rhs.z)
			};
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002454 File Offset: 0x00000654
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Vector4IsApproximate(Vector4 lhs, Vector4 rhs, float precision = 1E-05f)
		{
			float num = lhs.x - rhs.x;
			float num2 = lhs.y - rhs.y;
			float num3 = lhs.z - rhs.z;
			float num4 = lhs.w - rhs.w;
			return (double)num * (double)num + (double)num2 * (double)num2 + (double)num3 * (double)num3 + (double)num4 * (double)num4 < (double)precision * (double)precision;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000024B8 File Offset: 0x000006B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Vector3IsApproximate(Vector3 lhs, Vector3 rhs, float precision = 1E-05f)
		{
			float num = lhs.x - rhs.x;
			float num2 = lhs.y - rhs.y;
			float num3 = lhs.z - rhs.z;
			return (double)num * (double)num + (double)num2 * (double)num2 + (double)num3 * (double)num3 < (double)precision * (double)precision;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002508 File Offset: 0x00000708
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Vector2IsApproximate(Vector2 lhs, Vector2 rhs, float precision = 1E-05f)
		{
			float num = lhs.x - rhs.x;
			float num2 = lhs.y - rhs.y;
			return (double)num * (double)num + (double)num2 * (double)num2 < (double)precision * (double)precision;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002544 File Offset: 0x00000744
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int CompareVector4(Vector4 lhs, Vector4 rhs, float precision = 1E-05f)
		{
			int num = Math.CompareFloat(lhs.x, rhs.x, precision);
			if (num != 0)
			{
				return num;
			}
			num = Math.CompareFloat(lhs.y, rhs.y, precision);
			if (num != 0)
			{
				return num;
			}
			num = Math.CompareFloat(lhs.z, rhs.z, precision);
			if (num == 0)
			{
				return Math.CompareFloat(lhs.w, rhs.w, precision);
			}
			return num;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000025AC File Offset: 0x000007AC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int CompareVector3(Vector3 lhs, Vector3 rhs, float precision = 1E-05f)
		{
			int num = Math.CompareFloat(lhs.x, rhs.x, precision);
			if (num != 0)
			{
				return num;
			}
			num = Math.CompareFloat(lhs.y, rhs.y, precision);
			if (num == 0)
			{
				return Math.CompareFloat(lhs.z, rhs.z, precision);
			}
			return num;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000025FC File Offset: 0x000007FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int CompareVector2(Vector2 lhs, Vector2 rhs, float precision = 1E-05f)
		{
			int num = Math.CompareFloat(lhs.x, rhs.x, precision);
			if (num == 0)
			{
				return Math.CompareFloat(lhs.y, rhs.y, precision);
			}
			return num;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002634 File Offset: 0x00000834
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int CompareFloat(float lhs, float rhs, float precision = 1E-05f)
		{
			float num = lhs - rhs;
			if (((num < 0f) ? (num * -1f) : num) <= precision)
			{
				return 0;
			}
			if (num >= 0f)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x04000002 RID: 2
		public const float k_FloatEpsilon = 1E-05f;

		// Token: 0x04000003 RID: 3
		public const double k_SquaredFloatEpsilon = 9.999999439624929E-11;

		// Token: 0x04000004 RID: 4
		public const double k_DoubleEpsilon = 1.000000013351432E-10;
	}
}
