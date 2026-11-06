using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200004B RID: 75
	public class Rail : Connectivity<Rail>
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000065E5 File Offset: 0x000047E5
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Rail;
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000065EC File Offset: 0x000047EC
		public override bool CopyInto(Rail destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			destination._length = this._length;
			return true;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006606 File Offset: 0x00004806
		public override bool IsConnectableWithRotation(IConnectivity toConnector)
		{
			return this.IsConnectableWithRotation(toConnector, 89.99994f);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00006614 File Offset: 0x00004814
		public override bool IsConnectableWithRotation(IConnectivity toConn, float angleThresholdInDegree)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float precision = Mathf.Cos(angleThresholdInDegree * 0.017453292f);
			return !Studio.Common.Math.IsApproximate(Vector3.Dot(this.DirectionVector, toConn.DirectionVector), 0f, precision);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006658 File Offset: 0x00004858
		public override bool IsConnectableWithRotation(Quaternion testQuaternionOfPart, IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && !Studio.Common.Math.IsApproximate(Vector3.Dot(testQuaternionOfPart * this.LocalDirectionVector, toConn.DirectionVector), 0f);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000668C File Offset: 0x0000488C
		public override bool IsConnectableWithTransform(IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && !Studio.Common.Math.IsApproximate(Vector3.Dot(this.DirectionVector, toConn.DirectionVector), 0f, 0.9999f) && Vector3.Dot(toConn.Position - this.Position, this.DirectionVector) <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000066F0 File Offset: 0x000048F0
		public override bool IsConnectableWithTransform(Matrix4x4 testTransformOfPart, IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && !Studio.Common.Math.IsApproximate(Vector3.Dot(testTransformOfPart.MultiplyVector(this.LocalDirectionVector), toConn.DirectionVector), 0f, 0.9999f) && Vector3.Dot(toConn.Position - testTransformOfPart.MultiplyPoint3x4(this.LocalPosition), testTransformOfPart.MultiplyVector(this.LocalDirectionVector)) <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000676C File Offset: 0x0000496C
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

		// Token: 0x0600017F RID: 383 RVA: 0x00006819 File Offset: 0x00004A19
		public override Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, IConnectivity conn)
		{
			return Quaternion.FromToRotation(initialPartQuaternion * this.LocalDirectionVector, conn.DirectionVector);
		}
	}
}
