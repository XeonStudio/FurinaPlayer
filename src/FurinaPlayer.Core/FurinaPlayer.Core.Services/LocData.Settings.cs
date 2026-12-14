namespace FurinaPlayer.Core.Services;

public static partial class Loc
{
	static partial void RegisterSettings()
	{
		// 语言设置
		Add(
			"界面语言",
			"介面語言",
			"Interface Language",
			"Langue de l'interface",
			"Язык интерфейса",
			"Idioma de la interfaz",
			"表示言語",
			"인터페이스 언어");
		Add(
			"切换播放器所有界面与主题插件的显示语言",
			"切換播放器所有介面與主題外掛的顯示語言",
			"Switch the display language for all player screens and theme plugins",
			"Changer la langue d'affichage de toutes les interfaces et extensions de thème du lecteur",
			"Переключить язык отображения всех экранов плеера и плагинов тем",
			"Cambiar el idioma de visualización de todas las pantallas y complementos de tema del reproductor",
			"プレーヤーのすべての画面とテーマプラグインの表示言語を切り替えます",
			"플레이어의 모든 화면과 테마 플러그인 표시 언어를 전환합니다");

		// 系统与窗口设置
		Add(
			"系统与窗口设置",
			"系統與視窗設定",
			"System & Window Settings",
			"Paramètres système et fenêtre",
			"Настройки системы и окна",
			"Configuración del sistema y ventana",
			"システムとウィンドウ設定",
			"시스템 및 창 설정");
		Add(
			"界面缩放 (UI Scale)",
			"介面縮放 (UI Scale)",
			"UI Scale",
			"Mise à l'échelle (UI Scale)",
			"Масштаб интерфейса (UI Scale)",
			"Escala de interfaz (UI Scale)",
			"UI スケール",
			"UI 배율");
		Add(
			"（标准）",
			"（標準）",
			" (Default)",
			" (Standard)",
			" (Стандарт)",
			" (Estándar)",
			"（標準）",
			" (표준)");
		Add(
			"窗口关闭时隐藏到托盘",
			"視窗關閉時隱藏至系統匣",
			"Minimize to tray on close",
			"Réduire dans la zone de notification à la fermeture",
			"Сворачивать в трей при закрытии окна",
			"Ocultar en la bandeja al cerrar la ventana",
			"ウィンドウを閉じるときトレイに最小化",
			"창을 닫을 때 트레이로 숨기기");
		Add(
			"点击右上角关闭按钮时，保持应用在后台运行，双击托盘图标恢复窗口。",
			"點擊右上角關閉按鈕時，保持應用程式在背景執行，雙擊系統匣圖示恢復視窗。",
			"Keep the app running in the background when closing the window; double-click the tray icon to restore.",
			"Garder l'application en arrière-plan lors de la fermeture ; double-cliquez sur l'icône de la barre d'état pour restaurer.",
			"Оставлять приложение в фоне при закрытии окна; дважды щёлкните значок в трее, чтобы восстановить окно.",
			"Mantener la aplicación en segundo plano al cerrar la ventana; haz doble clic en el icono de la bandeja para restaurar.",
			"右上の閉じるボタンをクリックしてもバックグラウンドで実行を続け、トレイアイコンのダブルクリックで復元します。",
			"오른쪽 위 닫기 버튼을 눌러도 백그라운드에서 계속 실행하며, 트레이 아이콘을 두 번 클릭하면 창이 복원됩니다.");
		Add(
			"记住窗口大小与位置",
			"記住視窗大小與位置",
			"Remember window size and position",
			"Mémoriser la taille et la position de la fenêtre",
			"Запоминать размер и положение окна",
			"Recordar tamaño y posición de la ventana",
			"ウィンドウのサイズと位置を記憶する",
			"창 크기 및 위치 기억");
		Add(
			"退出时记录窗口尺寸与屏幕位置，并在下次启动时精准恢复。",
			"結束時記錄視窗尺寸與螢幕位置，並在下次啟動時精準恢復。",
			"Save window dimensions and screen position on exit, and restore them accurately on next launch.",
			"Enregistre la taille et la position de la fenêtre à la fermeture pour les restaurer au prochain lancement.",
			"Сохранять размер и положение окна при выходе и точно восстанавливать при следующем запуске.",
			"Guarda las dimensiones y posición de la ventana al salir para restaurarlas en el próximo inicio.",
			"終了時にウィンドウサイズと画面位置を記録し、次回起動時に正確に復元します。",
			"종료 시 창 크기와 화면 위치를 기록하여 다음 실행 시 정확히 복원합니다.");
		Add(
			"播放音乐时阻止系统休眠",
			"播放音樂時阻止系統休眠",
			"Prevent system sleep during playback",
			"Empêcher la mise en veille pendant la lecture",
			"Не давать системе засыпать во время воспроизведения",
			"Evitar suspensión del sistema durante la reproducción",
			"音楽再生中はシステムのスリープを防止",
			"음악 재생 중 시스템 절전 모드 방지");
		Add(
			"在音频高保真播放期间保持系统唤醒，避免 Windows 进入睡眠导致播放中断。",
			"在音訊高保真播放期間保持系統喚醒，避免 Windows 進入睡眠導致播放中斷。",
			"Keep the system awake during hi-fi audio playback so Windows sleep does not interrupt listening.",
			"Maintient le système éveillé pendant la lecture audio haute fidélité pour éviter toute interruption.",
			"Поддерживать активность системы при воспроизведении Hi-Fi аудио, чтобы спящий режим Windows не прерывал звук.",
			"Mantiene el sistema activo durante la reproducción de audio de alta fidelidad para evitar interrupciones por suspensión.",
			"ハイレゾオーディオ再生中にシステムのスリープを防ぎ、Windows のスリープによる再生中断を回避します。",
			"고음질 오디오 재생 중 시스템이 절전 모드로 전환되어 재생이 중단되는 것을 방지합니다.");
		Add("开启", "開啟", "On", "Activé", "Вкл", "Activado", "オン", "켜기");
		Add("关闭", "關閉", "Off", "Désactivé", "Выкл", "Desactivado", "オフ", "끄기");

		// 音频输出与均衡器状态
		Add(
			"软件解码",
			"軟體解碼",
			"Software Decoding",
			"Décodage logiciel",
			"Программное декодирование",
			"Decodificación por software",
			"ソフトウェアデコード",
			"소프트웨어 디코딩");
		Add(
			"WASAPI 共享",
			"WASAPI 共用",
			"WASAPI Shared",
			"WASAPI Partagé",
			"WASAPI Общий",
			"WASAPI Compartido",
			"WASAPI 共有",
			"WASAPI 공유");
		Add(
			"WASAPI 独占",
			"WASAPI 獨佔",
			"WASAPI Exclusive",
			"WASAPI Exclusif",
			"WASAPI Эксклюзивный",
			"WASAPI Exclusivo",
			"WASAPI 排他",
			"WASAPI 단독");
		Add(
			"{0}（默认）",
			"{0}（預設）",
			"{0} (Default)",
			"{0} (Par défaut)",
			"{0} (По умолчанию)",
			"{0} (Predeterminado)",
			"{0}（既定）",
			"{0} (기본값)");
		Add("平坦", "平坦", "Flat", "Plat", "Ровный", "Plano", "フラット", "플랫");
		Add("自定义", "自訂", "Custom", "Personnalisé", "Пользовательский", "Personalizado", "カスタム", "사용자 지정");

		// 外观、主题与材质
		Add(
			"外观与个性化",
			"外觀與個人化",
			"Appearance & Personalization",
			"Apparence et personnalisation",
			"Внешний вид и персонализация",
			"Apariencia y personalización",
			"外観とパーソナライズ",
			"모양 및 개인 설정");
		Add("主题模式", "主題模式", "Theme Mode", "Mode de thème", "Режим темы", "Modo de tema", "テーマモード", "테마 모드");
		Add("浅色", "淺色", "Light", "Clair", "Светлая", "Claro", "ライト", "라이트");
		Add("深色", "深色", "Dark", "Sombre", "Тёмная", "Oscuro", "ダーク", "다크");
		Add("跟随系统", "跟隨系統", "Follow System", "Système", "Как в системе", "Sistema", "システム設定に従う", "시스템 설정 따름");
		Add("亚克力", "壓克力", "Acrylic", "Acrylique", "Акрил", "Acrílico", "アクリル", "아크릴");
		Add("液态玻璃", "液態玻璃", "Liquid Glass", "Verre liquide", "Жидкое стекло", "Cristal líquido", "リキッドグラス", "리퀴드 글래스");
		Add(
			"液态玻璃（新版·重启生效）",
			"液態玻璃（新版·重啟生效）",
			"Liquid Glass (New · Restart required)",
			"Verre liquide (Nouveau · Redémarrage requis)",
			"Жидкое стекло (новая · требуется перезапуск)",
			"Cristal líquido (Nuevo · Requiere reinicio)",
			"リキッドグラス（新版・再起動で有効）",
			"리퀴드 글래스 (신버전 · 재시작 시 적용)");
		Add(
			"液态玻璃（新版）",
			"液態玻璃（新版）",
			"Liquid Glass (New)",
			"Verre liquide (Nouveau)",
			"Жидкое стекло (новая)",
			"Cristal líquido (Nuevo)",
			"リキッドグラス（新版）",
			"리퀴드 글래스 (신버전)");
		Add("本地图片", "本機圖片", "Local Image", "Image locale", "Локальное изображение", "Imagen local", "ローカル画像", "로컬 이미지");
		Add("纯色", "純色", "Solid Color", "Couleur unie", "Сплошной цвет", "Color sólido", "単色", "단색");
		Add(
			"Bing 每日壁纸",
			"Bing 每日桌布",
			"Bing Daily Wallpaper",
			"Fond d'écran quotidien Bing",
			"Ежедневные обои Bing",
			"Fondo diario de Bing",
			"Bing 日替わり壁紙",
			"Bing 오늘의 배경 화면");
		Add(
			"选择失败：{0}",
			"選擇失敗：{0}",
			"Selection failed: {0}",
			"Échec de la sélection : {0}",
			"Ошибка выбора: {0}",
			"Error al seleccionar: {0}",
			"選択に失敗しました: {0}",
			"선택 실패: {0}");

		// 窗口亚克力主题卡片
		Add(
			"窗口亚克力主题",
			"視窗壓克力主題",
			"Window Acrylic Theme",
			"Thème acrylique de la fenêtre",
			"Акриловая тема окна",
			"Tema acrílico de ventana",
			"ウィンドウアクリルテーマ",
			"창 아크릴 테마");
		Add(
			"开启后会立即使用系统亚克力材质，让桌面背景从窗口后方透出；界面会保留可读遮罩，Windows 11 22H2 及以上效果最佳。",
			"開啟後會立即使用系統壓克力材質，讓桌面背景從視窗後方透出；介面會保留可讀遮罩，Windows 11 22H2 及以上效果最佳。",
			"Enables system Acrylic material immediately so your desktop shows through behind the window while keeping UI text readable. Best on Windows 11 22H2+.",
			"Active immédiatement le matériau Acrylique système pour laisser transparaître le bureau tout en gardant l'interface lisible. Idéal sous Windows 11 22H2+.",
			"Сразу включает системный материал Acrylic, делая окно полупрозрачным с сохранением читаемости текста. Лучше всего работает в Windows 11 22H2+.",
			"Activa de inmediato el material Acrílico del sistema para que el escritorio se trasluzca manteniendo la legibilidad. Óptimo en Windows 11 22H2+.",
			"有効にすると即座にシステムのアクリル素材を適用し、ウィンドウ背後にデスクトップが透けて見えます（可読性マスク維持、Windows 11 22H2以降推奨）。",
			"켜면 즉시 시스템 아크릴 재질이 적용되어 창 뒤로 바탕 화면이 비치며 가독성 마스크가 유지됩니다. Windows 11 22H2 이상에서 최적입니다.");
		Add(
			"失焦时保持通透",
			"失去焦點時保持通透",
			"Keep translucent when unfocused",
			"Rester translucide sans focus",
			"Сохранять прозрачность без фокуса",
			"Mantener translucidez sin foco",
			"非フォーカス時も透過を維持",
			"비활성 상태에서도 투명도 유지");
		Add(
			"切到别的软件时，不收回窗口亚克力透明效果",
			"切換至其他軟體時，不收回視窗壓克力透明效果",
			"Do not disable Acrylic transparency when switching to another app",
			"Ne pas désactiver la transparence acrylique en changeant d'application",
			"Не отключать акриловую прозрачность при переключении на другие программы",
			"No desactivar la transparencia acrílica al cambiar a otra aplicación",
			"他のアプリに切り替えてもウィンドウのアクリル透過を維持します",
			"다른 앱으로 전환해도 창의 아크릴 투명 효과를 끄지 않습니다");
		Add("透明度", "透明度", "Opacity", "Opacité", "Прозрачность", "Opacidad", "不透明度", "투명도");
		Add(
			"0% 为不透明，100% 为最通透",
			"0% 為不透明，100% 為最通透",
			"0% is opaque, 100% is most translucent",
			"0 % opaque, 100 % le plus translucide",
			"0% — непрозрачно, 100% — максимальная прозрачность",
			"0% opaco, 100% más translúcido",
			"0% で不透明、100% で最大透過",
			"0%는 불투명, 100%는 최대 투명");

		// 歌词字体
		Add("歌词字体", "歌詞字型", "Lyric Font", "Police des paroles", "Шрифт текста песен", "Fuente de letras", "歌詞フォント", "가사 글꼴");
		Add("系统默认", "系統預設", "System Default", "Par défaut du système", "Системный", "Predeterminado del sistema", "システム既定", "시스템 기본값");
		Add("已导入自定义字体", "已匯入自訂字型", "Imported Custom Font", "Police personnalisée importée", "Импортированный шрифт", "Fuente personalizada importada", "インポート済みカスタムフォント", "가져온 사용자 지정 글꼴");
		Add(
			"已导入字体：{0}（优先生效）",
			"已匯入字型：{0}（優先套用）",
			"Imported font: {0} (takes priority)",
			"Police importée : {0} (prioritaire)",
			"Импортирован шрифт: {0} (приоритет)",
			"Fuente importada: {0} (prioritaria)",
			"インポート済みフォント: {0}（優先適用）",
			"가져온 글꼴: {0} (우선 적용)");
		Add(
			"正在播放页歌词使用所选字体；导入的 .ttf/.otf 字体文件优先生效并复制到应用数据目录。",
			"現正播放頁歌詞使用所選字型；匯入的 .ttf/.otf 字型檔優先套用並複製到應用程式資料目錄。",
			"Now Playing lyrics use the selected font; imported .ttf/.otf files take priority and are copied to the app data folder.",
			"Les paroles utilisent la police sélectionnée ; les fichiers .ttf/.otf importés sont prioritaires et copiés dans les données de l'application.",
			"Текст песни использует выбранный шрифт; импортированные .ttf/.otf файлы имеют приоритет и копируются в папку данных приложения.",
			"Las letras usan la fuente seleccionada; los archivos .ttf/.otf importados tienen prioridad y se copian al directorio de datos.",
			"再生中ページの歌詞に選択したフォントを使用します。インポートした .ttf/.otf ファイルが優先され、アプリデータフォルダにコピーされます。",
			"지금 재생 중 화면의 가사에 선택한 글꼴을 사용합니다. 가져온 .ttf/.otf 파일이 우선 적용되며 앱 데이터 폴더에 복사됩니다.");
		Add("已导入：{0}", "已匯入：{0}", "Imported: {0}", "Importé : {0}", "Импорт: {0}", "Importado: {0}", "インポート済み: {0}", "가져옴: {0}");
		Add("导入字体失败：{0}", "匯入字型失敗：{0}", "Failed to import font: {0}", "Échec de l'importation de la police : {0}", "Ошибка импорта шрифта: {0}", "Error al importar la fuente: {0}", "フォントのインポートに失敗: {0}", "글꼴 가져오기 실패: {0}");

		// 定时深色、Rainbow 与反色
		Add("定时切换深色模式", "定時切換深色模式", "Scheduled Dark Mode", "Mode sombre programmé", "Тёмная тема по расписанию", "Modo oscuro programado", "ダークモードのスケジュール", "예약된 다크 모드");
		Add("已启用", "已啟用", "Enabled", "Activé", "Включено", "Activado", "有効", "사용 중");
		Add("未启用", "未啟用", "Disabled", "Désactivé", "Отключено", "Desactivado", "無効", "사용 안 함");
		Add("切到深色", "切至深色", "Switch to Dark", "Passer en sombre", "На тёмную", "Cambiar a oscuro", "ダークへ切替", "다크로 전환");
		Add("切回浅色", "切回淺色", "Switch to Light", "Passer en clair", "На светлую", "Cambiar a claro", "ライトへ切替", "라이트로 전환");
		Add("Rainbow 模式", "Rainbow 模式", "Rainbow Mode", "Mode Rainbow", "Режим Rainbow", "Modo Rainbow", "Rainbow モード", "Rainbow 모드");
		Add("反色模式", "反色模式", "Invert Colors", "Mode inversé", "Инверсия цветов", "Modo invertido", "色反転モード", "색상 반전 모드");

		// 主题预设与自定义主题
		Add("主题预设", "主題預設", "Theme Presets", "Préréglages de thème", "Предустановки тем", "Ajustes preestablecidos de tema", "テーマプリセット", "테마 프리셋");
		Add("收起主题预设 ∧", "收起主題預設 ∧", "Collapse Presets ∧", "Réduire les préréglages ∧", "Свернуть пресеты ∧", "Contraer temas ∧", "プリセットを折りたたむ ∧", "테마 프리셋 접기 ∧");
		Add("展开主题预设 ∨", "展開主題預設 ∨", "Expand Presets ∨", "Développer les préréglages ∨", "Развернуть пресеты ∨", "Expandir temas ∨", "プリセットを展開 ∨", "테마 프리셋 펼치기 ∨");
		Add("自定义主题", "自訂主題", "Custom Themes", "Thèmes personnalisés", "Пользовательские темы", "Temas personalizados", "カスタムテーマ", "사용자 지정 테마");
		Add(
			"新主题会自动收入「我的」，支持配色编辑和 JSON 参数导入",
			"新主題會自動收錄至「我的」，支援配色編輯與 JSON 參數匯入",
			"New themes are automatically saved under \"Mine\", supporting color editing and JSON parameter import",
			"Les nouveaux thèmes sont enregistrés dans « Mes thèmes », avec édition des couleurs et import JSON",
			"Новые темы автоматически сохраняются в «Мои», поддерживается редактирование цветов и импорт JSON",
			"Los temas nuevos se guardan en «Míos», con edición de colores e importación de parámetros JSON",
			"新しいテーマは自動的に「マイテーマ」に保存され、配色編集と JSON パラメータのインポートに対応しています",
			"새 테마는 자동으로 '내 테마'에 저장되며 색상 편집 및 JSON 매개변수 가져오기를 지원합니다");
		Add("✎ 进入编辑", "✎ 進入編輯", "✎ Edit Current", "✎ Modifier", "✎ Редактировать", "✎ Editar actual", "✎ 編集", "✎ 편집하기");
		Add("+ 新建我的主题", "+ 新增我的主題", "+ New Theme", "+ Nouveau thème", "+ Новая тема", "+ Nuevo tema", "+ 新規テーマ", "+ 새 테마 만들기");
		Add("📁 导入参数", "📁 匯入參數", "📁 Import JSON", "📁 Importer JSON", "📁 Импорт JSON", "📁 Importar JSON", "📁 パラメータ読込", "📁 매개변수 가져오기");

		// 主题分类
		Add("全部", "全部", "All", "Tous", "Все", "Todos", "すべて", "전체");
		Add("我的", "我的", "Mine", "Mes thèmes", "Мои", "Míos", "マイテーマ", "내 테마");
		Add("简洁", "簡潔", "Minimal", "Épuré", "Минимализм", "Minimalista", "シンプル", "심플");
		Add("柔和", "柔和", "Soft", "Doux", "Мягкие", "Suave", "ソフト", "소프트");
		Add("和纸", "和紙", "Washi", "Washi", "Васи", "Washi", "和紙", "와시");
		Add("夜色", "夜色", "Night", "Nuit", "Ночь", "Noche", "ナイト", "나이트");
		Add("工作室", "工作室", "Studio", "Studio", "Студия", "Estudio", "スタジオ", "스튜디오");
		Add("个性", "個性", "Vibrant", "Expressif", "Яркие", "Expresivo", "個性派", "개성");

		// 随机主题
		Add("随机主题", "隨機主題", "Random Theme", "Thème aléatoire", "Случайная тема", "Tema aleatorio", "ランダムテーマ", "랜덤 테마");
		Add("随机主题 · {0}", "隨機主題 · {0}", "Random Theme · {0}", "Thème aléatoire · {0}", "Случайная тема · {0}", "Tema aleatorio · {0}", "ランダムテーマ · {0}", "랜덤 테마 · {0}");
		Add(
			"随机生成一套颜色并自动调整对比度，保证文字和按钮可读。",
			"隨機產生一組配色並自動調整對比度，確保文字與按鈕清晰可讀。",
			"Generates a random color palette and automatically adjusts contrast so text and buttons stay legible.",
			"Génère une palette aléatoire et ajuste le contraste pour garder les textes et boutons lisibles.",
			"Генерирует случайную палитру и автоматически настраивает контрастность для читаемости текста и кнопок.",
			"Genera una paleta aleatoria y ajusta el contraste automáticamente para mantener la legibilidad.",
			"ランダムな配色を生成し、文字とボタンが読みやすいようコントラストを自動調整します。",
			"무작위 색상 조합을 생성하고 텍스트와 버튼의 가독성을 위해 대비를 자동 조정합니다.");

		// 自定义主题弹窗 & JSON 导入弹窗
		Add("主题名称", "主題名稱", "Theme Name", "Nom du thème", "Название темы", "Nombre del tema", "テーマ名", "테마 이름");
		Add("{0} · 定制", "{0} · 訂製", "{0} · Custom", "{0} · Perso", "{0} · Своя", "{0} · Pers.", "{0} · カスタム", "{0} · 맞춤");
		Add("我的水神主题", "我的水神主題", "My Furina Theme", "Mon thème Furina", "Моя тема Furina", "Mi tema Furina", "マイフリーナテーマ", "나만의 푸리나 테마");
		Add("背景主色 (Hex)", "背景主色 (Hex)", "Background Primary (Hex)", "Couleur principale du fond (Hex)", "Основной цвет фона (Hex)", "Color principal de fondo (Hex)", "背景メイン色 (Hex)", "배경 기본 색상 (Hex)");
		Add("面板渐变色 (Hex)", "面板漸層色 (Hex)", "Panel Gradient (Hex)", "Dégradé du panneau (Hex)", "Градиент панели (Hex)", "Degradado del panel (Hex)", "パネルグラデーション色 (Hex)", "패널 그라데이션 색상 (Hex)");
		Add("强调色 (Hex)", "強調色 (Hex)", "Accent Color (Hex)", "Couleur d'accentuation (Hex)", "Акцентный цвет (Hex)", "Color de énfasis (Hex)", "アクセントカラー (Hex)", "강조 색상 (Hex)");
		Add("深色基底主题", "深色基底主題", "Dark Base Theme", "Thème de base sombre", "Тёмная базовая тема", "Tema base oscuro", "ダークベーステーマ", "다크 베이스 테마");
		Add("编辑并保存为我的主题", "編輯並儲存為我的主題", "Edit & Save to My Themes", "Modifier et enregistrer dans Mes thèmes", "Изменить и сохранить в Мои темы", "Editar y guardar en Mis temas", "編集してマイテーマに保存", "편집 후 내 테마에 저장");
		Add("新建我的主题", "新增我的主題", "Create New Theme", "Créer un nouveau thème", "Создать новую тему", "Crear nuevo tema", "新規テーマを作成", "새 테마 만들기");
		Add("保存并应用", "儲存並套用", "Save & Apply", "Enregistrer et appliquer", "Сохранить и применить", "Guardar y aplicar", "保存して適用", "저장 및 적용");
		Add("取消", "取消", "Cancel", "Annuler", "Отмена", "Cancelar", "キャンセル", "취소");
		Add("导入", "匯入", "Imported", "Importé", "Импорт", "Importado", "インポート", "가져옴");
		Add("JSON 导入主题预设", "JSON 匯入主題預設", "JSON Imported Theme Preset", "Préréglage importé par JSON", "Тема из JSON", "Tema importado por JSON", "JSON インポートテーマ", "JSON 가져오기 테마");
		Add(
			"主题预设 JSON 参数（支持复制导出或粘贴导入）",
			"主題預設 JSON 參數（支援複製匯出或貼上匯入）",
			"Theme Preset JSON Parameters (copy to export or paste to import)",
			"Paramètres JSON du thème (copier pour exporter ou coller pour importer)",
			"JSON-параметры темы (скопируйте для экспорта или вставьте для импорта)",
			"Parámetros JSON del tema (copia para exportar o pega para importar)",
			"テーマプリセット JSON パラメータ（コピーでエクスポート、貼り付けでインポート）",
			"테마 프리셋 JSON 매개변수 (복사하여 내보내기 또는 붙여넣어 가져오기)");
		Add("导入 / 导出自定义主题参数", "匯入 / 匯出自訂主題參數", "Import / Export Custom Theme JSON", "Importer / Exporter les paramètres de thème", "Импорт / Экспорт параметров темы", "Importar / Exportar parámetros del tema", "カスタムテーマのインポート / エクスポート", "사용자 지정 테마 매개변수 가져오기 / 내보내기");
		Add("导入并应用", "匯入並套用", "Import & Apply", "Importer et appliquer", "Импортировать и применить", "Importar y aplicar", "インポートして適用", "가져오기 및 적용");

		// 曲库封面补全 & 状态
		Add(
			"未执行（手动触发，每分钟最多 2 次）",
			"未執行（手動觸發，每分鐘最多 2 次）",
			"Idle (manual trigger, max 2 per minute)",
			"Inactif (déclenchement manuel, max 2/min)",
			"Не запускалось (вручную, макс. 2 раза/мин)",
			"Sin ejecutar (manual, máx. 2 por minuto)",
			"未実行（手動実行・1分あたり最大2回）",
			"실행 안 함 (수동 실행, 분당 최대 2회)");
		Add("扫描曲库文件完整性并补齐", "掃描曲庫檔案完整性並補齊", "Scan & Repair Library Integrity", "Analyser et réparer l'intégrité", "Проверить и дополнить медиатеку", "Analizar y reparar biblioteca", "ライブラリ整合性スキャン・補完", "라이브러리 무결성 검사 및 보완");
		Add("停止完整性扫描", "停止完整性掃描", "Stop Integrity Scan", "Arrêter l'analyse", "Остановить проверку", "Detener análisis", "スキャン停止", "검사 중지");
		Add("尚未扫描（多线程并行检查元数据、内嵌歌词与专辑封面）", "尚未掃描（多執行緒並行檢查中繼資料、內嵌歌詞與專輯封面）", "Not scanned yet (multi-threaded check for tags, embedded lyrics & cover art)", "Non analysé (vérification parallèle des tags, paroles et pochettes)", "Не проверялось (многопоточная проверка тегов, текста и обложек)", "Sin analizar (verificación paralela de metadatos, letras y carátulas)", "未スキャン（タグ・歌詞・カバーアートを並列チェック＆補完）", "검사 안 됨 (메타데이터, 내장 가사, 앨범 아트 병렬 검사 및 보완)");
		Add("曲库内暂无可检查的音乐文件", "曲庫內暫無可檢查的音樂檔案", "No tracks in library to inspect", "Aucune piste dans la bibliothèque", "В медиатеке нет треков для проверки", "No hay pistas en la biblioteca", "ライブラリに検査対象の曲がありません", "라이브러리에 검사할 트랙이 없습니다");
		Add("正在多线程检查曲库文件完整性…", "正在多執行緒檢查曲庫檔案完整性…", "Checking library integrity in parallel…", "Vérification parallèle en cours…", "Параллельная проверка медиатеки…", "Comprobando integridad en paralelo…", "ライブラリの整合性を並列チェック中…", "라이브러리 무결성 병렬 검사 중…");
		Add("进度 {0}/{1} ({2:0}%) · 正在检查：{3} | 补齐 元数据:{4} 歌词:{5} 封面:{6}", "進度 {0}/{1} ({2:0}%) · 正在檢查：{3} | 補齊 中繼資料:{4} 歌詞:{5} 封面:{6}", "Progress {0}/{1} ({2:0}%) · Checking: {3} | Repaired Tags:{4} Lyrics:{5} Cover:{6}", "Progression {0}/{1} ({2:0}%) · {3} | Tags:{4} Paroles:{5} Pochettes:{6}", "Прогресс {0}/{1} ({2:0}%) · {3} | Теги:{4} Текст:{5} Обложки:{6}", "Progreso {0}/{1} ({2:0}%) · {3} | Metadatos:{4} Letras:{5} Carátula:{6}", "進捗 {0}/{1} ({2:0}%) · 検査中:{3} | 補完 タグ:{4} 歌詞:{5} カバー:{6}", "진행 {0}/{1} ({2:0}%) · 검사 중:{3} | 보완 태그:{4} 가사:{5} 커버:{6}");
		Add("完整性检查完成（共 {0} 首）：完整 {1} 首，补齐 元数据 {2} / 歌词 {3} / 封面 {4}，失败 {5} 首", "完整性檢查完成（共 {0} 首）：完整 {1} 首，補齊 中繼資料 {2} / 歌詞 {3} / 封面 {4}，失敗 {5} 首", "Integrity check finished ({0} tracks): {1} already complete, repaired Tags {2} / Lyrics {3} / Cover {4}, failed {5}", "Analyse terminée ({0} titres) : {1} complets, réparés Tags {2} / Paroles {3} / Pochettes {4}, échecs {5}", "Проверка завершена ({0} треков): полных {1}, дополнено теги {2} / текст {3} / обложки {4}, ошибок {5}", "Análisis finalizado ({0} pistas): {1} completas, reparados Metadatos {2} / Letras {3} / Carátulas {4}, fallos {5}", "整合性チェック完了（全 {0} 曲）：完全 {1} 曲、補完 タグ {2} / 歌詞 {3} / カバー {4}、失敗 {5} 曲", "무결성 검사 완료 (총 {0}곡): 정상 {1}곡, 보완 태그 {2} / 가사 {3} / 커버 {4}, 실패 {5}곡");
		Add("完整性检查已取消（已处理 {0}/{1} 首，补齐 元数据 {2} / 歌词 {3} / 封面 {4}）", "完整性檢查已取消（已處理 {0}/{1} 首，補齊 中繼資料 {2} / 歌詞 {3} / 封面 {4}）", "Integrity check cancelled ({0}/{1} processed, repaired Tags {2} / Lyrics {3} / Cover {4})", "Analyse annulée ({0}/{1} traités, réparés Tags {2} / Paroles {3} / Pochettes {4})", "Проверка отменена ({0}/{1} обработано, дополнено теги {2} / текст {3} / обложки {4})", "Análisis cancelado ({0}/{1} procesados, reparados Metadatos {2} / Letras {3} / Carátulas {4})", "スキャンをキャンセルしました（処理済 {0}/{1} 曲、補完 タグ {2} / 歌詞 {3} / カバー {4}）", "검사 취소됨 ({0}/{1} 처리, 보완 태그 {2} / 가사 {3} / 커버 {4})");
		Add(
			"下次可刷新：{0} 秒后",
			"下次可重新整理：{0} 秒後",
			"Next refresh available in {0}s",
			"Prochaine actualisation dans {0} s",
			"Следующее обновление через {0} с",
			"Próxima actualización en {0} s",
			"次回更新可能まで: {0} 秒",
			"다음 새로 고침까지 {0}초");
		Add(
			"曲库中没有缺少封面的歌曲",
			"曲庫中沒有缺少封面的歌曲",
			"No tracks in the library are missing album art",
			"Aucun morceau de la bibliothèque ne manque de pochette",
			"В медиатеке нет треков без обложки",
			"No hay canciones sin carátula en la biblioteca",
			"ライブラリにジャケット画像が不足している曲はありません",
			"라이브러리에 앨범 아트가 누락된 곡이 없습니다");
		Add(
			"正在为《{0}》搜索封面…",
			"正在為《{0}》搜尋封面…",
			"Searching cover art for \"{0}\"...",
			"Recherche de pochette pour « {0} »...",
			"Поиск обложки для «{0}»...",
			"Buscando carátula para «{0}»...",
			"「{0}」のジャケット画像を検索中…",
			"\"{0}\" 앨범 아트 검색 중…");
		Add(
			"已达限流上限，请稍后再试：{0}",
			"已達限流上限，請稍後再試：{0}",
			"Rate limit reached, please try again later: {0}",
			"Limite de requêtes atteinte, veuillez réessayer plus tard : {0}",
			"Превышен лимит запросов, повторите позже: {0}",
			"Límite de solicitudes alcanzado, inténtalo más tarde: {0}",
			"レート制限に達しました。しばらくしてから再試行してください: {0}",
			"요청 한도에 도달했습니다. 잠시 후 다시 시도하세요: {0}");
		Add(
			"封面已添加：《{0}》",
			"封面已新增：《{0}》",
			"Cover added: \"{0}\"",
			"Pochette ajoutée : « {0} »",
			"Обложка добавлена: «{0}»",
			"Carátula añadida: «{0}»",
			"ジャケット画像を追加しました: 「{0}」",
			"앨범 아트가 추가되었습니다: \"{0}\"");
		Add(
			"操作异常：{0}",
			"操作異常：{0}",
			"Operation error: {0}",
			"Erreur d'opération : {0}",
			"Ошибка операции: {0}",
			"Error de operación: {0}",
			"操作エラー: {0}",
			"작업 오류: {0}");

		// 恢复默认设置弹窗
		Add("恢复默认设置", "恢復預設設定", "Restore Default Settings", "Rétablir les paramètres par défaut", "Сбросить настройки", "Restaurar valores predeterminados", "既定の設定に戻す", "기본 설정 복원");
		Add(
			"将重置音量、均衡器、空间音频、音色、主题、材质、壁纸、输出设备、歌词字体、VST3 插件配置等所有自定义参数为出厂默认值（类似清洁安装）。\n此操作保留已导入的音乐与专辑，不会删除音乐库与本地文件，是否继续？",
			"將重置音量、等化器、空間音訊、音色、主題、材質、桌布、輸出裝置、歌詞字型、VST3 外掛設定等所有自訂參數為出廠預設值（類似全新安裝）。\n此操作保留已匯入的音樂與專輯，不會刪除音樂庫與本機檔案，是否繼續？",
			"This will reset volume, equalizer, spatial audio, tone, theme, material, wallpaper, output device, lyric font, VST3 plugin settings, and all other custom parameters to factory defaults.\nImported music and albums will be kept and local files will not be deleted. Continue?",
			"Réinitialise le volume, l'égaliseur, l'audio spatial, le timbre, le thème, le matériau, le fond d'écran, le périphérique de sortie, la police des paroles et les paramètres VST3.\nLes musiques importées et fichiers locaux seront conservés. Continuer ?",
			"Сбросит громкость, эквалайзер, пространственный звук, тембр, тему, материал, обои, устройство вывода, шрифт текста и настройки VST3 до заводских значений.\nИмпортированная музыка и локальные файлы не будут удалены. Продолжить?",
			"Restablecerá volumen, ecualizador, audio espacial, timbre, tema, material, fondo, dispositivo de salida, fuente de letras y ajustes VST3 a los valores de fábrica.\nLa música importada y los archivos locales se conservarán. ¿Continuar?",
			"音量、イコライザー、空間オーディオ、音色、テーマ、マテリアル、壁紙、出力デバイス、歌詞フォント、VST3 プラグイン設定などのすべてのカスタム設定を初期値に戻します。\nインポート済みの音楽やローカルファイルは削除されません。続行しますか？",
			"음량, 이퀄라이저, 공간 음향, 음색, 테마, 재질, 배경 화면, 출력 장치, 가사 글꼴, VST3 플러그인 설정 등 모든 사용자 지정 매개변수를 초기값으로 재설정합니다.\n가져온 음악과 로컬 파일은 삭제되지 않습니다. 계속하시겠습니까?");
		Add("恢复", "恢復", "Restore", "Rétablir", "Сбросить", "Restaurar", "復元", "복원");

		// 关于与开源组件
		Add("软件版本：{0}", "軟體版本：{0}", "Version: {0}", "Version : {0}", "Версия: {0}", "Versión: {0}", "バージョン: {0}", "버전: {0}");
		Add("LRCLIB 在线歌词 API", "LRCLIB 線上歌詞 API", "LRCLIB Online Lyrics API", "API de paroles en ligne LRCLIB", "Онлайн-API текстов песен LRCLIB", "API de letras en línea LRCLIB", "LRCLIB オンライン歌詞 API", "LRCLIB 온라인 가사 API");
		Add("网易云音乐歌词接口（非官方）", "網易雲音樂歌詞介面（非官方）", "NetEase Cloud Music Lyrics API (Unofficial)", "API de paroles NetEase Cloud Music (non officielle)", "API текстов песен NetEase Cloud Music (неофициальный)", "API de letras de NetEase Cloud Music (no oficial)", "NetEase Cloud Music 歌詞 API（非公式）", "NetEase Cloud Music 가사 API (비공식)");
		Add("VST3 SDK（Steinberg，接口规范参考）", "VST3 SDK（Steinberg，介面規範參考）", "VST3 SDK (Steinberg, interface specification reference)", "VST3 SDK (Steinberg, référence de spécification)", "VST3 SDK (Steinberg, спецификация интерфейса)", "VST3 SDK (Steinberg, referencia de especificación)", "VST3 SDK（Steinberg、インターフェース仕様参照）", "VST3 SDK (Steinberg, 인터페이스 사양 참조)");
		Add("VST3 多实例并发宿主（Steinberg VST3 SDK 原生插件挂载）", "VST3 多實例並發宿主（Steinberg VST3 SDK 原生外掛掛載）", "VST3 Multi-Instance Concurrent Host (Steinberg VST3 SDK Native Plugin Hosting)", "Hôte VST3 multi-instance simultané (Steinberg VST3 SDK natif)", "Многоэкземплярный хост VST3 (нативная загрузка плагинов Steinberg VST3 SDK)", "Host VST3 concurrente multi-instancia (plugins nativos Steinberg VST3 SDK)", "VST3 マルチインスタンス同時ホスト（Steinberg VST3 SDK ネイティブ対応）", "VST3 다중 인스턴스 동시 호스트(Steinberg VST3 SDK 네이티브 플러그인)");
		Add(
			"{0}（第 {1} 次迭代 · {2} 项新增功能 · {3} 项修复 · {4} 编译）",
			"{0}（第 {1} 次迭代 · {2} 項新增功能 · {3} 項修復 · {4} 編譯）",
			"{0} (Iteration {1} · {2} new features · {3} fixes · {4} build)",
			"{0} (Itération {1} · {2} nouveautés · {3} correctifs · build {4})",
			"{0} (Итерация {1} · {2} новых функций · {3} исправлений · сборка {4})",
			"{0} (Iteración {1} · {2} novedades · {3} correcciones · compilación {4})",
			"{0}（第 {1} 回イテレーション · 新機能 {2} 件 · 修正 {3} 件 · {4} ビルド）",
			"{0} ({1}차 이터레이션 · 새 기능 {2}개 · 수정 {3}건 · {4} 빌드)");

		// SettingsPage 静态 XBF 控件文本
		Add("软件解码（LibVLC / NAudio）", "軟體解碼（LibVLC / NAudio）", "Software Decode (LibVLC / NAudio)", "Décodage logiciel (LibVLC / NAudio)", "Программное декодирование (LibVLC / NAudio)", "Decodificación por software (LibVLC / NAudio)", "ソフトウェアデコード（LibVLC / NAudio）", "소프트웨어 디코딩 (LibVLC / NAudio)");
		Add("共享", "共用", "Shared", "Partagé", "Общий", "Compartido", "共有", "공유");
		Add("独占", "獨佔", "Exclusive", "Exclusif", "Монопольный", "Exclusivo", "排他", "단독");
		Add("设备", "裝置", "Device", "Périphérique", "Устройство", "Dispositivo", "デバイス", "장치");
		Add("缓冲大小（毫秒）", "緩衝大小（毫秒）", "Buffer Size (ms)", "Taille du tampon (ms)", "Размер буфера (мс)", "Tamaño de búfer (ms)", "バッファーサイズ（ms）", "버퍼 크기(ms)");
		Add("外观与主题", "外觀與主題", "Appearance & Theme", "Apparence et thème", "Внешний вид и тема", "Apariencia y tema", "外観とテーマ", "모양 및 테마");
		Add("主题", "主題", "Theme", "Thème", "Тема", "Tema", "テーマ", "테마");
		Add("材质效果", "材質效果", "Material Effect", "Effet de matériau", "Эффект материала", "Efecto de material", "マテリアル効果", "재질 효과");
		Add("壁纸来源", "桌布來源", "Wallpaper Source", "Source du fond d'écran", "Источник обоев", "Origen del fondo", "壁紙のソース", "배경 화면 소스");
		Add("每日壁纸", "每日桌布", "Daily Wallpaper", "Fond d'écran quotidien", "Обои дня", "Fondo diario", "日替わり壁紙", "오늘의 배경 화면");
		Add("选择本地图片…", "選擇本機圖片…", "Choose Local Image...", "Choisir une image locale...", "Выбрать локальное изображение...", "Elegir imagen local...", "ローカル画像を選択…", "로컬 이미지 선택…");
		Add("点击打开字体选择窗口", "點擊開啟字型選擇視窗", "Click to open font picker", "Cliquer pour ouvrir le sélecteur de police", "Нажмите для выбора шрифта", "Haz clic para elegir fuente", "クリックしてフォント選択を開く", "클릭하여 글꼴 선택 창 열기");
		Add("导入字体文件…", "匯入字型檔案…", "Import Font File...", "Importer une police...", "Импорт файла шрифта...", "Importar archivo de fuente...", "フォントファイルをインポート…", "글꼴 파일 가져오기…");
		Add("重置字体", "重設字型", "Reset Font", "Réinitialiser la police", "Сбросить шрифт", "Restablecer fuente", "フォントをリセット", "글꼴 재설정");
		Add("音乐库", "音樂庫", "Music Library", "Bibliothèque musicale", "Медиатека", "Biblioteca musical", "音楽ライブラリ", "음악 라이브러리");
		Add("添加音乐文件夹", "新增音樂資料夾", "Add Music Folder", "Ajouter un dossier musical", "Добавить папку с музыкой", "Añadir carpeta de música", "音楽フォルダーを追加", "음악 폴더 추가");
		Add("移除选中文件夹", "移除選取資料夾", "Remove Selected Folder", "Supprimer le dossier sélectionné", "Удалить выбранную папку", "Quitar carpeta seleccionada", "選択したフォルダーを削除", "선택한 폴더 제거");
		Add("立即扫描", "立即掃描", "Scan Now", "Analyser maintenant", "Сканировать сейчас", "Escanear ahora", "今すぐスキャン", "지금 스캔");
		Add("在线搜索缺失专辑封面（手动）", "線上搜尋缺失專輯封面（手動）", "Search Missing Album Art Online (Manual)", "Rechercher les pochettes manquantes (manuel)", "Поиск недостающих обложек онлайн (вручную)", "Buscar carátulas faltantes en línea (manual)", "不足しているジャケットをオンライン検索（手動）", "누락된 앨범 아트 온라인 검색 (수동)");
		Add("关于", "關於", "About", "À propos", "О программе", "Acerca de", "アプリについて", "정보");
		Add("全格式无损音乐播放器", "全格式無損音樂播放器", "All-Format Lossless Music Player", "Lecteur audio sans perte multiformat", "Всеформатный Hi-Fi аудиоплеер", "Reproductor de música sin pérdida multiformato", "全形式対応ロスレス音楽プレーヤー", "전 포맷 무손실 음악 플레이어");
		Add("开发商：Xeon Studio", "開發商：Xeon Studio", "Developer: Xeon Studio", "Développeur : Xeon Studio", "Разработчик: Xeon Studio", "Desarrollador: Xeon Studio", "開発元：Xeon Studio", "개발사: Xeon Studio");
		Add(
			"WinUI 3 · .NET 8 · LibVLC（原生均衡器）· NAudio（实时 DSP）· ATL · SkiaSharp · FFmpeg",
			"WinUI 3 · .NET 8 · LibVLC（原生等化器）· NAudio（即時 DSP）· ATL · SkiaSharp · FFmpeg",
			"WinUI 3 · .NET 8 · LibVLC (Native EQ) · NAudio (Real-time DSP) · ATL · SkiaSharp · FFmpeg",
			"WinUI 3 · .NET 8 · LibVLC (Égaliseur natif) · NAudio (DSP temps réel) · ATL · SkiaSharp · FFmpeg",
			"WinUI 3 · .NET 8 · LibVLC (нативный эквалайзер) · NAudio (DSP в реальном времени) · ATL · SkiaSharp · FFmpeg",
			"WinUI 3 · .NET 8 · LibVLC (ecualizador nativo) · NAudio (DSP en tiempo real) · ATL · SkiaSharp · FFmpeg",
			"WinUI 3 · .NET 8 · LibVLC（ネイティブ EQ）· NAudio（リアルタイム DSP）· ATL · SkiaSharp · FFmpeg",
			"WinUI 3 · .NET 8 · LibVLC (네이티브 EQ) · NAudio (실시간 DSP) · ATL · SkiaSharp · FFmpeg");
		Add(
			"均衡器由 LibVLC 原生实现；空间音频采用多频段去相关混响 + 慢速调制 + 立体声宽度（独立实现的公开 DSP 技术路线）；内置无损格式转换器、多线程曲库完整性补齐，以及支持 125ms 三态动图与三行自适应歌词气泡的芙宁娜桌面宠物。",
			"等化器由 LibVLC 原生實現；空間音訊採用多頻段去相關殘響 + 慢速調變 + 立體聲寬度（獨立實現的公開 DSP 技術路線）；內建無損格式轉換器、多執行緒曲庫完整性補齊，以及支援 125ms 三態動圖與三行自適應歌詞氣泡的芙宁娜桌面寵物。",
			"EQ is natively powered by LibVLC; Spatial Audio uses multi-band decorrelated reverb + slow modulation + stereo width (independent open DSP pipeline); includes lossless Format Converter, multi-threaded Library Integrity Repair, and Furina Desktop Pet with 125ms tri-state GIFs and 3-line adaptive lyric bubbles.",
			"L'égaliseur est géré nativement par LibVLC ; l'audio spatial utilise un pipeline DSP ouvert indépendant ; inclut le convertisseur sans perte, la réparation multithread de la bibliothèque et la mascotte Furina avec GIF 125 ms et bulles de paroles adaptatives sur 3 lignes.",
			"Эквалайзер реализован нативно через LibVLC; пространственный звук использует открытый DSP-конвейер; включает конвертер без потерь, многопоточное восстановление библиотеки и настольного маскота Фурины с 125 мс GIF и 3-строчными облачками текста.",
			"El ecualizador usa LibVLC de forma nativa; el audio espacial utiliza un pipeline DSP abierto independiente; incluye conversor sin pérdida, reparación multihilo de biblioteca y mascota de escritorio de Furina con GIF de 125 ms y burbujas de letras adaptables.",
			"EQ は LibVLC によりネイティブ実装され、空間オーディオは独自 DSP パイプラインを採用。ロスレス変換、マルチスレッド曲庫補完、125ms 3状態 GIF と 3行歌詞吹き出し対応のフリーナデスクトップマスコットを搭載。",
			"이퀄라이저는 LibVLC로 기본 구현되며, 공간 음향은 독립 DSP 파이프라인을 사용합니다. 무손실 포맷 변환기, 멀티스레드 라이브러리 무결성 복구, 125ms 3상태 GIF 및 3줄 가사 말풍선 푸리나 데스크톱 펫을 포함합니다.");
		Add(
			"QQ 音乐元数据与封面接口（非官方）",
			"QQ 音樂中繼資料與封面介面（非官方）",
			"QQ Music Metadata & Cover API (Unofficial)",
			"API Métadonnées & Pochettes QQ Music (Non officielle)",
			"API метаданных и обложек QQ Music (неофициальный)",
			"API de metadatos y portadas de QQ Music (no oficial)",
			"QQ Music メタデータ＆カバー API（非公式）",
			"QQ 뮤직 메타데이터 및 커버 API (비공식)");
		Add(
			"搜索设置...",
			"搜尋設定...",
			"Search settings...",
			"Rechercher...",
			"Поиск настроек...",
			"Buscar ajustes...",
			"設定を検索...",
			"설정 검색...");
		Add(
			"FFmpeg（无损音频格式转换）",
			"FFmpeg（無損音訊格式轉換）",
			"FFmpeg (Lossless Audio Format Conversion)",
			"FFmpeg (Conversion audio sans perte)",
			"FFmpeg (конвертация аудио без потерь)",
			"FFmpeg (conversión de audio sin pérdida)",
			"FFmpeg（ロスレス音声フォーマット変換）",
			"FFmpeg (무손실 오디오 포맷 변환)");
		Add(
			"WinUI 3 · .NET 8 · LibVLC（原生均衡器）· NAudio（实时 DSP）· ATL",
			"WinUI 3 · .NET 8 · LibVLC（原生等化器）· NAudio（即時 DSP）· ATL",
			"WinUI 3 · .NET 8 · LibVLC (Native EQ) · NAudio (Real-time DSP) · ATL",
			"WinUI 3 · .NET 8 · LibVLC (Égaliseur natif) · NAudio (DSP temps réel) · ATL",
			"WinUI 3 · .NET 8 · LibVLC (нативный эквалайзер) · NAudio (DSP в реальном времени) · ATL",
			"WinUI 3 · .NET 8 · LibVLC (ecualizador nativo) · NAudio (DSP en tiempo real) · ATL",
			"WinUI 3 · .NET 8 · LibVLC（ネイティブ EQ）· NAudio（リアルタイム DSP）· ATL",
			"WinUI 3 · .NET 8 · LibVLC (네이티브 EQ) · NAudio (실시간 DSP) · ATL");
		Add("开源库与许可：", "開源函式庫與授權：", "Open Source Libraries & Licenses:", "Bibliothèques open source et licences :", "Библиотеки с открытым исходным кодом и лицензии:", "Bibliotecas de código abierto y licencias:", "オープンソースライブラリとライセンス：", "오픈 소스 라이브러리 및 라이선스:");
		Add("打开崩溃日志文件夹", "開啟當機記錄資料夾", "Open Crash Logs Folder", "Ouvrir le dossier des journaux de plantage", "Открыть папку журналов сбоев", "Abrir carpeta de registros de fallos", "クラッシュログフォルダーを開く", "충돌 로그 폴더 열기");
		Add(
			"均衡器由 LibVLC 原生实现；空间音频采用多频段去相关混响 + 慢速调制 + 立体声宽度（独立实现的公开 DSP 技术路线，不包含第三方插件代码）",
			"等化器由 LibVLC 原生實現；空間音訊採用多頻段去相關殘響 + 慢速調變 + 立體聲寬度（獨立實現的公開 DSP 技術路線，不包含第三方外掛程式程式碼）",
			"The equalizer is natively powered by LibVLC; Spatial Audio uses multi-band decorrelated reverb + slow modulation + stereo width (an independent open DSP pipeline with no third-party plugin code).",
			"L'égaliseur est géré nativement par LibVLC ; l'audio spatial utilise une réverbération décorrélée multibande + modulation lente + largeur stéréo (pipeline DSP indépendant sans code tiers).",
			"Эквалайзер реализован нативно через LibVLC; пространственный звук использует многополосную декоррелированную реверберацию + медленную модуляцию + ширину стерео (независимый открытый DSP-конвейер).",
			"El ecualizador funciona de forma nativa con LibVLC; el audio espacial usa reverberación decorrelacionada multibanda + modulación lenta + amplitud estéreo (pipeline DSP abierto independiente).",
			"イコライザーは LibVLC によりネイティブ実装されており、空間オーディオはマルチバンド無相関リバーブ＋低速変調＋ステレオ幅（サードパーティ製プラグインを含まない独自 DSP 実装）を採用しています。",
			"이퀄라이저는 LibVLC로 기본 구현되었으며, 공간 음향은 다중 대역 비상관 리버브 + 저속 변조 + 스테레오 폭(서드파티 플러그인 코드가 없는 독립 공개 DSP 파이프라인)을 사용합니다.");

		// 桌面宠物（看板娘）
		Add(
			"桌面宠物（看板娘）",
			"桌面寵物（看板娘）",
			"Desktop Pet (Mascot)",
			"Compagnon de bureau (Mascotte)",
			"Настольный питомец (Маскот)",
			"Mascota de escritorio",
			"デスクトップマスコット",
			"데스크톱 펫 (마스코트)");
		Add(
			"看板娘歌词气泡",
			"看板娘歌詞氣泡",
			"Mascot Lyric Bubbles",
			"Bulles de paroles de la mascotte",
			"Облачка текста для маскота",
			"Burbujas de letras de la mascota",
			"マスコット歌詞吹き出し",
			"마스코트 가사 말풍선");
		Add(
			"GIF 播放速度",
			"GIF 播放速度",
			"GIF Playback Speed",
			"Vitesse de lecture GIF",
			"Скорость анимации GIF",
			"Velocidad de reproducción GIF",
			"GIF 再生速度",
			"GIF 재생 속도");
		Add(
			"歌词气泡大小",
			"歌詞氣泡大小",
			"Lyric Bubble Size",
			"Taille des bulles de paroles",
			"Размер облачков текста",
			"Tamaño de burbujas de letras",
			"歌詞吹き出しサイズ",
			"가사 말풍선 크기");
		Add(
			"在桌面悬浮展示芙宁娜动态看板娘，支持律动同步、拖拽定位与快捷播放控制。",
			"在桌面懸浮展示芙寧娜動態看板娘，支援律動同步、拖曳定位與快捷播放控制。",
			"Display an animated Furina mascot floating on your desktop with playback sync, drag positioning, and quick controls.",
			"Affiche une mascotte Furina animée sur votre bureau avec synchronisation de lecture, glisser-déposer et contrôles rapides.",
			"Показывает анимированного маскота Фурины поверх рабочего стола с синхронизацией ритма, перетаскиванием и быстрым управлением.",
			"Muestra una mascota animada de Furina flotando en el escritorio con sincronización de ritmo, arrastre y controles rápidos.",
			"デスクトップにアニメーションするフリーナのマスコットを表示し、再生連動・ドラッグ配置・クイック操作に対応します。",
			"바탕 화면에 움직이는 푸리나 마스코트를 띄워 재생 동기화, 드래그 위치 조정 및 빠른 재생 제어를 지원합니다.");
		Add("已显示", "已顯示", "Visible", "Affiché", "Показан", "Visible", "表示中", "표시됨");
		Add("已隐藏", "已隱藏", "Hidden", "Masqué", "Скрыт", "Oculto", "非表示", "숨겨짐");
		Add("显示看板娘", "顯示看板娘", "Show Mascot", "Afficher la mascotte", "Показать маскота", "Mostrar mascota", "マスコットを表示", "마스코트 표시");
		Add("隐藏看板娘", "隱藏看板娘", "Hide Mascot", "Masquer la mascotte", "Скрыть маскота", "Ocultar mascota", "マスコットを隠す", "마스코트 숨기기");
		Add(
			"显示/隐藏看板娘",
			"顯示/隱藏看板娘",
			"Show/Hide Mascot",
			"Afficher/Masquer la mascotte",
			"Показать/скрыть маскота",
			"Mostrar/ocultar mascota",
			"マスコットを表示/非表示",
			"마스코트 표시/숨기기");
		Add("重置位置", "重設位置", "Reset Position", "Réinitialiser la position", "Сбросить позицию", "Restablecer posición", "位置をリセット", "위치 재설정");
		Add("宠物大小", "寵物大小", "Pet Size", "Taille de la mascotte", "Размер питомца", "Tamaño de mascota", "マスコットサイズ", "펫 크기");
		Add(
			"自定义动画 (GIF)",
			"自訂動畫 (GIF)",
			"Custom Animations (GIF)",
			"Animations personnalisées (GIF)",
			"Свои анимации (GIF)",
			"Animaciones personalizadas (GIF)",
			"カスタムアニメーション (GIF)",
			"사용자 지정 애니메이션 (GIF)");
		Add("待机 GIF", "待機 GIF", "Idle GIF", "GIF inactif", "GIF ожидания", "GIF en reposo", "待機 GIF", "대기 GIF");
		Add("律动 GIF", "律動 GIF", "Groove GIF", "GIF rythme", "GIF ритма", "GIF de ritmo", "リズム GIF", "리듬 GIF");
		Add("点击 GIF", "點擊 GIF", "Click GIF", "GIF clic", "GIF клика", "GIF de clic", "クリック GIF", "클릭 GIF");
		Add("选择 GIF…", "選擇 GIF…", "Choose GIF...", "Choisir un GIF...", "Выбрать GIF...", "Elegir GIF...", "GIF を選択…", "GIF 선택…");
		Add("默认内置", "預設內建", "Built-in Default", "Par défaut intégré", "Встроенный по умолчанию", "Predeterminado integrado", "内蔵デフォルト", "기본 내장");
		Add("1080p (均衡推荐)", "1080p (均衡推薦)", "1080p (Balanced)", "1080p (Équilibré)", "1080p (Сбалансировано)", "1080p (Equilibrado)", "1080p (バランス推奨)", "1080p (균형 권장)");
		Add("720p (性能优先)", "720p (效能優先)", "720p (Performance)", "720p (Performance)", "720p (Производительность)", "720p (Rendimiento)", "720p (パフォーマンス優先)", "720p (성능 우선)");
		Add("JSON 备份文件", "JSON 備份檔案", "JSON Backup File", "Fichier de sauvegarde JSON", "Файл резервной копии JSON", "Archivo de copia de seguridad JSON", "JSON バックアップファイル", "JSON 백업 파일");
		Add(
			"WinUI 3 · .NET 8 · LibVLC（原生解码）· NAudio（WASAPI/ASIO 实时 DSP）· ATL · SkiaSharp · FFmpeg · OPRA 600",
			"WinUI 3 · .NET 8 · LibVLC（原生解碼）· NAudio（WASAPI/ASIO 即時 DSP）· ATL · SkiaSharp · FFmpeg · OPRA 600",
			"WinUI 3 · .NET 8 · LibVLC (Native Decoding) · NAudio (WASAPI/ASIO Real-Time DSP) · ATL · SkiaSharp · FFmpeg · OPRA 600",
			"WinUI 3 · .NET 8 · LibVLC (Décodage natif) · NAudio (DSP temps réel WASAPI/ASIO) · ATL · SkiaSharp · FFmpeg · OPRA 600",
			"WinUI 3 · .NET 8 · LibVLC (нативное декодирование) · NAudio (DSP в реальном времени WASAPI/ASIO) · ATL · SkiaSharp · FFmpeg · OPRA 600",
			"WinUI 3 · .NET 8 · LibVLC (Decodificación nativa) · NAudio (DSP en tiempo real WASAPI/ASIO) · ATL · SkiaSharp · FFmpeg · OPRA 600",
			"WinUI 3 · .NET 8 · LibVLC（ネイティブデコード）· NAudio（WASAPI/ASIO リアルタイム DSP）· ATL · SkiaSharp · FFmpeg · OPRA 600",
			"WinUI 3 · .NET 8 · LibVLC(네이티브 디코딩) · NAudio(WASAPI/ASIO 실시간 DSP) · ATL · SkiaSharp · FFmpeg · OPRA 600");
		Add("切换歌曲时淡入淡出", "切換歌曲時淡入淡出", "Crossfade Between Tracks", "Fondu enchaîné entre les pistes", "Плавный переход между треками", "Fundido cruzado entre pistas", "曲の切り替え時にクロスフェード", "트랙 전환 시 크로스페이드");
		Add(
			"切歌时进行平滑交叉淡入淡出过渡，消除曲目衔接突兀感。",
			"切歌時進行平滑交叉淡入淡出過渡，消除曲目銜接突兀感。",
			"Apply a smooth crossfade transition between tracks for seamless playback.",
			"Applique une transition en fondu enchaîné fluide entre les pistes pour une lecture sans coupure.",
			"Плавный перекрёстный переход между треками для бесшовного воспроизведения.",
			"Aplica una transición suave de fundido cruzado entre pistas para una reproducción continua.",
			"曲の切り替え時に滑らかなクロスフェードを適用し、曲間の違和感をなくします。",
			"트랙 전환 시 부드러운 크로스페이드를 적용하여 끊김 없이 자연스럽게 이어줍니다.");
		Add("动态壁纸", "動態桌布", "Live Wallpaper", "Fond d'écran animé", "Живые обои", "Fondo animado", "ライブ壁紙", "라이브 배경화면");
		Add("原始分辨率", "原始解析度", "Original Resolution", "Résolution d'origine", "Исходное разрешение", "Resolución original", "元の解像度", "원본 해상도");
		Add("启动软件自动播放歌曲", "啟動軟體自動播放歌曲", "Auto-Play on Startup", "Lecture automatique au démarrage", "Автовоспроизведение при запуске", "Reproducción automática al iniciar", "起動時に自動再生", "시작 시 자동 재생");
		Add("启用歌词渐变色", "啟用歌詞漸層色", "Enable Lyrics Gradient", "Activer le dégradé des paroles", "Включить градиент текста", "Activar degradado en las letras", "歌詞のグラデーションを有効にする", "가사 그라데이션 활성화");
		Add(
			"均衡器与实时 DSP 采用独立实现的公开技术路线：含多实例 VST3 并发效果器机架、OPRA 600 耳机知识库与 Mix Assistant V2 智能混音平衡、WSOLA 无失真变速变调、空间声场工作台、8192 点 Insight Pro 频谱分析、32 种实时音效、纯音听力检测与 EQ 补偿联动、音频检查与修复助手、8 语言完整界面本地化、动态壁纸及 6 套可切换角色桌面宠物。",
			"等化器與即時 DSP 採用獨立實作的公開技術路線：含多實例 VST3 並發效果器機架、OPRA 600 耳機知識庫與 Mix Assistant V2 智慧混音平衡、WSOLA 無失真變速變調、空間聲場工作台、8192 點 Insight Pro 頻譜分析、32 種即時音效、純音聽力檢測與 EQ 補償連動、音訊檢查與修復助手、8 語言完整介面本地化、動態桌布及 6 套可切換角色桌面寵物。",
			"The equalizer and real-time DSP are independently built on open technical foundations: concurrent multi-instance VST3 rack, OPRA 600 headphone database with Mix Assistant V2 smart balance, WSOLA lossless speed/pitch shifting, Spatial Soundstage Studio, 8192-point Insight Pro spectrum analysis, 32 real-time audio effects, pure-tone hearing test with linked EQ compensation, Audio Check & Repair Assistant, full 8-language UI localization, Live Wallpaper, and 6 switchable desktop pet characters.",
			"L'égaliseur et le DSP temps réel reposent sur une architecture technique ouverte et indépendante : rack VST3 multi-instance simultané, base de casques OPRA 600 avec équilibrage intelligent Mix Assistant V2, changement de vitesse/hauteur sans perte WSOLA, studio de scène spatiale, analyse spectrale Insight Pro à 8192 points, 32 effets temps réel, test auditif par sons purs lié à la compensation EQ, assistant de vérification et réparation audio, localisation complète en 8 langues, fond d'écran animé et 6 mascottes de bureau interchangeables.",
			"Эквалайзер и DSP реального времени созданы независимо на открытых технологиях: многоэкземплярная стойка VST3, база наушников OPRA 600 с интеллектуальным балансом Mix Assistant V2, изменение темпа и тональности без потерь WSOLA, студия пространственной сцены, 8192-точечный анализатор спектра Insight Pro, 32 эффекта реального времени, тональный тест слуха со связанной коррекцией EQ, помощник проверки и восстановления аудио, полная локализация на 8 языков, живые обои и 6 сменных настольных питомцев.",
			"El ecualizador y el DSP en tiempo real están implementados de forma independiente sobre bases técnicas abiertas: rack VST3 concurrente multi-instancia, base de datos de auriculares OPRA 600 con balance inteligente Mix Assistant V2, cambio de velocidad y tono sin pérdidas WSOLA, estudio de escena espacial, análisis espectral Insight Pro de 8192 puntos, 32 efectos en tiempo real, prueba auditiva de tonos puros vinculada a compensación EQ, asistente de verificación y reparación de audio, localización completa en 8 idiomas, fondo animado y 6 personajes intercambiables de mascota de escritorio.",
			"イコライザーとリアルタイム DSP は独自の公開技術ルートで実装されています：マルチインスタンス VST3 ラック、OPRA 600 ヘッドホンデータベースと Mix Assistant V2 スマートミックスバランス、WSOLA ロスレス速度・ピッチ変換、空間音場スタジオ、8192 点 Insight Pro スペクトラム解析、32 種のリアルタイムエフェクト、純音聴力テストと EQ 補正連動、オーディオ診断・修復アシスタント、8 言語フルローカライズ、ライブ壁紙、6 種類の切替可能なデスクトップペットを搭載。",
			"이퀄라이저와 실시간 DSP는 독자 구현된 공개 기술 기반으로 설계되었습니다: 다중 인스턴스 VST3 랙, OPRA 600 헤드폰 데이터베이스 및 Mix Assistant V2 스마트 믹스 밸런스, WSOLA 무손실 속도/음정 변환, 공간 음장 스튜디오, 8192포인트 Insight Pro 스펙트럼 분석, 32종 실시간 오디오 효과, 순음 청력 테스트 및 EQ 보정 연동, 오디오 검사 및 복구 도우미, 8개 언어 전체 현지화, 라이브 배경화면 및 6종 캐릭터 전환 가능 데스크톱 펫을 포함합니다.");
		Add("备份与重置", "備份與重設", "Backup & Reset", "Sauvegarde et réinitialisation", "Резервное копирование и сброс", "Copia de seguridad y restablecimiento", "バックアップとリセット", "백업 및 초기화");
		Add("备份间隔", "備份間隔", "Backup Interval", "Intervalle de sauvegarde", "Интервал резервного копирования", "Intervalo de copia", "バックアップ間隔", "백업 간격");
		Add("导入动态壁纸 (.gif / 视频)", "匯入動態桌布 (.gif / 影片)", "Import Live Wallpaper (.gif / Video)", "Importer un fond d'écran animé (.gif / Vidéo)", "Импортировать живые обои (.gif / видео)", "Importar fondo animado (.gif / Vídeo)", "ライブ壁紙をインポート (.gif / 動画)", "라이브 배경화면 가져오기 (.gif / 동영상)");
		Add("导入失败：{0}", "匯入失敗：{0}", "Import failed: {0}", "Échec de l'importation : {0}", "Ошибка импорта: {0}", "Error al importar: {0}", "インポートに失敗しました: {0}", "가져오기 실패: {0}");
		Add("导入自定义字体 (.ttf / .otf)", "匯入自訂字體 (.ttf / .otf)", "Import Custom Font (.ttf / .otf)", "Importer une police personnalisée (.ttf / .otf)", "Импортировать свой шрифт (.ttf / .otf)", "Importar fuente personalizada (.ttf / .otf)", "カスタムフォントをインポート (.ttf / .otf)", "사용자 지정 글꼴 가져오기 (.ttf / .otf)");
		Add("导入设置备份（新设备迁移）", "匯入設定備份（新裝置遷移）", "Import Settings Backup (Device Migration)", "Importer une sauvegarde des paramètres (migration)", "Импорт резервной копии настроек (перенос на новое устройство)", "Importar copia de ajustes (migración de dispositivo)", "設定バックアップをインポート（新デバイス移行）", "설정 백업 가져오기(새 기기 마이그레이션)");
		Add("导出设置备份", "匯出設定備份", "Export Settings Backup", "Exporter la sauvegarde des paramètres", "Экспорт резервной копии настроек", "Exportar copia de ajustes", "設定バックアップをエクスポート", "설정 백업 내보내기");
		Add(
			"将清理本地封面缓存文件、移除路径已失效的曲目索引并压缩 SQLite 曲库数据库（不会删除磁盘上的原始音乐文件）。是否继续？",
			"將清理本機封面快取檔案、移除路徑已失效的曲目索引並壓縮 SQLite 曲庫資料庫（不會刪除磁碟上的原始音樂檔案）。是否繼續？",
			"This will clear local cover cache files, remove broken track path entries, and compact the SQLite library database (original audio files on disk will not be deleted). Continue?",
			"Cette action nettoiera le cache local des pochettes, supprimera les entrées de pistes introuvables et compactera la base SQLite de la bibliothèque (les fichiers audio d'origine sur le disque ne seront pas supprimés). Continuer ?",
			"Локальный кэш обложек будет очищен, недействительные пути треков удалены, а база данных библиотеки SQLite сжата (исходные аудиофайлы на диске не будут затронуты). Продолжить?",
			"Se limpiará la caché local de carátulas, se eliminarán los índices de pistas con rutas no válidas y se compactará la base de datos SQLite de la biblioteca (no se borrarán los archivos de música originales del disco). ¿Continuar?",
			"ローカルのジャケット画像キャッシュを削除し、無効なパスの楽曲インデックスを整理して SQLite ライブラリデータベースを最適化します（ディスク上の元の音楽ファイルは削除されません）。続行しますか？",
			"로컬 앨범 아트 캐시 파일을 정리하고, 경로가 유효하지 않은 트랙 인덱스를 제거하며, SQLite 라이브러리 데이터베이스를 압축합니다(디스크의 원본 음악 파일은 삭제되지 않습니다). 계속하시겠습니까?");
		Add(
			"已导入备份（已自动重置本机声卡与失效路径适配新设备）：{0}",
			"已匯入備份（已自動重設本機音效卡與失效路徑以適配新裝置）：{0}",
			"Backup imported (local audio devices and invalid paths reset for this device): {0}",
			"Sauvegarde importée (périphériques audio locaux et chemins invalides réinitialisés pour cet appareil) : {0}",
			"Резервная копия импортирована (локальные аудиоустройства и недействительные пути сброшены для нового устройства): {0}",
			"Copia importada (dispositivos de audio locales y rutas no válidas restablecidos para este equipo): {0}",
			"バックアップをインポートしました（新しいデバイスに合わせてオーディオデバイスと無効なパスを自動リセット済み）：{0}",
			"백업을 가져왔습니다(새 기기에 맞게 로컬 오디오 장치 및 유효하지 않은 경로 자동 초기화): {0}");
		Add("已导出设置备份至：{0}", "已匯出設定備份至：{0}", "Settings backup exported to: {0}", "Sauvegarde des paramètres exportée vers : {0}", "Резервная копия настроек экспортирована в: {0}", "Copia de ajustes exportada a: {0}", "設定バックアップをエクスポートしました：{0}", "설정 백업을 내보냈습니다: {0}");
		Add(
			"当 WASAPI 独占模式初始化失败或设备异常中断时，自动回退至共享模式保证连续出声。",
			"當 WASAPI 獨佔模式初始化失敗或裝置異常中斷時，自動回退至共用模式以確保連續出聲。",
			"Automatically fall back to Shared Mode if WASAPI Exclusive initialization fails or the device disconnects unexpectedly.",
			"Bascule automatiquement en mode partagé si l'initialisation du mode exclusif WASAPI échoue ou si le périphérique se déconnecte.",
			"Автоматически переключаться в общий режим при сбое инициализации эксклюзивного режима WASAPI или обрыве устройства.",
			"Cambia automáticamente al modo compartido si falla la inicialización del modo exclusivo WASAPI o se interrumpe el dispositivo.",
			"WASAPI 排他モードの初期化失敗やデバイスの予期しない切断時に、自動的に共有モードへフォールバックして再生を継続します。",
			"WASAPI 단독 모드 초기화에 실패하거나 장치가 예기치 않게 중단되면 자동으로 공유 모드로 전환하여 끊김 없이 재생합니다.");
		Add("当前使用系统字库字体", "目前使用系統字庫字體", "Using System Font", "Police système utilisée", "Используется системный шрифт", "Usando fuente del sistema", "現在のシステムフォントを使用中", "현재 시스템 글꼴 사용 중");
		Add("当前播放歌词高亮", "目前播放歌詞醒目提示", "Active Lyric Highlight", "Surlignage de la ligne active", "Подсветка текущей строки", "Resaltado de línea actual", "再生中の歌詞ハイライト", "현재 재생 가사 강조");
		Add("恢复系统字体", "恢復系統字體", "Restore System Font", "Rétablir la police système", "Восстановить системный шрифт", "Restaurar fuente del sistema", "システムフォントに戻す", "시스템 글꼴 복원");
		Add(
			"打开 FurinaPlayer 后自动继续播放上次曲目或曲库首曲。",
			"開啟 FurinaPlayer 後自動繼續播放上次曲目或曲庫首曲。",
			"Automatically resume the last track or play the first library track when FurinaPlayer starts.",
			"Reprend automatiquement la dernière piste ou lance le premier titre de la bibliothèque au démarrage de FurinaPlayer.",
			"Автоматически продолжать последний трек или воспроизводить первый трек библиотеки при запуске FurinaPlayer.",
			"Reanuda automáticamente la última pista o reproduce la primera de la biblioteca al abrir FurinaPlayer.",
			"FurinaPlayer の起動時に前回の曲またはライブラリの最初の曲を自動的に再生します。",
			"FurinaPlayer 시작 시 마지막으로 듣던 곡이나 라이브러리의 첫 곡을 자동으로 재생합니다.");
		Add("打开自动备份目录", "開啟自動備份目錄", "Open Auto-Backup Folder", "Ouvrir le dossier des sauvegardes auto", "Открыть папку авторезервирования", "Abrir carpeta de copias automáticas", "自動バックアップフォルダを開く", "자동 백업 폴더 열기");
		Add("按时间周期 (天)", "依時間週期 (天)", "By Time Interval (Days)", "Par intervalle de temps (jours)", "По времени (дни)", "Por intervalo de tiempo (días)", "期間ごと (日)", "시간 주기별 (일)");
		Add("按软件启动频率 (次)", "依軟體啟動頻率 (次)", "By Launch Count (Times)", "Par fréquence de lancement (fois)", "По числу запусков (раз)", "Por frecuencia de inicio (veces)", "起動回数ごと (回)", "실행 횟수별 (회)");
		Add("播放帧率 (FPS)", "播放幀率 (FPS)", "Playback Frame Rate (FPS)", "Fréquence d'images (FPS)", "Частота кадров (FPS)", "Velocidad de fotogramas (FPS)", "再生フレームレート (FPS)", "재생 프레임 속도 (FPS)");
		Add("播放歌曲时保持设备唤醒", "播放歌曲時保持裝置喚醒", "Keep Device Awake During Playback", "Maintenir l'appareil éveillé pendant la lecture", "Не давать устройству засыпать при воспроизведении", "Mantener el dispositivo activo durante la reproducción", "再生中はデバイスのスリープを防止", "재생 중 기기 절전 방지");
		Add(
			"支持导出全部设置与偏好至备份文件、迁移导入至新设备，或按周期/启动频率自动备份。",
			"支援匯出全部設定與偏好至備份檔案、遷移匯入至新裝置，或依週期/啟動頻率自動備份。",
			"Export all settings and preferences to a backup file, import to migrate to a new device, or schedule automatic backups by interval or launch count.",
			"Exportez tous les paramètres et préférences vers un fichier, importez-les sur un nouvel appareil ou planifiez des sauvegardes automatiques par intervalle ou nombre de lancements.",
			"Экспортируйте все настройки и предпочтения в файл, переносите их на новое устройство или настройте авторезервирование по расписанию или числу запусков.",
			"Exporta todos los ajustes y preferencias a un archivo, impórtalos para migrar a un nuevo dispositivo o programa copias automáticas por intervalo o número de inicios.",
			"すべての設定と環境設定をバックアップファイルにエクスポート、新しいデバイスへの移行インポート、または期間/起動回数ごとの自動バックアップに対応しています。",
			"모든 설정과 기본 설정을 백업 파일로 내보내거나 새 기기로 가져와 마이그레이션하고, 주기 또는 실행 횟수에 따라 자동 백업할 수 있습니다.");
		Add(
			"曲库缓存已清空：清理封面缓存 {0} 个（释放 {1:0.##} MB），移除失效曲目索引 {2} 条。",
			"曲庫快取已清空：清理封面快取 {0} 個（釋放 {1:0.##} MB），移除失效曲目索引 {2} 條。",
			"Library cache cleared: {0} cover cache file(s) removed ({1:0.##} MB freed), {2} broken track index entry(ies) removed.",
			"Cache de la bibliothèque vidé : {0} pochette(s) supprimée(s) ({1:0.##} Mo libérés), {2} entrée(s) de piste invalide(s) retirée(s).",
			"Кэш библиотеки очищен: удалено файлов обложек {0} (освобождено {1:0.##} МБ), удалено недействительных записей треков {2}.",
			"Caché de biblioteca limpiada: {0} archivo(s) de carátula eliminado(s) ({1:0.##} MB liberados), {2} índice(s) de pista no válidos eliminados.",
			"ライブラリキャッシュを消去しました：ジャケットキャッシュ {0} 件を削除（{1:0.##} MB 解放）、無効な楽曲インデックス {2} 件を除去しました。",
			"라이브러리 캐시를 비웠습니다: 앨범 아트 캐시 {0}개 정리({1:0.##} MB 확보), 유효하지 않은 트랙 인덱스 {2}개 제거.");
		Add(
			"未选择动态壁纸 (.gif / .mp4 / .webm / .mkv / .mov)",
			"未選擇動態桌布 (.gif / .mp4 / .webm / .mkv / .mov)",
			"No live wallpaper selected (.gif / .mp4 / .webm / .mkv / .mov)",
			"Aucun fond d'écran animé sélectionné (.gif / .mp4 / .webm / .mkv / .mov)",
			"Живые обои не выбраны (.gif / .mp4 / .webm / .mkv / .mov)",
			"No se ha seleccionado ningún fondo animado (.gif / .mp4 / .webm / .mkv / .mov)",
			"ライブ壁紙が選択されていません (.gif / .mp4 / .webm / .mkv / .mov)",
			"선택된 라이브 배경화면 없음 (.gif / .mp4 / .webm / .mkv / .mov)");
		Add("桌宠歌词外观样式", "桌寵歌詞外觀樣式", "Desktop Pet Lyrics Style", "Style des paroles de la mascotte", "Стиль текста песен питомца", "Estilo de letras de la mascota", "デスクトップペット歌詞のスタイル", "데스크톱 펫 가사 스타일");
		Add("歌词文字颜色", "歌詞文字顏色", "Lyrics Text Color", "Couleur du texte des paroles", "Цвет текста песен", "Color del texto de las letras", "歌詞の文字色", "가사 텍스트 색상");
		Add("歌词透明度", "歌詞透明度", "Lyrics Opacity", "Opacité des paroles", "Прозрачность текста", "Opacidad de las letras", "歌詞の不透明度", "가사 투명도");
		Add("正在清理曲库缓存与压缩数据库...", "正在清理曲庫快取與壓縮資料庫...", "Clearing library cache and compacting database...", "Nettoyage du cache et compactage de la base de données...", "Очистка кэша библиотеки и сжатие базы данных...", "Limpiando caché de biblioteca y compactando la base de datos...", "ライブラリキャッシュの消去とデータベースの最適化を実行中...", "라이브러리 캐시 정리 및 데이터베이스 압축 중...");
		Add("每 {0} 天", "每 {0} 天", "Every {0} day(s)", "Tous les {0} jour(s)", "Каждые {0} дн.", "Cada {0} día(s)", "{0} 日ごと", "{0}일마다");
		Add("每 {0} 次启动", "每 {0} 次啟動", "Every {0} launch(es)", "Tous les {0} lancement(s)", "Каждые {0} запуск(ов)", "Cada {0} inicio(s)", "{0} 回起動ごと", "{0}회 실행마다");
		Add("测试性功能", "測試性功能", "Experimental Features", "Fonctionnalités expérimentales", "Экспериментальные функции", "Funciones experimentales", "実験的な機能", "실험적 기능");
		Add("清空曲库缓存", "清空曲庫快取", "Clear Library Cache", "Vider le cache de la bibliothèque", "Очистить кэш библиотеки", "Limpiar caché de biblioteca", "ライブラリキャッシュを消去", "라이브러리 캐시 비우기");
		Add("渐变副色", "漸層副色", "Gradient Secondary Color", "Couleur secondaire du dégradé", "Второй цвет градиента", "Color secundario del degradado", "グラデーションの副色", "그라데이션 보조 색상");
		Add("目标分辨率 (自适应窗口缩放)", "目標解析度 (自適應視窗縮放)", "Target Resolution (Adaptive Window Scaling)", "Résolution cible (mise à l'échelle adaptative)", "Целевое разрешение (адаптивное масштабирование)", "Resolución objetivo (escala adaptable a la ventana)", "目標解像度 (ウィンドウに合わせて自動スケーリング)", "목표 해상도(창 크기에 맞게 자동 조절)");
		Add("立即清理", "立即清理", "Clean Now", "Nettoyer maintenant", "Очистить сейчас", "Limpiar ahora", "今すぐクリーンアップ", "지금 정리");
		Add("系统歌词字体", "系統歌詞字體", "System Lyrics Font", "Police système des paroles", "Системный шрифт текста", "Fuente del sistema para letras", "システム歌詞フォント", "시스템 가사 글꼴");
		Add("自动备份策略", "自動備份策略", "Auto-Backup Policy", "Stratégie de sauvegarde automatique", "Политика авторезервирования", "Política de copia automática", "自動バックアップポリシー", "자동 백업 정책");
		Add("自动备份软件设置与首选项", "自動備份軟體設定與偏好設定", "Auto-Backup App Settings & Preferences", "Sauvegarde automatique des paramètres", "Автоматическое резервирование настроек", "Copia automática de ajustes y preferencias", "アプリ設定と環境設定を自動バックアップ", "앱 설정 및 기본 설정 자동 백업");
		Add("自定义字体：{0}", "自訂字體：{0}", "Custom Font: {0}", "Police personnalisée : {0}", "Свой шрифт: {0}", "Fuente personalizada: {0}", "カスタムフォント：{0}", "사용자 지정 글꼴: {0}");
		Add("记忆播放进度", "記憶播放進度", "Remember Playback Progress", "Mémoriser la progression de lecture", "Запоминать позицию воспроизведения", "Recordar progreso de reproducción", "再生位置を記憶", "재생 진행 상태 기억");
		Add(
			"退出时自动保存当前曲目、播放队列与时间位置，下次启动时恢复。",
			"結束時自動儲存目前曲目、播放佇列與時間位置，下次啟動時恢復。",
			"Automatically save the current track, queue, and playback position on exit and restore on next launch.",
			"Enregistre automatiquement la piste actuelle, la file d'attente et la position à la fermeture pour les restaurer au prochain lancement.",
			"Автоматически сохранять текущий трек, очередь и позицию при выходе и восстанавливать при следующем запуске.",
			"Guarda automáticamente la pista actual, la cola y la posición al salir para restaurarlas en el próximo inicio.",
			"終了時に現在の曲、再生キュー、再生位置を自動保存し、次回起動時に復元します。",
			"종료 시 현재 트랙, 재생 대기열 및 재생 위치를 자동으로 저장하고 다음 실행 시 복원합니다.");
		Add("音频独占播放不稳定自动切共享", "音訊獨佔播放不穩定時自動切換至共用模式", "Auto-Fallback to Shared Mode on Exclusive Instability", "Bascule auto en mode partagé si le mode exclusif est instable", "Автопереключение в общий режим при сбое эксклюзивного", "Cambio automático a modo compartido si falla el modo exclusivo", "排他モードが不安定な場合は自動で共有モードへ切替", "단독 모드 불안정 시 자동으로 공유 모드로 전환");
		Add("高亮颜色", "醒目提示顏色", "Highlight Color", "Couleur de surlignage", "Цвет подсветки", "Color de resaltado", "ハイライト色", "강조 색상");
		Add("专业音频工作室暗色高对比监听风格。", "專業音訊工作室暗色高對比監聽風格。", "Pro audio studio dark high-contrast monitoring style.", "Style studio audio professionnel sombre à contraste élevé.", "Тёмный высококонтрастный стиль профессионального аудиомониторинга.", "Estilo de monitoreo oscuro de alto contraste para estudio de audio profesional.", "プロ仕様のオーディオスタジオ向けダーク高コントラストモニタリングスタイル。", "프로 오디오 스튜디오 다크 고대비 모니터링 스타일.");
		Add("保留经典蓝紫主色，以低饱和灰阶区分背景与面板。", "保留經典藍紫主色，以低飽和灰階區分背景與面板。", "Retains the classic blue-violet primary accent with low-saturation grayscale separating background and panels.", "Conserve le bleu-violet classique avec des niveaux de gris peu saturés pour distinguer l'arrière-plan des panneaux.", "Сохраняет классический сине-фиолетовый акцент с приглушёнными серыми тонами для разделения фона и панелей.", "Mantiene el azul violáceo clásico con grises poco saturados para distinguir el fondo de los paneles.", "クラシックな青紫のメインカラーを残し、低彩度のグレースケールで背景とパネルを区分けします。", "클래식한 청자색 주 색상을 유지하고 저채도 그레이스케일로 배경과 패널을 구분합니다.");
		Add("午夜霓虹", "午夜霓虹", "Midnight Neon", "Néon de minuit", "Полуночный неон", "Neón de medianoche", "ミッドナイトネオン", "미드나잇 네온");
		Add("奶白粉底配樱粉强调。", "奶白粉底配櫻粉強調。", "Creamy white base with sakura pink accents.", "Base blanc crème avec accents rose sakura.", "Кремово-белая основа с нежно-розовыми акцентами сакуры.", "Base blanco crema con acentos rosa sakura.", "クリーミーな白ベースに桜ピンクのアクセント。", "크리미한 화이트 바탕에 벚꽃 핑크 포인트.");
		Add("宣纸墨韵", "宣紙墨韻", "Rice Paper & Ink", "Papier de riz et encre", "Рисовая бумага и тушь", "Papel de arroz y tinta", "和紙と墨韻", "선지 먹향");
		Add("我的主题", "我的主題", "My Theme", "Mon thème", "Моя тема", "Mi tema", "マイテーマ", "내 테마");
		Add("抹茶奶油", "抹茶奶油", "Matcha Cream", "Crème matcha", "Матча-крем", "Crema de matcha", "抹茶クリーム", "말차 크림");
		Add("抹茶绿和奶油黄，更安静耐看。", "抹茶綠和奶油黃，更安靜耐看。", "Matcha green and cream yellow for a calmer, timeless look.", "Vert matcha et jaune crème pour un rendu plus doux et intemporel.", "Матча-зелёный и сливочно-жёлтый — спокойно и приятно для глаз.", "Verde matcha y amarillo crema para un aspecto más sereno y agradable.", "抹茶グリーンとクリームイエローの落ち着いた飽きのこない配色。", "말차 그린과 크림 옐로우로 더 차분하고 질리지 않는 색감.");
		Add("星海琉璃", "星海琉璃", "Starlight Azure", "Azur étoilé", "Звёздный лазурит", "Lapislázuli estelar", "星海の瑠璃", "별바다 유리");
		Add("晨曦薄雾", "晨曦薄霧", "Morning Mist", "Brume matinale", "Утренний туман", "Niebla matinal", "朝霧", "아침 안개");
		Add("晴空飞羽", "晴空飛羽", "Skyward Plume", "Plume d'azur", "Небесное перо", "Pluma celeste", "晴空の羽", "맑은 하늘 깃털");
		Add("智能生成并校验对比度，保证文字和按钮清晰可读。", "智慧產生並校驗對比度，確保文字與按鈕清晰可讀。", "Smartly generates and validates contrast to ensure text and buttons remain legible.", "Génère et vérifie intelligemment le contraste pour garantir la lisibilité des textes et boutons.", "Умная генерация и проверка контрастности для чёткой читаемости текста и кнопок.", "Genera y valida el contraste de forma inteligente para garantizar la legibilidad de textos y botones.", "コントラストを自動生成・検証し、文字やボタンの視認性を確保します。", "대비를 스마트하게 생성 및 검증하여 텍스트와 버튼이 선명하게 읽히도록 보장합니다.");
		Add("暗夜紫黑背景配流光霓虹强调。", "暗夜紫黑背景配流光霓虹強調。", "Dark midnight purple-black backdrop with glowing neon accents.", "Fond noir-violet nocturne avec accents néon lumineux.", "Тёмный ночной пурпурно-чёрный фон с сияющими неоновыми акцентами.", "Fondo negro violáceo nocturno con acentos neón luminosos.", "漆黒のパープルブラック背景に輝くネオンのアクセント。", "어두운 퍼플 블랙 배경에 빛나는 네온 포인트.");
		Add("暮光桃雾", "暮光桃霧", "Twilight Peach Mist", "Brume pêche crépusculaire", "Сумеречный персик", "Bruma melocotón", "黄昏ピーチミスト", "황혼 피치 미스트");
		Add("松烟墨玉", "松煙墨玉", "Pine Soot Jade", "Jade d'encre de pin", "Сосновая тушь и нефрит", "Jade de tinta de pino", "松煙墨玉", "송연 먹옥");
		Add("极简纯白", "極簡純白", "Minimalist Pure White", "Blanc pur minimaliste", "Минималистичный белый", "Blanco puro minimalista", "ミニマルピュアホワイト", "미니멀 퓨어 화이트");
		Add("枫丹水神", "楓丹水神", "Fontaine Hydro Archon", "Archon Hydro de Fontaine", "Гидро Архонт Фонтейна", "Arconte Hydro de Fontaine", "フォンテーヌ水神", "폰타인 물의 신");
		Add("樱粉奶霜", "櫻粉奶霜", "Sakura Frosting", "Glaçage sakura", "Крем сакуры", "Crema sakura", "桜クリーム", "벚꽃 생크림");
		Add("母带暗房", "母帶暗房", "Mastering Darkroom", "Chambre noire mastering", "Мастеринг-студия", "Cuarto oscuro de máster", "マスタリング暗室", "마스터링 암실");
		Add("深海曜石", "深海曜石", "Abyssal Obsidian", "Obsidienne abyssale", "Глубоководный обсидиан", "Obsidiana abisal", "深海オブシディアン", "심해 흑요석");
		Add("深邃海渊蓝黑底色，柔和护眼。", "深邃海淵藍黑底色，柔和護眼。", "Deep abyssal blue-black base, gentle on the eyes.", "Base bleu-noir abyssal profond, douce pour les yeux.", "Глубокий сине-чёрный фон бездны, мягкий для глаз.", "Base azul oscuro abisal, suave para la vista.", "深い海淵のブルーブラック基調で目に優しい配色。", "깊은 심해 블루블랙 바탕, 눈이 편안한 색감.");
		Add("温润和纸质感配水墨灰蓝强调。", "溫潤和紙質感配水墨灰藍強調。", "Warm washi paper texture with ink slate-blue accents.", "Texture papier washi chaleureuse avec accents bleu-gris d'encre.", "Тёплая текстура бумаги васи с серо-синими акцентами туши.", "Textura cálida de papel washi con acentos azul grisáceo tinta.", "温かみのある和紙質感に水墨グレーブルーのアクセント。", "따뜻한 한지 질감에 수묵 회청색 포인트.");
		Add("珊瑚浅滩", "珊瑚淺灘", "Coral Shoal", "Haut-fond corallien", "Коралловая отмель", "Arrecife de coral", "珊瑚の浅瀬", "산호 여울");
		Add("琥珀暖金与香槟白渐变格调。", "琥珀暖金與香檳白漸層格調。", "Warm amber gold and champagne white gradient style.", "Dégradé élégant or ambré chaud et blanc champagne.", "Тёплый янтарно-золотой и шампанский белый градиент.", "Estilo degradado en oro ámbar cálido y blanco champán.", "温かなアンバーゴールドとシャンパンホワイトのグラデーション。", "따뜻한 앰버 골드와 샴페인 화이트 그라데이션.");
		Add("用户自定义专属主题配色预设。", "使用者自訂專屬主題配色預設。", "User-customized exclusive theme color preset.", "Préréglage de palette de thème personnalisé.", "Пользовательская эксклюзивная цветовая палитра темы.", "Preajuste de paleta de tema personalizado por el usuario.", "ユーザー独自のカスタムテーマ配色プリセット。", "사용자 지정 전용 테마 색상 프리셋.");
		Add("精密仪器级深灰金属质感与翠绿指示。", "精密儀器級深灰金屬質感與翠綠指示。", "Precision instrument-grade dark gray metallic finish with emerald indicators.", "Finition métallique gris foncé de précision avec indicateurs émeraude.", "Тёмно-серый металлик точных приборов с изумрудными индикаторами.", "Acabado metálico gris oscuro de precisión con indicadores esmeralda.", "精密機器のようなダークグレーメタリック質感とエメラルドのインジケーター。", "정밀 기기급 다크 그레이 메탈 질감과 에메랄드 인디케이터.");
		Add("紫晶幻梦", "紫晶幻夢", "Amethyst Dream", "Rêve d'améthyste", "Аметистовый сон", "Sueño amatista", "アメジストドリーム", "자수정 꿈");
		Add("纯净高对比度的现代极简浅色面板。", "純淨高對比度的現代極簡淺色面板。", "Clean, high-contrast modern minimalist light panel.", "Panneau clair minimaliste moderne, épuré et à contraste élevé.", "Чистая высококонтрастная современная светлая панель в стиле минимализм.", "Panel claro minimalista moderno, limpio y de alto contraste.", "ピュアで高コントラストなモダンミニマルライトパネル。", "깨끗하고 대비가 높은 모던 미니멀 라이트 패널.");
		Add("经典", "經典", "Classic", "Classique", "Классика", "Clásico", "クラシック", "클래식");
		Add("老版 FurinaPlayer 的暖粉渐变感。", "舊版 FurinaPlayer 的暖粉漸層感。", "Warm pink gradient aesthetic of classic FurinaPlayer.", "Dégradé rose chaleureux du FurinaPlayer classique.", "Тёплый розовый градиент в духе старого FurinaPlayer.", "Degradado rosa cálido del antiguo FurinaPlayer.", "旧版 FurinaPlayer の温かなピンクグラデーション感。", "구버전 FurinaPlayer의 따뜻한 핑크 그라데이션 감성.");
		Add("自定义主题配色预设。", "自訂主題配色預設。", "Custom theme color preset.", "Préréglage de couleurs de thème personnalisé.", "Пользовательский цветовой пресет темы.", "Preajuste de colores de tema personalizado.", "カスタムテーマ配色プリセット。", "사용자 지정 테마 색상 프리셋.");
		Add("芙宁娜专属水神蓝白晶莹配色。", "芙寧娜專屬水神藍白晶瑩配色。", "Furina's signature Hydro Archon crystalline blue-and-white palette.", "Palette cristalline bleu et blanc signature de Furina, l'Archon Hydro.", "Фирменная кристально-сине-белая палитра Фурины, Гидро Архонта.", "Paleta cristalina azul y blanca exclusiva de Furina, Arconte Hydro.", "フリーナ専用の水神ブルー＆ホワイトの澄んだ配色。", "푸리나 전용 물의 신 블루 & 화이트 크리스탈 배색.");
		Add("莓紫云白，带一点梦幻粉光。", "莓紫雲白，帶一點夢幻粉光。", "Berry violet and cloud white with a touch of dreamy pink glow.", "Violet baie et blanc nuage avec une touche de lueur rose rêveuse.", "Ягодно-фиолетовый и облачно-белый с лёгким мечтательным розовым сиянием.", "Violeta baya y blanco nube con un toque de brillo rosa de ensueño.", "ベリーパープルとクラウドホワイトに、ほんのり夢見心地のピンクの光。", "베리 퍼플과 클라우드 화이트에 몽환적인 핑크빛 터치.");
		Add("落日鎏金", "落日鎏金", "Sunset Gild", "Or du crépuscule", "Закатная позолота", "Ocaso dorado", "落日の鎏金", "석양의 금빛");
		Add("蓝莓星糖", "藍莓星糖", "Blueberry Konpeito", "Sucre d'étoile myrtille", "Черничный леденец", "Caramelo de arándano", "ブルーベリー金平糖", "블루베리 별사탕");
		Add("薄荷绿、奶油白和一点桃粉。", "薄荷綠、奶油白和一點桃粉。", "Mint green, cream white, and a hint of peach pink.", "Vert menthe, blanc crème et une pointe de rose pêche.", "Мятно-зелёный, сливочно-белый и капля персиково-розового.", "Verde menta, blanco crema y un toque rosa melocotón.", "ミントグリーン、クリームホワイトに少しのピーチピンク。", "민트 그린, 크림 화이트, 그리고 살짝의 피치 핑크.");
		Add("薄荷软糖", "薄荷軟糖", "Mint Gummy", "Bonbon menthe", "Мятный мармелад", "Gominola de menta", "ミントグミ", "민트 젤리");
		Add("蜜桃橙和苏打青的轻快组合。", "蜜桃橙和蘇打青的輕快組合。", "A breezy blend of peach orange and soda cyan.", "Un mélange léger d'orange pêche et de cyan soda.", "Лёгкое сочетание персиково-оранжевого и мятно-голубого содовой.", "Una combinación fresca de naranja melocotón y cian soda.", "ピーチオレンジとソーダシアンの軽やかな組み合わせ。", "피치 오렌지와 소다 시안의 산뜻한 조합.");
		Add("蜜桃苏打", "蜜桃蘇打", "Peach Soda", "Soda pêche", "Персиковая содовая", "Soda de melocotón", "ピーチソーダ", "피치 소다");
		Add("钛灰监听", "鈦灰監聽", "Titanium Monitor", "Moniteur titane", "Титановый монитор", "Monitor titanio", "チタングレーモニター", "티타늄 모니터");
		Add("青柠微风", "青檸微風", "Lime Breeze", "Brise citron vert", "Лаймовый бриз", "Brisa de lima", "ライムブリーズ", "라임 브리즈");
		Add("鸢尾流光", "鳶尾流光", "Iris Shimmer", "Éclat d'iris", "Сияние ириса", "Destello de iris", "アイリスシマー", "아이리스 쉬머");
		Add("FurinaPlayer · 全格式无损音乐播放器", "FurinaPlayer · 全格式無損音樂播放器", "FurinaPlayer · All-Format Lossless Music Player", "FurinaPlayer · Lecteur audio sans perte tous formats", "FurinaPlayer · Всеформатный Lossless-плеер", "FurinaPlayer · Reproductor de música sin pérdida multiformato", "FurinaPlayer · 全フォーマット対応ロスレス音楽プレーヤー", "FurinaPlayer · 전 포맷 무손실 음악 플레이어");
		Add("WinUI 3 · .NET 8 · LibVLC（原生解码）· NAudio（WASAPI/ASIO 实时 DSP）· VST3（多实例并发机架）· ATL · SkiaSharp · FFmpeg · OPRA 600", "WinUI 3 · .NET 8 · LibVLC（原生解碼）· NAudio（WASAPI/ASIO 即時 DSP）· VST3（多實例並發機架）· ATL · SkiaSharp · FFmpeg · OPRA 600", "WinUI 3 · .NET 8 · LibVLC (Native Decoding) · NAudio (WASAPI/ASIO Real-Time DSP) · VST3 (Multi-Instance Concurrent Rack) · ATL · SkiaSharp · FFmpeg · OPRA 600", "WinUI 3 · .NET 8 · LibVLC (Décodage natif) · NAudio (DSP temps réel WASAPI/ASIO) · VST3 (Rack multi-instance simultané) · ATL · SkiaSharp · FFmpeg · OPRA 600", "WinUI 3 · .NET 8 · LibVLC (нативное декодирование) · NAudio (DSP в реальном времени WASAPI/ASIO) · VST3 (многоинстансный параллельный рэк) · ATL · SkiaSharp · FFmpeg · OPRA 600", "WinUI 3 · .NET 8 · LibVLC (Decodificación nativa) · NAudio (DSP en tiempo real WASAPI/ASIO) · VST3 (Rack concurrente multi-instancia) · ATL · SkiaSharp · FFmpeg · OPRA 600", "WinUI 3 · .NET 8 · LibVLC（ネイティブデコード）· NAudio（WASAPI/ASIO リアルタイム DSP）· VST3（マルチインスタンス同時ラック）· ATL · SkiaSharp · FFmpeg · OPRA 600", "WinUI 3 · .NET 8 · LibVLC(네이티브 디코딩) · NAudio(WASAPI/ASIO 실시간 DSP) · VST3(다중 인스턴스 동시 랙) · ATL · SkiaSharp · FFmpeg · OPRA 600");
		Add("均衡器与实时 DSP 采用独立实现的公开技术路线：含多实例 VST3 并发效果器机架、OPRA 600 耳机知识库与 Mix Assistant V2 智能混音平衡、WSOLA 无失真变速变调、空间声场工作台、8192 点 Insight Pro 频谱分析、32 种实时音效、纯音听力检测与 EQ 补偿联动、音频检查与修复助手、8 语言完整界面本地化、动态壁纸及芙宁娜桌面宠物。", "均衡器與即時 DSP 採用獨立實現的公開技術路線：含多實例 VST3 並發效果器機架、OPRA 600 耳機知識庫與 Mix Assistant V2 智慧混音平衡、WSOLA 無失真變速變調、空間聲場工作台、8192 點 Insight Pro 頻譜分析、32 種即時音效、純音聽力檢測與 EQ 補償聯動、音訊檢查與修復助手、8 語言完整介面在地化、動態桌布及芙寧娜桌面寵物。", "Equalizer and real-time DSP use an independently implemented open technical pipeline: multi-instance concurrent VST3 effects rack, OPRA 600 headphone library & Mix Assistant V2 smart mix balance, WSOLA distortion-free pitch/speed, spatial soundstage workbench, 8192-pt Insight Pro spectrum analyzer, 32 real-time sound effects, pure-tone hearing test with EQ compensation, audio check & repair assistant, full 8-language UI localization, live wallpapers, and Furina desktop mascot.", "L'égaliseur et le DSP temps réel reposent sur une architecture ouverte implémentée de manière indépendante : rack VST3 multi-instance simultané, bibliothèque OPRA 600 et équilibrage Mix Assistant V2, pitch/vitesse WSOLA sans distorsion, scène sonore spatiale, analyseur spectral Insight Pro 8192 points, 32 effets temps réel, test auditif par sons purs avec compensation EQ, assistant de diagnostic/réparation audio, localisation complète en 8 langues, fonds d'écran animés et mascotte Furina.", "Эквалайзер и DSP в реальном времени используют независимо реализованный открытый стек: многоинстансный параллельный VST3-рэк, база наушников OPRA 600 и умный баланс Mix Assistant V2, WSOLA без искажений, пространственная сцена, анализатор спектра Insight Pro (8192 точки), 32 эффекта реального времени, тональный тест слуха с коррекцией EQ, мастер проверки и восстановления аудио, полная локализация на 8 языков, живые обои и десктоп-маскот Фурина.", "El ecualizador y el DSP en tiempo real siguen una arquitectura abierta implementada de forma independiente: rack VST3 concurrente multi-instancia, biblioteca OPRA 600 y balance inteligente Mix Assistant V2, cambio de tono/velocidad WSOLA sin distorsión, escenario espacial, analizador espectral Insight Pro de 8192 puntos, 32 efectos en tiempo real, prueba auditiva de tonos puros con compensación EQ, asistente de revisión y reparación de audio, localización completa en 8 idiomas, fondos animados y mascota Furina.", "イコライザーおよびリアルタイム DSP は独自実装の公開技術パイプラインを採用：マルチインスタンス同時処理 VST3 ラック、OPRA 600 ヘッドホン知識ベースと Mix Assistant V2 スマートバランス、WSOLA 無歪みピッチ・再生速度変更、空間サウンドステージ、8192 点 Insight Pro スペクトラム解析、32 種リアルタイムエフェクト、純音聴力検査と EQ 補正連動、オーディオ診断・修復アシスタント、8 言語完全ローカライズ、ライブ壁紙、フリーナデスクトップマスコットを搭載。", "이퀄라이저와 실시간 DSP는 독자 구현된 공개 기술 파이프라인을 사용합니다: 다중 인스턴스 동시 처리 VST3 랙, OPRA 600 헤드폰 데이터베이스 및 Mix Assistant V2 스마트 믹스 밸런스, WSOLA 무왜곡 속도/피치 변환, 공간 음장 워크벤치, 8192포인트 Insight Pro 스펙트럼 분석, 32종 실시간 음향 효과, 순음 청력 검사 및 EQ 보정 연동, 오디오 점검 및 복구 도우미, 8개 언어 완전 현지화, 라이브 배경화면 및 푸리나 데스크톱 마스코트를 지원합니다.");
		Add("桌宠形象预设", "桌寵形象預設", "Mascot Preset Style", "Style prédéfini de la mascotte", "Стиль маскота", "Estilo predefinido de la mascota", "マスコットプリセット", "마스코트 프리셋 스타일");
		Add("预设样式 1", "預設樣式 1", "Preset Style 1", "Style prédéfini 1", "Стиль 1", "Estilo predefinido 1", "プリセットスタイル 1", "프리셋 스타일 1");
		Add("预设样式 2", "預設樣式 2", "Preset Style 2", "Style prédéfini 2", "Стиль 2", "Estilo predefinido 2", "プリセットスタイル 2", "프리셋 스타일 2");
		Add("预设样式 3", "預設樣式 3", "Preset Style 3", "Style prédéfini 3", "Стиль 3", "Estilo predefinido 3", "プリセットスタイル 3", "프리셋 스타일 3");
		Add("预设样式 4", "預設樣式 4", "Preset Style 4", "Style prédéfini 4", "Стиль 4", "Estilo predefinido 4", "プリセットスタイル 4", "프리셋 스타일 4");
		Add("预设样式 5", "預設樣式 5", "Preset Style 5", "Style prédéfini 5", "Стиль 5", "Estilo predefinido 5", "プリセットスタイル 5", "프리셋 스타일 5");
		Add("看板娘形象预设", "看板娘形象預設", "Mascot Character Presets", "Préréglages du personnage", "Пресеты персонажа", "Preajustes de personaje", "マスコットキャラクタープリセット", "마스코트 캐릭터 프리셋");
		Add("选择内置动态形象，待机 / 音乐律动 / 点击互动三态 GIF 将自动对应切换。", "選擇內建動態形象，待機 / 音樂律動 / 點擊互動三態 GIF 將自動對應切換。", "Select a built-in animated character; Idle, Groove, and Click GIFs switch automatically.", "Choisissez un personnage animé intégré ; les GIF Veille, Rythme et Clic basculent automatiquement.", "Выберите встроенного персонажа: GIF-анимации ожидания, ритма и клика переключатся автоматически.", "Elige un personaje animado integrado; los GIF de reposo, ritmo y clic cambiarán automáticamente.", "内蔵のアニメーションキャラクターを選択すると、待機・リズム・クリックの3状態GIFが自動で切り替わります。", "내장 애니메이션 캐릭터를 선택하면 대기 / 리듬 / 클릭 3가지 GIF가 자동으로 전환됩니다.");
		Add("即时切换", "即時切換", "Instant Switch", "Changement instantané", "Мгновенно", "Cambio inmediato", "即時切替", "즉시 전환");
		Add("芙宁娜 · 灵动版", "芙寧娜 · 靈動版", "Furina · Animated", "Furina · Animée", "Фурина · Живая", "Furina · Animada", "フリーナ・ライブ版", "푸리나 · 라이브");
		Add("16 帧 · 灵动版", "16 幀 · 靈動版", "16 frames · Animated", "16 images · Animée", "16 кадров · Живая", "16 cuadros · Animada", "16フレーム・ライブ版", "16프레임 · 라이브");
		Add("芙宁娜 · 经典版", "芙寧娜 · 經典版", "Furina · Classic", "Furina · Classique", "Фурина · Классика", "Furina · Clásica", "フリーナ・クラシック版", "푸리나 · 클래식");
		Add("经典 8 帧轻量版", "經典 8 幀輕量版", "Classic 8-frame lightweight", "Classique léger 8 images", "Классика, 8 кадров", "Clásica ligera de 8 cuadros", "クラシック8フレーム軽量版", "클래식 8프레임 경량");
		Add("哥伦比娅", "哥倫比婭", "Columbina", "Columbina", "Коломбина", "Columbina", "コロンビーナ", "콜롬비나");
		Add("预设样式 3 · 16/32 帧", "預設樣式 3 · 16/32 幀", "Preset 3 · 16/32 frames", "Préréglage 3 · 16/32 im.", "Стиль 3 · 16/32 кадра", "Estilo 3 · 16/32 cuadros", "プリセット 3・16/32フレーム", "프리셋 3 · 16/32프레임");
		Add("流萤", "流螢", "Firefly", "Luciole", "Светлячок", "Luciérnaga", "ホタル", "반디");
		Add("预设样式 4 · 16 帧", "預設樣式 4 · 16 幀", "Preset 4 · 16 frames", "Préréglage 4 · 16 images", "Стиль 4 · 16 кадров", "Estilo 4 · 16 cuadros", "プリセット 4・16フレーム", "프리셋 4 · 16프레임");
		Add("昔涟", "昔漣", "Cyrene", "Cyrène", "Кирена", "Cirene", "キュレネ", "키레네");
		Add("预设样式 5 · 16/32 帧", "預設樣式 5 · 16/32 幀", "Preset 5 · 16/32 frames", "Préréglage 5 · 16/32 im.", "Стиль 5 · 16/32 кадра", "Estilo 5 · 16/32 cuadros", "プリセット 5・16/32フレーム", "프리셋 5 · 16/32프레임");
		Add("风堇", "風堇", "Hyacine", "Hyacine", "Гиацина", "Hiacinta", "ヒアシン", "히아신");
		Add("预设样式 6 · 16 帧", "預設樣式 6 · 16 幀", "Preset 6 · 16 frames", "Préréglage 6 · 16 images", "Стиль 6 · 16 кадров", "Estilo 6 · 16 cuadros", "プリセット 6・16フレーム", "프리셋 6 · 16프레임");
		Add("自定义动画与三态校验 (GIF)", "自訂動畫與三態校驗 (GIF)", "Custom Animations & 3-State Preview (GIF)", "Animations personnalisées et test 3 états (GIF)", "Свои анимации и проверка 3 состояний (GIF)", "Animaciones personalizadas y prueba de 3 estados (GIF)", "カスタムアニメーションと3状態テスト (GIF)", "사용자 지정 애니메이션 및 3상태 확인 (GIF)");
		Add("动作测试：", "動作測試：", "Action Test:", "Test d'action :", "Тест действия:", "Prueba de acción:", "動作テスト：", "동작 테스트:");
		Add("预览待机", "預覽待機", "Preview Idle", "Aperçu Veille", "Предпросмотр ожидания", "Vista previa Reposo", "待機をプレビュー", "대기 미리보기");
		Add("预览律动", "預覽律動", "Preview Groove", "Aperçu Rythme", "Предпросмотр ритма", "Vista previa Ritmo", "リズムをプレビュー", "리듬 미리보기");
		Add("触发点击互动", "觸發點擊互動", "Trigger Click", "Déclencher le clic", "Тест клика", "Activar clic", "クリック反応をテスト", "클릭 반응 테스트");
		Add("当前跟随：待机 (未播放)", "當前跟隨：待機 (未播放)", "Current State: Idle (Paused)", "État actuel : Veille (en pause)", "Состояние: Ожидание (пауза)", "Estado actual: Reposo (pausado)", "現在の状態：待機（停止中）", "현재 상태: 대기(정지)");
		Add("当前跟随：音乐律动", "當前跟隨：音樂律動", "Current State: Music Groove", "État actuel : Rythme musical", "Состояние: Музыкальный ритм", "Estado actual: Ritmo musical", "現在の状態：音楽リズム", "현재 상태: 음악 리듬");
		Add("当前跟随：点击互动", "當前跟隨：點擊互動", "Current State: Click Interaction", "État actuel : Interaction clic", "Состояние: Клик", "Estado actual: Interacción clic", "現在の状態：クリック反応", "현재 상태: 클릭 반응");
		Add("预设内置 ({0})", "預設內建 ({0})", "Built-in Preset ({0})", "Préréglage intégré ({0})", "Встроенный пресет ({0})", "Preajuste integrado ({0})", "内蔵プリセット ({0})", "내장 프리셋 ({0})");
		Add("当前生效字体：{0}", "當前生效字體：{0}", "Active Font: {0}", "Police active : {0}", "Активный шрифт: {0}", "Fuente activa: {0}", "現在のフォント：{0}", "현재 적용 글꼴: {0}");
	}
}
