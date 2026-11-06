using System;
using System.Collections.Generic;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000037 RID: 55
	public class Axle : Connectivity<Axle>
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003BEC File Offset: 0x00001DEC
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00003BF4 File Offset: 0x00001DF4
		public override int SubType
		{
			get
			{
				return this._subType;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._subType = value;
				this._axleType = (AxleType)this._subType;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003C12 File Offset: 0x00001E12
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00003C1A File Offset: 0x00001E1A
		public AxleType AxleType
		{
			get
			{
				return this._axleType;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._axleType = value;
				this._subType = (int)this._axleType;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00003C38 File Offset: 0x00001E38
		public override ConnectivityType ConnectivityType
		{
			get
			{
				return ConnectivityType.Axle;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003C3C File Offset: 0x00001E3C
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00003C44 File Offset: 0x00001E44
		public bool IsCrossType
		{
			get
			{
				return this._isCrossType;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._isCrossType = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003C56 File Offset: 0x00001E56
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00003C5E File Offset: 0x00001E5E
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003C70 File Offset: 0x00001E70
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00003C78 File Offset: 0x00001E78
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003C8A File Offset: 0x00001E8A
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00003C92 File Offset: 0x00001E92
		public bool IsGrabbing
		{
			get
			{
				return this._isGrabbing;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._isGrabbing = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00003CA4 File Offset: 0x00001EA4
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00003CAC File Offset: 0x00001EAC
		public bool IsGrabbingRequired
		{
			get
			{
				return this._isGrabbingRequired;
			}
			set
			{
				if (this.ReadOnly)
				{
					return;
				}
				this._isGrabbingRequired = value;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003CC0 File Offset: 0x00001EC0
		public Axle(IConnectivityInput input, IConnectivityPreferences preferences)
		{
			this._input = input;
			this._preferences = preferences;
			this._isStartCapped = false;
			this._isEndCapped = false;
			this._length = 0f;
			this._isGrabbing = false;
			this._isGrabbingRequired = false;
			this._isCrossType = false;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003D1C File Offset: 0x00001F1C
		public override bool CopyInto(Axle destination)
		{
			if (!base.CopyInto(destination))
			{
				return false;
			}
			destination._isStartCapped = this._isStartCapped;
			destination._isEndCapped = this._isEndCapped;
			destination._length = this._length;
			destination._isGrabbing = this._isGrabbing;
			destination._isGrabbingRequired = this._isGrabbingRequired;
			destination._isCrossType = this._isCrossType;
			destination._axleType = this._axleType;
			return true;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003D8C File Offset: 0x00001F8C
		public override bool IsConnectable(IConnectivity other)
		{
			Axle axle = other as Axle;
			return axle != null && (this.AxleType & Axle.s_ConnectableMap[axle.AxleType]) > (AxleType)0;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003DC0 File Offset: 0x00001FC0
		public override bool IsConnectableWithRotation(IConnectivity toConn, float angleThresholdInDegree)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float precision = Mathf.Cos(angleThresholdInDegree * 0.017453292f);
			return !Studio.Common.Math.IsApproximate(Vector3.Dot(this.DirectionVector, toConn.DirectionVector), 0f, precision);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003E04 File Offset: 0x00002004
		public override bool IsConnectableWithRotation(Quaternion testQuaternionOfPart, IConnectivity toConn)
		{
			return this.IsConnectableWithRotation(toConn) && !Studio.Common.Math.IsApproximate(Vector3.Dot(testQuaternionOfPart * this.LocalDirectionVector, toConn.DirectionVector), 0f);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00003E38 File Offset: 0x00002038
		public override bool IsConnectableWithTransform(IConnectivity toConn)
		{
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			float lhs = Vector3.Dot(this.DirectionVector, (this.Position - toConn.Position).normalized);
			if ((this.Position - toConn.Position).magnitude > 0.001f && Studio.Common.Math.IsApproximate(lhs, 0.9f))
			{
				return false;
			}
			lhs = Vector3.Dot(this.DirectionVector, toConn.DirectionVector);
			float num;
			bool flag;
			return !Studio.Common.Math.IsApproximate(lhs, 0.9f) && this.GetProjectedDistance(base.ParentTransformable.TransformMatrix, toConn, out num, out flag, 0.01f);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003EE0 File Offset: 0x000020E0
		public override bool IsConnectableWithTransform(Matrix4x4 testTransformOfPart, IConnectivity toConn)
		{
			float num;
			bool flag;
			return this.GetProjectedDistance(testTransformOfPart, toConn, out num, out flag, 0.01f);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003F00 File Offset: 0x00002100
		private bool GetProjectedDistance(Matrix4x4 testTransformOfPart, IConnectivity toConn, out float outDistance, out bool isSameDirection, float offset = 0.01f)
		{
			outDistance = 0f;
			isSameDirection = false;
			if (!this.IsConnectable(toConn))
			{
				return false;
			}
			Axle axle = (Axle)toConn;
			if ((this._isGrabbingRequired && !axle._isGrabbing) || (axle._isGrabbingRequired && !this._isGrabbing))
			{
				return false;
			}
			float num = Vector3.Dot(testTransformOfPart.MultiplyVector(this.LocalDirectionVector), toConn.DirectionVector);
			if (Studio.Common.Math.IsApproximate(num, 0f))
			{
				return false;
			}
			float num2 = Vector3.Dot(toConn.Position - testTransformOfPart.MultiplyPoint3x4(this.LocalPosition), toConn.DirectionVector);
			num2 = Studio.Common.Math.RoundFloat(num2, 0.01f);
			float num3 = this._length;
			float num4 = axle._length;
			bool flag = this._isEndCapped;
			bool flag2 = axle._isEndCapped;
			if (this._axleType == AxleType.AxleWithGuard)
			{
				flag = true;
				if (axle._axleType != AxleType.TechnicPinSocket)
				{
					num3 -= 2f;
				}
			}
			if (axle._axleType == AxleType.AxleWithGuard)
			{
				flag2 = true;
				if (this._axleType != AxleType.TechnicPinSocket)
				{
					num4 -= 2f;
				}
			}
			if (num > 0f)
			{
				isSameDirection = true;
				if (num2 > num4 + offset || num2 < -num3 - offset)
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
				else if (flag && num2 + num3 < num4)
				{
					if (num2 + num3 < num4 - offset)
					{
						return false;
					}
					outDistance = num4 - num3;
					return true;
				}
				else if (axle._isStartCapped && num2 < 0f)
				{
					if (num2 < -offset)
					{
						return false;
					}
					outDistance = 0f;
					return true;
				}
				else if (flag2 && num2 + num3 > num4)
				{
					if (num2 + num3 > num4 + offset)
					{
						return false;
					}
					outDistance = num4 - num3;
					return true;
				}
				else if ((this.SubType == 2 && toConn.SubType != 3 && toConn.SubType != 19 && toConn.SubType != 23) || (toConn.SubType == 2 && this.SubType != 3 && this.SubType != 19 && this.SubType != 23))
				{
					if (num2 > num4 - 4f)
					{
						outDistance = num4 - 4f;
						return true;
					}
					if (num2 < -num3 + 4f)
					{
						outDistance = -num3 + 4f;
						return true;
					}
				}
				else
				{
					if (num2 > num4)
					{
						outDistance = num4;
						return true;
					}
					if (num2 < -num3)
					{
						outDistance = -num3;
						return true;
					}
				}
			}
			else
			{
				if (num2 > num3 + num4 + offset || num2 < -offset)
				{
					return false;
				}
				if (this._isStartCapped && num2 < num4)
				{
					if (num2 < num4 - offset)
					{
						return false;
					}
					outDistance = num4;
					return true;
				}
				else if (flag && num2 > num3)
				{
					if (num2 - num3 > offset)
					{
						return false;
					}
					outDistance = num3;
					return true;
				}
				else if (axle._isStartCapped && num2 < num3)
				{
					if (num2 < -offset + num3)
					{
						return false;
					}
					outDistance = num3;
					return true;
				}
				else if (flag2 && num2 > num4)
				{
					if (num2 > num4 + offset)
					{
						return false;
					}
					outDistance = num4;
					return true;
				}
				else if ((this.SubType == 2 && toConn.SubType != 3 && toConn.SubType != 19 && toConn.SubType != 23 && toConn.SubType != 9) || (toConn.SubType == 2 && this.SubType != 3 && this.SubType != 19 && this.SubType != 23 && this.SubType != 9))
				{
					if (num2 > num3 + num4 - 4f)
					{
						outDistance = num3 + num4 - 4f;
						return true;
					}
					if (num2 < 4f)
					{
						outDistance = 4f;
						return true;
					}
				}
				else
				{
					if (num2 > num3 + num4)
					{
						outDistance = num3 + num4;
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

		// Token: 0x060000CD RID: 205 RVA: 0x00004268 File Offset: 0x00002468
		public override ConnectivityTestResult GetTransformMatrixForConnection(Camera camera, float screenDepthDiff, Matrix4x4 parentInitialTransform, Matrix4x4 parentCombinedTransform, IConnectivity toConn)
		{
			ConnectivityTestResult connectivityTestResult = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn,
				IsSuccess = true
			};
			Axle axle = toConn as Axle;
			if (axle == null)
			{
				return default(ConnectivityTestResult);
			}
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(parentInitialTransform);
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, axle) * quaternionFromTransformMatrix;
			Vector3 vector = parentCombinedTransform.MultiplyPoint3x4(parentInitialTransform.MultiplyPoint3x4(this.LocalPosition));
			Matrix4x4 matrix4x = parentCombinedTransform * parentInitialTransform;
			Vector3 position = camera.WorldToScreenPoint(vector);
			position.z -= screenDepthDiff;
			Vector3 vector2 = (Vector3)matrix4x.GetColumn(3) + (camera.ScreenToWorldPoint(position) - vector);
			matrix4x.SetColumn(3, new Vector4(vector2.x, vector2.y, vector2.z, 1f));
			matrix4x = parentCombinedTransform.inverse * matrix4x;
			float num;
			bool flag;
			if (!this.GetProjectedDistance(matrix4x, axle, out num, out flag, 4f))
			{
				connectivityTestResult.IsSuccess = false;
				return connectivityTestResult;
			}
			AxleType axleType = this._axleType;
			if ((axleType != AxleType.TechnicPin && axleType != AxleType.TechnicPinWOHole) || axle._axleType != AxleType.TechnicPinSocket)
			{
				axleType = axle._axleType;
				if ((axleType != AxleType.TechnicPin && axleType != AxleType.TechnicPinWOHole) || this._axleType != AxleType.TechnicPinSocket)
				{
					if (this._preferences.UseAxlePinSnapIn)
					{
						float num2;
						float num3;
						float num4;
						if (flag)
						{
							num2 = 0f;
							num3 = axle._length - this._length;
							num4 = (float)GridType.Coarse.RoundToGridUnit(num);
						}
						else
						{
							num2 = axle._length;
							num3 = this._length;
							num4 = (float)GridType.Coarse.RoundToGridUnit(num);
						}
						float num5 = Mathf.Abs(num2 - num);
						float num6 = Mathf.Abs(num3 - num);
						float num7 = Mathf.Abs(num4 - num);
						float num8 = Mathf.Min(new float[]
						{
							num5,
							num6,
							num7
						});
						if (num8 < (float)GridType.Fine.UnitValueXZ())
						{
							if (num8 == num5)
							{
								num = num2;
							}
							else if (num8 == num6)
							{
								num = num3;
							}
							else
							{
								num = num4;
							}
						}
					}
					int num9 = 1;
					if (this._input.IsShiftPressed())
					{
						num9 = GridType.Coarse.UnitValueXZ() / 2;
					}
					else if (this._input.IsCtrlPressed() || this._input.IsCmdPressed())
					{
						num9 = GridType.Coarse.UnitValueXZ() / 4;
					}
					if (num9 != 1)
					{
						num = Mathf.Round(num / (float)num9) * (float)num9;
						goto IL_2EE;
					}
					goto IL_2EE;
				}
			}
			if (this._preferences.UseAxlePinSnapIn && !this._input.IsCmdPressed() && !this._input.IsCtrlPressed())
			{
				if (axle._length < (float)GridType.Coarse.UnitValueXZ() || this._length < (float)GridType.Coarse.UnitValueXZ())
				{
					float num10 = Mathf.Min(axle._length, this._length);
					num = Mathf.Round(num / num10) * num10;
				}
				else
				{
					num = Mathf.Round(num / (float)GridType.Coarse.UnitValueXZ()) * (float)GridType.Coarse.UnitValueXZ();
				}
			}
			IL_2EE:
			Vector3 b = axle.DirectionVector * num;
			Vector3 pos = axle.Position - b - quaternion * this.LocalPosition;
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

		// Token: 0x060000CE RID: 206 RVA: 0x000045DC File Offset: 0x000027DC
		public override ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn, Vector3 fromOffset, Vector3 toOffset)
		{
			ConnectivityTestResult result = new ConnectivityTestResult
			{
				ConnectedFrom = this,
				ConnectedTo = toConn
			};
			if (!this.IsConnectable(toConn))
			{
				return result;
			}
			Quaternion quaternionFromTransformMatrix = Matrix4x4Utility.GetQuaternionFromTransformMatrix(base.ParentTransformable.TransformMatrix);
			Quaternion quaternion = this.GetRotationForConnection(quaternionFromTransformMatrix, toConn as Axle) * quaternionFromTransformMatrix;
			Matrix4x4 newTransform = Matrix4x4.TRS(toConn.Position + toOffset - quaternion * (this.LocalPosition + Quaternion.Inverse(quaternionFromTransformMatrix) * fromOffset), quaternion, Vector3.one);
			result.IsSuccess = true;
			result.NewTransform = newTransform;
			return result;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004680 File Offset: 0x00002880
		public override Quaternion GetRotationForConnection(Quaternion initialPartQuaternion, IConnectivity toConn)
		{
			Axle axle = toConn as Axle;
			if (axle == null)
			{
				return Quaternion.identity;
			}
			Vector3 vector = initialPartQuaternion * this.LocalDirectionVector;
			Quaternion quaternion = Quaternion.FromToRotation(vector, axle.DirectionVector);
			Quaternion quaternion2 = Quaternion.FromToRotation(-vector, axle.DirectionVector);
			Quaternion quaternion3 = ((quaternion * vector - vector).magnitude < (quaternion2 * vector - vector).magnitude) ? quaternion : quaternion2;
			if (this.IsCrossType && axle.IsCrossType)
			{
				Vector3 lhs = quaternion3 * initialPartQuaternion * this.LocalForward;
				float f = Mathf.Clamp(Vector3.Dot(lhs, axle.Forward), -1f, 1f);
				Vector3 axis = Vector3.Cross(lhs, axle.Forward);
				float num = Mathf.Acos(f) * 57.29578f % 90f;
				if (num > 45f)
				{
					num = -(90f - num);
				}
				quaternion3 = Quaternion.AngleAxis(num, axis) * quaternion3;
			}
			return quaternion3;
		}

		// Token: 0x040000B6 RID: 182
		private readonly IConnectivityInput _input;

		// Token: 0x040000B7 RID: 183
		private readonly IConnectivityPreferences _preferences;

		// Token: 0x040000B8 RID: 184
		private bool _isStartCapped;

		// Token: 0x040000B9 RID: 185
		private bool _isEndCapped;

		// Token: 0x040000BA RID: 186
		private bool _isGrabbing;

		// Token: 0x040000BB RID: 187
		private bool _isGrabbingRequired;

		// Token: 0x040000BC RID: 188
		private bool _isCrossType;

		// Token: 0x040000BD RID: 189
		private AxleType _axleType;

		// Token: 0x040000BE RID: 190
		private readonly float[] _distTemp = new float[4];

		// Token: 0x040000BF RID: 191
		private static readonly Dictionary<AxleType, AxleType> s_ConnectableMap = new Dictionary<AxleType, AxleType>
		{
			{
				AxleType.TechnicPinSocket,
				AxleType.TechnicPin | AxleType.TechnicPinWOHole | AxleType.Axle | AxleType.AxleWithGuard
			},
			{
				AxleType.TechnicPin,
				AxleType.TechnicPinSocket | AxleType.RoundHole | AxleType.Bar | AxleType.BarWithPinSocket
			},
			{
				AxleType.TechnicPinWOHole,
				AxleType.TechnicPinSocket | AxleType.RoundHole
			},
			{
				AxleType.AxleSocket,
				AxleType.Axle | AxleType.AxleWithGuard | AxleType.Bar | AxleType.BarWithPinSocket
			},
			{
				AxleType.Axle,
				AxleType.TechnicPinSocket | AxleType.AxleSocket | AxleType.RoundHole
			},
			{
				AxleType.AxleWithGuard,
				AxleType.TechnicPinSocket | AxleType.AxleSocket | AxleType.RoundHole
			},
			{
				AxleType.RoundHole,
				AxleType.TechnicPin | AxleType.TechnicPinWOHole | AxleType.Axle | AxleType.AxleWithGuard | AxleType.BarForRoundHole
			},
			{
				AxleType.BarForRoundHole,
				AxleType.RoundHole
			},
			{
				AxleType.Clip,
				AxleType.Bar | AxleType.BarWithPinSocket
			},
			{
				AxleType.Bar,
				AxleType.TechnicPin | AxleType.AxleSocket | AxleType.Clip
			},
			{
				AxleType.PinSocket,
				AxleType.Pin
			},
			{
				AxleType.BarWithPinSocket,
				AxleType.TechnicPin | AxleType.AxleSocket | AxleType.Clip | AxleType.Pin
			},
			{
				AxleType.Pin,
				AxleType.PinSocket | AxleType.BarWithPinSocket
			}
		};
	}
}
