using System.Collections.Generic;

namespace YoutubeDownloader.Localization;

public partial class LocalizationManager
{
    private static readonly IReadOnlyDictionary<string, string> JapaneseLocalization =
        new Dictionary<string, string>
        {
            // Dashboard
            [nameof(QueryPlaceholderText)] = "URL または検索語句",
            [nameof(QueryTooltip)] =
                "有効な YouTube の URL または ID を入力してください。キーワードで検索するには、先頭に疑問符 (?) を付けてください。",
            [nameof(ProcessQueryTooltip)] = "検索・取得 (Enter)",
            [nameof(AuthTooltip)] = "認証",
            [nameof(SettingsTooltip)] = "設定",
            [nameof(DashboardPlaceholder)] = """
                **URL** を貼り付けるか、**検索語句** を入力してダウンロードを開始
                **Shift+Enter** で複数の項目を追加
                """,
            [nameof(DownloadsFileColumnHeader)] = "ファイル",
            [nameof(DownloadsStatusColumnHeader)] = "状態",
            [nameof(ContextMenuRemoveSuccessful)] = "完了したダウンロードを一覧から削除",
            [nameof(ContextMenuRemoveInactive)] = "実行中でないダウンロードを一覧から削除",
            [nameof(ContextMenuRestartFailed)] = "失敗したダウンロードを再試行",
            [nameof(ContextMenuCancelAll)] = "すべてのダウンロードをキャンセル",
            [nameof(DownloadStatusEnqueued)] = "待機中…",
            [nameof(DownloadStatusCompleted)] = "完了",
            [nameof(DownloadStatusCanceled)] = "キャンセル済み",
            [nameof(DownloadStatusFailed)] = "失敗",
            [nameof(ClickToCopyErrorTooltip)] = "クリックしてエラーメッセージをコピー",
            [nameof(ShowFileTooltip)] = "ファイルを表示",
            [nameof(PlayTooltip)] = "再生",
            [nameof(CancelDownloadTooltip)] = "ダウンロードをキャンセル",
            [nameof(RestartDownloadTooltip)] = "ダウンロードを再試行",
            // Settings
            [nameof(SettingsTitle)] = "設定",
            [nameof(ThemeLabel)] = "テーマ",
            [nameof(ThemeTooltip)] = "画面表示のテーマ",
            [nameof(LanguageLabel)] = "言語",
            [nameof(LanguageTooltip)] = "ユーザーインターフェースの表示言語",
            [nameof(AutoUpdateLabel)] = "自動更新",
            [nameof(AutoUpdateTooltip)] = """
                起動するたびに自動更新を実行します。
                **警告:** 最新の YouTube との互換性を維持するため、この設定を有効にしておくことを推奨します。
                """,
            [nameof(PersistAuthLabel)] = "認証情報の保持",
            [nameof(PersistAuthTooltip)] = """
                セッション間で認証情報を保持するため、認証 Cookie をファイルに保存します。
                **警告:** Cookie は暗号化して保存されますが、システムにアクセスできる攻撃者によって復元される可能性があります。
                """,
            [nameof(InjectAltLanguagesLabel)] = "別言語の音声を収録",
            [nameof(InjectAltLanguagesTooltip)] =
                "利用可能な別言語の音声トラックをダウンロードしたファイルに収録します。",
            [nameof(InjectSubtitlesLabel)] = "字幕を収録",
            [nameof(InjectSubtitlesTooltip)] =
                "利用可能な字幕をダウンロードしたファイルに収録します。",
            [nameof(InjectTagsLabel)] = "メディアタグを付与",
            [nameof(InjectTagsTooltip)] =
                "利用可能なメディアタグをダウンロードしたファイルに付与します。",
            [nameof(SkipExistingFilesLabel)] = "既存ファイルをスキップ",
            [nameof(SkipExistingFilesTooltip)] =
                "複数の動画をダウンロードする際、出力先に一致するファイルが存在する動画をスキップします。",
            [nameof(FileNameTemplateLabel)] = "ファイル名テンプレート",
            [nameof(FileNameTemplateTooltip)] = """
                ダウンロードした動画のファイル名を生成するためのテンプレートです。

                使用可能なトークン:
                **$num** — 一覧内の動画の位置 (該当する場合)
                **$id** — 動画 ID
                **$title** — 動画タイトル
                **$author** — 投稿者
                """,
            [nameof(ParallelLimitLabel)] = "同時ダウンロード数",
            [nameof(ParallelLimitTooltip)] = "同時に実行するダウンロードの最大数",
            [nameof(FFmpegPathLabel)] = "FFmpeg のパス",
            [nameof(FFmpegPathTooltip)] = "FFmpeg 実行ファイルのパス。空欄の場合は自動検出します。",
            [nameof(FFmpegPathPlaceholderText)] = "自動検出",
            [nameof(FFmpegPathResetTooltip)] = "自動検出に戻す",
            [nameof(FFmpegPathBrowseTooltip)] = "FFmpeg 実行ファイルを参照",
            // Auth Setup
            [nameof(AuthenticationTitle)] = "認証",
            [nameof(AuthenticatedText)] = "認証済み",
            [nameof(LogOutButton)] = "ログアウト",
            [nameof(AuthenticationPlaceholderText)] = """
                読み込み中…

                ブラウザが表示されない場合:
                - Windows: Microsoft Edge WebView2 Runtime をインストールしてください。
                - macOS: 最新のシステムアップデートを適用してください。
                - Linux: GTK 3、WebKitGTK 4.1、libsoup 3 をインストールしてください。
                """,
            // Download Multiple Setup
            [nameof(SelectAllMenuItem)] = "すべて選択",
            [nameof(DeselectAllMenuItem)] = "すべて選択解除",
            // Download Single Setup
            [nameof(CopyMenuItem)] = "コピー",
            [nameof(LiveLabel)] = "ライブ",
            [nameof(AudioLabel)] = "音声",
            [nameof(UpscaledLabel)] = "アップスケール",
            [nameof(FormatLabel)] = "形式",
            // Download Multiple Setup
            [nameof(ContainerLabel)] = "コンテナ形式",
            [nameof(VideoQualityLabel)] = "画質",
            // Common buttons
            [nameof(CloseButton)] = "閉じる",
            [nameof(DownloadButton)] = "ダウンロード",
            [nameof(CancelButton)] = "キャンセル",
            // Dialog messages
            [nameof(UkraineSupportTitle)] = "ウクライナへの支援に感謝します！",
            [nameof(UkraineSupportMessage)] = """
                ロシアが私の国に対してジェノサイドを伴う戦争を続ける中、自由のための闘いでウクライナを支えてくださる皆様に感謝します。

                支援方法については「詳細」をクリックしてください。
                """,
            [nameof(LearnMoreButton)] = "詳細",
            [nameof(UnstableBuildTitle)] = "開発版の警告",
            [nameof(UnstableBuildMessage)] = """
                {0} の開発版を使用中です。十分な試験が行われていないため、不具合が含まれる可能性があります。

                開発版では自動更新が無効です。

                安定版を入手するには「リリース一覧」をクリックしてください。
                """,
            [nameof(SeeReleasesButton)] = "リリース一覧",
            [nameof(FFmpegMissingTitle)] = "FFmpeg が見つかりません",
            [nameof(FFmpegMissingMessage)] = """
                システムに FFmpeg が見つかりません。{0} の動作には FFmpeg が必要です。今すぐダウンロードしますか？

                または、このダイアログを閉じて設定から FFmpeg のパスを手動で指定してください。
                """,
            [nameof(FFmpegDownloadingTitle)] = "FFmpeg をダウンロード中…",
            [nameof(FFmpegDownloadCompletedTitle)] = "FFmpeg のダウンロード完了",
            [nameof(NothingFoundTitle)] = "該当する動画がありません",
            [nameof(NothingFoundMessage)] =
                "入力された検索語句または URL に該当する動画が見つかりませんでした。",
            [nameof(ErrorTitle)] = "エラー",
            [nameof(UpdateDownloadingMessage)] = "{0} v{1} の更新をダウンロード中…",
            [nameof(UpdateReadyMessage)] =
                "更新のダウンロードが完了しました。終了時にインストールされます。",
            [nameof(UpdateInstallNowButton)] = "今すぐインストール",
            [nameof(UpdateFailedMessage)] = "アプリケーションの更新に失敗しました。",
        };
}
