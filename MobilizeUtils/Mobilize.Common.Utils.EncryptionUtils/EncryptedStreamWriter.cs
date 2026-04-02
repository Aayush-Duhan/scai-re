using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Mobilize.Common.Utils.EncryptionUtils;

public class EncryptedStreamWriter : StreamWriter
{
	private const char BlockSeparator = '~';

	private readonly AesEncryptionService encryptionService;

	public byte[] AesKey => encryptionService.AesKey;

	public EncryptedStreamWriter(string path, byte[] aesKey)
		: base(path)
	{
		encryptionService = new AesEncryptionService(aesKey);
	}

	public EncryptedStreamWriter(string path, string base64AesKey)
		: this(path, Convert.FromBase64String(base64AesKey))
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
		string value = buffer.ToString();
		await WriteAsync(value);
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
