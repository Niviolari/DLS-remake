using System;
using Seb.Vis;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Game;

public class UnityMain : MonoBehaviour
{
	[Serializable]
	public struct NoteTest
	{
		public int noteIndex;

		public bool isSharp;

		public float delay;

		public float duration;
	}

	[Header("Dev Settings (editor only)")]
	public bool openSaveDirectory;

	public bool openInMainMenu;

	public string testProjectName;

	public bool openA;

	public string chipToOpenA;

	public string chipToOpenB;

	[Header("Temp test vars")]
	public Vector2 testVecA;

	public Vector2 testVecB;

	public Vector2 testVecC;

	public Vector2 testVecD;

	public Color testColA;

	public Color testColB;

	public Color testColC;

	public Color testColD;

	public ButtonTheme testButtonTheme;

	public bool testbool;

	public Anchor testAnchor;

	public string testString;

	public string testString2;

	public uint testUint;

	public uint testUint2;

	public bool removeZeros;

	public ushort testUshort;

	[Header("Audio test")]
	[Range(0f, 255f)]
	public int noteIndex;

	public int numNoteDivisions;

	public double noteFreq;

	public double refNoteFreq;

	public bool useRef;

	public int refIndex;

	public float perceptualGain;

	public AudioState.WaveType waveType;

	public bool restart;

	public float speed;

	public float staccatoDelay;

	public int waveIts;

	public bool songTestMode;

	public NoteTest[] notes;

	public static UnityMain instance;

	private AudioUnity audioUnity;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void SongTest()
	{
	}

	private void EditorDebugUpdate()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnValidate()
	{
	}

	private static void ResetStatics()
	{
	}
}
