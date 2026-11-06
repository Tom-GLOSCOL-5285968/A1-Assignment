using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x0200004A RID: 74
	public class MatrixItem : IConnectivity, IPhysics, ICopier<IConnectivity>
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00005C98 File Offset: 0x00003E98
		public float Length
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00005C9F File Offset: 0x00003E9F
		public PhysicsType PhysicsType
		{
			get
			{
				return PhysicsType.MatrixItem;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00005CA2 File Offset: 0x00003EA2
		public int SubType
		{
			get
			{
				return this.ParentConnectivity.SubType;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00005CAF File Offset: 0x00003EAF
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00005CB2 File Offset: 0x00003EB2
		public IConnectivity OriginalConnectivity
		{
			get
			{
				return this;
			}
			set
			{
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00005CB4 File Offset: 0x00003EB4
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00005CC1 File Offset: 0x00003EC1
		public ITransformable ParentTransformable
		{
			get
			{
				return this.ParentConnectivity.ParentTransformable;
			}
			set
			{
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00005CC3 File Offset: 0x00003EC3
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public ITransformable OriginalParentTransformable
		{
			get
			{
				return this.ParentConnectivity.OriginalParentTransformable;
			}
			set
			{
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00005CD2 File Offset: 0x00003ED2
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00005CDF File Offset: 0x00003EDF
		public Vector3 LocalDirectionVector
		{
			get
			{
				return this.ParentConnectivity.LocalDirectionVector;
			}
			set
			{
				this.ParentConnectivity.LocalDirectionVector = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00005CED File Offset: 0x00003EED
		public Vector3 DirectionVector
		{
			get
			{
				return this.ParentConnectivity.DirectionVector;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00005CFA File Offset: 0x00003EFA
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00005D07 File Offset: 0x00003F07
		public Vector3 LocalForward
		{
			get
			{
				return this.ParentConnectivity.LocalForward;
			}
			set
			{
				this.ParentConnectivity.LocalForward = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00005D15 File Offset: 0x00003F15
		public Vector3 Forward
		{
			get
			{
				return this.ParentConnectivity.Forward;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00005D22 File Offset: 0x00003F22
		public ConnectivityType ConnectivityType
		{
			get
			{
				return this.ParentConnectivity.ConnectivityType;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00005D2F File Offset: 0x00003F2F
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00005D3C File Offset: 0x00003F3C
		public Matrix4x4 TransformMatrix
		{
			get
			{
				return this.ParentConnectivity.TransformMatrix;
			}
			set
			{
				this.ParentConnectivity.TransformMatrix = value;
				this.UpdateConnectivityOrientationInfo();
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00005D50 File Offset: 0x00003F50
		public Vector3 Position
		{
			get
			{
				if (this._cachedPosition != Vector3.zero)
				{
					return this._cachedPosition;
				}
				if (this.ParentTransformable != null && this.ParentConnectivity != null)
				{
					this._cachedPosition = this.ParentTransformable.TransformMatrix.MultiplyPoint3x4(this.ParentConnectivity.TransformMatrix.MultiplyPoint3x4(this.LocalPosition));
				}
				else
				{
					this._cachedPosition = this.LocalPosition;
				}
				return this._cachedPosition;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00005DCC File Offset: 0x00003FCC
		public Vector3 LocalPosition
		{
			get
			{
				return new Vector3((float)this.RowIndex * 10f, 0f, (float)this.ColumnIndex * 10f);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00005DF2 File Offset: 0x00003FF2
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00005DFA File Offset: 0x00003FFA
		public IConnectivity ParentConnectivity { get; private set; }

		// Token: 0x06000164 RID: 356 RVA: 0x00005E04 File Offset: 0x00004004
		public MatrixItem()
		{
			this.Altitude = (this.OriginalOccupiedArea = 0);
			this.ParentConnectivity = null;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00005E39 File Offset: 0x00004039
		public MatrixItem(IConnectivity parent) : this()
		{
			this.ParentConnectivity = parent;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00005E48 File Offset: 0x00004048
		public MatrixItem(MatrixItem original, IConnectivity parent = null)
		{
			original.CopyInto(this);
			if (parent != null)
			{
				this.ParentConnectivity = parent;
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00005E70 File Offset: 0x00004070
		public bool CopyInto(IConnectivity destination)
		{
			MatrixItem matrixItem = destination as MatrixItem;
			if (matrixItem == null)
			{
				return false;
			}
			matrixItem._cachedPosition = this._cachedPosition;
			matrixItem.ParentConnectivity = this.ParentConnectivity;
			matrixItem.Altitude = this.Altitude;
			matrixItem.OriginalOccupiedArea = this.OriginalOccupiedArea;
			matrixItem.OccupiedArea = this.OccupiedArea;
			matrixItem.ColumnIndex = this.ColumnIndex;
			matrixItem.RowIndex = this.RowIndex;
			return true;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00005EDE File Offset: 0x000040DE
		public void UpdateConnectivityOrientationInfo()
		{
			if (this.ParentTransformable == null)
			{
				return;
			}
			this.UpdateConnectivityOrientationInfo(this.ParentTransformable.TransformMatrix);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005EFC File Offset: 0x000040FC
		public void UpdateConnectivityOrientationInfo(Matrix4x4 newTransform)
		{
			if (this.ParentConnectivity == null)
			{
				return;
			}
			this.ParentConnectivity.UpdateConnectivityOrientationInfo(newTransform);
			this._cachedPosition = newTransform.MultiplyPoint3x4(this.ParentConnectivity.TransformMatrix.MultiplyPoint3x4(this.LocalPosition));
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00005F44 File Offset: 0x00004144
		public void UpdateMatrixOrientationInfo(Matrix4x4 newTransform)
		{
			if (this.ParentConnectivity == null)
			{
				return;
			}
			this._cachedPosition = newTransform.MultiplyPoint3x4(this.ParentConnectivity.TransformMatrix.MultiplyPoint3x4(this.LocalPosition));
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00005F80 File Offset: 0x00004180
		public bool IsConnectable(IConnectivity other)
		{
			MatrixItem matrixItem = other as MatrixItem;
			if (this.ParentConnectivity == null)
			{
				Debug.Log("parent is null");
				return false;
			}
			if (((matrixItem != null) ? matrixItem.ParentConnectivity : null) == null)
			{
				return false;
			}
			MatrixItem matrixItem2;
			MatrixItem matrixItem3;
			if (this.ParentConnectivity is Stud)
			{
				if (matrixItem.ParentConnectivity is Stud)
				{
					return false;
				}
				matrixItem2 = this;
				matrixItem3 = matrixItem;
			}
			else
			{
				if (matrixItem.ParentConnectivity is Hole)
				{
					return false;
				}
				matrixItem2 = matrixItem;
				matrixItem3 = this;
			}
			if (matrixItem2.OccupiedArea < 4)
			{
				return false;
			}
			int altitude = matrixItem2.Altitude;
			if (altitude <= 10)
			{
				if (altitude <= -1)
				{
					if (altitude == -2)
					{
						return true;
					}
					if (altitude == -1)
					{
						return false;
					}
				}
				else
				{
					if (altitude == 3)
					{
						int altitude2 = matrixItem3.Altitude;
						return altitude2 == 20 || altitude2 == 25;
					}
					if (altitude == 10)
					{
						int altitude2 = matrixItem3.Altitude;
						return altitude2 == 10 || altitude2 == 20;
					}
				}
			}
			else if (altitude <= 40)
			{
				if (altitude == 20)
				{
					int altitude2 = matrixItem3.Altitude;
					return altitude2 == 10 || altitude2 == 20 || altitude2 == 30;
				}
				if (altitude == 40)
				{
					return matrixItem3.Altitude == 40;
				}
			}
			else
			{
				if (altitude == 50)
				{
					return matrixItem3.Altitude == 50;
				}
				if (altitude == 60)
				{
					return matrixItem3.Altitude == 20;
				}
			}
			return false;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000060B8 File Offset: 0x000042B8
		public bool IsConnectableWithRotation(IConnectivity toMatrixItem)
		{
			return this.IsConnectableWithRotation(toMatrixItem, 45.57f);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000060C8 File Offset: 0x000042C8
		public bool IsConnectableWithRotation(IConnectivity toMatrixItem, float angleThresholdInDegree)
		{
			if (!this.IsConnectable(toMatrixItem))
			{
				return false;
			}
			float num = Mathf.Cos(angleThresholdInDegree * 0.017453292f);
			return Vector3.Dot(this.DirectionVector, toMatrixItem.DirectionVector) >= num;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00006104 File Offset: 0x00004304
		public bool IsConnectableWithRotation(Quaternion testQuaternionOfPart, IConnectivity toMatrixItem)
		{
			return this.IsConnectable(toMatrixItem) && Vector3.Dot(testQuaternionOfPart * this.LocalDirectionVector, toMatrixItem.DirectionVector) >= 1E-06f;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006134 File Offset: 0x00004334
		public bool IsConnectableWithTransform(IConnectivity toMatrixItem)
		{
			return this.IsConnectableWithRotation(toMatrixItem) && (this.Position - toMatrixItem.Position).magnitude <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00006174 File Offset: 0x00004374
		public bool IsConnectableWithTransform(Matrix4x4 testTransformOfPart, IConnectivity toMatrixItem)
		{
			return this.IsConnectableWithRotation(Matrix4x4Utility.GetQuaternionFromTransformMatrix(testTransformOfPart), toMatrixItem) && (testTransformOfPart.MultiplyPoint3x4(this.ParentConnectivity.TransformMatrix.MultiplyPoint3x4(this.LocalPosition)) - toMatrixItem.Position).magnitude <= (float)GridType.Fine.UnitValueXZ();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000061D1 File Offset: 0x000043D1
		public ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn, Vector3 fromOffset, Vector3 toOffset)
		{
			return this.GetTransformMatrixForConnection(toConn);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000061DC File Offset: 0x000043DC
		public ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity firstTargetConnectivity, Vector3 firstSourceOffset, Vector3 firstTargetOffset, IConnectivity secondSourceConnectivity, IConnectivity secondTargetConnectivity, Vector3 secondSourceOffset, Vector3 secondTargetOffset, float distanceTolerance = 1f)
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
			Vector3 point = secondSourceConnectivity.Position - this.Position;
			Vector3 vector = secondTargetConnectivity.Position - firstTargetConnectivity.Position;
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
			Matrix4x4 newTransform2 = Matrix4x4.TRS(firstTargetConnectivity.Position - quaternion2 * this.ParentConnectivity.TransformMatrix.MultiplyPoint3x4(this.LocalPosition), quaternion2, Vector3.one);
			result.IsSuccess = true;
			result.NewTransform = newTransform2;
			return result;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006384 File Offset: 0x00004584
		public ConnectivityTestResult GetTransformMatrixForConnection(Camera camera, float screenDepthOfToConn, Matrix4x4 parentInitialTransform, Matrix4x4 parentCombinedTransform, IConnectivity toConn)
		{
			ConnectivityTestResult result = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn,
				IsSuccess = true
			};
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(parentInitialTransform);
			Quaternion quaternion = (!(toConn is MatrixItem)) ? quaternionFromTransformMatrix : this.GetRotationForConnection(quaternionFromTransformMatrix, (MatrixItem)toConn);
			Matrix4x4 matrix4x = Matrix4x4.TRS(toConn.Position - quaternion * this.ParentConnectivity.TransformMatrix.MultiplyPoint3x4(this.LocalPosition), quaternion, Vector3.one);
			matrix4x *= parentInitialTransform.inverse;
			result.NewTransform = matrix4x;
			return result;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00006428 File Offset: 0x00004628
		public ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn)
		{
			ConnectivityTestResult result = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn,
				IsSuccess = true
			};
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(this.ParentTransformable.TransformMatrix);
			Quaternion rotationForConnection = this.GetRotationForConnection(quaternionFromTransformMatrix, toConn);
			Matrix4x4 newTransform = Matrix4x4.TRS(toConn.Position - rotationForConnection * this.ParentConnectivity.TransformMatrix.MultiplyPoint3x4(this.LocalPosition), rotationForConnection, Vector3.one);
			result.NewTransform = newTransform;
			return result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000064B4 File Offset: 0x000046B4
		public Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, MatrixItem toMatrixItem)
		{
			Quaternion quaternion = Quaternion.FromToRotation(initialPartQuaternion * this.LocalDirectionVector, toMatrixItem.DirectionVector) * initialPartQuaternion;
			Vector3 vector = quaternion * this.ParentConnectivity.TransformMatrix.MultiplyVector(Vector3.left);
			Vector3 vector2 = -vector;
			Vector3 vector3 = quaternion * this.ParentConnectivity.TransformMatrix.MultiplyVector(Vector3.forward);
			Vector3 vector4 = -vector3;
			Vector3 fromDirection = vector3;
			float num = (vector3 - toMatrixItem.Forward).magnitude;
			float magnitude = (vector - toMatrixItem.Forward).magnitude;
			if (magnitude < num)
			{
				fromDirection = vector;
				num = magnitude;
			}
			magnitude = (vector2 - toMatrixItem.Forward).magnitude;
			if (magnitude < num)
			{
				fromDirection = vector2;
				num = magnitude;
			}
			magnitude = (vector4 - toMatrixItem.Forward).magnitude;
			if (magnitude < num)
			{
				fromDirection = vector4;
			}
			return Quaternion.FromToRotation(fromDirection, toMatrixItem.Forward) * quaternion;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000065C6 File Offset: 0x000047C6
		public Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, IConnectivity toConn)
		{
			return Quaternion.FromToRotation(initialPartQuaternion * this.LocalDirectionVector, toConn.DirectionVector) * initialPartQuaternion;
		}

		// Token: 0x040000E8 RID: 232
		public int Altitude;

		// Token: 0x040000E9 RID: 233
		public int OriginalOccupiedArea;

		// Token: 0x040000EA RID: 234
		public int OccupiedArea;

		// Token: 0x040000EB RID: 235
		public int ColumnIndex;

		// Token: 0x040000EC RID: 236
		public int RowIndex;

		// Token: 0x040000ED RID: 237
		private const float k_DimensionOffset = 10f;

		// Token: 0x040000EE RID: 238
		private Vector3 _cachedPosition = Vector3.zero;
	}
}
