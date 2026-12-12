using System.Collections.Generic;
using UnityEngine;

namespace DLS.Dev.VidTools;

public class InputRecorder : MonoBehaviour
{
	public string saveFileName;

	private KeyCode[] allKeys;

	private readonly List<RecordedInputSource.InputFrame> frames;

	private readonly List<KeyCode> heldKeys;

	private int markerFrameIndex;

	private float recordTime;

	public bool IsRecording { get; private set; }

	private void LateUpdate()
	{
	}

	public void StartRecording()
	{
	}

	public void StopRecording()
	{
	}

	public void SetMarker()
	{
	}

	public Vector2 RestoreFromMarker()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void Pause()
	{
	}

	public void Resume()
	{
	}

	private void UpdateRecording()
	{
	}
}
