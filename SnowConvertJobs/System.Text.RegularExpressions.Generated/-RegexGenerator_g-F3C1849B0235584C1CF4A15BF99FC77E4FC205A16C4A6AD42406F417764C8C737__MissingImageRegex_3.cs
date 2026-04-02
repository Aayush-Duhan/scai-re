using System.CodeDom.Compiler;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.13.10609")]
internal sealed class _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingImageRegex_3 : Regex
{
	private sealed class RunnerFactory : RegexRunnerFactory
	{
		private sealed class Runner : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> inputSpan)
			{
				while (TryFindNextPossibleStartingPosition(inputSpan) && !TryMatchAtCurrentPosition(inputSpan) && runtextpos != inputSpan.Length)
				{
					runtextpos++;
					if (_003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
				}
			}

			private bool TryFindNextPossibleStartingPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				if (num <= inputSpan.Length - 48)
				{
					ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
					for (int i = 0; i < readOnlySpan.Length; i++)
					{
						if (readOnlySpan[i] != '\n')
						{
							runtextpos = num + i;
							return true;
						}
					}
				}
				runtextpos = inputSpan.Length;
				return false;
			}

			private bool TryMatchAtCurrentPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				int start = num;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				ReadOnlySpan<char> span = inputSpan.Slice(num);
				num2 = num;
				int num6 = span.IndexOf('\n');
				if (num6 < 0)
				{
					num6 = span.Length;
				}
				span = span.Slice(num6);
				num += num6;
				num3 = num;
				while (true)
				{
					if (runtextpos < num)
					{
						runtextpos = num;
					}
					char c;
					if ((uint)span.Length >= 6u && !(((c = span[0]) | 0x20) != 105 && c != 'İ') && span.Slice(1).StartsWith("mage ", StringComparison.OrdinalIgnoreCase))
					{
						num += 6;
						span = inputSpan.Slice(num);
						num4 = num;
						int num7 = span.IndexOf('\n');
						if (num7 < 0)
						{
							num7 = span.Length;
						}
						span = span.Slice(num7);
						num += num7;
						num5 = num;
						while (true)
						{
							if ((uint)span.Length < 42u || !span.StartsWith(" not found", StringComparison.OrdinalIgnoreCase) || span[10] == '\n' || !span.Slice(11).StartsWith(" please ver", StringComparison.OrdinalIgnoreCase) || (((c = span[22]) | 0x20) != 105 && c != 'İ') || !span.Slice(23).StartsWith("fy the ", StringComparison.OrdinalIgnoreCase) || (((c = span[30]) | 0x20) != 105 && c != 'İ') || !span.Slice(31).StartsWith("mage ex", StringComparison.OrdinalIgnoreCase) || (((c = span[38]) | 0x20) != 105 && c != 'İ') || !span.Slice(39).StartsWith("sts", StringComparison.OrdinalIgnoreCase))
							{
								if (_003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__Utilities.s_hasTimeout)
								{
									CheckTimeout();
								}
								if (num4 >= num5 || (num5 = inputSpan.Slice(num4, num5 - num4).LastIndexOf(' ')) < 0)
								{
									break;
								}
								num5 += num4;
								num = num5;
								span = inputSpan.Slice(num);
								continue;
							}
							int num8 = span.Slice(42).IndexOf('\n');
							if (num8 < 0)
							{
								num8 = span.Length - 42;
							}
							span = span.Slice(num8);
							num += num8;
							Capture(0, start, runtextpos = num + 42);
							return true;
						}
					}
					if (_003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
					if (num2 >= num3 || (num3 = inputSpan.Slice(num2, num3 - num2).LastIndexOfAny('I', 'i', 'İ')) < 0)
					{
						break;
					}
					num3 += num2;
					num = num3;
					span = inputSpan.Slice(num);
				}
				return false;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new Runner();
		}
	}

	internal static readonly _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingImageRegex_3 Instance = new _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingImageRegex_3();

	private _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingImageRegex_3()
	{
		pattern = ".*image .* not found. Please verify the image exists.*";
		roptions = RegexOptions.IgnoreCase;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		capsize = 1;
	}
}
