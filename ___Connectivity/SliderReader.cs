using System;
using System.IO;
using Studio.Common;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000054 RID: 84
	public class SliderReader : ConnectivityReader
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x00007664 File Offset: 0x00005864
		public SliderReader(IFactory<Slider> factory)
		{
			this._factory = factory;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00007673 File Offset: 0x00005873
		public override Type[] ReadableTypes
		{
			get
			{
				return SliderReader.s_ReadableTypes;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000767A File Offset: 0x0000587A
		public override ConnectivityType[] ReadableConnectivityTypes
		{
			get
			{
				return SliderReader.s_ReadableConnectivityTypes;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00007681 File Offset: 0x00005881
		public override V0PhysicalType[] OldReadableTypes
		{
			get
			{
				return SliderReader.s_OldReadableTypes;
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00007688 File Offset: 0x00005888
		public override bool TryReadString(StringReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Slider slider = this._factory.Create();
			if (!this.TryReadBaseDataFromString(readerData, slider))
			{
				return false;
			}
			physicsObject = slider;
			string[] tokens = readerData.Tokens;
			int currentIndex = readerData.CurrentIndex;
			slider.IsStartCapped = BoolUtility.Parse(tokens[currentIndex++]);
			slider.IsEndCapped = BoolUtility.Parse(tokens[currentIndex++]);
			slider.Length = float.Parse(tokens[currentIndex++]) * 25f;
			slider.IsCylindrical = BoolUtility.Parse(tokens[currentIndex++]);
			readerData.CurrentIndex = currentIndex;
			slider.ReadOnly = true;
			return true;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007720 File Offset: 0x00005920
		public override bool TryReadBinary(BinaryReaderData readerData, out IPhysics physicsObject)
		{
			physicsObject = null;
			Slider slider = this._factory.Create();
			if (!this.TryReadBaseDataFromBinary(readerData, slider))
			{
				return false;
			}
			physicsObject = slider;
			BinaryReader binaryReader = readerData.BinaryReader;
			slider.IsStartCapped = binaryReader.ReadBoolean();
			slider.IsEndCapped = binaryReader.ReadBoolean();
			slider.Length = binaryReader.ReadSingle();
			slider.IsCylindrical = binaryReader.ReadBoolean();
			base.TryReadFileNameFromBinary(readerData, slider);
			slider.ReadOnly = true;
			return true;
		}

		// Token: 0x0400010F RID: 271
		private readonly IFactory<Slider> _factory;

		// Token: 0x04000110 RID: 272
		private static readonly Type[] s_ReadableTypes = new Type[]
		{
			typeof(Slider)
		};

		// Token: 0x04000111 RID: 273
		private static readonly ConnectivityType[] s_ReadableConnectivityTypes = new ConnectivityType[]
		{
			ConnectivityType.Slider
		};

		// Token: 0x04000112 RID: 274
		private static readonly V0PhysicalType[] s_OldReadableTypes = new V0PhysicalType[]
		{
			V0PhysicalType.Slider
		};
	}
}
