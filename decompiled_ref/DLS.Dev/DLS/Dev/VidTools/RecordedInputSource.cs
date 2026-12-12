using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Seb.Helpers.InputHandling;
using UnityEngine;

namespace DLS.Dev.VidTools;

public class RecordedInputSource : IInputSource
{
	public struct InputFrame
	{
		public float Time;

		public Vector2 MousePosUNorm;

		public KeyCode[] HeldKeys;

		public string InputString;

		public Vector2 MouseScrollDelta;

		public Vector2 GetMouseScreenSpace()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	private readonly Queue<InputFrame> frameQueue;

	private readonly HashSet<KeyCode> heldKeysPrevFrame;

	private readonly HashSet<KeyCode> heldKeysThisFrame;

	private readonly StringBuilder stringBuilder;

	private Vector2 MousePositionTarget;

	public float mouseSmoothTime;

	private Vector2 mouseSmoothVel;

	private float prevInputFrameTime;

	public bool PlaybackComplete { get; private set; }

	public float playbackTime { get; private set; }

	public Vector2 MousePosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool AnyKeyOrMouseDownThisFrame { get; private set; }

	public bool AnyKeyOrMouseHeldThisFrame => false;

	public string InputString { get; private set; }

	public Vector2 MouseScrollDelta
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public RecordedInputSource(InputFrame[] frames)
	{
	}

	public bool IsKeyDownThisFrame(KeyCode key)
	{
		return false;
	}

	public bool IsKeyUpThisFrame(KeyCode key)
	{
		return false;
	}

	public bool IsKeyHeld(KeyCode key)
	{
		return false;
	}

	public void UpdatePlayback(float deltaTime)
	{
	}
}
