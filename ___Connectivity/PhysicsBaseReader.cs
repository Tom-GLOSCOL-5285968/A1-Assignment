using System;
using System.IO;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000064 RID: 100
	public abstract class PhysicsBaseReader : IPhysicsReader
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000210 RID: 528
		public abstract Type[] ReadableTypes { get; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000211 RID: 529
		public abstract V0PhysicalType[] OldReadableTypes { get; }

		// Token: 0x06000212 RID: 530 RVA: 0x0000897C File Offset: 0x00006B7C
		protected virtual bool TryReadBaseDataFromString(StringReaderData readerData, IPhysics physicsObject)
		{
			if (physicsObject == null)
			{
				return false;
			}
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			try
			{
				physicsObject.TransformMatrix = new Matrix4x4
				{
					m00 = float.Parse(tokens[currentIndex++]),
					m10 = float.Parse(tokens[currentIndex++]),
					m20 = -float.Parse(tokens[currentIndex++]),
					m01 = float.Parse(tokens[currentIndex++]),
					m11 = float.Parse(tokens[currentIndex++]),
					m21 = -float.Parse(tokens[currentIndex++]),
					m02 = -float.Parse(tokens[currentIndex++]),
					m12 = -float.Parse(tokens[currentIndex++]),
					m22 = float.Parse(tokens[currentIndex++]),
					m03 = Studio.Common.Math.ParseFloat(tokens[currentIndex++], 1E-05f),
					m13 = Studio.Common.Math.ParseFloat(tokens[currentIndex++], 1E-05f),
					m23 = -Studio.Common.Math.ParseFloat(tokens[currentIndex++], 1E-05f),
					m30 = 0f,
					m31 = 0f,
					m32 = 0f,
					m33 = 1f
				};
			}
			catch (Exception arg)
			{
				Debug.Log(string.Format("String parsing error: {0}", arg));
				return false;
			}
			readerData.CurrentIndex = currentIndex;
			return true;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00008B14 File Offset: 0x00006D14
		protected virtual bool TryReadBaseDataFromBinary(BinaryReaderData readerData, IPhysics physicsObject)
		{
			if (physicsObject == null)
			{
				return false;
			}
			BinaryReader binaryReader = readerData.BinaryReader;
			try
			{
				physicsObject.TransformMatrix = new Matrix4x4
				{
					m00 = binaryReader.ReadSingle(),
					m10 = binaryReader.ReadSingle(),
					m20 = -binaryReader.ReadSingle(),
					m01 = binaryReader.ReadSingle(),
					m11 = binaryReader.ReadSingle(),
					m21 = -binaryReader.ReadSingle(),
					m02 = -binaryReader.ReadSingle(),
					m12 = -binaryReader.ReadSingle(),
					m22 = binaryReader.ReadSingle(),
					m03 = Studio.Common.Math.RoundFloat(binaryReader.ReadSingle(), 1E-05f),
					m13 = Studio.Common.Math.RoundFloat(binaryReader.ReadSingle(), 1E-05f),
					m23 = -Studio.Common.Math.RoundFloat(binaryReader.ReadSingle(), 1E-05f),
					m30 = 0f,
					m31 = 0f,
					m32 = 0f,
					m33 = 1f
				};
			}
			catch (Exception arg)
			{
				Debug.Log(string.Format("Binary parsing error: {0}", arg));
			}
			return true;
		}

		// Token: 0x06000214 RID: 532
		public abstract bool TryReadString(StringReaderData readerData, out IPhysics physicsObject);

		// Token: 0x06000215 RID: 533
		public abstract bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject);
	}
}
