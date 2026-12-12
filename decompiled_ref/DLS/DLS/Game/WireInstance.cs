using System.Collections.Generic;
using DLS.Description;
using UnityEngine;

namespace DLS.Game;

public class WireInstance : IInteractable
{
	public struct ConnectionInfo
	{
		public PinInstance pin;

		public WireInstance connectedWire;

		public int wireConnectionSegmentIndex;

		public Vector2 connectionPoint;

		public bool IsConnectedAtWire => false;
	}

	public class BitWire
	{
		public Vector2[] Points;
	}

	public readonly PinBitCount bitCount;

	public readonly BitWire[] BitWires;

	public readonly PinInstance FirstPin;

	public readonly int spawnOrder;

	private readonly List<Vector2> WirePoints;

	public int ConnectedWireRecursionDepth;

	public int descriptionCreator_wireIndex;

	public int drawOrder;

	public Vector2 MoveOffset;

	public Vector2 originalWireConnectionPoint;

	public ConnectionInfo SourceConnectionInfo;

	public ConnectionInfo TargetConnectionInfo;

	public PinInstance SourcePin => null;

	public PinInstance TargetPin => null;

	public PinInstance TargetPin_BusCorrected => null;

	public int WirePointCount => 0;

	public bool IsFullyConnected => false;

	public bool IsBusWire => false;

	public ConnectionInfo FirstConnectionInfo => default;

	public WireInstance ConnectedWire => null;

	public WireInstance(ConnectionInfo sourceConnection, ConnectionInfo targetConnection, Vector2[] points, int spawnOrder)
	{
	}

	public WireInstance(ConnectionInfo firstConnectionInfo, int spawnOrder)
	{
	}

	private static PinInstance GetBusCorrectedTargetPin(WireInstance wire)
	{
		return null;
	}

	private void InitCommon()
	{
	}

	private int CalculateConnectedWireRecursionDepth(WireInstance wire, int depth = 0)
	{
		return 0;
	}

	private void InitBitWires()
	{
	}

	public void FinishPlacingWire(ConnectionInfo connection)
	{
	}

	private Vector2 GetAttachmentPoint(ConnectionInfo connection)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Vector2 GetWirePoint(int i)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void ApplyMoveOffset()
	{
	}

	public void SetWirePoint(Vector2 p, int i)
	{
	}

	public void SetWirePointWithSnapping(Vector2 p, int i, Vector2 straightLineRefPoint)
	{
	}

	public void SetLastWirePoint(Vector2 p)
	{
	}

	public void AddWirePoint(Vector2 p)
	{
	}

	public void DeleteWirePoint(int i)
	{
	}

	public void InsertPoint(Vector2 p, int segmentIndex)
	{
	}

	public bool RemoveLastPoint()
	{
		return false;
	}

	public ref ConnectionInfo GetWireConnectionInfo()
	{
		throw null;
	}

	public void NotifyParentWirePointsInserted(int insertIndex, float insertPointT, int num)
	{
	}

	private static float PointOnSegmentT(Vector2 a, Vector2 b, Vector2 p)
	{
		return 0f;
	}

	public void NotifyParentWirePointWillBeDeleted(int deletedPointIndex)
	{
	}

	public void RemoveConnectionDependency()
	{
	}

	public Color GetColour(int bitIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Vector2 ClosestPointOnLineSegment(Vector2 p, Vector2 a1, Vector2 a2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
