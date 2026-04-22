using System;
using System.Text;
using UnityEngine;
using System.Security.Cryptography;

/// <summary>
/// Handles encryption and decryption of sensitive data
/// Uses AES encryption for all API calls and sensitive information
/// </summary>
public class EncryptionService : MonoBehaviour
{
    private static EncryptionService _instance;
    
    // AES encryption key (256-bit) - In production, this should be securely managed
    private static readonly string EncryptionKey = "QCDC_XR_APP_SECRET_KEY_2024_SECURE";
    private static readonly string EncryptionIV = "QCDC_XR_IV_2024";

    public static EncryptionService Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EncryptionService>();
                if (_instance == null)
                {
                    GameObject encryptionGO = new GameObject("EncryptionService");
                    _instance = encryptionGO.AddComponent<EncryptionService>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Encrypts data using AES encryption
    /// </summary>
    public string Encrypt(string plainText)
    {
        try
        {
            byte[] key = Encoding.UTF8.GetBytes(EncryptionKey.Substring(0, 32));
            byte[] iv = Encoding.UTF8.GetBytes(EncryptionIV.Substring(0, 16));

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (var sw = new System.IO.StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Encryption error: {ex.Message}");
            return plainText;
        }
    }

    /// <summary>
    /// Decrypts data using AES decryption
    /// </summary>
    public string Decrypt(string cipherText)
    {
        try
        {
            byte[] key = Encoding.UTF8.GetBytes(EncryptionKey.Substring(0, 32));
            byte[] iv = Encoding.UTF8.GetBytes(EncryptionIV.Substring(0, 16));
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var ms = new System.IO.MemoryStream(buffer))
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (var sr = new System.IO.StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Decryption error: {ex.Message}");
            return cipherText;
        }
    }

    /// <summary>
    /// Generates a hash of the data for verification
    /// </summary>
    public string GenerateHash(string data)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
