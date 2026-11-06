using System;
using System.Collections.Generic;
using System.IO;
using Studio.Common.IO;
using UnityEngine;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x0200002C RID: 44
	public class PhysicsFileWriter
	{
		// Token: 0x06000088 RID: 136 RVA: 0x000034E1 File Offset: 0x000016E1
		public PhysicsFileWriter(PhysicsWriterMap writerMap, [InjectOptional] List<IPhysicsFileExtensionHeaderWriter> extensionHeaderWriterList)
		{
			this._writerMap = writerMap;
			this._extensionHeaderWriterList = extensionHeaderWriterList;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000034F8 File Offset: 0x000016F8
		public void WriteToFile(PhysicsFile file, string filePath)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				return;
			}
			using (FileStream fileStream = File.Exists(filePath) ? File.Open(filePath, FileMode.Truncate, FileAccess.Write) : File.Open(filePath, FileMode.Create, FileAccess.Write))
			{
				using (LittleEndianBinaryWriter littleEndianBinaryWriter = new LittleEndianBinaryWriter(fileStream))
				{
					this.WriteHeaders(file, littleEndianBinaryWriter);
					this._writerMap.GetPhysicsWriter(file.GetType()).WriteToBinary(file, littleEndianBinaryWriter);
				}
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003584 File Offset: 0x00001784
		private void WriteHeaders(PhysicsFile file, BinaryWriter writer)
		{
			writer.Write(Constants.PhysicsFile.s_HeaderStartCommand);
			writer.Write(1);
			writer.Write((int)file.FileType);
			writer.Write(Constants.PhysicsFile.s_ExtensionHeadersStartCommand);
			try
			{
				for (int i = 0; i < this._extensionHeaderWriterList.Count; i++)
				{
					this._extensionHeaderWriterList[i].WriteHeader(file, writer);
				}
			}
			catch (Exception arg)
			{
				Debug.Log(string.Format("Extension writer failed to write:{0}", arg));
			}
			writer.Write(Constants.PhysicsFile.s_HeaderEndCommand);
		}

		// Token: 0x040000A9 RID: 169
		private readonly PhysicsWriterMap _writerMap;

		// Token: 0x040000AA RID: 170
		private readonly List<IPhysicsFileExtensionHeaderWriter> _extensionHeaderWriterList;
	}
}
