using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000048 RID: 72
	public class Hinge : Connectivity<Hinge>
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000578E File Offset: 0x0000398E
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00005796 File Offset: 0x00003996
		public float FlipLimitMax
		{
			get
			{
				return this._flipLimitMax;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._flipLimitMax = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000057A8 File Offset: 0x000039A8
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000057B0 File Offset: 0x000039B0
		public float FlipLimitMin
		{
			get
			{
				return this._flipLimitMin;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._flipLimitMin = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000057C2 File Offset: 0x000039C2
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000057CA File Offset: 0x000039CA
		public float LimitMax
		{
			get
			{
				return this._limitMax;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._limitMax = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000134 RID: 308 RVA: 0x000057DC File Offset: 0x000039DC
		// (set) Token: 0x06000135 RID: 309 RVA: 0x000057E4 File Offset: 0x000039E4
		public float LimitMin
		{
			get
			{
				return this._limitMin;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._limitMin = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000136 RID: 310 RVA: 0x000057F6 File Offset: 0x000039F6
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000057FE File Offset: 0x000039FE
		public bool IsOriented
		{
			get
			{
				return this._isOriented;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._isOriented = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00005810 File Offset: 0x00003A10
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00005818 File Offset: 0x00003A18
		public string Tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._tag = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000582A File Offset: 0x00003A2A
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Hinge;
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005831 File Offset: 0x00003A31
		public override bool CopyInto(Hinge destination)
		{
			return base.CopyInto(destination);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00005840 File Offset: 0x00003A40
		public override bool IsConnectableWithRotation(IConnectivity toConn, float angleThresholdInDegree)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float num = Mathf.Cos(angleThresholdInDegree * 0.017453292f);
			float num2 = Vector3.Dot(this.DirectionVector, toConn.DirectionVector);
			return (!this._isOriented || num2 >= num) && !Studio.Common.Math.IsApproximate(num2, 0f, num);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005894 File Offset: 0x00003A94
		public override bool IsConnectableWithRotation(Quaternion testQuaternionOfPart, IConnectivity toConn)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float num = Vector3.Dot(testQuaternionOfPart * this.LocalDirectionVector, toConn.DirectionVector);
			return (!this._isOriented || num >= 1E-06f) && !Studio.Common.Math.IsApproximate(num, 0f);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000058E4 File Offset: 0x00003AE4
		public override bool IsConnectableWithTransform(IConnectivity toConn)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float num = Vector3.Dot(this.DirectionVector, toConn.DirectionVector);
			return (!this._isOriented || num >= 0.9999f) && !Studio.Common.Math.IsApproximate(num, 0f, 0.9999f) && (toConn.Position - this.Position).magnitude <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000595C File Offset: 0x00003B5C
		public override bool IsConnectableWithTransform(Matrix4x4 testTransformOfPart, IConnectivity toConn)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float num = Vector3.Dot(testTransformOfPart.MultiplyVector(this.LocalDirectionVector), toConn.DirectionVector);
			return (!this._isOriented || num >= 0.9999f) && !Studio.Common.Math.IsApproximate(num, 0f, 0.9999f) && Vector3.Dot(toConn.Position - testTransformOfPart.MultiplyPoint3x4(this.LocalPosition), testTransformOfPart.MultiplyVector(this.LocalDirectionVector)) <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000059EC File Offset: 0x00003BEC
		public override ConnectivityTestResult GetTransformMatrixForConnection(Camera camera, float screenDepthDiff, Matrix4x4 parentInitialTransform, Matrix4x4 parentCombinedTransform, IConnectivity toConn)
		{
			ConnectivityTestResult connectivityTestResult = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn,
				IsSuccess = true
			};
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(parentInitialTransform);
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, toConn) * quaternionFromTransformMatrix;
			Vector3 pos = toConn.Position - quaternion * this.LocalPosition;
			connectivityTestResult.NewTransform = Matrix4x4.TRS(pos, quaternion, Vector3.one);
			if (!this.IsConnectableWithTransform(connectivityTestResult.NewTransform, toConn))
			{
				connectivityTestResult.IsSuccess = false;
			}
			else
			{
				connectivityTestResult.NewTransform *= parentInitialTransform.inverse;
			}
			return connectivityTestResult;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005A9C File Offset: 0x00003C9C
		public override Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, IConnectivity toConn)
		{
			Vector3 vector = initialPartQuaternion * this.LocalDirectionVector;
			Quaternion quaternion = Quaternion.FromToRotation(vector, toConn.DirectionVector);
			if (this._isOriented)
			{
				return quaternion;
			}
			Quaternion quaternion2 = Quaternion.FromToRotation(-vector, toConn.DirectionVector);
			if ((quaternion * vector - vector).magnitude < (quaternion2 * vector - vector).magnitude)
			{
				return quaternion;
			}
			return quaternion2;
		}

		// Token: 0x040000DE RID: 222
		private float _flipLimitMax;

		// Token: 0x040000DF RID: 223
		private float _flipLimitMin;

		// Token: 0x040000E0 RID: 224
		private float _limitMax;

		// Token: 0x040000E1 RID: 225
		private float _limitMin;

		// Token: 0x040000E2 RID: 226
		private bool _isOriented;

		// Token: 0x040000E3 RID: 227
		private string _tag;
	}
}
