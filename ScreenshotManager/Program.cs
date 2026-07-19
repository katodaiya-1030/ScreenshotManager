internal static class Program
{
    private static async Task Main()
    {
        var config = AppConfig.Load(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

        var validationErrors = config.Validate();
        if (validationErrors.Count > 0)
        {
            foreach (var error in validationErrors)
            {
                Console.Error.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [ERROR] {error}");
            }

            return;
        }

        using var logger = new Logger(config.LogFolderPath);

        try
        {
            logger.Info("ScreenshotManager を起動しました。");
            logger.Info("設定を読み込みました。");
            logger.Info($"監視対象: {config.SourceFolder}");
            logger.Info($"保存先: {config.DestinationRootFolder}");
            logger.Info($"ログ出力先: {config.LogFolderPath}");

            if (!Directory.Exists(config.SourceFolder))
            {
                logger.Error($"スクリーンショットフォルダが見つかりません: {config.SourceFolder}");
                return;
            }

            Directory.CreateDirectory(config.DestinationRootFolder);

            using var watcher = new FileSystemWatcher(config.SourceFolder)
            {
                Filter = "*.*",
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
                EnableRaisingEvents = true
            };

            watcher.Created += async (_, e) =>
            {
                try
                {
                    await ProcessFileAsync(e.FullPath, config, logger).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    logger.Error($"ファイル処理中にエラーが発生しました: {e.FullPath}", ex);
                }
            };

            logger.Info("監視を開始します。");
            logger.Info("終了するには Enter を押してください。");
            await Task.Run(Console.ReadLine).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.Error("致命的なエラーが発生しました。", ex);
        }
    }

    private static async Task ProcessFileAsync(string sourcePath, AppConfig config, Logger logger)
    {
        var extension = Path.GetExtension(sourcePath);
        if (!config.SupportedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            logger.Warn($"対象外の拡張子のためスキップしました: {sourcePath}");
            return;
        }

        logger.Info($"検出: {sourcePath}");

        await WaitForFileReadyAsync(sourcePath, config.RetryCount, config.RetryDelayMilliseconds, logger).ConfigureAwait(false);

        var lastWriteTime = File.GetLastWriteTime(sourcePath);
        var folderName = lastWriteTime.ToString(config.FolderNameFormat);
        folderName = PathHelper.SanitizePathSegment(folderName);

        var destinationFolder = Path.Combine(config.DestinationRootFolder, folderName);
        Directory.CreateDirectory(destinationFolder);

        var baseName = lastWriteTime.ToString(config.FileNameFormat);
        baseName = PathHelper.SanitizePathSegment(baseName);

        var destinationPath = PathHelper.GetUniquePath(Path.Combine(destinationFolder, baseName + extension));
        File.Move(sourcePath, destinationPath);

        logger.Info($"移動: {sourcePath} -> {destinationPath}");
    }

    private static async Task WaitForFileReadyAsync(string path, int retryCount, int delayMilliseconds, Logger logger)
    {
        long? previousSize = null;

        for (var i = 1; i <= retryCount; i++)
        {
            try
            {
                var currentInfo = new FileInfo(path);
                if (!currentInfo.Exists)
                {
                    logger.Warn($"ファイル未作成のため待機: {Path.GetFileName(path)} ({i}/{retryCount})");
                }
                else
                {
                    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
                    var currentSize = currentInfo.Length;

                    if (previousSize.HasValue && previousSize.Value == currentSize)
                    {
                        return;
                    }

                    previousSize = currentSize;
                    logger.Warn($"書き込み完了待ち: {Path.GetFileName(path)} サイズ={currentSize} ({i}/{retryCount})");
                }
            }
            catch (IOException)
            {
                logger.Warn($"アクセス待ち: {Path.GetFileName(path)} ({i}/{retryCount})");
            }
            catch (UnauthorizedAccessException)
            {
                logger.Warn($"アクセス待ち: {Path.GetFileName(path)} ({i}/{retryCount})");
            }

            await Task.Delay(delayMilliseconds).ConfigureAwait(false);
        }

        throw new IOException($"ファイルを読み込めませんでした: {path}");
    }
}
