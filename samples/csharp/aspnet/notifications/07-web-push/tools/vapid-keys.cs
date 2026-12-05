using System.Security.Cryptography;

// VAPID: пара ключів на кривій P-256, записана в base64url
using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
var p = key.ExportParameters(includePrivateParameters: true);

byte[] publicKey = [0x04, .. p.Q.X!, .. p.Q.Y!];   // нестиснена точка: 65 байтів

Console.WriteLine($"Vapid:PublicKey  {Base64Url(publicKey)}");
Console.WriteLine($"Vapid:PrivateKey {Base64Url(p.D!)}");

static string Base64Url(byte[] bytes) =>
    System.Buffers.Text.Base64Url.EncodeToString(bytes);
