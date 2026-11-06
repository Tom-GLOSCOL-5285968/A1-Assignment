using System;
using System.Collections.Generic;

namespace Studio.Connectivity
{
	// Token: 0x02000030 RID: 48
	public class ColliderReaderMap
	{
		// Token: 0x06000099 RID: 153 RVA: 0x00003700 File Offset: 0x00001900
		public ColliderReaderMap(List<ColliderBaseReader> colliderReaderList)
		{
			this._colliderReadersMap = new Dictionary<int, IPhysicsReader>(colliderReaderList.Count * 2);
			for (int i = 0; i < colliderReaderList.Count; i++)
			{
				ColliderBaseReader colliderBaseReader = colliderReaderList[i];
				ColliderType[] readableColliderTypes = colliderBaseReader.ReadableColliderTypes;
				for (int j = 0; j < readableColliderTypes.Length; j++)
				{
					this._colliderReadersMap[(int)readableColliderTypes[j]] = colliderBaseReader;
				}
				V0PhysicalType[] oldReadableTypes = colliderBaseReader.OldReadableTypes;
				for (int k = 0; k < oldReadableTypes.Length; k++)
				{
					this._colliderReadersMap[(int)oldReadableTypes[k]] = colliderBaseReader;
				}
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003791 File Offset: 0x00001991
		public void RegisterColliderReader(int colliderTypeInt, IPhysicsReader reader)
		{
			this._colliderReadersMap[colliderTypeInt] = reader;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000037A0 File Offset: 0x000019A0
		public void RegisterColliderReader(ColliderType colliderType, IPhysicsReader reader)
		{
			this.RegisterColliderReader((int)colliderType, reader);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000037AA File Offset: 0x000019AA
		public void DeregisterColliderReader(int colliderTypeInt)
		{
			this._colliderReadersMap.Remove(colliderTypeInt);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000037B9 File Offset: 0x000019B9
		public void DeregisterColliderReader(ColliderType colliderType)
		{
			this.DeregisterColliderReader((int)colliderType);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000037C4 File Offset: 0x000019C4
		public IPhysicsReader GetColliderReader(int colliderTypeInt)
		{
			IPhysicsReader result;
			this._colliderReadersMap.TryGetValue(colliderTypeInt, out result);
			return result;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000037E1 File Offset: 0x000019E1
		public IPhysicsReader GetColliderReader(ColliderType colliderTypeInt)
		{
			return this.GetColliderReader((int)colliderTypeInt);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000037EA File Offset: 0x000019EA
		public bool TryGetColliderReader(int colliderTypeInt, out IPhysicsReader reader)
		{
			return this._colliderReadersMap.TryGetValue(colliderTypeInt, out reader);
		}

		// Token: 0x040000AE RID: 174
		private readonly Dictionary<int, IPhysicsReader> _colliderReadersMap;
	}
}
