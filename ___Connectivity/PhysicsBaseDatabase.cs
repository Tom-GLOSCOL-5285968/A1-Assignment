using System;
using System.Collections.Generic;
using System.IO;

namespace Studio.Connectivity
{
	// Token: 0x02000008 RID: 8
	public abstract class PhysicsBaseDatabase<TBase, TFile> where TBase : IPhysics where TFile : PhysicsFile
	{
		// Token: 0x0600000D RID: 13 RVA: 0x0000242C File Offset: 0x0000062C
		protected PhysicsBaseDatabase(PhysicsFileReaderQueue readerQueue)
		{
			this._fileReaderQueue = readerQueue;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002448 File Offset: 0x00000648
		public virtual void LoadPhysicsForModel(string filePath, string overrideId = null, Action<List<TBase>> onComplete = null)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				return;
			}
			string id = overrideId;
			if (string.IsNullOrEmpty(id))
			{
				id = Path.GetFileNameWithoutExtension(filePath);
			}
			if (string.IsNullOrEmpty(id))
			{
				return;
			}
			this._fileReaderQueue.DeserializeFile(filePath, null, delegate(PhysicsFile file)
			{
				TFile tfile = file as TFile;
				if (tfile == null)
				{
					Action<List<TBase>> onComplete2 = onComplete;
					if (onComplete2 == null)
					{
						return;
					}
					onComplete2(null);
					return;
				}
				else
				{
					this._loadedPhysicsBaseMap.Add(id, tfile);
					Action<List<TBase>> onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3(this.GetListFromFile(tfile));
					return;
				}
			});
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024BC File Offset: 0x000006BC
		public virtual void LoadPhysicsForModel(Dictionary<string, TFile> modelIdToPhysicsFileDic)
		{
			this._loadedPhysicsBaseMap.Clear();
			if (modelIdToPhysicsFileDic == null || modelIdToPhysicsFileDic.Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<string, TFile> keyValuePair in modelIdToPhysicsFileDic)
			{
				this._loadedPhysicsBaseMap.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002534 File Offset: 0x00000734
		public virtual List<TBase> GetPhysicsListForModel(string modelId)
		{
			TFile file;
			this._loadedPhysicsBaseMap.TryGetValue(modelId, out file);
			return this.GetListFromFile(file);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002557 File Offset: 0x00000757
		public virtual void Clear()
		{
			this._loadedPhysicsBaseMap.Clear();
		}

		// Token: 0x06000012 RID: 18
		protected abstract List<TBase> GetListFromFile(TFile file);

		// Token: 0x04000004 RID: 4
		private readonly Dictionary<string, TFile> _loadedPhysicsBaseMap = new Dictionary<string, TFile>();

		// Token: 0x04000005 RID: 5
		private readonly PhysicsFileReaderQueue _fileReaderQueue;
	}
}
