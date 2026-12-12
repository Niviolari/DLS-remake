using System;
using System.Collections.Generic;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class SearchPopup
{
	private static readonly UIHandle ID_SearchInput;

	private static readonly UIHandle ID_Scrollbar;

	private static readonly Func<string, bool> searchStringValidator;

	private static string[] allChipNames;

	private static string[] filteredChipNames;

	private static readonly UI.ScrollViewDrawElementFunc drawChipSearchEntry;

	private static int menuOpenedFrame;

	private static bool isDraggingScrollbar;

	private static readonly List<string> recentChipNames;

	public static void DrawMenu()
	{
	}

	private static void DrawChipSearchEntry(Vector2 topLeft, float width, int index, bool isLayoutPass)
	{
	}

	private static void CreateFilteredChipsList(string searchString)
	{
	}

	private static bool ValidateSearchInput(string text)
	{
		return false;
	}

	public static void OnMenuOpened()
	{
	}

	private static void UseChip(string chipName)
	{
	}

	private static void OpenChip(string chipName)
	{
	}

	public static void AddRecentChip(string chipName)
	{
	}

	public static void ClearRecentChips()
	{
	}

	public static void Reset()
	{
	}
}
