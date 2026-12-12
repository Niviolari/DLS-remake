using Seb.Types;
using Seb.Vis.Internal;
using UnityEngine;

namespace DLS.Dev;

public class DisplayTest : MonoBehaviour
{
	public bool useInputString;

	public string inputString;

	public bool randomizeSeed;

	public int seed;

	public int pixelCount;

	public float size;

	public float pixelSizeT;

	public bool circle;

	public float updateDelay;

	public bool keepRules;

	public int[] rules;

	public int bestRuleIndex;

	public string[] bestRules;

	private int[,] map;

	private float nextUpdateTime;

	private ShapeData[] quads;

	private int yCurr;

	private void Reset()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void DrawDisp()
	{
	}

	private void UpdateCell(int cx)
	{
	}

	private static Bounds2D GetGridPixelBounds(int x, int y, int numX, int numY, Vector2 size)
	{
		return default;
	}
}
