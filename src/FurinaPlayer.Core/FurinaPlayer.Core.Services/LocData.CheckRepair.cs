namespace FurinaPlayer.Core.Services;

public static partial class Loc
{
	static partial void RegisterCheckRepair()
	{
		Add(
			"检查与修复",
			"檢查與修復",
			"Check & Repair",
			"Vérification et réparation",
			"Проверка и исправление",
			"Comprobar y reparar",
			"チェックと修復",
			"검사 및 복구");
		Add(
			"实时检查音频播放链路、排查硬件兼容隐患、逐步引导无声修复并安全重置音频引擎，全程展示当前检查进度与原因。",
			"即時檢查音訊播放鏈路、排查硬體相容隱患、逐步引導無聲修復並安全重設音訊引擎，全程顯示目前檢查進度與原因。",
			"Inspect live playback telemetry, scan hardware compatibility, walk through step-by-step no-sound repair, and safely reset the audio engine with real-time progress and reasons.",
			"Inspectez l'état audio en direct, analysez la compatibilité matérielle, suivez l'assistant de dépannage étape par étape et réinitialisez le moteur audio avec progression et raisons en temps réel.",
			"Проверяйте тракт воспроизведения в реальном времени, совместимость устройств, пошагово устраняйте отсутствие звука и сбрасывайте аудиодвижок с отображением прогресса и причин.",
			"Supervise el estado en tiempo real, analice compatibilidad de hardware, repare paso a paso sin sonido y restablezca el motor de audio con progreso y causas en vivo.",
			"再生状態をリアルタイム監視し、ハードウェア互換性診断・無音トラブル解決ウィザード・安全なオーディオエンジンリセットを進捗と理由付きで実行します。",
			"실시간 오디오 재생 상태를 점검하고 하드웨어 호환성 검사, 무음 문제 해결 마법사, 안전한 엔진 재설정을 진행률과 원인 안내와 함께 수행합니다.");
		Add(
			"1. 音频播放状态检查助手",
			"1. 音訊播放狀態檢查助手",
			"1. Playback Status Inspector",
			"1. Inspecteur d'état de lecture",
			"1. Инспектор состояния воспроизведения",
			"1. Inspector de estado de reproducción",
			"1. 再生状態チェックアシスタント",
			"1. 재생 상태 검사 도우미");
		Add(
			"2. 音频播放兼容性助手",
			"2. 音訊播放相容性助手",
			"2. Playback Compatibility Assistant",
			"2. Assistant de compatibilité audio",
			"2. Помощник совместимости аудио",
			"2. Asistente de compatibilidad de audio",
			"2. 再生互換性アシスタント",
			"2. 재생 호환성 도우미");
		Add(
			"3. 音频播放排障助手（无声与点播失败向导）",
			"3. 音訊播放排障助手（無聲與點播失敗精靈）",
			"3. Interactive Playback Troubleshooter",
			"3. Assistant de dépannage audio",
			"3. Мастер устранения неполадок звука",
			"3. Asistente de solución de audio",
			"3. 再生トラブルシューティングアシスタント",
			"3. 오디오 문제 해결 도우미");
		Add(
			"4. 重置音频设置助手",
			"4. 重設音訊設定助手",
			"4. Audio Reset Assistant",
			"4. Assistant de réinitialisation audio",
			"4. Помощник сброса настроек аудио",
			"4. Asistente de restablecimiento de audio",
			"4. オーディオ設定リセットアシスタント",
			"4. 오디오 설정 초기화 도우미");
		Add("刷新检查", "重新檢查", "Refresh", "Actualiser", "Обновить", "Actualizar", "再スキャン", "새로 고침");
		Add("复制诊断信息", "複製診斷資訊", "Copy Diagnostics", "Copier le diagnostic", "Копировать отчёт", "Copiar diagnóstico", "診断情報をコピー", "진단 정보 복사");
		Add("已复制诊断信息", "已複製診斷資訊", "Copied", "Copié", "Скопировано", "Copiado", "コピーしました", "복사됨");
		Add("尝试播放", "嘗試播放", "Try Play", "Lire", "Воспроизвести", "Reproducir", "再生を試す", "재생 시도");
		Add("开始全面兼容扫描", "開始全面相容掃描", "Run Full Compatibility Scan", "Lancer l'analyse de compatibilité", "Запустить полную проверку", "Iniciar análisis completo", "互換性スキャンを開始", "전체 호환성 검사 시작");
		Add("热重置音频引擎", "熱重設音訊引擎", "Soft Reset Audio Engine", "Réinitialiser le moteur audio", "Мягкий сброс аудиодвижка", "Restablecer motor de audio", "オーディオエンジンを再起動", "오디오 엔진 소프트 재설정");
		Add("重置音频引擎", "重設音訊引擎", "Reset Audio Engine", "Réinitialiser le moteur", "Сбросить движок", "Reiniciar motor", "エンジンをリセット", "엔진 재설정");
		Add("重绑默认设备", "重綁預設裝置", "Rebind Default Device", "Réassocier le périphérique par défaut", "Перепривязать устройство", "Reasignar dispositivo", "既定デバイスを再紐付け", "기본 장치 다시 연결");
		Add("重置所有音频设置", "重設所有音訊設定", "Reset All Audio Settings", "Tout réinitialiser", "Сбросить все настройки звука", "Restablecer ajustes de audio", "すべてのオーディオ設定をリセット", "모든 오디오 설정 초기화");
		Add("实时监控开", "即時監控開", "Live Monitor On", "Suivi actif", "Монитор вкл", "Monitor en vivo", "リアルタイム監視オン", "실시간 모니터 켜짐");
		Add("实时监控关", "即時監控關", "Live Monitor Off", "Suivi inactif", "Монитор выкл", "Monitor apagado", "リアルタイム監視オフ", "실시간 모니터 꺼짐");
		Add("待检测", "待檢測", "Pending", "En attente", "Ожидание", "Pendiente", "待機中", "대기 중");
		Add("1. 音源与队列", "1. 音源與佇列", "1. Source & Queue", "1. Source et file d'attente", "1. Источник и очередь", "1. Fuente y cola", "1. 音源とキュー", "1. 음원 및 대기열");
		Add("1.音量", "1.音量", "1. Volume", "1. Volume", "1. Громкость", "1. Volumen", "1. 音量", "1. 음량");
		Add("2. 解码管线", "2. 解碼管線", "2. Decode Pipeline", "2. Chaîne de décodage", "2. Конвейер декодирования", "2. Canal de decodificación", "2. デコードパイプライン", "2. 디코드 파이프라인");
		Add("2.模式", "2.模式", "2. Mode", "2. Mode", "2. Режим", "2. Modo", "2. モード", "2. 모드");
		Add("3. 采样率与升频 (FurinaSrc)", "3. 取樣率與升頻 (FurinaSrc)", "3. Sample Rate & Upsampling (FurinaSrc)", "3. Fréquence et suréchantillonnage (FurinaSrc)", "3. Частота и апсемплинг (FurinaSrc)", "3. Frecuencia y sobremuestreo (FurinaSrc)", "3. サンプルレートとアップサンプリング (FurinaSrc)", "3. 샘플레이트 및 업샘플링 (FurinaSrc)");
		Add("3.设备", "3.裝置", "3. Device", "3. Périphérique", "3. Устройство", "3. Dispositivo", "3. デバイス", "3. 장치");
		Add("4. 输出后端与独占仲裁", "4. 輸出後端與獨佔仲裁", "4. Output Backend & Exclusive Arbitration", "4. Backend de sortie et arbitrage exclusif", "4. Выходной бэкенд и монопольный доступ", "4. Backend de salida y arbitraje exclusivo", "4. 出力バックエンドと排他制御", "4. 출력 백엔드 및 단독 제어");
		Add("4.升频", "4.升頻", "4. Upsample", "4. Suréchant.", "4. Апсемплинг", "4. Sobremuestreo", "4. アップサンプル", "4. 업샘플링");
		Add("5. 设备端点与缓冲", "5. 裝置端點與緩衝", "5. Device Endpoint & Buffer", "5. Point de terminaison et tampon", "5. Конечная точка и буфер", "5. Punto de salida y búfer", "5. デバイスエンドポイントとバッファ", "5. 장치 엔드포인트 및 버퍼");
		Add("5.插件", "5.外掛", "5. Plugins", "5. Plugins", "5. Плагины", "5. Plugins", "5. プラグイン", "5. 플러그인");
		Add("6. 播放稳定性守护", "6. 播放穩定性守護", "6. Playback Stability Guard", "6. Protection de stabilité de lecture", "6. Защита стабильности воспроизведения", "6. Protección de estabilidad de reproducción", "6. 再生安定性ガード", "6. 재생 안정성 보호");
		Add("6.实测", "6.實測", "6. Test", "6. Test", "6. Тест", "6. Prueba", "6. 実測", "6. 테스트");
		Add(
			"ASIO 设备列表已存在所选驱动。注意部分 ASIO 驱动不支持与系统软件同时发声。",
			"ASIO 裝置清單已存在所選驅動程式。注意部分 ASIO 驅動程式不支援與系統軟體同時發聲。",
			"Selected driver is present in the ASIO device list. Note that some ASIO drivers do not support sharing audio with other system apps.",
			"Le pilote sélectionné figure dans la liste ASIO. Notez que certains pilotes ASIO ne permettent pas le partage audio avec d'autres applications.",
			"Выбранный драйвер найден в списке ASIO. Учтите, что некоторые ASIO-драйверы не поддерживают одновременный вывод звука с другими программами.",
			"El controlador seleccionado está en la lista ASIO. Tenga en cuenta que algunos controladores ASIO no admiten audio simultáneo con otras aplicaciones.",
			"選択したドライバーは ASIO デバイス一覧に存在します。一部の ASIO ドライバーは他のシステムアプリとの同時発音に対応していません。",
			"선택한 드라이버가 ASIO 장치 목록에 있습니다. 일부 ASIO 드라이버는 다른 시스템 앱과의 동시 출력을 지원하지 않습니다.");
		Add("ASIO 驱动已就绪: {0}", "ASIO 驅動程式已就緒: {0}", "ASIO driver ready: {0}", "Pilote ASIO prêt : {0}", "Драйвер ASIO готов: {0}", "Controlador ASIO listo: {0}", "ASIO ドライバー準備完了: {0}", "ASIO 드라이버 준비됨: {0}");
		Add(
			"ASIO 驱动未安装或 DAC 未开机时会导致初始化失败或无声。推荐切换为 WASAPI 共享模式。",
			"ASIO 驅動程式未安裝或 DAC 未開機時會導致初始化失敗或無聲。建議切換為 WASAPI 共用模式。",
			"Missing ASIO drivers or a powered-off DAC will cause initialization failure or silence. Switching to WASAPI Shared mode is recommended.",
			"Un pilote ASIO manquant ou un DAC éteint provoquera un échec d'initialisation ou un silence. Il est recommandé de passer en mode WASAPI partagé.",
			"Отсутствие драйвера ASIO или выключенный ЦАП вызовет сбой инициализации или тишину. Рекомендуется переключиться в общий режим WASAPI.",
			"Si falta el controlador ASIO o el DAC está apagado, fallará la inicialización o no habrá sonido. Se recomienda cambiar al modo WASAPI compartido.",
			"ASIO ドライバー未インストールまたは DAC の電源オフにより初期化失敗や無音になります。WASAPI 共有モードへの切り替えを推奨します。",
			"ASIO 드라이버가 없거나 DAC 전원이 꺼져 있으면 초기화 실패 또는 무음이 발생합니다. WASAPI 공유 모드로 전환하는 것을 권장합니다.");
		Add("ASIO 驱动绑定检查", "ASIO 驅動程式繫結檢查", "ASIO Driver Binding Check", "Vérification du pilote ASIO", "Проверка привязки драйвера ASIO", "Comprobación del controlador ASIO", "ASIO ドライバー紐付けチェック", "ASIO 드라이버 연결 검사");
		Add("DSP 已启用", "DSP 已啟用", "DSP Enabled", "DSP activé", "DSP включён", "DSP activado", "DSP 有効", "DSP 활성화됨");
		Add("DSP 纯净直通", "DSP 純淨直通", "DSP Pure Bypass", "DSP direct pur", "Чистый обход DSP", "DSP directo puro", "DSP ピュアバイパス", "DSP 순수 패스스루");
		Add("FurinaPlayer 音量为 0%", "FurinaPlayer 音量為 0%", "FurinaPlayer volume is 0%", "Le volume de FurinaPlayer est à 0 %", "Громкость FurinaPlayer равна 0%", "El volumen de FurinaPlayer está al 0 %", "FurinaPlayer の音量が 0% です", "FurinaPlayer 음량이 0%입니다");
		Add(
			"Headroom={0:F1} dB, EQ Preamp={1:F1} dB，可能导致听感极微弱。",
			"Headroom={0:F1} dB, EQ Preamp={1:F1} dB，可能導致聽感極微弱。",
			"Headroom={0:F1} dB, EQ Preamp={1:F1} dB, which may make playback barely audible.",
			"Headroom={0:F1} dB, préampli EQ={1:F1} dB, ce qui peut rendre le son très faible.",
			"Headroom={0:F1} dB, предусилитель EQ={1:F1} dB — звук может быть еле слышен.",
			"Headroom={0:F1} dB, preamplificador EQ={1:F1} dB; el sonido puede escucharse muy bajo.",
			"Headroom={0:F1} dB、EQ プリアンプ={1:F1} dB のため、音量が極端に小さくなる可能性があります。",
			"Headroom={0:F1} dB, EQ 프리앰프={1:F1} dB로 인해 소리가 매우 작게 들릴 수 있습니다.");
		Add(
			"MMDeviceEnumerator 可正常响应，系统音频渲染服务工作正常。",
			"MMDeviceEnumerator 可正常回應，系統音訊轉譯服務運作正常。",
			"MMDeviceEnumerator responds normally; Windows audio rendering service is healthy.",
			"MMDeviceEnumerator répond normalement ; le service de rendu audio système fonctionne.",
			"MMDeviceEnumerator отвечает корректно; служба воспроизведения звука Windows работает нормально.",
			"MMDeviceEnumerator responde correctamente; el servicio de audio del sistema funciona bien.",
			"MMDeviceEnumerator は正常に応答しており、システムオーディオレンダリングサービスは正常です。",
			"MMDeviceEnumerator가 정상 응답하며 시스템 오디오 렌더링 서비스가 정상 작동 중입니다.");
		Add("NAudio 引擎正常 · LibVLC 回退可用性: {0}", "NAudio 引擎正常 · LibVLC 回退可用性: {0}", "NAudio engine OK · LibVLC fallback available: {0}", "Moteur NAudio OK · Repli LibVLC disponible : {0}", "Движок NAudio в норме · Резерв LibVLC: {0}", "Motor NAudio correcto · Respaldo LibVLC: {0}", "NAudio エンジン正常 · LibVLC フォールバック利用可能: {0}", "NAudio 엔진 정상 · LibVLC 폴백 사용 가능: {0}");
		Add("VST3 效果链正在运行中", "VST3 效果鏈正在運行中", "VST3 effect chain active", "Chaîne d'effets VST3 active", "Цепочка эффектов VST3 активна", "Cadena de efectos VST3 activa", "VST3 エフェクトチェーン稼働中", "VST3 이펙트 체인 실행 중");
		Add("WASAPI 独占模式兼容性风险", "WASAPI 獨佔模式相容性風險", "WASAPI Exclusive Mode Compatibility Risk", "Risque de compatibilité en mode exclusif WASAPI", "Риск совместимости монопольного режима WASAPI", "Riesgo de compatibilidad del modo exclusivo WASAPI", "WASAPI 排他モード互換性リスク", "WASAPI 단독 모드 호환성 위험");
		Add(
			"WaveBuffer 安全拷贝补丁已激活，支持 44.1kHz~384kHz 全系采样率升频输出。",
			"WaveBuffer 安全複製修補程式已啟用，支援 44.1kHz~384kHz 全系列取樣率升頻輸出。",
			"WaveBuffer safe-copy patch is active, supporting upsampled output across 44.1kHz–384kHz.",
			"Le correctif de copie sûre WaveBuffer est actif, prenant en charge le suréchantillonnage de 44,1 kHz à 384 kHz.",
			"Патч безопасного копирования WaveBuffer активен, поддерживается апсемплинг от 44.1кГц до 384кГц.",
			"El parche de copia segura WaveBuffer está activo, compatible con sobremuestreo de 44.1 kHz a 384 kHz.",
			"WaveBuffer セーフコピーパッチが有効で、44.1kHz〜384kHz の全サンプルレートアップサンプリング出力に対応しています。",
			"WaveBuffer 안전 복사 패치가 활성화되어 44.1kHz~384kHz 전체 샘플레이트 업샘플링 출력을 지원합니다.");
		Add(
			"Windows 系统输出设备处于静音或极低音量状态",
			"Windows 系統輸出裝置處於靜音或極低音量狀態",
			"Windows output device is muted or at extremely low volume",
			"Le périphérique de sortie Windows est muet ou à un volume très bas",
			"Устройство вывода Windows отключено или имеет крайне низкую громкость",
			"El dispositivo de salida de Windows está silenciado o con volumen muy bajo",
			"Windows システム出力デバイスがミュートまたは極小音量状態です",
			"Windows 출력 장치가 음소거되었거나 음량이 매우 낮습니다");
		Add("Windows 音频端点探测", "Windows 音訊端點偵測", "Windows Audio Endpoint Probe", "Détection des points de terminaison audio Windows", "Зондирование аудиоконечных точек Windows", "Sondeo de puntos de salida de audio de Windows", "Windows オーディオエンドポイント検出", "Windows 오디오 엔드포인트 탐지");
		Add("{0}→{1} Hz · 缓冲 {2} ms · 系统 {3} / 应用 {4}%", "{0}→{1} Hz · 緩衝 {2} ms · 系統 {3} / 應用 {4}%", "{0}→{1} Hz · Buffer {2} ms · System {3} / App {4}%", "{0}→{1} Hz · Tampon {2} ms · Système {3} / App {4} %", "{0}→{1} Hz · Буфер {2} ms · Система {3} / Прил. {4}%", "{0}→{1} Hz · Búfer {2} ms · Sistema {3} / App {4} %", "{0}→{1} Hz · バッファ {2} ms · システム {3} / アプリ {4}%", "{0}→{1} Hz · 버퍼 {2} ms · 시스템 {3} / 앱 {4}%");
		Add("← 上一步", "← 上一步", "← Previous", "← Précédent", "← Назад", "← Anterior", "← 前へ", "← 이전");
		Add("⚠️ 发现异常提醒", "⚠️ 發現異常提醒", "⚠️ Warning Found", "⚠️ Anomalie détectée", "⚠️ Обнаружено предупреждение", "⚠️ Advertencia detectada", "⚠️ 異常を検出", "⚠️ 이상 감지");
		Add("✅ 就绪状态良好", "✅ 就緒狀態良好", "✅ Ready & Healthy", "✅ Prêt et sain", "✅ Готово и исправно", "✅ Listo y saludable", "✅ 準備完了・正常", "✅ 준비 완료 및 정상");
		Add("✅ 链路健康运行", "✅ 鏈路健康運行", "✅ Pipeline Healthy", "✅ Chaîne audio saine", "✅ Тракт работает исправно", "✅ Cadena de audio saludable", "✅ パイプライン正常稼働", "✅ 파이프라인 정상 작동");
		Add("❌ 发现严重阻断", "❌ 發現嚴重阻斷", "❌ Critical Blocker", "❌ Blocage critique", "❌ Критическая ошибка", "❌ Bloqueo crítico", "❌ 重大な障害を検出", "❌ 심각한 오류 감지");
		Add("一键解除静音并恢复安全音量", "一鍵解除靜音並恢復安全音量", "Unmute & Restore Safe Volume", "Rétablir le son et un volume sûr", "Включить звук и безопасную громкость", "Quitar silencio y restaurar volumen seguro", "ミュート解除して安全な音量に戻す", "음소거 해제 및 안전 음량 복구");
		Add("下一步 →", "下一步 →", "Next →", "Suivant →", "Далее →", "Siguiente →", "次へ →", "다음 →");
		Add(
			"之前绑定的声卡/蓝牙耳机已断开，重新绑回当前系统默认设备可避免切换失败或卡顿。",
			"之前繫結的音效卡/藍牙耳機已斷開，重新繫結回目前系統預設裝置可避免切換失敗或卡頓。",
			"The previously bound sound card or Bluetooth headset is disconnected. Rebinding to the current system default device prevents switch failures or stuttering.",
			"La carte son ou le casque Bluetooth précédemment associé est déconnecté. Réassocier le périphérique par défaut évite les coupures ou échecs.",
			"Ранее привязанная звуковая карта или Bluetooth-гарнитура отключена. Повторная привязка к устройству по умолчанию предотвратит сбои и заикания.",
			"La tarjeta de sonido o los auriculares Bluetooth vinculados se desconectaron. Reasignar el dispositivo predeterminado evita fallos o cortes.",
			"以前紐付けられていたサウンドカード／Bluetooth ヘッドホンが切断されています。現在のシステム既定デバイスに再紐付けすると切替失敗や途切れを防げます。",
			"이전에 연결된 사운드 카드/블루투스 이어폰이 연결 해제되었습니다. 현재 시스템 기본 장치로 다시 연결하면 전환 실패나 끊김을 방지할 수 있습니다.");
		Add(
			"体检完成：发现 {0} 项需要注意或可一键优化的配置，请查看下方修复建议。",
			"體檢完成：發現 {0} 項需要注意或可一鍵最佳化的設定，請查看下方修復建議。",
			"Scan complete: found {0} item(s) needing attention or one-click optimization. See repair suggestions below.",
			"Analyse terminée : {0} élément(s) à vérifier ou optimiser en un clic. Voir les suggestions ci-dessous.",
			"Проверка завершена: найдено {0} пункт(ов), требующих внимания или оптимизации. См. рекомендации ниже.",
			"Análisis completado: se encontraron {0} elemento(s) que requieren atención u optimización. Consulte las sugerencias abajo.",
			"診断完了：注意またはワンクリック最適化が可能な項目が {0} 件見つかりました。下の修復提案をご確認ください。",
			"점검 완료: 주의가 필요하거나 원클릭 최적화가 가능한 항목 {0}개를 발견했습니다. 아래 복구 제안을 확인하세요.");
		Add(
			"保存的输出设备 ID 与当前活跃终端匹配正常。",
			"儲存的輸出裝置 ID 與目前活躍終端匹配正常。",
			"Saved output device ID matches the active endpoint.",
			"L'ID du périphérique de sortie enregistré correspond au point de terminaison actif.",
			"Сохранённый ID устройства вывода совпадает с активной конечной точкой.",
			"El ID del dispositivo de salida guardado coincide con el punto activo.",
			"保存された出力デバイス ID は現在のアクティブエンドポイントと正常に一致しています。",
			"저장된 출력 장치 ID가 현재 활성 엔드포인트와 정상 일치합니다.");
		Add("修复", "修復", "Fix", "Réparer", "Исправить", "Reparar", "修復", "복구");
		Add(
			"停止当前播放并释放 NAudio / LibVLC 后端实例，重建输出握手。设备或驱动卡住时优先尝试此项。",
			"停止目前播放並釋放 NAudio / LibVLC 後端執行個體，重建輸出交握。裝置或驅動程式卡住時優先嘗試此項。",
			"Stop playback, release NAudio / LibVLC backend instances, and rebuild the output handshake. Try this first if the device or driver is stuck.",
			"Arrête la lecture, libère les instances NAudio / LibVLC et reconstruit la liaison de sortie. À essayer en premier si le périphérique ou pilote bloque.",
			"Остановить воспроизведение, освободить экземпляры NAudio / LibVLC и пересоздать вывод. Попробуйте это в первую очередь при зависании устройства или драйвера.",
			"Detiene la reproducción, libera las instancias NAudio / LibVLC y reconstruye la salida. Pruebe esto primero si el dispositivo o controlador se bloquea.",
			"現在の再生を停止して NAudio / LibVLC バックエンドを解放し、出力ハンドシェイクを再構築します。デバイスやドライバーが固まった場合はまずお試しください。",
			"현재 재생을 중지하고 NAudio / LibVLC 백엔드 인스턴스를 해제하여 출력 핸드셰이크를 재구성합니다. 장치나 드라이버가 멈췄을 때 우선 시도하세요.");
		Add(
			"全部 6 项兼容性体检均通过！当前音频配置与系统设备匹配良好。",
			"全部 6 項相容性體檢均通過！目前音訊設定與系統裝置匹配良好。",
			"All 6 compatibility checks passed! Your current audio configuration matches your system devices well.",
			"Les 6 vérifications de compatibilité ont réussi ! Votre configuration audio correspond bien à vos périphériques.",
			"Все 6 проверок совместимости пройдены! Текущие настройки аудио отлично согласованы с системными устройствами.",
			"¡Las 6 comprobaciones de compatibilidad pasaron! La configuración de audio actual coincide bien con sus dispositivos.",
			"全 6 項目の互換性診断に合格しました！現在のオーディオ設定はシステムデバイスと良好に一致しています。",
			"6가지 호환성 점검을 모두 통과했습니다! 현재 오디오 설정이 시스템 장치와 잘 맞습니다.");
		Add("关闭升频恢复原生直通", "關閉升頻恢復原生直通", "Disable Upsampling (Native Bypass)", "Désactiver le suréchantillonnage", "Отключить апсемплинг", "Desactivar sobremuestreo", "アップサンプリングをオフにしてネイティブ出力へ", "업샘플링 끄기 및 네이티브 패스스루 복구");
		Add("兼容性扫描已取消。", "相容性掃描已取消。", "Compatibility scan cancelled.", "Analyse de compatibilité annulée.", "Проверка совместимости отменена.", "Análisis de compatibilidad cancelado.", "互換性スキャンがキャンセルされました。", "호환성 검사가 취소되었습니다.");
		Add("兼容性检查完成", "相容性檢查完成", "Compatibility Check Complete", "Vérification de compatibilité terminée", "Проверка совместимости завершена", "Comprobación de compatibilidad completada", "互換性チェック完了", "호환성 검사 완료");
		Add("切回 WASAPI 共享（推荐）", "切回 WASAPI 共用（建議）", "Switch to WASAPI Shared (Recommended)", "Passer en WASAPI partagé (recommandé)", "Переключиться на WASAPI Shared (рекомендуется)", "Cambiar a WASAPI compartido (recomendado)", "WASAPI 共有へ戻す（推奨）", "WASAPI 공유로 전환 (권장)");
		Add("切换到兼容的 WASAPI 共享模式", "切換到相容的 WASAPI 共用模式", "Switch to Compatible WASAPI Shared Mode", "Passer en mode WASAPI partagé compatible", "Переключиться в совместимый режим WASAPI Shared", "Cambiar al modo compatible WASAPI compartido", "互換性のある WASAPI 共有モードへ切替", "호환되는 WASAPI 공유 모드로 전환");
		Add("切换至 WASAPI 共享模式", "切換至 WASAPI 共用模式", "Switch to WASAPI Shared Mode", "Passer en mode WASAPI partagé", "Переключиться в режим WASAPI Shared", "Cambiar a modo WASAPI compartido", "WASAPI 共有モードへ切替", "WASAPI 공유 모드로 전환");
		Add("刷新并绑定系统默认设备", "重新整理並繫結系統預設裝置", "Refresh & Bind System Default Device", "Actualiser et lier le périphérique par défaut", "Обновить и привязать устройство по умолчанию", "Actualizar y vincular dispositivo predeterminado", "更新してシステム既定デバイスに紐付け", "새로 고침 및 시스템 기본 장치 연결");
		Add("刷新并重绑默认输出设备", "重新整理並重綁預設輸出裝置", "Refresh & Rebind Default Output Device", "Actualiser et réassocier la sortie par défaut", "Обновить и перепривязать устройство вывода", "Actualizar y reasignar salida predeterminada", "更新して既定の出力デバイスを再紐付け", "새로 고침 및 기본 출력 장치 재연결");
		Add("刷新设备并恢复默认", "重新整理裝置並恢復預設", "Refresh Devices & Restore Default", "Actualiser et restaurer par défaut", "Обновить устройства и сбросить по умолчанию", "Actualizar dispositivos y restaurar predeterminado", "デバイスを更新して既定に戻す", "장치 새로 고침 및 기본값 복원");
		Add("升频/重采样 ({0}→{1} Hz)", "升頻/取樣率轉換 ({0}→{1} Hz)", "Upsample / Resample ({0}→{1} Hz)", "Suréchantillonnage ({0}→{1} Hz)", "Апсемплинг / ресемплинг ({0}→{1} Hz)", "Sobremuestreo / remuestreo ({0}→{1} Hz)", "アップサンプリング／リサンプル ({0}→{1} Hz)", "업샘플링/리샘플링 ({0}→{1} Hz)");
		Add(
			"升频输出缓冲过小 ({0} ms)，高采样率下易引发爆音或播停",
			"升頻輸出緩衝過小 ({0} ms)，高取樣率下易引發爆音或播停",
			"Upsampling output buffer is too small ({0} ms); high sample rates may cause pops or stalls",
			"Le tampon de suréchantillonnage est trop petit ({0} ms), risquant des craquements ou arrêts à haute fréquence",
			"Слишком малый буфер апсемплинга ({0} ms): на высоких частотах возможны щелчки или остановки",
			"El búfer de sobremuestreo es muy pequeño ({0} ms); a altas frecuencias puede causar chasquidos o cortes",
			"アップサンプリング出力バッファが小さすぎます ({0} ms)。高サンプルレート時に音割れや停止の原因になります",
			"업샘플링 출력 버퍼가 너무 작아({0} ms) 고샘플레이트에서 잡음이나 재생 멈춤이 발생할 수 있습니다");
		Add("升频采样率与缓冲兼容", "升頻取樣率與緩衝相容", "Upsampling Rate & Buffer Compatibility", "Compatibilité fréquence et tampon", "Совместимость частоты и буфера", "Compatibilidad de frecuencia y búfer", "アップサンプリングとバッファ互換性", "업샘플링 샘플레이트 및 버퍼 호환성");
		Add(
			"原因：{0} 建议切回 WASAPI 共享模式避免点击播放无声或被抢占。",
			"原因：{0} 建議切回 WASAPI 共用模式避免點擊播放無聲或被搶佔。",
			"Reason: {0} Switching back to WASAPI Shared mode is recommended to avoid silent playback or device preemption.",
			"Raison : {0} Il est recommandé de revenir en WASAPI partagé pour éviter un silence ou une préemption.",
			"Причина: {0} Рекомендуется вернуться в общий режим WASAPI, чтобы избежать тишины или захвата устройства.",
			"Motivo: {0} Se recomienda volver a WASAPI compartido para evitar silencio o bloqueo por otras apps.",
			"原因：{0} 再生時の無音や他アプリによる占有を防ぐため、WASAPI 共有モードへ戻すことを推奨します。",
			"원인: {0} 재생 시 무음이나 점유 충돌을 피하려면 WASAPI 공유 모드로 전환하는 것을 권장합니다.");
		Add("原生直出 {0:0.#} kHz", "原生直出 {0:0.#} kHz", "Native Direct {0:0.#} kHz", "Sortie native {0:0.#} kHz", "Нативный вывод {0:0.#} kHz", "Salida nativa {0:0.#} kHz", "ネイティブ出力 {0:0.#} kHz", "네이티브 직출력 {0:0.#} kHz");
		Add(
			"可以随时使用下方排障向导或测试音一键验证实际物理出声。",
			"可以隨時使用下方排障精靈或測試音一鍵驗證實際物理出聲。",
			"You can use the troubleshooter or test tone below anytime to verify physical audio output.",
			"Vous pouvez utiliser l'assistant de dépannage ou le son de test ci-dessous à tout moment pour vérifier la sortie physique.",
			"Вы в любой момент можете использовать мастер ниже или тестовый сигнал для проверки физического вывода звука.",
			"Puede usar el asistente inferior o el tono de prueba en cualquier momento para verificar la salida física.",
			"下のトラブルシューティングウィザードやテスト音でいつでも物理出力を確認できます。",
			"아래 문제 해결 마법사나 테스트음으로 언제든 실제 물리 출력을 확인할 수 있습니다.");
		Add("否", "否", "No", "Non", "Нет", "No", "いいえ", "아니요");
		Add(
			"声卡拒绝独占标准格式探测或正被其他应用独占占用。",
			"音效卡拒絕獨佔標準格式偵測或正被其他應用獨佔佔用。",
			"The sound card rejected the exclusive format probe or is currently held exclusively by another app.",
			"La carte son a refusé le test de format exclusif ou est déjà utilisée en exclusivité par une autre application.",
			"Звуковая карта отклонила проверку монопольного формата или уже занята другим приложением.",
			"La tarjeta de sonido rechazó el formato exclusivo o está ocupada en modo exclusivo por otra aplicación.",
			"サウンドカードが排他フォーマット検出を拒否したか、他のアプリに排他占有されています。",
			"사운드 카드가 단독 표준 포맷 탐지를 거부했거나 다른 앱이 단독 점유 중입니다.");
		Add("实时播放链路快照已更新。", "即時播放鏈路快照已更新。", "Live playback pipeline snapshot updated.", "Instantané de la chaîne de lecture mis à jour.", "Снимок тракта воспроизведения обновлён.", "Instantánea de la cadena de reproducción actualizada.", "リアルタイム再生パイプラインのスナップショットを更新しました。", "실시간 재생 파이프라인 스냅샷이 업데이트되었습니다.");
		Add(
			"实时监控播放状态、输出模式、设备采样率握手与 6 段 DSP 信号链路，卡顿/无声时快速定位异常。",
			"即時監控播放狀態、輸出模式、裝置取樣率交握與 6 段 DSP 訊號鏈路，卡頓/無聲時快速定位異常。",
			"Monitor playback state, output mode, device sample-rate handshake, and the 6-stage DSP pipeline in real time to pinpoint stutters or silence.",
			"Surveillez en temps réel l'état de lecture, le mode de sortie, la fréquence du périphérique et la chaîne DSP à 6 étages pour localiser les coupures ou silences.",
			"Отслеживайте статус воспроизведения, режим вывода, частоту устройства и 6-этапный тракт DSP в реальном времени для быстрого поиска сбоев.",
			"Supervise en vivo el estado de reproducción, modo de salida, frecuencia del dispositivo y cadena DSP de 6 etapas para detectar cortes o silencios.",
			"再生状態・出力モード・デバイスサンプルレート・6段階 DSP 信号経路をリアルタイム監視し、音切れや無音の原因を素早く特定します。",
			"재생 상태, 출력 모드, 장치 샘플레이트 핸드셰이크 및 6단계 DSP 신호 체인을 실시간으로 모니터링하여 끊김/무음 원인을 빠르게 찾습니다.");
		Add(
			"将恢复输出模式为 WASAPI 共享、使用系统默认设备、缓冲 200 ms、音量 80%，并清空升频与 EQ/VST3 覆盖开关。\n\n此操作不会影响您的音乐库目录、播放列表与外观主题配置，是否继续？",
			"將恢復輸出模式為 WASAPI 共用、使用系統預設裝置、緩衝 200 ms、音量 80%，並清空升頻與 EQ/VST3 覆蓋開關。\n\n此操作不會影響您的音樂庫目錄、播放清單與外觀主題設定，是否繼續？",
			"This will restore WASAPI Shared mode, system default device, 200 ms buffer, 80% volume, and clear upsampling and EQ/VST3 overrides.\n\nYour music library folders, playlists, and theme settings will not be affected. Continue?",
			"Ceci rétablira le mode WASAPI partagé, le périphérique par défaut, un tampon de 200 ms, un volume à 80 %, et effacera le suréchantillonnage et les surcharges EQ/VST3.\n\nVotre bibliothèque, vos listes de lecture et votre thème ne seront pas affectés. Continuer ?",
			"Будут восстановлены: режим WASAPI Shared, устройство по умолчанию, буфер 200 ms, громкость 80%, а также сброшены апсемплинг и настройки EQ/VST3.\n\nПапки медиатеки, плейлисты и тема оформления не пострадают. Продолжить?",
			"Se restaurará el modo WASAPI compartido, dispositivo predeterminado, búfer de 200 ms, volumen al 80 % y se limpiarán el sobremuestreo y ajustes EQ/VST3.\n\nSu biblioteca, listas y tema no se verán afectados. ¿Continuar?",
			"出力モードを WASAPI 共有、システム既定デバイス、バッファ 200 ms、音量 80% に戻し、アップサンプリングと EQ/VST3 の上書き設定をクリアします。\n\n音楽ライブラリ、プレイリスト、外観テーマ設定には影響しません。続行しますか？",
			"출력 모드를 WASAPI 공유, 시스템 기본 장치, 버퍼 200 ms, 음량 80%로 복원하고 업샘플링 및 EQ/VST3 설정을 초기화합니다.\n\n음악 라이브러리 폴더, 재생 목록, 테마 설정은 유지됩니다. 계속하시겠습니까?");
		Add(
			"尚未扫描：点击右侧“开始全面兼容扫描”，实时查看每一步检测原因与优化建议。",
			"尚未掃描：點擊右側「開始全面相容掃描」，即時查看每一步檢測原因與最佳化建議。",
			"Not scanned yet: click \"Run Full Compatibility Scan\" on the right to inspect each step and optimization tip in real time.",
			"Pas encore analysé : cliquez sur « Lancer l'analyse de compatibilité » à droite pour voir chaque étape et conseil.",
			"Проверка ещё не запускалась: нажмите «Запустить полную проверку» справа, чтобы увидеть детали и советы.",
			"Aún sin analizar: pulse \"Iniciar análisis completo\" a la derecha para ver cada paso y recomendación.",
			"未スキャン：右側の「互換性スキャンを開始」をクリックすると、各ステップの診断理由と最適化案をリアルタイム表示します。",
			"아직 검사 전: 오른쪽의 '전체 호환성 검사 시작'을 클릭해 각 단계별 진단 원인과 최적화 제안을 확인하세요.");
		Add("就绪（待恢复播放）", "就緒（待恢復播放）", "Ready (Resuming Playback)", "Prêt (reprise en attente)", "Готово (ожидание возобновления)", "Listo (esperando reanudación)", "準備完了（再生再開待ち）", "준비됨 (재생 재개 대기)");
		Add(
			"就绪：点击任意检查或修复按钮可实时查看各步骤检测结果与修复原因。",
			"就緒：點擊任意檢查或修復按鈕可即時查看各步驟檢測結果與修復原因。",
			"Ready: click any check or repair button to view live step-by-step results and repair details.",
			"Prêt : cliquez sur un bouton de vérification ou de réparation pour voir les résultats et raisons en temps réel.",
			"Готово: нажмите любую кнопку проверки или исправления для просмотра результатов в реальном времени.",
			"Listo: pulse cualquier botón de comprobación o reparación para ver resultados y motivos en vivo.",
			"準備完了：任意のチェックまたは修復ボタンをクリックすると、各ステップの結果と修復理由をリアルタイム表示します。",
			"준비됨: 검사 또는 복구 버튼을 클릭해 각 단계별 결과와 복구 원인을 실시간으로 확인하세요.");
		Add("已停止 / 待机", "已停止 / 待機", "Stopped / Idle", "Arrêté / Veille", "Остановлено / Ожидание", "Detenido / En espera", "停止 / 待機中", "중지됨 / 대기");
		Add(
			"已切换为纯净原生采样率与直通 DSP 链路。",
			"已切換為純淨原生取樣率與直通 DSP 鏈路。",
			"Switched to pure native sample rate with bypass DSP pipeline.",
			"Basculé vers la fréquence native pure et la chaîne DSP directe.",
			"Выполнен переход на чистую нативную частоту и прямой DSP-тракт.",
			"Cambiado a frecuencia nativa pura y cadena DSP directa.",
			"ピュアなネイティブサンプルレートと直通 DSP パイプラインに切り替えました。",
			"순수 네이티브 샘플레이트 및 패스스루 DSP 체인으로 전환되었습니다.");
		Add(
			"已切换至最稳定的 WASAPI 共享输出模式。",
			"已切換至最穩定的 WASAPI 共用輸出模式。",
			"Switched to the most stable WASAPI Shared output mode.",
			"Basculé vers le mode de sortie WASAPI partagé le plus stable.",
			"Выполнен переход в наиболее стабильный общий режим WASAPI.",
			"Cambiado al modo de salida WASAPI compartido más estable.",
			"最も安定した WASAPI 共有出力モードに切り替えました。",
			"가장 안정적인 WASAPI 공유 출력 모드로 전환되었습니다.");
		Add("已加载", "已載入", "Loaded", "Chargé", "Загружено", "Cargado", "読み込み済み", "로드됨");
		Add(
			"已安全还原默认输出与全部音频开关，设备列表已刷新。",
			"已安全還原預設輸出與全部音訊開關，裝置清單已重新整理。",
			"Safely restored default output and all audio switches; device list refreshed.",
			"Sortie par défaut et paramètres audio restaurés en sécurité ; liste des périphériques actualisée.",
			"Вывод по умолчанию и все аудиопараметры безопасно сброшены; список устройств обновлён.",
			"Salida predeterminada y ajustes de audio restaurados con seguridad; lista de dispositivos actualizada.",
			"既定出力とすべてのオーディオスイッチを安全に復元し、デバイス一覧を更新しました。",
			"기본 출력 및 모든 오디오 스위치를 안전하게 복원했으며 장치 목록을 새로 고쳤습니다.");
		Add("已完成 {0} 项系统与音频链路深度探测", "已完成 {0} 項系統與音訊鏈路深度偵測", "Completed {0} deep system & audio pipeline probes", "{0} sondages approfondis du système et de l'audio terminés", "Выполнено {0} глубоких проверок системы и аудиотракта", "Completados {0} sondeos profundos del sistema y audio", "{0} 項目のシステム・オーディオパイプライン詳細検出を完了", "{0}개 시스템 및 오디오 파이프라인 정밀 탐지 완료");
		Add("已完成静音解除与安全电平恢复。", "已完成靜音解除與安全電平恢復。", "Unmuted and restored safe audio levels.", "Son rétabli et niveaux sûrs restaurés.", "Звук включён, безопасный уровень громкости восстановлен.", "Silencio desactivado y niveles seguros restaurados.", "ミュートを解除し、安全な音量レベルを復元しました。", "음소거 해제 및 안전 음량 레벨 복구를 완료했습니다.");
		Add(
			"已开启升频 ({0} -> {1} Hz)，但缓冲仅 {2} ms",
			"已開啟升頻 ({0} -> {1} Hz)，但緩衝僅 {2} ms",
			"Upsampling enabled ({0} -> {1} Hz), but buffer is only {2} ms",
			"Suréchantillonnage activé ({0} -> {1} Hz), mais tampon de seulement {2} ms",
			"Апсемплинг включён ({0} -> {1} Hz), но буфер всего {2} ms",
			"Sobremuestreo activado ({0} -> {1} Hz), pero el búfer es de solo {2} ms",
			"アップサンプリング有効 ({0} -> {1} Hz) ですが、バッファが {2} ms しかありません",
			"업샘플링이 켜져 있으나({0} -> {1} Hz) 버퍼가 {2} ms에 불과합니다");
		Add(
			"已恢复原生采样率并停用 VST3，便于快速排查。",
			"已恢復原生取樣率並停用 VST3，便於快速排查。",
			"Restored native sample rate and disabled VST3 for quick troubleshooting.",
			"Fréquence native restaurée et VST3 désactivé pour un dépannage rapide.",
			"Восстановлена нативная частота и отключён VST3 для быстрой диагностики.",
			"Frecuencia nativa restaurada y VST3 desactivado para diagnóstico rápido.",
			"切り分けのためネイティブサンプルレートに戻し、VST3 を無効化しました。",
			"빠른 점검을 위해 네이티브 샘플레이트를 복구하고 VST3를 비활성화했습니다.");
		Add("已暂停", "已暫停", "Paused", "En pause", "Пауза", "En pausa", "一時停止中", "일시 정지됨");
		Add(
			"已解除独占冲突，可立即点击播放测试。",
			"已解除獨佔衝突，可立即點擊播放測試。",
			"Exclusive conflict cleared; you can click Play to test immediately.",
			"Conflit exclusif résolu ; vous pouvez lancer la lecture pour tester.",
			"Конфликт монопольного доступа снят; можно сразу нажать воспроизведение для проверки.",
			"Conflicto exclusivo resuelto; puede pulsar reproducir para probar ahora.",
			"排他競合を解除しました。すぐに再生をクリックしてテストできます。",
			"단독 모드 충돌이 해제되었습니다. 바로 재생을 눌러 테스트할 수 있습니다.");
		Add("已解除系统/应用静音并校验前级。", "已解除系統/應用靜音並校驗前級。", "System/app mute cleared and preamp gain verified.", "Sourdine système/app levée et préampli vérifié.", "Системный/программный звук включён, предусиление проверено.", "Silencio de sistema/app quitado y preamplificador verificado.", "システム／アプリのミュートを解除し、プリアンプを検証しました。", "시스템/앱 음소거를 해제하고 프리앰프를 확인했습니다.");
		Add(
			"已通过 [{0}] 成功输出清脆测试提示音！物理通路正常。",
			"已透過 [{0}] 成功輸出清脆測試提示音！物理通路正常。",
			"Played crisp test chime via [{0}]! Physical audio path is working.",
			"Son de test émis avec succès via [{0}] ! La sortie physique fonctionne.",
			"Тестовый сигнал успешно воспроизведён через [{0}]! Физический тракт исправен.",
			"¡Tono de prueba reproducido con éxito mediante [{0}]! La ruta física funciona.",
			"[{0}] 経由でテストトーンを正常に出力しました！物理経路は正常です。",
			"[{0}]을(를) 통해 테스트 신호음을 정상 출력했습니다! 물리 경로가 정상입니다.");
		Add("已配置的首选设备当前已离线", "已設定的首選裝置目前已經離線", "Configured preferred device is currently offline", "Le périphérique préféré configuré est hors ligne", "Выбранное предпочтительное устройство сейчас не в сети", "El dispositivo preferido configurado está desconectado", "設定済みの優先デバイスは現在オフラインです", "설정된 기본 선호 장치가 현재 오프라인입니다");
		Add("已重新切换至当前活跃设备：{0}", "已重新切換至目前活躍裝置：{0}", "Switched back to current active device: {0}", "Basculé vers le périphérique actif : {0}", "Переключено на текущее активное устройство: {0}", "Cambiado al dispositivo activo actual: {0}", "現在のアクティブデバイスへ再切替しました：{0}", "현재 활성 장치로 다시 전환됨: {0}");
		Add(
			"已重新初始化音频播放引擎而不退出程序。",
			"已重新初始化音訊播放引擎而不退出程式。",
			"Audio playback engine reinitialized without exiting the app.",
			"Moteur de lecture audio réinitialisé sans quitter l'application.",
			"Аудиодвижок переинициализирован без закрытия программы.",
			"Motor de reproducción de audio reinicializado sin cerrar la aplicación.",
			"アプリを終了せずにオーディオ再生エンジンを再初期化しました。",
			"프로그램을 종료하지 않고 오디오 재생 엔진을 다시 초기화했습니다.");
		Add("已重新唤醒当前输出端点并恢复正常播放！", "已重新喚醒目前輸出端點並恢復正常播放！", "Woke up current output endpoint and resumed normal playback!", "Point de sortie réveillé et lecture normale reprise !", "Текущая конечная точка пробуждена, воспроизведение восстановлено!", "¡Punto de salida reactivado y reproducción normal reanudada!", "現在の出力エンドポイントを再起動し、通常再生に復帰しました！", "현재 출력 엔드포인트를 다시 깨우고 정상 재생을 복구했습니다!");
		Add("建议优化", "建議最佳化", "Optimize", "À optimiser", "Рекомендуется", "Optimizar", "最適化推奨", "최적화 권장");
		Add("异常", "異常", "Error", "Anomalie", "Ошибка", "Anomalía", "異常", "이상");
		Add(
			"引擎已重置（当前暂无预加载曲目或打开需重试）。",
			"引擎已重設（目前暫無預載曲目或開啟需重試）。",
			"Engine reset (no preloaded track or reopening requires retry).",
			"Moteur réinitialisé (aucune piste préchargée ou réouverture requise).",
			"Движок сброшен (нет предзагруженного трека или требуется повторное открытие).",
			"Motor restablecido (no hay pista precargada o requiere reintento).",
			"エンジンをリセットしました（現在読み込み済みの曲がないか、再試行が必要です）。",
			"엔진이 재설정되었습니다 (미리 로드된 곡이 없거나 다시 열어야 합니다).");
		Add("归位安全音量与前级", "歸位安全音量與前級", "Reset Volume & Preamp to Safe Levels", "Rétablir volume et préampli sûrs", "Сбросить громкость и предусилитель", "Restaurar volumen y preamplificador", "音量とプリアンプを安全値に戻す", "음량 및 프리앰프 안전 값 복구");
		Add(
			"当前 DSP 状态：{0}（VST3={1}）。个别异常插件或极低前级衰减会阻断信号或输出静音。",
			"目前 DSP 狀態：{0}（VST3={1}）。個別異常外掛或極低前級衰減會阻斷訊號或輸出靜音。",
			"Current DSP state: {0} (VST3={1}). A faulty plugin or extreme negative preamp can block the signal or output silence.",
			"État DSP actuel : {0} (VST3={1}). Un plugin défectueux ou une forte atténuation peut couper le signal.",
			"Текущее состояние DSP: {0} (VST3={1}). Сбойный плагин или сильное ослабление предусилителя могут заглушить звук.",
			"Estado DSP actual: {0} (VST3={1}). Un plugin defectuoso o una atenuación extrema puede silenciar la señal.",
			"現在の DSP 状態：{0}（VST3={1}）。一部プラグインの異常や極端なプリアンプ減衰により無音になることがあります。",
			"현재 DSP 상태: {0} (VST3={1}). 일부 오류 플러그인이나 과도한 프리앰프 감쇄는 신호를 차단하거나 무음을 유발합니다.");
		Add(
			"当前会话未记录未处理的输出崩溃或播放异常",
			"目前工作階段未記錄未處理的輸出當機或播放異常",
			"No unhandled output crashes or playback errors recorded in this session",
			"Aucun plantage de sortie ni erreur de lecture non gérée dans cette session",
			"В текущем сеансе не зафиксировано необработанных сбоев вывода или воспроизведения",
			"No se han registrado fallos de salida ni errores de reproducción en esta sesión",
			"現在のセッションで未処理の出力クラッシュや再生異常は記録されていません",
			"현재 세션에서 처리되지 않은 출력 충돌이나 재생 오류가 기록되지 않았습니다");
		Add(
			"当前升频设置：Mode={0}，输出缓冲={1} ms。部分 USB DAC 或蓝牙耳塞不支持过高的目标采样率，或低缓冲下易出现爆音/无声，可临时恢复原生直通对比确认。",
			"目前升頻設定：Mode={0}，輸出緩衝={1} ms。部分 USB DAC 或藍牙耳塞不支援過高的目標取樣率，或低緩衝下易出現爆音/無聲，可暫時恢復原生直通對比確認。",
			"Current upsampling: Mode={0}, Buffer={1} ms. Some USB DACs or Bluetooth earbuds do not support very high target rates or crackle with small buffers. Try restoring native bypass to compare.",
			"Suréchantillonnage actuel : Mode={0}, Tampon={1} ms. Certains DAC USB ou écouteurs Bluetooth ne supportent pas des fréquences élevées ou un tampon faible.",
			"Текущий апсемплинг: Mode={0}, Буфер={1} ms. Некоторые USB-ЦАП или Bluetooth-наушники не поддерживают сверхвысокие частоты или хрипят при малом буфере.",
			"Sobremuestreo actual: Mode={0}, Búfer={1} ms. Algunos DAC USB o auriculares Bluetooth no admiten frecuencias muy altas o chasquean con búfer bajo.",
			"現在のアップサンプリング設定：Mode={0}、出力バッファ={1} ms。一部の USB DAC や Bluetooth イヤホンは高サンプルレート非対応、または低バッファで音割れ・無音になるためネイティブ出力で比較確認できます。",
			"현재 업샘플링 설정: Mode={0}, 출력 버퍼={1} ms. 일부 USB DAC나 블루투스 이어폰은 과도한 목표 샘플레이트를 지원하지 않거나 낮은 버퍼에서 잡음/무음이 발생할 수 있어 네이티브 직출력으로 비교해 볼 수 있습니다.");
		Add("当前未加载曲目", "目前未載入曲目", "No track loaded", "Aucune piste chargée", "Трек не загружен", "Ninguna pista cargada", "曲が読み込まれていません", "로드된 곡 없음");
		Add(
			"当前模式：{0}。WASAPI 独占模式与部分 ASIO 驱动容易被浏览器、语音通话或其他播放器抢占导致“点击播放后瞬间停止或无声”。建议先切回兼容性最佳的 WASAPI 共享模式。",
			"目前模式：{0}。WASAPI 獨佔模式與部分 ASIO 驅動容易被瀏覽器、語音通話或其他播放器搶佔導致「點擊播放後瞬間停止或無聲」。建議先切回相容性最佳的 WASAPI 共用模式。",
			"Current mode: {0}. WASAPI Exclusive and some ASIO drivers are easily preempted by browsers, voice calls, or other players, causing instant stop or silence. Switch to WASAPI Shared for best compatibility.",
			"Mode actuel : {0}. Le mode exclusif WASAPI et certains pilotes ASIO sont facilement préemptés par les navigateurs ou appels vocaux, causant un arrêt ou silence. Passez en WASAPI partagé.",
			"Текущий режим: {0}. Монопольный WASAPI и некоторые ASIO-драйверы могут перехватываться браузером или звонками, вызывая остановку или тишину. Переключитесь в WASAPI Shared.",
			"Modo actual: {0}. WASAPI exclusivo y algunos controladores ASIO pueden ser bloqueados por navegadores o llamadas, causando detención o silencio. Cambie a WASAPI compartido.",
			"現在のモード：{0}。WASAPI 排他モードや一部 ASIO ドライバーはブラウザ・通話・他プレーヤーに占有され「再生直後に停止・無音」になりやすいため、最も互換性の高い WASAPI 共有モードへの切替を推奨します。",
			"현재 모드: {0}. WASAPI 단독 모드 및 일부 ASIO 드라이버는 브라우저, 음성 통화, 다른 플레이어에 점유되어 '재생 직후 정지 또는 무음'이 발생하기 쉽습니다. 호환성이 가장 좋은 WASAPI 공유 모드로 전환해 보세요.");
		Add(
			"当前目标设备：{0}{1}。拔插耳机、蓝牙休眠重连或外置 DAC 断电后，旧设备句柄会失效。点此可重新扫描并重绑当前默认声卡。",
			"目前目標裝置：{0}{1}。拔插耳機、藍牙休眠重連或外置 DAC 斷電後，舊裝置控制代碼會失效。點此可重新掃描並重綁目前預設音效卡。",
			"Target device: {0}{1}. Unplugging headphones, Bluetooth sleep/reconnect, or external DAC power cycling invalidates the old handle. Click to rescan and rebind the current default device.",
			"Périphérique cible : {0}{1}. Débrancher un casque, mettre en veille le Bluetooth ou couper un DAC invalide l'ancien identifiant. Cliquez pour réassocier.",
			"Целевое устройство: {0}{1}. Отключение наушников, сон Bluetooth или выключение внешнего ЦАП делают старый дескриптор недействительным. Нажмите для перепривязки.",
			"Dispositivo destino: {0}{1}. Desconectar auriculares, suspender Bluetooth o apagar un DAC invalida el identificador. Pulse para reasignar el predeterminado.",
			"現在の対象デバイス：{0}{1}。イヤホン抜差し・Bluetooth スリープ復帰・外付け DAC 電源断の後、古いデバイスハンドルが無効になります。ここをクリックして現在の既定デバイスを再紐付けできます。",
			"현재 대상 장치: {0}{1}. 이어폰 탈착, 블루투스 절전 재연결 또는 외장 DAC 전원 차단 후 기존 장치 핸들이 무효화됩니다. 여기를 눌러 현재 기본 장치로 다시 연결하세요.");
		Add(
			"当前系统音量：{0}%（静音={1}），FurinaPlayer 应用音量：{2}%。如果被误静音或前级负增益过大，即使播放进度走动也听不见声音。",
			"目前系統音量：{0}%（靜音={1}），FurinaPlayer 應用音量：{2}%。如果被誤靜音或前級負增益過大，即使播放進度走動也聽不見聲音。",
			"System volume: {0}% (Muted={1}), FurinaPlayer app volume: {2}%. If muted by mistake or preamp attenuation is too large, no sound will be heard even as playback progresses.",
			"Volume système : {0} % (Muet={1}), volume FurinaPlayer : {2} %. En cas de sourdine ou de forte atténuation, la lecture avance sans son.",
			"Системная громкость: {0}% (Без звука={1}), громкость FurinaPlayer: {2}%. При случайном отключении звука или сильном ослаблении звука не будет даже при движении ползунка.",
			"Volumen del sistema: {0} % (Silencio={1}), volumen de FurinaPlayer: {2} %. Si está silenciado o con mucha atenuación, la barra avanza sin sonido.",
			"現在のシステム音量：{0}%（ミュート={1}）、FurinaPlayer アプリ音量：{2}%。誤ミュートや大きな負のプリアンプ設定がある場合、再生が進んでも音が出ません。",
			"현재 시스템 음량: {0}% (음소거={1}), FurinaPlayer 앱 음량: {2}%. 실수로 음소거되었거나 프리앰프 감쇄가 크면 재생 막대가 움직여도 소리가 들리지 않습니다.");
		Add(
			"当前配置的输出设备已离线或断开，播放按钮可能无响应或回退默认设备",
			"目前設定的輸出裝置已離線或斷開，播放按鈕可能無回應或回退預設裝置",
			"Configured output device is offline or disconnected; Play may not respond or will fall back to default",
			"Le périphérique de sortie configuré est hors ligne ; la lecture peut ne pas répondre ou basculer par défaut",
			"Настроенное устройство вывода отключено; кнопка воспроизведения может не реагировать или переключиться на стандартное",
			"El dispositivo de salida configurado está desconectado; reproducir puede no responder o volver al predeterminado",
			"設定された出力デバイスがオフラインまたは切断されているため、再生ボタンが反応しないか既定デバイスにフォールバックする可能性があります",
			"설정된 출력 장치가 오프라인이거나 연결이 끊겨 재생 버튼이 응답하지 않거나 기본 장치로 대체될 수 있습니다");
		Add(
			"当前队列无待播曲目或设备仍被占用，请尝试切换为 WASAPI 共享模式或在曲库点选一首歌曲播放。",
			"目前佇列無待播曲目或裝置仍被佔用，請嘗試切換為 WASAPI 共用模式或在曲庫點選一首歌曲播放。",
			"No track in queue or device is still busy. Try switching to WASAPI Shared mode or selecting a song from the library.",
			"Aucune piste en file d'attente ou périphérique occupé. Passez en WASAPI partagé ou lancez un titre depuis la bibliothèque.",
			"В очереди нет треков или устройство занято. Переключитесь в WASAPI Shared или выберите трек в медиатеке.",
			"No hay pistas en cola o el dispositivo sigue ocupado. Cambie a WASAPI compartido o elija una canción en la biblioteca.",
			"キューに再生待ちの曲がないかデバイスが占有されています。WASAPI 共有モードへ切り替えるか、ライブラリから曲を選択してください。",
			"현재 대기열에 재생할 곡이 없거나 장치가 여전히 사용 중입니다. WASAPI 공유 모드로 전환하거나 라이브러리에서 곡을 선택해 보세요.");
		Add(
			"所有声卡/耳机均离线或被禁用。请检查物理连接或在 Windows 声音设置中启用设备。",
			"所有音效卡/耳機均離線或被停用。請檢查實體連接或在 Windows 音效設定中啟用裝置。",
			"All sound cards/headphones are offline or disabled. Check physical connections or enable a device in Windows Sound settings.",
			"Toutes les cartes son/casques sont hors ligne ou désactivés. Vérifiez les branchements ou activez un périphérique dans Windows.",
			"Все звуковые карты и наушники отключены. Проверьте кабели или включите устройство в параметрах звука Windows.",
			"Todas las tarjetas o auriculares están desconectados o deshabilitados. Revise las conexiones o habilite un dispositivo en Windows.",
			"すべてのサウンドカード／ヘッドホンがオフラインまたは無効です。物理接続を確認するか Windows サウンド設定でデバイスを有効にしてください。",
			"모든 사운드 카드/헤드폰이 오프라인이거나 비활성화되었습니다. 물리적 연결을 확인하거나 Windows 소리 설정에서 장치를 활성화하세요.");
		Add(
			"所有音频与效果器设置已安全恢复出厂默认，音乐库与外观配置完好保留。",
			"所有音訊與效果器設定已安全恢復原廠預設，音樂庫與外觀設定完好保留。",
			"All audio and effect settings safely restored to defaults; library and appearance settings preserved.",
			"Tous les paramètres audio et effets ont été réinitialisés ; la bibliothèque et l'apparence sont conservées.",
			"Все настройки звука и эффектов безопасно сброшены; медиатека и оформление сохранены.",
			"Todos los ajustes de audio y efectos se restablecieron con seguridad; biblioteca y apariencia conservadas.",
			"すべてのオーディオおよびエフェクト設定を工場出荷時に安全に復元しました。音楽ライブラリと外観設定は保持されています。",
			"모든 오디오 및 이펙트 설정이 안전하게 기본값으로 복원되었으며 라이브러리와 테마 설정은 유지되었습니다.");
		Add(
			"所选 ASIO 驱动不可用或为空（可用驱动 {0} 个）",
			"所選 ASIO 驅動程式不可用或為空（可用驅動 {0} 個）",
			"Selected ASIO driver is unavailable or empty ({0} available)",
			"Le pilote ASIO sélectionné est indisponible ou vide ({0} disponible(s))",
			"Выбранный драйвер ASIO недоступен или пуст (доступно: {0})",
			"El controlador ASIO seleccionado no está disponible o está vacío ({0} disponibles)",
			"選択した ASIO ドライバーが利用不可または空です（利用可能 {0} 件）",
			"선택한 ASIO 드라이버를 사용할 수 없거나 비어 있습니다 (사용 가능 {0}개)");
		Add(
			"按步骤检查音量静音、输出模式冲突、设备绑定、SRC 升频、VST3 链路并用 523Hz 测试提示音现场验证发声。",
			"按步驟檢查音量靜音、輸出模式衝突、裝置繫結、SRC 升頻、VST3 鏈路並用 523Hz 測試提示音現場驗證發聲。",
			"Step through volume/mute, output mode conflicts, device binding, SRC upsampling, VST3 chain, and verify live output with a 523Hz test chime.",
			"Vérifiez étape par étape le volume, les conflits de mode, le périphérique, le suréchantillonnage SRC, VST3 et testez avec un bip à 523 Hz.",
			"Пошагово проверьте громкость, конфликты режимов, привязку устройства, апсемплинг SRC, VST3 и проверьте звук сигналом 523 Гц.",
			"Revise paso a paso volumen, conflictos de modo, dispositivo, sobremuestreo SRC, VST3 y pruebe el sonido con un tono de 523 Hz.",
			"音量ミュート・出力モード競合・デバイス紐付け・SRC アップサンプリング・VST3 チェーンを順に確認し、523Hz テスト音で実際の発音を検証します。",
			"음량 음소거, 출력 모드 충돌, 장치 연결, SRC 업샘플링, VST3 체인을 단계별로 점검하고 523Hz 테스트 신호음으로 실제 출력을 검증합니다.");
		Add("捕获到最近一次播放中断异常", "擷取到最近一次播放中斷異常", "Caught latest playback interruption error", "Dernière erreur d'interruption de lecture capturée", "Зафиксирован недавний сбой прерывания воспроизведения", "Se capturó el último error de interrupción de reproducción", "直近の再生中断エラーを検出しました", "최근 재생 중단 예외가 감지되었습니다");
		Add("播放器内部音量为 0%", "播放器內部音量為 0%", "Player internal volume is 0%", "Le volume interne du lecteur est à 0 %", "Внутренняя громкость плеера равна 0%", "El volumen interno del reproductor está al 0 %", "プレーヤー内部音量が 0% です", "플레이어 내부 음량이 0%입니다");
		Add("播放异常", "播放異常", "Playback Error", "Erreur de lecture", "Ошибка воспроизведения", "Error de reproducción", "再生異常", "재생 오류");
		Add("播放测试提示音", "播放測試提示音", "Play Test Chime", "Lire le son de test", "Воспроизвести тестовый сигнал", "Reproducir tono de prueba", "テストトーンを再生", "테스트 신호음 재생");
		Add(
			"播放状态为 Playing 但底层音频线程未处于运行状态",
			"播放狀態為 Playing 但底層音訊執行緒未處於運行狀態",
			"State is Playing but the underlying audio thread is not running",
			"L'état est en lecture mais le thread audio sous-jacent ne tourne pas",
			"Статус Playing, но базовый аудиопоток не выполняется",
			"El estado es Playing pero el hilo de audio subyacente no está activo",
			"再生状態が Playing ですが、下層のオーディオスレッドが稼働していません",
			"재생 상태가 Playing이지만 하위 오디오 스레드가 실행 중이 아닙니다");
		Add("收起 6 段详细信号链路状态 ▴", "收起 6 段詳細訊號鏈路狀態 ▴", "Hide 6-Stage Signal Pipeline ▴", "Masquer les 6 étages du signal ▴", "Скрыть 6 этапов аудиотракта ▴", "Ocultar cadena de señal de 6 etapas ▴", "6段階の詳細信号パイプラインを折りたたむ ▴", "6단계 상세 신호 파이프라인 접기 ▴");
		Add("旁路升频与高风险插件", "旁路升頻與高風險外掛", "Bypass Upsampling & Risky Plugins", "Contourner suréchantillonnage et plugins", "Обойти апсемплинг и рискованные плагины", "Omitir sobremuestreo y plugins de riesgo", "アップサンプリングと高リスクプラグインをバイパス", "업샘플링 및 고위험 플러그인 우회");
		Add("旁路插件并重建引擎", "旁路外掛並重建引擎", "Bypass Plugins & Rebuild Engine", "Contourner les plugins et reconstruire", "Обойти плагины и пересоздать движок", "Omitir plugins y reconstruir motor", "プラグインをバイパスしてエンジン再構築", "플러그인 우회 및 엔진 재구성");
		Add(
			"无需退出软件，快速释放并重建卡死音频引擎，或安全还原所有音频与 DSP 设置（音乐库目录与外观主题完好保留）。",
			"無需退出軟體，快速釋放並重建卡死音訊引擎，或安全還原所有音訊與 DSP 設定（音樂庫目錄與外觀主題完好保留）。",
			"Quickly release and rebuild a stuck audio engine without exiting, or safely reset all audio & DSP settings (preserving library & theme).",
			"Libérez et reconstruisez rapidement un moteur audio bloqué sans quitter, ou réinitialisez les réglages audio et DSP (bibliothèque et thème conservés).",
			"Быстро освободите и пересоздайте зависший аудиодвижок без выхода или сбросьте настройки аудио и DSP (медиатека и тема сохранятся).",
			"Libere y reconstruya rápidamente un motor de audio bloqueado sin salir, o restablezca ajustes de audio y DSP (conservando biblioteca y tema).",
			"アプリを終了せずに固まったオーディオエンジンを解放・再構築したり、すべてのオーディオ・DSP 設定を安全に初期化できます（ライブラリと外観は保持）。",
			"프로그램을 종료하지 않고 멈춘 오디오 엔진을 빠르게 해제 및 재구성하거나 모든 오디오/DSP 설정을 안전하게 초기화합니다(라이브러리 및 테마 유지).");
		Add("是", "是", "Yes", "Oui", "Да", "Sí", "はい", "예");
		Add("暂时旁路升频与高风险插件", "暫時旁路升頻與高風險外掛", "Temporarily Bypass Upsampling & Risky Plugins", "Contourner temporairement suréchantillonnage et plugins", "Временно обойти апсемплинг и плагины", "Omitir temporalmente sobremuestreo y plugins", "アップサンプリングと高リスクプラグインを一時バイパス", "업샘플링 및 고위험 플러그인 임시 우회");
		Add("最近音频引擎报错: {0}", "最近音訊引擎報錯: {0}", "Latest audio engine error: {0}", "Dernière erreur moteur audio : {0}", "Последняя ошибка аудиодвижка: {0}", "Último error del motor de audio: {0}", "最新のオーディオエンジンエラー: {0}", "최근 오디오 엔진 오류: {0}");
		Add("未加载", "未載入", "Not Loaded", "Non chargé", "Не загружено", "No cargado", "未読み込み", "로드되지 않음");
		Add("未发现活跃音频输出设备", "未發現活躍音訊輸出裝置", "No active audio output devices found", "Aucun périphérique de sortie audio actif trouvé", "Активные устройства вывода звука не найдены", "No se encontraron dispositivos de salida activos", "アクティブなオーディオ出力デバイスが見つかりません", "활성 오디오 출력 장치를 찾을 수 없습니다");
		Add(
			"未检测到任何可用的 Windows 音频输出设备（耳机/扬声器未接入或驱动异常）",
			"未偵測到任何可用的 Windows 音訊輸出裝置（耳機/揚聲器未接入或驅動異常）",
			"No available Windows audio output devices detected (headphones/speakers unplugged or driver issue)",
			"Aucun périphérique de sortie Windows disponible détecté (casque/haut-parleurs débranchés ou pilote défaillant)",
			"Не обнаружено доступных устройств вывода Windows (наушники/колонки не подключены или сбой драйвера)",
			"No se detectaron dispositivos de salida de Windows disponibles (auriculares/altavoces desconectados o fallo de controlador)",
			"利用可能な Windows オーディオ出力デバイスが検出されません（イヤホン／スピーカー未接続またはドライバー異常）",
			"사용 가능한 Windows 오디오 출력 장치가 감지되지 않았습니다 (이어폰/스피커 미연결 또는 드라이버 오류)");
		Add("未检测到可用渲染设备", "未偵測到可用轉譯裝置", "No available rendering device detected", "Aucun périphérique de rendu disponible", "Доступное устройство воспроизведения не обнаружено", "No se detectó dispositivo de reproducción disponible", "利用可能なレンダリングデバイスが検出されません", "사용 가능한 렌더링 장치가 감지되지 않았습니다");
		Add("未选择 ASIO 驱动", "未選擇 ASIO 驅動程式", "No ASIO driver selected", "Aucun pilote ASIO sélectionné", "Драйвер ASIO не выбран", "No se seleccionó controlador ASIO", "ASIO ドライバーが未選択です", "ASIO 드라이버가 선택되지 않았습니다");
		Add("未选择曲目", "未選擇曲目", "No Track Selected", "Aucune piste sélectionnée", "Трек не выбран", "Ninguna pista seleccionada", "曲未選択", "선택된 곡 없음");
		Add("查看 6 段详细信号链路状态 ▾", "查看 6 段詳細訊號鏈路狀態 ▾", "View 6-Stage Signal Pipeline ▾", "Afficher les 6 étages du signal ▾", "Показать 6 этапов аудиотракта ▾", "Ver cadena de señal de 6 etapas ▾", "6段階の詳細信号パイプラインを表示 ▾", "6단계 상세 신호 파이프라인 보기 ▾");
		Add("检查 1/6 · Windows 音频渲染端点", "檢查 1/6 · Windows 音訊轉譯端點", "Check 1/6 · Windows Audio Rendering Endpoint", "Étape 1/6 · Point de rendu audio Windows", "Проверка 1/6 · Аудиоустройство вывода Windows", "Paso 1/6 · Punto de salida de audio Windows", "検査 1/6 · Windows オーディオレンダリングエンドポイント", "점검 1/6 · Windows 오디오 렌더링 엔드포인트");
		Add("检查 2/6 · 静音与通道增益风险", "檢查 2/6 · 靜音與聲道增益風險", "Check 2/6 · Mute & Channel Gain Risk", "Étape 2/6 · Risque de sourdine et de gain", "Проверка 2/6 · Риск тишины и усиления канала", "Paso 2/6 · Riesgo de silencio y ganancia", "検査 2/6 · ミュートとチャンネルゲインリスク", "점검 2/6 · 음소거 및 채널 게인 위험");
		Add("检查 3/6 · 选定设备 ID 与驱动匹配度", "檢查 3/6 · 選定裝置 ID 與驅動匹配度", "Check 3/6 · Device ID & Driver Match", "Étape 3/6 · Correspondance ID et pilote", "Проверка 3/6 · Совпадение ID устройства и драйвера", "Paso 3/6 · Coincidencia de ID y controlador", "検査 3/6 · 選択デバイス ID とドライバー一致度", "점검 3/6 · 선택 장치 ID 및 드라이버 일치 여부");
		Add("检查 4/6 · 采样率与 WASAPI 独占兼容探测", "檢查 4/6 · 取樣率與 WASAPI 獨佔相容偵測", "Check 4/6 · Sample Rate & WASAPI Exclusive Probe", "Étape 4/6 · Fréquence et mode exclusif WASAPI", "Проверка 4/6 · Частота и монопольный режим WASAPI", "Paso 4/6 · Frecuencia y modo exclusivo WASAPI", "検査 4/6 · サンプルレートと WASAPI 排他互換検出", "점검 4/6 · 샘플레이트 및 WASAPI 단독 호환성 탐지");
		Add("检查 5/6 · 解码器与 DSP 链路完整性", "檢查 5/6 · 解碼器與 DSP 鏈路完整性", "Check 5/6 · Decoder & DSP Pipeline Integrity", "Étape 5/6 · Intégrité décodeur et chaîne DSP", "Проверка 5/6 · Целостность декодера и тракта DSP", "Paso 5/6 · Integridad de decodificador y DSP", "検査 5/6 · デコーダーと DSP パイプライン整合性", "점검 5/6 · 디코더 및 DSP 파이프라인 무결성");
		Add("检查 6/6 · 最近播放错误与引擎状态", "檢查 6/6 · 最近播放錯誤與引擎狀態", "Check 6/6 · Recent Playback Errors & Engine State", "Étape 6/6 · Erreurs récentes et état moteur", "Проверка 6/6 · Недавние ошибки и статус движка", "Paso 6/6 · Errores recientes y estado del motor", "検査 6/6 · 最近の再生エラーとエンジン状態", "점검 6/6 · 최근 재생 오류 및 엔진 상태");
		Add("检测到 {0} 个活跃输出设备（默认：{1}）", "偵測到 {0} 個活躍輸出裝置（預設：{1}）", "Detected {0} active output device(s) (Default: {1})", "{0} périphérique(s) de sortie actif(s) détecté(s) (Par défaut : {1})", "Обнаружено активных устройств вывода: {0} (по умолч.: {1})", "Se detectaron {0} dispositivo(s) de salida activo(s) (Predet.: {1})", "{0} 個のアクティブ出力デバイスを検出（既定：{1}）", "활성 출력 장치 {0}개 감지됨 (기본: {1})");
		Add("检测到大幅负增益衰减", "偵測到大幅負增益衰減", "Large negative gain attenuation detected", "Forte atténuation de gain négatif détectée", "Обнаружено сильное отрицательное ослабление усиления", "Se detectó una gran atenuación de ganancia negativa", "大幅な負のゲイン減衰を検出しました", "큰 음수 게인 감쇄가 감지되었습니다");
		Add("检测到的异常原因与处理提示：", "偵測到的異常原因與處理提示：", "Detected Causes & Remediation Tips:", "Causes détectées et conseils de résolution :", "Обнаруженные причины и рекомендации:", "Causas detectadas y sugerencias de solución:", "検出された異常原因と対処のヒント：", "감지된 이상 원인 및 해결 안내:");
		Add("正在停止当前流并清理 NAudio / LibVLC 后端实例...", "正在停止目前串流並清理 NAudio / LibVLC 後端執行個體...", "Stopping current stream and releasing NAudio / LibVLC backend instances...", "Arrêt du flux et libération des instances NAudio / LibVLC...", "Остановка потока и очистка экземпляров NAudio / LibVLC...", "Deteniendo flujo y liberando instancias NAudio / LibVLC...", "現在のストリームを停止し、NAudio / LibVLC バックエンドを解放中...", "현재 스트림을 중지하고 NAudio / LibVLC 백엔드 인스턴스를 정리하는 중...");
		Add("正在停止播放并备份音乐库目录与外观设定...", "正在停止播放並備份音樂庫目錄與外觀設定...", "Stopping playback and backing up library folders & appearance settings...", "Arrêt de la lecture et sauvegarde des dossiers et du thème...", "Остановка воспроизведения и резервное копирование медиатеки и темы...", "Deteniendo reproducción y respaldando biblioteca y apariencia...", "再生を停止し、音楽ライブラリと外観設定をバックアップ中...", "재생을 중지하고 라이브러리 폴더 및 테마 설정을 백업하는 중...");
		Add("正在分析引擎运行日志与热切换恢复计数...", "正在分析引擎運行日誌與熱切換恢復計數...", "Analyzing engine runtime logs and hot-recovery counts...", "Analyse des journaux moteur et des reprises à chaud...", "Анализ журналов движка и счётчиков горячего восстановления...", "Analizando registros del motor y recuentos de recuperación...", "エンジン実行ログとホットリカバリ回数を解析中...", "엔진 실행 로그 및 핫 복구 횟수를 분석하는 중...");
		Add("正在初始化修复操作...", "正在初始化修復操作...", "Initializing repair action...", "Initialisation de la réparation...", "Инициализация исправления...", "Inicializando reparación...", "修復処理を初期化中...", "복구 작업을 초기화하는 중...");
		Add("正在启动 6 项音频兼容性体检...", "正在啟動 6 項音訊相容性體檢...", "Starting 6-item audio compatibility checkup...", "Démarrage de l'analyse de compatibilité en 6 points...", "Запуск 6-этапной проверки совместимости аудио...", "Iniciando análisis de compatibilidad de audio de 6 puntos...", "6項目のオーディオ互換性診断を開始中...", "6가지 오디오 호환성 점검을 시작하는 중...");
		Add("正在将输出缓冲调优至高采样率兼容值 (200 ms)...", "正在將輸出緩衝調優至高取樣率相容值 (200 ms)...", "Tuning output buffer to high-sample-rate compatible value (200 ms)...", "Ajustement du tampon de sortie à une valeur sûre (200 ms)...", "Настройка буфера вывода на совместимое значение (200 ms)...", "Ajustando búfer de salida a un valor compatible (200 ms)...", "出力バッファを高サンプルレート互換値 (200 ms) に調整中...", "출력 버퍼를 고샘플레이트 호환 값(200 ms)으로 조정하는 중...");
		Add("正在将重置后的默认音频配置下发至实时 DSP 引擎...", "正在將重設後的預設音訊設定下發至即時 DSP 引擎...", "Applying reset default audio config to the live DSP engine...", "Application de la configuration audio par défaut au moteur DSP...", "Применение сброшенных настроек звука к живому движку DSP...", "Aplicando configuración de audio predeterminada al motor DSP...", "リセット後の既定オーディオ設定をリアルタイム DSP エンジンへ適用中...", "초기화된 기본 오디오 설정을 실시간 DSP 엔진에 적용하는 중...");
		Add("正在应用新缓冲参数到音频会话...", "正在套用新緩衝參數到音訊工作階段...", "Applying new buffer parameters to audio session...", "Application des nouveaux paramètres de tampon à la session...", "Применение новых параметров буфера к аудиосеансу...", "Aplicando nuevos parámetros de búfer a la sesión de audio...", "新しいバッファ設定をオーディオセッションへ適用中...", "새 버퍼 매개변수를 오디오 세션에 적용하는 중...");
		Add("正在恢复 FurinaPlayer 应用内安全音量与前级增益...", "正在恢復 FurinaPlayer 應用內安全音量與前級增益...", "Restoring safe FurinaPlayer app volume and preamp gain...", "Restauration du volume interne FurinaPlayer et du préampli...", "Восстановление безопасной громкости FurinaPlayer и предусиления...", "Restaurando volumen seguro de FurinaPlayer y preamplificador...", "FurinaPlayer アプリ内の安全音量とプリアンプゲインを復元中...", "FurinaPlayer 앱 내부 안전 음량 및 프리앰프 게인을 복구하는 중...");
		Add("正在探测目标设备 MixFormat 与独占权限...", "正在偵測目標裝置 MixFormat 與獨佔權限...", "Probing target device MixFormat and exclusive access...", "Sondage du MixFormat cible et de l'accès exclusif...", "Проверка MixFormat целевого устройства и монопольного доступа...", "Sondeando MixFormat del dispositivo y acceso exclusivo...", "対象デバイスの MixFormat と排他アクセス権限を検出中...", "대상 장치의 MixFormat 및 단독 권한을 탐지하는 중...");
		Add("正在暂时关闭高级升频 (FurinaSrc -> Off)...", "正在暫時關閉進階升頻 (FurinaSrc -> Off)...", "Temporarily disabling advanced upsampling (FurinaSrc -> Off)...", "Désactivation temporaire du suréchantillonnage (FurinaSrc -> Off)...", "Временное отключение апсемплинга (FurinaSrc -> Off)...", "Desactivando temporalmente el sobremuestreo (FurinaSrc -> Off)...", "高度なアップサンプリングを一時オフ中 (FurinaSrc -> Off)...", "고급 업샘플링을 임시로 끄는 중 (FurinaSrc -> Off)...");
		Add("正在暂时旁路 VST3 插件链并检查信号直通...", "正在暫時旁路 VST3 外掛鏈並檢查訊號直通...", "Temporarily bypassing VST3 plugin chain and verifying signal pass-through...", "Contournement temporaire des plugins VST3 et test du signal direct...", "Временный обход цепочки VST3 и проверка прямого сигнала...", "Omitiendo temporalmente plugins VST3 y comprobando señal directa...", "VST3 プラグインチェーンを一時バイパスして信号直通を確認中...", "VST3 플러그인 체인을 임시 우회하고 신호 패스스루를 확인하는 중...");
		Add("正在枚举活跃 WASAPI 输出设备并检查系统服务可用性...", "正在列舉活躍 WASAPI 輸出裝置並檢查系統服務可用性...", "Enumerating active WASAPI output devices and checking system service availability...", "Énumération des périphériques WASAPI actifs et du service système...", "Перечисление активных устройств WASAPI и проверка системной службы...", "Enumerando dispositivos WASAPI activos y comprobando el servicio...", "アクティブな WASAPI 出力デバイスを列挙し、システムサービスを確認中...", "활성 WASAPI 출력 장치를 나열하고 시스템 서비스 가용성을 확인하는 중...");
		Add("正在校验 LibVLC、VST3 与实时均衡器前级裕量...", "正在校驗 LibVLC、VST3 與即時等化器前級餘量...", "Verifying LibVLC, VST3, and real-time EQ preamp headroom...", "Vérification de LibVLC, VST3 et de la marge du préampli EQ...", "Проверка LibVLC, VST3 и запаса предусилителя эквалайзера...", "Verificando LibVLC, VST3 y margen de preamplificador EQ...", "LibVLC・VST3・リアルタイム EQ プリアンプマージンを検証中...", "LibVLC, VST3 및 실시간 EQ 프리앰프 헤드룸을 검증하는 중...");
		Add("正在校验已保存的 OutputDeviceId 与当前硬件拓扑...", "正在校驗已儲存的 OutputDeviceId 與目前硬體拓撲...", "Verifying saved OutputDeviceId against current hardware topology...", "Vérification de l'OutputDeviceId enregistré face au matériel actuel...", "Проверка сохранённого OutputDeviceId и текущей топологии устройств...", "Verificando OutputDeviceId guardado con la topología de hardware actual...", "保存された OutputDeviceId と現在のハードウェア構成を照合中...", "저장된 OutputDeviceId와 현재 하드웨어 구성을 대조하는 중...");
		Add("正在检查 Windows 设备静音状态、App 音量与 DSP 极端衰减...", "正在檢查 Windows 裝置靜音狀態、App 音量與 DSP 極端衰減...", "Checking Windows device mute state, app volume, and extreme DSP attenuation...", "Vérification de la sourdine Windows, du volume et de l'atténuation DSP...", "Проверка отключения звука Windows, громкости приложения и ослабления DSP...", "Comprobando silencio de Windows, volumen de app y atenuación DSP...", "Windows デバイスのミュート状態・アプリ音量・DSP 極端減衰を確認中...", "Windows 장치 음소거 상태, 앱 음량 및 DSP 과도 감쇄를 확인하는 중...");
		Add("正在检查当前曲目句柄并尝试重新唤醒播放...", "正在檢查目前曲目控制代碼並嘗試重新喚醒播放...", "Checking current track handle and attempting to wake playback...", "Vérification de la piste actuelle et tentative de reprise...", "Проверка дескриптора текущего трека и попытка возобновить воспроизведение...", "Comprobando pista actual e intentando reactivar la reproducción...", "現在の曲ハンドルを確認し、再生の再起動を試行中...", "현재 곡 핸들을 확인하고 재생을 다시 깨우는 중...");
		Add("正在检测并解除 Windows 默认输出终端静音...", "正在偵測並解除 Windows 預設輸出終端靜音...", "Detecting and unmuting Windows default output endpoint...", "Détection et levée de sourdine du périphérique Windows par défaut...", "Поиск и включение звука на устройстве Windows по умолчанию...", "Detectando y quitando silencio del dispositivo predeterminado de Windows...", "Windows 既定出力エンドポイントのミュートを検出して解除中...", "Windows 기본 출력 엔드포인트의 음소거를 감지하고 해제하는 중...");
		Add("正在缓冲加载", "正在緩衝載入", "Buffering", "Mise en mémoire tampon", "Буферизация", "Almacenando en búfer", "バッファリング中", "버퍼링 중");
		Add("正在还原输出模式 (WASAPI 共享)、系统默认设备与 200 ms 缓冲...", "正在還原輸出模式 (WASAPI 共用)、系統預設裝置與 200 ms 緩衝...", "Restoring output mode (WASAPI Shared), system default device, and 200 ms buffer...", "Restauration du mode WASAPI partagé, périphérique par défaut et tampon 200 ms...", "Восстановление режима WASAPI Shared, устройства по умолчанию и буфера 200 ms...", "Restaurando modo WASAPI compartido, dispositivo predeterminado y búfer 200 ms...", "出力モード (WASAPI 共有)・システム既定デバイス・200 ms バッファを復元中...", "출력 모드(WASAPI 공유), 시스템 기본 장치 및 200 ms 버퍼를 복원하는 중...");
		Add("正在通过当前音频输出端点发送 523Hz/784Hz 测试提示音...", "正在透過目前音訊輸出端點發送 523Hz/784Hz 測試提示音...", "Sending 523Hz/784Hz test chime through the current audio output endpoint...", "Envoi du son de test 523 Hz/784 Hz via la sortie audio actuelle...", "Отправка тестового сигнала 523Hz/784Hz через текущее устройство вывода...", "Enviando tono de prueba 523Hz/784Hz por el punto de salida actual...", "現在のオーディオ出力エンドポイント経由で 523Hz/784Hz テスト音を送信中...", "현재 오디오 출력 엔드포인트로 523Hz/784Hz 테스트 신호음을 전송하는 중...");
		Add("正在采集音频引擎会话与 Windows 端点状态...", "正在採集音訊引擎工作階段與 Windows 端點狀態...", "Collecting audio engine session and Windows endpoint status...", "Collecte de l'état de la session audio et des sorties Windows...", "Сбор состояния сеанса аудиодвижка и конечных точек Windows...", "Recopilando estado de sesión de audio y puntos de salida Windows...", "オーディオエンジンセッションと Windows エンドポイント状態を収集中...", "오디오 엔진 세션 및 Windows 엔드포인트 상태를 수집하는 중...");
		Add("正在释放可能的独占/ASIO 锁并切回 WASAPI 共享模式...", "正在釋放可能的獨佔/ASIO 鎖並切回 WASAPI 共用模式...", "Releasing possible Exclusive/ASIO locks and switching back to WASAPI Shared...", "Libération des verrous exclusifs/ASIO et retour en WASAPI partagé...", "Снятие блокировок монопольного/ASIO режима и переход в WASAPI Shared...", "Liberando bloqueos exclusivos/ASIO y volviendo a WASAPI compartido...", "排他／ASIO ロックを解放して WASAPI 共有モードへ戻しています...", "가능한 단독/ASIO 잠금을 해제하고 WASAPI 공유 모드로 전환하는 중...");
		Add("正在重建解码器、DSP 链路与输出端点绑定...", "正在重建解碼器、DSP 鏈路與輸出端點繫結...", "Rebuilding decoder, DSP pipeline, and output endpoint binding...", "Reconstruction du décodeur, du DSP et de la liaison de sortie...", "Пересоздание декодера, тракта DSP и привязки устройства вывода...", "Reconstruyendo decodificador, cadena DSP y enlace de salida...", "デコーダー・DSP パイプライン・出力エンドポイント紐付けを再構築中...", "디코더, DSP 파이프라인 및 출력 엔드포인트 연결을 재구성하는 중...");
		Add("正在重新扫描 Windows 活跃音频终端...", "正在重新掃描 Windows 活躍音訊終端...", "Rescanning active Windows audio endpoints...", "Nouvelle analyse des points de sortie audio Windows actifs...", "Повторное сканирование активных аудиоустройств Windows...", "Volviendo a escanear puntos de audio activos de Windows...", "Windows のアクティブなオーディオエンドポイントを再スキャン中...", "Windows 활성 오디오 엔드포인트를 다시 스캔하는 중...");
		Add("正在重新绑定输出目标 -> {0}", "正在重新繫結輸出目標 -> {0}", "Rebinding output target -> {0}", "Réassociation de la cible de sortie -> {0}", "Перепривязка цели вывода -> {0}", "Reasignando destino de salida -> {0}", "出力先を再紐付け中 -> {0}", "출력 대상 다시 연결 중 -> {0}");
		Add("正在重配置输出后端与活跃端点...", "正在重設定輸出後端與活躍端點...", "Reconfiguring output backend and active endpoint...", "Reconfiguration du backend de sortie et du point actif...", "Перенастройка выходного бэкенда и активного устройства...", "Reconfigurando backend de salida y punto activo...", "出力バックエンドとアクティブエンドポイントを再設定中...", "출력 백엔드 및 활성 엔드포인트를 재구성하는 중...");
		Add("正常", "正常", "Normal", "Normal", "Норма", "Normal", "正常", "정상");
		Add("步骤 1：检查系统输出音量、静音与软件增益", "步驟 1：檢查系統輸出音量、靜音與軟體增益", "Step 1: Check System Volume, Mute & Software Gain", "Étape 1 : Vérifier volume système, sourdine et gain", "Шаг 1: Проверка системной громкости, тишины и усиления", "Paso 1: Comprobar volumen del sistema, silencio y ganancia", "ステップ 1：システム音量・ミュート・ソフトゲインを確認", "단계 1: 시스템 출력 음량, 음소거 및 소프트웨어 게인 확인");
		Add("步骤 2：核查音频输出模式是否与系统软件冲突", "步驟 2：核查音訊輸出模式是否與系統軟體衝突", "Step 2: Check Output Mode Conflicts with System Apps", "Étape 2 : Vérifier les conflits de mode de sortie", "Шаг 2: Проверка конфликтов режима вывода с программами", "Paso 2: Comprobar conflictos del modo de salida", "ステップ 2：オーディオ出力モードと他アプリの競合を確認", "단계 2: 오디오 출력 모드와 시스템 앱 충돌 확인");
		Add("步骤 3：校验输出设备热切换与 Windows 默认端点", "步驟 3：校驗輸出裝置熱切換與 Windows 預設端點", "Step 3: Verify Device Hot-Swap & Windows Default Endpoint", "Étape 3 : Vérifier le changement à chaud et le défaut Windows", "Шаг 3: Проверка горячего переключения и устройства Windows", "Paso 3: Verificar cambio de dispositivo y predeterminado Windows", "ステップ 3：出力デバイスのホットスワップと Windows 既定エンドポイントを確認", "단계 3: 출력 장치 핫스왑 및 Windows 기본 엔드포인트 확인");
		Add("步骤 4：验证升频 (FurinaSrc) 与缓冲兼容", "步驟 4：驗證升頻 (FurinaSrc) 與緩衝相容", "Step 4: Verify Upsampling (FurinaSrc) & Buffer Compatibility", "Étape 4 : Vérifier le suréchantillonnage (FurinaSrc) et le tampon", "Шаг 4: Проверка апсемплинга (FurinaSrc) и буфера", "Paso 4: Verificar sobremuestreo (FurinaSrc) y búfer", "ステップ 4：アップサンプリング (FurinaSrc) とバッファ互換性を確認", "단계 4: 업샘플링(FurinaSrc) 및 버퍼 호환성 확인");
		Add("步骤 5：检查 EQ / Headroom 与第三方 VST3 插件链路", "步驟 5：檢查 EQ / Headroom 與第三方 VST3 外掛鏈路", "Step 5: Check EQ / Headroom & Third-Party VST3 Chain", "Étape 5 : Vérifier EQ / Headroom et chaîne VST3 tierce", "Шаг 5: Проверка EQ / Headroom и сторонних плагинов VST3", "Paso 5: Comprobar EQ / Headroom y cadena VST3", "ステップ 5：EQ / Headroom とサードパーティ VST3 チェーンを確認", "단계 5: EQ / Headroom 및 서드파티 VST3 플러그인 체인 확인");
		Add("步骤 6：播放硬件测试提示音 & 重试当前曲目", "步驟 6：播放硬體測試提示音 & 重試目前曲目", "Step 6: Play Hardware Test Chime & Retry Current Track", "Étape 6 : Lire le son de test et réessayer la piste", "Шаг 6: Тестовый сигнал и повтор текущего трека", "Paso 6: Reproducir tono de prueba y reintentar pista", "ステップ 6：ハードウェアテスト音再生 ＆ 現在の曲を再試行", "단계 6: 하드웨어 테스트 신호음 재생 및 현재 곡 재시도");
		Add("步骤 {0} / 6", "步驟 {0} / 6", "Step {0} / 6", "Étape {0} / 6", "Шаг {0} / 6", "Paso {0} / 6", "ステップ {0} / 6", "단계 {0} / 6");
		Add("注意", "注意", "Warning", "Attention", "Внимание", "Atención", "注意", "주의");
		Add("测试音发声阶段抛出异常: {0}", "測試音發聲階段拋出異常: {0}", "Exception thrown while playing test chime: {0}", "Exception lors de la lecture du son de test : {0}", "Исключение при воспроизведении тестового сигнала: {0}", "Excepción al reproducir el tono de prueba: {0}", "テストトーン再生中に例外が発生しました: {0}", "테스트 신호음 재생 단계에서 예외 발생: {0}");
		Add("测试音播放失败：{0}", "測試音播放失敗：{0}", "Test chime failed: {0}", "Échec du son de test : {0}", "Ошибка тестового сигнала: {0}", "Error al reproducir tono de prueba: {0}", "テストトーンの再生に失敗しました：{0}", "테스트 신호음 재생 실패: {0}");
		Add(
			"深度扫描 WASAPI 独占握手、设备离线绑定、高倍频升频缓冲、DSP 负前级与本地解码器状态，并提供一键修复。",
			"深度掃描 WASAPI 獨佔交握、裝置離線繫結、高倍頻升頻緩衝、DSP 負前級與本地解碼器狀態，並提供一鍵修復。",
			"Deep-scan WASAPI exclusive handshake, offline device bindings, high-rate upsampling buffers, negative DSP preamp, and local decoder status with one-click fixes.",
			"Analyse approfondie du mode exclusif WASAPI, des liaisons hors ligne, du tampon de suréchantillonnage, du préampli DSP et des décodeurs avec correction en un clic.",
			"Глубокая проверка монопольного WASAPI, отключённых устройств, буфера апсемплинга, отрицательного предусиления DSP и декодеров с исправлением в один клик.",
			"Análisis profundo de WASAPI exclusivo, dispositivos desconectados, búfer de sobremuestreo, preamplificador DSP negativo y decodificadores con reparación rápida.",
			"WASAPI 排他ハンドシェイク・デバイスオフライン紐付け・高倍率アップサンプリングバッファ・DSP 負プリアンプ・ローカルデコーダーを詳細スキャンし、ワンクリック修復を提供します。",
			"WASAPI 단독 핸드셰이크, 오프라인 장치 연결, 고배율 업샘플링 버퍼, DSP 음수 프리앰프 및 로컬 디코더 상태를 정밀 검사하고 원클릭 복구를 제공합니다.");
		Add("热重启并清理音频引擎异常状态", "熱重啟並清理音訊引擎異常狀態", "Soft Restart & Clear Engine Errors", "Redémarrer à chaud et nettoyer le moteur", "Мягкий перезапуск и очистка сбоев движка", "Reinicio en caliente y limpieza del motor", "オーディオエンジンの異常状態をホットリスタートで解消", "오디오 엔진 핫 재시작 및 오류 상태 정리");
		Add("独占权限与采样率握手", "獨佔權限與取樣率交握", "Exclusive Access & Sample Rate Handshake", "Accès exclusif et négociation de fréquence", "Монопольный доступ и частота дискретизации", "Acceso exclusivo y negociación de frecuencia", "排他アクセスとサンプルレートハンドシェイク", "단독 권한 및 샘플레이트 핸드셰이크");
		Add("独占模式打开失败，已自动回退到共享输出", "獨佔模式開啟失敗，已自動回退到共用輸出", "Exclusive mode failed to open; fell back to Shared output", "Échec du mode exclusif, repli automatique en mode partagé", "Не удалось открыть монопольный режим, выполнен откат к общему выводу", "Falló el modo exclusivo; se volvió automáticamente a salida compartida", "排他モードの開始に失敗したため、共有出力へ自動フォールバックしました", "단독 모드 열기에 실패하여 공유 출력으로 자동 폴백되었습니다");
		Add(
			"硬件输出电平被压低或静音，点击播放后即便进度条走动也无法听见声音。",
			"硬體輸出電平被壓低或靜音，點擊播放後即便進度條走動也無法聽見聲音。",
			"Hardware output level is lowered or muted; no sound will be heard even if the progress bar moves.",
			"Le niveau de sortie matériel est abaissé ou muet ; aucun son ne sort même si la barre avance.",
			"Аппаратный уровень вывода снижен или отключён; звука не будет даже при движении полосы прогресса.",
			"El nivel de salida de hardware está bajo o silenciado; no se oirá nada aunque avance la barra.",
			"ハードウェア出力レベルが下げられているかミュートされているため、再生バーが進んでも音が出ません。",
			"하드웨어 출력 레벨이 낮아졌거나 음소거되어 재생 막대가 움직여도 소리가 들리지 않습니다.");
		Add("确认重置", "確認重設", "Confirm Reset", "Confirmer la réinitialisation", "Подтвердить сброс", "Confirmar restablecimiento", "リセットの確認", "초기화 확인");
		Add("系统 MixFormat: {0} Hz / {1}-bit · 升频模式: {2}", "系統 MixFormat: {0} Hz / {1}-bit · 升頻模式: {2}", "System MixFormat: {0} Hz / {1}-bit · Upsample Mode: {2}", "MixFormat système : {0} Hz / {1}-bit · Suréchant. : {2}", "Системный MixFormat: {0} Hz / {1}-bit · Апсемплинг: {2}", "MixFormat del sistema: {0} Hz / {1}-bit · Sobremuestreo: {2}", "システム MixFormat: {0} Hz / {1}-bit · アップサンプリング: {2}", "시스템 MixFormat: {0} Hz / {1}-bit · 업샘플링 모드: {2}");
		Add("系统主音量接近 0%", "系統主音量接近 0%", "System master volume is near 0%", "Le volume principal système est proche de 0 %", "Общая громкость системы близка к 0%", "El volumen maestro del sistema está cerca del 0 %", "システムマスター音量が 0% 付近です", "시스템 주 음량이 0%에 가깝습니다");
		Add("系统输出设备已静音", "系統輸出裝置已靜音", "System output device is muted", "Le périphérique de sortie système est muet", "Системное устройство вывода отключено", "El dispositivo de salida del sistema está silenciado", "システム出力デバイスがミュートされています", "시스템 출력 장치가 음소거되었습니다");
		Add("系统静音!", "系統靜音!", "System Muted!", "Système muet !", "Звук отключён!", "¡Sistema silenciado!", "システムミュート!", "시스템 음소거!");
		Add("系统音量 {0:0}% · 应用音量 {1}%", "系統音量 {0:0}% · 應用音量 {1}%", "System Volume {0:0}% · App Volume {1}%", "Volume système {0:0} % · App {1} %", "Система {0:0}% · Приложение {1}%", "Volumen sistema {0:0} % · App {1} %", "システム音量 {0:0}% · アプリ音量 {1}%", "시스템 음량 {0:0}% · 앱 음량 {1}%");
		Add("系统音量接口提示: {0}", "系統音量介面提示: {0}", "System volume API notice: {0}", "Info interface volume système : {0}", "Уведомление интерфейса громкости: {0}", "Aviso de interfaz de volumen: {0}", "システム音量 API 通知: {0}", "시스템 음량 인터페이스 알림: {0}");
		Add("系统音频枚举异常: {0}", "系統音訊列舉異常: {0}", "System audio enumeration error: {0}", "Erreur d'énumération audio système : {0}", "Ошибка перечисления аудиоустройств: {0}", "Error al enumerar audio del sistema: {0}", "システムオーディオ列挙エラー: {0}", "시스템 오디오 열거 오류: {0}");
		Add("系统默认设备", "系統預設裝置", "System Default Device", "Périphérique par défaut", "Устройство по умолчанию", "Dispositivo predeterminado", "システム既定デバイス", "시스템 기본 장치");
		Add("系统默认音频设备", "系統預設音訊裝置", "System Default Audio Device", "Périphérique audio par défaut", "Аудиоустройство по умолчанию", "Dispositivo de audio predeterminado", "システム既定オーディオデバイス", "시스템 기본 오디오 장치");
		Add("绑定至当前默认可用设备", "繫結至目前預設可用裝置", "Bind to Current Default Available Device", "Lier au périphérique par défaut disponible", "Привязать к доступному устройству по умолчанию", "Vincular al dispositivo predeterminado disponible", "現在の既定利用可能デバイスに紐付け", "현재 사용 가능한 기본 장치로 연결");
		Add("缓冲参数已优化为 200 ms。", "緩衝參數已最佳化為 200 ms。", "Buffer optimized to 200 ms.", "Tampon optimisé à 200 ms.", "Буфер оптимизирован до 200 ms.", "Búfer optimizado a 200 ms.", "バッファ設定を 200 ms に最適化しました。", "버퍼 매개변수가 200 ms로 최적화되었습니다.");
		Add("缓冲大小自动调优", "緩衝大小自動調優", "Auto-Tune Buffer Size", "Optimisation auto du tampon", "Автонастройка размера буфера", "Autoajuste del tamaño de búfer", "バッファサイズ自動最適化", "버퍼 크기 자동 최적화");
		Add("自动优化为 200ms 安全缓冲", "自動最佳化為 200ms 安全緩衝", "Auto-Optimize to 200ms Safe Buffer", "Optimiser automatiquement à 200 ms", "Автооптимизация буфера до 200 ms", "Autoajustar a búfer seguro de 200 ms", "200ms 安全バッファへ自動最適化", "200ms 안전 버퍼로 자동 최적화");
		Add(
			"若切换设备后出现延迟或无声，可尝试暂时旁路 VST3 与升频以验证纯直通。",
			"若切換裝置後出現延遲或無聲，可嘗試暫時旁路 VST3 與升頻以驗證純直通。",
			"If latency or silence occurs after switching devices, try temporarily bypassing VST3 and upsampling to verify pure pass-through.",
			"En cas de latence ou de silence après changement de périphérique, contournez temporairement VST3 et le suréchantillonnage.",
			"Если после смены устройства появилась задержка или тишина, временно отключите VST3 и апсемплинг для проверки.",
			"Si hay latencia o silencio tras cambiar de dispositivo, pruebe a omitir VST3 y el sobremuestreo temporalmente.",
			"デバイス切替後に遅延や無音が発生する場合は、VST3 とアップサンプリングを一時バイパスして直通を確認できます。",
			"장치 전환 후 지연이나 무음이 발생하면 VST3 및 업샘플링을 임시 우회하여 순수 패스스루를 확인해 보세요.");
		Add("解码与 DSP 插件链路", "解碼與 DSP 外掛鏈路", "Decoder & DSP Plugin Chain", "Décodeur et chaîne de plugins DSP", "Декодер и цепочка плагинов DSP", "Decodificador y cadena de plugins DSP", "デコーダーと DSP プラグインチェーン", "디코더 및 DSP 플러그인 체인");
		Add("解除静音并恢复 80% 安全音量", "解除靜音並恢復 80% 安全音量", "Unmute & Restore 80% Safe Volume", "Rétablir le son à un volume sûr de 80 %", "Включить звук и установить громкость 80%", "Quitar silencio y restaurar volumen al 80 %", "ミュート解除して 80% 安全音量に戻す", "음소거 해제 및 80% 안전 음량 복구");
		Add("触发热恢复 {0} 次", "觸發熱恢復 {0} 次", "Triggered hot recovery {0} time(s)", "{0} reprise(s) à chaud déclenchée(s)", "Горячее восстановление сработало {0} раз(а)", "Recuperación en caliente activada {0} vez/veces", "ホットリカバリ {0} 回発生", "핫 복구 {0}회 발생");
		Add("设备绑定有效 ({0})", "裝置繫結有效 ({0})", "Device binding valid ({0})", "Liaison de périphérique valide ({0})", "Привязка устройства действительна ({0})", "Vinculación de dispositivo válida ({0})", "デバイス紐付け有効 ({0})", "장치 연결 유효 ({0})");
		Add(
			"设备采样率、声道数与当前缓冲配置匹配良好。",
			"裝置取樣率、聲道數與目前緩衝設定匹配良好。",
			"Device sample rate, channel count, and current buffer settings match well.",
			"La fréquence, les canaux et le tampon du périphérique sont bien adaptés.",
			"Частота дискретизации, каналы и настройки буфера отлично согласованы.",
			"La frecuencia, los canales y el búfer del dispositivo coinciden bien.",
			"デバイスのサンプルレート・チャンネル数・現在のバッファ設定は良好に一致しています。",
			"장치 샘플레이트, 채널 수 및 현재 버퍼 설정이 잘 일치합니다.");
		Add("设备重新绑定完成。", "裝置重新繫結完成。", "Device rebinding complete.", "Réassociation du périphérique terminée.", "Перепривязка устройства завершена.", "Reasignación de dispositivo completada.", "デバイスの再紐付けが完了しました。", "장치 재연결이 완료되었습니다.");
		Add("设置服务尚未就绪。", "設定服務尚未就緒。", "Settings service is not ready yet.", "Le service de paramètres n'est pas encore prêt.", "Служба настроек ещё не готова.", "El servicio de ajustes aún no está listo.", "設定サービスの準備がまだ整っていません。", "설정 서비스가 아직 준비되지 않았습니다.");
		Add("调优缓冲为 200 ms", "調優緩衝為 200 ms", "Tune Buffer to 200 ms", "Régler le tampon sur 200 ms", "Установить буфер 200 ms", "Ajustar búfer a 200 ms", "バッファを 200 ms に調整", "버퍼를 200 ms로 조정");
		Add("输出初始化失败", "輸出初始化失敗", "Output Initialization Failed", "Échec d'initialisation de sortie", "Сбой инициализации вывода", "Error al inicializar la salida", "出力の初期化に失敗しました", "출력 초기화 실패");
		Add("输出方式与后端", "輸出方式與後端", "Output Mode & Backend", "Mode de sortie et backend", "Режим вывода и бэкенд", "Modo de salida y backend", "出力方式とバックエンド", "출력 방식 및 백엔드");
		Add("输出缓冲已调整为 200 ms。", "輸出緩衝已調整為 200 ms。", "Output buffer adjusted to 200 ms.", "Tampon de sortie réglé sur 200 ms.", "Буфер вывода установлен на 200 ms.", "Búfer de salida ajustado a 200 ms.", "出力バッファを 200 ms に調整しました。", "출력 버퍼가 200 ms로 조정되었습니다.");
		Add("输出设备与硬件", "輸出裝置與硬體", "Output Device & Hardware", "Périphérique de sortie et matériel", "Устройство вывода и оборудование", "Dispositivo de salida y hardware", "出力デバイスとハードウェア", "출력 장치 및 하드웨어");
		Add("输出设备绑定检查", "輸出裝置繫結檢查", "Output Device Binding Check", "Vérification du périphérique de sortie", "Проверка привязки устройства вывода", "Comprobación del dispositivo de salida", "出力デバイス紐付けチェック", "출력 장치 연결 검사");
		Add("输出链路未被静音或过度衰减。", "輸出鏈路未被靜音或過度衰減。", "Output pipeline is neither muted nor over-attenuated.", "La chaîne de sortie n'est ni muette ni trop atténuée.", "Выходной тракт не заглушен и не ослаблен чрезмерно.", "La cadena de salida no está silenciada ni excesivamente atenuada.", "出力パイプラインはミュートされておらず、過度な減衰もありません。", "출력 파이프라인이 음소거되거나 과도하게 감쇄되지 않았습니다.");
		Add("运行平稳无异常恢复", "運行平穩無異常恢復", "Running smoothly with no recovery events", "Fonctionnement fluide sans incident", "Работает стабильно без сбоев", "Funciona con fluidez sin recuperaciones", "異常復旧なく安定稼働中", "오류 복구 없이 안정적으로 작동 중");
		Add("运行时异常追踪", "執行階段異常追蹤", "Runtime Exception Tracking", "Suivi des anomalies d'exécution", "Отслеживание сбоев выполнения", "Seguimiento de anomalías de ejecución", "ランタイム異常追跡", "런타임 예외 추적");
		Add(
			"还原为 WASAPI 共享、系统默认设备、200 ms 缓冲、80% 音量并清除 EQ/升频/VST3（保留音乐库与界面配置）。",
			"還原為 WASAPI 共用、系統預設裝置、200 ms 緩衝、80% 音量並清除 EQ/升頻/VST3（保留音樂庫與介面設定）。",
			"Restore WASAPI Shared, system default device, 200 ms buffer, 80% volume, and clear EQ/Upsampling/VST3 (keeps library & UI settings).",
			"Rétablit WASAPI partagé, périphérique par défaut, tampon 200 ms, volume 80 % et efface EQ/suréchantillonnage/VST3 (bibliothèque et UI conservées).",
			"Восстанавливает WASAPI Shared, устройство по умолчанию, буфер 200 ms, громкость 80% и сбрасывает EQ/апсемплинг/VST3 (медиатека и интерфейс сохраняются).",
			"Restaura WASAPI compartido, dispositivo predeterminado, búfer 200 ms, volumen 80 % y limpia EQ/sobremuestreo/VST3 (conserva biblioteca e interfaz).",
			"WASAPI 共有・システム既定デバイス・200 ms バッファ・音量 80% に戻し、EQ/アップサンプリング/VST3 をクリアします（音楽ライブラリと UI 設定は保持）。",
			"WASAPI 공유, 시스템 기본 장치, 200 ms 버퍼, 80% 음량으로 복원하고 EQ/업샘플링/VST3를 초기화합니다(라이브러리 및 UI 설정 유지).");
		Add("通过", "通過", "Pass", "Réussi", "Пройдено", "Correcto", "合格", "통과");
		Add(
			"通过当前配置的音频后端直接向声卡发送一段清脆的 523Hz/784Hz 双音提示音，以验证物理链路是否通畅，随后重新触发播放。",
			"透過目前設定的音訊後端直接向音效卡發送一段清脆的 523Hz/784Hz 雙音提示音，以驗證實體鏈路是否通暢，隨後重新觸發播放。",
			"Send a crisp 523Hz/784Hz dual-tone chime directly through the current audio backend to verify the physical path, then re-trigger playback.",
			"Envoie un carillon net 523 Hz/784 Hz directement via le backend audio actuel pour vérifier la sortie physique, puis relance la lecture.",
			"Отправляет чёткий двухтоновый сигнал 523Hz/784Hz через текущий аудиобэкенд для проверки физического тракта, затем перезапускает воспроизведение.",
			"Envía un tono dual nítido de 523Hz/784Hz a través del backend actual para verificar la ruta física y luego reanuda la reproducción.",
			"現在のオーディオバックエンド経由でサウンドカードへ 523Hz/784Hz のデュアルトーンテスト音を直接送信し、物理経路の導通を確認してから再生を再開します。",
			"현재 구성된 오디오 백엔드를 통해 사운드 카드로 선명한 523Hz/784Hz 이중 테스트 신호음을 직접 전송하여 물리 경로를 확인한 뒤 재생을 다시 시작합니다.");
		Add("采样率 · 缓冲 · 电平", "取樣率 · 緩衝 · 電平", "Sample Rate · Buffer · Level", "Fréquence · Tampon · Niveau", "Частота · Буфер · Уровень", "Frecuencia · Búfer · Nivel", "サンプルレート · バッファ · レベル", "샘플레이트 · 버퍼 · 레벨");
		Add("采样率与模式兼容", "取樣率與模式相容", "Sample Rate & Mode Compatibility", "Compatibilité fréquence et mode", "Совместимость частоты и режима", "Compatibilidad de frecuencia y modo", "サンプルレートとモード互換性", "샘플레이트 및 모드 호환성");
		Add(
			"重新枚举 USB DAC、蓝牙耳机与声卡端点，并将输出绑定切换为当前 Windows 默认设备。",
			"重新列舉 USB DAC、藍牙耳機與音效卡端點，並將輸出繫結切換為目前 Windows 預設裝置。",
			"Re-enumerate USB DACs, Bluetooth headsets, and sound card endpoints, and switch output binding to the current Windows default device.",
			"Réénumère les DAC USB, casques Bluetooth et cartes son, et bascule la sortie sur le périphérique Windows par défaut.",
			"Повторно опрашивает USB-ЦАП, Bluetooth-гарнитуры и звуковые карты, переключая вывод на текущее устройство Windows по умолчанию.",
			"Vuelve a enumerar DAC USB, auriculares Bluetooth y tarjetas de sonido, y vincula la salida al dispositivo predeterminado de Windows.",
			"USB DAC・Bluetooth ヘッドホン・サウンドカードを再列挙し、出力を現在の Windows 既定デバイスへ切り替えます。",
			"USB DAC, 블루투스 이어폰 및 사운드 카드 엔드포인트를 다시 나열하고 출력 연결을 현재 Windows 기본 장치로 전환합니다.");
		Add("重新绑定可用设备", "重新繫結可用裝置", "Rebind Available Device", "Réassocier un périphérique disponible", "Перепривязать доступное устройство", "Reasignar dispositivo disponible", "利用可能なデバイスへ再紐付け", "사용 가능한 장치로 다시 연결");
		Add("重试播放当前曲目", "重試播放目前曲目", "Retry Current Track", "Réessayer la piste actuelle", "Повторить текущий трек", "Reintentar pista actual", "現在の曲を再試行", "현재 곡 재생 재시도");
		Add("静音与电平修复", "靜音與電平修復", "Mute & Level Repair", "Réparation sourdine et niveau", "Исправление тишины и уровня", "Reparación de silencio y nivel", "ミュートと音量レベルの修復", "음소거 및 레벨 복구");
		Add("静音与电平检查", "靜音與電平檢查", "Mute & Level Check", "Vérification sourdine et niveau", "Проверка тишины и уровня", "Comprobación de silencio y nivel", "ミュートと音量レベル検査", "음소거 및 레벨 검사");
		Add("音频引擎尚未初始化。", "音訊引擎尚未初始化。", "Audio engine is not initialized yet.", "Le moteur audio n'est pas encore initialisé.", "Аудиодвижок ещё не инициализирован.", "El motor de audio aún no se ha inicializado.", "オーディオエンジンがまだ初期化されていません。", "오디오 엔진이 아직 초기화되지 않았습니다.");
		Add("音频引擎已热重置就绪。", "音訊引擎已熱重設就緒。", "Audio engine soft-reset and ready.", "Moteur audio réinitialisé à chaud et prêt.", "Аудиодвижок перезапущен и готов к работе.", "Motor de audio reiniciado en caliente y listo.", "オーディオエンジンをホットリセットし準備完了しました。", "오디오 엔진이 소프트 재설정되어 준비되었습니다.");
		Add(
			"高倍频升频在低缓冲下易在 USB DAC / 蓝牙设备上造成欠载断音。推荐提升缓冲至 200 ms。",
			"高倍頻升頻在低緩衝下易在 USB DAC / 藍牙裝置上造成欠載斷音。建議提升緩衝至 200 ms。",
			"High-rate upsampling with a small buffer often causes underruns on USB DACs / Bluetooth devices. Increasing the buffer to 200 ms is recommended.",
			"Un fort suréchantillonnage avec un petit tampon cause souvent des coupures sur DAC USB / Bluetooth. Passez le tampon à 200 ms.",
			"Высокий апсемплинг при малом буфере часто вызывает прерывания на USB-ЦАП и Bluetooth. Рекомендуется увеличить буфер до 200 ms.",
			"El sobremuestreo alto con búfer pequeño suele causar cortes en DAC USB o Bluetooth. Se recomienda subir el búfer a 200 ms.",
			"高倍率アップサンプリングと低バッファの組み合わせは USB DAC／Bluetooth デバイスで音切れを起こしやすいため、バッファを 200 ms に増やすことを推奨します。",
			"고배율 업샘플링과 낮은 버퍼 조합은 USB DAC/블루투스 장치에서 언더런 끊김을 유발하기 쉽습니다. 버퍼를 200 ms로 높이는 것을 권장합니다.");
		Add("默认设备", "預設裝置", "Default Device", "Périphérique par défaut", "Устройство по умолчанию", "Dispositivo predeterminado", "既定デバイス", "기본 장치");
		Add("（已离线）", "（已離線）", " (Offline)", " (Hors ligne)", " (Не в сети)", " (Desconectado)", "（オフライン）", " (오프라인)");
	}
}
