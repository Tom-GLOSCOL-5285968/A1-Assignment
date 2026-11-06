using System;
using System.Text;

namespace Studio.Connectivity
{
	// Token: 0x02000004 RID: 4
	public static class Constants
	{
		// Token: 0x04000001 RID: 1
		public const string k_NewLine = "\r\n";

		// Token: 0x04000002 RID: 2
		public const string k_FloatFormat = "0.####";

		// Token: 0x04000003 RID: 3
		public const string k_PreciseFloatFormat = "0.#######";

		// Token: 0x02000069 RID: 105
		public static class Connectivity
		{
			// Token: 0x04000137 RID: 311
			public const float k_RotationEpsilonAgainstPart = 1E-06f;

			// Token: 0x04000138 RID: 312
			public const float k_TransformEpsilon = 0.9999f;

			// Token: 0x04000139 RID: 313
			public const float k_RotationEpsilon = 1E-06f;

			// Token: 0x0400013A RID: 314
			public const float k_AngleThresholdInDegreeForSnapIn = 45.57f;

			// Token: 0x0400013B RID: 315
			public const float k_AngleThresholdInDegreeForSnapInFixedType = 89.99994f;

			// Token: 0x0400013C RID: 316
			public const float k_AngleThresholdInDegreeForSnapInRailType = 89.99994f;
		}

		// Token: 0x0200006A RID: 106
		public static class PhysicsFile
		{
			// Token: 0x0400013D RID: 317
			public static readonly byte[] s_HeaderStartCommand = Encoding.ASCII.GetBytes("!!HS");

			// Token: 0x0400013E RID: 318
			public static readonly byte[] s_ExtensionHeadersStartCommand = Encoding.ASCII.GetBytes("!!ES");

			// Token: 0x0400013F RID: 319
			public static readonly byte[] s_HeaderEndCommand = Encoding.ASCII.GetBytes("!!DS");

			// Token: 0x04000140 RID: 320
			public const int k_HeaderByteSequenceSize = 4;

			// Token: 0x04000141 RID: 321
			public const string k_ColliderFileExtension = ".col";

			// Token: 0x04000142 RID: 322
			public const string k_ConnectivityFileExtension = ".conn";

			// Token: 0x0200006F RID: 111
			public static class SerializationVersion
			{
				// Token: 0x04000148 RID: 328
				public const int k_V1 = 1;

				// Token: 0x04000149 RID: 329
				public const int k_Latest = 1;

				// Token: 0x0400014A RID: 330
				public const int k_Original = 0;
			}
		}
	}
}
