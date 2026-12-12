using DLS.Game;
using UnityEngine;

namespace DLS.Dev.VidTools;

public class VidTools : MonoBehaviour
{
	public bool camOverrideAtStartupOnly;

	public bool camOrthoOverride;

	public float camOrtho;

	public bool camPosOverride;

	public Vector2 camPos;

	public bool printCamView;

	private bool clearingPinNames;

	private SubChipInstance labelTarget;

	private int n;

	private DevPinInstance nameTarget;

	private void Update()
	{
	}
}
