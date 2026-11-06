using System;
using Studio.Common;
using UnityEngine;

namespace Studio.Connectivity
{
	// Token: 0x02000017 RID: 23
	public interface IConnectivity : IPhysics, ICopier<IConnectivity>
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000024 RID: 36
		ConnectivityType ConnectivityType { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000025 RID: 37
		float Length { get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000026 RID: 38
		Vector3 LocalPosition { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000027 RID: 39
		Vector3 Position { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000028 RID: 40
		// (set) Token: 0x06000029 RID: 41
		Vector3 LocalDirectionVector { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002A RID: 42
		Vector3 DirectionVector { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002B RID: 43
		// (set) Token: 0x0600002C RID: 44
		Vector3 LocalForward { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002D RID: 45
		Vector3 Forward { get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002E RID: 46
		int SubType { get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002F RID: 47
		// (set) Token: 0x06000030 RID: 48
		IConnectivity OriginalConnectivity { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000031 RID: 49
		// (set) Token: 0x06000032 RID: 50
		ITransformable ParentTransformable { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000033 RID: 51
		// (set) Token: 0x06000034 RID: 52
		ITransformable OriginalParentTransformable { get; set; }

		// Token: 0x06000035 RID: 53
		void UpdateConnectivityOrientationInfo();

		// Token: 0x06000036 RID: 54
		void UpdateConnectivityOrientationInfo(Matrix4x4 newTransform);

		// Token: 0x06000037 RID: 55
		bool IsConnectable(IConnectivity other);

		// Token: 0x06000038 RID: 56
		bool IsConnectableWithRotation(IConnectivity toConnector);

		// Token: 0x06000039 RID: 57
		bool IsConnectableWithRotation(IConnectivity toConnector, float angleThresholdInDegree);

		// Token: 0x0600003A RID: 58
		bool IsConnectableWithRotation(Quaternion testPartQuaternion, IConnectivity toConnector);

		// Token: 0x0600003B RID: 59
		bool IsConnectableWithTransform(Matrix4x4 testPartTransform, IConnectivity toConnector);

		// Token: 0x0600003C RID: 60
		bool IsConnectableWithTransform(IConnectivity toConnector);

		// Token: 0x0600003D RID: 61
		ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn, Vector3 fromOffset, Vector3 toOffset);

		// Token: 0x0600003E RID: 62
		ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity firstTargetConnectivity, Vector3 firstSourceOffset, Vector3 firstTargetOffset, IConnectivity secondSourceConnectivity, IConnectivity secondTargetConnectivity, Vector3 secondSourceOffset, Vector3 secondTargetOffset, float distanceTolerance = 1f);

		// Token: 0x0600003F RID: 63
		ConnectivityTestResult GetTransformMatrixForConnection(Camera camera, float screenDepthDiff, Matrix4x4 parentInitialTransform, Matrix4x4 parentCombinedTransform, IConnectivity toConn);

		// Token: 0x06000040 RID: 64
		ConnectivityTestResult GetTransformMatrixForConnection(IConnectivity toConn);
	}
}
