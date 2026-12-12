using UnityEngine;

namespace DLS.Dev;

public class AssemberTest : MonoBehaviour
{
	private enum OpCode
	{
		Add,
		AddConst,
		Subtract,
		SubtractConst,
		Compare,
		CompareConst,
		LeftShift,
		BitwiseAnd,
		BitwiseAndConst,
		BitwiseOr,
		BitwiseOrConst,
		Jump,
		JumpIfZero,
		JumpIfNotZero,
		ARegSetConstant,
		RamToA,
		BToA,
		ConstToB,
		RamToB,
		AToB,
		AToRamAddress,
		ConstToRamAddress,
		ConstToRam,
		AToRam,
		BToRam,
		AToDisplayReg,
		BToDisplayReg,
		DisplayWrite,
		Halt
	}

	private enum AluOp
	{
		Add,
		Subtract,
		And,
		Or,
		LeftShift,
		Unused0,
		Unused1,
		Unused2
	}

	private enum JumpOp
	{
		None,
		Jump,
		JumpZero,
		JumpNotZero,
		Unused0,
		Unused1,
		Unused2,
		Unused3
	}

	private enum OutputEnable
	{
		None,
		Alu,
		RegA,
		RegB,
		Ram,
		Const,
		Unused0,
		Unused1
	}

	private enum InputEnable
	{
		None,
		RegA,
		RegB,
		RamAddress,
		Ram,
		DisplayReg,
		Display,
		Unused0
	}

	private enum OtherControlFlags
	{
		AluUseConst,
		Unused1,
		Unused2,
		Halt
	}

	private struct Instruction(OpCode opCode, byte byteValue, string comment = "")
	{
		public readonly OpCode OpCode = OpCode.Add;

		public readonly byte ByteValue = 0;

		public readonly string Comment = null;

		public ushort Pack()
		{
			return 0;
		}
	}

	public bool printWithComments;

	private void Start()
	{
	}

	private ushort[] ControlUnitROM()
	{
		return null;
	}

	private Instruction[] CreateProgram_CA()
	{
		return null;
	}

	private Instruction[] CreateTestProgam()
	{
		return null;
	}

	private void PrintInstructionMemory(Instruction[] instructions)
	{
	}

	private void PrintControlUnitMemory(ushort[] memory)
	{
	}
}
