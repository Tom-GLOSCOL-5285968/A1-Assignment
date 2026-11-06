using System;
using System.IO;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000052 RID: 82
	public static class MatrixItemReader
	{
		// Token: 0x060001AD RID: 429 RVA: 0x0000729C File Offset: 0x0000549C
		public static bool TryParseMatrixItemArrayFromString(StringReaderData readerData, IConnectivity parent, out MatrixItem[,] matrixItems)
		{
			matrixItems = null;
			if (readerData.Tokens == null)
			{
				return false;
			}
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			int num = int.Parse(tokens[currentIndex]);
			string[] tokens2 = readerData.Tokens;
			currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			int num2 = int.Parse(tokens2[currentIndex]);
			if (num2 == 0 && num == 0)
			{
				return false;
			}
			num++;
			num2++;
			string[] tokens3 = readerData.Tokens;
			currentIndex = readerData.CurrentIndex;
			readerData.CurrentIndex = currentIndex + 1;
			string text = tokens3[currentIndex];
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			string[] array = text.Split(MatrixItemReader.s_ElementSeparators);
			if (array.Length != num * num2)
			{
				return false;
			}
			matrixItems = new MatrixItem[num, num2];
			int num3 = 0;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					MatrixItem matrixItem = MatrixItemReader.ReadString(array[num3++], parent);
					matrixItems[i, j] = matrixItem;
					matrixItem.ColumnIndex = i;
					matrixItem.RowIndex = j;
				}
			}
			return true;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000073A4 File Offset: 0x000055A4
		public static bool TryParseMatrixItemsFromBinary(BinaryReaderData readerData, IConnectivity parent, out MatrixItem[,] matrixItems)
		{
			matrixItems = null;
			if (readerData.BinaryReader == null)
			{
				return false;
			}
			BinaryReader binaryReader = readerData.BinaryReader;
			int num = (int)binaryReader.ReadInt16();
			int num2 = (int)binaryReader.ReadInt16();
			if (num2 <= 0 || num <= 0)
			{
				matrixItems = null;
				return false;
			}
			num++;
			num2++;
			try
			{
				matrixItems = new MatrixItem[num, num2];
				for (int i = 0; i < num; i++)
				{
					for (int j = 0; j < num2; j++)
					{
						MatrixItem matrixItem = MatrixItemReader.ReadBinary(readerData, parent);
						matrixItem.ColumnIndex = i;
						matrixItem.RowIndex = j;
						matrixItems[i, j] = matrixItem;
					}
				}
			}
			catch (Exception arg)
			{
				Debug.Log(string.Format("Parsing error: binary:{0}", arg));
				return false;
			}
			return true;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000745C File Offset: 0x0000565C
		public static MatrixItem ReadString(string line, IConnectivity parent)
		{
			if (string.IsNullOrEmpty(line))
			{
				return null;
			}
			string[] array = line.Split(MatrixItemReader.s_DataSeparators);
			if (array.Length == 0)
			{
				return null;
			}
			int num = array.Length;
			int num2 = (num == 2 || num == 3) ? int.Parse(array[1]) : 0;
			return new MatrixItem(parent)
			{
				Altitude = int.Parse(array[0]),
				OccupiedArea = num2,
				OriginalOccupiedArea = num2
			};
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000074C0 File Offset: 0x000056C0
		public static MatrixItem ReadBinary(BinaryReaderData readerData, IConnectivity parent)
		{
			if (readerData.BinaryReader == null)
			{
				return null;
			}
			BinaryReader binaryReader = readerData.BinaryReader;
			int altitude = (readerData.SerializationVersion >= 1) ? readerData.BinaryReader.ReadInt32() : ((int)readerData.BinaryReader.ReadInt16());
			int num = (readerData.SerializationVersion >= 1) ? readerData.BinaryReader.ReadInt32() : ((int)readerData.BinaryReader.ReadInt16());
			return new MatrixItem(parent)
			{
				Altitude = altitude,
				OccupiedArea = num,
				OriginalOccupiedArea = num
			};
		}

		// Token: 0x04000109 RID: 265
		private static readonly char[] s_ElementSeparators = new char[]
		{
			','
		};

		// Token: 0x0400010A RID: 266
		private static readonly char[] s_DataSeparators = new char[]
		{
			':'
		};
	}
}
