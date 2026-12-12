using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace DLS.Dev.VidTools;

public class InputPlayback : MonoBehaviour
{
	public TextAsset fileToLoad;

	public bool pause;

	public float playbackTimeScale;

	public float scale;

	public Vector2 offsetT;

	public Material mat;

	public float mouseSmoothTimeMax;

	public float mouseSmoothClickTimeFade;

	public float currMouseSmoothTime;

	public Vector2 mouseUnormTweak;

	private readonly List<float> clickTimes;

	private Mesh quadMesh;

	private RecordedInputSource recordedInput;

	public bool IsPlayingBack { get; private set; }

	public Vector2 WorldMousePosToDraw
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	private void Update()
	{
	}

	public void StartPlayback()
	{
	}

	public void StopPlayback()
	{
	}

	public void BeginDrawingMousePos()
	{
	}

	public void StopDrawingMouse()
	{
	}

	private void OnDraw(CommandBuffer cmd)
	{
	}

	private float CalculateMouseSmoothTime()
	{
		return 0f;
	}

	private void CreateClickTimeMap(RecordedInputSource.InputFrame[] recording)
	{
	}
}
