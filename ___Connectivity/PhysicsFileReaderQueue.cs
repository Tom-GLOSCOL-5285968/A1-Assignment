using System;
using System.IO;
using Studio.Common.Jobs;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200000A RID: 10
	public class PhysicsFileReaderQueue : ProcessWorkQueue<string, PhysicsFile>
	{
		// Token: 0x06000015 RID: 21 RVA: 0x0000257B File Offset: 0x0000077B
		public PhysicsFileReaderQueue(IMainThreadJobQueue syncJobQueue, AsyncJobQueueFactory asyncJobQueueFactory, PhysicsFileReader fileReader, IPhysicsDatabaseSettings settings) : base(syncJobQueue, asyncJobQueueFactory)
		{
			this._fileReader = fileReader;
			this._settings = settings;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002594 File Offset: 0x00000794
		public void DeserializeFile(string path, Action<PhysicsFile> asyncOnComplete = null, Action<PhysicsFile> syncOnComplete = null)
		{
			if (string.IsNullOrEmpty(path))
			{
				return;
			}
			string fileName = Path.GetFileName(path);
			base.QueueWork(fileName, path, asyncOnComplete, syncOnComplete, true);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000025BC File Offset: 0x000007BC
		protected override PhysicsFile DoWork(ProcessWorkQueue<string, PhysicsFile>.ProcessData readerData)
		{
			string text = readerData.CustomData as string;
			if (text == null)
			{
				Debug.LogError(string.Format("Custom data {0} in PhysicsFileReaderQueue is not a string.", readerData.CustomData));
				return null;
			}
			Stream stream = this._settings.FileSystem.OpenFile(text);
			PhysicsFile result;
			try
			{
				if (!stream.CanSeek)
				{
					MemoryStream memoryStream = new MemoryStream();
					stream.CopyTo(memoryStream);
					stream.Dispose();
					memoryStream.Position = 0L;
					stream = memoryStream;
				}
				PhysicsFile physicsFile;
				this._fileReader.TryReadFile(stream, text, out physicsFile);
				result = physicsFile;
			}
			finally
			{
				stream.Dispose();
			}
			return result;
		}

		// Token: 0x04000007 RID: 7
		private readonly PhysicsFileReader _fileReader;

		// Token: 0x04000008 RID: 8
		private readonly IPhysicsDatabaseSettings _settings;
	}
}
