using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Mobilize.Common.Utils.EncryptionUtils;

public class EncryptedStringWriter : StringWriter
{
	private const char BlockSeparator = '~';

	private readonly AesEncryptionService encryptionService;

	public byte[] AesKey => encryptionService.AesKey;

	public EncryptedStringWriter(byte[] aesKey)
	{
		encryptionService = new AesEncryptionService(aesKey);
	}

	public EncryptedStringWriter(string base64AesKey)
		: this(Convert.FromBase64String(base64AesKey))
	{
	}

	public override void Write(string? value)
	{
		base.Write(Encrypt(value));
	}

	public override void WriteLine(string? value)
	{
		base.WriteLine(Encrypt(value));
	}

	public override void Write(char value)
	{
		base.Write(Encrypt(value.ToString()));
	}

	public override void Write(char[]? buffer)
	{
		if (buffer != null)
		{
			base.Write(Encrypt(new string(buffer)));
		}
	}

	public override void Write(char[] buffer, int index, int count)
	{
		char[] subArray = buffer[index..(index + count)];
		Write(subArray);
	}

	public override async Task WriteAsync(ReadOnlyMemory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		await WriteAsync(buffer.ToString());
	}

	protected virtual string Encrypt(string? original)
	{
		if (original == null)
		{
			return string.Empty;
		}
		return encryptionService.Encrypt(original) + "~";
	}
}
