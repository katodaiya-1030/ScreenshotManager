# ScreenshotManager

スクリーンショット保存フォルダを監視して、設定に従って日付ごとのフォルダへ自動で振り分ける Windows 向けアプリです。  
`.NET 10` で動作するコンソールアプリとして実装しています。

## 機能

- スクリーンショット保存フォルダを監視して自動で振り分ける
- 保存先ルートフォルダを設定ファイルで変更できる
- 日付ごとのフォルダ名フォーマットを設定できる
- 保存ファイル名のフォーマットを設定できる
- ログ出力先フォルダを設定ファイルで変更できる
- ファイルの書き込み完了を待ってから移動する
- 既存ファイルと衝突した場合は連番を付けて保存する
- 処理状況をコンソールとログファイルに逐次出力する
- エラー発生時に原因を表示する

## 動作環境

- Windows
- `.NET 10`

## プロジェクト構成

- `ScreenshotManager/Program.cs`
  - 監視処理、ファイル移動処理、起動ログ出力を行う
- `ScreenshotManager/AppConfig.cs`
  - 実行時設定の読み込みと検証を行う
- `ScreenshotManager/Logger.cs`
  - コンソールとログファイルへの出力を行う
- `ScreenshotManager/PathHelper.cs`
  - ファイル名・フォルダ名の整形と重複回避を行う
- `ScreenshotManager/appsettings.json`
  - 実行時の設定を記述する
- `ScreenshotManager/ScreenshotManager.csproj`
  - プロジェクト設定

## 設定ファイル

`ScreenshotManager/appsettings.json` を編集してください。

    {
      "SourceFolder": "C:\\Users\\katsu\\Pictures\\Screenshots",
      "DestinationRootFolder": "C:\\Users\\katsu\\Pictures\\ScreenshotSorted",
      "LogFolderPath": "C:\\Users\\katsu\\source\\repos\\ScreenshotManager\\logs",
      "FolderNameFormat": "yyyy-MM-dd",
      "FileNameFormat": "yyyyMMdd_HHmmss",
      "RetryCount": 20,
      "RetryDelayMilliseconds": 250,
      "SupportedExtensions": [ ".png", ".jpg", ".jpeg" ]
    }

### 設定項目

- `SourceFolder`
  - スクリーンショットが保存される元フォルダ
- `DestinationRootFolder`
  - 振り分け後の保存先ルートフォルダ
- `LogFolderPath`
  - ログファイルを保存するフォルダ
- `FolderNameFormat`
  - 日付フォルダ名の書式
  - `DateTime.ToString()` の形式で指定します
  - 例: `yyyy-MM-dd`
- `FileNameFormat`
  - 保存ファイル名の書式
  - `DateTime.ToString()` の形式で指定します
  - 例: `yyyyMMdd_HHmmss`
- `RetryCount`
  - ファイルが書き込み中だった場合に再試行する回数
- `RetryDelayMilliseconds`
  - 再試行時の待機時間
- `SupportedExtensions`
  - 対象にする拡張子
  - 既定値は `.png`、`.jpg`、`.jpeg`

## 起動方法

1. アプリを起動します。(タスクスケジューラなどで自動起動することも可能です)
2. スクリーンショットを保存します。
3. 対象ファイルが検出されると、設定に従って保存先へ移動されます。

## 振り分けルール

このアプリは以下の流れで処理します。

1. `SourceFolder` を監視する
2. 画像ファイルを検出する
3. ファイルが書き込み中でないか確認する
4. 最終更新日時を基にフォルダ名を作成する
5. `DestinationRootFolder` 配下に移動する
6. 同名ファイルがある場合は ` (1)` のように連番を付ける

## ログ出力

実行中はコンソールとログファイルに以下のようなログを出力します。

- 起動情報
- 設定読み込み
- 監視開始
- ファイル検出
- 書き込み完了待ち
- 移動完了
- エラー内容
    
### ログ例

    2026-07-14 21:55:01.123 [INFO] ScreenshotManager を起動しました。
    2026-07-14 21:55:01.124 [INFO] 設定を読み込みました。
    2026-07-14 21:55:01.125 [INFO] 監視対象: C:\Users\katsu\Pictures\Screenshots
    2026-07-14 21:55:01.126 [INFO] 保存先: C:\Users\katsu\Pictures\ScreenshotSorted
    2026-07-14 21:55:01.127 [INFO] ログ出力先: C:\Users\katsu\source\repos\ScreenshotManager\logs
    2026-07-14 21:55:01.128 [INFO] 監視を開始します。
    2026-07-14 21:55:12.345 [INFO] 検出: C:\Users\katsu\Pictures\Screenshots\Screenshot 2026-07-14 215512.png
    2026-07-14 21:55:12.678 [INFO] 移動: C:\Users\katsu\Pictures\Screenshots\Screenshot 2026-07-14 215512.png -> C:\Users\katsu\Pictures\ScreenshotSorted\2026-07-14\20260714_215512.png

## 注意事項

- Windows 専用です
- `appsettings.json` が存在しない場合は、コード内の既定値で動作します
- `FileNameFormat` は `DateTime.ToString()` の書式として解釈されます
- 既存ファイル名と衝突した場合は、連番を付けて保存します
- `LogFolderPath` はログファイル保存先フォルダとして扱われます

## トラブルシュート

### スクリーンショットが移動されない

- `SourceFolder` が正しいか確認してください
- 対象拡張子が `SupportedExtensions` に含まれているか確認してください
- スクリーンショット保存直後で、まだファイル書き込み中の可能性があります

### 保存先に書き込めない

- `DestinationRootFolder` に対する書き込み権限を確認してください
- 保存先フォルダが存在するか確認してください
- 別アプリが同じファイルを使用していないか確認してください

### ログファイルが出力されない

- `LogFolderPath` が正しいか確認してください
- ログフォルダに書き込み権限があるか確認してください
- `appsettings.json` の設定内容を確認してください

### 名前が想定通りにならない

- `FolderNameFormat` と `FileNameFormat` の書式を確認してください
- `DateTime.ToString()` として有効な書式を指定してください

## 今後の改善候補

- テストコード追加
- トレイ常駐化
- UI付きアプリ化
- 配布方法の整理
- ログレベルの拡張

## ライセンス

必要に応じて追加してください。