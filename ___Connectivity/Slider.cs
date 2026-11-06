using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000056 RID: 86
	public class Slider : Connectivity<Slider>
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x000078C5 File Offset: 0x00005AC5
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x000078CD File Offset: 0x00005ACD
		public bool IsStartCapped
		{
			get
			{
				return this._isStartCapped;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._isStartCapped = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x000078DF File Offset: 0x00005ADF
		// (set) Token: 0x060001CA RID: 458 RVA: 0x000078E7 File Offset: 0x00005AE7
		public bool IsEndCapped
		{
			get
			{
				return this._isEndCapped;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._isEndCapped = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001CB RID: 459 RVA: 0x000078F9 File Offset: 0x00005AF9
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00007901 File Offset: 0x00005B01
		public bool IsCylindrical
		{
			get
			{
				return this._isCylindrical;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._isCylindrical = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00007913 File Offset: 0x00005B13
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Slider;
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000791A File Offset: 0x00005B1A
		public Slider()
		{
			this._isStartCapped = false;
			this._isEndCapped = false;
			this._length = 0f;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000793B File Offset: 0x00005B3B
		public override bool CopyInto(Slider destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			destination._isStartCapped = this._isStartCapped;
			destination._isEndCapped = this._isEndCapped;
			destination._length = this._length;
			return true;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007970 File Offset: 0x00005B70
		public override bool IsConnectableWithRotation(IConnectivity toConn, float angleThresholdInDegree)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float precision = Mathf.Cos(angleThresholdInDegree * 0.017453292f);
			return !Studio.Common.Math.IsApproximate(Vector3.Dot(this.DirectionVector, toConn.DirectionVector), 0f, precision);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000079B4 File Offset: 0x00005BB4
		public override bool IsConnectableWithRotation(Quaternion testQuaternionOfPart, IConnectivity toConn)
		{
			return this.IsConnectable(toConn) && !Studio.Common.Math.IsApproximate(Vector3.Dot(testQuaternionOfPart * this.LocalDirectionVector, toConn.DirectionVector), 0f);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000079E8 File Offset: 0x00005BE8
		private bool GetProjectedDistance(Matrix4x4 testTransformOfPart, IConnectivity toConn, out float outDistance, float offset = -0.001f)
		{
			outDistance = 0f;
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			Slider slider = (Slider)toConn;
			float num = Vector3.Dot(testTransformOfPart.MultiplyVector(this.LocalDirectionVector), toConn.DirectionVector);
			if (Studio.Common.Math.IsApproximate(num, 0f))
			{
				return false;
			}
			float num2 = Vector3.Dot(toConn.Position - testTransformOfPart.MultiplyPoint3x4(this.LocalPosition), toConn.DirectionVector);
			num2 = Studio.Common.Math.RoundFloat(num2, 0.01f);
			if (num > 0f)
			{
				if (num2 > slider._length + offset || num2 < -this.Length - offset)
				{
					return false;
				}
				if (this._isStartCapped && num2 > 0f)
				{
					if (num2 > offset)
					{
						return false;
					}
					outDistance = 0f;
					return true;
				}
				else if (this._isEndCapped && num2 + this._length < slider._length)
				{
					if (num2 + this._length < slider._length - offset)
					{
						return false;
					}
					outDistance = slider._length - this._length;
					return true;
				}
				else if (slider._isStartCapped && num2 < 0f)
				{
					if (num2 < -offset)
					{
						return false;
					}
					outDistance = 0f;
					return true;
				}
				else if (slider._isEndCapped && num2 + this._length > slider.Length)
				{
					if (num2 + this._length > slider.Length + offset)
					{
						return false;
					}
					outDistance = slider._length - this._length;
					return true;
				}
				else
				{
					if (num2 > slider._length)
					{
						outDistance = slider._length;
						return true;
					}
					if (num2 < -this.Length)
					{
						outDistance = -this.Length;
						return true;
					}
				}
			}
			else
			{
				if (num2 > this._length + slider._length + offset || num2 < -offset)
				{
					return false;
				}
				if (this._isStartCapped && num2 < slider.Length)
				{
					if (num2 < slider.Length - offset)
					{
						return false;
					}
					outDistance = slider._length;
					return true;
				}
				else if (this._isEndCapped && num2 > this._length)
				{
					if (num2 - this._length > offset)
					{
						return false;
					}
					outDistance = this._length;
					return true;
				}
				else if (slider._isStartCapped && num2 < this._length)
				{
					if (num2 < -offset + this._length)
					{
						return false;
					}
					outDistance = this._length;
					return true;
				}
				else if (slider._isEndCapped && num2 > slider.Length)
				{
					if (num2 > slider.Length + offset)
					{
						return false;
					}
					outDistance = slider.Length;
					return true;
				}
				else
				{
					if (num2 > this._length + slider._length)
					{
						outDistance = this._length + slider._length;
						return true;
					}
					if (num2 < 0f)
					{
						outDistance = 0f;
						return true;
					}
				}
			}
			outDistance = num2;
			return true;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007C6C File Offset: 0x00005E6C
		public override bool IsConnectableWithTransform(IConnectivity toConn)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float lhs = Vector3.Dot(this.DirectionVector, (this.Position - toConn.Position).normalized);
			if ((this.Position - toConn.Position).magnitude > 0.001f && Studio.Common.Math.IsApproximate(lhs, 0f, 0.9999f))
			{
				return false;
			}
			lhs = Vector3.Dot(this.DirectionVector, toConn.DirectionVector);
			float num;
			return !Studio.Common.Math.IsApproximate(lhs, 0f, 0.9999f) && this.GetProjectedDistance(base.ParentTransformable.TransformMatrix, toConn, out num, -0.001f);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00007D1C File Offset: 0x00005F1C
		public override bool IsConnectableWithTransform(Matrix4x4 testTransformOfPart, IConnectivity toConn)
		{
			float num;
			return this.GetProjectedDistance(testTransformOfPart, toConn, out num, -0.001f);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00007D38 File Offset: 0x00005F38
		public override ConnectivityTestResult GetTransformMatrixForConnection(Camera camera, float screenDepthDiff, Matrix4x4 parentInitialTransform, Matrix4x4 parentCombinedTransform, IConnectivity toConn)
		{
			Slider slider = toConn as Slider;
			if (slider == null)
			{
				return default(ConnectivityTestResult);
			}
			ConnectivityTestResult connectivityTestResult = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn,
				IsSuccess = true
			};
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(parentInitialTransform);
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, slider) * quaternionFromTransformMatrix;
			Vector3 vector = parentCombinedTransform.MultiplyPoint3x4(parentInitialTransform.MultiplyPoint3x4(this.LocalPosition));
			Matrix4x4 matrix4x = parentCombinedTransform * parentInitialTransform;
			Vector3 position = camera.WorldToScreenPoint(vector);
			position.z -= screenDepthDiff;
			Vector3 vector2 = (Vector3)matrix4x.GetColumn(3) + (camera.ScreenToWorldPoint(position) - vector);
			matrix4x.SetColumn(3, new Vector4(vector2.x, vector2.y, vector2.z, 1f));
			matrix4x = parentCombinedTransform.inverse * matrix4x;
			float d;
			if (!this.GetProjectedDistance(matrix4x, slider, out d, 4f))
			{
				connectivityTestResult.IsSuccess = false;
				return connectivityTestResult;
			}
			Vector3 b = slider.DirectionVector * d;
			Vector3 pos = slider.Position - b - quaternion * this.LocalPosition;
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

		// Token: 0x060001D6 RID: 470 RVA: 0x00007EC0 File Offset: 0x000060C0
		public override ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn, Vector3 fromOffset, Vector3 toOffset)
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
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, toConn as Slider) * quaternionFromTransformMatrix;
			Matrix4x4 newTransform = Matrix4x4.TRS(toConn.Position + toOffset - quaternion * (this.LocalPosition + Quaternion.Inverse(quaternionFromTransformMatrix) * fromOffset), quaternion, Vector3.one);
			result.IsSuccess = true;
			result.NewTransform = newTransform;
			return result;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00007F64 File Offset: 0x00006164
		public override Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, IConnectivity toConn)
		{
			Slider slider = toConn as Slider;
			if (slider == null)
			{
				return Quaternion.identity;
			}
			Vector3 vector = initialPartQuaternion * this.LocalDirectionVector;
			Quaternion quaternion = Quaternion.FromToRotation(vector, slider.DirectionVector);
			Quaternion quaternion2 = Quaternion.FromToRotation(-vector, slider.DirectionVector);
			if ((quaternion * vector - vector).magnitude < (quaternion2 * vector - vector).magnitude)
			{
				return quaternion;
			}
			return quaternion2;
		}

		// Token: 0x04000117 RID: 279
		private bool _isStartCapped;

		// Token: 0x04000118 RID: 280
		private bool _isEndCapped;

		// Token: 0x04000119 RID: 281
		private bool _isCylindrical;
	}
}
