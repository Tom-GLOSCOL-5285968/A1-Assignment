using System;
using System.Collections.Generic;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200003A RID: 58
	public abstract class Connectivity : IConnectivity, IPhysics, ICopier<IConnectivity>
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00004AE0 File Offset: 0x00002CE0
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00004AED File Offset: 0x00002CED
		public IConnectivity OriginalConnectivity
		{
			get
			{
				return this._originalConnectivity ?? this;
			}
			set
			{
				this._originalConnectivity = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004AF6 File Offset: 0x00002CF6
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00004AFE File Offset: 0x00002CFE
		public ITransformable ParentTransformable { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00004B07 File Offset: 0x00002D07
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00004B0F File Offset: 0x00002D0F
		public ITransformable OriginalParentTransformable { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00004B18 File Offset: 0x00002D18
		public virtual PhysicsType PhysicsType
		{
			get
			{
				return PhysicsType.Connectivity;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00004B1B File Offset: 0x00002D1B
		public virtual ConnectivityType ConnectivityType { get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00004B23 File Offset: 0x00002D23
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00004B2B File Offset: 0x00002D2B
		public Matrix4x4 TransformMatrix
		{
			get
			{
				return this._transformMatrix;
			}
			set
			{
				this._transformMatrix = value;
				this._cachedLocalPosition = Vector3.zero;
				this._cachedLocalFrontDirectionVector = Vector3.zero;
				this._cachedLocalDirectionVector = Vector3.zero;
				this.UpdateConnectivityOrientationInfo();
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00004B5B File Offset: 0x00002D5B
		public virtual Vector3 LocalPosition
		{
			get
			{
				if (this._cachedLocalPosition == Vector3.zero)
				{
					this._cachedLocalPosition = this._transformMatrix.GetColumn(3);
				}
				return this._cachedLocalPosition;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004B8C File Offset: 0x00002D8C
		public virtual Vector3 Position
		{
			get
			{
				if (this._cachedPosition == Vector3.zero)
				{
					this._cachedPosition = ((this.ParentTransformable != null) ? this.ParentTransformable.TransformMatrix.MultiplyPoint3x4(this.LocalPosition) : this.LocalPosition);
				}
				return this._cachedPosition;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00004BE0 File Offset: 0x00002DE0
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00004BE8 File Offset: 0x00002DE8
		public virtual float Length
		{
			get
			{
				return this._length;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._length = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00004BFA File Offset: 0x00002DFA
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00004C2A File Offset: 0x00002E2A
		public virtual Vector3 LocalDirectionVector
		{
			get
			{
				if (this._cachedLocalDirectionVector == Vector3.zero)
				{
					this._cachedLocalDirectionVector = this._transformMatrix.MultiplyVector(Vector3.up);
				}
				return this._cachedLocalDirectionVector;
			}
			set
			{
				this._cachedLocalDirectionVector = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00004C34 File Offset: 0x00002E34
		public virtual Vector3 DirectionVector
		{
			get
			{
				if (this._cachedDirectionVector == Vector3.zero)
				{
					this._cachedDirectionVector = ((this.ParentTransformable != null) ? this.ParentTransformable.TransformMatrix.MultiplyVector(this.LocalDirectionVector).normalized : this.LocalDirectionVector);
				}
				return this._cachedDirectionVector;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00004C90 File Offset: 0x00002E90
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00004CC0 File Offset: 0x00002EC0
		public virtual Vector3 LocalForward
		{
			get
			{
				if (this._cachedLocalFrontDirectionVector == Vector3.zero)
				{
					this._cachedLocalFrontDirectionVector = this._transformMatrix.MultiplyVector(Vector3.forward);
				}
				return this._cachedLocalFrontDirectionVector;
			}
			set
			{
				this._cachedLocalFrontDirectionVector = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00004CCC File Offset: 0x00002ECC
		public virtual Vector3 Forward
		{
			get
			{
				if (this._cachedFrontDirectionVector == Vector3.zero)
				{
					this._cachedFrontDirectionVector = ((this.ParentTransformable != null) ? this.ParentTransformable.TransformMatrix.MultiplyVector(this.LocalForward) : this.LocalForward);
				}
				return this._cachedFrontDirectionVector;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00004D20 File Offset: 0x00002F20
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00004D28 File Offset: 0x00002F28
		public virtual int SubType
		{
			get
			{
				return this._subType;
			}
			set
			{
				this._subType = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00004D31 File Offset: 0x00002F31
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00004D39 File Offset: 0x00002F39
		public string FileName
		{
			get
			{
				return this._fileName;
			}
			set
			{
				this._fileName = value;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00004D44 File Offset: 0x00002F44
		protected Connectivity()
		{
			this._transformMatrix = Matrix4x4.identity;
			this._cachedDirectionVector = Vector3.down;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004DB0 File Offset: 0x00002FB0
		public virtual bool CopyInto(IConnectivity dest)
		{
			Connectivity connectivity = dest as Connectivity;
			if (connectivity == null)
			{
				return false;
			}
			connectivity.ParentTransformable = this.ParentTransformable;
			connectivity.OriginalParentTransformable = this.OriginalParentTransformable;
			connectivity._cachedDirectionVector = this._cachedDirectionVector;
			connectivity._cachedLocalDirectionVector = this._cachedLocalDirectionVector;
			connectivity._cachedFrontDirectionVector = this._cachedFrontDirectionVector;
			connectivity._cachedLocalFrontDirectionVector = this._cachedLocalFrontDirectionVector;
			connectivity._cachedPosition = this._cachedPosition;
			connectivity._cachedLocalPosition = this._cachedLocalPosition;
			connectivity._transformMatrix = this._transformMatrix;
			connectivity._fileName = this._fileName;
			connectivity._subType = this._subType;
			connectivity._connectivityType = this._connectivityType;
			return true;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004E5A File Offset: 0x0000305A
		public virtual void UpdateConnectivityOrientationInfo()
		{
			if (this.ParentTransformable == null)
			{
				return;
			}
			this.UpdateConnectivityOrientationInfo(this.ParentTransformable.TransformMatrix);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004E78 File Offset: 0x00003078
		public virtual void UpdateConnectivityOrientationInfo(Matrix4x4 newTransform)
		{
			if (this.ParentTransformable == null)
			{
				return;
			}
			this._cachedPosition = newTransform.MultiplyPoint3x4(this.LocalPosition);
			this._cachedDirectionVector = newTransform.MultiplyVector(this.LocalDirectionVector).normalized;
			this._cachedFrontDirectionVector = newTransform.MultiplyVector(this.LocalForward).normalized;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004ED7 File Offset: 0x000030D7
		public virtual bool IsConnectable(IConnectivity other)
		{
			return Connectivity.IsConnectable(this, other);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004EE0 File Offset: 0x000030E0
		public virtual bool IsConnectable(Matrix4x4 testPartTransformMatrix, List<IConnectivity> toConnectors)
		{
			return false;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004EE3 File Offset: 0x000030E3
		public virtual bool IsConnectableWithRotation(IConnectivity toConnector)
		{
			return this.IsConnectableWithRotation(toConnector, 45.57f);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004EF1 File Offset: 0x000030F1
		public virtual bool IsConnectableWithRotation(IConnectivity toConnector, float angleThresholdInDegree)
		{
			return false;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004EF4 File Offset: 0x000030F4
		public virtual bool IsConnectableWithRotation(Quaternion testPartQuaternion, IConnectivity toConnector)
		{
			return false;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00004EF7 File Offset: 0x000030F7
		public virtual bool IsConnectableWithTransform(IConnectivity toConnector)
		{
			return false;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004EFA File Offset: 0x000030FA
		public virtual bool IsConnectableWithTransform(Matrix4x4 testPartTransformMatrix, IConnectivity toConnector)
		{
			return false;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00004EFD File Offset: 0x000030FD
		public virtual Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, IConnectivity toConn)
		{
			return Quaternion.FromToRotation(initialPartQuaternion * this.LocalDirectionVector, toConn.DirectionVector);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00004F18 File Offset: 0x00003118
		public virtual ConnectivityTestResult GetTransformMatrixForConnection(Camera camera, float screenDepthDiff, Matrix4x4 parentInitialTransform, Matrix4x4 parentCombinedTransform, IConnectivity toConn)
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
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(parentInitialTransform);
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, toConn) * quaternionFromTransformMatrix;
			Matrix4x4 matrix4x = Matrix4x4.TRS(toConn.Position - quaternion * this.LocalPosition, quaternion, Vector3.one);
			matrix4x *= parentInitialTransform.inverse;
			result.IsSuccess = true;
			result.NewTransform = matrix4x;
			return result;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00004FA8 File Offset: 0x000031A8
		public virtual ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity firstTargetConnectivity, Vector3 firstSourceOffset, Vector3 firstTargetOffset, IConnectivity secondSourceConnectivity, IConnectivity secondTargetConnectivity, Vector3 secondSourceOffset, Vector3 secondTargetOffset, float distanceTolerance = 1f)
		{
			ConnectivityTestResult result = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = firstTargetConnectivity,
				IsSuccess = false
			};
			if (!this.IsConnectable(firstTargetConnectivity))
			{
				return result;
			}
			Vector3 point = secondSourceConnectivity.Position + secondSourceOffset - (this.Position + firstSourceOffset);
			Vector3 vector = secondTargetConnectivity.Position + secondTargetOffset - (firstTargetConnectivity.Position + firstTargetOffset);
			if (Mathf.Abs(point.magnitude - vector.magnitude) > distanceTolerance)
			{
				return result;
			}
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(this.ParentTransformable.TransformMatrix);
			ConnectivityTestResult transformMatrixForConnection = this.GetTransformMatrixForConnection(firstTargetConnectivity, firstSourceOffset, firstTargetOffset);
			if (!transformMatrixForConnection.IsSuccess)
			{
				return result;
			}
			Matrix4x4 newTransform = transformMatrixForConnection.NewTransform;
			Quaternion quaternion = newTransform.rotation * Quaternion.Inverse(quaternionFromTransformMatrix);
			Vector3 normalized = (quaternion * quaternionFromTransformMatrix * this.LocalDirectionVector).normalized;
			Quaternion rotation = Quaternion.FromToRotation(normalized, Vector3.up);
			Vector3 vector2 = quaternion * point;
			Vector3 fromDirection = rotation * (vector2 - normalized * Vector3.Dot(vector2, normalized));
			Vector3 toDirection = rotation * (vector - normalized * Vector3.Dot(vector, normalized));
			Quaternion quaternion2 = Quaternion.AngleAxis(Quaternion.FromToRotation(fromDirection, toDirection).eulerAngles.y, normalized) * quaternion * quaternionFromTransformMatrix;
			Matrix4x4 newTransform2 = Matrix4x4.TRS(firstTargetConnectivity.Position + firstTargetOffset - quaternion2 * (this.LocalPosition + Quaternion.Inverse(quaternionFromTransformMatrix) * firstSourceOffset), quaternion2, Vector3.one);
			result.IsSuccess = true;
			result.NewTransform = newTransform2;
			return result;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000516C File Offset: 0x0000336C
		public virtual ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn, Vector3 fromOffset, Vector3 toOffset)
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
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(this.ParentTransformable.TransformMatrix);
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, toConn) * quaternionFromTransformMatrix;
			Matrix4x4 newTransform = Matrix4x4.TRS(toConn.Position + toOffset - quaternion * (this.LocalPosition + Quaternion.Inverse(quaternionFromTransformMatrix) * fromOffset), quaternion, Vector3.one);
			result.IsSuccess = true;
			result.NewTransform = newTransform;
			return result;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000520C File Offset: 0x0000340C
		public virtual ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn)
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
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(this.ParentTransformable.TransformMatrix);
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, toConn) * quaternionFromTransformMatrix;
			Matrix4x4 newTransform = Matrix4x4.TRS(toConn.Position - quaternion * this.LocalPosition, quaternion, Vector3.one);
			result.IsSuccess = true;
			result.NewTransform = newTransform;
			return result;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005294 File Offset: 0x00003494
		public static bool IsConnectable(IConnectivity conn1, IConnectivity conn2)
		{
			return conn1.ConnectivityType == conn2.ConnectivityType && ((conn1.SubType % 2 == 0 && conn1.SubType + 1 == conn2.SubType) || (conn2.SubType % 2 == 0 && conn2.SubType + 1 == conn1.SubType));
		}

		// Token: 0x040000C1 RID: 193
		public bool ReadOnly;

		// Token: 0x040000C2 RID: 194
		public bool IsAlreadyConnected;

		// Token: 0x040000C3 RID: 195
		public IConnectivity ConnectedConnectivity;

		// Token: 0x040000C4 RID: 196
		private Vector3 _cachedDirectionVector = Vector3.zero;

		// Token: 0x040000C5 RID: 197
		private Vector3 _cachedLocalDirectionVector = Vector3.zero;

		// Token: 0x040000C6 RID: 198
		private Vector3 _cachedFrontDirectionVector = Vector3.zero;

		// Token: 0x040000C7 RID: 199
		private Vector3 _cachedLocalFrontDirectionVector = Vector3.zero;

		// Token: 0x040000C8 RID: 200
		protected float _length;

		// Token: 0x040000C9 RID: 201
		protected Matrix4x4 _transformMatrix;

		// Token: 0x040000CA RID: 202
		protected Vector3 _cachedPosition = Vector3.zero;

		// Token: 0x040000CB RID: 203
		protected Vector3 _cachedLocalPosition = Vector3.zero;

		// Token: 0x040000CC RID: 204
		protected string _fileName;

		// Token: 0x040000CD RID: 205
		protected int _subType;

		// Token: 0x040000CE RID: 206
		private ConnectivityType _connectivityType;

		// Token: 0x040000CF RID: 207
		private IConnectivity _originalConnectivity;

		// Token: 0x040000D0 RID: 208
		private Dictionary<IConnectivity, bool> _connectedConnectivitiesMap;
	}
}
