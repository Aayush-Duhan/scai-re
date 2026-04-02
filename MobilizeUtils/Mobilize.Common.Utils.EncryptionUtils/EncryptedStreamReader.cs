using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Mobilize.Common.Utils.EncryptionUtils;

public sealed class EncryptedStreamReader : IDisposable
{
	private const char BlockSeparator = '~';

	private readonly StreamReader internalReader;

	private readonly AesEncryptionService cryptographyService;

	private string buffer;

	public EncryptedStreamReader(string filePath, byte[] aesKey)
	{
		internalReader = new StreamReader(filePath);
		cryptographyService = new AesEncryptionService(aesKey);
		buffer = string.Empty;
	}

	public EncryptedStreamReader(string filePath, string base64EncodedAesKey)
		: this(filePath, Convert.FromBase64String(base64EncodedAesKey))
	{
	}

	public async Task<string> ReadAll()
	{
		StringBuilder allText = new StringBuilder();
		while (true)
		{
			string value = await ReadNextBlock();
			if (string.IsNullOrEmpty(value))
			{
				break;
			}
			allText.Append(value);
		}
		return allText.ToString();
	}

	public async Task<string> ReadNextBlock()
	{
		var (text, endsWithNewLine) = await ReadNextEncryptedBlock();
		if (string.IsNullOrEmpty(text))
		{
			return endsWithNewLine ? Environment.NewLine : string.Empty;
		}
		return await cryptographyService.Decrypt(text) + (endsWithNewLine ? Environment.NewLine : string.Empty);
	}

	private async Task<(string, bool)> ReadNextEncryptedBlock()
	{
		StringBuilder currentBlock = new StringBuilder();
		string firstPart;
		string secondPart;
		while (true)
		{
			string text = await ReadLineAsync();
			if (text == null)
			{
				return (currentBlock.ToString(), false);
			}
			if (IncludesBlockSeparator(text, out firstPart, out secondPart))
			{
				break;
			}
			currentBlock.Append(text);
		}
		buffer = secondPart;
		currentBlock.Append(firstPart);
		return (currentBlock.ToString(), string.IsNullOrEmpty(secondPart));
	}

	private static bool IncludesBlockSeparator(string text, [MaybeNullWhen(false)] out string firstPart, [MaybeNullWhen(false)] out string secondPart)
	{
		int num = text.IndexOf('~');
		if (num == -1)
		{
			firstPart = null;
			secondPart = null;
			return false;
		}
		firstPart = text.Substring(0, num);
		int num2 = num + 1;
		secondPart = text.Substring(num2, text.Length - num2);
		return true;
	}

	private async Task<string?> ReadLineAsync()
	{
		if (buffer == string.Empty)
		{
			return await internalReader.ReadLineAsync();
		}
		string result = buffer;
		buffer = string.Empty;
		return result;
	}

	public void Dispose()
	{
		internalReader.Dispose();
	}
}
