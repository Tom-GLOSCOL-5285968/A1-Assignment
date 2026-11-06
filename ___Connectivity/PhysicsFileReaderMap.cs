using System;
using System.Collections.Generic;

namespace Studio.Connectivity
{
	// Token: 0x0200002B RID: 43
	public class PhysicsFileReaderMap
	{
		// Token: 0x06000082 RID: 130 RVA: 0x0000343C File Offset: 0x0000163C
		public PhysicsFileReaderMap(List<IPhysicsFileReader> fileReaderList)
		{
			this._physicsFileReadersMap = new Dictionary<int, IPhysicsFileReader>(fileReaderList.Count);
			for (int i = 0; i < fileReaderList.Count; i++)
			{
				IPhysicsFileReader physicsFileReader = fileReaderList[i];
				this._physicsFileReadersMap[(int)physicsFileReader.ReadableFileType] = physicsFileReader;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000348B File Offset: 0x0000168B
		public void RegisterPhysicsFileReader(int fileTypeCode, IPhysicsFileReader reader)
		{
			this._physicsFileReadersMap[fileTypeCode] = reader;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000349A File Offset: 0x0000169A
		public void DeregisterPhysicsFileReader(int fileTypeCode)
		{
			this._physicsFileReadersMap.Remove(fileTypeCode);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000034AC File Offset: 0x000016AC
		public IPhysicsFileReader GetPhysicsFileReader(int fileTypeCode)
		{
			IPhysicsFileReader result;
			this._physicsFileReadersMap.TryGetValue(fileTypeCode, out result);
			return result;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000034C9 File Offset: 0x000016C9
		public IPhysicsFileReader GetPhysicsFileReader(PhysicsType fileTypeCode)
		{
			return this.GetPhysicsFileReader((int)fileTypeCode);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000034D2 File Offset: 0x000016D2
		public bool TryGetFileReader(int fileTypeCode, out IPhysicsFileReader reader)
		{
			return this._physicsFileReadersMap.TryGetValue(fileTypeCode, out reader);
		}

		// Token: 0x040000A8 RID: 168
		private readonly Dictionary<int, IPhysicsFileReader> _physicsFileReadersMap;
	}
}
