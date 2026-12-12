using System.Collections.Generic;
using UnityEngine;

namespace DLS.Simulation;

public static class SimKeyboardHelper
{
	public static readonly KeyCode[] ValidInputKeys;

	private static readonly HashSet<char> KeyLookup;

	private static bool HasAnyInput;

	public static void RefreshInputState()
	{
	}

	public static bool KeyIsHeld(char key)
	{
		return false;
	}
}
