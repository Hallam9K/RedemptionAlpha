namespace Redemption.Core;

public static class ByteExtensions
{
	extension(byte)
	{
		public static byte Flags(params bool[] flags)
		{
			byte b = 0;
			for (byte i = 0; i < flags.Length; i++)
				b = (byte)(!flags[i] ? b & ~(1 << i) : b | (1 << i));

			return b;
		}
	}

	extension(byte b)
	{
		public byte SetFlags(params bool[] flags)
		{
			for (byte i = 0; i < flags.Length; i++)
				b = (byte)(!flags[i] ? b & ~(1 << i) : b | (1 << i));

			return b;
		}

		public bool[] GetFlags(byte length)
		{
			var flags = new bool[length];
			for (byte i = 0; i < length; i++)
				flags[i] = (b & (1 << i)) != 0;

			return flags;
		}
	}
}