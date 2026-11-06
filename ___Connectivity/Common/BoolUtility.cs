using System;

namespace Studio.Common
{
	// Token: 0x02000008 RID: 8
	public static class BoolUtility
	{
		// Token: 0x0600002E RID: 46 RVA: 0x0000316C File Offset: 0x0000136C
		public static bool Parse(string value)
		{
			bool result;
			BoolUtility.TryParse(value, out result);
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003184 File Offset: 0x00001384
		public static bool TryParse(string value, out bool result)
		{
			result = false;
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			char c = value[0];
			if (c == '1' || c == 't' || c == 'T')
			{
				result = true;
				return true;
			}
			return c == '0' || c == 'f' || c == 'F';
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000031CB File Offset: 0x000013CB
		public static string BoolToIntString(bool value)
		{
			if (!value)
			{
				return "0";
			}
			return "1";
		}
	}
}
