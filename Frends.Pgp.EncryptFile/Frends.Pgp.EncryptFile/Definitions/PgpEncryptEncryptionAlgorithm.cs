namespace Frends.Pgp.EncryptFile.Definitions;

/// <summary>
/// Enumeration of supported encryption algorithms for PGP encryption.
/// </summary>
public enum PgpEncryptEncryptionAlgorithm
{
    /// <summary>AES with 128-bit key; secure and widely used.</summary>
    Aes128,

    /// <summary>AES with 192-bit key; secure and widely used.</summary>
    Aes192,

    /// <summary>AES with 256-bit key; secure and widely used, recommended for highest security.</summary>
    Aes256,

    /// <summary>Camellia with 128-bit key; secure, alternative to AES.</summary>
    Camellia128,

    /// <summary>Camellia with 192-bit key; secure, alternative to AES.</summary>
    Camellia192,

    /// <summary>Camellia with 256-bit key; secure, alternative to AES.</summary>
    Camellia256,

    /// <summary>Twofish: symmetric cipher, secure, alternative to AES.</summary>
    Twofish,

    /// <summary>Blowfish: legacy symmetric cipher; legacy compatibility only.</summary>
    Blowfish,

    /// <summary>CAST5: legacy 64-bit-block cipher; legacy compatibility only.</summary>
    Cast5,

    /// <summary>DES: outdated and insecure; legacy compatibility only.</summary>
    Des,

    /// <summary>IDEA: legacy symmetric cipher; legacy compatibility only.</summary>
    Idea,

    /// <summary>Triple DES (3DES) cipher; legacy compatibility only.</summary>
    TripleDes,
}
