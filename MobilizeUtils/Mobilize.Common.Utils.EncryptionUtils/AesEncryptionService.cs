using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mobilize.Common.Utils.EncryptionUtils;

public class AesEncryptionService
{
	private const int AesIvSizeInBytes = 16;

	public byte[] AesKey { get; }

	public AesEncryptionService()
	{
		using Aes aes = Aes.Create();
		AesKey = aes.Key;
	}

	public AesEncryptionService(byte[] aesKey)
	{
		AesKey = aesKey;
	}

	public string Encrypt(string plainText)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(plainText);
		return Convert.ToBase64String(Encrypt(bytes));
	}

	public byte[] Encrypt(byte[] plainBytes)
	{
		using Aes aes = Aes.Create();
		aes.Key = AesKey;
		ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		using (StreamWriter streamWriter = new StreamWriter(stream))
		{
			streamWriter.Write(Convert.ToBase64String(plainBytes));
		}
		byte[] array = memoryStream.ToArray();
		return ConcatByteArrays(aes.IV, array);
	}

	public async Task<string> Decrypt(string encryptedText)
	{
		byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
		byte[] bytes = await Decrypt(encryptedBytes);
		return Encoding.UTF8.GetString(bytes);
	}

	public async Task<byte[]> Decrypt(byte[] encryptedBytes)
	{
		using Aes aesAlgorithm = Aes.Create();
		aesAlgorithm.Key = AesKey;
		(byte[], byte[]) tuple = SeparateByteArray(encryptedBytes, 16);
		byte[] item = tuple.Item1;
		byte[] item2 = tuple.Item2;
		aesAlgorithm.IV = item;
		ICryptoTransform transform = aesAlgorithm.CreateDecryptor(aesAlgorithm.Key, aesAlgorithm.IV);
		using MemoryStream msDecrypt = new MemoryStream(item2);
		byte[] result;
		await using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, transform, CryptoStreamMode.Read))
		{
			using StreamReader srDecrypt = new StreamReader(csDecrypt);
			result = Convert.FromBase64String(await srDecrypt.ReadToEndAsync());
		}
		return result;
	}

	private static (byte[], byte[]) SeparateByteArray(byte[] byteArray, int firstPartLength)
	{
		int num = byteArray.Length - firstPartLength;
		byte[] array = new byte[firstPartLength];
		byte[] array2 = new byte[num];
		Buffer.BlockCopy(byteArray, 0, array, 0, firstPartLength);
		Buffer.BlockCopy(byteArray, firstPartLength, array2, 0, num);
		return (array, array2);
	}

	private static byte[] ConcatByteArrays(params byte[][] byteArrays)
	{
		int num = byteArrays.Sum((byte[] byteArray) => byteArray.Length);
		int num2 = 0;
		byte[] array = new byte[num];
		foreach (byte[] array2 in byteArrays)
		{
			Buffer.BlockCopy(array2, 0, array, num2, array2.Length);
			num2 += array2.Length;
		}
		return array;
	}
}
