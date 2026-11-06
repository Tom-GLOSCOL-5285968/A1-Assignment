using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000038 RID: 56
	public class Ball : Connectivity<Ball>
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00004870 File Offset: 0x00002A70
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00004878 File Offset: 0x00002A78
		public float[] FlexAttributes
		{
			get
			{
				return this._flexAttributes;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._flexAttributes = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000488A File Offset: 0x00002A8A
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Ball;
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00004894 File Offset: 0x00002A94
		public override bool CopyInto(Ball destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			if (this._flexAttributes == null)
			{
				return true;
			}
			destination._flexAttributes = new float[this._flexAttributes.Length];
			for (int i = 0; i < this._flexAttributes.Length; i++)
			{
				destination._flexAttributes[i] = this._flexAttributes[i];
			}
			return true;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000048ED File Offset: 0x00002AED
		public override bool IsConnectableWithRotation(IConnectivity toConn, float angleThresholdInDegree)
		{
			return this.IsConnectable(toConn);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000048F6 File Offset: 0x00002AF6
		public override bool IsConnectableWithRotation(Quaternion testQuaternionOfPart, IConnectivity toConn)
		{
			return this.IsConnectableWithRotation(toConn);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000048FF File Offset: 0x00002AFF
		public override bool IsConnectableWithTransform(IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && Vector3.Dot(toConn.Position - this.Position, this.DirectionVector) <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004934 File Offset: 0x00002B34
		public override bool IsConnectableWithTransform(Matrix4x4 testTransformOfPart, IConnectivity toConn)
		{
			return this.IsConnectableWithRotation(toConn) && Vector3.Dot(toConn.Position - testTransformOfPart.MultiplyPoint3x4(this.LocalPosition), testTransformOfPart.MultiplyVector(this.LocalDirectionVector)) <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004984 File Offset: 0x00002B84
		public override ConnectivityTestResult GetTransformMatrixForConnection(Camera camera, float screenDepthDiff, Matrix4x4 parentInitialTransform, Matrix4x4 parentCombinedTransform, IConnectivity toConn)
		{
			ConnectivityTestResult connectivityTestResult = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn,
				IsSuccess = true
			};
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(parentInitialTransform);
			Vector3 pos = toConn.Position - quaternionFromTransformMatrix * this.LocalPosition;
			connectivityTestResult.NewTransform = Matrix4x4.TRS(pos, quaternionFromTransformMatrix, Vector3.one);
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

		// Token: 0x060000DA RID: 218 RVA: 0x00004A20 File Offset: 0x00002C20
		public override ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn)
		{
			ConnectivityTestResult result = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn
			};
			if (!this.IsConnectableWithRotation(toConn))
			{
				return result;
			}
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(base.ParentTransformable.TransformMatrix);
			Matrix4x4 newTransform = Matrix4x4.TRS(toConn.Position - quaternionFromTransformMatrix * this.LocalPosition, quaternionFromTransformMatrix, Vector3.one);
			result.IsSuccess = true;
			result.NewTransform = newTransform;
			return result;
		}

		// Token: 0x040000C0 RID: 192
		private float[] _flexAttributes;
	}
}
