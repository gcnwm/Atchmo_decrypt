#nullable disable
using System.Security.Cryptography;

namespace Atchmo_decrypt;

public class SeekableAesStream : Stream
{
  private readonly Stream baseStream;
  private readonly AesManaged aes;
  private readonly ICryptoTransform encryptor;

  public SeekableAesStream(Stream baseStream, string password, byte[] salt)
  {
    this.baseStream = baseStream;
    using (PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(password, salt))
    {
      this.aes = new AesManaged();
      this.aes.KeySize = 128;
      this.aes.Mode = CipherMode.ECB;
      this.aes.Padding = PaddingMode.None;
      this.aes.Key = passwordDeriveBytes.GetBytes(this.aes.KeySize / 8);
      this.aes.IV = new byte[16];
      this.encryptor = this.aes.CreateEncryptor(this.aes.Key, this.aes.IV);
    }
  }

  private void Cipher(byte[] buffer, int offset, int count, long streamPos)
  {
    int length = this.aes.BlockSize / 8;
    long num = streamPos / (long)length + 1L;
    long index1 = streamPos % (long)length;
    byte[] outputBuffer = new byte[length];
    byte[] inputBuffer = new byte[length];
    bool flag = false;
    for (int index2 = offset; index2 < count; ++index2)
    {
      if (!flag || index1 % (long)length == 0L)
      {
        BitConverter.GetBytes(num).CopyTo((Array)inputBuffer, 0);
        this.encryptor.TransformBlock(inputBuffer, 0, inputBuffer.Length, outputBuffer, 0);
        if (flag)
          index1 = 0L;
        flag = true;
        ++num;
      }

      buffer[index2] ^= outputBuffer[index1];
      ++index1;
    }
  }

  public override bool CanRead => this.baseStream.CanRead;

  public override bool CanSeek => this.baseStream.CanSeek;

  public override bool CanWrite => this.baseStream.CanWrite;

  public override long Length => this.baseStream.Length;

  public override long Position
  {
    get => this.baseStream.Position;
    set => this.baseStream.Position = value;
  }

  public override void Flush() => this.baseStream.Flush();

  public override void SetLength(long value) => this.baseStream.SetLength(value);

  public override long Seek(long offset, SeekOrigin origin) => this.baseStream.Seek(offset, origin);

  public override int Read(byte[] buffer, int offset, int count)
  {
    long position = this.Position;
    int num = this.baseStream.Read(buffer, offset, count);
    this.Cipher(buffer, offset, count, position);
    return num;
  }

  public override void Write(byte[] buffer, int offset, int count)
  {
    this.Cipher(buffer, offset, count, this.Position);
    this.baseStream.Write(buffer, offset, count);
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing)
    {
      this.encryptor?.Dispose();
      this.aes?.Dispose();
      this.baseStream?.Dispose();
    }

    base.Dispose(disposing);
  }
}