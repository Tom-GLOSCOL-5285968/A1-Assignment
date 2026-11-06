using System;
using UnityEngine;

namespace Studio.Common
{
	// Token: 0x02000007 RID: 7
	public static class Matrix4x4Utility
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00002668 File Offset: 0x00000868
		public static Matrix4x4 Rotate(Matrix4x4 m1, Vector3 axis, float degree)
		{
			Matrix4x4 matrix4x = Matrix4x4Utility.Copy(m1);
			Vector3 vector = new Vector3(matrix4x.m03, matrix4x.m13, matrix4x.m23);
			matrix4x.m03 = (matrix4x.m13 = (matrix4x.m23 = 0f));
			matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.AngleAxis(degree, axis), Vector3.one) * matrix4x;
			matrix4x.m03 = vector.x;
			matrix4x.m13 = vector.y;
			matrix4x.m23 = vector.z;
			return matrix4x;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000026FC File Offset: 0x000008FC
		public static Matrix4x4 Copy(Matrix4x4 m1)
		{
			return new Matrix4x4
			{
				m00 = m1.m00,
				m01 = m1.m01,
				m02 = m1.m02,
				m03 = m1.m03,
				m10 = m1.m10,
				m11 = m1.m11,
				m12 = m1.m12,
				m13 = m1.m13,
				m20 = m1.m20,
				m21 = m1.m21,
				m22 = m1.m22,
				m23 = m1.m23,
				m30 = m1.m30,
				m31 = m1.m31,
				m32 = m1.m32,
				m33 = m1.m33
			};
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000027E4 File Offset: 0x000009E4
		public static void CombineMatrix(ref Matrix4x4 result, ref Matrix4x4 m1, ref Matrix4x4 m2)
		{
			result.m00 = m1.m00 * m2.m00 + m1.m01 * m2.m10 + m1.m02 * m2.m20;
			result.m01 = m1.m00 * m2.m01 + m1.m01 * m2.m11 + m1.m02 * m2.m21;
			result.m02 = m1.m00 * m2.m02 + m1.m01 * m2.m12 + m1.m02 * m2.m22;
			result.m10 = m1.m10 * m2.m00 + m1.m11 * m2.m10 + m1.m12 * m2.m20;
			result.m11 = m1.m10 * m2.m01 + m1.m11 * m2.m11 + m1.m12 * m2.m21;
			result.m12 = m1.m10 * m2.m02 + m1.m11 * m2.m12 + m1.m12 * m2.m22;
			result.m20 = m1.m20 * m2.m00 + m1.m21 * m2.m10 + m1.m22 * m2.m20;
			result.m21 = m1.m20 * m2.m01 + m1.m21 * m2.m11 + m1.m22 * m2.m21;
			result.m22 = m1.m20 * m2.m02 + m1.m21 * m2.m12 + m1.m22 * m2.m22;
			Vector3 vector = new Vector3(m2.m03, m2.m13, m2.m23);
			vector = m1.MultiplyPoint3x4(vector);
			result.m30 = 0f;
			result.m31 = 0f;
			result.m32 = 0f;
			result.m33 = 1f;
			result.m03 = vector.x;
			result.m13 = vector.y;
			result.m23 = vector.z;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002A0C File Offset: 0x00000C0C
		public static Matrix4x4 CombineMatrix(Matrix4x4 m1, Matrix4x4 m2)
		{
			Matrix4x4 result;
			result.m00 = m1.m00 * m2.m00 + m1.m01 * m2.m10 + m1.m02 * m2.m20;
			result.m01 = m1.m00 * m2.m01 + m1.m01 * m2.m11 + m1.m02 * m2.m21;
			result.m02 = m1.m00 * m2.m02 + m1.m01 * m2.m12 + m1.m02 * m2.m22;
			result.m10 = m1.m10 * m2.m00 + m1.m11 * m2.m10 + m1.m12 * m2.m20;
			result.m11 = m1.m10 * m2.m01 + m1.m11 * m2.m11 + m1.m12 * m2.m21;
			result.m12 = m1.m10 * m2.m02 + m1.m11 * m2.m12 + m1.m12 * m2.m22;
			result.m20 = m1.m20 * m2.m00 + m1.m21 * m2.m10 + m1.m22 * m2.m20;
			result.m21 = m1.m20 * m2.m01 + m1.m21 * m2.m11 + m1.m22 * m2.m21;
			result.m22 = m1.m20 * m2.m02 + m1.m21 * m2.m12 + m1.m22 * m2.m22;
			Vector3 vector = new Vector3(m2.m03, m2.m13, m2.m23);
			vector = m1.MultiplyPoint3x4(vector);
			result.m30 = 0f;
			result.m31 = 0f;
			result.m32 = 0f;
			result.m33 = 1f;
			result.m03 = vector.x;
			result.m13 = vector.y;
			result.m23 = vector.z;
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002C44 File Offset: 0x00000E44
		public static Matrix4x4 MultiplyMatrixWithRound(Matrix4x4 m1, Matrix4x4 m2, int decimalPlaces = 6)
		{
			Matrix4x4 result = default(Matrix4x4);
			double precision = System.Math.Pow(10.0, (double)(-(double)decimalPlaces));
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					double num = 0.0;
					for (int k = 0; k < 4; k++)
					{
						num += (double)(m1[i, k] * m2[k, j]);
					}
					result[i, j] = (float)Math.RoundDouble(num, precision);
				}
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002CCC File Offset: 0x00000ECC
		public static Quaternion GetQuaternionFromTransformMatrix(Matrix4x4 m)
		{
			return Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1));
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public static bool GetTRSS(Matrix4x4 m, out Vector3 t, out Quaternion r, out Matrix4x4 scaleShear)
		{
			t = Vector3.zero;
			r = Quaternion.identity;
			scaleShear = Matrix4x4.identity;
			for (int i = 0; i < 3; i++)
			{
				if (m[3, i] != 0f)
				{
					return false;
				}
			}
			if (m[3, 3] == 0f)
			{
				return false;
			}
			if (m[3, 3] != 1f)
			{
				float num = 1f / m[3, 3];
				for (int j = 0; j < 4; j++)
				{
					for (int k = 0; k < 4; k++)
					{
						m[j, k] *= num;
					}
				}
			}
			t = m.GetColumn(3);
			m.SetColumn(3, Vector4.zero);
			m[3, 3] = 1f;
			Matrix4x4 m2;
			if (!Matrix4x4Utility.QRDecomposition(m, out m2, out scaleShear))
			{
				return false;
			}
			r = Matrix4x4Utility.GetQuaternionFromTransformMatrix(m2);
			return true;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public static bool GetTRS(Matrix4x4 m, out Vector3 t, out Quaternion r, out Vector3 s)
		{
			t = Vector3.zero;
			r = Quaternion.identity;
			s = Vector3.one;
			Matrix4x4 matrix4x;
			if (!Matrix4x4Utility.GetTRSS(m, out t, out r, out matrix4x))
			{
				return false;
			}
			s.x = matrix4x[0, 0];
			s.y = matrix4x[1, 1];
			s.z = matrix4x[2, 2];
			return true;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002E54 File Offset: 0x00001054
		public static bool QRDecomposition(Matrix4x4 m, out Matrix4x4 q, out Matrix4x4 r)
		{
			Matrix4x4[] array = new Matrix4x4[3];
			Matrix4x4 matrix4x = m;
			try
			{
				for (int i = 0; i < 3; i++)
				{
					matrix4x = Matrix4x4Utility.GetLowerMatrix(matrix4x, i);
					Vector4 column = matrix4x.GetColumn(i);
					float magnitude = column.magnitude;
					Vector4 zero = Vector4.zero;
					zero[i] = magnitude;
					Vector4 normalized = (column - zero).normalized;
					array[i] = Matrix4x4Utility.GetHouseholderTransformation(normalized);
					matrix4x = array[i] * matrix4x;
				}
				q = array[0];
				for (int j = 1; j < 3; j++)
				{
					q = array[j] * q;
				}
				r = q * m;
				q = q.transpose;
				if (q.determinant < 0f)
				{
					for (int k = 0; k < 3; k++)
					{
						for (int l = 0; l < 3; l++)
						{
							q[k, l] = -q[k, l];
							r[k, l] = -r[k, l];
						}
					}
				}
			}
			catch
			{
				q = Matrix4x4.identity;
				r = Matrix4x4.identity;
				return false;
			}
			return true;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002FC0 File Offset: 0x000011C0
		private static Matrix4x4 GetLowerMatrix(Matrix4x4 x, int d)
		{
			Matrix4x4 identity = Matrix4x4.identity;
			for (int i = d; i < 4; i++)
			{
				for (int j = d; j < 4; j++)
				{
					identity[i, j] = x[i, j];
				}
			}
			return identity;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003000 File Offset: 0x00001200
		private static Matrix4x4 GetHouseholderTransformation(Vector4 u)
		{
			Matrix4x4 identity = Matrix4x4.identity;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					ref Matrix4x4 ptr = ref identity;
					int row = i;
					int column = j;
					ptr[row, column] -= 2f * u[i] * u[j];
				}
			}
			return identity;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003064 File Offset: 0x00001264
		public static string ToStringMatrix4x4(Matrix4x4 matrix)
		{
			return string.Format("{0},{1},{2},{3}\n{4},{5},{6},{7}\n{8},{9},{10},{11}\n{12},{13},{14},{15}", new object[]
			{
				matrix.m00,
				matrix.m01,
				matrix.m02,
				matrix.m03,
				matrix.m10,
				matrix.m11,
				matrix.m12,
				matrix.m13,
				matrix.m20,
				matrix.m21,
				matrix.m22,
				matrix.m23,
				matrix.m30,
				matrix.m31,
				matrix.m32,
				matrix.m33
			});
		}
	}
}
