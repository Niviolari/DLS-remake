using System.Collections.Generic;
using UnityEngine;

namespace DLS.Game;

public static class CameraController
{
	public class ViewState
	{
		public float OrthoSize;

		public Vector2 Pos;
	}

	private static readonly float zoomSpeed;

	private static readonly bool zoomToMouse;

	public static readonly Vector2 zoomRange;

	private static Camera camera;

	private static Transform camT;

	private static bool isMovingCamera;

	private static bool isDragZoomingCamera;

	private static Vector2 dragZoomMousePrev;

	private static Vector2 mouseDragScreenPosOld;

	private static ViewState customizeView;

	private static ViewState mainMenuView;

	public static ViewState activeView;

	private static Dictionary<string, ViewState> chipViewStateLookup;

	private static bool CanMove => false;

	private static bool CanZoom => false;

	private static bool CanStartNewInput => false;

	public static void Reset()
	{
	}

	public static void Update()
	{
	}

	private static void HandlePanInput(Vector2 mouseScreenPos, Vector2 mouseWorldPos)
	{
	}

	private static void HandleZoomInput(Vector2 mouseScreenPos)
	{
	}

	private static bool CanMiddleMouseZoom()
	{
		return false;
	}

	private static void MovePosition(Vector2 delta)
	{
	}

	private static void SetZoom(float zoom)
	{
	}

	private static void UpdateCameraState()
	{
	}

	private static ViewState GetActiveViewState()
	{
		return null;
	}

	public static ViewState GetViewForChip(DevChipInstance viewedChip)
	{
		return null;
	}

	public static void NotifyChipNameChanged(string nameNew)
	{
	}
}
