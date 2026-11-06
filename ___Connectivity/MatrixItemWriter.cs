using System;
using System.IO;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x0200005E RID: 94
	public static class MatrixItemWriter
	{
		// Token: 0x060001FD RID: 509 RVA: 0x000085FC File Offset: 0x000067FC
		public static void WriteMatrixItemsToString(MatrixItem[,] matrixItems, StringBuilder sb)
		{
			int length = matrixItems.GetLength(0);
			int length2 = matrixItems.GetLength(1);
			int num = length - 1;
			int num2 = length2 - 1;
			sb.AppendFormat("{0} ", ((num > 0) ? num : 0).ToString());
			sb.AppendFormat("{0} ", ((num2 > 0) ? num2 : 0).ToString());
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < length2; j++)
				{
					MatrixItemWriter.WriteItemToString(matrixItems[i, j], sb);
					sb.Append(",");
				}
			}
			if (length2 + length > 0)
			{
				sb[sb.Length - 1] = ' ';
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000086B0 File Offset: 0x000068B0
		public static void WriteMatrixItemsToBinary(MatrixItem[,] matrixItems, BinaryWriter binaryWriter)
		{
			if (matrixItems == null)
			{
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				return;
			}
			int length = matrixItems.GetLength(0);
			int length2 = matrixItems.GetLength(1);
			short num = (short)(length - 1);
			short num2 = (short)(length2 - 1);
			binaryWriter.Write((num > 0) ? num : 0);
			binaryWriter.Write((num2 > 0) ? num2 : 0);
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < length2; j++)
				{
					MatrixItemWriter.WriteItemToBinary(matrixItems[i, j], binaryWriter);
				}
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00008737 File Offset: 0x00006937
		public static void WriteItemToString(MatrixItem item, StringBuilder sb)
		{
			if (item == null)
			{
				sb.Append("0:0");
				return;
			}
			if (item.OriginalOccupiedArea != 0)
			{
				sb.AppendFormat("{0}:{1}", item.Altitude.ToString(), item.OriginalOccupiedArea.ToString());
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00008773 File Offset: 0x00006973
		public static void WriteItemToBinary(MatrixItem item, BinaryWriter bw)
		{
			if (item == null)
			{
				bw.Write(0);
				bw.Write(0);
				return;
			}
			bw.Write(item.Altitude);
			bw.Write(item.OriginalOccupiedArea);
		}
	}
}
