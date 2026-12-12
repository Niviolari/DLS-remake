using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Seb.Types;
using UnityEngine;

namespace Seb.Vis.UI;

[Token(Token = "0x200000C")]
public static class UI
{
	[Token(Token = "0x200000D")]
	public delegate void ScrollViewDrawContentFunc(Vector2 topLeft, float width, bool isLayoutOnly);

	[Token(Token = "0x200000E")]
	public delegate void ScrollViewDrawElementFunc(Vector2 topLeft, float width, int index, bool isLayoutOnly);

	[Token(Token = "0x200000F")]
	public class UIScope : IDisposable
	{
		[Token(Token = "0x400004C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public float aspect;

		[Token(Token = "0x400004D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public Vector2 canvasBottomLeft;

		[Token(Token = "0x400004E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		public Vector2 canvasSize;

		[Token(Token = "0x400004F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		public bool drawLetterboxes;

		[Token(Token = "0x4000050")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public float invScale;

		[Token(Token = "0x4000051")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		public float scale;

		[Token(Token = "0x4000052")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Vector2 screenSize;

		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x173910", Offset = "0x172310", VA = "0x180173910", Slot = "4")]
		public void Dispose()
		{
		}

		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
		public UIScope()
		{
		}
	}

	[Token(Token = "0x2000010")]
	public class BoundsScope : IDisposable
	{
		[Token(Token = "0x4000053")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool DrawUI;

		[Token(Token = "0x4000054")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x11")]
		public bool IsEmpty;

		[Token(Token = "0x4000055")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public Vector2 Max;

		[Token(Token = "0x4000056")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		public Vector2 Min;

		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x164B10", Offset = "0x163510", VA = "0x180164B10", Slot = "4")]
		public void Dispose()
		{
		}

		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x164C20", Offset = "0x163620", VA = "0x180164C20")]
		public Bounds2D GetBounds()
		{
			return default;
		}

		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x164D70", Offset = "0x163770", VA = "0x180164D70")]
		public void Init(bool draw)
		{
		}

		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x164D10", Offset = "0x163710", VA = "0x180164D10")]
		public void Grow(Vector2 min, Vector2 max)
		{
		}

		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
		public BoundsScope()
		{
		}
	}

	[Token(Token = "0x2000011")]
	public class DisabledScope : IDisposable
	{
		[Token(Token = "0x4000057")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool IsDisabled;

		[Token(Token = "0x4000058")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private Scope<DisabledScope> scope;

		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x164EE0", Offset = "0x1638E0", VA = "0x180164EE0", Slot = "4")]
		public void Dispose()
		{
		}

		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x164F30", Offset = "0x163930", VA = "0x180164F30")]
		public void Init(bool disabled, Scope<DisabledScope> scope)
		{
		}

		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
		public DisabledScope()
		{
		}
	}

	[Token(Token = "0x400003D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static readonly Scope<BoundsScope> boundsScopes;

	[Token(Token = "0x400003E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static readonly Scope<UIScope> uiScopes;

	[Token(Token = "0x400003F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static readonly Scope<DisabledScope> disabledScopes;

	[Token(Token = "0x4000040")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static readonly Dictionary<UIHandle, InputFieldState> inputFieldStates;

	[Token(Token = "0x4000041")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private static readonly Dictionary<UIHandle, ButtonState> buttonStates;

	[Token(Token = "0x4000042")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private static readonly Dictionary<UIHandle, ColourPickerState> colPickerStates;

	[Token(Token = "0x4000043")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private static readonly Dictionary<UIHandle, ScrollBarState> scrollbarStates;

	[Token(Token = "0x4000044")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private static readonly Dictionary<UIHandle, WheelSelectorState> wheelSelectorStates;

	[Token(Token = "0x4000045")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private static readonly Dictionary<UIHandle, bool> checkBoxStates;

	[Token(Token = "0x4000046")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private static readonly ScrollViewDrawContentFunc drawScrollContent;

	[Token(Token = "0x4000047")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private static ScrollViewDrawElementFunc scollContext_activeScrollDrawElementFunc;

	[Token(Token = "0x4000048")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private static int scollContext_activeScrollDrawCount;

	[Token(Token = "0x4000049")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
	private static float scollContext_activeScrollDrawSpacing;

	[Token(Token = "0x400004A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private static int mouseOverUIFrameIndex;

	[Token(Token = "0x17000013")]
	private static UIScope currUIScope
	{
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x17F380", Offset = "0x17DD80", VA = "0x18017F380")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000014")]
	private static Vector2 canvasBottomLeft
	{
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x17F2C0", Offset = "0x17DCC0", VA = "0x18017F2C0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000015")]
	public static float Height
	{
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x17F020", Offset = "0x17DA20", VA = "0x18017F020")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000016")]
	public static float HalfHeight
	{
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x17EF80", Offset = "0x17D980", VA = "0x18017EF80")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000017")]
	public static Vector2 Centre
	{
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x17EED0", Offset = "0x17D8D0", VA = "0x18017EED0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000018")]
	public static Vector2 CentreBottom
	{
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x17EEB0", Offset = "0x17D8B0", VA = "0x18017EEB0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000019")]
	public static Vector2 TopLeft
	{
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x17F220", Offset = "0x17DC20", VA = "0x18017F220")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700001A")]
	public static Vector2 BottomLeft
	{
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x17EEA0", Offset = "0x17D8A0", VA = "0x18017EEA0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700001B")]
	private static Vector2 canvasSize
	{
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x17F320", Offset = "0x17DD20", VA = "0x18017F320")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700001C")]
	private static Vector2 screenSize
	{
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x17F540", Offset = "0x17DF40", VA = "0x18017F540")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700001D")]
	private static float scale
	{
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x17F4E0", Offset = "0x17DEE0", VA = "0x18017F4E0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700001E")]
	public static Bounds2D PrevBounds
	{
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x17F1C0", Offset = "0x17DBC0", VA = "0x18017F1C0")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x17F5A0", Offset = "0x17DFA0", VA = "0x18017F5A0")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700001F")]
	private static bool forceInteractionDisabled
	{
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x17F400", Offset = "0x17DE00", VA = "0x18017F400")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000020")]
	private static bool IsRendering
	{
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x17F0E0", Offset = "0x17DAE0", VA = "0x18017F0E0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000021")]
	public static bool IsMouseOverUIThisFrame
	{
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x17F080", Offset = "0x17DA80", VA = "0x18017F080")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x174FD0", Offset = "0x1739D0", VA = "0x180174FD0")]
	public static UIScope CreateFixedAspectUIScope(int aspectX = 16, int aspectY = 9, bool drawLetterbox = true)
	{
		return null;
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x175600", Offset = "0x174000", VA = "0x180175600")]
	public static UIScope CreateUIScope(Vector2 bottomLeft, Vector2 size, bool drawLetterboxes)
	{
		return null;
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x1745A0", Offset = "0x172FA0", VA = "0x1801745A0")]
	public static DisabledScope BeginDisabledScope(bool disabled)
	{
		return null;
	}

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x17CD30", Offset = "0x17B730", VA = "0x18017CD30")]
	public static void StartNewLayer()
	{
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x174460", Offset = "0x172E60", VA = "0x180174460")]
	public static BoundsScope BeginBoundsScope(bool draw)
	{
		return null;
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1751F0", Offset = "0x173BF0", VA = "0x1801751F0")]
	public static Draw.MaskScope CreateMaskScopeMinMax(Vector2 maskMin, Vector2 maskMax)
	{
		return null;
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x175510", Offset = "0x173F10", VA = "0x180175510")]
	public static Draw.MaskScope CreateMaskScope(Vector2 centre, Vector2 size)
	{
		return null;
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1754A0", Offset = "0x173EA0", VA = "0x1801754A0")]
	public static Draw.MaskScope CreateMaskScope(Bounds2D bounds)
	{
		return null;
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1793E0", Offset = "0x177DE0", VA = "0x1801793E0")]
	public static Bounds2D GetCurrentBoundsScope()
	{
		return default;
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1787A0", Offset = "0x1771A0", VA = "0x1801787A0")]
	public static void DrawSlider(Vector2 pos, Vector2 size, Anchor anchor, ref SliderState state)
	{
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x177DB0", Offset = "0x1767B0", VA = "0x180177DB0")]
	public static ScrollBarState DrawScrollView(UIHandle scrollID, Vector2 pos, Vector2 size, float spacing, Anchor anchor, ScrollViewTheme theme, ScrollViewDrawElementFunc drawElementFunc, int count)
	{
		return null;
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1772C0", Offset = "0x175CC0", VA = "0x1801772C0")]
	private static void DrawScrollContent(Vector2 topLeft, float width, bool isLayoutOnly)
	{
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x177410", Offset = "0x175E10", VA = "0x180177410")]
	public static ScrollBarState DrawScrollView(UIHandle scrollID, Vector2 pos, Vector2 size, Anchor anchor, ScrollViewTheme theme, ScrollViewDrawContentFunc drawContentFunc)
	{
		return null;
	}

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x177F10", Offset = "0x176910", VA = "0x180177F10")]
	public static ScrollBarState DrawScrollbar(Bounds2D scrollViewArea, Bounds2D scrollbarArea, float contentHeight, ScrollViewTheme theme, UIHandle id)
	{
		return null;
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x178B60", Offset = "0x177560", VA = "0x180178B60")]
	public static void DrawText(string text, FontType font, float fontSize, Vector2 pos, Anchor anchor, Color col)
	{
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x174E50", Offset = "0x173850", VA = "0x180174E50")]
	public static Vector2 CalculateTextSize(ReadOnlySpan<char> text, float fontSize, FontType font)
	{
		return default;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x17A4B0", Offset = "0x178EB0", VA = "0x18017A4B0")]
	public static InputFieldState InputField(UIHandle id, InputFieldTheme theme, Vector2 pos, Vector2 size, string defaultText, Anchor anchor, float textPad, [Optional] Func<string, bool> validation, bool forceFocus = false)
	{
		return null;
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x17C900", Offset = "0x17B300", VA = "0x18017C900")]
	public static Draw.ID ReservePanel()
	{
		return default;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x17C190", Offset = "0x17AB90", VA = "0x18017C190")]
	public static void ModifyPanel(Draw.ID id, Vector2 pos, Vector2 size, Color col, Anchor anchor = Anchor.Centre)
	{
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x17C000", Offset = "0x17AA00", VA = "0x18017C000")]
	public static void ModifyPanel(Draw.ID id, Bounds2D bounds, Color col)
	{
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x177020", Offset = "0x175A20", VA = "0x180177020")]
	public static void DrawPanel(Bounds2D bounds, Color col)
	{
	}

	[Token(Token = "0x6000084")]
	[Address(RVA = "0x1765A0", Offset = "0x174FA0", VA = "0x1801765A0")]
	public static void DrawFullscreenPanel(Color col)
	{
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x177120", Offset = "0x175B20", VA = "0x180177120")]
	public static void DrawPanel(Vector2 pos, Vector2 size, Color col, Anchor anchor = Anchor.Centre)
	{
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x176EB0", Offset = "0x1758B0", VA = "0x180176EB0")]
	public static void DrawLine(Vector2 a, Vector2 b, float thickness, Color col)
	{
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x1757C0", Offset = "0x1741C0", VA = "0x1801757C0")]
	public static void DrawCircle(Vector2 pos, float radius, Color col, Anchor anchor = Anchor.Centre)
	{
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x175950", Offset = "0x174350", VA = "0x180175950")]
	public static Color DrawColourPicker(UIHandle id, Vector2 pos, float width, Anchor anchor = Anchor.Centre)
	{
		return default;
	}

	[Token(Token = "0x6000089")]
	[Address(RVA = "0x17CDD0", Offset = "0x17B7D0", VA = "0x18017CDD0")]
	public static void TextWithBackground(Vector2 pos, Vector2 size, Anchor anchor, string text, FontType font, float fontSize, Color textCol, Color backgroundCol)
	{
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x174640", Offset = "0x173040", VA = "0x180174640")]
	public static bool Button(string text, ButtonTheme theme, Vector2 pos, Vector2 size, bool enabled, bool fitTextX, bool fitTextY, Anchor anchor = Anchor.Centre, bool leftAlignText = false, float textOffsetX = 0f, bool ignoreInputs = false)
	{
		return default;
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x17C2F0", Offset = "0x17ACF0", VA = "0x18017C2F0")]
	public static bool MouseInsideBounds(Bounds2D uiBounds)
	{
		return default;
	}

	[Token(Token = "0x600008C")]
	[Address(RVA = "0x17D990", Offset = "0x17C390", VA = "0x18017D990")]
	public static int VerticalButtonGroup(string[] names, ButtonTheme theme, Vector2 pos, Vector2 buttonSize, bool fitToTextX, bool fitToTextY, float spacing)
	{
		return default;
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x17DC50", Offset = "0x17C650", VA = "0x18017DC50")]
	public static int VerticalButtonGroup(string[] names, bool[] activeStates, ButtonTheme theme, Vector2 pos, Vector2 buttonSize, bool fitToTextX, bool fitToTextY, float spacing)
	{
		return default;
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x179B00", Offset = "0x178500", VA = "0x180179B00")]
	public static int HorizontalButtonGroup(string[] names, ButtonTheme theme, Vector2 pos, float regionWidth, float spacing, float pad, Anchor anchor)
	{
		return default;
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x17A300", Offset = "0x178D00", VA = "0x18017A300")]
	public static int HorizontalButtonGroup(ReadOnlySpan<string> names, ReadOnlySpan<bool> activeStates, ButtonTheme theme, Vector2 pos, float regionWidth, float spacing, float pad, Anchor anchor, bool ignoreInputs = false)
	{
		return default;
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x179D20", Offset = "0x178720", VA = "0x180179D20")]
	public static int HorizontalButtonGroup(ReadOnlySpan<string> names, ReadOnlySpan<bool> activeStates, ButtonTheme theme, Vector2 pos, Vector2 size, float spacing, float pad, Anchor anchor, bool autoHeight = false, bool ignoreInputs = false)
	{
		return default;
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0x178E10", Offset = "0x177810", VA = "0x180178E10")]
	public static void DrawToggle(UIHandle id, Vector2 pos, float size, CheckboxTheme theme, Anchor anchor = Anchor.Centre)
	{
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x17DF30", Offset = "0x17C930", VA = "0x18017DF30")]
	public static int WheelSelector(UIHandle id, Span<string> elements, Vector2 pos, Vector2 size, WheelSelectorTheme theme, Anchor anchor = Anchor.Centre, bool allowWrapAround = true, bool enabled = true)
	{
		return default;
	}

	[Token(Token = "0x6000093")]
	[Address(RVA = "0x17E0E0", Offset = "0x17CAE0", VA = "0x18017E0E0")]
	public static int WheelSelector(int elementIndex, Span<string> elements, Vector2 pos, Vector2 size, WheelSelectorTheme theme, Anchor anchor = Anchor.Centre, bool allowWrapAround = true, bool enabled = true)
	{
		return default;
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x1766B0", Offset = "0x1750B0", VA = "0x1801766B0")]
	public static void DrawLetterboxes()
	{
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x17CC30", Offset = "0x17B630", VA = "0x18017CC30")]
	public static Vector2 ScreenToUISpace(Vector2 point)
	{
		return default;
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x17D7D0", Offset = "0x17C1D0", VA = "0x18017D7D0")]
	public static Bounds2D UIToScreenSpace(Bounds2D bounds)
	{
		return default;
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x17D880", Offset = "0x17C280", VA = "0x18017D880")]
	public static Vector2 UIToScreenSpace(Vector2 point)
	{
		return default;
	}

	[Token(Token = "0x6000098")]
	[Address(RVA = "0x17D600", Offset = "0x17C000", VA = "0x18017D600")]
	private static (Vector2, Vector2) UIToScreenSpace(Vector2 centre, Vector2 size)
	{
		return default;
	}

	[Token(Token = "0x6000099")]
	[Address(RVA = "0x174EE0", Offset = "0x1738E0", VA = "0x180174EE0")]
	public static string CreateColouredText(string text, Color color)
	{
		return null;
	}

	[Token(Token = "0x600009A")]
	[Address(RVA = "0x17BE70", Offset = "0x17A870", VA = "0x18017BE70")]
	public static string LineBreakByCharCount(ReadOnlySpan<char> text, int maxCharsPerLine)
	{
		return null;
	}

	[Token(Token = "0x600009B")]
	[Address(RVA = "0x1795D0", Offset = "0x177FD0", VA = "0x1801795D0")]
	private static ReadOnlySpan<char> GetNextLine(ref ReadOnlySpan<char> text, int maxLineLength)
	{
		return default;
	}

	[Token(Token = "0x600009C")]
	private static T GetOrCreateState<T>(UIHandle id, Dictionary<UIHandle, T> statesLookup) where T : new()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x179350", Offset = "0x177D50", VA = "0x180179350")]
	public static ColourPickerState GetColourPickerState(UIHandle id)
	{
		return null;
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x179540", Offset = "0x177F40", VA = "0x180179540")]
	public static InputFieldState GetInputFieldState(UIHandle id)
	{
		return null;
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1799E0", Offset = "0x1783E0", VA = "0x1801799E0")]
	public static ScrollBarState GetScrollbarState(UIHandle id)
	{
		return null;
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x179A70", Offset = "0x178470", VA = "0x180179A70")]
	public static WheelSelectorState GetWheelSelectorState(UIHandle id)
	{
		return null;
	}

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x17CAF0", Offset = "0x17B4F0", VA = "0x18017CAF0")]
	public static void ResetAllStates()
	{
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x17C850", Offset = "0x17B250", VA = "0x18017C850")]
	public static void OverridePreviousBounds(Bounds2D bounds)
	{
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x17C770", Offset = "0x17B170", VA = "0x18017C770")]
	private static void OnFinishedDrawingUIElement(Vector2 centre, Vector2 size)
	{
	}

	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x17C420", Offset = "0x17AE20", VA = "0x18017C420")]
	private static void OnFinishedDrawingUIElement(Bounds2D bounds)
	{
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x17C8B0", Offset = "0x17B2B0", VA = "0x18017C8B0")]
	private static float Remap01(float min, float max, float val)
	{
		return default;
	}
}
