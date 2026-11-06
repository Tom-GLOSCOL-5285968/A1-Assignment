using System;
using Studio.Common;

namespace Studio.Connectivity
{
	// Token: 0x02000029 RID: 41
	public class PhysicsFile : ICopier<PhysicsFile>
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000301A File Offset: 0x0000121A
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00003022 File Offset: 0x00001222
		public string FileName
		{
			get
			{
				return this._fileName;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._fileName = value;
				this._fileNameLower = this._fileName.ToLower();
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003045 File Offset: 0x00001245
		public string FileNameLower
		{
			get
			{
				return this._fileNameLower;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000304D File Offset: 0x0000124D
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003055 File Offset: 0x00001255
		public string FilePath
		{
			get
			{
				return this._filePath;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._filePath = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003067 File Offset: 0x00001267
		public PhysicsType FileType
		{
			get
			{
				return this._fileType;
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003070 File Offset: 0x00001270
		public bool CopyInto(PhysicsFile destination)
		{
			if (destination == null)
			{
				return false;
			}
			destination._fileName = this._fileName;
			destination._fileNameLower = this._fileNameLower;
			destination._filePath = this._filePath;
			destination._fileType = this._fileType;
			destination.ReadOnly = this.ReadOnly;
			return true;
		}

		// Token: 0x040000A1 RID: 161
		private string _fileName;

		// Token: 0x040000A2 RID: 162
		private string _fileNameLower;

		// Token: 0x040000A3 RID: 163
		private string _filePath;

		// Token: 0x040000A4 RID: 164
		protected PhysicsType _fileType;

		// Token: 0x040000A5 RID: 165
		public bool ReadOnly;
	}
}
