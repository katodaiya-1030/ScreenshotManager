using System.Text.Json;

internal sealed class AppConfig
{
    public string SourceFolder { get; init; } = @"C:\Users\katsu\Pictures\Screenshots";
    public string DestinationRootFolder { get; init; } = @"C:\Users\katsu\Pictures\ScreenshotSorted";
    public string LogFolderPath { get; init; } = Path.Combine(AppContext.BaseDirectory, "logs");
    public string FolderNameFormat { get; init; } = "yyyy-MM-dd";
    public string FileNameFormat { get; init; } = "yyyyMMdd_HHmmss";
    public int RetryCount { get; init; } = 20;
    public int RetryDelayMilliseconds { get; init; } = 250;
    public string[] SupportedExtensions { get; init; } = [".png", ".jpg", ".jpeg"];

    public static AppConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            return new AppConfig();
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new AppConfig();
    }

    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(SourceFolder))
        {
            errors.Add("SourceFolder が空です。");
        }
        else if (!Directory.Exists(SourceFolder))
        {
            errors.Add($"SourceFolder が存在しません: {SourceFolder}");
        }

        if (string.IsNullOrWhiteSpace(DestinationRootFolder))
        {
            errors.Add("DestinationRootFolder が空です。");
        }
        else if (!CanCreateDirectory(DestinationRootFolder, out var destinationError))
        {
            errors.Add(destinationError);
        }

        if (string.IsNullOrWhiteSpace(LogFolderPath))
        {
            errors.Add("LogFolderPath が空です。");
        }
        else if (!CanCreateDirectory(LogFolderPath, out var logError))
        {
            errors.Add(logError);
        }

        if (string.IsNullOrWhiteSpace(FolderNameFormat))
        {
            errors.Add("FolderNameFormat が空です。");
        }
        else if (!IsValidDateTimeFormat(FolderNameFormat))
        {
            errors.Add($"FolderNameFormat が無効です: {FolderNameFormat}");
        }

        if (string.IsNullOrWhiteSpace(FileNameFormat))
        {
            errors.Add("FileNameFormat が空です。");
        }
        else if (!IsValidDateTimeFormat(FileNameFormat))
        {
            errors.Add($"FileNameFormat が無効です: {FileNameFormat}");
        }

        if (RetryCount <= 0)
        {
            errors.Add("RetryCount は 1 以上である必要があります。");
        }

        if (RetryDelayMilliseconds < 0)
        {
            errors.Add("RetryDelayMilliseconds は 0 以上である必要があります。");
        }

        if (SupportedExtensions is null || SupportedExtensions.Length == 0)
        {
            errors.Add("SupportedExtensions が空です。");
        }
        else
        {
            foreach (var extension in SupportedExtensions)
            {
                if (string.IsNullOrWhiteSpace(extension))
                {
                    errors.Add("SupportedExtensions に空の値があります。");
                    continue;
                }

                if (!extension.StartsWith('.'))
                {
                    errors.Add($"SupportedExtensions は '.' で始める必要があります: {extension}");
                }
            }
        }

        return errors;
    }

    private static bool CanCreateDirectory(string path, out string error)
    {
        try
        {
            Directory.CreateDirectory(path);
            error = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            error = $"ディレクトリを作成できません: {path} ({ex.Message})";
            return false;
        }
    }

    private static bool IsValidDateTimeFormat(string format)
    {
        try
        {
            _ = DateTime.Now.ToString(format);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
