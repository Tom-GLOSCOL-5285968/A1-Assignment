using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Studio.Common.IO;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x0200002A RID: 42
	public class PhysicsFileReader
	{
		// Token: 0x0600007A RID: 122 RVA: 0x000030C7 File Offset: 0x000012C7
		public PhysicsFileReader(PhysicsFileReaderMap readerMap, [InjectOptional] List<IPhysicsFileExtensionHeaderReader> extensionHeaderReaderList)
		{
			this._readerMap = readerMap;
			this._extensionHeaderReaderList = extensionHeaderReaderList;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000030E0 File Offset: 0x000012E0
		public bool TryReadFile(Stream stream, string path, out PhysicsFile file)
		{
			file = null;
			if (stream == null)
			{
				return false;
			}
			bool result;
			using (LittleEndianBinaryReader littleEndianBinaryReader = new LittleEndianBinaryReader(stream))
			{
				BinaryReaderData binaryReaderData = null;
				StringReaderData stringReaderData = null;
				List<IPhysicsFileExtensionHeader> list = null;
				IPhysicsFileReader physicsFileReader;
				if (PhysicsFileReader.IsNewBinaryFormat(littleEndianBinaryReader))
				{
					PhysicsFileReader.PhysicsFileHeader physicsFileHeader = PhysicsFileReader.ReadFileInfo(littleEndianBinaryReader);
					binaryReaderData = new BinaryReaderData(physicsFileHeader.SerializationVersion, littleEndianBinaryReader);
					list = this.ReadInExtensionHeaders(binaryReaderData);
					physicsFileReader = this._readerMap.GetPhysicsFileReader(physicsFileHeader.FileType);
				}
				else
				{
					string extension = Path.GetExtension(path);
					if (!(extension == ".conn"))
					{
						if (extension == ".col")
						{
							physicsFileReader = this._readerMap.GetPhysicsFileReader(PhysicsType.Collider);
							stream.Position = 0L;
							using (StreamReader streamReader = new StreamReader(stream))
							{
								List<string> list2 = new List<string>();
								while (!streamReader.EndOfStream)
								{
									list2.Add(streamReader.ReadLine());
								}
								string[] tokens = list2.ToArray();
								stringReaderData = new StringReaderData(0, tokens, 0);
								goto IL_FE;
							}
						}
						littleEndianBinaryReader.Dispose();
						return false;
					}
					binaryReaderData = new BinaryReaderData(0, littleEndianBinaryReader);
					physicsFileReader = this._readerMap.GetPhysicsFileReader(PhysicsType.Connectivity);
				}
				IL_FE:
				if (physicsFileReader == null)
				{
					result = false;
				}
				else
				{
					bool flag = false;
					if (binaryReaderData != null)
					{
						flag = physicsFileReader.TryReadFile(binaryReaderData, out file);
					}
					if (stringReaderData != null)
					{
						flag = physicsFileReader.TryReadFile(stringReaderData, out file);
					}
					if (flag)
					{
						file.FilePath = path;
						file.FileName = Path.GetFileName(path);
						if (list != null)
						{
							for (int i = 0; i < list.Count; i++)
							{
								list[i].ActOnPhysicsFile(file);
							}
						}
						file.ReadOnly = true;
					}
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000032A4 File Offset: 0x000014A4
		private List<IPhysicsFileExtensionHeader> ReadInExtensionHeaders(BinaryReaderData readerData)
		{
			List<IPhysicsFileExtensionHeader> list = new List<IPhysicsFileExtensionHeader>();
			BinaryReader binaryReader = readerData.BinaryReader;
			long position = binaryReader.BaseStream.Position;
			for (int i = 0; i < this._extensionHeaderReaderList.Count; i++)
			{
				if (PhysicsFileReader.IsAtEndOfHeader(binaryReader))
				{
					return list;
				}
				position = binaryReader.BaseStream.Position;
				IPhysicsFileExtensionHeader item;
				if (this._extensionHeaderReaderList[i].TryReadHeader(readerData, out item))
				{
					list.Add(item);
				}
				else
				{
					binaryReader.BaseStream.Position = position;
				}
			}
			binaryReader.BaseStream.Position = position;
			PhysicsFileReader.ReadToHeaderEnd(binaryReader);
			return list;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003335 File Offset: 0x00001535
		private static PhysicsFileReader.PhysicsFileHeader ReadFileInfo(BinaryReader reader)
		{
			return new PhysicsFileReader.PhysicsFileHeader
			{
				SerializationVersion = reader.ReadInt32(),
				FileType = reader.ReadInt32()
			};
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003354 File Offset: 0x00001554
		private static bool IsAtEndOfHeader(BinaryReader reader)
		{
			bool flag = PhysicsFileReader.IsByteArrayEqual(reader.ReadBytes(4), Constants.PhysicsFile.s_HeaderEndCommand);
			if (!flag)
			{
				reader.BaseStream.Position -= 4L;
			}
			return flag;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000337E File Offset: 0x0000157E
		private static void ReadToHeaderEnd(BinaryReader reader)
		{
			while (reader.BaseStream.Position != reader.BaseStream.Length)
			{
				if (PhysicsFileReader.IsByteArrayEqual(reader.ReadBytes(4), Constants.PhysicsFile.s_HeaderEndCommand))
				{
					return;
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000033B0 File Offset: 0x000015B0
		private static bool IsNewBinaryFormat(BinaryReader reader)
		{
			int num = 8;
			if (reader.BaseStream.Length < (long)num)
			{
				return false;
			}
			if (reader.PeekChar() != 33)
			{
				return false;
			}
			if (PhysicsFileReader.IsByteArrayEqual(reader.ReadBytes(4), Constants.PhysicsFile.s_HeaderStartCommand))
			{
				return true;
			}
			reader.BaseStream.Seek((long)(-(long)(num / 2)), SeekOrigin.Current);
			return false;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003404 File Offset: 0x00001604
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsByteArrayEqual(byte[] a, byte[] b)
		{
			if (a == b)
			{
				return true;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040000A6 RID: 166
		private readonly PhysicsFileReaderMap _readerMap;

		// Token: 0x040000A7 RID: 167
		private readonly List<IPhysicsFileExtensionHeaderReader> _extensionHeaderReaderList;

		// Token: 0x0200006C RID: 108
		private class PhysicsFileHeader
		{
			// Token: 0x04000146 RID: 326
			public int FileType;

			// Token: 0x04000147 RID: 327
			public int SerializationVersion;
		}
	}
}
