using System;
using System.Collections.Generic;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000066 RID: 102
	public class PhysicsWriterMap
	{
		// Token: 0x0600021B RID: 539 RVA: 0x00008E10 File Offset: 0x00007010
		[Inject]
		public void InjectWriters(List<IPhysicsWriter> writerList)
		{
			this._physicsWritersMap = new Dictionary<Type, IPhysicsWriter>(writerList.Count);
			for (int i = 0; i < writerList.Count; i++)
			{
				IPhysicsWriter physicsWriter = writerList[i];
				Type[] writableTypes = physicsWriter.WritableTypes;
				for (int j = 0; j < writableTypes.Length; j++)
				{
					this._physicsWritersMap[writableTypes[j]] = physicsWriter;
				}
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00008E6B File Offset: 0x0000706B
		public void RegisterPhysicsWriter<T>(IPhysicsWriter writer)
		{
			this._physicsWritersMap[typeof(T)] = writer;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00008E83 File Offset: 0x00007083
		public void DeregisterPhysicsWriter<T>()
		{
			this._physicsWritersMap.Remove(typeof(T));
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00008E9C File Offset: 0x0000709C
		public IPhysicsWriter GetPhysicsWriter(Type type)
		{
			IPhysicsWriter result;
			this._physicsWritersMap.TryGetValue(type, out result);
			return result;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00008EBC File Offset: 0x000070BC
		public IPhysicsWriter GetPhysicsWriter<T>()
		{
			IPhysicsWriter result;
			this._physicsWritersMap.TryGetValue(typeof(T), out result);
			return result;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00008EE2 File Offset: 0x000070E2
		public bool TryGetWriter(Type type, out IPhysicsWriter writer)
		{
			return this._physicsWritersMap.TryGetValue(type, out writer);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00008EF1 File Offset: 0x000070F1
		public bool TryGetWriter<T>(out IPhysicsWriter writer)
		{
			return this._physicsWritersMap.TryGetValue(typeof(T), out writer);
		}

		// Token: 0x0400012F RID: 303
		private Dictionary<Type, IPhysicsWriter> _physicsWritersMap;
	}
}
