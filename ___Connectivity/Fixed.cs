using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000047 RID: 71
	public class Fixed : Connectivity<Fixed>
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000054F6 File Offset: 0x000036F6
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000054FE File Offset: 0x000036FE
		public int Axes
		{
			get
			{
				return this._axes;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._axes = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00005510 File Offset: 0x00003710
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00005518 File Offset: 0x00003718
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000552A File Offset: 0x0000372A
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Fixed;
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005531 File Offset: 0x00003731
		public override bool CopyInto(Fixed destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			destination._axes = this._axes;
			destination._tag = this._tag;
			return true;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005557 File Offset: 0x00003757
		public override bool IsConnectableWithRotation(IConnectivity toConnector)
		{
			return this.IsConnectableWithRotation(toConnector, 89.99994f);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005568 File Offset: 0x00003768
		public override bool IsConnectableWithRotation(IConnectivity toConn, float angleThresholdInDegree)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float num = Mathf.Cos(angleThresholdInDegree * 0.017453292f);
			return Vector3.Dot(this.DirectionVector, toConn.DirectionVector) > num;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000055A1 File Offset: 0x000037A1
		public override bool IsConnectableWithRotation(Quaternion testQuaternionOfPart, IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && Vector3.Dot(testQuaternionOfPart * this.LocalDirectionVector, toConn.DirectionVector) > 1E-06f;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000055CC File Offset: 0x000037CC
		public override bool IsConnectableWithTransform(IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && Vector3.Dot(this.DirectionVector, toConn.DirectionVector) >= 0.9999f && (toConn.Position - this.Position).magnitude <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005624 File Offset: 0x00003824
		public override bool IsConnectableWithTransform(Matrix4x4 testTransformOfPart, IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && Vector3.Dot(testTransformOfPart.MultiplyVector(this.LocalDirectionVector), toConn.DirectionVector) >= 0.9999f && (toConn.Position - testTransformOfPart.MultiplyPoint3x4(this.LocalPosition)).magnitude <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000568C File Offset: 0x0000388C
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

		// Token: 0x0600012C RID: 300 RVA: 0x0000573C File Offset: 0x0000393C
		public override Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, IConnectivity toConn)
		{
			Quaternion quaternion = Quaternion.FromToRotation(initialPartQuaternion * this.LocalDirectionVector, toConn.DirectionVector);
			return Quaternion.FromToRotation(quaternion * initialPartQuaternion * this.LocalForward, toConn.Forward) * quaternion;
		}

		// Token: 0x040000DC RID: 220
		private int _axes;

		// Token: 0x040000DD RID: 221
		private string _tag;
	}
}
