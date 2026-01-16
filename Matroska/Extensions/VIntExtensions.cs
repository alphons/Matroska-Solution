namespace Matroska.Extensions;

public static class VIntExtensions
{
	public static string Info(this (ulong Value, int Length, ulong EncodedValue) variableInt)
	{
		return $"VInt, value = {variableInt.Value}, length = {variableInt.Length}, encoded = {variableInt.EncodedValue:X}";
	}
}