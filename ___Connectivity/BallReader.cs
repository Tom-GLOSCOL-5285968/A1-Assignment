using System;
using System.IO;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x0200004D RID: 77
	public class BallReader : ConnectivityReader
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00006BD2 File Offset: 0x00004DD2
		public BallReader(IFactory<Ball> factory)
		{
			this._factory = factory;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00006BE1 File Offset: 0x00004DE1
		public override Type[] ReadableTypes
		{
			get
			{
				return BallReader.s_ReadableTypes;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00006BE8 File Offset: 0x00004DE8
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return BallReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00006BEF File Offset: 0x00004DEF
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return BallReader.s_OldReadableTypes;
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006BF8 File Offset: 0x00004DF8
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Ball ball = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, ball))
			{
				return false;
			}
			physicsObject = ball;
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			if (tokens.Length > currentIndex + 1)
			{
				string[] array = tokens[currentIndex].Split(BallReader.s_Separators);
				if (array.Length != 0)
				{
					float[] array2 = new float[array.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array2[i] = float.Parse(array[i]);
					}
					ball.FlexAttributes = array2;
				}
			}
			ball.ReadOnly = true;
			return true;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006C88 File Offset: 0x00004E88
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Ball ball = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, ball))
			{
				return false;
			}
			physicsObject = ball;
			BinaryReader binaryReader = readerData.BinaryReader;
			if (readerData.SerializationVersion > 0 && binaryReader.ReadBoolean())
			{
				int num = (int)binaryReader.ReadInt16();
				if (num > 0)
				{
					float[] array = new float[num];
					for (int i = 0; i < num; i++)
					{
						array[i] = binaryReader.ReadSingle();
					}
					ball.FlexAttributes = array;
				}
			}
			base.TryReadFileNameFromBinary(readerData, ball);
			ball.ReadOnly = true;
			return true;
		}

		// Token: 0x040000F7 RID: 247
		private static readonly char[] s_Separators = new char[]
		{
			','
		};

		// Token: 0x040000F8 RID: 248
		private readonly IFactory<Ball> _factory;

		// Token: 0x040000F9 RID: 249
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Ball)
		};

		// Token: 0x040000FA RID: 250
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Ball
		};

		// Token: 0x040000FB RID: 251
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.Ball
		};
	}
}
