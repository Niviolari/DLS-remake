using System;
using UnityEngine;

namespace DLS.Description;

public class ChipDescription
{
	public const StringComparison NameComparison = StringComparison.OrdinalIgnoreCase;

	public static readonly StringComparer NameComparer;

	public string DLSVersion;

	public string Name;

	public NameDisplayLocation NameLocation;

	public ChipType ChipType;

	public Vector2 Size;

	public Color Colour;

	public PinDescription[] InputPins;

	public PinDescription[] OutputPins;

	public SubChipDescription[] SubChips;

	public WireDescription[] Wires;

	public DisplayDescription[] Displays;

	public bool HasDisplay()
	{
		return false;
	}

	public bool NameMatch(string otherName)
	{
		return false;
	}

	public static bool NameMatch(string a, string b)
	{
		return false;
	}
}
