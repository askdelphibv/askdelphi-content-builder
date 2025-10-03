using AskDelphi.Content.API;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder;

/// <summary>
/// Persistence module that stores data in the user's home directory under a hidden folder.
/// </summary>
/// <remarks>
/// This implementation is thread-safe on a per-key basis.
/// </remarks>
public class DefaultPersistenceHelper(IMemoryCache semaphoreCache) : IPersistenceHelper
{
    private static readonly string DataFolderName = ".askdelphi";

    private static string GetSafeFileName(string key)
    {
        // Use SHA256 to hash the key, ensuring a deterministic and safe filename
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(key));
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant() + ".txt";
    }

    private SemaphoreSlim GetSemaphoreForKey(string key)
    {
        var fileName = GetSafeFileName(key);
        return semaphoreCache.GetOrCreate(fileName, entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(10);
            return new SemaphoreSlim(1, 1);
        }) ?? throw new InvalidOperationException("Failed to create semaphore");
    }

    private static string GetPersistenceFolder()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return Path.Combine(home, DataFolderName);
    }

    public async Task<string?> GetText(string key)
    {
        var folder = GetPersistenceFolder();
        var file = Path.Combine(folder, GetSafeFileName(key));
        var semaphore = GetSemaphoreForKey(key);

        await semaphore.WaitAsync().ConfigureAwait(false);
        try
        {
            if (!File.Exists(file))
                return null;

            return await File.ReadAllTextAsync(file).ConfigureAwait(false);
        }
        finally
        {
            semaphore.Release();
        }
    }

    public async Task StoreText(string key, string? value)
    {
        var folder = GetPersistenceFolder();
        var file = Path.Combine(folder, GetSafeFileName(key));
        var semaphore = GetSemaphoreForKey(key);

        await semaphore.WaitAsync().ConfigureAwait(false);
        try
        {
            Directory.CreateDirectory(folder);
            await File.WriteAllTextAsync(file, value ?? string.Empty).ConfigureAwait(false);
        }
        finally
        {
            semaphore.Release();
        }
    }
}
