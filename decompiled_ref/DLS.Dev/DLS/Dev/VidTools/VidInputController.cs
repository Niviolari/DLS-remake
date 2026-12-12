using Seb.Helpers.InputHandling;
using UnityEngine;

namespace DLS.Dev.VidTools;

public class VidInputController : MonoBehaviour
{
	public enum Mode
	{
		None,
		Record,
		Playback
	}

	public Mode mode;

	public InputRecorder recorder;

	public InputPlayback playback;

	private readonly UnityInputSource unityInputSource;

	private bool waitingForMarkerResumeInput;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void HandleRecording()
	{
	}

	private void HandlePlayback()
	{
	}
}
