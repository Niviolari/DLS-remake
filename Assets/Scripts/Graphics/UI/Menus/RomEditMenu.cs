using System;
using System.Text;
using DLS.Description;
using DLS.Game;
using Seb.Helpers;
using Seb.Types;
using Seb.Vis;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics
{
	public static class RomEditMenu
	{
		static int ActiveRomDataBitCount;
		static int RowCount;
		static int OutputCount;
		static UIHandle ID_scrollbar;
		static UIHandle ID_DataDisplayMode;
		static UIHandle ID_DataBits;
		static UIHandle ID_OutputCount;
		static UIHandle ID_RowCount;
		static int focusedRowIndex;
		static UIHandle[,] IDS_inputRow;
		static string[] rowNumberStrings;

		static SubChipInstance romChip;
		static bool isConfigurable;

		// Every possible row/output cell is kept here so that values survive
		// temporary config changes while the editor is open.
		static uint[] editValues;
		static int lastDataBitsIndex;
		static int lastOutputCountIndex;
		static int lastRowCountIndex;
		static int lastDisplayModeIndex;

		static readonly string[] DataDisplayOptions =
		{
			"Unsigned Decimal",
			"Signed Decimal",
			"Binary",
			"HEX"
		};

		static readonly int[] DataBitValues = { 4, 8, 16, 32 };
		static readonly string[] DataBitOptions = { "4 bit", "8 bit", "16 bit", "32 bit" };

		static readonly string[] OutputCountOptions = { "1 output", "2 outputs", "3 outputs", "4 outputs" };

		static readonly int[] RowValues = { 16, 32, 64, 128, 256, 512, 1024, 2048, 4096 };
		static readonly string[] RowOptions = { "16 rows", "32 rows", "64 rows", "128 rows", "256 rows", "512 rows", "1024 rows", "2048 rows", "4096 rows" };

		static DataDisplayMode[] allDisplayModes;

		static DataDisplayMode dataDisplayMode;
		static readonly UI.ScrollViewDrawElementFunc scrollViewDrawElementFunc = DrawScrollEntry;
		static readonly Func<string, bool> inputStringValidator = ValidateInputString;

		static Bounds2D scrollViewBounds;

		static float height => 2.5f;
		static int MaxRows => RowValues[^1];

		public static void DrawMenu()
		{
			MenuHelper.DrawBackgroundOverlay();

			// Read wheel changes from the previous frame before drawing the rows.
			if (isConfigurable) SyncConfigFromWheels();
			SyncDisplayModeFromWheel();

			// ---- Draw ROM contents ----
			scrollViewBounds = Bounds2D.CreateFromCentreAndSize(UI.Centre, new Vector2(UI.Width * 0.46f, UI.Height * 0.8f));

			ScrollViewTheme scrollTheme = DrawSettings.ActiveUITheme.ScrollTheme;
			UI.DrawScrollView(ID_scrollbar, scrollViewBounds.TopLeft, scrollViewBounds.Size, 0, Anchor.TopLeft, scrollTheme, scrollViewDrawElementFunc, RowCount);

			if (focusedRowIndex >= 0)
			{
				// Focus next/prev field with keyboard shortcuts
				bool changeLine = KeyboardShortcuts.ConfirmShortcutTriggered || InputHelper.IsKeyDownThisFrame(KeyCode.Tab);

				if (changeLine)
				{
					bool goPrevLine = InputHelper.ShiftIsHeld;
					int jumpToRowIndex = focusedRowIndex + (goPrevLine ? -1 : 1);

					if (jumpToRowIndex >= 0 && jumpToRowIndex < RowCount)
					{
						OnFieldLostFocus(focusedRowIndex);
						int nextFocusedRowIndex = focusedRowIndex + (goPrevLine ? -1 : 1);
						UI.GetInputFieldState(IDS_inputRow[nextFocusedRowIndex, 0]).SetFocus(true);
						focusedRowIndex = nextFocusedRowIndex;
					}
				}
			}

			// --- Draw side panel with buttons ---- 
			Vector2 sidePanelSize = new(UI.Width * 0.22f, UI.Height * 0.8f);
			Vector2 sidePanelTopLeft = scrollViewBounds.TopRight + Vector2.right * (UI.Width * 0.04f);
			Draw.ID sidePanelID = UI.ReservePanel();

			using (UI.BeginBoundsScope(true))
			{
				const float buttonSpacing = 0.75f;
				Vector2 wheelSize = new(sidePanelSize.x, DrawSettings.SelectorWheelHeight);
				Vector2 wheelPos = sidePanelTopLeft;

				// Display mode
				UI.WheelSelector(ID_DataDisplayMode, DataDisplayOptions, wheelPos, wheelSize, MenuHelper.Theme.OptionsWheel, Anchor.TopLeft);
				wheelPos = UI.PrevBounds.BottomLeft + Vector2.down * buttonSpacing;

				if (isConfigurable)
				{
					UI.WheelSelector(ID_DataBits, DataBitOptions, wheelPos, wheelSize, MenuHelper.Theme.OptionsWheel, Anchor.TopLeft);
					wheelPos = UI.PrevBounds.BottomLeft + Vector2.down * buttonSpacing;

					UI.WheelSelector(ID_OutputCount, OutputCountOptions, wheelPos, wheelSize, MenuHelper.Theme.OptionsWheel, Anchor.TopLeft);
					wheelPos = UI.PrevBounds.BottomLeft + Vector2.down * buttonSpacing;

					UI.WheelSelector(ID_RowCount, RowOptions, wheelPos, wheelSize, MenuHelper.Theme.OptionsWheel, Anchor.TopLeft);
					wheelPos = UI.PrevBounds.BottomLeft + Vector2.down * (buttonSpacing * 0.5f);

					int addressBits = RomHelper.AddressBitsForRows(RowValues[UI.GetWheelSelectorState(ID_RowCount).index]);
					UI.DrawText($"Address: {addressBits} bit", MenuHelper.Theme.FontBold, MenuHelper.Theme.FontSizeRegular, wheelPos, Anchor.TopLeft, Color.white * 0.75f);
					wheelPos = UI.PrevBounds.BottomLeft + Vector2.down * buttonSpacing;
				}

				int copyPasteButtonIndex = MenuHelper.DrawButtonPair("COPY ALL", "PASTE ALL", wheelPos, sidePanelSize.x, false);
				Vector2 buttonTopleft = UI.PrevBounds.BottomLeft + Vector2.down * buttonSpacing;
				bool clearAll = UI.Button("CLEAR ALL", MenuHelper.Theme.ButtonTheme, buttonTopleft, new Vector2(sidePanelSize.x, 0), true, false, true, Anchor.TopLeft);
				buttonTopleft = UI.PrevBounds.BottomLeft + Vector2.down * (buttonSpacing * 2f);
				MenuHelper.CancelConfirmResult result = MenuHelper.DrawCancelConfirmButtons(buttonTopleft, sidePanelSize.x, false, false);

				MenuHelper.DrawReservedMenuPanel(sidePanelID, UI.GetCurrentBoundsScope());

				// ---- Handle button inputs ----
				if (copyPasteButtonIndex == 0) CopyAll();
				else if (copyPasteButtonIndex == 1) PasteAll();
				else if (clearAll) ClearAll();

				if (result == MenuHelper.CancelConfirmResult.Cancel || KeyboardShortcuts.CancelShortcutTriggered)
				{
					UIDrawer.SetActiveMenu(UIDrawer.MenuType.None);
				}
				else if (result == MenuHelper.CancelConfirmResult.Confirm)
				{
					SaveChangesToROM();
					UIDrawer.SetActiveMenu(UIDrawer.MenuType.None);
				}
			}
		}

		static void SyncConfigFromWheels()
		{
			if (editValues == null) return;

			int dataBitsIndex = Mathf.Clamp(UI.GetWheelSelectorState(ID_DataBits).index, 0, DataBitValues.Length - 1);
			int outputCountIndex = Mathf.Clamp(UI.GetWheelSelectorState(ID_OutputCount).index, 0, OutputCountOptions.Length - 1);
			int rowCountIndex = Mathf.Clamp(UI.GetWheelSelectorState(ID_RowCount).index, 0, RowValues.Length - 1);

			if (dataBitsIndex == lastDataBitsIndex && outputCountIndex == lastOutputCountIndex && rowCountIndex == lastRowCountIndex) return;

			CaptureVisibleFields();

			int newDataBits = DataBitValues[dataBitsIndex];
			if (newDataBits != ActiveRomDataBitCount)
			{
				ActiveRomDataBitCount = newDataBits;
				uint mask = MaskForBits(newDataBits);

				for (int i = 0; i < editValues.Length; i++)
				{
					editValues[i] &= mask;
				}
			}

			OutputCount = outputCountIndex + 1;
			RowCount = RowValues[rowCountIndex];
			lastDataBitsIndex = dataBitsIndex;
			lastOutputCountIndex = outputCountIndex;
			lastRowCountIndex = rowCountIndex;

			RebuildRowFields(false);
		}

		static void SyncDisplayModeFromWheel()
		{
			if (allDisplayModes == null) return;

			int displayModeIndex = Mathf.Clamp(UI.GetWheelSelectorState(ID_DataDisplayMode).index, 0, allDisplayModes.Length - 1);
			if (displayModeIndex == lastDisplayModeIndex) return;

			CaptureVisibleFields();
			dataDisplayMode = (DataDisplayMode)displayModeIndex;
			lastDisplayModeIndex = displayModeIndex;
			RebuildRowFields(false);
		}

		static void CaptureVisibleFields()
		{
			if (editValues == null || IDS_inputRow == null) return;

			uint mask = MaskForBits(ActiveRomDataBitCount);

			for (int row = 0; row < RowCount; row++)
			{
				for (int output = 0; output < OutputCount; output++)
				{
					InputFieldState state = UI.GetInputFieldState(IDS_inputRow[row, output]);
					TryParseDisplayStringToUInt(state.text, dataDisplayMode, ActiveRomDataBitCount, out uint value);
					editValues[row * RomHelper.MaxOutputs + output] = value & mask;
				}
			}
		}

		static void RebuildRowFields(bool focusFirstField)
		{
			if (IDS_inputRow != null && focusedRowIndex >= 0 && focusedRowIndex < IDS_inputRow.GetLength(0))
			{
				UI.GetInputFieldState(IDS_inputRow[focusedRowIndex, 0]).SetFocus(false);
			}

			IDS_inputRow = new UIHandle[RowCount, OutputCount];
			rowNumberStrings = new string[RowCount];

			int lineNumberPadLength = RowCount.ToString().Length;

			for (int row = 0; row < RowCount; row++)
			{
				for (int output = 0; output < OutputCount; output++)
				{
					UIHandle inputFieldID = new("ROM_rowInputField", row * RomHelper.MaxOutputs + output);
					IDS_inputRow[row, output] = inputFieldID;

					InputFieldState state = UI.GetInputFieldState(inputFieldID);
					state.SetText(UIntToDisplayString(editValues[row * RomHelper.MaxOutputs + output], dataDisplayMode, ActiveRomDataBitCount), false);
				}

				rowNumberStrings[row] = (row + ":").PadLeft(lineNumberPadLength + 1, '0');
			}

			if (focusFirstField && RowCount > 0 && OutputCount > 0)
			{
				focusedRowIndex = 0;
				UI.GetInputFieldState(IDS_inputRow[0, 0]).SetFocus(true);
			}
			else
			{
				focusedRowIndex = -1;
			}
		}

		static void OnFieldLostFocus(int rowIndex)
		{
			if (rowIndex < 0 || rowIndex >= RowCount) return;

			for (int i = 0; i < OutputCount; i++)
			{
				InputFieldState inputFieldOld = UI.GetInputFieldState(IDS_inputRow[rowIndex, i]);
				string formatted = AutoFormatInputString(inputFieldOld.text);
				inputFieldOld.SetText(formatted, focus: false);

				TryParseDisplayStringToUInt(formatted, dataDisplayMode, ActiveRomDataBitCount, out uint value);
				editValues[rowIndex * RomHelper.MaxOutputs + i] = value & MaskForBits(ActiveRomDataBitCount);
			}
		}

		static string AutoFormatInputString(string input)
		{
			// Try to parse string in current format
			if (!TryParseDisplayStringToUInt(input, dataDisplayMode, ActiveRomDataBitCount, out uint uintValue))
			{
				// If failed to parse in current format, fall back to trying all possible formats
				// (for example, if player enters -1 in unsigned mode, we can recognize it as signed input and convert to unsigned automatically)
				foreach (DataDisplayMode fallbackMode in allDisplayModes)
				{
					if (TryParseDisplayStringToUInt(input, fallbackMode, ActiveRomDataBitCount, out uint fallbackUIntValue))
					{
						uintValue = fallbackUIntValue;
						break;
					}
				}
			}

			return UIntToDisplayString(uintValue & MaskForBits(ActiveRomDataBitCount), dataDisplayMode, ActiveRomDataBitCount);
		}

		static void CopyAll()
		{
			StringBuilder sb = new();
			for (int row = 0; row < RowCount; row++)
			{
				for (int output = 0; output < OutputCount; output++)
				{
					if (output > 0) sb.Append('\t');
					sb.Append(UI.GetInputFieldState(IDS_inputRow[row, output]).text);
				}

				sb.AppendLine();
			}

			InputHelper.CopyToClipboard(sb.ToString());
		}

		static void PasteAll()
		{
			string[] pasteStrings = StringHelper.SplitByLine(InputHelper.GetClipboardContents());
			for (int row = 0; row < Mathf.Min(RowCount, pasteStrings.Length); row++)
			{
				string[] cells = pasteStrings[row].Split(new[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);

				for (int output = 0; output < OutputCount; output++)
				{
					if (output >= cells.Length) break;
					string pasteString = AutoFormatInputString(cells[output]);
					InputFieldState state = UI.GetInputFieldState(IDS_inputRow[row, output]);
					state.SetText(pasteString, state.focused);
					TryParseDisplayStringToUInt(pasteString, dataDisplayMode, ActiveRomDataBitCount, out uint value);
					editValues[row * RomHelper.MaxOutputs + output] = value & MaskForBits(ActiveRomDataBitCount);
				}
			}
		}

		static void ClearAll()
		{
			for (int row = 0; row < RowCount; row++)
			{
				for (int output = 0; output < OutputCount; output++)
				{
					InputFieldState state = UI.GetInputFieldState(IDS_inputRow[row, output]);
					state.SetText("0", state.focused);
					editValues[row * RomHelper.MaxOutputs + output] = 0;
				}
			}
		}

		static bool ValidateInputString(string text)
		{
			if (string.IsNullOrEmpty(text)) return true;
			if (text.Length > CharsPerValue()) return false;

			foreach (char c in text)
			{
				if (c == ' ') continue; //ignore white space

				// If in binary mode, only 0s or 1s allowed
				if (dataDisplayMode == DataDisplayMode.Binary && c is not ('0' or '1')) return false;

				if (c == '-') continue; // allow negative sign (even in unsigned field as we'll do automatic conversion)
				if (dataDisplayMode == DataDisplayMode.HEX && Uri.IsHexDigit(c)) continue;
				if (!char.IsDigit(c)) return false;
			}

			return true;
		}

		// Convert from uint to display string with given display mode
		static string UIntToDisplayString(uint raw, DataDisplayMode displayFormat, int bitCount)
		{
			return displayFormat switch
			{
				DataDisplayMode.Binary => Convert.ToString(raw, 2).PadLeft(bitCount, '0'),
				DataDisplayMode.DecimalSigned => Maths.TwosComplement(raw, bitCount) + "",
				DataDisplayMode.DecimalUnsigned => raw + "",
				DataDisplayMode.HEX => raw.ToString("X").PadLeft(bitCount / 4, '0'),
				_ => throw new NotImplementedException("Unsupported display format: " + displayFormat)
			};
		}

		// Convert string with given format to uint
		static uint DisplayStringToUInt(string displayString, DataDisplayMode stringFormat, int bitCount)
		{
			displayString = displayString.Replace(" ", string.Empty);
			uint uintVal;

			switch (stringFormat)
			{
				case DataDisplayMode.Binary:
					uintVal = Convert.ToUInt32(displayString, 2);
					break;
				case DataDisplayMode.DecimalSigned:
				{
					int signedValue = int.Parse(displayString);

					if (bitCount >= 32)
					{
						uintVal = unchecked((uint)signedValue);
					}
					else
					{
						uint unsignedRange = 1u << bitCount;
						uintVal = signedValue < 0 ? (uint)(signedValue + unsignedRange) : (uint)signedValue;
					}

					break;
				}
				case DataDisplayMode.DecimalUnsigned:
					uintVal = uint.Parse(displayString);
					break;
				case DataDisplayMode.HEX:
					uintVal = Convert.ToUInt32(displayString, 16);
					break;
				default:
					throw new NotImplementedException("Unsupported display format: " + stringFormat);
			}

			return uintVal;
		}

		static bool TryParseDisplayStringToUInt(string displayString, DataDisplayMode stringFormat, int bitCount, out uint raw)
		{
			try
			{
				raw = DisplayStringToUInt(displayString, stringFormat, bitCount);
				uint maxVal = MaskForBits(bitCount);

				// If value is too large to fit in given bit-count, clamp the result and return failure
				if (raw > maxVal)
				{
					raw = maxVal;
					return false;
				}

				return true;
			}
			catch (Exception)
			{
				raw = 0;
				return false;
			}
		}

		static uint MaskForBits(int bitCount) => bitCount >= 32 ? uint.MaxValue : (1u << bitCount) - 1;

		static int CharsPerValue()
		{
			if (dataDisplayMode == DataDisplayMode.Binary) return ActiveRomDataBitCount;
			if (dataDisplayMode == DataDisplayMode.HEX) return ActiveRomDataBitCount / 4;

			uint mask = MaskForBits(ActiveRomDataBitCount);
			uint maxValue = dataDisplayMode == DataDisplayMode.DecimalUnsigned ? mask : mask >> 1;
			int chars = maxValue.ToString().Length;
			return dataDisplayMode == DataDisplayMode.DecimalSigned ? chars + 1 : chars;
		}

		static void SaveChangesToROM()
		{
			if (isConfigurable) SyncConfigFromWheels();
			SyncDisplayModeFromWheel();
			CaptureVisibleFields();

			Project project = Project.ActiveProject;

			if (!isConfigurable)
			{
				for (int i = 0; i < romChip.InternalData.Length; i++)
				{
					romChip.InternalData[i] = editValues[i * RomHelper.MaxOutputs] & 0xFFFF;
				}

				project.NotifyRomContentsEdited(romChip);
				return;
			}

			RomConfig oldConfig = RomHelper.ReadConfig(romChip.InternalData);
			RomConfig newConfig = new(
				RowValues[Mathf.Clamp(UI.GetWheelSelectorState(ID_RowCount).index, 0, RowValues.Length - 1)],
				DataBitValues[Mathf.Clamp(UI.GetWheelSelectorState(ID_DataBits).index, 0, DataBitValues.Length - 1)],
				Mathf.Clamp(UI.GetWheelSelectorState(ID_OutputCount).index, 0, OutputCountOptions.Length - 1) + 1
			);

			uint[] data = RomHelper.CreateData(newConfig);
			uint mask = MaskForBits(newConfig.DataBits);

			for (int row = 0; row < newConfig.Rows; row++)
			{
				for (int output = 0; output < newConfig.OutputCount; output++)
				{
					data[RomHelper.HeaderSize + row * newConfig.OutputCount + output] = editValues[row * RomHelper.MaxOutputs + output] & mask;
				}
			}

			bool layoutChanged = oldConfig.AddressPinBits != newConfig.AddressPinBits || oldConfig.DataPinBits != newConfig.DataPinBits || oldConfig.OutputCount != newConfig.OutputCount;
			bool rowCountChanged = oldConfig.Rows != newConfig.Rows;

			romChip.InternalData = data;

			if (layoutChanged)
			{
				// Pin set has changed, so existing wires no longer have valid pin references.
				project.ViewedChip.DeleteWiresAttachedToElement(romChip.ID);
				romChip.ApplyRomConfig(newConfig);
				project.NotifySubChipStructureChanged();
			}
			else if (rowCountChanged)
			{
				// Pins are unchanged, but the simulation's internal state needs a different length.
				project.NotifySubChipStructureChanged();
			}
			else
			{
				project.NotifyRomContentsEdited(romChip);
			}
		}

		static void DrawScrollEntry(Vector2 topLeft, float width, int index, bool isLayoutPass)
		{
			Vector2 panelSize = new(width, height);
			Bounds2D entryBounds = Bounds2D.CreateFromTopLeftAndSize(topLeft, panelSize);

			if (entryBounds.Overlaps(scrollViewBounds) && !isLayoutPass) // don't bother with draw stuff if outside of scroll view / in layout pass
			{
				bool rowFocused = false;
				const float lineNumberWidth = 5.5f;
				const float fieldPad = 0.4f;
				float fieldsWidth = width - lineNumberWidth;
				float fieldWidth = fieldsWidth / OutputCount;

				// The row must fit all values: the number of characters depends on the
				// data width times the number of outputs, so shrink the font as needed.
				int charsPerValue = CharsPerValue();
				float fontSize = (fieldWidth - fieldPad * 2) / (Mathf.Max(1, charsPerValue) * 0.62f);
				fontSize = Mathf.Min(fontSize, MenuHelper.Theme.FontSizeRegular);
				fontSize = Mathf.Max(fontSize, 0.3f);

				// Alternating colour for each row
				Color col = index % 2 == 0 ? ColHelper.MakeCol(0.17f) : ColHelper.MakeCol(0.13f);

				for (int output = 0; output < OutputCount; output++)
				{
					UIHandle inputFieldID = IDS_inputRow[index, output];
					InputFieldState inputFieldState = UI.GetInputFieldState(inputFieldID);

					if (inputFieldState.focused)
					{
						rowFocused = true;

						if (focusedRowIndex != index)
						{
							OnFieldLostFocus(focusedRowIndex);
							focusedRowIndex = index;
						}
					}

					InputFieldTheme inputTheme = MenuHelper.Theme.ChipNameInputField;
					inputTheme.fontSize = fontSize;
					inputTheme.bgCol = inputFieldState.focused ? new Color(0.33f, 0.55f, 0.34f) : col;
					inputTheme.focusBorderCol = Color.clear;

					Vector2 fieldPos = new(topLeft.x + lineNumberWidth + output * fieldWidth, topLeft.y);
					Vector2 fieldSize = new(fieldWidth, panelSize.y);
					UI.InputField(inputFieldID, inputTheme, fieldPos, fieldSize, "0", Anchor.TopLeft, fieldPad, inputStringValidator);
				}

				if (rowFocused) col = new Color(0.33f, 0.55f, 0.34f);

				// Draw line index
				Color lineNumCol = rowFocused ? new Color(0.53f, 0.8f, 0.57f) : ColHelper.MakeCol(0.32f);
				UI.DrawText(rowNumberStrings[index], MenuHelper.Theme.FontBold, MenuHelper.Theme.FontSizeRegular, entryBounds.CentreLeft + Vector2.right * 0.35f, Anchor.TextCentreLeft, lineNumCol);
			}

			// Set bounding box of scroll list element 
			UI.OverridePreviousBounds(entryBounds);
		}

		public static void OnMenuOpened()
		{
			romChip = (SubChipInstance)ContextMenu.interactionContext;
			isConfigurable = romChip.ChipType == ChipType.Rom_Configurable;

			ID_DataDisplayMode = new UIHandle("ROM_DataDisplayMode", romChip.ID);
			ID_scrollbar = new UIHandle("ROM_EditScrollbar", romChip.ID);
			ID_DataBits = new UIHandle("ROM_DataBits", romChip.ID);
			ID_OutputCount = new UIHandle("ROM_OutputCount", romChip.ID);
			ID_RowCount = new UIHandle("ROM_RowCount", romChip.ID);

			allDisplayModes = (DataDisplayMode[])Enum.GetValues(typeof(DataDisplayMode));
			editValues = new uint[MaxRows * RomHelper.MaxOutputs];
			focusedRowIndex = -1;

			if (isConfigurable)
			{
				RomConfig config = RomHelper.ReadConfig(romChip.InternalData);
				RowCount = config.Rows;
				OutputCount = config.OutputCount;
				ActiveRomDataBitCount = config.DataBits;

				int dataBitsIndex = FindClosestIndex(DataBitValues, config.DataBits);
				int outputCountIndex = config.OutputCount - 1;
				int rowCountIndex = FindClosestIndex(RowValues, config.Rows);

				UI.GetWheelSelectorState(ID_DataBits).index = dataBitsIndex;
				UI.GetWheelSelectorState(ID_OutputCount).index = outputCountIndex;
				UI.GetWheelSelectorState(ID_RowCount).index = rowCountIndex;

				lastDataBitsIndex = dataBitsIndex;
				lastOutputCountIndex = outputCountIndex;
				lastRowCountIndex = rowCountIndex;

				for (int row = 0; row < config.Rows; row++)
				{
					for (int output = 0; output < config.OutputCount; output++)
					{
						editValues[row * RomHelper.MaxOutputs + output] = romChip.InternalData[RomHelper.HeaderSize + row * config.OutputCount + output];
					}
				}
			}
			else
			{
				RowCount = romChip.InternalData.Length;
				OutputCount = 1;
				ActiveRomDataBitCount = 16;

				for (int row = 0; row < RowCount; row++)
				{
					editValues[row * RomHelper.MaxOutputs] = romChip.InternalData[row];
				}
			}

			lastDisplayModeIndex = Mathf.Clamp(UI.GetWheelSelectorState(ID_DataDisplayMode).index, 0, allDisplayModes.Length - 1);
			dataDisplayMode = (DataDisplayMode)lastDisplayModeIndex;

			RebuildRowFields(true);
		}

		static int FindClosestIndex(int[] values, int value)
		{
			int bestIndex = 0;
			int bestDelta = int.MaxValue;

			for (int i = 0; i < values.Length; i++)
			{
				int delta = Math.Abs(values[i] - value);
				if (delta < bestDelta)
				{
					bestDelta = delta;
					bestIndex = i;
				}
			}

			return bestIndex;
		}

		public static void Reset()
		{
			editValues = null;
			IDS_inputRow = null;
			rowNumberStrings = null;
			focusedRowIndex = -1;
		}

		enum DataDisplayMode
		{
			DecimalUnsigned,
			DecimalSigned,
			Binary,
			HEX
		}
	}
}
