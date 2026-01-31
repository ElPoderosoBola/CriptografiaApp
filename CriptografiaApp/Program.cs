using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace CriptografiaApp;

internal class Program
{
    internal const int SaltSize = 16;

    static void Main(string[] args)
    {
        MostrarMenu();
    }

    private static void MostrarMenu()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("===== Menú Criptografía =====");
            Console.WriteLine("1. Calcular hash de fichero (SHA-256)");
            Console.WriteLine("2. Verificar hash de fichero");
            Console.WriteLine("3. Cifrar fichero (AES, contraseña)");
            Console.WriteLine("4. Descifrar fichero (AES, contraseña)");
            Console.WriteLine("5. Generar claves RSA (2048)");
            Console.WriteLine("6. Cifrar fichero (RSA híbrido)");
            Console.WriteLine("7. Descifrar fichero (RSA híbrido)");
            Console.WriteLine("8. Crear configuración cifrada (JSON)");
            Console.WriteLine("9. Ejecutar operación desde configuración cifrada");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            string? opcion = Console.ReadLine();
            Console.WriteLine();

            switch (opcion)
            {
                case "1":
                    Ejecutar(HashArchivo);
                    break;
                case "2":
                    Ejecutar(VerificarHashArchivo);
                    break;
                case "3":
                    Ejecutar(CifrarSimetrico);
                    break;
                case "4":
                    Ejecutar(DescifrarSimetrico);
                    break;
                case "5":
                    Ejecutar(GenerarClavesRsa);
                    break;
                case "6":
                    Ejecutar(CifrarAsimetrico);
                    break;
                case "7":
                    Ejecutar(DescifrarAsimetrico);
                    break;
                case "8":
                    Ejecutar(CrearConfigCifrada);
                    break;
                case "9":
                    Ejecutar(EjecutarDesdeConfig);
                    break;
                case "0":
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida");
                    Pausa();
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Pausa();
    }

    private static void Pausa()
    {
        Console.WriteLine("Pulsa ENTER para continuar...");
        Console.ReadLine();
    }

    private static void HashArchivo()
    {
        Console.Write("Ruta del fichero: ");
        string? ruta = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
        {
            Console.WriteLine("El fichero no existe");
            return;
        }

        string hash = HashHelper.CalcularSha256(ruta);
        Console.WriteLine($"Hash SHA-256: {hash}");
    }

    private static void VerificarHashArchivo()
    {
        Console.Write("Ruta del fichero: ");
        string? ruta = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
        {
            Console.WriteLine("El fichero no existe");
            return;
        }

        Console.Write("Hash esperado (hexadecimal): ");
        string? esperado = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(esperado))
        {
            Console.WriteLine("Hash esperado vacío");
            return;
        }

        string hash = HashHelper.CalcularSha256(ruta);
        if (hash.Equals(esperado.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("El hash coincide");
        }
        else
        {
            Console.WriteLine("El hash NO coincide");
            Console.WriteLine($"Calculado: {hash}");
        }
    }

    private static void CifrarSimetrico()
    {
        Console.Write("Ruta del fichero a cifrar: ");
        string? entrada = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(entrada) || !File.Exists(entrada))
        {
            Console.WriteLine("El fichero no existe");
            return;
        }

        Console.Write("Ruta de salida (ej: fichero.enc): ");
        string? salida = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(salida))
        {
            Console.WriteLine("Ruta de salida vacía");
            return;
        }

        Console.Write("Contraseña: ");
        string password = Console.ReadLine() ?? string.Empty;

        CryptoSimetrico.CifrarArchivo(entrada, salida, password);
        Console.WriteLine("Fichero cifrado con AES");
    }

    private static void DescifrarSimetrico()
    {
        Console.Write("Ruta del fichero cifrado: ");
        string? entrada = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(entrada) || !File.Exists(entrada))
        {
            Console.WriteLine("El fichero no existe");
            return;
        }

        Console.Write("Ruta de salida: ");
        string? salida = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(salida))
        {
            Console.WriteLine("Ruta de salida vacía");
            return;
        }

        Console.Write("Contraseña: ");
        string password = Console.ReadLine() ?? string.Empty;

        CryptoSimetrico.DescifrarArchivo(entrada, salida, password);
        Console.WriteLine("Fichero descifrado");
    }

    private static void GenerarClavesRsa()
    {
        Console.Write("Ruta para la clave pública (ej: clave_publica.pem): ");
        string? pub = Console.ReadLine();
        Console.Write("Ruta para la clave privada (ej: clave_privada.pem): ");
        string? priv = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(pub) || string.IsNullOrWhiteSpace(priv))
        {
            Console.WriteLine("Rutas no válidas");
            return;
        }

        CryptoAsimetrico.GenerarClaves(pub, priv);
        Console.WriteLine("Claves RSA generadas");
    }

    private static void CifrarAsimetrico()
    {
        Console.Write("Ruta del fichero a cifrar: ");
        string? entrada = Console.ReadLine();
        Console.Write("Ruta de salida (ej: fichero.rsa): ");
        string? salida = Console.ReadLine();
        Console.Write("Ruta de la clave pública: ");
        string? pub = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(entrada) || !File.Exists(entrada) ||
            string.IsNullOrWhiteSpace(salida) || string.IsNullOrWhiteSpace(pub) || !File.Exists(pub))
        {
            Console.WriteLine("Datos no válidos");
            return;
        }

        CryptoAsimetrico.CifrarArchivo(entrada, salida, pub);
        Console.WriteLine("Fichero cifrado con RSA (híbrido)");
    }

    private static void DescifrarAsimetrico()
    {
        Console.Write("Ruta del fichero cifrado: ");
        string? entrada = Console.ReadLine();
        Console.Write("Ruta de salida: ");
        string? salida = Console.ReadLine();
        Console.Write("Ruta de la clave privada: ");
        string? priv = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(entrada) || !File.Exists(entrada) ||
            string.IsNullOrWhiteSpace(salida) || string.IsNullOrWhiteSpace(priv) || !File.Exists(priv))
        {
            Console.WriteLine("Datos no válidos");
            return;
        }

        CryptoAsimetrico.DescifrarArchivo(entrada, salida, priv);
        Console.WriteLine("Fichero descifrado con RSA (híbrido)");
    }

    private static void CrearConfigCifrada()
    {
        ConfigData data = new ConfigData();
        Console.WriteLine("Rellena los campos que necesites. Deja vacío lo que no aplique.");
        Console.Write("Operación (hash, verifyhash, symenc, symdec, asymenc, asymdec): ");
        data.Operation = Console.ReadLine();
        Console.Write("InputPath: ");
        data.InputPath = Console.ReadLine();
        Console.Write("OutputPath: ");
        data.OutputPath = Console.ReadLine();
        Console.Write("ExpectedHash (para verifyhash): ");
        data.ExpectedHash = Console.ReadLine();
        Console.Write("Password (para simétrico): ");
        data.Password = Console.ReadLine();
        Console.Write("PublicKeyPath (para cifrado asimétrico): ");
        data.PublicKeyPath = Console.ReadLine();
        Console.Write("PrivateKeyPath (para descifrado asimétrico): ");
        data.PrivateKeyPath = Console.ReadLine();

        Console.Write("Ruta de salida para la configuración cifrada (ej: config.enc): ");
        string? salida = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(salida))
        {
            Console.WriteLine("Ruta vacía");
            return;
        }

        Console.Write("Contraseña para cifrar la configuración: ");
        string password = Console.ReadLine() ?? string.Empty;

        ConfigManager.GuardarConfigCifrada(data, salida, password);
        Console.WriteLine("Configuración cifrada guardada");
    }

    private static void EjecutarDesdeConfig()
    {
        Console.Write("Ruta del fichero de configuración cifrado: ");
        string? ruta = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
        {
            Console.WriteLine("No se encontró el fichero de configuración");
            return;
        }

        Console.Write("Contraseña para descifrar la configuración: ");
        string password = Console.ReadLine() ?? string.Empty;

        ConfigData? data = ConfigManager.LeerConfigCifrada(ruta, password);
        if (data == null)
        {
            Console.WriteLine("No se pudo leer la configuración");
            return;
        }

        Console.WriteLine($"Operación: {data.Operation}");

        switch (data.Operation?.ToLowerInvariant())
        {
            case "hash":
                if (ValidarRuta(data.InputPath))
                {
                    string hash = HashHelper.CalcularSha256(data.InputPath!);
                    Console.WriteLine($"Hash: {hash}");
                }
                break;
            case "verifyhash":
                if (ValidarRuta(data.InputPath) && !string.IsNullOrWhiteSpace(data.ExpectedHash))
                {
                    string hash = HashHelper.CalcularSha256(data.InputPath!);
                    bool ok = hash.Equals(data.ExpectedHash, StringComparison.OrdinalIgnoreCase);
                    Console.WriteLine(ok ? "El hash coincide" : $"No coincide. Calculado: {hash}");
                }
                else
                {
                    Console.WriteLine("Faltan datos: InputPath o ExpectedHash");
                }
                break;
            case "symenc":
                if (ValidarRuta(data.InputPath) && !string.IsNullOrWhiteSpace(data.OutputPath))
                {
                    string pwd = data.Password ?? string.Empty;
                    CryptoSimetrico.CifrarArchivo(data.InputPath!, data.OutputPath!, pwd);
                    Console.WriteLine("Cifrado simétrico completado");
                }
                else
                {
                    Console.WriteLine("Faltan datos: InputPath o OutputPath");
                }
                break;
            case "symdec":
                if (ValidarRuta(data.InputPath) && !string.IsNullOrWhiteSpace(data.OutputPath))
                {
                    string pwd = data.Password ?? string.Empty;
                    CryptoSimetrico.DescifrarArchivo(data.InputPath!, data.OutputPath!, pwd);
                    Console.WriteLine("Descifrado simétrico completado");
                }
                else
                {
                    Console.WriteLine("Faltan datos: InputPath o OutputPath");
                }
                break;
            case "asymenc":
                if (ValidarRuta(data.InputPath) && !string.IsNullOrWhiteSpace(data.OutputPath) && ValidarRuta(data.PublicKeyPath))
                {
                    CryptoAsimetrico.CifrarArchivo(data.InputPath!, data.OutputPath!, data.PublicKeyPath!);
                    Console.WriteLine("Cifrado asimétrico completado");
                }
                else
                {
                    Console.WriteLine("Faltan datos: InputPath, OutputPath o PublicKeyPath");
                }
                break;
            case "asymdec":
                if (ValidarRuta(data.InputPath) && !string.IsNullOrWhiteSpace(data.OutputPath) && ValidarRuta(data.PrivateKeyPath))
                {
                    CryptoAsimetrico.DescifrarArchivo(data.InputPath!, data.OutputPath!, data.PrivateKeyPath!);
                    Console.WriteLine("Descifrado asimétrico completado");
                }
                else
                {
                    Console.WriteLine("Faltan datos: InputPath, OutputPath o PrivateKeyPath");
                }
                break;
            default:
                Console.WriteLine("Operación no reconocida en la configuración");
                break;
        }
    }

    private static bool ValidarRuta(string? ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            Console.WriteLine("Ruta vacía");
            return false;
        }

        if (!File.Exists(ruta))
        {
            Console.WriteLine($"No existe: {ruta}");
            return false;
        }

        return true;
    }
}

internal static class HashHelper
{
    public static string CalcularSha256(string ruta)
    {
        using FileStream stream = File.OpenRead(ruta);
        using SHA256 sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(stream);
        return BytesAHex(hash);
    }

    private static string BytesAHex(byte[] datos)
    {
        StringBuilder sb = new StringBuilder();
        foreach (byte b in datos)
        {
            sb.Append(b.ToString("x2"));
        }

        return sb.ToString();
    }
}

internal static class CryptoSimetrico
{
    public static void CifrarArchivo(string inputPath, string outputPath, string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(Program.SaltSize);

        using Aes aes = Aes.Create();
        using Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        aes.Key = kdf.GetBytes(32);
        aes.IV = RandomNumberGenerator.GetBytes(16);

        using FileStream salida = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        salida.Write(salt);
        salida.Write(aes.IV);

        using CryptoStream cryptoStream = new CryptoStream(salida, aes.CreateEncryptor(), CryptoStreamMode.Write);
        using FileStream entrada = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        entrada.CopyTo(cryptoStream);
    }

    public static void DescifrarArchivo(string inputPath, string outputPath, string password)
    {
        using FileStream entrada = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        byte[] salt = new byte[Program.SaltSize];
        byte[] iv = new byte[16];

        int leidosSalt = entrada.Read(salt, 0, salt.Length);
        int leidosIv = entrada.Read(iv, 0, iv.Length);
        if (leidosSalt != salt.Length || leidosIv != iv.Length)
        {
            throw new InvalidDataException("Cabecera del fichero cifrado no válida");
        }

        using Aes aes = Aes.Create();
        using Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        aes.Key = kdf.GetBytes(32);
        aes.IV = iv;

        using CryptoStream cryptoStream = new CryptoStream(entrada, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using FileStream salida = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        cryptoStream.CopyTo(salida);
    }
}

internal static class CryptoAsimetrico
{
    public static void GenerarClaves(string publicPath, string privatePath)
    {
        using RSA rsa = RSA.Create(2048);
        string pub = rsa.ExportRSAPublicKeyPem();
        string priv = rsa.ExportRSAPrivateKeyPem();
        File.WriteAllText(publicPath, pub);
        File.WriteAllText(privatePath, priv);
    }

    public static void CifrarArchivo(string inputPath, string outputPath, string publicKeyPath)
    {
        using RSA rsa = RSA.Create();
        string pubPem = File.ReadAllText(publicKeyPath);
        rsa.ImportFromPem(pubPem);

        byte[] claveAes = RandomNumberGenerator.GetBytes(32);
        byte[] iv = RandomNumberGenerator.GetBytes(16);

        byte[] claveCifrada = rsa.Encrypt(claveAes, RSAEncryptionPadding.OaepSHA256);
        byte[] ivCifrado = rsa.Encrypt(iv, RSAEncryptionPadding.OaepSHA256);

        using FileStream salida = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        EscribirBloque(salida, claveCifrada);
        EscribirBloque(salida, ivCifrado);

        using Aes aes = Aes.Create();
        aes.Key = claveAes;
        aes.IV = iv;

        using CryptoStream cryptoStream = new CryptoStream(salida, aes.CreateEncryptor(), CryptoStreamMode.Write);
        using FileStream entrada = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        entrada.CopyTo(cryptoStream);
    }

    public static void DescifrarArchivo(string inputPath, string outputPath, string privateKeyPath)
    {
        using RSA rsa = RSA.Create();
        string privPem = File.ReadAllText(privateKeyPath);
        rsa.ImportFromPem(privPem);

        using FileStream entrada = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        byte[] claveCifrada = LeerBloque(entrada);
        byte[] ivCifrado = LeerBloque(entrada);

        byte[] claveAes = rsa.Decrypt(claveCifrada, RSAEncryptionPadding.OaepSHA256);
        byte[] iv = rsa.Decrypt(ivCifrado, RSAEncryptionPadding.OaepSHA256);

        using Aes aes = Aes.Create();
        aes.Key = claveAes;
        aes.IV = iv;

        using CryptoStream cryptoStream = new CryptoStream(entrada, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using FileStream salida = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        cryptoStream.CopyTo(salida);
    }

    private static void EscribirBloque(Stream stream, byte[] datos)
    {
        byte[] longitud = BitConverter.GetBytes(datos.Length);
        stream.Write(longitud);
        stream.Write(datos);
    }

    private static byte[] LeerBloque(Stream stream)
    {
        byte[] bufferLongitud = new byte[sizeof(int)];
        int leidos = stream.Read(bufferLongitud, 0, bufferLongitud.Length);
        if (leidos != bufferLongitud.Length)
        {
            throw new InvalidDataException("No se pudo leer la longitud del bloque");
        }

        int longitud = BitConverter.ToInt32(bufferLongitud, 0);
        byte[] datos = new byte[longitud];
        int total = stream.Read(datos, 0, datos.Length);
        if (total != datos.Length)
        {
            throw new InvalidDataException("No se pudo leer el bloque completo");
        }

        return datos;
    }
}

internal class ConfigData
{
    public string? Operation { get; set; }
    public string? InputPath { get; set; }
    public string? OutputPath { get; set; }
    public string? ExpectedHash { get; set; }
    public string? Password { get; set; }
    public string? PublicKeyPath { get; set; }
    public string? PrivateKeyPath { get; set; }
}

internal static class ConfigManager
{
    public static void GuardarConfigCifrada(ConfigData data, string outputPath, string password)
    {
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        byte[] salt = RandomNumberGenerator.GetBytes(Program.SaltSize);

        using Aes aes = Aes.Create();
        using Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        aes.Key = kdf.GetBytes(32);
        aes.IV = RandomNumberGenerator.GetBytes(16);

        using FileStream salida = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        salida.Write(salt);
        salida.Write(aes.IV);

        using CryptoStream cryptoStream = new CryptoStream(salida, aes.CreateEncryptor(), CryptoStreamMode.Write);
        byte[] datos = Encoding.UTF8.GetBytes(json);
        cryptoStream.Write(datos);
    }

    public static ConfigData? LeerConfigCifrada(string inputPath, string password)
    {
        using FileStream entrada = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        byte[] salt = new byte[Program.SaltSize];
        byte[] iv = new byte[16];

        int leidosSalt = entrada.Read(salt, 0, salt.Length);
        int leidosIv = entrada.Read(iv, 0, iv.Length);
        if (leidosSalt != salt.Length || leidosIv != iv.Length)
        {
            Console.WriteLine("Cabecera de config no válida");
            return null;
        }

        using Aes aes = Aes.Create();
        using Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        aes.Key = kdf.GetBytes(32);
        aes.IV = iv;

        using CryptoStream cryptoStream = new CryptoStream(entrada, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using MemoryStream ms = new MemoryStream();
        cryptoStream.CopyTo(ms);
        string json = Encoding.UTF8.GetString(ms.ToArray());

        return JsonSerializer.Deserialize<ConfigData>(json);
    }
}
