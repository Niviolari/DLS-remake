using UnityEngine;

namespace DLS.Description;

public struct WireDescription
{
	public PinAddress SourcePinAddress;

	public PinAddress TargetPinAddress;

	public WireConnectionType ConnectionType;

	public int ConnectedWireIndex;

	public int ConnectedWireSegmentIndex;

	public Vector2[] Points;
}
