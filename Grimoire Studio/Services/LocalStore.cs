using Microsoft.JSInterop;

namespace Grimoire_Studio.Services;

/// <summary>Browser storage for local changes (IndexedDB) and the small helpers around it (localStorage, download).</summary>
public sealed class LocalStore(IJSRuntime js)
{
    /// <summary>The visitor's signature, shared by proposals of changes and by reports.</summary>
    public const string AuthorKey = "grimoire-studio.author";

    private Task<IJSObjectReference>? _module;

    private Task<IJSObjectReference> Module =>
        _module ??= js.InvokeAsync<IJSObjectReference>("import", "./js/localStore.js").AsTask();

    public async Task<string?> GetAsync(string key) => await (await Module).InvokeAsync<string?>("dbGet", key);

    /// <returns>false when the browser refused to store (private mode, quota).</returns>
    public async Task<bool> SetAsync(string key, string value) => await (await Module).InvokeAsync<bool>("dbSet", key, value);

    /// <summary>
    /// Value saved under <paramref name="key"/> in localStorage by an earlier version, moved to IndexedDB; null when
    /// there is none.
    /// </summary>
    public async Task<string?> MigrateFromLocalStorageAsync(string key)
    {
        var module = await Module;
        var json = await module.InvokeAsync<string?>("getItem", key);
        if (json is not null && await SetAsync(key, json))
        {
            await module.InvokeVoidAsync("removeItem", key);
        }

        return json;
    }

    /// <summary>Small per-browser setting (localStorage).</summary>
    public async Task<string?> GetSettingAsync(string key) => await (await Module).InvokeAsync<string?>("getItem", key);

    public async Task SetSettingAsync(string key, string value) => await (await Module).InvokeAsync<bool>("setItem", key, value);

    /// <summary>Value kept while browsing in this tab (sessionStorage); gone when the tab is closed.</summary>
    public async Task<string?> GetSessionAsync(string key) => await (await Module).InvokeAsync<string?>("sessionGet", key);

    /// <summary>Stores a session value; null removes it.</summary>
    public async Task SetSessionAsync(string key, string? value) => await (await Module).InvokeVoidAsync("sessionSet", key, value);

    public async Task RemoveSettingAsync(string key) => await (await Module).InvokeVoidAsync("removeItem", key);

    /// <summary>The current text of an input, also when the browser filled it in without an input event.</summary>
    public async Task<string> ReadValueAsync(Microsoft.AspNetCore.Components.ElementReference input) =>
        await (await Module).InvokeAsync<string>("valueOf", input);

    /// <summary>Browser, window size and theme, for a bug report (sent only when the visitor agrees).</summary>
    public async Task<string> TechnicalInfoAsync() => await (await Module).InvokeAsync<string>("technicalInfo");

    public async Task<string> ResizeImageAsync(string dataUrl, int maxSize) =>
        await (await Module).InvokeAsync<string>("resizeImage", dataUrl, maxSize);

    /// <summary>
    /// A picture from a web address (or a data URL) as a PNG data URL of at most <paramref name="maxSize"/> px; null when
    /// the browser cannot read it (the server does not allow it, not an image, no network).
    /// </summary>
    public async Task<string?> DownloadImageAsync(string url, int maxSize)
    {
        try
        {
            var module = await Module;
            return await module.InvokeAsync<string?>("fetchImage", url) is { } dataUrl
                ? await module.InvokeAsync<string>("resizeImage", dataUrl, maxSize)
                : null;
        }
        catch (JSException)
        {
            return null;
        }
    }

    /// <returns>false when the browser did not allow copying.</returns>
    public async Task<bool> CopyAsync(string text) => await (await Module).InvokeAsync<bool>("copyText", text);

    public async Task DownloadAsync(string fileName, string text) =>
        await (await Module).InvokeVoidAsync("downloadText", fileName, text);

    public async Task DownloadAsync(string fileName, byte[] content, string type) =>
        await (await Module).InvokeVoidAsync("downloadBytes", fileName, content, type);
}
