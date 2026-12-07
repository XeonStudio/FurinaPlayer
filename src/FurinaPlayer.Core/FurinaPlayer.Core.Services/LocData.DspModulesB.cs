namespace FurinaPlayer.Core.Services;

public static partial class Loc
{
	static partial void RegisterDspModulesB()
	{
		// Desktop Pet Bubble Styles
		Add("歌词气泡样式", "歌詞氣泡樣式", "Lyric Bubble Style", "Style des bulles de paroles", "Стиль пузырей текста", "Estilo de burbujas", "歌詞バブルスタイル", "가사 말풍선 스타일");
		Add("切换气泡样式", "切換氣泡樣式", "Switch Bubble Style", "Changer le style de bulle", "Сменить стиль пузыря", "Cambiar estilo de burbuja", "バブルスタイル切替", "말풍선 스타일 전환");
		Add("经典芙宁娜（深蓝细框）", "經典芙寧娜（深藍細框）", "Classic Furina (Navy Frame)", "Furina Classique (Cadre bleu)", "Классическая Фурина", "Furina Clásica", "クラシック・フリーナ", "클래식 푸리나");
		Add("皇冠小鱼寝（柔蓝圆框）", "皇冠小魚寢（柔藍圓框）", "Crown & Sleeping Kitty (Soft Blue)", "Couronne & Chaton (Bleu doux)", "Корона и спящий котёнок", "Corona y Gatito Durmiente", "王冠とおやすみ子猫", "왕관과 잠자는 아기고양이");
		Add("冰雪晶语（漫威晶冰）", "冰雪晶語（漫威晶冰）", "Frost Crystal Comic (Ice Dialogue)", "Cristal de Givre (BD)", "Ледяной кристалл", "Cristal de Hielo", "氷雪クリスタル", "얼음 결정 대화풍선");
		Add("阳伞水母礼帽（圆润蓝边）", "陽傘水母禮帽（圓潤藍邊）", "Parasol & Jellyfish Hat", "Ombrelle & Méduse", "Зонтик и медуза", "Parasol y Medusa", "日傘とクラゲのシルクハット", "양산과 해파리 모자");
		Add("天使小猫互动（双层蓝框）", "天使小貓互動（雙層藍框）", "Angel Kitty & Social Icons", "Chaton Ange & Icônes", "Ангел-котёнок", "Gatito Ángel", "エンジェル子猫チャット", "천사 아기고양이 채팅");

		// Multiband Compressor
		Add("三频段压缩", "三頻段壓縮", "Multiband Compressor", "Compresseur multibande", "Многополосный компрессор", "Compresor multibanda", "マルチバンドコンプレッサー", "멀티밴드 컴프레서");
		Add("多段压缩旁路", "多段壓縮旁路", "Multiband Bypassed", "Multibande contourné", "Байпас многополосного", "Multibanda en bypass", "マルチバンドバイパス", "멀티밴드 바이패스");
		Add("多段压缩已启用", "多段壓縮已啟用", "Multiband Active", "Multibande actif", "Многополосный активен", "Multibanda activo", "マルチバンド有効", "멀티밴드 활성");
		Add("恢复默认", "恢復預設", "Reset Defaults", "Réinitialiser", "Сбросить", "Restablecer", "デフォルトに戻す", "기본값 복원");
		Add("低频", "低頻", "Low", "Basses", "Низкие", "Graves", "低域", "저음");
		Add("中频", "中頻", "Mid", "Médiums", "Средние", "Medios", "中域", "중음");
		Add("高频", "高頻", "High", "Aigus", "Высокие", "Agudos", "高域", "고음");
		Add("快捷试听", "快捷試聽", "Quick Audition", "Écoute rapide", "Быстрое прослушивание", "Audición rápida", "クイック試聴", "빠른 미리듣기");
		Add("轻柔均衡", "輕柔均衡", "Gentle Balance", "Équilibre doux", "Мягкий баланс", "Equilibrio suave", "ジェントルバランス", "부드러운 밸런스");
		Add("低频收紧", "低頻收緊", "Tight Bass", "Basses serrées", "Плотный бас", "Graves firmes", "タイトベース", "단단한 저음");
		Add("明显压缩", "明顯壓縮", "Punchy", "Compression marquée", "Выраженная компрессия", "Compresión marcada", "強めの圧縮", "강한 컴프레션");
		Add("听不出变化？试试“明显压缩”，再用上方开关对比原声。点击预设会开启压缩并替换本模块参数。",
			"聽不出變化？試試「明顯壓縮」，再用上方開關對比原聲。點擊預設會開啟壓縮並替換本模組參數。",
			"Can't hear a difference? Try \"Punchy\" and toggle the power button above to A/B. Clicking a preset enables compression and replaces module parameters.",
			"Vous n'entendez pas de différence ? Essayez « Compression marquée » puis utilisez l'interrupteur ci-dessus pour comparer. Cliquer sur un préréglage active la compression et remplace les paramètres.",
			"Не слышите разницы? Попробуйте «Выраженная компрессия» и сравните с оригиналом кнопкой сверху. Выбор пресета включает компрессор и заменяет текущие параметры.",
			"¿No notas la diferencia? Prueba «Compresión marcada» y usa el interruptor superior para comparar. Al pulsar un ajuste se activa la compresión y se reemplazan los parámetros.",
			"違いが分かりませんか？「強めの圧縮」を試し、上のスイッチで原音と比較してください。プリセットを選ぶと圧縮がオンになりパラメータが置き換わります。",
			"차이가 잘 안 들리나요? '강한 컴프레션'을 선택하고 위 스위치로 원음과 비교해 보세요. 프리셋을 누르면 컴프레서가 켜지고 현재 설정이 바뀝니다.");
		Add("最大增益衰减：当前没有压缩", "最大增益衰減：目前沒有壓縮", "Max Gain Reduction: No compression active", "Réduction max : aucune compression", "Макс. подавление: нет компрессии", "Reducción máx.: sin compresión", "最大ゲインリダクション：圧縮なし", "최대 게인 리덕션: 압축 없음");
		Add("已旁路", "已旁路", "Bypassed", "Contourné", "Байпас", "En bypass", "バイパス中", "바이패스됨");
		Add("已启用", "已啟用", "Enabled", "Activé", "Включено", "Activado", "有効", "활성화됨");
		Add("三段都直接通过。打开之后，只有超过各自阈值的频段会被压缩。",
			"三段都直接通過。開啟之後，只有超過各自閾值的頻段會被壓縮。",
			"All 3 bands pass through untouched. When enabled, only bands exceeding their threshold are compressed.",
			"Les 3 bandes passent directement. Une fois activé, seules les bandes dépassant leur seuil sont compressées.",
			"Все 3 полосы проходят напрямую. После включения сжимаются только полосы выше порога.",
			"Las 3 bandas pasan sin cambios. Al activarlo, solo se comprimen las bandas que superen su umbral.",
			"3バンドすべてスルーしています。オンにすると、しきい値を超えた帯域のみ圧縮されます。",
			"3개 대역 모두 그대로 통과합니다. 켜면 각 임계값을 넘는 대역만 압축됩니다.");
		Add("三段压缩正全速运作中。超过各自阈值的频段正被动态规整。",
			"三段壓縮正全速運作中。超過各自閾值的頻段正被動態規整。",
			"All 3 compressor bands are active. Bands exceeding their threshold are dynamically controlled.",
			"Les 3 bandes de compression sont actives. Les bandes dépassant leur seuil sont régulées dynamiquement.",
			"Все 3 полосы компрессии активны. Полосы выше порога динамически выравниваются.",
			"Las 3 bandas de compresión están activas. Las bandas que superan su umbral se controlan dinámicamente.",
			"3バンドコンプレッサーが稼働中です。しきい値を超えた帯域がダイナミックに制御されています。",
			"3밴드 컴프레서가 작동 중입니다. 임계값을 초과한 대역이 다이내믹하게 제어됩니다.");
		Add("拖动分频线改变分频点，点击频段编辑", "拖曳分頻線改變分頻點，點擊頻段編輯", "Drag crossover lines to adjust, click a band to edit", "Glissez les lignes de coupure pour ajuster, cliquez sur une bande pour éditer", "Перетащите линии кроссовера, нажмите на полосу для правки", "Arrastra las líneas de cruce para ajustar, pulsa una banda para editar", "クロスオーバー線をドラッグして調整、帯域をクリックして編集", "크로스오버 선을 드래그해 조정하고 대역을 클릭해 편집");
		Add("整机", "整機", "Master", "Global", "Общие", "General", "マスター", "마스터");
		Add("分频点把频谱切开", "分頻點把頻譜切開", "Crossovers split the spectrum", "Les fréquences de coupure divisent le spectre", "Кроссоверы делят спектр", "Los cruces dividen el espectro", "クロスオーバーで帯域を分割", "크로스오버로 스펙트럼 분할");
		Add("低频分频", "低頻分頻", "Low Crossover", "Coupure basse", "НЧ кроссовер", "Cruce grave", "低域クロスオーバー", "저음 크로스오버");
		Add("高频分频", "高頻分頻", "High Crossover", "Coupure haute", "ВЧ кроссовер", "Cruce agudo", "高域クロスオーバー", "고음 크로스오버");
		Add("湿声", "濕聲", "Wet Mix", "Mix humide", "Подмес (Wet)", "Mezcla Wet", "ウェット", "웻 믹스");
		Add("中频启用", "中頻啟用", "Mid Band Active", "Bande médium active", "Средняя полоса вкл.", "Banda media activa", "中域を有効", "중음 대역 활성");
		Add("开", "開", "On", "Activé", "Вкл", "Sí", "オン", "켜짐");
		Add("关", "關", "Off", "Désactivé", "Выкл", "No", "オフ", "꺼짐");
		Add("阈值", "閾值", "Threshold", "Seuil", "Порог", "Umbral", "スレッショルド", "스레시홀드");
		Add("比率", "比率", "Ratio", "Ratio", "Соотношение", "Relación", "レシオ", "비율");
		Add("快慢", "快慢", "Timing", "Vitesse", "Скорость", "Velocidad", "タイミング", "타이밍");
		Add("只作用于中频", "只作用於中頻", "Applies to Mid only", "S'applique aux médiums uniquement", "Только для средних", "Solo para medios", "中域のみに適用", "중음에만 적용");
		Add("只作用于{0}", "只作用於{0}", "Applies to {0} only", "S'applique à {0} uniquement", "Только для: {0}", "Solo para {0}", "{0}のみに適用", "{0}에만 적용");
		Add("启动", "啟動", "Attack", "Attaque", "Атака", "Ataque", "アタック", "어택");
		Add("释放", "釋放", "Release", "Relâchement", "Спад", "Liberación", "リリース", "릴리즈");

		// Room Correction
		Add("FIR / 房间校正", "FIR / 房間校正", "FIR / Room Correction", "FIR / Correction acoustique", "FIR / Коррекция комнаты", "FIR / Corrección de sala", "FIR / ルーム補正", "FIR / 룸 보정");
		Add("空间处理 / IR", "空間處理 / IR", "Spatial / IR", "Spatial / IR", "Пространство / IR", "Espacial / IR", "空間処理 / IR", "공간 처리 / IR");
		Add("房间与音箱校正", "房間與音箱校正", "Room & Speaker Correction", "Correction de pièce et d'enceintes", "Коррекция помещения и АС", "Corrección de sala y altavoces", "ルーム＆スピーカー補正", "룸 및 스피커 보정");
		Add("导入 REW 或其他测量软件生成的校正滤波器。",
			"匯入 REW 或其他測量軟體產生的校正濾波器。",
			"Import correction filters generated by REW or other measurement software.",
			"Importez les filtres de correction générés par REW ou un autre logiciel de mesure.",
			"Импортируйте корректирующие фильтры из REW или других программ измерения.",
			"Importa filtros de corrección generados con REW u otro software de medición.",
			"REWや他の測定ソフトで生成した補正フィルターを読み込みます。",
			"REW 또는 다른 측정 소프트웨어에서 생성한 보정 필터를 가져옵니다.");
		Add("准备音频校正", "準備音訊校正", "Ready for Correction", "Prêt pour la correction", "Готово к коррекции", "Listo para corrección", "補正の準備完了", "보정 준비 완료");
		Add("校正正在应用", "校正正在套用", "Correction Active", "Correction active", "Коррекция активна", "Corrección activa", "補正適用中", "보정 적용 중");
		Add("滤波器已准备", "濾波器已就緒", "Filter Loaded", "Filtre chargé", "Фильтр загружен", "Filtro cargado", "フィルター読込済み", "필터 로드됨");
		Add("WAV · FLAC · AIFF · ALAC(.m4a) · ZIP, ZIP 支持 Convolver .cfg 及其引用的 .pcm / .dbl, 按播放采样率与声道自动匹配。",
			"WAV · FLAC · AIFF · ALAC(.m4a) · ZIP，ZIP 支援 Convolver .cfg 及其引用的 .pcm / .dbl，依播放取樣率與聲道自動匹配。",
			"WAV · FLAC · AIFF · ALAC(.m4a) · ZIP (supports Convolver .cfg and referenced .pcm / .dbl), auto-matched by playback sample rate and channels.",
			"WAV · FLAC · AIFF · ALAC(.m4a) · ZIP (prend en charge Convolver .cfg et .pcm / .dbl référencés), adapté automatiquement à la fréquence et aux canaux.",
			"WAV · FLAC · AIFF · ALAC(.m4a) · ZIP (поддержка Convolver .cfg и .pcm / .dbl), автоподбор по частоте дискретизации и каналам.",
			"WAV · FLAC · AIFF · ALAC(.m4a) · ZIP (admite Convolver .cfg y .pcm / .dbl), ajustado automáticamente a la frecuencia y canales.",
			"WAV · FLAC · AIFF · ALAC(.m4a) · ZIP（Convolver .cfg および参照先 .pcm / .dbl 対応）、再生サンプルレート・チャンネルに自動一致。",
			"WAV · FLAC · AIFF · ALAC(.m4a) · ZIP(Convolver .cfg 및 참조 .pcm / .dbl 지원), 재생 샘플레이트와 채널에 자동 매칭됩니다.");
		Add("实际信号路径", "實際訊號路徑", "Actual Signal Path", "Chemin du signal réel", "Фактический путь сигнала", "Ruta real de señal", "実際の信号経路", "실제 신호 경로");
		Add("等待宿主确认", "等待宿主確認", "Awaiting Host", "En attente de l'hôte", "Ожидание хоста", "Esperando al host", "ホスト確認待ち", "호스트 확인 대기 중");
		Add("来自音频宿主", "來自音訊宿主", "From Audio Host", "Depuis l'hôte audio", "От аудиохоста", "Desde el host de audio", "オーディオホストから", "오디오 호스트에서");
		Add("音频输入", "音訊輸入", "Audio Input", "Entrée audio", "Аудиовход", "Entrada de audio", "オーディオ入力", "오디오 입력");
		Add("内置 DSP", "內建 DSP", "Built-in DSP", "DSP intégré", "Встроенный DSP", "DSP integrado", "内蔵 DSP", "내장 DSP");
		Add("卷积插槽", "卷積插槽", "Convolver Slot", "Slot de convolution", "Слот конвольвера", "Ranura de convolución", "コンボルバースロット", "컨볼버 슬롯");
		Add("设备输出", "裝置輸出", "Device Output", "Sortie périphérique", "Выход устройства", "Salida de dispositivo", "デバイス出力", "장치 출력");
		Add("已载入 IR 脉冲文件", "已載入 IR 脈衝檔案", "IR Impulse File Loaded", "Fichier IR chargé", "Файл IR загружен", "Archivo IR cargado", "IR インパルス読込済み", "IR 임펄스 파일 로드됨");
		Add("48 kHz · 立体声 · 65,536 Taps · 1,365 ms", "48 kHz · 立體聲 · 65,536 Taps · 1,365 ms", "48 kHz · Stereo · 65,536 Taps · 1,365 ms", "48 kHz · Stéréo · 65 536 Taps · 1 365 ms", "48 кГц · Стерео · 65 536 отсчётов · 1 365 мс", "48 kHz · Estéreo · 65,536 Taps · 1,365 ms", "48 kHz · ステレオ · 65,536 Taps · 1,365 ms", "48 kHz · 스테레오 · 65,536 Taps · 1,365 ms");
		Add("{0:F1} kHz · 立体声 · {1:N0} Taps · {2:F1} ms", "{0:F1} kHz · 立體聲 · {1:N0} Taps · {2:F1} ms", "{0:F1} kHz · Stereo · {1:N0} Taps · {2:F1} ms", "{0:F1} kHz · Stéréo · {1:N0} Taps · {2:F1} ms", "{0:F1} кГц · Стерео · {1:N0} отсч. · {2:F1} мс", "{0:F1} kHz · Estéreo · {1:N0} Taps · {2:F1} ms", "{0:F1} kHz · ステレオ · {1:N0} Taps · {2:F1} ms", "{0:F1} kHz · 스테레오 · {1:N0} Taps · {2:F1} ms");
		Add("重新导入", "重新匯入", "Re-import", "Réimporter", "Повторный импорт", "Reimportar", "再読み込み", "다시 가져오기");
		Add("清除", "清除", "Clear", "Effacer", "Очистить", "Limpiar", "クリア", "지우기");
		Add("校正增益 (Correction Trim)", "校正增益 (Correction Trim)", "Correction Trim", "Gain de correction (Trim)", "Усиление коррекции (Trim)", "Ajuste de corrección (Trim)", "補正トリム (Correction Trim)", "보정 트림 (Correction Trim)");
		Add("快捷增益:", "快捷增益:", "Quick Trim:", "Trim rapide :", "Быстрый Trim:", "Trim rápido:", "クイックトリム:", "빠른 트림:");
		Add("检测到卷积输出存在削波风险！建议将校正增益衰减至 -6 dB 以下，并在 Headroom 页面配置数字余量。",
			"偵測到卷積輸出存在削波風險！建議將校正增益衰減至 -6 dB 以下，並在 Headroom 頁面配置數位餘量。",
			"Clipping risk detected on convolver output! Consider attenuating trim below -6 dB and configuring digital headroom.",
			"Risque d'écrêtage détecté sur la sortie de convolution ! Atténuez le gain sous -6 dB et configurez la marge (Headroom).",
			"Обнаружен риск клиппинга на выходе конвольвера! Снизьте усиление ниже -6 дБ и настройте запас (Headroom).",
			"¡Riesgo de recorte en la salida del convolver! Atenúa la ganancia por debajo de -6 dB y configura el margen (Headroom).",
			"コンボルバー出力にクリッピングの恐れがあります。トリムを -6 dB 以下に下げ、Headroom ページでヘッドルームを設定してください。",
			"컨볼버 출력에 클리핑 위험이 감지되었습니다! 트림을 -6 dB 이하로 낮추고 Headroom 페이지에서 디지털 헤드룸을 설정하세요.");
		Add("扬声器补偿", "揚聲器補償", "Speaker Compensation", "Compensation d'enceintes", "Компенсация АС", "Compensación de altavoces", "スピーカー補正", "스피커 보상");
		Add("左右增益、延迟与反相", "左右增益、延遲與反相", "L/R gain, delay & polarity", "Gain G/D, délai et polarité", "Усиление Л/П, задержка и фаза", "Ganancia I/D, retardo y polaridad", "左右ゲイン・遅延・極性", "좌우 게인, 지연 및 위상 반전");
		Add("余量与削波", "餘量與削波", "Headroom & Clipping", "Marge et écrêtage", "Запас и клиппинг", "Margen y recorte", "ヘッドルーム＆クリッピング", "헤드룸 및 클리핑");
		Add("检查实际输出峰值", "檢查實際輸出峰值", "Check actual output peaks", "Vérifier les crêtes de sortie", "Проверка пиков выхода", "Comprobar picos de salida", "実際の出力ピークを確認", "실제 출력 피크 확인");
		Add("保存校正场景", "儲存校正場景", "Save Correction Scene", "Enregistrer la scène", "Сохранить сцену коррекции", "Guardar escena", "補正シーンを保存", "보정 장면 저장");
		Add("绑定输出设备与对比试听", "綁定輸出裝置與對比試聽", "Bind output device & A/B audition", "Lier le périphérique et comparer", "Привязка устройства и A/B тест", "Vincular dispositivo y prueba A/B", "出力デバイスの紐付けとA/B試聴", "출력 장치 연결 및 비교 청취");
		Add("用 REW 制作音箱校正", "用 REW 製作音箱校正", "Create Speaker Correction with REW", "Créer une correction avec REW", "Создание коррекции в REW", "Crear corrección con REW", "REW でスピーカー補正を作成する", "REW로 스피커 보정 만들기");
		Add("在 REW 中测量与生成滤波器，再由 FurinaPlayer 应用于播放。需要带校准文件的测量麦克风；本页不会录音或自动测量。",
			"在 REW 中測量與產生濾波器，再由 FurinaPlayer 套用於播放。需要帶校準檔的測量麥克風；本頁不會錄音或自動測量。",
			"Measure and generate filters in REW, then apply them in FurinaPlayer. Requires a calibrated measurement mic; this page does not record or auto-measure.",
			"Mesurez et générez les filtres dans REW, puis appliquez-les dans FurinaPlayer. Nécessite un micro calibré ; cette page n'enregistre pas.",
			"Измерьте и создайте фильтры в REW, затем примените их в FurinaPlayer. Требуется калиброванный микрофон; эта страница не ведёт запись.",
			"Mide y genera filtros en REW y aplícalos en FurinaPlayer. Requiere micrófono calibrado; esta página no graba ni mide automáticamente.",
			"REW で測定・フィルター生成を行い、FurinaPlayer で適用します。校正ファイル付き測定マイクが必要です。このページでは録音や自動測定は行いません。",
			"REW에서 측정 및 필터를 생성한 뒤 FurinaPlayer에서 재생에 적용합니다. 보정 파일이 있는 측정 마이크가 필요하며, 이 페이지에서는 녹음이나 자동 측정을 하지 않습니다.");
		Add("测量左右音箱", "測量左右音箱", "Measure Left & Right Speakers", "Mesurer les enceintes G et D", "Измерение левой и правой АС", "Medir altavoces I y D", "左右スピーカーを測定", "좌우 스피커 측정");
		Add("在 REW 中载入麦克风校准文件，将麦克风放在听音位置，与耳朵同高，检查输入和输出电平，从较低音量开始，分别测量左、右音箱并保存。",
			"在 REW 中載入麥克風校準檔，將麥克風放在聽音位置，與耳朵同高，檢查輸入和輸出電平，從較低音量開始，分別測量左、右音箱並儲存。",
			"Load the mic calibration file in REW, place the mic at ear height in the listening position, check I/O levels, start at low volume, and measure L/R speakers separately.",
			"Chargez la calibration du micro dans REW, placez-le à hauteur d'oreille, vérifiez les niveaux, commencez à faible volume et mesurez G et D séparément.",
			"Загрузите калибровку микрофона в REW, установите его на уровне ушей в точке прослушивания, проверьте уровни и измерьте Л/П каналы отдельно.",
			"Carga la calibración del micro en REW, colócalo a la altura del oído, revisa niveles, empieza a volumen bajo y mide I y D por separado.",
			"REW にマイク校正ファイルを読み込み、耳の高さの視聴位置に配置して入出力レベルを確認し、小音量から左右別々に測定して保存します。",
			"REW에 마이크 보정 파일을 불러오고 청취 위치의 귀 높이에 마이크를 둔 뒤 입출력 레벨을 확인하고 낮은 볼륨부터 좌/우 스피커를 각각 측정해 저장합니다.");
		Add("生成校正", "產生校正", "Generate Correction", "Générer la correction", "Генерация коррекции", "Generar corrección", "補正を生成", "보정 필터 생성");
		Add("在 REW 的 EQ 窗口设置目标曲线和校正频段，优先处理低频峰值，限制提升量，保留音箱自然低频衰减，不强行填平深谷。左右声道分别生成滤波器。",
			"在 REW 的 EQ 視窗設定目標曲線與校正頻段，優先處理低頻峰值，限制提升量，保留音箱自然低頻衰減，不強行填平深谷。左右聲道分別產生濾波器。",
			"Set target curve and EQ range in REW's EQ window. Prioritize bass peaks, limit boost, preserve natural roll-off, and avoid filling deep nulls. Generate L/R filters separately.",
			"Définissez la courbe cible dans la fenêtre EQ de REW. Traitez d'abord les pics graves, limitez le boost et ne comblez pas les creux profonds. Générez G et D séparément.",
			"Настройте целевую кривую в окне EQ в REW. Уберите пики НЧ, ограничьте подъём, сохраните естественный спад и не заполняйте глубокие провалы. Создайте фильтры для Л и П.",
			"Configura la curva objetivo en la ventana EQ de REW. Prioriza picos graves, limita el realce, respeta la caída natural y no rellenes valles profundos. Genera I y D por separado.",
			"REW の EQ ウィンドウでターゲットカーブと補正帯域を設定し、低域ピークの抑制を優先、ブースト量を制限して自然なロールオフを残します。左右別々に生成してください。",
			"REW의 EQ 창에서 목표 곡선과 보정 대역을 설정하고 저역 피크 억제를 우선하며 부스트량을 제한해 자연스러운 롤오프를 유지하세요. 좌우 채널 각각 필터를 생성합니다.");
		Add("导出立体声滤波器", "匯出立體聲濾波器", "Export Stereo Filter", "Exporter le filtre stéréo", "Экспорт стереофильтра", "Exportar filtro estéreo", "ステレオフィルターをエクスポート", "스테레오 필터 내보내기");
		Add("选择下方导出菜单，使用 Stereo, 32-bit Float，左、右分别对应刚才的测量，关闭峰值归一化以保留校正增益关系。导出校正滤波器，不要导出原始房间响应。",
			"選擇下方匯出選單，使用 Stereo, 32-bit Float，左、右分別對應剛才的測量，關閉峰值歸一化以保留校正增益關係。匯出校正濾波器，不要匯出原始房間響應。",
			"Use the export menu below with Stereo, 32-bit Float matching your L/R measurements. Disable peak normalization to preserve gain alignment. Export the correction filter, not raw room response.",
			"Utilisez le menu d'export ci-dessous en Stereo, 32-bit Float pour G/D. Désactivez la normalisation de crête. Exportez le filtre de correction, pas la réponse brute.",
			"Выберите экспорт ниже: Stereo, 32-bit Float для Л/П измерений. Отключите нормализацию пиков. Экспортируйте именно фильтр коррекции, а не сырой отклик.",
			"Usa el menú inferior en Stereo, 32-bit Float para I/D. Desactiva la normalización de pico. Exporta el filtro de corrección, no la respuesta bruta.",
			"下のエクスポートメニューから Stereo, 32-bit Float を選び、左右の測定に対応させてピーク正規化をオフにして出力してください（生の室内応答ではなく補正フィルターを出力）。",
			"아래 내보내기 메뉴에서 Stereo, 32-bit Float를 선택해 좌우 측정을 매핑하고 피크 정규화를 꺼서 보정 게인 관계를 유지한 채 보정 필터를 내보내세요.");
		Add("每声道最多 131,072 个采样点，总计不超过 262,144。为实际使用的采样率分别导出（如 44.1 / 48 / 96 kHz），可将 WAV 打成 ZIP，每种采样率只放一份立体声滤波器；分开的左右 IR 可用 Convolver .cfg 明确对应，并连同 IR 一起打包。",
			"每聲道最多 131,072 個取樣點，總計不超過 262,144。為實際使用的取樣率分別匯出（如 44.1 / 48 / 96 kHz），可將 WAV 打成 ZIP，每種取樣率只放一份立體聲濾波器；分開的左右 IR 可用 Convolver .cfg 明確對應，並連同 IR 一起打包。",
			"Up to 131,072 samples/channel (262,144 total). Export per target rate (e.g. 44.1 / 48 / 96 kHz) and optionally zip them (one stereo filter per rate); separate L/R IRs can be mapped via Convolver .cfg inside the ZIP.",
			"Jusqu'à 131 072 échantillons/canal (262 144 au total). Exportez par fréquence (44,1 / 48 / 96 kHz) dans un ZIP (un filtre stéréo par fréquence) ou mappez G/D via Convolver .cfg.",
			"До 131 072 отсчётов на канал (262 144 всего). Экспортируйте для нужных частот (44.1 / 48 / 96 кГц) в ZIP (один стереофильтр на частоту) или укажите раздельные Л/П через Convolver .cfg.",
			"Hasta 131 072 muestras/canal (262 144 en total). Exporta por frecuencia (44.1 / 48 / 96 kHz) en un ZIP (un filtro estéreo por frecuencia) o mapea I/D con Convolver .cfg.",
			"1チャンネル最大 131,072 サンプル（合計 262,144 まで）。使用するサンプルレート別（44.1 / 48 / 96 kHz 等）に出力し ZIP にまとめられます。左右別 IR は Convolver .cfg で対応付けて同梱可能です。",
			"채널당 최대 131,072샘플(총 262,144개 이하). 사용하는 샘플레이트별(44.1 / 48 / 96 kHz 등)로 내보내 ZIP으로 묶을 수 있으며, 분리된 좌/우 IR은 Convolver .cfg로 매핑해 함께 압축할 수 있습니다.");
		Add("启用、试听与复测", "啟用、試聽與複測", "Enable, Audition & Re-measure", "Activer, écouter et remesurer", "Включение, прослушивание и проверка", "Activar, probar y remedir", "有効化・試聴・再測定", "활성화, 청취 및 재측정");
		Add("导入后使用“安全启用 FIR”，低音量试听并观察削波；预留 6 dB 只是起点，比较前后时匹配听感音量。复测信号须经过 FurinaPlayer：可用 REW 导出的测量扫频文件在 FurinaPlayer 播放，再按 REW 离线测量流程录制、分析；直接由 REW 输出的扫频不会经过这里的校正。",
			"匯入後使用「安全啟用 FIR」，低音量試聽並觀察削波；預留 6 dB 只是起點，比較前後時匹配聽感音量。複測訊號須經過 FurinaPlayer：可用 REW 匯出的測量掃頻檔在 FurinaPlayer 播放，再按 REW 離線測量流程錄製、分析；直接由 REW 輸出的掃頻不會經過這裡的校正。",
			"After import, use \"Safe Enable FIR\", audition at low volume, and watch for clipping; 6 dB headroom is a starting point—level-match when A/B comparing. Re-measurement sweeps must play through FurinaPlayer (export sweep from REW) so the correction is active.",
			"Après l'import, utilisez « Activer FIR (Sûr) », écoutez à faible volume et surveillez l'écrêtage ; égalisez le volume pour comparer. Les balayages de contrôle doivent passer par FurinaPlayer.",
			"После импорта нажмите «Безопасное вкл. FIR», слушайте на малой громкости, следите за клиппингом и выравнивайте громкость при сравнении. Контрольный свип нужно воспроизводить через FurinaPlayer.",
			"Tras importar, usa «Activar FIR seguro», prueba a volumen bajo y vigila el recorte; iguala el volumen al comparar. El barrido de verificación debe reproducirse a través de FurinaPlayer.",
			"読込後は「安全に FIR を有効化」を使い、小音量で試聴してクリッピングを確認してください。再測定のスイープ信号は FurinaPlayer 経由で再生する必要があります。",
			"가져온 뒤 'FIR 안전 활성화'를 사용해 낮은 볼륨으로 청취하며 클리핑을 확인하세요. 재측정 스윕 신호는 반드시 FurinaPlayer를 통해 재생해야 보정이 적용됩니다.");
		Add("已有校正滤波器？使用上方“导入 IR”。", "已有校正濾波器？使用上方「匯入 IR」。", "Already have a correction filter? Use \"Import IR\" above.", "Vous avez déjà un filtre ? Utilisez « Importer IR » ci-dessus.", "Уже есть фильтр коррекции? Нажмите «Импорт IR» выше.", "¿Ya tienes un filtro? Usa «Importar IR» arriba.", "すでに補正フィルターをお持ちですか？上の「IR をインポート」を使用してください。", "이미 보정 필터가 있나요? 위의 'IR 가져오기'를 사용하세요.");
		Add("已启用校正。实际改善需要试听与复测确认；更换音箱、摆位或听音位置后应重新测量。",
			"已啟用校正。實際改善需要試聽與複測確認；更換音箱、擺位或聽音位置後應重新測量。",
			"Correction enabled. Verify improvement by listening and re-measuring; re-measure if speakers, placement, or listening position change.",
			"Correction activée. Vérifiez l'amélioration à l'écoute et par mesure ; remesurez en cas de changement d'enceintes ou de placement.",
			"Коррекция включена. Оцените результат на слух и повторным замером; перемерьте при смене АС или их положения.",
			"Corrección activada. Verifica la mejora escuchando y remidiendo; vuelve a medir si cambias altavoces o posición.",
			"補正が有効です。試聴と再測定で効果を確認してください。スピーカーや配置、視聴位置を変えた場合は再測定が必要です。",
			"보정이 활성화되었습니다. 청취 및 재측정으로 개선 여부를 확인하세요. 스피커나 배치, 청취 위치가 바뀌면 다시 측정해야 합니다.");
		Add("滤波器已载入。确认输出仍是测量时的音箱与摆位，再启用。",
			"濾波器已載入。確認輸出仍是測量時的音箱與擺位，再啟用。",
			"Filter loaded. Confirm the output still matches the measured speakers and placement before enabling.",
			"Filtre chargé. Vérifiez que la sortie correspond aux enceintes et au placement mesurés avant d'activer.",
			"Фильтр загружен. Перед включением убедитесь, что используются те же АС и расстановка.",
			"Filtro cargado. Confirma que la salida coincide con los altavoces y ubicación medidos antes de activar.",
			"フィルターが読み込まれました。測定時と同じスピーカー・配置であることを確認してから有効にしてください。",
			"필터가 로드되었습니다. 출력이 측정 당시의 스피커 및 배치와 일치하는지 확인한 후 활성화하세요.");
		Add("导入 IR", "匯入 IR", "Import IR", "Importer IR", "Импорт IR", "Importar IR", "IR をインポート", "IR 가져오기");
		Add("停用 FIR", "停用 FIR", "Disable FIR", "Désactiver FIR", "Откл. FIR", "Desactivar FIR", "FIR を無効化", "FIR 비활성화");
		Add("安全启用 FIR", "安全啟用 FIR", "Safe Enable FIR", "Activer FIR (Sûr)", "Безоп. вкл. FIR", "Activar FIR seguro", "安全に FIR を有効化", "FIR 안전 활성화");
		Add("启用 FIR", "啟用 FIR", "Enable FIR", "Activer FIR", "Вкл. FIR", "Activar FIR", "FIR を有効化", "FIR 활성화");
		Add("无 IR", "無 IR", "No IR", "Aucun IR", "Нет IR", "Sin IR", "IR なし", "IR 없음");
		Add("已载入", "已載入", "Loaded", "Chargé", "Загружен", "Cargado", "読込済み", "로드됨");

		// SDM / DSD
		Add("DSP 模块", "DSP 模組", "DSP Module", "Module DSP", "Модуль DSP", "Módulo DSP", "DSP モジュール", "DSP 모듈");
		Add("FurinaPlayer SDM / DSD (测试版)", "FurinaPlayer SDM / DSD (測試版)", "FurinaPlayer SDM / DSD (Beta)", "FurinaPlayer SDM / DSD (Bêta)", "FurinaPlayer SDM / DSD (Бета)", "FurinaPlayer SDM / DSD (Beta)", "FurinaPlayer SDM / DSD (ベータ)", "FurinaPlayer SDM / DSD (베타)");
		Add("当前不是 DSD 源", "目前不是 DSD 訊源", "Not a DSD Source", "Source non DSD", "Не DSD источник", "No es fuente DSD", "DSD ソースではありません", "DSD 소스가 아님");
		Add("真实信号路径", "真實訊號路徑", "Actual Signal Path", "Chemin réel du signal", "Реальный путь сигнала", "Ruta real de señal", "実際の信号経路", "실제 신호 경로");
		Add("Requested: 关闭 SDM", "Requested: 關閉 SDM", "Requested: SDM Off", "Demandé : SDM désactivé", "Запрос: SDM выкл.", "Solicitado: SDM desactivado", "要求: SDM オフ", "요청됨: SDM 끔");
		Add("高级", "進階", "Advanced", "Avancé", "Дополнительно", "Avanzado", "詳細", "고급");
		Add("收起", "收合", "Collapse", "Réduire", "Свернуть", "Contraer", "折りたたむ", "접기");
		Add("SDM 模式", "SDM 模式", "SDM Mode", "Mode SDM", "Режим SDM", "Modo SDM", "SDM モード", "SDM 모드");
		Add("关闭 SDM", "關閉 SDM", "SDM Off", "SDM désactivé", "SDM выкл.", "SDM desactivado", "SDM オフ", "SDM 끔");
		Add("PCM 和 FurinaPlayer SRC 保持独立；不会启动 DSD/SDM 输出。",
			"PCM 與 FurinaPlayer SRC 保持獨立；不會啟動 DSD/SDM 輸出。",
			"PCM and FurinaPlayer SRC remain independent; DSD/SDM output is not started.",
			"PCM et FurinaPlayer SRC restent indépendants ; la sortie DSD/SDM n'est pas lancée.",
			"PCM и FurinaPlayer SRC работают независимо; вывод DSD/SDM не запускается.",
			"PCM y FurinaPlayer SRC permanecen independientes; no se inicia salida DSD/SDM.",
			"PCM と FurinaPlayer SRC は独立したまま、DSD/SDM 出力は開始されません。",
			"PCM과 FurinaPlayer SRC는 독립적으로 유지되며 DSD/SDM 출력을 시작하지 않습니다.");
		Add("常用实时目标；PCM -> SDM 由 FurinaPlayer SDM 独立编排实际超频。",
			"常用即時目標；PCM -> SDM 由 FurinaPlayer SDM 獨立編排實際超頻。",
			"Common real-time target; PCM -> SDM oversampling is orchestrated independently by FurinaPlayer SDM.",
			"Cible temps réel courante ; PCM -> SDM est orchestré indépendamment par FurinaPlayer SDM.",
			"Типовая цель реального времени; PCM -> SDM независимо обрабатывается модулем FurinaPlayer SDM.",
			"Objetivo habitual en tiempo real; PCM -> SDM es gestionado de forma independiente por FurinaPlayer SDM.",
			"標準のリアルタイムターゲット。PCM -> SDM は FurinaPlayer SDM が独立して制御します。",
			"표준 실시간 타깃입니다. PCM -> SDM은 FurinaPlayer SDM이 독립적으로 처리합니다.");
		Add("调制器 / 稳定性", "調變器 / 穩定性", "Modulator / Stability", "Modulateur / Stabilité", "Модулятор / Стабильность", "Modulador / Estabilidad", "モジュレーター / 安定性", "모듈레이터 / 안정성");
		Add("3 阶异常 NTF，固定 6 dB 调制安全余量；稳定性优先。",
			"3 階異常 NTF，固定 6 dB 調變安全餘量；穩定性優先。",
			"3rd-order NTF with fixed 6 dB modulation headroom; stability first.",
			"NTF d'ordre 3 avec marge de modulation fixe de 6 dB ; priorité à la stabilité.",
			"NTF 3-го порядка с запасом модуляции 6 дБ; приоритет стабильности.",
			"NTF de 3.er orden con margen de modulación fijo de 6 dB; prioridad estabilidad.",
			"3次 NTF、固定 6 dB 変調ヘッドルーム；安定性優先。",
			"3차 NTF, 고정 6 dB 변조 헤드룸; 안정성 우선.");
		Add("量化策略", "量化策略", "Quantizer Strategy", "Stratégie de quantification", "Стратегия квантования", "Estrategia de cuantización", "量子化ストラテジー", "양자화 전략");
		Add("未启用量化，负载与当前 Quality 相同。",
			"未啟用量化，負載與目前 Quality 相同。",
			"Quantization disabled; CPU load matches current Quality setting.",
			"Quantification désactivée ; la charge correspond à la qualité actuelle.",
			"Квантование отключено; нагрузка соответствует текущему качеству.",
			"Cuantización desactivada; la carga equivale a la calidad actual.",
			"量子化は無効です。負荷は現在の Quality 設定と同じです。",
			"양자화가 비활성화되어 부하가 현재 Quality 설정과 동일합니다.");
		Add("SDM 声音风格", "SDM 聲音風格", "SDM Sound Profile", "Profil sonore SDM", "Звуковой профиль SDM", "Perfil de sonido SDM", "SDM サウンドプロファイル", "SDM 사운드 프로필");
		Add("性能相位、频响完全收敛；保留平滑顺畅和甜蜜厚度，适合作为中性基准。",
			"效能相位、頻響完全收斂；保留平滑順暢與甜美厚度，適合作為中性基準。",
			"Phase and frequency response fully converged; smooth, warm, and suitable as a neutral reference.",
			"Phase et réponse en fréquence convergées ; fluide et chaleureux, idéal comme référence neutre.",
			"Фаза и АЧХ полностью сошлись; гладкое и тёплое звучание, подходит как нейтральный эталон.",
			"Fase y respuesta convergidas; suave y cálido, ideal como referencia neutra.",
			"位相と周波数特性が完全に収束。滑らかで温かみがあり、ニュートラルな基準に最適です。",
			"위상과 주파수 응답이 완전히 수렴되었으며 부드럽고 따뜻한 중립 레퍼런스로 적합합니다.");
		Add("FIR 升频档", "FIR 升頻檔", "FIR Oversampling Tier", "Palier de suréchantillonnage FIR", "Ступень передискретизации FIR", "Nivel de sobremuestreo FIR", "FIR オーバーサンプリング", "FIR 업샘플링 단계");
		Add("使用声学频域滤波插头；默认快。", "使用聲學頻域濾波外掛；預設快。", "Uses acoustic frequency-domain filtering; fast by default.", "Utilise le filtrage fréquentiel acoustique ; rapide par défaut.", "Использует частотную фильтрацию; быстрый режим по умолчанию.", "Usa filtrado acústico en frecuencia; rápido por defecto.", "音響周波数領域フィルタリングを使用；デフォルトで高速。", "음향 주파수 영역 필터링을 사용하며 기본값이 빠릅니다.");
		Add("GPU 加速 (若支持)", "GPU 加速 (若支援)", "GPU Acceleration (If Supported)", "Accélération GPU (si prise en charge)", "Ускорение GPU (если доступно)", "Aceleración GPU (si es compatible)", "GPU アクセラレーション (対応時)", "GPU 가속 (지원 시)");
		Add("CPU 实时编排已进入第一版 PCM -> SDM DoP。",
			"CPU 即時編排已進入第一版 PCM -> SDM DoP。",
			"Real-time CPU orchestration active for PCM -> SDM DoP.",
			"L'orchestration CPU temps réel est active pour PCM -> SDM DoP.",
			"Оркестрация CPU в реальном времени активна для PCM -> SDM DoP.",
			"Orquestación de CPU en tiempo real activa para PCM -> SDM DoP.",
			"PCM -> SDM DoP の CPU リアルタイム処理が有効です。",
			"PCM -> SDM DoP용 CPU 실시간 오케스트레이션이 활성화되었습니다.");
		Add("DoP passthrough / 预调制", "DoP passthrough / 預調變", "DoP Passthrough / Pre-modulation", "DoP passthrough / Pré-modulation", "DoP passthrough / Пре-модуляция", "DoP passthrough / Premodulación", "DoP パススルー / プリモジュレーション", "DoP 패스스루 / 프리 모듈레이션");
		Add("DSD512 预调制", "DSD512 預調變", "DSD512 Pre-modulation", "Pré-modulation DSD512", "Пре-модуляция DSD512", "Premodulación DSD512", "DSD512 プリモジュレーション", "DSD512 프리 모듈레이션");
		Add("实验：DSD512 预调制 opt-in！提升单端调制限制；默认关，开启后需按切动进入准入。",
			"實驗：DSD512 預調變 opt-in！提升單端調變限制；預設關，開啟後需按切換進入准入。",
			"Experimental: DSD512 pre-modulation opt-in! Raises modulation limit; off by default.",
			"Expérimental : pré-modulation DSD512 optionnelle ! Augmente la limite de modulation ; désactivée par défaut.",
			"Эксперимент: пре-модуляция DSD512 (opt-in)! Повышает предел модуляции; по умолчанию выкл.",
			"Experimental: ¡premodulación DSD512 opcional! Amplía el límite de modulación; desactivada por defecto.",
			"実験的：DSD512 プリモジュレーション（オプトイン）！変調上限を引き上げます（デフォルトオフ）。",
			"실험적: DSD512 프리 모듈레이션(opt-in)! 변조 한계를 높입니다. 기본값은 끔입니다.");
		Add("环路积分稳定性与防溢出保护 (Guard Active)",
			"環路積分穩定性與防溢位保護 (Guard Active)",
			"Loop Integrator Stability & Overflow Guard (Guard Active)",
			"Stabilité de l'intégrateur et protection anti-débordement (Guard Active)",
			"Стабильность интегратора и защита от переполнения (Guard Active)",
			"Estabilidad del integrador y protección contra desbordamiento (Guard Active)",
			"ループ積分器安定性＆オーバーフロー保護 (Guard Active)",
			"루프 적분기 안정성 및 오버플로 보호 (Guard Active)");
		Add("动态监测 5 阶环路积分器状态，当反馈超过 ±1.55 时瞬间触发硬件自恢复，消除直流漂移与高频爆音风险。",
			"動態監測 5 階環路積分器狀態，當回饋超過 ±1.55 時瞬間觸發硬體自恢復，消除直流漂移與高頻爆音風險。",
			"Dynamically monitors 5th-order loop integrator state and triggers instant recovery above ±1.55 feedback to prevent DC drift and HF pops.",
			"Surveille l'intégrateur d'ordre 5 et déclenche une récupération instantanée au-delà de ±1,55 pour éviter la dérive DC et les clics HF.",
			"Отслеживает интегратор 5-го порядка и мгновенно восстанавливает состояние при превышении ±1.55, устраняя дрейф DC и ВЧ-щелчки.",
			"Supervisa el integrador de 5.º orden y recupera al instante si la realimentación supera ±1.55, evitando deriva DC y chasquidos.",
			"5次ループ積分器を常時監視し、フィードバックが ±1.55 を超えると即座にリセットして DC ドリフトや高域ノイズを防止します。",
			"5차 루프 적분기 상태를 동적으로 감시해 피드백이 ±1.55를 초과하면 즉시 복구하여 DC 드리프트와 고주파 팝 노이즈를 방지합니다.");
		Add("3 阶异常 NTF，固定 6 dB 调制安全余量：稳定性优先。SDM 与 PCM/FurinaPlayer SRC 分开保存；只有当音频模块满足预定条件时才会实时接管 PCM。",
			"3 階異常 NTF，固定 6 dB 調變安全餘量：穩定性優先。SDM 與 PCM/FurinaPlayer SRC 分開儲存；只有當音訊模組滿足預定條件時才會即時接管 PCM。",
			"3rd-order NTF with fixed 6 dB headroom: stability first. SDM is stored separately from PCM/FurinaPlayer SRC and takes over PCM only when conditions are met.",
			"NTF d'ordre 3, marge fixe de 6 dB : stabilité prioritaire. SDM est distinct de PCM/FurinaPlayer SRC et ne prend le relais que si les conditions sont réunies.",
			"NTF 3-го порядка, запас 6 дБ: приоритет стабильности. SDM хранится отдельно от PCM/FurinaPlayer SRC и перехватывает поток только при соблюдении условий.",
			"NTF de 3.er orden, margen fijo de 6 dB: estabilidad primero. SDM se guarda aparte de PCM/FurinaPlayer SRC y solo asume el PCM si se cumplen las condiciones.",
			"3次 NTF・固定 6 dB ヘッドルーム：安定性優先。SDM は PCM/FurinaPlayer SRC とは別に保存され、条件を満たした場合のみリアルタイムで PCM を引き継ぎます。",
			"3차 NTF, 고정 6 dB 헤드룸: 안정성 우선. SDM은 PCM/FurinaPlayer SRC와 별도로 저장되며 조건이 충족될 때만 실시간으로 PCM을 인계받습니다.");
		Add("阶数", "階數", "Order", "Ordre", "Порядок", "Orden", "次数", "차수");
		Add("当前调校收敛到 5阶 SDM", "目前調校收斂到 5 階 SDM", "Tuned and converged to 5th-order SDM", "Convergé vers SDM d'ordre 5", "Настроено на SDM 5-го порядка", "Convergido a SDM de 5.º orden", "5次 SDM に収束", "5차 SDM으로 수렴됨");
		Add("衰减系数", "衰減係數", "Decay Factor", "Facteur d'atténuation", "Коэфф. затухания", "Factor de atenuación", "減衰係数", "감쇠 계수");
		Add("稳定性限幅 ±1.55", "穩定性限幅 ±1.55", "Stability clamp ±1.55", "Limitation de stabilité ±1,55", "Предел стабильности ±1.55", "Límite de estabilidad ±1.55", "安定性クランプ ±1.55", "안정성 클램프 ±1.55");
		Add("自由调制 --", "自由調變 --", "Free mod --", "Mod. libre --", "Своб. мод. --", "Mod. libre --", "自由変調 --", "자유 변조 --");
		Add("摆动余量", "擺動餘量", "Swing Headroom", "Marge d'excursion", "Запас размаха", "Margen de oscilación", "スイングヘッドルーム", "스윙 헤드룸");
		Add("PCM -> SDM 会自动预置调频余量 headroom，并对低频信号导进入 DSD idle 区压低噪声。",
			"PCM -> SDM 會自動預置調頻餘量 headroom，並對低頻訊號導入 DSD idle 區壓低噪訊。",
			"PCM -> SDM automatically reserves modulation headroom and guides low-level signals into the DSD idle zone to reduce noise.",
			"PCM -> SDM réserve automatiquement la marge de modulation et guide les signaux faibles vers la zone de repos DSD.",
			"PCM -> SDM автоматически резервирует запас модуляции и уводит слабые сигналы в тихую зону DSD.",
			"PCM -> SDM reserva margen de modulación automáticamente y dirige señales débiles a la zona inactiva DSD.",
			"PCM -> SDM は変調ヘッドルームを自動確保し、低レベル信号を DSD アイドル帯域へ逃がしてノイズを抑えます。",
			"PCM -> SDM은 변조 헤드룸을 자동 확보하고 저레벨 신호를 DSD 유휴 영역으로 유도해 노이즈를 낮춥니다.");
		Add("反馈环路系数 (FEEDBACK COEFFICIENTS)", "回饋環路係數 (FEEDBACK COEFFICIENTS)", "FEEDBACK COEFFICIENTS", "COEFFICIENTS DE RÉTROACTION", "КОЭФФИЦИЕНТЫ ОБРАТНОЙ СВЯЗИ", "COEFICIENTES DE REALIMENTACIÓN", "フィードバック係数 (FEEDBACK COEFFICIENTS)", "피드백 루프 계수 (FEEDBACK COEFFICIENTS)");
		Add("专业遥测与硬件宿主 (PROFESSIONAL TELEMETRY)", "專業遙測與硬體宿主 (PROFESSIONAL TELEMETRY)", "PROFESSIONAL TELEMETRY", "TÉLÉMÉTRIE PROFESSIONNELLE", "ПРОФЕССИОНАЛЬНАЯ ТЕЛЕМЕТРИЯ", "TELEMETRÍA PROFESIONAL", "プロフェッショナルテレメトリ (PROFESSIONAL TELEMETRY)", "전문 텔레메트리 및 하드웨어 호스트");
		Add("信号链 (Signal Chain)", "訊號鏈 (Signal Chain)", "Signal Chain", "Chaîne de signal", "Тракт сигнала", "Cadena de señal", "シグナルチェーン (Signal Chain)", "신호 체인 (Signal Chain)");
		Add("计算引擎 (Compute)", "計算引擎 (Compute)", "Compute Engine", "Moteur de calcul", "Вычислитель (Compute)", "Motor de cálculo", "計算エンジン (Compute)", "연산 엔진 (Compute)");
		Add("未启用", "未啟用", "Disabled", "Désactivé", "Отключено", "Desactivado", "無効", "비활성");
		Add("可选 GPU 流水线加速", "可選 GPU 流水線加速", "Optional GPU pipeline", "Pipeline GPU optionnel", "Опциональный конвейер GPU", "Pipeline GPU opcional", "オプションの GPU パイプライン", "선택적 GPU 파이프라인 가속");
		Add("实时预算 (Budget)", "即時預算 (Budget)", "Realtime Budget", "Budget temps réel", "Бюджет реального времени", "Presupuesto en tiempo real", "リアルタイムバジェット (Budget)", "실시간 예산 (Budget)");
		Add("87.6% 充沛冗余 · 稳定无下溢", "87.6% 充沛冗餘 · 穩定無下溢", "87.6% headroom · Stable, no underruns", "87,6 % de marge · Stable sans sous-débit", "87.6% запаса · Стабильно, без сбоев", "87.6% de margen · Estable sin cortes", "87.6% の余裕 · アンダーランなし", "87.6% 여유 · 언더런 없이 안정적");
		Add("FurinaPlayer SDM/DSD 引擎为高性能母带级架构，支持 Native DSD 与 DoP (DSD over PCM) 输出标准；完全兼容 DSD64/128/256/512 与 PCM 实时高保真重调制。",
			"FurinaPlayer SDM/DSD 引擎為高效能母帶級架構，支援 Native DSD 與 DoP (DSD over PCM) 輸出標準；完全相容 DSD64/128/256/512 與 PCM 即時高保真重調變。",
			"The FurinaPlayer SDM/DSD engine is a mastering-grade architecture supporting Native DSD and DoP (DSD over PCM), fully compatible with DSD64/128/256/512 and real-time PCM re-modulation.",
			"Le moteur FurinaPlayer SDM/DSD est une architecture de qualité mastering prenant en charge Native DSD et DoP, compatible DSD64/128/256/512 et remodulation PCM temps réel.",
			"Движок FurinaPlayer SDM/DSD — архитектура мастеринг-класса с поддержкой Native DSD и DoP, совместимая с DSD64/128/256/512 и передискретизацией PCM в реальном времени.",
			"El motor FurinaPlayer SDM/DSD ofrece arquitectura de masterización compatible con Native DSD y DoP, DSD64/128/256/512 y remodulación PCM en tiempo real.",
			"FurinaPlayer SDM/DSD エンジンは Native DSD と DoP に対応したマスタリング級アーキテクチャで、DSD64/128/256/512 と PCM リアルタイム再変調に完全対応します。",
			"FurinaPlayer SDM/DSD 엔진은 Native DSD와 DoP를 지원하는 마스터링급 아키텍처로 DSD64/128/256/512 및 PCM 실시간 재변조를 완벽 지원합니다.");
		Add("直通硬件 DSD 解码通道；DoP 封装或 Native ASIO 直通输出。",
			"直通硬體 DSD 解碼通道；DoP 封裝或 Native ASIO 直通輸出。",
			"Direct hardware DSD path; DoP encapsulation or Native ASIO passthrough.",
			"Chemin DSD matériel direct ; encapsulation DoP ou passthrough ASIO natif.",
			"Прямой аппаратный тракт DSD; упаковка DoP или прямой вывод Native ASIO.",
			"Ruta directa de DSD por hardware; encapsulación DoP o salida Native ASIO.",
			"ハードウェア DSD へダイレクト出力（DoP カプセル化または Native ASIO）。",
			"하드웨어 DSD 디코딩 경로로 직접 전달(DoP 캡슐화 또는 Native ASIO 패스스루).");
		Add("开启高精度 5 阶 Δ-Σ 实时过采样与调制引擎，将 PCM 转为 DSD 位流。",
			"開啟高精度 5 階 Δ-Σ 即時過取樣與調變引擎，將 PCM 轉為 DSD 位元流。",
			"Enables high-precision 5th-order Δ-Σ real-time oversampling and modulation from PCM to DSD.",
			"Active le moteur Δ-Σ temps réel d'ordre 5 haute précision pour convertir le PCM en flux DSD.",
			"Включает высокоточный Δ-Σ модулятор 5-го порядка для преобразования PCM в DSD в реальном времени.",
			"Activa el motor Δ-Σ en tiempo real de 5.º orden para convertir PCM a flujo DSD.",
			"高精度 5次 Δ-Σ リアルタイムオーバーサンプリング＆変調エンジンで PCM を DSD ビットストリームへ変換します。",
			"고정밀 5차 Δ-Σ 실시간 오버샘플링 및 변조 엔진을 활성화해 PCM을 DSD 비트스트림으로 변환합니다.");

		// SRC / Upsampling
		Add("基于 FurinaPlayer 原生 AVX2 / SIMD 多级联多相 FIR 引擎，全面兼容 WASAPI 共享、ASIO 独占与 WaveOut，支持硬件采样率自动协商与无断音切换。",
			"基於 FurinaPlayer 原生 AVX2 / SIMD 多級聯多相 FIR 引擎，全面相容 WASAPI 共用、ASIO 獨占與 WaveOut，支援硬體取樣率自動協商與無斷音切換。",
			"Powered by FurinaPlayer's native AVX2/SIMD multi-stage polyphase FIR engine across WASAPI Shared, ASIO, and WaveOut with automatic DAC rate negotiation.",
			"Propulsé par le moteur FIR polyphase multi-étages AVX2/SIMD natif de FurinaPlayer sur WASAPI partagé, ASIO et WaveOut avec négociation automatique du DAC.",
			"Работает на нативном многокаскадном полифазном FIR-движке FurinaPlayer AVX2/SIMD для WASAPI Shared, ASIO и WaveOut с автосогласованием частоты ЦАП.",
			"Impulsado por el motor FIR polifásico multietapa AVX2/SIMD nativo de FurinaPlayer en WASAPI compartido, ASIO y WaveOut con negociación automática de DAC.",
			"FurinaPlayer ネイティブ AVX2/SIMD マルチステージ・ポリフェーズ FIR エンジンにより、WASAPI 共有・ASIO・WaveOut で自動レートネゴシエーション動作します。",
			"FurinaPlayer 네이티브 AVX2/SIMD 다단 다상 FIR 엔진으로 WASAPI 공유, ASIO 및 WaveOut에서 자동 DAC 샘플레이트 협상을 지원합니다.");
		Add("FurinaPlayer SRC / 升频", "FurinaPlayer SRC / 升頻", "FurinaPlayer SRC / Upsampling", "FurinaPlayer SRC / Suréchantillonnage", "FurinaPlayer SRC / Апсемплинг", "FurinaPlayer SRC / Sobremuestreo", "FurinaPlayer SRC / アップサンプリング", "FurinaPlayer SRC / 업샘플링");
		Add("原生直通", "原生直通", "Native Direct", "Direct natif", "Нативный прямой", "Directo nativo", "ネイティブダイレクト", "네이티브 다이렉트");
		Add("升频激活", "升頻啟用", "Upsampling Active", "Suréchantillonnage actif", "Апсемплинг активен", "Sobremuestreo activo", "アップサンプリング有効", "업샘플링 활성");
		Add("A/B 实时盲听对比", "A/B 即時盲聽對比", "A/B Live Blind Compare", "Comparatif A/B en direct", "Сравнение A/B в реальном времени", "Comparativa A/B en vivo", "A/B リアルタイム比較", "A/B 실시간 블라인드 비교");
		Add("幅频响应 (dB)", "幅頻響應 (dB)", "Magnitude (dB)", "Réponse (dB)", "АЧХ (дБ)", "Magnitud (dB)", "振幅特性 (dB)", "진폭 응답 (dB)");
		Add("脉冲响应 (Impulse)", "脈衝響應 (Impulse)", "Impulse Response", "Réponse impulsionnelle", "Импульсная характеристика", "Respuesta al impulso", "インパルス応答", "임펄스 응답");
		Add("路径", "路徑", "Route", "Chemin", "Маршрут", "Ruta", "ルート", "경로");
		Add("源采样率", "源取樣率", "Source Rate", "Fréquence source", "Исходная частота", "Frecuencia origen", "ソースレート", "원본 샘플레이트");
		Add("目标采样率", "目標取樣率", "Target Rate", "Fréquence cible", "Целевая частота", "Frecuencia destino", "ターゲットレート", "목표 샘플레이트");
		Add("01 FurinaPlayer SRC 控制模式", "01 FurinaPlayer SRC 控制模式", "01 FurinaPlayer SRC Mode", "01 Mode FurinaPlayer SRC", "01 Режим FurinaPlayer SRC", "01 Modo FurinaPlayer SRC", "01 FurinaPlayer SRC モード", "01 FurinaPlayer SRC 모드");
		Add("02 质量策略", "02 品質策略", "02 Quality", "02 Qualité", "02 Качество", "02 Calidad", "02 品質", "02 품질 정책");
		Add("03 倍率", "03 倍率", "03 Ratio", "03 Facteur", "03 Кратность", "03 Factor", "03 倍率", "03 배율");
		Add("关闭", "關閉", "Off", "Désactivé", "Выкл", "Desactivado", "オフ", "끔");
		Add("CPU 实时路径,未请求 CUDA。", "CPU 即時路徑，未請求 CUDA。", "CPU real-time path, CUDA not requested.", "Chemin CPU temps réel, CUDA non demandé.", "Путь CPU реального времени, CUDA не запрошена.", "Ruta CPU en tiempo real, sin CUDA.", "CPU リアルタイムパス（CUDA 未使用）。", "CPU 실시간 경로, CUDA 요청 안 함.");
		Add("精度", "精度", "Precision", "Précision", "Точность", "Precisión", "精度", "정밀도");
		Add("过滤器插槽", "濾波器插槽", "Filter Slot", "Emplacement filtre", "Слот фильтра", "Ranura de filtro", "フィルタースロット", "필터 슬롯");
		Add("FurinaPlayer SRC 控制模式", "FurinaPlayer SRC 控制模式", "FurinaPlayer SRC Control Mode", "Mode de contrôle FurinaPlayer SRC", "Режим управления FurinaPlayer SRC", "Modo de control FurinaPlayer SRC", "FurinaPlayer SRC 制御モード", "FurinaPlayer SRC 제어 모드");
		Add("48 kHz 兼容", "48 kHz 相容", "48 kHz Compat", "Compat. 48 kHz", "Совм. 48 кГц", "Compat. 48 kHz", "48 kHz 互換", "48 kHz 호환");
		Add("保持源采样率，Bit-perfect 条件不受 FurinaPlayer SRC 影响。",
			"保持源取樣率，Bit-perfect 條件不受 FurinaPlayer SRC 影響。",
			"Keeps source sample rate; bit-perfect playback is unaffected by FurinaPlayer SRC.",
			"Conserve la fréquence source ; la lecture bit-perfect n'est pas affectée.",
			"Сохраняет исходную частоту; режим Bit-perfect не затрагивается.",
			"Mantiene la frecuencia original; el modo bit-perfect no se ve afectado.",
			"ソースサンプルレートを維持し、Bit-perfect 再生に影響しません。",
			"원본 샘플레이트를 유지하며 Bit-perfect 재생에 영향을 주지 않습니다.");
		Add("质量策略", "品質策略", "Quality Profile", "Profil de qualité", "Профиль качества", "Perfil de calidad", "品質プロファイル", "품질 정책");
		Add("全精度多相级联参考档，优先极低通带波纹、零染色与极限阻带抑制。",
			"最高精度 Furina FIR，優先透明度與截斷失真。",
			"Highest precision Furina FIR, prioritizing transparency and minimal truncation distortion.",
			"Furina FIR haute précision, privilégiant la transparence et une distorsion minimale.",
			"Максимальная точность Furina FIR с приоритетом прозрачности и минимума искажений.",
			"Máxima precisión Furina FIR, priorizando transparencia y mínima distorsión.",
			"最高精度 Furina FIR。透明感と打ち切り歪みの低減を優先します。",
			"최고 정밀도 Furina FIR로 투명도와 절단 왜곡 최소화를 우선합니다.");
		Add("过滤器 1x", "濾波器 1x", "Filter 1x", "Filtre 1x", "Фильтр 1x", "Filtro 1x", "フィルター 1x", "필터 1x");
		Add("高阶量 sinc 滤波，听感更柔和，兼顾瞬态。",
			"高階數 sinc 濾波，聽感更柔和，兼顧瞬態。",
			"High-order sinc filter with smooth tonality and balanced transients.",
			"Filtre sinc d'ordre élevé, sonorité douce et transitoires équilibrées.",
			"Фильтр sinc высокого порядка с мягким звучанием и точными переходными процессами.",
			"Filtro sinc de alto orden, sonido suave y transitorios equilibrados.",
			"高次 sinc フィルター。滑らかな音調とトランジェントを両立します。",
			"고차 sinc 필터로 부드러운 음색과 과도 응답을 조화롭게 유지합니다.");
		Add("过滤器 Nx", "濾波器 Nx", "Filter Nx", "Filtre Nx", "Фильтр Nx", "Filtro Nx", "フィルター Nx", "필터 Nx");
		Add("半带 sinc 滤波，适合 2x/4x 先倒频定实时性。",
			"半帶 sinc 濾波，適合 2x/4x 即時升頻。",
			"Half-band sinc filter, ideal for real-time 2x/4x oversampling.",
			"Filtre sinc demi-bande, idéal pour le suréchantillonnage 2x/4x temps réel.",
			"Полуполосовой sinc-фильтр, оптимален для 2x/4x в реальном времени.",
			"Filtro sinc de media banda, ideal para 2x/4x en tiempo real.",
			"ハーフバンド sinc フィルター。リアルタイム 2x/4x 処理に最適です。",
			"하프밴드 sinc 필터로 실시간 2x/4x 업샘플링에 적합합니다.");
		Add("CPU 多线程", "CPU 多執行緒", "CPU Multi-Thread", "CPU multithread", "CPU многопоточный", "CPU multihilo", "CPU マルチスレッド", "CPU 멀티스레드");
		Add("默认实时路径：极优，无降采样风险，并保证随机可用。",
			"預設即時路徑：極佳效能，無降取樣風險，確保隨時可用。",
			"Default real-time path: optimal, zero downsampling risk, always available.",
			"Chemin temps réel par défaut : optimal, sans risque de sous-échantillonnage.",
			"Путь по умолчанию: оптимальный, без риска понижения частоты и всегда доступный.",
			"Ruta por defecto en tiempo real: óptima, sin riesgo y siempre disponible.",
			"標準リアルタイムパス：最適でダウンサンプリングの恐れなく常に利用可能です。",
			"기본 실시간 경로: 최적화되어 있으며 다운샘플링 위험 없이 항상 사용 가능합니다.");
		Add("保持 Float32 PCM 链原图标：默认关闭，避免无意义加噪。",
			"保持 Float32 PCM 鏈原貌：預設關閉，避免無意義加噪。",
			"Preserves Float32 PCM chain as-is; off by default to avoid unnecessary noise.",
			"Préserve la chaîne Float32 PCM intacte ; désactivé par défaut.",
			"Сохраняет тракт Float32 PCM без изменений; по умолчанию выключено.",
			"Preserva la cadena Float32 PCM intacta; desactivado por defecto.",
			"Float32 PCM チェーンをそのまま維持します（不要なノイズを避けるためデフォルトオフ）。",
			"Float32 PCM 체인을 그대로 유지합니다(불필요한 노이즈 방지를 위해 기본값 끔).");
		Add("快速套用进阶调谐梯度", "快速套用進階調校梯度", "Quick-apply advanced tuning tiers", "Appliquer rapidement les paliers avancés", "Быстрый выбор продвинутых профилей", "Aplicar niveles avanzados rápidamente", "高度なチューニング段階をすばやく適用", "고급 튜닝 단계 빠르게 적용");
		Add("低延迟 / CPU", "低延遲 / CPU", "Low Latency / CPU", "Faible latence / CPU", "Низкая задержка / CPU", "Baja latencia / CPU", "低遅延 / CPU", "저지연 / CPU");
		Add("中等延迟 / CPU", "中等延遲 / CPU", "Medium Latency / CPU", "Latence moyenne / CPU", "Средняя задержка / CPU", "Latencia media / CPU", "中遅延 / CPU", "중간 지연 / CPU");
		Add("高延迟 / CPU", "高延遲 / CPU", "High Latency / CPU", "Latence élevée / CPU", "Высокая задержка / CPU", "Alta latencia / CPU", "高遅延 / CPU", "고지연 / CPU");
		Add("超高延迟 / CPU", "超高延遲 / CPU", "Ultra Latency / CPU", "Très haute latence / CPU", "Макс. задержка / CPU", "Latencia ultra / CPU", "超高遅延 / CPU", "초고지연 / CPU");
		Add("高阶量 sinc 滤波，听感更柔和，兼顾瞬态。44.1/48 kHz 音源的差异主要集中在最高频段，相位与瞬态响应：透明 SRC 本身就不应产生明显染色。",
			"高階數 sinc 濾波，聽感更柔和，兼顧瞬態。44.1/48 kHz 訊源的差異主要集中在極高頻段、相位與瞬態響應：透明 SRC 本身就不應產生明顯染色。",
			"High-order sinc filter with smooth sound and transients. Differences on 44.1/48 kHz sources lie in upper treble, phase, and transient response—transparent SRC should add no coloration.",
			"Filtre sinc d'ordre élevé. Les différences en 44,1/48 kHz concernent le très haut du spectre, la phase et les transitoires : un SRC transparent ne doit pas colorer le son.",
			"Фильтр sinc высокого порядка. Разница на 44.1/48 кГц проявляется на краю ВЧ, в фазе и переходных процессах: прозрачный SRC не должен окрашивать звук.",
			"Filtro sinc de alto orden. Las diferencias en 44.1/48 kHz están en los agudos extremos, fase y transitorios: un SRC transparente no debe colorear.",
			"高次 sinc フィルター。44.1/48 kHz 音源での違いは超高域・位相・トランジェントに現れます。透明な SRC は余計な色付けをしないのが理想です。",
			"고차 sinc 필터입니다. 44.1/48 kHz 음원에서의 차이는 초고역, 위상, 과도 응답에 집중되며 투명한 SRC는 착색이 없어야 합니다.");
		Add("· 激活", "· 啟用", "· Active", "· Actif", "· Активен", "· Activo", "· 有効", "· 활성");
		Add("将 PCM 固定转换到 48 kHz，适合只接受 48 kHz 的独占耳机或声卡；默认关闭。",
			"將 PCM 固定轉換到 48 kHz，適合只接受 48 kHz 的獨占耳機或音效卡；預設關閉。",
			"Resamples PCM to fixed 48 kHz for 48 kHz-only exclusive DACs/headsets; off by default.",
			"Convertit le PCM à 48 kHz fixe pour les DAC/casques exclusifs 48 kHz ; désactivé par défaut.",
			"Фиксированный ресемплинг PCM в 48 кГц для устройств, принимающих только 48 кГц; по умолчанию выкл.",
			"Convierte PCM a 48 kHz fijos para DAC o auriculares exclusivos de 48 kHz; desactivado por defecto.",
			"48 kHz 専用機器向けに PCM を 48 kHz 固定へ変換します（デフォルトオフ）。",
			"48 kHz 전용 DAC/헤드셋을 위해 PCM을 48 kHz로 고정 변환합니다(기본값 끔).");
		Add("44.1k 家族升到 88.2k，48k 家族升到 96k。", "44.1k 家族升到 88.2k，48k 家族升到 96k。", "44.1k family -> 88.2k, 48k family -> 96k.", "Famille 44,1k -> 88,2k, famille 48k -> 96k.", "Семейство 44.1k -> 88.2k, 48k -> 96k.", "Familia 44.1k -> 88.2k, 48k -> 96k.", "44.1k 系を 88.2k へ、48k 系を 96k へアップサンプリング。", "44.1k 계열은 88.2k로, 48k 계열은 96k로 업샘플링합니다.");
		Add("44.1k 家族升到 176.4k，48k 家族升到 192k。", "44.1k 家族升到 176.4k，48k 家族升到 192k。", "44.1k family -> 176.4k, 48k family -> 192k.", "Famille 44,1k -> 176,4k, famille 48k -> 192k.", "Семейство 44.1k -> 176.4k, 48k -> 192k.", "Familia 44.1k -> 176.4k, 48k -> 192k.", "44.1k 系を 176.4k へ、48k 系を 192k へアップサンプリング。", "44.1k 계열은 176.4k로, 48k 계열은 192k로 업샘플링합니다.");
		Add("实验档：44.1k 家族升到 352.8k，48k 家族升到 384k。", "實驗檔：44.1k 家族升到 352.8k，48k 家族升到 384k。", "Experimental: 44.1k family -> 352.8k, 48k family -> 384k.", "Expérimental : 44,1k -> 352,8k, 48k -> 384k.", "Экспериментально: 44.1k -> 352.8k, 48k -> 384k.", "Experimental: 44.1k -> 352.8k, 48k -> 384k.", "実験的：44.1k 系を 352.8k へ、48k 系を 384k へ。", "실험적: 44.1k 계열은 352.8k로, 48k 계열은 384k로 업샘플링합니다.");
		Add("均衡级多相 FIR 档位，兼顾低延迟、温和 CPU 负载与高阻带抑制。", "保持原有 Furina FIR 檔位，兼顧穩定與開銷。", "Balanced Furina FIR tier for stability and efficiency.", "Palier Furina FIR équilibré entre stabilité et charge.", "Сбалансированный профиль Furina FIR для стабильности.", "Nivel Furina FIR equilibrado entre estabilidad y consumo.", "安定性と負荷のバランスを取った Furina FIR 設定。", "안정성과 부하의 균형을 맞춘 Furina FIR 단계입니다.");
		Add("降低 SRC 开销，适合低延迟输出。", "降低 SRC 開銷，適合低延遲輸出。", "Lower SRC overhead for low-latency output.", "Charge SRC réduite pour faible latence.", "Сниженная нагрузка SRC для малой задержки.", "Menor carga SRC para baja latencia.", "SRC 負荷を抑え、低遅延出力に適しています。", "SRC 부하를 줄여 저지연 출력에 적합합니다.");
		Add("CPU 多线程实时路径。", "CPU 多執行緒即時路徑。", "Multi-threaded CPU real-time path.", "Chemin CPU multithread temps réel.", "Многопоточный путь CPU реального времени.", "Ruta CPU multihilo en tiempo real.", "CPU マルチスレッドリアルタイムパス。", "CPU 멀티스레드 실시간 경로입니다.");
		Add("CUDA FIR 准备中，自动兼顾回落。", "CUDA FIR 準備中，自動兼顧回落。", "CUDA FIR preparing with automatic CPU fallback.", "CUDA FIR en préparation, repli CPU automatique.", "Подготовка CUDA FIR с автооткатом на CPU.", "CUDA FIR preparándose con respaldo automático.", "CUDA FIR 準備中（自動フォールバック対応）。", "CUDA FIR 준비 중(자동 폴백 지원).");
		Add("低阶高斯窗 sinc 滤波，瞬态响应快，听感温暖。", "低階高斯窗 sinc 濾波，瞬態響應快，聽感溫暖。", "Low-order Gaussian-windowed sinc filter; fast transients, warm tone.", "Filtre sinc gaussien d'ordre court ; transitoires rapides, son chaud.", "Короткий sinc-фильтр с окном Гаусса; быстрые переходные процессы, тёплое звучание.", "Filtro sinc gaussiano corto; transitorios rápidos y tono cálido.", "低次ガウス窓 sinc フィルター。高速な過渡応答と温かみのある音色。", "저차 가우시안 윈도우 sinc 필터로 과도 응답이 빠르고 따뜻한 음색을 냅니다.");
		Add("对称 sinc 滤波，群延迟恒定，零相位失真。", "對稱 sinc 濾波，群延遲恆定，零相位失真。", "Symmetric linear-phase sinc filter; constant group delay, zero phase distortion.", "Filtre sinc symétrique à phase linéaire ; délai de groupe constant.",
			"Симметричный sinc-фильтр с линейной фазой и постоянной групповой задержкой.", "Filtro sinc simétrico de fase lineal; retardo de grupo constante.", "対称リニアフェーズ sinc フィルター。群遅延一定・位相歪みゼロ。", "대칭 선형 위상 sinc 필터로 군지연이 일정하고 위상 왜곡이 없습니다.");
		Add("最小相位滤波，零前振铃，能量集中于瞬态起音。", "最小相位濾波，零前振鈴，能量集中於瞬態起音。", "Minimum-phase filter; zero pre-ringing, energy focused on transient attack.", "Filtre à phase minimale ; sans pré-oscillation, attaque précise.", "Минимально-фазовый фильтр; без предзвона, фокус на атаке.", "Filtro de fase mínima; sin pre-oscilación, ataque concentrado.", "ミニマムフェーズフィルター。プリリンギングなしで立ち上がりにエネルギーを集中。", "최소 위상 필터로 프리 링잉 없이 과도 어택에 에너지를 집중합니다.");
		Add("短阶陡峭滤波，截止带陡峭，适合实时处理。", "短階陡峭濾波，截止帶陡峭，適合即時處理。", "Short steep filter; sharp roll-off suited for real-time processing.", "Filtre raide court ; coupure nette adaptée au temps réel.", "Короткий крутой фильтр для обработки в реальном времени.", "Filtro corto abrupto; corte pronunciado para tiempo real.", "短タップ急峻フィルター。急峻な遮断特性でリアルタイム処理に最適。", "짧은 탭 급준 필터로 차단 대역이 가파르며 실시간 처리에 적합합니다.");
		Add("长阶陡峭滤波，>100dB 阻带衰减，母带级透明度。", "長階陡峭濾波，>100dB 阻帶衰減，母帶級透明度。", "Long steep filter; >100 dB stopband attenuation, mastering-grade transparency.", "Filtre raide long ; atténuation >100 dB, transparence mastering.", "Длинный крутой фильтр; подавление >100 дБ, прозрачность мастеринга.", "Filtro largo abrupto; atenuación >100 dB, transparencia de masterización.", "長タップ急峻フィルター。100dB 超の阻止域減衰によるマスタリング級透明感。", "긴 탭 급준 필터로 100dB 이상의 저지대역 감쇠와 마스터링급 투명도를 제공합니다.");
		Add("多相 sinc 滤波，频响平直，极低互调失真。", "多相 sinc 濾波，頻響平直，極低互調失真。", "Polyphase sinc filter; flat frequency response and ultra-low IMD.", "Filtre sinc polyphase ; réponse plate et très faible IMD.", "Полифазный sinc-фильтр; ровная АЧХ и сверхнизкие интермодуляционные искажения.", "Filtro sinc polifásico; respuesta plana y mínima IMD.", "ポリフェーズ sinc フィルター。平坦な周波数特性と極小の相互変調歪み。", "다상 sinc 필터로 주파수 응답이 평탄하고 상호 변조 왜곡이 극히 낮습니다.");
		Add("陡峭过渡带滤波，阻带深度抑制镜像混叠。", "陡峭過渡帶濾波，阻帶深度抑制鏡像混疊。", "Steep transition filter; deep stopband suppression of imaging.", "Filtre à transition raide ; forte suppression du repliement.", "Фильтр с крутым переходом; глубокое подавление зеркальных спектров.", "Filtro de transición abrupta; profunda supresión de alias.", "急峻な遷移帯フィルター。イメージングを深く抑制します。", "가파른 전이 대역 필터로 이미지 에일리어싱을 깊이 억제합니다.");
		Add("极限 3071 阶陡峭滤波，用于测量级对照。", "極限 3071 階陡峭濾波，用於測量級對照。", "Extreme 3071-tap steep filter for measurement-grade reference.", "Filtre extrême à 3071 coefficients pour référence de mesure.", "Экстремальный фильтр 3071 порядка для измерительного эталона.", "Filtro extremo de 3071 taps para referencia de medición.", "測定級リファレンス向けの極限 3071 タップ急峻フィルター。", "측정급 레퍼런스를 위한 극한 3071탭 급준 필터입니다.");
		Add("利用多核心并发执行块滤波，降低单核负载与发热。", "利用多核心並發執行區塊濾波，降低單核負載與發熱。", "Runs block filtering across multiple cores to reduce single-core load and heat.", "Exécute le filtrage en parallèle sur plusieurs cœurs pour réduire la chauffe.",
			"Распределяет блочную фильтрацию по ядрам, снижая нагрузку на одно ядро.", "Ejecuta filtrado por bloques en varios núcleos para reducir carga y calor.", "マルチコア並列ブロック処理により、単一コア負荷と発熱を低減します。", "멀티코어 병렬 블록 필터링으로 단일 코어 부하와 발열을 줄입니다.");
		Add("实验性 CUDA FIR 路径；需 NVIDIA 显卡驱动支持。", "實驗性 CUDA FIR 路徑；需 NVIDIA 顯示卡驅動程式支援。", "Experimental CUDA FIR path; requires NVIDIA GPU driver support.", "Chemin CUDA FIR expérimental ; nécessite un pilote NVIDIA.", "Экспериментальный путь CUDA FIR; требуется драйвер NVIDIA.", "Ruta CUDA FIR experimental; requiere controlador NVIDIA.", "実験的 CUDA FIR パス。NVIDIA GPU ドライバーが必要です。", "실험적 CUDA FIR 경로입니다. NVIDIA 그래픽 드라이버 지원이 필요합니다.");
		Add("标准三角形概率密度抖动，消除 16/24-bit 量化相关失真。", "標準三角形機率密度抖動，消除 16/24-bit 量化相關失真。", "Standard Triangular PDF dither; eliminates 16/24-bit quantization distortion.", "Dither TPDF standard ; élimine la distorsion de quantification 16/24 bits.", "Стандартный треугольный дитеринг; устраняет искажения квантования 16/24 бит.", "Dither TPDF estándar; elimina distorsión de cuantización de 16/24 bits.", "標準 TPDF ディザ。16/24-bit 量子化歪みを除去します。", "표준 TPDF 디더로 16/24-bit 양자화 왜곡을 제거합니다.");
		Add("高通噪声整形：将量化噪声推向 18kHz 以上高频不敏感区。", "高通噪訊整形：將量化噪訊推向 18kHz 以上高頻不敏感區。", "High-pass noise shaping: pushes quantization noise above 18 kHz.", "Mise en forme passe-haut : repousse le bruit de quantification au-dessus de 18 kHz.", "ВЧ-шейпинг шума: сдвигает шум квантования выше 18 кГц.", "Conformado de ruido paso alto: desplaza el ruido por encima de 18 kHz.", "ハイパスノイズシェーピング：量子化ノイズを 18kHz 以上の高域へ押し上げます。", "고역 통과 노이즈 셰이핑: 양자화 노이즈를 18kHz 이상 고주파 영역으로 밀어냅니다.");

		// Stereo Field
		Add("FurinaPlayer Spatial Workbench · Mid / Side 声像重塑", "FurinaPlayer Spatial Workbench · Mid / Side 聲像重塑", "FurinaPlayer Spatial Workbench · Mid / Side Imaging", "FurinaPlayer Spatial Workbench · Sculpture Mid / Side", "FurinaPlayer Spatial Workbench · Mid / Side сцена", "FurinaPlayer Spatial Workbench · Imagen Mid / Side", "FurinaPlayer Spatial Workbench · Mid / Side 音像再構築", "FurinaPlayer Spatial Workbench · Mid / Side 음상 재구성");
		Add("立体声场 (Stereo Field)", "立體聲場 (Stereo Field)", "Stereo Field", "Champ stéréo (Stereo Field)", "Стереополе (Stereo Field)", "Campo estéreo (Stereo Field)", "ステレオ音場 (Stereo Field)", "스테레오 음장 (Stereo Field)");
		Add("纯单声道", "純單聲道", "Pure Mono", "Mono pur", "Чистое моно", "Mono puro", "ピュアモノ", "순수 모노");
		Add("0% · 纯中置", "0% · 純中置", "0% · Center Only", "0 % · Centre pur", "0% · Только центр", "0% · Solo centro", "0% · センターのみ", "0% · 센터 전용");
		Add("聚焦中置", "聚焦中置", "Focus Center", "Focus centre", "Фокус на центр", "Enfoque central", "センターフォーカス", "센터 집중");
		Add("70% · 人声突出", "70% · 人聲突出", "70% · Vocal Focus", "70 % · Voix en avant", "70% · Выделение вокала", "70% · Voz destacada", "70% · ボーカル強調", "70% · 보컬 강조");
		Add("原声平衡", "原聲平衡", "Original Balance", "Équilibre original", "Исходный баланс", "Balance original", "オリジナルバランス", "원음 밸런스");
		Add("100% · 原始立体声", "100% · 原始立體聲", "100% · Original Stereo", "100 % · Stéréo d'origine", "100% · Исходное стерео", "100% · Estéreo original", "100% · 原音ステレオ", "100% · 원본 스테레오");
		Add("宽阔声场", "寬闊聲場", "Wide Stage", "Scène large", "Широкая сцена", "Escena amplia", "ワイドステージ", "넓은 음장");
		Add("130% · 空间延展", "130% · 空間延展", "130% · Spatial Expansion", "130 % · Extension spatiale", "130% · Расширение сцены", "130% · Expansión espacial", "130% · 空間拡張", "130% · 공간 확장");
		Add("超宽环绕", "超寬環繞", "Super Wide", "Ultra large", "Сверхширокое", "Súper amplio", "スーパーワイド", "초광폭 서라운드");
		Add("175% · 环绕沉浸", "175% · 環繞沉浸", "175% · Immersive", "175 % · Immersion", "175% · Погружение", "175% · Inmersivo", "175% · イマーシブ", "175% · 입체 몰입");
		Add("立体声场已旁路", "立體聲場已旁路", "Stereo Field Bypassed", "Champ stéréo contourné", "Стереополе в байпасе", "Campo estéreo en bypass", "ステレオ音場バイパス中", "스테레오 음장 바이패스됨");
		Add("立体声场已开启", "立體聲場已開啟", "Stereo Field Active", "Champ stéréo actif", "Стереополе активно", "Campo estéreo activo", "ステレオ音場有効", "스테레오 음장 켜짐");
		Add("应用参数", "套用參數", "Apply", "Appliquer", "Применить", "Aplicar", "適用", "적용");
		Add("未应用修改", "未套用修改", "Unapplied Changes", "Modifications non appliquées", "Есть неприменённые изменения", "Cambios sin aplicar", "未適用の変更", "적용되지 않은 변경 사항");
		Add("在 Mid / Side 域调节立体声场宽度、中央人声专注度与侧向空间感。0% 为完全单声道，100% 为原始立体声，200% 为超宽空间。",
			"在 Mid / Side 域調節立體聲場寬度、中央人聲專注度與側向空間感。0% 為完全單聲道，100% 為原始立體聲，200% 為超寬空間。",
			"Adjust stereo width, center vocal focus, and side ambience in the Mid / Side domain. 0% is full mono, 100% is original stereo, 200% is ultra-wide.",
			"Ajustez la largeur stéréo, la présence vocale centrale et l'ampleur latérale en Mid / Side. 0 % = mono, 100 % = stéréo d'origine, 200 % = ultra-large.",
			"Настройте ширину стерео, фокус центрального вокала и боковой объём в домене Mid / Side. 0% — моно, 100% — оригинал, 200% — сверхшироко.",
			"Ajusta el ancho estéreo, el enfoque vocal central y el ambiente lateral en el dominio Mid / Side. 0% es mono, 100% estéreo original, 200% súper amplio.",
			"Mid / Side 領域でステレオ幅、センターボーカルの定位、サイドの空間感を調整します。0% でモノラル、100% で原音、200% で超ワイド。",
			"Mid / Side 영역에서 스테레오 폭, 중앙 보컬 집중도, 측면 공간감을 조절합니다. 0%는 모노, 100%는 원음 스테레오, 200%는 초광폭입니다.");
		Add("M/S 声像仪", "M/S 聲像儀", "M/S Vectorscope", "Analyseur M/S", "M/S вектороскоп", "Analizador M/S", "M/S ベクトルスコープ", "M/S 음상 분석기");
		Add("由宽度与增益推导的能量分布椭圆；虚线圆为 0dB 参考。",
			"由寬度與增益推導的能量分布橢圓；虛線圓為 0dB 參考。",
			"Energy distribution ellipse derived from width & gain; dashed circle marks 0 dB reference.",
			"Ellipse d'énergie dérivée de la largeur et du gain ; le cercle pointillé indique la référence 0 dB.",
			"Эллипс распределения энергии по ширине и усилению; пунктир — уровень 0 дБ.",
			"Elipse de energía derivada del ancho y ganancia; el círculo discontinuo marca 0 dB.",
			"幅とゲインから算出されたエネルギー分布楕円。破線の円が 0 dB 基準です。",
			"폭과 게인에서 도출된 에너지 분포 타원이며 점선 원은 0 dB 기준입니다.");
		Add("可拖动 · 调整场宽", "可拖曳 · 調整場寬", "Drag · Adjust Width", "Glisser · Ajuster largeur", "Тяните · Ширина", "Arrastrar · Ajustar ancho", "ドラッグで幅を調整", "드래그하여 폭 조절");
		Add("中置能量: M × 1.00 (0.0 dB)", "中置能量: M × 1.00 (0.0 dB)", "Mid Energy: M × 1.00 (0.0 dB)", "Énergie Mid : M × 1,00 (0,0 dB)", "Энергия Mid: M × 1.00 (0.0 дБ)", "Energía Mid: M × 1.00 (0.0 dB)", "Mid エネルギー: M × 1.00 (0.0 dB)", "Mid 에너지: M × 1.00 (0.0 dB)");
		Add("中置能量: M × {0:0.00} ({1:+0.0;-0.0;0.0} dB)", "中置能量: M × {0:0.00} ({1:+0.0;-0.0;0.0} dB)", "Mid Energy: M × {0:0.00} ({1:+0.0;-0.0;0.0} dB)", "Énergie Mid : M × {0:0.00} ({1:+0.0;-0.0;0.0} dB)", "Энергия Mid: M × {0:0.00} ({1:+0.0;-0.0;0.0} дБ)", "Energía Mid: M × {0:0.00} ({1:+0.0;-0.0;0.0} dB)", "Mid エネルギー: M × {0:0.00} ({1:+0.0;-0.0;0.0} dB)", "Mid 에너지: M × {0:0.00} ({1:+0.0;-0.0;0.0} dB)");
		Add("侧向能量: S × 1.00 (0.0 dB)", "側向能量: S × 1.00 (0.0 dB)", "Side Energy: S × 1.00 (0.0 dB)", "Énergie Side : S × 1,00 (0,0 dB)", "Энергия Side: S × 1.00 (0.0 дБ)", "Energía Side: S × 1.00 (0.0 dB)", "Side エネルギー: S × 1.00 (0.0 dB)", "Side 에너지: S × 1.00 (0.0 dB)");
		Add("侧向能量: S × {0:0.00} ({1})", "側向能量: S × {0:0.00} ({1})", "Side Energy: S × {0:0.00} ({1})", "Énergie Side : S × {0:0.00} ({1})", "Энергия Side: S × {0:0.00} ({1})", "Energía Side: S × {0:0.00} ({1})", "Side エネルギー: S × {0:0.00} ({1})", "Side 에너지: S × {0:0.00} ({1})");
		Add("声像相关性", "聲像相關性", "Phase Correlation", "Corrélation de phase", "Фазовая корреляция", "Correlación de fase", "位相相関", "위상 상관도");
		Add("+1.00 (聚焦中置)", "+1.00 (聚焦中置)", "+1.00 (Center Focused)", "+1,00 (Centré)", "+1.00 (Фокус в центре)", "+1.00 (Centrado)", "+1.00 (センター集中)", "+1.00 (센터 집중)");
		Add("快速预设 (PRESETS)", "快速預設 (PRESETS)", "QUICK PRESETS", "PRÉRÉGLAGES RAPIDES", "БЫСТРЫЕ ПРЕСЕТЫ", "AJUSTES RÁPIDOS", "クイックプリセット (PRESETS)", "빠른 프리셋 (PRESETS)");
		Add("一键套用经典声像比例", "一鍵套用經典聲像比例", "One-click classic imaging ratios", "Proportions classiques en un clic", "Классические профили в один клик", "Proporciones clásicas en un clic", "定番の音像バランスをワンクリックで適用", "원클릭으로 클래식 음상 비율 적용");
		Add("参数控制 (CONTROLS)", "參數控制 (CONTROLS)", "CONTROLS", "CONTRÔLES", "ПАРАМЕТРЫ", "CONTROLES", "コントロール (CONTROLS)", "파라미터 제어 (CONTROLS)");
		Add("双击滑块可恢复默认", "雙擊滑塊可恢復預設", "Double-click slider to reset", "Double-cliquez pour réinitialiser", "Двойной клик по ползунку — сброс", "Doble clic en el deslizador para restablecer", "スライダーをダブルクリックでリセット", "슬라이더를 더블클릭하면 기본값으로 복원");
		Add("场宽 (Stereo Width)", "場寬 (Stereo Width)", "Stereo Width", "Largeur stéréo (Width)", "Ширина стерео (Width)", "Ancho estéreo (Width)", "ステレオ幅 (Stereo Width)", "스테레오 폭 (Stereo Width)");
		Add("0% (单声道) 至 200% (超宽)", "0% (單聲道) 至 200% (超寬)", "0% (Mono) to 200% (Ultra-wide)", "0 % (Mono) à 200 % (Ultra-large)", "от 0% (моно) до 200% (сверхшироко)", "0% (Mono) a 200% (Súper amplio)", "0% (モノラル) ～ 200% (超ワイド)", "0% (모노) ~ 200% (초광폭)");
		Add("中置增益 (Mid Gain)", "中置增益 (Mid Gain)", "Mid Gain", "Gain central (Mid)", "Усиление центра (Mid)", "Ganancia central (Mid)", "Mid ゲイン (Mid Gain)", "Mid 게인 (Mid Gain)");
		Add("调整居中人声与主乐器音量权重", "調整居中人聲與主樂器音量權重", "Adjust level of center vocals and lead instruments", "Ajuste le niveau des voix et instruments centraux", "Регулирует громкость вокала и центральных инструментов", "Ajusta el nivel de voces e instrumentos centrales", "中央のボーカルや主旋律の音量を調整", "중앙 보컬과 메인 악기의 음량 비중 조절");
		Add("侧向增益 (Side Gain)", "側向增益 (Side Gain)", "Side Gain", "Gain latéral (Side)", "Усиление сторон (Side)", "Ganancia lateral (Side)", "Side ゲイン (Side Gain)", "Side 게인 (Side Gain)");
		Add("增强或抑制声场两侧空间氛围", "增強或抑制聲場兩側空間氛圍", "Boost or attenuate side ambience and width", "Accentue ou atténue l'ambiance latérale", "Усиливает или ослабляет боковую атмосферу", "Realza o atenúa el ambiente lateral", "左右の空間感や広がりを強調または抑制", "음장 양측의 공간감과 잔향을 강화 또는 억제");
		Add("单声道低频保留 (Mono Bass)", "單聲道低頻保留 (Mono Bass)", "Mono Bass", "Basses mono (Mono Bass)", "Моно-бас (Mono Bass)", "Graves en mono (Mono Bass)", "モノベース (Mono Bass)", "모노 베이스 (Mono Bass)");
		Add("将设定频点以下合并为单声道，保障低音扎实下潜",
			"將設定頻點以下合併為單聲道，保障低音紮實下潛",
			"Sums frequencies below cutoff to mono for tight, solid bass",
			"Passe en mono sous la fréquence cible pour des graves solides",
			"Суммирует частоты ниже порога в моно для плотного баса",
			"Suma a mono por debajo del corte para unos graves firmes",
			"指定周波数以下をモノラル化してタイトな低音を確保",
			"설정 주파수 이하를 모노로 합쳐 단단하고 깊은 저음 유지");
		Add("立体声场宽", "立體聲場寬", "Stereo Width", "Largeur stéréo", "Ширина стерео", "Ancho estéreo", "ステレオ幅", "스테레오 폭");
		Add("中置偏置 (Mid)", "中置偏置 (Mid)", "Mid Bias", "Biais Mid", "Смещение Mid", "Sesgo Mid", "Mid バイアス", "Mid 편차");
		Add("中央人声基准", "中央人聲基準", "Neutral Center Vocals", "Voix centrales neutres", "Нейтральный центр", "Voces centrales neutras", "センターボーカル基準", "중앙 보컬 기준");
		Add("侧向增益 (Side)", "側向增益 (Side)", "Side Gain", "Gain Side", "Усиление Side", "Ganancia Side", "Side ゲイン", "Side 게인");
		Add("空间氛围自然", "空間氛圍自然", "Natural Ambience", "Ambiance naturelle", "Естественный объём", "Ambiente natural", "自然な空間感", "자연스러운 공간감");
		Add("双击滑块可恢复默认值。高宽度的侧向声场建议配合低频保留，以保持低音下潜扎实。",
			"雙擊滑塊可恢復預設值。高寬度的側向聲場建議配合低頻保留，以保持低音下潛紮實。",
			"Double-click sliders to reset. Pair wide stereo settings with Mono Bass to keep low-end punch.",
			"Double-cliquez pour réinitialiser. Associez une grande largeur à Mono Bass pour garder des graves fermes.",
			"Двойной клик сбрасывает ползунки. При широкой сцене используйте Mono Bass для сохранения глубины баса.",
			"Doble clic para restablecer. Combina anchura alta con Mono Bass para mantener graves firmes.",
			"スライダーをダブルクリックで初期値に戻せます。広めの設定では Mono Bass 併用で低音の芯を保つのがおすすめです。",
			"슬라이더를 더블클릭하면 초기화됩니다. 폭을 넓게 설정할 때는 Mono Bass를 함께 사용해 단단한 저음을 유지하세요.");
		Add("纯同相 · 聚焦中置", "純同相 · 聚焦中置", "In-Phase · Center Focused", "En phase · Centré", "В фазе · Фокус на центр", "En fase · Centrado", "同相 · センター集中", "동위상 · 센터 집중");
		Add("同相 · 原声立体声", "同相 · 原聲立體聲", "In-Phase · Natural Stereo", "En phase · Stéréo naturelle", "В фазе · Обычное стерео", "En fase · Estéreo natural", "同相 · 原音ステレオ", "동위상 · 원음 스테레오");
		Add("开阔 · 空间漫射", "開闊 · 空間漫射", "Open · Spatial Diffusion", "Ouvert · Diffusion spatiale", "Открыто · Диффузия", "Abierto · Difusión espacial", "開放的 · 空間拡散", "개방감 · 공간 확산");
		Add("边缘 · 宽体临界", "邊緣 · 寬體臨界", "Edge · Wide Threshold", "Limite · Seuil large", "Граница · Предел ширины", "Borde · Umbral amplio", "境界 · ワイド限界", "경계 · 광폭 임계");
		Add("反相风险 · 宽体抵消", "反相風險 · 寬體抵消", "Phase Risk · Cancellation", "Risque hors phase", "Риск противофазы", "Riesgo de contrafase", "逆相リスク · 打ち消し注意", "역위상 위험 · 상쇄 주의");
		Add("人声增强强化", "人聲增強強化", "Vocals Boosted", "Voix renforcées", "Вокал усилен", "Voces realzadas", "ボーカル強化", "보컬 강화");
		Add("弱化中心伴奏", "弱化中心伴奏", "Center Attenuated", "Centre atténué", "Центр ослаблен", "Centro atenuado", "センター抑制", "센터 약화");
		Add("空间氛围扩展", "空間氛圍擴展", "Ambience Expanded", "Ambiance étendue", "Объём расширен", "Ambiente expandido", "空間感拡張", "공간감 확장");
		Add("收敛侧声道混响", "收斂側聲道混響", "Side Reverb Tightened", "Réverbération latérale réduite", "Боковая реверберация сжата", "Reverberación lateral contenida", "サイド残響を抑制", "측면 잔향 억제");
		Add("自然空间感", "自然空間感", "Natural Space", "Espace naturel", "Естественное пространство", "Espacio natural", "自然な空間感", "자연스러운 공간감");
		Add("收拢场宽", "收攏場寬", "Narrowed Stage", "Scène resserrée", "Суженная сцена", "Escena estrecha", "狭い音場", "좁아진 음장");

		// Virtual Stage
		Add("虚拟声场", "虛擬聲場", "Virtual Soundstage", "Scène virtuelle", "Виртуальная сцена", "Escenario virtual", "バーチャル音場", "가상 음장");
		Add("已旁路 · 开始试听", "已旁路 · 開始試聽", "Bypassed · Start Audition", "Contourné · Écouter", "Байпас · Начать тест", "En bypass · Probar", "バイパス中 · 試聴を開始", "바이패스됨 · 미리듣기 시작");
		Add("用两耳时间差、频率衰减和短反射模拟音箱空间感，保留中置直达声的位置；适合耳机，开启后会关闭交叉馈送；听感因耳机和个人而异。",
			"用兩耳時間差、頻率衰減和短反射模擬音箱空間感，保留中置直達聲的位置；適合耳機，開啟後會關閉交叉饋送；聽感因耳機和個人而異。",
			"Simulates speaker soundstage using ITD, head-shadowing roll-off, and early reflections while keeping center direct sound intact. Ideal for headphones; disables crossfeed when enabled.",
			"Simule une scène d'enceintes par ITD, atténuation spectrale et réflexions courtes tout en gardant le centre intact. Idéal au casque ; désactive le crossfeed.",
			"Имитирует сцену АС через межушную задержку, частотное затухание и ранние отражения, сохраняя центр. Для наушников; отключает кроссфид.",
			"Simula altavoces mediante ITD, atenuación y reflexiones cortas manteniendo intacto el centro. Ideal para auriculares; desactiva el crossfeed.",
			"両耳時間差・周波数減衰・初期反射でスピーカーの音場感を再現し、センター定位を保ちます。ヘッドホン向け（オン時はクロスフィード無効）。",
			"양귀 시간차, 주파수 감쇠, 초기 반사로 스피커 공간감을 재현하며 중앙 직접음을 유지합니다. 헤드폰에 적합하며 켜면 크로스피드가 꺼집니다.");
		Add("已旁路，保留原始立体声，不添加空间处理。",
			"已旁路，保留原始立體聲，不添加空間處理。",
			"Bypassed; original stereo preserved without spatial processing.",
			"Contourné ; stéréo d'origine conservée sans traitement spatial.",
			"Байпас; оригинальное стерео без пространственной обработки.",
			"En bypass; estéreo original sin procesamiento espacial.",
			"バイパス中。空間処理なしで原音ステレオを維持しています。",
			"바이패스됨. 공간 처리 없이 원본 스테레오를 유지합니다.");
		Add("参数实时同步。点击预设开始试听，使用电源按钮对比原声。",
			"參數即時同步。點擊預設開始試聽，使用電源按鈕對比原聲。",
			"Parameters sync in real time. Click a preset to audition and use the power button to A/B.",
			"Paramètres synchronisés en temps réel. Cliquez sur un préréglage pour écouter.",
			"Параметры применяются мгновенно. Нажмите пресет для теста и сравнивайте кнопкой питания.",
			"Parámetros sincronizados en tiempo real. Pulsa un ajuste para probar.",
			"パラメータはリアルタイム同期されます。プリセットで試聴し、電源ボタンで原音と比較できます。",
			"파라미터가 실시간 동기화됩니다. 프리셋을 눌러 청취하고 전원 버튼으로 원음과 비교하세요.");
		Add("中置", "中置", "Center", "Centre", "Центр", "Centro", "センター", "센터");
		Add("左", "左", "L", "G", "Л", "I", "左", "좌");
		Add("右", "右", "R", "D", "П", "D", "右", "우");
		Add("模拟 ±30°", "模擬 ±30°", "Sim ±30°", "Sim ±30°", "Сим. ±30°", "Sim ±30°", "仮想 ±30°", "가상 ±30°");
		Add("模拟 ±{0}°", "模擬 ±{0}°", "Sim ±{0}°", "Sim ±{0}°", "Сим. ±{0}°", "Sim ±{0}°", "仮想 ±{0}°", "가상 ±{0}°");
		Add("模拟角度", "模擬角度", "Virtual Angle", "Angle simulé", "Угол сцены", "Ángulo simulado", "仮想角度", "가상 각도");
		Add("反射量", "反射量", "Reflections", "Réflexions", "Отражения", "Reflexiones", "反射量", "반사량");
		Add("直达声居中", "直達聲居中", "Direct Center", "Son direct centré", "Прямой центр", "Centro directo", "直接音センター", "직접음 중앙");
		Add("HRTF 声场", "HRTF 聲場", "HRTF Soundstage", "Scène HRTF", "HRTF сцена", "Escena HRTF", "HRTF 音場", "HRTF 음장");
		Add("导入 SOFA", "匯入 SOFA", "Import SOFA", "Importer SOFA", "Импорт SOFA", "Importar SOFA", "SOFA インポート", "SOFA 가져오기");
		Add("方案", "方案", "Profile", "Profil", "Профиль", "Perfil", "プロファイル", "프로필");
		Add("SADIE II · 标准", "SADIE II · 標準", "SADIE II · Standard", "SADIE II · Standard", "SADIE II · Стандарт", "SADIE II · Estándar", "SADIE II · 標準", "SADIE II · 표준");
		Add("KEMAR · 扩散场", "KEMAR · 擴散場", "KEMAR · Diffuse Field", "KEMAR · Champ diffus", "KEMAR · Диффузное поле", "KEMAR · Campo difuso", "KEMAR · 拡散音場", "KEMAR · 확산음장");
		Add("IRCAM · 监听", "IRCAM · 監聽", "IRCAM · Monitor", "IRCAM · Moniteur", "IRCAM · Монитор", "IRCAM · Monitor", "IRCAM · モニター", "IRCAM · 모니터");
		Add("Furina 3D 沉浸", "Furina 3D 沉浸", "Furina 3D Immersive", "Furina 3D Immersif", "Furina 3D Погружение", "Furina 3D Inmersivo", "Furina 3D イマーシブ", "Furina 3D 몰입");
		Add("试听匹配", "試聽匹配", "Audition Match", "Test comparatif", "Подбор на слух", "Prueba comparativa", "試聴マッチング", "청취 매칭");
		Add("用当前音乐切换比较，选择声像与音色最自然的一项。",
			"用目前音樂切換比較，選擇聲像與音色最自然的一項。",
			"Switch between profiles with your current track and choose the most natural imaging and timbre.",
			"Comparez les profils avec votre musique et choisissez le plus naturel.",
			"Переключайте профили на текущей музыке и выберите наиболее естественный.",
			"Alterna perfiles con tu música actual y elige el más natural.",
			"再生中の音楽で切り替えて、最も自然な音像と音色を選んでください。",
			"현재 재생 중인 음악으로 전환하며 가장 자연스러운 음상과 음색을 선택하세요.");
		Add("快速预设", "快速預設", "Quick Presets", "Préréglages rapides", "Быстрые пресеты", "Ajustes rápidos", "クイックプリセット", "빠른 프리셋");
		Add("轻度", "輕度", "Light", "Léger", "Лёгкий", "Suave", "軽め", "약하게");
		Add("轻度：强度 25% · 角度 ±20° · 反射 40%", "輕度：強度 25% · 角度 ±20° · 反射 40%", "Light: Strength 25% · Angle ±20° · Reflections 40%", "Léger : Force 25 % · Angle ±20° · Réflexions 40 %", "Лёгкий: Сила 25% · Угол ±20° · Отраж. 40%", "Suave: Fuerza 25% · Ángulo ±20° · Refl. 40%", "軽め：強度 25% · 角度 ±20° · 反射 40%", "약하게: 강도 25% · 각도 ±20° · 반사 40%");
		Add("自然", "自然", "Natural", "Naturel", "Естеств.", "Natural", "自然", "자연스럽게");
		Add("自然：强度 45% · 角度 ±30° · 反射 100%", "自然：強度 45% · 角度 ±30° · 反射 100%", "Natural: Strength 45% · Angle ±30° · Reflections 100%", "Naturel : Force 45 % · Angle ±30° · Réflexions 100 %", "Естеств.: Сила 45% · Угол ±30° · Отраж. 100%", "Natural: Fuerza 45% · Ángulo ±30° · Refl. 100%", "自然：強度 45% · 角度 ±30° · 反射 100%", "자연스럽게: 강도 45% · 각도 ±30° · 반사 100%");
		Add("强烈", "強烈", "Strong", "Intense", "Сильный", "Intenso", "強め", "강하게");
		Add("强烈：强度 70% · 角度 ±45° · 反射 100%", "強烈：強度 70% · 角度 ±45° · 反射 100%", "Strong: Strength 70% · Angle ±45° · Reflections 100%", "Intense : Force 70 % · Angle ±45° · Réflexions 100 %", "Сильный: Сила 70% · Угол ±45° · Отраж. 100%", "Intenso: Fuerza 70% · Ángulo ±45° · Refl. 100%", "強め：強度 70% · 角度 ±45° · 反射 100%", "강하게: 강도 70% · 각도 ±45° · 반사 100%");
		Add("参数控制", "參數控制", "Parameters", "Paramètres", "Параметры", "Parámetros", "パラメータ", "파라미터 제어");
		Add("强度", "強度", "Strength", "Intensité", "Сила", "Intensidad", "強度", "강도");
		Add("已开启", "已開啟", "Enabled", "Activé", "Включено", "Activado", "オン", "켜짐");
		Add("强度为 0%，平滑过渡后恢复原始立体声。提高强度可加入空间线索。",
			"強度為 0%，平滑過渡後恢復原始立體聲。提高強度可加入空間線索。",
			"Strength is 0%; smoothly fades back to original stereo. Increase strength to add spatial cues.",
			"Intensité à 0 % ; retour fluide à la stéréo d'origine.",
			"Сила 0%; плавный возврат к исходному стерео.",
			"Intensidad al 0%; vuelve suavemente al estéreo original.",
			"強度 0%。滑らかに原音ステレオへ戻ります。強度を上げると空間手がかりが加わります。",
			"강도가 0%여서 원본 스테레오로 부드럽게 복귀합니다. 강도를 높이면 공간감이 추가됩니다.");
		Add("已开启 · 虚拟空间声场渲染中（HRTF: {0} · 模拟角度 ±{1}°）",
			"已開啟 · 虛擬空間聲場渲染中（HRTF: {0} · 模擬角度 ±{1}°）",
			"Active · Rendering virtual soundstage (HRTF: {0} · Angle ±{1}°)",
			"Actif · Rendu de scène virtuelle (HRTF : {0} · Angle ±{1}°)",
			"Активно · Виртуальная сцена (HRTF: {0} · Угол ±{1}°)",
			"Activo · Renderizando escena virtual (HRTF: {0} · Ángulo ±{1}°)",
			"有効 · バーチャル音場レンダリング中（HRTF: {0} · 角度 ±{1}°）",
			"켜짐 · 가상 음장 렌더링 중 (HRTF: {0} · 각도 ±{1}°)");
		Add("已开启 · 虚拟空间声场渲染中", "已開啟 · 虛擬空間聲場渲染中", "Active · Rendering virtual soundstage", "Actif · Rendu de scène virtuelle", "Активно · Рендеринг виртуальной сцены", "Activo · Renderizando escena virtual", "有効 · バーチャル音場レンダリング中", "켜짐 · 가상 음장 렌더링 중");

		// Volume Equalization (ReplayGain)
		Add("音量均衡", "音量均衡", "Volume Equalization", "Égalisation du volume", "Выравнивание громкости", "Nivelación de volumen", "音量ノーマライズ", "음량 균일화");
		Add("曲库响度", "曲庫響度", "Library Loudness", "Sonie de la bibliothèque", "Громкость библиотеки", "Sonoridad de biblioteca", "ライブラリラウドネス", "라이브러리 라우드니스");
		Add("先补齐缺失的曲库响度，再按目标均衡。分析会等待暂停或停止播放。",
			"先補齊缺失的曲庫響度，再依目標均衡。分析會等待暫停或停止播放。",
			"Scan missing library loudness first, then level to target. Analysis waits until playback pauses or stops.",
			"Analysez d'abord la sonie manquante, puis égalisez selon la cible. L'analyse attend la pause ou l'arrêt.",
			"Сначала проанализируйте недостающую громкость, затем выравнивайте по цели. Анализ ждёт паузы или остановки.",
			"Analiza primero la sonoridad faltante y luego nivela al objetivo. El análisis espera pausa o detención.",
			"まず不足しているライブラリのラウドネスを補完してから目標値で均等化します。解析は一時停止または停止時に行われます。",
			"누락된 라이브러리 라우드니스를 먼저 채운 뒤 목표값에 맞춰 균일화합니다. 분석은 일시정지 또는 정지 시 진행됩니다.");
		Add("正在排队分析曲目响度...", "正在排隊分析曲目響度...", "Queuing track loudness analysis...", "Mise en file d'attente de l'analyse...", "Очередь анализа громкости треков...", "Encolando análisis de sonoridad...", "トラックラウドネス解析を待機中...", "트랙 라우드니스 분석 대기 중...");
		Add("查看响度数据", "查看響度資料", "View Loudness Data", "Voir les données", "Данные громкости", "Ver datos de sonoridad", "ラウドネスデータを見る", "라우드니스 데이터 보기");
		Add("补齐曲库响度", "補齊曲庫響度", "Scan Library Loudness", "Analyser la bibliothèque", "Анализ библиотеки", "Analizar biblioteca", "ライブラリを解析", "라이브러리 라우드니스 분석");
		Add("取消分析", "取消分析", "Cancel Analysis", "Annuler l'analyse", "Отменить анализ", "Cancelar análisis", "解析をキャンセル", "분석 취소");
		Add("正在扫描曲库响度... (0%)", "正在掃描曲庫響度... (0%)", "Scanning library loudness... (0%)", "Analyse de la bibliothèque... (0 %)", "Сканирование громкости... (0%)", "Analizando biblioteca... (0%)", "ライブラリラウドネスをスキャン中... (0%)", "라이브러리 라우드니스 스캔 중... (0%)");
		Add("正在测量曲库响度... {0}% ({1}/10 专辑已校验)", "正在測量曲庫響度... {0}% ({1}/10 專輯已校驗)", "Measuring library loudness... {0}% ({1}/10 albums verified)", "Mesure de la sonie... {0} % ({1}/10 albums vérifiés)", "Измерение громкости... {0}% ({1}/10 альбомов)", "Midiendo sonoridad... {0}% ({1}/10 álbumes)", "ラウドネス計測中... {0}% ({1}/10 アルバム確認済み)", "라우드니스 측정 중... {0}% ({1}/10 앨범 확인됨)");
		Add("曲库响度分析完成，已全部对齐。", "曲庫響度分析完成，已全部對齊。", "Library loudness analysis complete; all tracks aligned.", "Analyse terminée ; tous les titres sont alignés.", "Анализ завершён; все треки выровнены.", "Análisis completado; todo alineado.", "ライブラリのラウドネス解析が完了し、すべて揃いました。", "라이브러리 라우드니스 분석이 완료되어 모두 정렬되었습니다.");
		Add("已取消分析。", "已取消分析。", "Analysis cancelled.", "Analyse annulée.", "Анализ отменён.", "Análisis cancelado.", "解析がキャンセルされました。", "분석이 취소되었습니다.");
		Add("分析已取消。", "分析已取消。", "Analysis cancelled.", "Analyse annulée.", "Анализ отменён.", "Análisis cancelado.", "解析はキャンセルされました。", "분석이 취소되었습니다.");
		Add("目标响度", "目標響度", "Target Loudness", "Sonie cible", "Целевая громкость", "Sonoridad objetivo", "目標ラウドネス", "목표 라우드니스");
		Add("未开启", "未開啟", "Off", "Désactivé", "Выкл", "Desactivado", "オフ", "꺼짐");
		Add("让不同歌曲的音量更接近，减少切歌时的忽大忽小。不改写音乐文件。",
			"讓不同歌曲的音量更接近，減少切歌時的忽大忽小。不改寫音樂檔案。",
			"Keeps volume consistent across tracks and reduces sudden jumps without modifying audio files.",
			"Uniformise le volume entre les morceaux sans modifier les fichiers audio.",
			"Выравнивает громкость разных треков без изменения исходных файлов.",
			"Iguala el volumen entre canciones sin modificar los archivos de audio.",
			"曲ごとの音量差を抑え、再生切り替え時の急な大小を防ぎます。音楽ファイルは書き換えません。",
			"곡 간 음량 차이를 줄여 트랙 전환 시 급격한 볼륨 변화를 방지합니다. 음악 파일은 수정하지 않습니다.");
		Add("综合响度", "綜合響度", "Integrated", "Sonie intégrée", "Интегральная", "Integrada", "統合ラウドネス", "통합 라우드니스");
		Add("日常聆听 · 推荐", "日常聆聽 · 推薦", "Daily · Recommended", "Quotidien · Recommandé", "Повседневный · Реком.", "Diario · Recomendado", "日常リスニング · 推奨", "일상 청취 · 권장");
		Add("安静", "安靜", "Quiet", "Calme", "Тихий", "Suave", "静か", "조용하게");
		Add("自定义目标", "自訂目標", "Custom Target", "Cible personnalisée", "Своя цель", "Objetivo personalizado", "カスタム目標", "사용자 지정 목표");
		Add("模式", "模式", "Mode", "Mode", "Режим", "Modo", "モード", "모드");
		Add("自动", "自動", "Auto", "Auto", "Авто", "Auto", "自動", "자동");
		Add("连续播放同一专辑用专辑增益；混合播放用单曲增益。",
			"連續播放同一專輯用專輯增益；混合播放用單曲增益。",
			"Uses Album gain for consecutive album tracks; Track gain for mixed playlists.",
			"Gain d'album pour un album complet ; gain de piste en lecture mixte.",
			"Усиление альбома при подряд идущих треках альбома; трека — в миксе.",
			"Usa ganancia de álbum en álbumes seguidos y de pista en listas mixtas.",
			"同一アルバムの連続再生時はアルバムゲイン、シャッフル等ではトラックゲインを使用。",
			"같은 앨범 연속 재생 시 앨범 게인, 혼합 재생 시 트랙 게인을 사용합니다.");
		Add("单曲", "單曲", "Track", "Piste", "Трек", "Pista", "トラック", "트랙");
		Add("适合随机播放，让每首歌的音量更接近。", "適合隨機播放，讓每首歌的音量更接近。", "Ideal for shuffle; matches loudness per track.", "Idéal en aléatoire ; égalise chaque piste.", "Для случайного порядка; выравнивает каждый трек.", "Ideal para aleatorio; iguala cada canción.", "シャッフル再生に最適。曲ごとに音量を揃えます。", "셔플 재생에 적합하며 각 곡의 음량을 비슷하게 맞춥니다.");
		Add("专辑", "專輯", "Album", "Album", "Альбом", "Álbum", "アルバム", "앨범");
		Add("适合整张专辑，保留曲目之间原有的强弱。", "適合整張專輯，保留曲目之間原有的強弱。", "Ideal for full albums; preserves intended track-to-track dynamics.", "Idéal pour un album ; préserve les écarts d'origine.", "Для целых альбомов; сохраняет задуманную динамику.", "Para álbumes completos; preserva la dinámica original.", "アルバム通しての再生に最適。曲間の強弱バランスを保ちます。", "앨범 전체 감상에 적합하며 트랙 간 원래 강약 차이를 유지합니다.");
		Add("前级增益", "前級增益", "Preamp", "Préampli", "Предусиление", "Preamplificador", "プリアンプゲイン", "프리앰프 게인");
		Add("当前状态", "目前狀態", "Current Status", "État actuel", "Текущее состояние", "Estado actual", "現在の状態", "현재 상태");
		Add("刷新", "重新整理", "Refresh", "Actualiser", "Обновить", "Actualizar", "更新", "새로고침");
		Add("当前应用  {0:+0.0;-0.0;0.0} dB", "目前套用  {0:+0.0;-0.0;0.0} dB", "Applied  {0:+0.0;-0.0;0.0} dB", "Appliqué  {0:+0.0;-0.0;0.0} dB", "Применено  {0:+0.0;-0.0;0.0} дБ", "Aplicado  {0:+0.0;-0.0;0.0} dB", "適用中  {0:+0.0;-0.0;0.0} dB", "현재 적용  {0:+0.0;-0.0;0.0} dB");
		Add("当前应用  --", "目前套用  --", "Applied  --", "Appliqué  --", "Применено  --", "Aplicado  --", "適用中  --", "현재 적용  --");
		Add("音量均衡已生效。系统将自动按目标响度调节各曲目播放增益，保障听感一致。",
			"音量均衡已生效。系統將自動依目標響度調節各曲目播放增益，保障聽感一致。",
			"Volume equalization is active. Playback gain is automatically adjusted to your target loudness.",
			"L'égalisation est active. Le gain est ajusté automatiquement selon la sonie cible.",
			"Выравнивание активно. Усиление автоматически подстраивается под целевую громкость.",
			"Nivelación activa. La ganancia se ajusta automáticamente a la sonoridad objetivo.",
			"音量ノーマライズが有効です。目標ラウドネスに合わせて各曲のゲインを自動調整します。",
			"음량 균일화가 적용 중입니다. 목표 라우드니스에 맞춰 각 곡의 재생 게인을 자동 조절합니다.");
		Add("请先补齐曲库响度。分析结果会保存在曲库中，下次播放直接使用。",
			"請先補齊曲庫響度。分析結果會儲存在曲庫中，下次播放直接使用。",
			"Scan library loudness first. Results are saved in your library for instant use next time.",
			"Analysez d'abord la bibliothèque. Les résultats sont enregistrés pour les écoutes suivantes.",
			"Сначала проанализируйте библиотеку. Результаты сохраняются для последующих воспроизведений.",
			"Analiza primero la biblioteca. Los resultados se guardan para futuras reproducciones.",
			"先にライブラリのラウドネスを解析してください。結果は保存され次回から即利用できます。",
			"먼저 라이브러리 라우드니스를 분석하세요. 분석 결과는 라이브러리에 저장되어 다음 재생 시 바로 사용됩니다.");
		Add("高级设置", "進階設定", "Advanced Settings", "Paramètres avancés", "Дополнительные настройки", "Ajustes avanzados", "詳細設定", "고급 설정");
		Add("选用增益", "選用增益", "Selected Gain", "Gain choisi", "Выбранное усиление", "Ganancia elegida", "選択ゲイン", "선택된 게인");
		Add("音频峰值", "音訊峰值", "Audio Peak", "Crête audio", "Пик аудио", "Pico de audio", "オーディオピーク", "오디오 피크");
		Add("曲目增益", "曲目增益", "Track Gain", "Gain piste", "Усиление трека", "Ganancia pista", "トラックゲイン", "트랙 게인");
		Add("专辑增益", "專輯增益", "Album Gain", "Gain album", "Усиление альбома", "Ganancia álbum", "アルバムゲイン", "앨범 게인");
		Add("数据来源", "資料來源", "Data Source", "Source", "Источник", "Fuente", "データソース", "데이터 출처");
		Add("当前模式", "目前模式", "Active Mode", "Mode actif", "Текущий режим", "Modo actual", "現在のモード", "현재 모드");
		Add("防削波限幅", "防削波限幅", "Clip Limiting", "Limiteur d'écrêtage", "Защита от клиппинга", "Límite de recorte", "クリッピング制限", "클리핑 제한");
		Add("响度未知时", "響度未知時", "When Loudness Unknown", "Si sonie inconnue", "Если громкость неизвестна", "Si se desconoce sonoridad", "ラウドネス不明時", "라우드니스 미확인 시");
		Add("默认衰减 5 dB。0 dB 关闭保护；前置增益不作用于未知响度。",
			"預設衰減 5 dB。0 dB 關閉保護；前置增益不作用於未知響度。",
			"Defaults to -5 dB attenuation. Set 0 dB to disable; preamp does not apply to unknown tracks.",
			"Atténuation par défaut de 5 dB (0 dB pour désactiver) ; le préampli ne s'applique pas.",
			"По умолчанию ослабление 5 дБ (0 дБ отключает); предусиление не применяется.",
			"Atenuación por defecto de 5 dB (0 dB desactiva); el preamplificador no se aplica.",
			"デフォルト -5 dB 減衰。0 dB で保護オフ；不明な曲にはプリアンプは適用されません。",
			"기본값 5 dB 감쇠. 0 dB로 보호 끄기; 알 수 없는 곡에는 프리앰프가 적용되지 않습니다.");
		Add("防爆音 / 防削波保护", "防爆音 / 防削波保護", "Anti-Clipping Protection", "Protection anti-écrêtage", "Защита от клиппинга", "Protección anticorte", "クリッピング防止保護", "클리핑 방지 보호");
		Add("当增益导致峰值超过 0 dBFS 时自动下调，避免削波失真。",
			"當增益導致峰值超過 0 dBFS 時自動下調，避免削波失真。",
			"Automatically attenuates gain if peak would exceed 0 dBFS to prevent clipping.",
			"Réduit automatiquement le gain si la crête dépasse 0 dBFS.",
			"Автоматически снижает усиление при риске превышения 0 dBFS.",
			"Reduce la ganancia automáticamente si el pico supera 0 dBFS.",
			"ピークが 0 dBFS を超える場合に自動でゲインを下げ、歪みを防ぎます。",
			"게인으로 인해 피크가 0 dBFS를 넘을 경우 자동으로 낮춰 클리핑 왜곡을 방지합니다.");
		Add("扫描后分析", "掃描後分析", "Analyze on Scan", "Analyser après scan", "Анализ после сканирования", "Analizar al escanear", "スキャン後に解析", "스캔 후 분석");
		Add("开启真峰值扫描 (True Peak)", "開啟真峰值掃描 (True Peak)", "Enable True Peak Scanning", "Activer le scan True Peak", "Включить сканирование True Peak", "Activar escaneo True Peak", "トゥルーピークスキャンを有効化", "트루 피크 스캔 활성화");
		Add("响度分析协议", "響度分析協定", "Loudness Standard", "Norme d'analyse", "Протокол анализа", "Protocolo de análisis", "ラウドネス解析規格", "라우드니스 분석 규격");
		Add("恢复推荐设置", "恢復推薦設定", "Restore Recommended", "Rétablir recommandés", "Сбросить к рекомендуемым", "Restaurar recomendados", "推奨設定に戻す", "권장 설정 복원");
		Add("自动 (单曲/专辑)", "自動 (單曲/專輯)", "Auto (Track/Album)", "Auto (Piste/Album)", "Авто (Трек/Альбом)", "Auto (Pista/Álbum)", "自動 (トラック/アルバム)", "자동 (트랙/앨범)");
		Add("单曲 (Track)", "單曲 (Track)", "Track", "Piste (Track)", "Трек (Track)", "Pista (Track)", "トラック (Track)", "트랙 (Track)");
		Add("专辑 (Album)", "專輯 (Album)", "Album", "Album", "Альбом (Album)", "Álbum (Album)", "アルバム (Album)", "앨범 (Album)");
		Add("已限幅", "已限幅", "Limited", "Limité", "Ограничено", "Limitado", "制限あり", "제한됨");
		Add("未限幅", "未限幅", "Not Limited", "Non limité", "Без ограничений", "Sin límite", "制限なし", "제한 안 됨");
		Add("曲库已实测 100% 音频文件。所有曲目已具备 ITU-R BS.1770-4 综合响度与真峰值数据。",
			"曲庫已實測 100% 音訊檔案。所有曲目已具備 ITU-R BS.1770-4 綜合響度與真峰值資料。",
			"100% of library audio files measured. All tracks have ITU-R BS.1770-4 integrated loudness and true peak data.",
			"100 % de la bibliothèque mesurée selon ITU-R BS.1770-4 (sonie intégrée et crête réelle).",
			"Измерено 100% файлов библиотеки. Все треки имеют данные ITU-R BS.1770-4 и True Peak.",
			"100% de la biblioteca medida con datos ITU-R BS.1770-4 y True Peak.",
			"ライブラリ内の 100% の音声ファイルを測定済みです（ITU-R BS.1770-4 統合ラウドネス・トゥルーピーク完備）。",
			"라이브러리 오디오 파일 100% 측정 완료. 모든 트랙에 ITU-R BS.1770-4 통합 라우드니스 및 트루 피크 데이터가 있습니다.");
		Add("分析协议：", "分析協定：", "Standard:", "Norme :", "Протокол:", "Protocolo:", "解析規格：", "분석 규격:");
		Add("参考目标响度：", "參考目標響度：", "Target Loudness:", "Sonie cible :", "Целевая громкость:", "Sonoridad objetivo:", "基準目標ラウドネス：", "기준 목표 라우드니스:");
		Add("综合响度范围 (LRA)：", "綜合響度範圍 (LRA)：", "Loudness Range (LRA):", "Plage dynamique (LRA) :", "Диапазон (LRA):", "Rango (LRA):", "ラウドネスレンジ (LRA)：", "라우드니스 범위 (LRA):");
		Add("True Peak 过采样：", "True Peak 過取樣：", "True Peak Oversampling:", "Suréchantillonnage True Peak :", "Передискр. True Peak:", "Sobremuestreo True Peak:", "True Peak オーバーサンプリング：", "True Peak 오버샘플링:");
		Add("削波保护门限：", "削波保護門檻：", "Clipping Ceiling:", "Seuil de protection :", "Порог клиппинга:", "Límite de recorte:", "クリッピング保護しきい値：", "클리핑 보호 한계:");
		Add("曲库响度分析数据", "曲庫響度分析資料", "Library Loudness Data", "Données de sonie", "Данные громкости библиотеки", "Datos de sonoridad", "ライブラリラウドネスデータ", "라이브러리 라우드니스 데이터");
		Add("确定", "確定", "OK", "OK", "ОК", "Aceptar", "OK", "확인");
		Add("测量 LUFS", "測量 LUFS", "Measured LUFS", "LUFS mesuré", "Измерено LUFS", "LUFS medido", "実測 LUFS", "측정 LUFS");

		// VST3 Rack
		Add("VST3 机架 / 插件管理器", "VST3 機架 / 外掛程式管理器", "VST3 Rack / Plugin Manager", "Rack VST3 / Gestionnaire", "Стойка VST3 / Менеджер", "Rack VST3 / Gestor de plugins", "VST3 ラック / プラグイン管理", "VST3 랙 / 플러그인 관리자");
		Add("Steinberg VST3 64位原生宿主 · 支持实时音频流宿主渲染与原生插件 GUI 窗口交互",
			"Steinberg VST3 64 位元原生宿主 · 支援即時音訊流宿主算圖與原生外掛 GUI 視窗互動",
			"Steinberg VST3 64-bit native host · Real-time audio processing & native plugin GUI windows",
			"Hôte natif Steinberg VST3 64 bits · Traitement temps réel et fenêtres GUI natives",
			"Нативный 64-бит хост Steinberg VST3 · Обработка в реальном времени и нативные окна GUI",
			"Host nativo Steinberg VST3 64 bits · Audio en tiempo real y ventanas GUI nativas",
			"Steinberg VST3 64bit ネイティブホスト · リアルタイム音声処理＆ネイティブプラグイン GUI 対応",
			"Steinberg VST3 64비트 네이티브 호스트 · 실시간 오디오 처리 및 네이티브 플러그인 GUI 창 지원");
		Add("🔍 扫描目录", "🔍 掃描目錄", "🔍 Scan Folders", "🔍 Scanner les dossiers", "🔍 Сканировать папки", "🔍 Escanear carpetas", "🔍 フォルダをスキャン", "🔍 폴더 스캔");
		Add("➕ 加载 .vst3 文件", "➕ 載入 .vst3 檔案", "➕ Load .vst3 File", "➕ Charger un .vst3", "➕ Загрузить .vst3", "➕ Cargar archivo .vst3", "➕ .vst3 を読み込む", "➕ .vst3 파일 불러오기");
		Add("实时 VST3 宿主信号链路 (Active VST3 Signal Chain)",
			"即時 VST3 宿主訊號鏈路 (Active VST3 Signal Chain)",
			"Active VST3 Signal Chain",
			"Chaîne de signal VST3 active",
			"Активная цепь сигнала VST3",
			"Cadena de señal VST3 activa",
			"アクティブ VST3 シグナルチェーン",
			"실시간 VST3 호스트 신호 체인 (Active VST3 Signal Chain)");
		Add("宿主就绪", "宿主就緒", "Host Ready", "Hôte prêt", "Хост готов", "Host listo", "ホスト準備完了", "호스트 준비됨");
		Add("音频解码输入", "音訊解碼輸入", "Decoded Audio In", "Entrée audio décodée", "Вход декодированного аудио", "Entrada de audio decodificado", "デコード済み音声入力", "오디오 디코딩 입력");
		Add("FurinaPlayer DSP 前级链路", "FurinaPlayer DSP 前級鏈路", "FurinaPlayer DSP Pre-Chain", "Pré-chaîne DSP FurinaPlayer", "Пре-цепь DSP FurinaPlayer", "Pre-cadena DSP FurinaPlayer", "FurinaPlayer DSP 前段チェーン", "FurinaPlayer DSP 전단 체인");
		Add("EQ / 压缩 / 空间处理", "EQ / 壓縮 / 空間處理", "EQ / Dynamics / Spatial", "EQ / Compresseur / Spatial", "EQ / Компрессор / Пространство", "EQ / Compresor / Espacial", "EQ / コンプ / 空間処理", "EQ / 컴프레서 / 공간 처리");
		Add("VST3 原生宿主插槽", "VST3 原生宿主插槽", "VST3 Native Host Slot", "Slot hôte natif VST3", "Нативный слот VST3", "Ranura host nativa VST3", "VST3 ネイティブホストスロット", "VST3 네이티브 호스트 슬롯");
		Add("Active Slot (待命)", "Active Slot (待命)", "Active Slot (Standby)", "Active Slot (En veille)", "Active Slot (Ожидание)", "Active Slot (En espera)", "Active Slot (待機中)", "Active Slot (대기)");
		Add("原生 GUI 编辑器", "原生 GUI 編輯器", "Native GUI Editor", "Éditeur GUI natif", "Нативный GUI редактор", "Editor GUI nativo", "ネイティブ GUI エディタ", "네이티브 GUI 편집기");
		Add("IPlugView 窗口", "IPlugView 視窗", "IPlugView Window", "Fenêtre IPlugView", "Окно IPlugView", "Ventana IPlugView", "IPlugView ウィンドウ", "IPlugView 창");
		Add("安全限幅输出", "安全限幅輸出", "Safe Limiter Out", "Sortie limiteur de sécurité", "Выход с лимитером", "Salida con limitador", "安全リミッター出力", "안전 리미터 출력");
		Add("防削波直通音频设备", "防削波直通音訊裝置", "Clip-safe direct to device", "Vers périphérique sans écrêtage", "На устройство без клиппинга", "Directo al dispositivo sin recorte", "クリップ保護付きデバイス出力", "클리핑 방지 후 오디오 장치 출력");
		Add("当前挂载插件：", "目前掛載外掛：", "Active Plugin:", "Plugin actif :", "Активный плагин:", "Plugin activo:", "現在のプラグイン：", "현재 장착된 플러그인:");
		Add("未启用插件 (直通模式)", "未啟用外掛 (直通模式)", "No Plugin Active (Bypass)", "Aucun plugin actif (Direct)", "Нет активного плагина (Байпас)", "Sin plugin activo (Directo)", "プラグイン未有効 (バイパス)", "플러그인 미사용 (바이패스 모드)");
		Add("待命 (直通)", "待命 (直通)", "Standby (Bypass)", "En veille (Direct)", "Ожидание (Байпас)", "En espera (Directo)", "待機中 (バイパス)", "대기 (바이패스)");
		Add("厂商 (Vendor)", "廠商 (Vendor)", "Vendor", "Éditeur (Vendor)", "Издатель (Vendor)", "Fabricante (Vendor)", "ベンダー (Vendor)", "제조사 (Vendor)");
		Add("版本 (Version)", "版本 (Version)", "Version", "Version", "Версия (Version)", "Versión (Version)", "バージョン (Version)", "버전 (Version)");
		Add("宿主状态 (Host)", "宿主狀態 (Host)", "Host Status", "État hôte (Host)", "Статус хоста (Host)", "Estado del host (Host)", "ホスト状態 (Host)", "호스트 상태 (Host)");
		Add("采样率与声道", "取樣率與聲道", "Sample Rate & Channels", "Fréquence et canaux", "Частота и каналы", "Frecuencia y canales", "サンプルレートとチャンネル", "샘플레이트 및 채널");
		Add("插件路径：可在下方机架列表中启用任意 VST3 插件，或直接点击“🎛️ 界面”一键挂载并打开原生窗口。",
			"外掛路徑：可在下方機架清單中啟用任意 VST3 外掛，或直接點擊「🎛️ 介面」一鍵掛載並開啟原生視窗。",
			"Plugin path: Enable any VST3 plugin below, or click \"🎛️ UI\" to mount and open its native window.",
			"Chemin : activez un plugin VST3 ci-dessous ou cliquez sur « 🎛️ Interface » pour ouvrir sa fenêtre native.",
			"Путь: включите любой VST3-плагин ниже или нажмите «🎛️ Интерфейс» для открытия нативного окна.",
			"Ruta: activa cualquier plugin VST3 abajo o pulsa «🎛️ Interfaz» para abrir su ventana nativa.",
			"プラグインパス：下のラックから VST3 プラグインを有効化するか、「🎛️ 画面」でネイティブウィンドウを開けます。",
			"플러그인 경로: 아래 랙 목록에서 VST3 플러그인을 활성화하거나 '🎛️ 창'을 클릭해 네이티브 창을 여세요.");
		Add("插件路径：{0}", "外掛路徑：{0}", "Plugin path: {0}", "Chemin : {0}", "Путь плагина: {0}", "Ruta del plugin: {0}", "プラグインパス：{0}", "플러그인 경로: {0}");
		Add("🎛️ 打开选中/活动插件原生界面", "🎛️ 開啟選中/活動外掛原生介面", "🎛️ Open Active Plugin UI", "🎛️ Ouvrir l'interface native", "🎛️ Открыть окно плагина", "🎛️ Abrir interfaz nativa", "🎛️ プラグインネイティブ画面を開く", "🎛️ 활성 플러그인 네이티브 창 열기");
		Add("⏸ 旁通当前插件", "⏸ 旁通目前外掛", "⏸ Bypass Active Plugin", "⏸ Contourner le plugin", "⏸ Байпас плагина", "⏸ Bypass del plugin", "⏸ 現在のプラグインをバイパス", "⏸ 현재 플러그인 바이패스");
		Add("▶ 恢复插件处理", "▶ 恢復外掛處理", "▶ Resume Plugin", "▶ Reprendre le plugin", "▶ Возобновить плагин", "▶ Reanudar plugin", "▶ プラグイン処理を再開", "▶ 플러그인 처리 재개");
		Add("⏹ 全部停用 (卸载宿主)", "⏹ 全部停用 (卸載宿主)", "⏹ Disable All (Unload Host)", "⏹ Tout désactiver (Décharger)", "⏹ Отключить все (Выгрузить)", "⏹ Desactivar todo (Descargar)", "⏹ すべて無効化 (ホスト解放)", "⏹ 모두 비활성화 (호스트 언로드)");
		Add("扫描目录管理", "掃描目錄管理", "Scan Folders", "Dossiers de scan", "Папки сканирования", "Carpetas de escaneo", "スキャンフォルダ管理", "스캔 폴더 관리");
		Add("管理 VST3 插件搜索目录（无高度截断）", "管理 VST3 外掛搜尋目錄（無高度截斷）", "Manage VST3 plugin search directories", "Gérer les dossiers de recherche VST3", "Управление папками поиска VST3", "Gestionar carpetas de búsqueda VST3", "VST3 プラグイン検索フォルダを管理", "VST3 플러그인 검색 폴더 관리");
		Add("0 个目录", "0 個目錄", "0 folders", "0 dossier", "0 папок", "0 carpetas", "0 フォルダ", "0개 폴더");
		Add("{0} 个目录", "{0} 個目錄", "{0} folders", "{0} dossiers", "Папок: {0}", "{0} carpetas", "{0} フォルダ", "{0}개 폴더");
		Add("⚡ 立即扫描全部目录", "⚡ 立即掃描全部目錄", "⚡ Scan All Folders Now", "⚡ Scanner tout maintenant", "⚡ Сканировать все папки", "⚡ Escanear todo ahora", "⚡ すべてのフォルダをスキャン", "⚡ 모든 폴더 즉시 스캔");
		Add("📁 添加扫描目录", "📁 新增掃描目錄", "📁 Add Scan Folder", "📁 Ajouter un dossier", "📁 Добавить папку", "📁 Añadir carpeta", "📁 フォルダを追加", "📁 스캔 폴더 추가");
		Add("恢复默认目录", "恢復預設目錄", "Restore Defaults", "Dossiers par défaut", "Папки по умолчанию", "Restaurar carpetas", "デフォルトに戻す", "기본 폴더 복원");
		Add("搜索插件名称、厂商 (如 Insight, Melodyne, FabFilter, iZotope)...",
			"搜尋外掛名稱、廠商 (如 Insight, Melodyne, FabFilter, iZotope)...",
			"Search plugin name or vendor (e.g. Insight, Melodyne, FabFilter, iZotope)...",
			"Rechercher un plugin ou éditeur (ex. Insight, FabFilter, iZotope)...",
			"Поиск по названию или автору (Insight, FabFilter, iZotope)...",
			"Buscar plugin o fabricante (ej. Insight, FabFilter, iZotope)...",
			"プラグイン名・ベンダーを検索 (例: Insight, Melodyne, FabFilter, iZotope)...",
			"플러그인 이름, 제조사 검색 (예: Insight, Melodyne, FabFilter, iZotope)...");
		Add("全部插件 (0)", "全部外掛 (0)", "All Plugins (0)", "Tous (0)", "Все плагины (0)", "Todos (0)", "すべて (0)", "전체 플러그인 (0)");
		Add("全部插件 ({0})", "全部外掛 ({0})", "All Plugins ({0})", "Tous ({0})", "Все плагины ({0})", "Todos ({0})", "すべて ({0})", "전체 플러그인 ({0})");
		Add("已启用 (0)", "已啟用 (0)", "Enabled (0)", "Activés (0)", "Включено (0)", "Activados (0)", "有効 (0)", "활성화됨 (0)");
		Add("已启用 ({0})", "已啟用 ({0})", "Enabled ({0})", "Activés ({0})", "Включено ({0})", "Activados ({0})", "有効 ({0})", "활성화됨 ({0})");
		Add("共发现 0 个 VST3 插件", "共發現 0 個 VST3 外掛", "0 VST3 plugins found", "0 plugin VST3 trouvé", "Найдено 0 плагинов VST3", "0 plugins VST3 encontrados", "0 個の VST3 プラグインが見つかりました", "총 0개의 VST3 플러그인 발견");
		Add("共发现 {0} 个 VST3 插件", "共發現 {0} 個 VST3 外掛", "{0} VST3 plugins found", "{0} plugins VST3 trouvés", "Найдено плагинов VST3: {0}", "{0} plugins VST3 encontrados", "{0} 個の VST3 プラグインが見つかりました", "총 {0}개의 VST3 플러그인 발견");
		Add("{0} (已旁通)", "{0} (已旁通)", "{0} (Bypassed)", "{0} (Contourné)", "{0} (Байпас)", "{0} (Bypass)", "{0} (バイパス)", "{0} (바이패스됨)");
		Add("Active Slot (直通待命)", "Active Slot (直通待命)", "Active Slot (Bypass Standby)", "Active Slot (En veille)", "Active Slot (Байпас)", "Active Slot (En espera)", "Active Slot (バイパス待機)", "Active Slot (바이패스 대기)");
		Add("原生窗口已打开 (Active)", "原生視窗已開啟 (Active)", "Native Window Open (Active)", "Fenêtre native ouverte (Active)", "Нативное окно открыто (Active)", "Ventana nativa abierta (Active)", "ネイティブウィンドウ表示中 (Active)", "네이티브 창 열림 (Active)");
		Add("点击 [🎛️ 界面] 随时唤起", "點擊 [🎛️ 介面] 隨時喚起", "Click [🎛️ UI] anytime to open", "Cliquez sur [🎛️ Interface] pour ouvrir", "Нажмите [🎛️ Окно] чтобы открыть", "Pulsa [🎛️ Interfaz] para abrir", "[🎛️ 画面] でいつでも開けます", "[🎛️ 창]을 눌러 언제든 열 수 있습니다");
		Add("实时运行中", "即時運行中", "Running Live", "Actif en direct", "Работает", "En ejecución", "リアルタイム動作中", "실시간 실행 중");
		Add("已旁通 (Bypass)", "已旁通 (Bypass)", "Bypassed", "Contourné (Bypass)", "Байпас (Bypass)", "En bypass (Bypass)", "バイパス中 (Bypass)", "바이패스됨 (Bypass)");
		Add("原生宿主已挂载 (Native Active)", "原生宿主已掛載 (Native Active)", "Native Host Mounted (Active)", "Hôte natif monté (Active)", "Нативный хост активен (Native Active)", "Host nativo montado (Active)", "ネイティブホスト接続済み (Native Active)", "네이티브 호스트 장착됨 (Native Active)");
		Add("暂未配置扫描目录。可点击“恢复默认目录”或“📁 添加扫描目录”。",
			"暫未配置掃描目錄。可點擊「恢復預設目錄」或「📁 新增掃描目錄」。",
			"No scan folders configured. Click \"Restore Defaults\" or \"📁 Add Scan Folder\".",
			"Aucun dossier configuré. Cliquez sur « Dossiers par défaut » ou « 📁 Ajouter un dossier ».",
			"Папки не настроены. Нажмите «Папки по умолчанию» или «📁 Добавить папку».",
			"Sin carpetas configuradas. Pulsa «Restaurar carpetas» o «📁 Añadir carpeta».",
			"スキャンフォルダが未設定です。「デフォルトに戻す」または「📁 フォルダを追加」を押してください。",
			"스캔 폴더가 설정되지 않았습니다. '기본 폴더 복원' 또는 '📁 스캔 폴더 추가'를 클릭하세요.");
		Add("打开文件夹", "開啟資料夾", "Open Folder", "Ouvrir le dossier", "Открыть папку", "Abrir carpeta", "フォルダを開く", "폴더 열기");
		Add("该目录当前不存在：{0}", "該目錄目前不存在：{0}", "Directory does not exist: {0}", "Le dossier n'existe pas : {0}", "Папка не существует: {0}", "La carpeta no existe: {0}", "フォルダが存在しません：{0}", "해당 폴더가 존재하지 않습니다: {0}");
		Add("移除", "移除", "Remove", "Retirer", "Удалить", "Quitar", "削除", "제거");
		Add("尚未发现任何 VST3 插件", "尚未發現任何 VST3 外掛", "No VST3 plugins found yet", "Aucun plugin VST3 trouvé", "Плагины VST3 пока не найдены", "No se encontraron plugins VST3", "VST3 プラグインがまだ見つかっていません", "아직 발견된 VST3 플러그인이 없습니다");
		Add("没有符合当前筛选或搜索条件的插件", "沒有符合目前篩選或搜尋條件的外掛", "No plugins match current filter or search", "Aucun plugin ne correspond à votre recherche", "Нет плагинов по текущему фильтру", "Ningún plugin coincide con la búsqueda", "条件に一致するプラグインがありません", "현재 필터 또는 검색 조건에 맞는 플러그인이 없습니다");
		Add("点击左侧“⚡ 立即扫描全部目录”自动发现系统中的 Steinberg VST3 插件，或点击顶部“➕ 加载 .vst3 文件”直接载入。",
			"點擊左側「⚡ 立即掃描全部目錄」自動探索系統中的 Steinberg VST3 外掛，或點擊頂部「➕ 載入 .vst3 檔案」直接載入。",
			"Click \"⚡ Scan All Folders Now\" on the left to discover Steinberg VST3 plugins, or click \"➕ Load .vst3 File\" above.",
			"Cliquez sur « ⚡ Scanner tout maintenant » à gauche ou sur « ➕ Charger un .vst3 » en haut.",
			"Нажмите «⚡ Сканировать все папки» слева или «➕ Загрузить .vst3» вверху.",
			"Pulsa «⚡ Escanear todo ahora» a la izquierda o «➕ Cargar archivo .vst3» arriba.",
			"左の「⚡ すべてのフォルダをスキャン」で自動検出するか、上の「➕ .vst3 を読み込む」で直接読み込みます。",
			"왼쪽의 '⚡ 모든 폴더 즉시 스캔'을 눌러 VST3 플러그인을 찾거나 상단의 '➕ .vst3 파일 불러오기'를 클릭하세요.");
		Add("请尝试清空搜索关键词或切换回“全部插件”视图。",
			"請嘗試清空搜尋關鍵字或切換回「全部外掛」檢視。",
			"Try clearing the search box or switching back to \"All Plugins\".",
			"Essayez d'effacer la recherche ou de revenir à « Tous ».",
			"Очистите строку поиска или переключитесь на «Все плагины».",
			"Prueba a limpiar la búsqueda o volver a «Todos».",
			"検索キーワードを消去するか「すべて」表示に切り替えてください。",
			"검색어를 지우거나 '전체 플러그인' 보기로 전환해 보세요.");
		Add("处理中 (Active)", "處理中 (Active)", "Processing (Active)", "Traitement (Active)", "Обработка (Active)", "Procesando (Active)", "処理中 (Active)", "처리 중 (Active)");
		Add("已启用但旁通 (Bypassed)", "已啟用但旁通 (Bypassed)", "Enabled but Bypassed", "Activé mais contourné", "Включён, но в байпасе", "Activado pero en bypass", "有効 (バイパス中)", "활성화되었으나 바이패스됨");
		Add("运行中 · 界面已开", "運行中 · 介面已開", "Running · UI Open", "Actif · Interface ouverte", "Работает · Окно открыто", "Activo · Interfaz abierta", "動作中 · 画面表示", "실행 중 · 창 열림");
		Add("运行中", "運行中", "Running", "Actif", "Работает", "Activo", "動作中", "실행 중");
		Add("已旁通", "已旁通", "Bypassed", "Contourné", "Байпас", "Bypass", "バイパス", "바이패스");
		Add("● 已启用", "● 已啟用", "● Enabled", "● Activé", "● Включён", "● Activado", "● 有効", "● 활성화됨");
		Add("○ 启用", "○ 啟用", "○ Enable", "○ Activer", "○ Включить", "○ Activar", "○ 有効化", "○ 활성화");
		Add("旁通", "旁通", "Bypass", "Bypass", "Байпас", "Bypass", "バイパス", "바이패스");
		Add("已旁通插件：{0}", "已旁通外掛：{0}", "Bypassed plugin: {0}", "Plugin contourné : {0}", "Байпас плагина: {0}", "Bypass del plugin: {0}", "プラグインをバイパス：{0}", "플러그인 바이패스됨: {0}");
		Add("已恢复插件处理：{0}", "已恢復外掛處理：{0}", "Resumed plugin: {0}", "Plugin repris : {0}", "Возобновлён плагин: {0}", "Plugin reanudado: {0}", "プラグイン処理を再開：{0}", "플러그인 처리 재개됨: {0}");
		Add("🎛️ 界面", "🎛️ 介面", "🎛️ UI", "🎛️ Interface", "🎛️ Окно", "🎛️ Interfaz", "🎛️ 画面", "🎛️ 창");
		Add("已启用 VST3 插件：{0} ({1})", "已啟用 VST3 外掛：{0} ({1})", "Enabled VST3 plugin: {0} ({1})", "Plugin VST3 activé : {0} ({1})", "Включён VST3 плагин: {0} ({1})", "Plugin VST3 activado: {0} ({1})", "VST3 プラグインを有効化：{0} ({1})", "VST3 플러그인 활성화됨: {0} ({1})");
		Add("已停用 VST3 插件：{0}", "已停用 VST3 外掛：{0}", "Disabled VST3 plugin: {0}", "Plugin VST3 désactivé : {0}", "Отключён VST3 плагин: {0}", "Plugin VST3 desactivado: {0}", "VST3 プラグインを無効化：{0}", "VST3 플러그인 비활성화됨: {0}");
		Add("打开插件界面失败：{0}", "開啟外掛介面失敗：{0}", "Failed to open plugin UI: {0}", "Échec d'ouverture de l'interface : {0}", "Не удалось открыть окно плагина: {0}", "Error al abrir interfaz: {0}", "プラグイン画面を開けませんでした：{0}", "플러그인 창 열기 실패: {0}");
		Add("已打开插件原生界面：{0}，实时处理当前音频流", "已開啟外掛原生介面：{0}，即時處理目前音訊流", "Opened native UI for {0}, processing audio live", "Interface native ouverte pour {0}, traitement en direct", "Открыто окно {0}, обработка в реальном времени", "Interfaz nativa abierta para {0}, procesando en vivo", "{0} のネイティブ画面を開きました（リアルタイム処理中）", "{0} 네이티브 창을 열었습니다(실시간 오디오 처리 중)");
		Add("打开插件界面异常：{0}", "開啟外掛介面異常：{0}", "Error opening plugin UI: {0}", "Erreur d'ouverture de l'interface : {0}", "Ошибка открытия окна плагина: {0}", "Excepción al abrir interfaz: {0}", "プラグイン画面を開く際にエラーが発生しました：{0}", "플러그인 창 열기 오류: {0}");
		Add("当前列表中暂无可用插件，请先扫描目录或加载 .vst3 文件",
			"目前清單中暫無可用外掛，請先掃描目錄或載入 .vst3 檔案",
			"No plugins in list; scan folders or load a .vst3 file first",
			"Aucun plugin dans la liste ; scannez ou chargez un .vst3",
			"Нет плагинов в списке; сначала просканируйте папки или загрузите .vst3",
			"Sin plugins en la lista; escanea carpetas o carga un .vst3",
			"利用可能なプラグインがありません。フォルダをスキャンするか .vst3 を読み込んでください",
			"목록에 사용 가능한 플러그인이 없습니다. 먼저 폴더를 스캔하거나 .vst3 파일을 불러오세요");
		Add("当前没有已启用的插件可供旁通", "目前沒有已啟用的外掛可供旁通", "No active plugin to bypass", "Aucun plugin actif à contourner", "Нет активного плагина для байпаса", "No hay plugin activo para bypass", "バイパスできる有効なプラグインがありません", "바이패스할 활성 플러그인이 없습니다");
		Add("已旁通当前插件：{0}", "已旁通目前外掛：{0}", "Bypassed active plugin: {0}", "Plugin actif contourné : {0}", "Байпас текущего плагина: {0}", "Bypass del plugin actual: {0}", "現在のプラグインをバイパス：{0}", "현재 플러그인 바이패스됨: {0}");
		Add("已恢复当前插件处理：{0}", "已恢復目前外掛處理：{0}", "Resumed active plugin: {0}", "Plugin actif repris : {0}", "Возобновлён текущий плагин: {0}", "Plugin actual reanudado: {0}", "現在のプラグイン処理を再開：{0}", "현재 플러그인 처리 재개됨: {0}");
		Add("已全部停用并卸载 VST3 原生宿主，音频恢复直通",
			"已全部停用並卸載 VST3 原生宿主，音訊恢復直通",
			"Disabled all plugins and unloaded VST3 native host; audio bypassed",
			"Tous les plugins désactivés et hôte VST3 déchargé ; audio direct",
			"Все плагины отключены, нативный хост VST3 выгружен; прямой звук",
			"Todos los plugins desactivados y host VST3 descargado; audio directo",
			"すべてのプラグインを無効化し VST3 ホストを解放しました（バイパス復帰）",
			"모든 플러그인을 비활성화하고 VST3 네이티브 호스트를 언로드했습니다(바이패스 복귀)");
		Add("添加目录失败：{0}", "新增目錄失敗：{0}", "Failed to add folder: {0}", "Échec d'ajout du dossier : {0}", "Не удалось добавить папку: {0}", "Error al añadir carpeta: {0}", "フォルダの追加に失敗：{0}", "폴더 추가 실패: {0}");
		Add("加载 .vst3 文件失败：{0}", "載入 .vst3 檔案失敗：{0}", "Failed to load .vst3 file: {0}", "Échec du chargement du .vst3 : {0}", "Не удалось загрузить .vst3: {0}", "Error al cargar .vst3: {0}", ".vst3 ファイルの読み込みに失敗：{0}", ".vst3 파일 불러오기 실패: {0}");
		Add("已启用 · {0}", "已啟用 · {0}", "Enabled · {0}", "Activé · {0}", "Включён · {0}", "Activado · {0}", "有効 · {0}", "활성화됨 · {0}");
		Add("已就绪 · {0} 个插件", "已就緒 · {0} 個外掛", "Ready · {0} plugins", "Prêt · {0} plugins", "Готово · {0} плаг.", "Listo · {0} plugins", "準備完了 · {0} プラグイン", "준비됨 · {0}개 플러그인");
		Add("原生插件宿主", "原生外掛宿主", "Native Plugin Host", "Hôte de plugins natif", "Нативный хост плагинов", "Host nativo de plugins", "ネイティブプラグインホスト", "네이티브 플러그인 호스트");

		// Oversampling, Dither, Neoverb Pro, VST3 Multi-Chain & Audio Effects
		Add("0 前振铃 · 极致起音", "0 前振鈴 · 極致起音", "0 Pre-Ringing · Pure Transient", "0 pré-écho · Attaque pure", "0 предзвона · Чистая атака", "0 pre-ringing · Ataque puro", "プリリンギング 0 · 極致のアタック", "프리 링잉 0 · 극한의 어택");
		Add("1 阶高通噪声整形：将极微弱抖动能量推向 15 kHz 以上人耳不敏感区。",
			"1 階高通噪聲整形：將極微弱抖動能量推向 15 kHz 以上人耳不敏感區。",
			"1st-order high-pass noise shaping: pushes ultra-low dither energy above 15 kHz where human hearing is less sensitive.",
			"Mise en forme passe-haut du 1er ordre : repousse l'énergie de dither au-dessus de 15 kHz, hors de la zone sensible.",
			"ВЧ-формирование шума 1-го порядка: сдвигает энергию дизеринга выше 15 кГц в малочувствительную для слуха область.",
			"Moldeado de ruido paso alto de 1.er orden: empuja la energía de dither por encima de 15 kHz, zona poco sensible al oído.",
			"1次ハイパスノイズシェーピング：極小のディザエネルギーを聴覚感度の低い 15 kHz 以上へ押し上げます。",
			"1차 하이패스 노이즈 셰이핑: 미세한 디더 에너지를 청각 민감도가 낮은 15 kHz 이상 대역으로 밀어냅니다.");
		Add("24-bit 标准三角分布抖动，彻底打散极微弱信号下的量化谐波失真。",
			"24-bit 標準三角分佈抖動，徹底打散極微弱訊號下的量化諧波失真。",
			"Standard 24-bit triangular PDF dither that decorrelates quantization harmonic distortion at ultra-low signal levels.",
			"Dither triangulaire standard 24-bit éliminant la distorsion harmonique de quantification aux très faibles niveaux.",
			"Стандартный 24-битный треугольный дизеринг (TPDF), устраняющий гармонические искажения квантования на малых уровнях.",
			"Dither triangular estándar de 24 bits que dispersa la distorsión armónica de cuantización en señales muy débiles.",
			"標準 24-bit 三角分布ディザ。微小信号時の量子化高調波歪みを完全に分散します。",
			"표준 24-bit 삼각 분포 디더로, 극소 신호에서의 양자화 고조파 왜곡을 완전히 분산시킵니다.");
		Add("32种实时音效", "32種即時音效", "32 Real-Time Effects", "32 effets en temps réel", "32 эффекта в реальном времени", "32 efectos en tiempo real", "32種のリアルタイムエフェクト", "32종 실시간 음향 효과");
		Add("44.1k 家族升到 176.4k，48k 家族升到 192k（4x 两级联 FIR）。",
			"44.1k 家族升到 176.4k，48k 家族升到 192k（4x 兩級聯 FIR）。",
			"Upsamples 44.1k family to 176.4k and 48k family to 192k (4x two-stage cascaded FIR).",
			"Suréchantillonne la famille 44,1k vers 176,4k et 48k vers 192k (FIR en cascade à 2 étages 4x).",
			"Повышает семейство 44.1k до 176.4k, а 48k до 192k (двухкаскадный FIR 4x).",
			"Sobremuestrea la familia 44.1k a 176.4k y 48k a 192k (FIR en cascada de 2 etapas 4x).",
			"44.1k 系を 176.4k へ、48k 系を 192k へアップサンプリング（4x 2段カスケード FIR）。",
			"44.1k 계열을 176.4k로, 48k 계열을 192k로 업샘플링합니다 (4x 2단 캐스케이드 FIR).");
		Add("44.1k 家族升到 88.2k，48k 家族升到 96k（多相 2x 级联）。",
			"44.1k 家族升到 88.2k，48k 家族升到 96k（多相 2x 級聯）。",
			"Upsamples 44.1k family to 88.2k and 48k family to 96k (polyphase 2x cascade).",
			"Suréchantillonne la famille 44,1k vers 88,2k et 48k vers 96k (cascade polyphase 2x).",
			"Повышает семейство 44.1k до 88.2k, а 48k до 96k (полифазный каскад 2x).",
			"Sobremuestrea la familia 44.1k a 88.2k y 48k a 96k (cascada polifásica 2x).",
			"44.1k 系を 88.2k へ、48k 系を 96k へアップサンプリング（ポリフェーズ 2x カスケード）。",
			"44.1k 계열을 88.2k로, 48k 계열을 96k로 업샘플링합니다 (다상 2x 캐스케이드).");
		Add("5 阶 Wannamaker 心理声学噪声整形，在 1-5 kHz 敏感带压低本底噪至 <-150 dB。",
			"5 階 Wannamaker 心理聲學噪聲整形，在 1-5 kHz 敏感帶壓低底噪至 <-150 dB。",
			"5th-order Wannamaker psychoacoustic noise shaping, suppressing noise floor below <-150 dB in the sensitive 1-5 kHz band.",
			"Mise en forme psychoacoustique Wannamaker d'ordre 5, abaissant le bruit sous <-150 dB dans la bande 1-5 kHz.",
			"Психоакустический шейпинг Wannamaker 5-го порядка: снижает шум ниже <-150 дБ в чувствительной полосе 1–5 кГц.",
			"Moldeado psicoacústico Wannamaker de 5.º orden: reduce el suelo de ruido bajo <-150 dB en la banda sensible de 1-5 kHz.",
			"5次 Wannamaker 聴覚心理ノイズシェーピング。高感度な 1-5 kHz 帯域のノイズフロアを <-150 dB に抑えます。",
			"5차 Wannamaker 심리음향 노이즈 셰이핑으로, 민감한 1-5 kHz 대역의 노이즈 플로어를 <-150 dB 이하로 낮춥니다.");
		Add("9 阶 Fletcher-Munson 曲线深度噪声整形，提供母带参照级超低听感噪底。",
			"9 階 Fletcher-Munson 曲線深度噪聲整形，提供母帶參照級超低聽感底噪。",
			"9th-order Fletcher-Munson contour deep noise shaping for a mastering-reference ultra-low perceived noise floor.",
			"Mise en forme profonde Fletcher-Munson d'ordre 9 offrant un bruit perçu ultra-bas de qualité mastering.",
			"Глубокий шейпинг по кривым Fletcher-Munson 9-го порядка для сверхнизкого воспринимаемого шума уровня мастеринга.",
			"Moldeado profundo de 9.º orden según curva Fletcher-Munson para un suelo de ruido percibido de nivel máster.",
			"9次 Fletcher-Munson カーブによるディープノイズシェーピング。マスタリング基準の極小聴感ノイズを実現します。",
			"9차 Fletcher-Munson 곡선 기반 심층 노이즈 셰이핑으로 마스터링 레퍼런스급 초저 청감 노이즈 플로어를 제공합니다.");
		Add("< 0.4 ms · 低负载", "< 0.4 ms · 低負載", "< 0.4 ms · Low Load", "< 0,4 ms · Faible charge", "< 0.4 мс · Низкая нагрузка", "< 0.4 ms · Baja carga", "< 0.4 ms · 低負荷", "< 0.4 ms · 낮은 부하");
		Add(">175 dB · 旗舰级", ">175 dB · 旗艦級", ">175 dB · Flagship", ">175 dB · Référence", ">175 дБ · Флагманский", ">175 dB · Insignia", ">175 dB · フラッグシップ", ">175 dB · 플래그십");
		Add("A/B 盲听对比 · 标准线性直通", "A/B 盲聽對比 · 標準線性直通", "A/B Blind Test · Standard Linear Bypass", "Test aveugle A/B · Bypass linéaire standard", "Слепой A/B тест · Стандартный линейный байпас", "Prueba ciega A/B · Bypass lineal estándar", "A/B ブラインド比較 · 標準リニアスルー", "A/B 블라인드 테스트 · 표준 리니어 바이패스");
		Add("CPU AVX2 / SIMD 实时矢量", "CPU AVX2 / SIMD 即時向量", "CPU AVX2 / SIMD Real-Time Vector", "CPU AVX2 / SIMD vectoriel temps réel", "CPU AVX2 / SIMD вектор в реальном времени", "CPU AVX2 / SIMD vectorial en tiempo real", "CPU AVX2 / SIMD リアルタイムベクトル", "CPU AVX2 / SIMD 실시간 벡터");
		Add("CPU SIMD 多核双声道并发", "CPU SIMD 多核雙聲道並行", "CPU SIMD Multi-Core Dual-Channel", "CPU SIMD multicoeur double canal", "CPU SIMD многоядерный двухканальный", "CPU SIMD multinúcleo doble canal", "CPU SIMD マルチコア・デュアルチャンネル", "CPU SIMD 멀티코어 듀얼 채널 병렬");
		Add("FurinaPlayer 32 项实时音效引擎", "FurinaPlayer 32 項即時音效引擎", "FurinaPlayer 32-Effect Real-Time Engine", "Moteur temps réel 32 effets FurinaPlayer", "Движок 32 эффектов реального времени FurinaPlayer", "Motor en tiempo real de 32 efectos FurinaPlayer", "FurinaPlayer 32種リアルタイムエフェクトエンジン", "FurinaPlayer 32종 실시간 음향 효과 엔진");
		Add("High-Pass TPDF (高通偏置)", "High-Pass TPDF (高通偏置)", "High-Pass TPDF (High-Pass Bias)", "High-Pass TPDF (Biais passe-haut)", "High-Pass TPDF (ВЧ-смещение)", "High-Pass TPDF (Sesgo paso alto)", "High-Pass TPDF (ハイパスバイアス)", "High-Pass TPDF (하이패스 바이어스)");
		Add("NS-5 (5阶心理声学噪声整形)", "NS-5 (5階心理聲學噪聲整形)", "NS-5 (5th-Order Psychoacoustic Shaping)", "NS-5 (Mise en forme psychoacoustique ordre 5)", "NS-5 (Психоакустический шейпинг 5-го пор.)", "NS-5 (Moldeado psicoacústico orden 5)", "NS-5 (5次聴覚心理ノイズシェーピング)", "NS-5 (5차 심리음향 노이즈 셰이핑)");
		Add("NS-5 (5阶整形)", "NS-5 (5階整形)", "NS-5 (5th-Order)", "NS-5 (Ordre 5)", "NS-5 (5-й порядок)", "NS-5 (Orden 5)", "NS-5 (5次シェーピング)", "NS-5 (5차 셰이핑)");
		Add("NS-9 (9阶整形)", "NS-9 (9階整形)", "NS-9 (9th-Order)", "NS-9 (Ordre 9)", "NS-9 (9-й порядок)", "NS-9 (Orden 9)", "NS-9 (9次シェーピング)", "NS-9 (9차 셰이핑)");
		Add("NS-9 (9阶母带级深度整形)", "NS-9 (9階母帶級深度整形)", "NS-9 (9th-Order Mastering Shaping)", "NS-9 (Mise en forme mastering ordre 9)", "NS-9 (Мастеринг-шейпинг 9-го пор.)", "NS-9 (Moldeado máster orden 9)", "NS-9 (9次マスタリング級シェーピング)", "NS-9 (9차 마스터링급 심층 셰이핑)");
		Add("Neoverb Pro 空间引擎", "Neoverb Pro 空間引擎", "Neoverb Pro Spatial Engine", "Moteur spatial Neoverb Pro", "Пространственный движок Neoverb Pro", "Motor espacial Neoverb Pro", "Neoverb Pro 空間エンジン", "Neoverb Pro 공간 엔진");
		Add("Off (Float32 无损直出)", "Off (Float32 無損直出)", "Off (Float32 Lossless Direct)", "Off (Sortie directe Float32 sans perte)", "Off (Прямой Float32 без потерь)", "Off (Salida directa Float32 sin pérdida)", "Off (Float32 ロスレスダイレクト)", "Off (Float32 무손실 직출력)");
		Add("SIMD 硬件计算后端", "SIMD 硬體計算後端", "SIMD Hardware Compute Backend", "Backend de calcul matériel SIMD", "Аппаратный бэкенд вычислений SIMD", "Backend de cálculo por hardware SIMD", "SIMD ハードウェア演算バックエンド", "SIMD 하드웨어 연산 백엔드");
		Add("TPDF (标准 24-bit 三角抖动)", "TPDF (標準 24-bit 三角抖動)", "TPDF (Standard 24-bit Triangular Dither)", "TPDF (Dither triangulaire 24-bit standard)", "TPDF (Стандартный 24-бит треугольный дизер)", "TPDF (Dither triangular estándar 24 bits)", "TPDF (標準 24-bit 三角ディザ)", "TPDF (표준 24-bit 삼각 디더)");
		Add("Ultra-Shaped (超高频段终极整形)", "Ultra-Shaped (超高頻段終極整形)", "Ultra-Shaped (Ultra-HF Ultimate Shaping)", "Ultra-Shaped (Mise en forme ultime THF)", "Ultra-Shaped (Ультра-ВЧ шейпинг)", "Ultra-Shaped (Moldeado extremo ultra-HF)", "Ultra-Shaped (超高域アルティメットシェーピング)", "Ultra-Shaped (초고역대 궁극 셰이핑)");
		Add("{0} 个插件均已旁通", "{0} 個外掛均已旁通", "All {0} plugins bypassed", "Les {0} plugins sont contournés", "Все {0} плагина(ов) в байпасе", "Los {0} plugins en bypass", "{0} 個のプラグインがバイパス中", "{0}개 플러그인 모두 바이패스됨");
		Add("~0.9 ms · 均衡润泽", "~0.9 ms · 均衡潤澤", "~0.9 ms · Balanced & Smooth", "~0,9 ms · Équilibré et fluide", "~0.9 мс · Сбалансированный", "~0.9 ms · Equilibrado y suave", "~0.9 ms · バランス・滑らか", "~0.9 ms · 균형 잡힌 음색");
		Add("· 多级联激活", "· 多級聯啟用", "· Multi-Stage Active", "· Cascade active", "· Мульти-каскад активен", "· Cascada múltiple activa", "· マルチカスケード稼働", "· 다단 캐스케이드 활성");
		Add("· 当前激活", "· 目前啟用", "· Active", "· Actif", "· Активен", "· Activo", "· 有効", "· 현재 활성");
		Add("· 级联待命", "· 級聯待命", "· Cascade Standby", "· Cascade en attente", "· Каскад в ожидании", "· Cascada en espera", "· カスケード待機", "· 캐스케이드 대기");
		Add("· 首级待命", "· 首級待命", "· Stage 1 Standby", "· 1er étage en attente", "· 1-й каскад в ожидании", "· 1.ª etapa en espera", "· 初段待機", "· 1단 대기");
		Add("一键直通", "一鍵直通", "One-Click Bypass", "Bypass direct", "Прямой байпас", "Bypass directo", "ワンクリックバイパス", "원클릭 바이패스");
		Add("一键配置级联倍率、1x/Nx 滤波器组合与噪声整形策略",
			"一鍵配置級聯倍率、1x/Nx 濾波器組合與噪聲整形策略",
			"One-click setup for cascade ratio, 1x/Nx filter pairing, and noise shaping strategy",
			"Configure en un clic le facteur de cascade, les filtres 1x/Nx et la mise en forme du bruit",
			"Настройка коэффициента каскада, фильтров 1x/Nx и стратегии шейпинга шума в один клик",
			"Configura en un clic el factor de cascada, filtros 1x/Nx y estrategia de moldeado de ruido",
			"カスケード倍率、1x/Nx フィルター構成、ノイズシェーピングを一括設定",
			"캐스케이드 배율, 1x/Nx 필터 조합 및 노이즈 셰이핑 전략을 원클릭으로 설정");
		Add("三引擎融合声场（早期反射 Reflections / 板式 Plate / 厅堂 Hall-Chamber），配合三角混合面板、高级参数矩阵、Modulation、Pre-Delay、Smooth 与 Pre/Reverb 双段均衡器及 Auto Cut / Unmask。",
			"三引擎融合聲場（早期反射 Reflections / 板式 Plate / 廳堂 Hall-Chamber），搭配三角混合面板、進階參數矩陣、Modulation、Pre-Delay、Smooth 與 Pre/Reverb 雙段等化器及 Auto Cut / Unmask。",
			"Tri-engine spatial reverb (Reflections / Plate / Hall-Chamber) with triangular Blend Pad, advanced parameter matrix, Modulation, Pre-Delay, Smooth, Pre/Reverb dual EQ, and Auto Cut / Unmask.",
			"Réverbération spatiale triple moteur (Reflections / Plate / Hall-Chamber) avec pad triangulaire, matrice avancée, Modulation, Pre-Delay, Smooth, double EQ Pre/Reverb et Auto Cut / Unmask.",
			"Трёхдвижковая пространственная реверберация (Reflections / Plate / Hall-Chamber) с треугольным микшером, матрицей параметров, Modulation, Pre-Delay, Smooth, двойным EQ Pre/Reverb и Auto Cut / Unmask.",
			"Reverberación espacial de tres motores (Reflections / Plate / Hall-Chamber) con pad triangular, matriz avanzada, Modulation, Pre-Delay, Smooth, doble EQ Pre/Reverb y Auto Cut / Unmask.",
			"3エンジン融合空間リバーブ（Reflections / Plate / Hall-Chamber）。トライアングルブレンドパッド、詳細パラメータマトリクス、Modulation、Pre-Delay、Smooth、Pre/Reverb デュアル EQ、Auto Cut / Unmask を搭載。",
			"3엔진 융합 공간 리버브(Reflections / Plate / Hall-Chamber)로, 삼각 블렌드 패드, 고급 파라미터 매트릭스, Modulation, Pre-Delay, Smooth, Pre/Reverb 듀얼 EQ 및 Auto Cut / Unmask를 지원합니다.");
		Add("专为 88.2k-384k 高采样 DAC 调制器调校的超频段 9 阶复合噪声整形。",
			"專為 88.2k-384k 高取樣 DAC 調變器調校的超頻段 9 階複合噪聲整形。",
			"Ultra-band 9th-order composite noise shaping tuned specifically for 88.2k-384k high-rate DAC modulators.",
			"Mise en forme composite ultra-bande d'ordre 9 calibrée pour les modulateurs DAC 88,2k-384k.",
			"Сверхвысокочастотный композитный шейпинг 9-го порядка для модуляторов ЦАП 88.2k–384k.",
			"Moldeado compuesto ultra-banda de 9.º orden ajustado para moduladores DAC de 88.2k-384k.",
			"88.2k-384k 高レート DAC モジュレータ向けに調整された超高帯域 9次複合ノイズシェーピング。",
			"88.2k-384k 고샘플레이트 DAC 모듈레이터에 맞춰 튜닝된 초고대역 9차 복합 노이즈 셰이핑입니다.");
		Add("串联 {0} 个插件 ({1})", "串聯 {0} 個外掛 ({1})", "Chained {0} plugins ({1})", "{0} plugins chaînés ({1})", "Цепь из {0} плагинов ({1})", "{0} plugins encadenados ({1})", "{0} 個のプラグインを直列接続 ({1})", "{0}개 플러그인 체인 연결 ({1})");
		Add("串联效果链：{0}", "串聯效果鏈：{0}", "Chained FX: {0}", "Chaîne d'effets : {0}", "Цепь эффектов: {0}", "Cadena de efectos: {0}", "直列エフェクトチェーン：{0}", "직렬 효과 체인: {0}");
		Add("保持 Float32 链无损直出：默认关闭，避免对 32-bit DAC 施加冗余加噪。",
			"保持 Float32 鏈無損直出：預設關閉，避免對 32-bit DAC 施加冗餘加噪。",
			"Keeps the Float32 chain lossless: disabled by default to avoid adding unnecessary noise to 32-bit DACs.",
			"Préserve la chaîne Float32 sans perte : désactivé par défaut pour éviter tout bruit inutile sur les DAC 32-bit.",
			"Сохраняет Float32 без потерь: по умолчанию выключено, чтобы не добавлять лишний шум для 32-битных ЦАП.",
			"Mantiene la cadena Float32 sin pérdida: desactivado por defecto para evitar añadir ruido innecesario a DACs de 32 bits.",
			"Float32 チェーンをロスレスのまま出力します。32-bit DAC への不要なノイズ付加を防ぐためデフォルトは無効です。",
			"Float32 체인을 무손실 직출력으로 유지합니다. 32-bit DAC에 불필요한 노이즈가 추가되지 않도록 기본값은 꺼짐입니다.");
		Add("全部已旁通 ({0})", "全部已旁通 ({0})", "All Bypassed ({0})", "Tout contourné ({0})", "Все в байпасе ({0})", "Todos en bypass ({0})", "すべてバイパス ({0})", "모두 바이패스됨 ({0})");
		Add("原生宿主多槽串联 ({0})", "原生宿主多槽串聯 ({0})", "Native Host Multi-Slot Chain ({0})", "Chaîne multi-slots hôte natif ({0})", "Многослотовая цепь нативного хоста ({0})", "Cadena multiranura de host nativo ({0})", "ネイティブホスト複数スロット直列 ({0})", "네이티브 호스트 다중 슬롯 체인 ({0})");
		Add("启用 {0}-bit SIMD 向量指令 + 左右声道并发执行，适合 352.8k/384k 高倍率级联。",
			"啟用 {0}-bit SIMD 向量指令 + 左右聲道並行執行，適合 352.8k/384k 高倍率級聯。",
			"Enables {0}-bit SIMD vector instructions with concurrent L/R channel execution, ideal for 352.8k/384k high-ratio cascades.",
			"Active les instructions vectorielles SIMD {0}-bit avec exécution parallèle G/D, idéal pour les cascades 352,8k/384k.",
			"Включает {0}-битные векторные инструкции SIMD и параллельную обработку L/R каналов для каскадов 352.8k/384k.",
			"Activa instrucciones vectoriales SIMD de {0} bits con ejecución paralela I/D, ideal para cascadas de 352.8k/384k.",
			"{0}-bit SIMD ベクトル命令と左右チャンネル並列処理を有効化。352.8k/384k の高倍率カスケードに最適です。",
			"{0}-bit SIMD 벡터 명령어와 좌/우 채널 병렬 실행을 활성화하여 352.8k/384k 고배율 캐스케이드에 적합합니다.");
		Add("启用硬件 {0}-bit SIMD (Vector<float>) 零堆分配单周期点积，稳定低发热且无线程切换抖动。",
			"啟用硬體 {0}-bit SIMD (Vector<float>) 零堆積配置單週期點積，穩定低發熱且無執行緒切換抖動。",
			"Enables hardware {0}-bit SIMD (Vector<float>) zero-allocation single-cycle dot product for low heat and zero thread-switch jitter.",
			"Active le produit scalaire matériel SIMD {0}-bit (Vector<float>) sans allocation pour une faible chauffe et zéro gigue de thread.",
			"Включает аппаратное скалярное произведение {0}-bit SIMD (Vector<float>) без аллокаций и джиттера переключения потоков.",
			"Activa el producto escalar por hardware SIMD de {0} bits (Vector<float>) sin asignaciones, con bajo calor y sin jitter de hilos.",
			"ハードウェア {0}-bit SIMD (Vector<float>) によるゼロアロケーション単一サイクル内積を有効化し、低発熱とスレッド切替ジッターゼロを実現します。",
			"하드웨어 {0}-bit SIMD (Vector<float>) 제로 힙 할당 단일 사이클 내적을 활성화하여 발열이 적고 스레드 전환 지터가 없습니다.");
		Add("多插件串联 ({0})", "多外掛串聯 ({0})", "Multi-Plugin Chain ({0})", "Chaîne multi-plugins ({0})", "Цепь плагинов ({0})", "Cadena multi-plugin ({0})", "複数プラグイン直列 ({0})", "다중 플러그인 체인 ({0})");
		Add("多插件串联运行中", "多外掛串聯運行中", "Multi-Plugin Chain Running", "Chaîne multi-plugins active", "Цепь плагинов работает", "Cadena multi-plugin activa", "複数プラグイン直列動作中", "다중 플러그인 체인 실행 중");
		Add("完整兼容适配 22 项经典音效与 10 项 Audition 工作室级扩展音效，支持全局实时强度调节。",
			"完整相容適配 22 項經典音效與 10 項 Audition 工作室級擴充音效，支援全域即時強度調節。",
			"Full compatibility with 22 classic effects and 10 Audition studio-grade extended effects, with global real-time intensity control.",
			"Compatibilité complète avec 22 effets classiques et 10 effets studio Audition, avec réglage global d'intensité en temps réel.",
			"Полная совместимость с 22 классическими и 10 студийными эффектами Audition с глобальной регулировкой интенсивности в реальном времени.",
			"Compatibilidad total con 22 efectos clásicos y 10 efectos de estudio Audition, con control global de intensidad en tiempo real.",
			"22種のクラシックエフェクトと 10種の Audition スタジオ拡張エフェクトに完全対応し、全体のリアルタイム強度調整が可能です。",
			"22종 클래식 효과 및 10종 Audition 스튜디오급 확장 효과를 완벽히 호환하며, 전역 실시간 강도 조절을 지원합니다.");
		Add("实测 FIR 卷积核 FFT 频域与时域冲击响应，直接反映所选质量策略与相位特性（Minimum Phase 零前振铃）。",
			"實測 FIR 卷積核 FFT 頻域與時域脈衝響應，直接反映所選品質策略與相位特性（Minimum Phase 零前振鈴）。",
			"Measured FIR kernel FFT frequency and time-domain impulse response, reflecting the selected quality preset and phase behavior (Minimum Phase = 0 pre-ringing).",
			"Réponse fréquentielle FFT et impulsionnelle mesurée du noyau FIR, reflétant la qualité et la phase choisies (Minimum Phase sans pré-écho).",
			"Измеренная АЧХ (FFT) и импульсная характеристика ядра FIR, отражающие профиль качества и фазу (Minimum Phase — 0 предзвона).",
			"Respuesta en frecuencia FFT e impulso en tiempo real del núcleo FIR, reflejando la calidad y fase elegidas (Minimum Phase sin pre-ringing).",
			"FIR カーネルの実測 FFT 周波数応答と時間領域インパルス応答。選択した品質ポリシーと位相特性（Minimum Phase プリリンギング 0）を反映します。",
			"실측 FIR 컨볼루션 커널의 FFT 주파수 및 시간 영역 임펄스 응답으로, 선택한 품질 정책과 위상 특성(Minimum Phase 프리 링잉 0)을 반영합니다.");
		Add("实验档：44.1k 家族升到 352.8k，48k 家族升到 384k（8x 三级联；若 DAC 不支持则自动降阶协商）。",
			"實驗檔：44.1k 家族升到 352.8k，48k 家族升到 384k（8x 三級聯；若 DAC 不支援則自動降階協商）。",
			"Experimental: upsamples 44.1k family to 352.8k and 48k family to 384k (8x triple-stage cascade; auto-negotiates down if DAC lacks support).",
			"Expérimental : suréchantillonne 44,1k vers 352,8k et 48k vers 384k (cascade triple 8x ; repli automatique si le DAC ne le supporte pas).",
			"Экспериментальный: 44.1k до 352.8k, 48k до 384k (тройной каскад 8x; автоснижение, если ЦАП не поддерживает).",
			"Experimental: sobremuestrea 44.1k a 352.8k y 48k a 384k (triple cascada 8x; negocia a la baja si el DAC no lo admite).",
			"実験モード：44.1k 系を 352.8k、48k 系を 384k へ（8x 3段カスケード；DAC 非対応時は自動でダウングレードネゴシエーション）。",
			"실험 모드: 44.1k 계열을 352.8k로, 48k 계열을 384k로 업샘플링합니다 (8x 3단 캐스케이드; DAC 미지원 시 자동 하향 협상).");
		Add("已串联 · {0} 个插件", "已串聯 · {0} 個外掛", "Chained · {0} plugins", "Chaîné · {0} plugins", "В цепи · {0} плаг.", "Encadenado · {0} plugins", "直列接続 · {0} プラグイン", "체인 연결됨 · {0}개 플러그인");
		Add("已停用 VST3 插件：{0}（仍有 {1} 个插件运行中）",
			"已停用 VST3 外掛：{0}（仍有 {1} 個外掛運行中）",
			"Disabled VST3 plugin: {0} ({1} plugin(s) still active)",
			"Plugin VST3 désactivé : {0} ({1} encore actif(s))",
			"Отключён VST3 плагин: {0} (активно ещё: {1})",
			"Plugin VST3 desactivado: {0} ({1} aún activo(s))",
			"VST3 プラグインを無効化：{0}（残り {1} 個が稼働中）",
			"VST3 플러그인 비활성화됨: {0} (남은 활성 플러그인 {1}개)");
		Add("已同步 VST3 多插件串联 ({0})：{1}",
			"已同步 VST3 多外掛串聯 ({0})：{1}",
			"Synced VST3 multi-plugin chain ({0}): {1}",
			"Chaîne multi-plugins VST3 synchronisée ({0}) : {1}",
			"Синхронизирована цепь VST3 ({0}): {1}",
			"Cadena multi-plugin VST3 sincronizada ({0}): {1}",
			"VST3 複数プラグイン直列を同期 ({0})：{1}",
			"VST3 다중 플러그인 체인 동기화됨 ({0}): {1}");
		Add("已启用 VST3 插件：{0}（当前共 {1} 个插件串联作用于播放）",
			"已啟用 VST3 外掛：{0}（目前共 {1} 個外掛串聯作用於播放）",
			"Enabled VST3 plugin: {0} ({1} plugin(s) chained in playback)",
			"Plugin VST3 activé : {0} ({1} plugin(s) chaîné(s) en lecture)",
			"Включён VST3 плагин: {0} (всего в цепи: {1})",
			"Plugin VST3 activado: {0} ({1} plugin(s) encadenado(s) en reproducción)",
			"VST3 プラグインを有効化：{0}（現在 {1} 個を直列処理中）",
			"VST3 플러그인 활성화됨: {0} (현재 {1}개 플러그인 체인이 재생에 적용 중)");
		Add("已恢复 {0} 个插件串联处理", "已恢復 {0} 個外掛串聯處理", "Resumed {0} chained plugin(s)", "Traitement repris pour {0} plugin(s) chaîné(s)", "Возобновлена обработка цепи ({0} плаг.)", "Reanudados {0} plugin(s) en cadena", "{0} 個のプラグインの直列処理を再開しました", "{0}개 플러그인 체인 처리를 재개했습니다");
		Add("已打开插件原生界面：{0}（当前共 {1} 个插件串联处理音频流）",
			"已開啟外掛原生介面：{0}（目前共 {1} 個外掛串聯處理音訊流）",
			"Opened native UI for {0} ({1} plugin(s) chained processing audio)",
			"Interface native ouverte pour {0} ({1} plugin(s) chaîné(s) en traitement)",
			"Открыто окно {0} (всего в цепи обработки: {1})",
			"Interfaz nativa abierta para {0} ({1} plugin(s) procesando en cadena)",
			"{0} のネイティブ画面を開きました（現在 {1} 個を直列処理中）",
			"{0} 네이티브 창을 열었습니다(현재 {1}개 플러그인 직렬 처리 중)");
		Add("已旁通全部 {0} 个已启用插件", "已旁通全部 {0} 個已啟用外掛", "Bypassed all {0} enabled plugin(s)", "Les {0} plugins actifs ont été contournés", "Все {0} активных плагина(ов) переведены в байпас", "Todos los {0} plugins activos en bypass", "有効な {0} 個のプラグインをすべてバイパスしました", "활성화된 {0}개 플러그인을 모두 바이패스했습니다");
		Add("当前", "目前", "Current", "Actuel", "Текущий", "Actual", "現在", "현재");
		Add("快速预设阶梯", "快速預設階梯", "Quick Preset Ladder", "Paliers de préréglages", "Быстрые пресеты", "Niveles de preajuste", "クイックプリセット段階", "빠른 프리셋 단계");
		Add("插件路径：可在下方机架列表中启用多个 VST3 插件串联，或点击“🎛️ 界面”打开原生窗口。",
			"外掛路徑：可在下方機架清單中啟用多個 VST3 外掛串聯，或點擊「🎛️ 介面」開啟原生視窗。",
			"Plugin Path: Enable multiple VST3 plugins in the rack below to chain them, or click \"🎛️ UI\" to open the native window.",
			"Chemin des plugins : activez plusieurs VST3 dans le rack ci-dessous pour les chaîner, ou cliquez sur « 🎛️ Interface » pour ouvrir la fenêtre native.",
			"Путь к плагинам: включите несколько VST3 в стойке ниже для цепочки или нажмите «🎛️ Окно» для открытия нативного интерфейса.",
			"Ruta de plugins: activa varios VST3 en el rack inferior para encadenarlos, o pulsa «🎛️ Interfaz» para abrir su ventana nativa.",
			"プラグインパス：下のラックから複数の VST3 を有効化して直列接続するか、「🎛️ 画面」でネイティブ画面を開きます。",
			"플러그인 경로: 아래 랙 목록에서 여러 VST3 플러그인을 활성화해 직렬 연결하거나 '🎛️ 창'을 눌러 네이티브 창을 열 수 있습니다.");
		Add("效果强度", "效果強度", "Effect Intensity", "Intensité de l'effet", "Интенсивность", "Intensidad del efecto", "エフェクト強度", "효과 강도");
		Add("效果链已激活", "效果鏈已啟用", "FX Chain Active", "Chaîne d'effets active", "Цепь эффектов активна", "Cadena de efectos activa", "エフェクトチェーン有効", "효과 체인 활성화됨");
		Add("独占输出不稳定，已自动切换为 WASAPI 共享模式",
			"獨佔輸出不穩定，已自動切換為 WASAPI 共用模式",
			"Exclusive output unstable; automatically switched to WASAPI Shared mode",
			"Sortie exclusive instable ; bascule automatique vers le mode partagé WASAPI",
			"Эксклюзивный вывод нестабилен; выполнено автопереключение в общий режим WASAPI",
			"Salida exclusiva inestable; se cambió automáticamente al modo compartido WASAPI",
			"排他出力が不安定なため、WASAPI 共有モードへ自動切り替えしました",
			"단독 출력이 불안정하여 WASAPI 공유 모드로 자동 전환되었습니다");
		Add("硬件上限协商至 {0:0.#} kHz", "硬體上限協商至 {0:0.#} kHz", "Hardware limit negotiated to {0:0.#} kHz", "Limite matérielle négociée à {0:0.#} kHz", "Аппаратный предел согласован на {0:0.#} кГц", "Límite de hardware negociado a {0:0.#} kHz", "ハードウェア上限を {0:0.#} kHz にネゴシエート", "하드웨어 상한이 {0:0.#} kHz로 협상됨");
		Add("精度与实时引擎遥测", "精度與即時引擎遙測", "Precision & Real-Time Engine Telemetry", "Précision et télémétrie moteur temps réel", "Точность и телеметрия движка в реальном времени", "Precisión y telemetría del motor en tiempo real", "精度とリアルタイムエンジンテレメトリ", "정밀도 및 실시간 엔진 텔레메트리");
		Add("过滤器 1x (CD/48k 主力级)", "濾波器 1x (CD/48k 主力級)", "Filter 1x (CD/48k Primary Stage)", "Filtre 1x (Étage principal CD/48k)", "Фильтр 1x (Основной каскад CD/48k)", "Filtro 1x (Etapa principal CD/48k)", "フィルター 1x (CD/48k メイン段)", "필터 1x (CD/48k 주력단)");
		Add("过滤器 Nx (88.2k+ 级联载波级)", "濾波器 Nx (88.2k+ 級聯載波級)", "Filter Nx (88.2k+ Cascade Carrier Stage)", "Filtre Nx (Étage porteur cascade 88,2k+)", "Фильтр Nx (Каскад несущей 88.2k+)", "Filtro Nx (Etapa portadora en cascada 88.2k+)", "フィルター Nx (88.2k+ カスケードキャリア段)", "필터 Nx (88.2k+ 캐스케이드 캐리어단)");
		Add("进阶调谐阶梯", "進階調諧階梯", "Advanced Tuning Ladder", "Paliers d'accordage avancé", "Расширенная настройка", "Niveles de ajuste avanzado", "詳細チューニング段階", "고급 튜닝 단계");
		Add("通用均衡频谱", "通用均衡頻譜", "Universal EQ Spectrum", "Spectre EQ universel", "Универсальный спектр EQ", "Espectro EQ universal", "汎用 EQ スペクトル", "범용 EQ 스펙트럼");
		Add("音效", "音效", "Sound FX", "Effets", "Эффекты", "Efectos", "エフェクト", "음향 효과");
		Add("系统", "系統", "System", "Système", "Система", "Sistema", "システム", "시스템");
		Add("人声与空间", "人聲與空間", "Vocals & Space", "Voix & Espace", "Вокал и пространство", "Voces y espacio", "ボーカル＆空間", "보컬 및 공간");
		Add("复古与模拟", "復古與類比", "Vintage & Analog", "Vintage & Analogique", "Винтаж и аналог", "Vintage y analógico", "ビンテージ＆アナログ", "빈티지 및 아날로그");
		Add("调制与创意", "調變與創意", "Modulation & Creative", "Modulation & Créatif", "Модуляция и креатив", "Modulación y creativo", "モジュレーション＆クリエイティブ", "모듈레이션 및 크리에이티브");
		Add("母带与动态", "母帶與動態", "Mastering & Dynamics", "Mastering & Dynamique", "Мастеринг и динамика", "Masterización y dinámica", "マスタリング＆ダイナミクス", "마스터링 및 다이내믹스");
		Add("300–3400 Hz 窄带滤波与轻微失真，经典电话听筒味。", "300–3400 Hz 窄頻濾波與輕微失真，經典電話聽筒味。", "300–3400 Hz narrowband filtering with subtle distortion for a classic telephone handset tone.", "Filtrage à bande étroite 300–3400 Hz avec légère distorsion, son classique de combiné téléphonique.", "Узкополосная фильтрация 300–3400 Гц и лёгкое искажение для классического звука телефонной трубки.", "Filtrado de banda estrecha de 300–3400 Hz con ligera distorsión, tono clásico de auricular telefónico.", "300–3400 Hz の狭帯域フィルタとわずかな歪みで、クラシックな受話器サウンドを再現。", "300–3400 Hz 협대역 필터링과 미세한 왜곡으로 클래식한 전화 수화기 음색을 구현합니다.");
		Add("Close", "關閉", "Close", "Fermer", "Закрыть", "Cerrar", "閉じる", "닫기");
		Add("Crossfeed 双耳互馈 (Bauer)", "Crossfeed 雙耳互饋 (Bauer)", "Crossfeed (Bauer)", "Crossfeed binaural (Bauer)", "Бинауральный кроссфид (Bauer)", "Crossfeed binaural (Bauer)", "クロスフィード (Bauer)", "크로스피드 (Bauer)");
		Add("EKey v1 解码后不足 8 字节", "EKey v1 解碼後不足 8 位元組", "Decoded EKey v1 is less than 8 bytes", "EKey v1 décodé inférieur à 8 octets", "Длина декодированного EKey v1 меньше 8 байт", "EKey v1 decodificada tiene menos de 8 bytes", "デコード後の EKey v1 が 8 バイト未満です", "디코딩된 EKey v1이 8바이트 미만입니다");
		Add("EQ 均衡器 (10段/双二阶)", "EQ 等化器 (10段/雙二階)", "EQ Equalizer (10-Band / Biquad)", "Égaliseur EQ (10 bandes / Biquad)", "Эквалайзер EQ (10 полос / Biquad)", "Ecualizador EQ (10 bandas / Biquad)", "EQ イコライザー (10バンド / バイクワッド)", "EQ 이퀄라이저 (10밴드 / 바이쿼드)");
		Add("GetPluginFactory 调用失败", "GetPluginFactory 呼叫失敗", "GetPluginFactory call failed", "Échec de l'appel à GetPluginFactory", "Сбой вызова GetPluginFactory", "Error al llamar a GetPluginFactory", "GetPluginFactory の呼び出しに失敗しました", "GetPluginFactory 호출 실패");
		Add("GetPluginFactory 返回空", "GetPluginFactory 傳回空值", "GetPluginFactory returned null", "GetPluginFactory a renvoyé null", "GetPluginFactory вернул null", "GetPluginFactory devolvió nulo", "GetPluginFactory が空を返しました", "GetPluginFactory가 null을 반환했습니다");
		Add("GetPluginFactory 返回空指针", "GetPluginFactory 傳回空指標", "GetPluginFactory returned a null pointer", "GetPluginFactory a renvoyé un pointeur nul", "GetPluginFactory вернул нулевой указатель", "GetPluginFactory devolvió un puntero nulo", "GetPluginFactory がヌルポインタを返しました", "GetPluginFactory가 널 포인터를 반환했습니다");
		Add("Headroom 余量衰减", "Headroom 餘裕衰減", "Headroom Attenuation", "Atténuation Headroom", "Запас по уровню (Headroom)", "Atenuación de margen (Headroom)", "ヘッドルーム減衰", "헤드룸 감쇠");
		Add("IComponent 创建失败", "IComponent 建立失敗", "Failed to create IComponent", "Échec de la création d'IComponent", "Не удалось создать IComponent", "Error al crear IComponent", "IComponent の作成に失敗しました", "IComponent 생성 실패");
		Add("LiveHouse 现场", "LiveHouse 現場", "LiveHouse", "LiveHouse", "Клубный зал (LiveHouse)", "Sala LiveHouse", "ライブハウス", "라이브하우스");
		Add("Lo-Fi 随身听磁带 (Audition)", "Lo-Fi 隨身聽卡帶 (Audition)", "Lo-Fi Walkman Cassette (Audition)", "Cassette Walkman Lo-Fi (Audition)", "Lo-Fi кассетный плеер (Audition)", "Casete Walkman Lo-Fi (Audition)", "Lo-Fi ウォークマンカセット (Audition)", "Lo-Fi 워크맨 카세트 (Audition)");
		Add("Mid/Side 立体声展宽，增强包裹感。", "Mid/Side 立體聲展寬，增強包覆感。", "Mid/Side stereo widening for enhanced envelopment.", "Élargissement stéréo Mid/Side pour une sensation d'enveloppement accrue.", "Расширение стереобазы Mid/Side для усиления объёмности.", "Ampliación estéreo Mid/Side para una mayor sensación envolvente.", "Mid/Side ステレオ拡張により包み込まれる音場を強化。", "Mid/Side 스테레오 확장을 통해 공간감과 몰입감을 높입니다.");
		Add("MusicEx 版本 {0} 不支持", "不支援 MusicEx 版本 {0}", "Unsupported MusicEx version {0}", "Version MusicEx {0} non prise en charge", "Версия MusicEx {0} не поддерживается", "Versión de MusicEx {0} no compatible", "MusicEx バージョン {0} はサポートされていません", "지원되지 않는 MusicEx 버전 {0}");
		Add("MusicEx 过短", "MusicEx 過短", "MusicEx data is too short", "Données MusicEx trop courtes", "Данные MusicEx слишком короткие", "MusicEx demasiado corto", "MusicEx が短すぎます", "MusicEx가 너무 짧습니다");
		Add("MusicEx 长度非法: 0x{0:X}", "MusicEx 長度無效: 0x{0:X}", "Invalid MusicEx length: 0x{0:X}", "Longueur MusicEx invalide : 0x{0:X}", "Недопустимая длина MusicEx: 0x{0:X}", "Longitud de MusicEx no válida: 0x{0:X}", "無効な MusicEx 長さ: 0x{0:X}", "잘못된 MusicEx 길이: 0x{0:X}");
		Add("Next →", "下一步 →", "Next →", "Suivant →", "Далее →", "Siguiente →", "次へ →", "다음 →");
		Add("PCM 转 DSD 调制器 (SDM)", "PCM 轉 DSD 調變器 (SDM)", "PCM-to-DSD Modulator (SDM)", "Modulateur PCM vers DSD (SDM)", "Модулятор PCM в DSD (SDM)", "Modulador PCM a DSD (SDM)", "PCM → DSD モジュレーター (SDM)", "PCM-DSD 모듈레이터 (SDM)");
		Add("QTag 内容非法", "QTag 內容無效", "Invalid QTag content", "Contenu QTag invalide", "Недопустимое содержимое QTag", "Contenido de QTag no válido", "無効な QTag コンテンツ", "잘못된 QTag 내용");
		Add("QTag 长度不一致", "QTag 長度不一致", "QTag length mismatch", "Incohérence de longueur QTag", "Несоответствие длины QTag", "La longitud de QTag no coincide", "QTag の長さが一致しません", "QTag 길이가 일치하지 않습니다");
		Add("ReplayGain 回放增益", "ReplayGain 回放增益", "ReplayGain", "ReplayGain", "ReplayGain (выравнивание громкости)", "ReplayGain", "ReplayGain リプレイゲイン", "ReplayGain 리플레이 게인");
		Add("Reverb Assistant", "混響助手", "Reverb Assistant", "Assistant Réverbération", "Мастер реверберации", "Asistente de reverberación", "リバーブアシスタント", "리버브 어시스턴트");
		Add("STag 内容非法", "STag 內容無效", "Invalid STag content", "Contenu STag invalide", "Недопустимое содержимое STag", "Contenido de STag no válido", "無効な STag コンテンツ", "잘못된 STag 내용");
		Add("STag 长度不一致", "STag 長度不一致", "STag length mismatch", "Incohérence de longueur STag", "Несоответствие длины STag", "La longitud de STag no coincide", "STag の長さが一致しません", "STag 길이가 일치하지 않습니다");
		Add("TEA 密文长度非法: {0}", "TEA 密文長度無效: {0}", "Invalid TEA ciphertext length: {0}", "Longueur de texte chiffré TEA invalide : {0}", "Недопустимая длина шифротекста TEA: {0}", "Longitud de texto cifrado TEA no válida: {0}", "無効な TEA 暗号文の長さ: {0}", "잘못된 TEA 암호문 길이: {0}");
		Add("TEA 尾部校验失败", "TEA 尾部校驗失敗", "TEA trailer verification failed", "Échec de vérification de fin TEA", "Ошибка проверки хвоста TEA", "Error de verificación de cola TEA", "TEA トレーラー検証に失敗しました", "TEA 트레일러 검증 실패");
		Add("VST3 宿主初始化异常：{0}", "VST3 宿主初始化異常：{0}", "VST3 host initialization error: {0}", "Erreur d'initialisation de l'hôte VST3 : {0}", "Ошибка инициализации хоста VST3: {0}", "Error de inicialización del host VST3: {0}", "VST3 ホストの初期化エラー: {0}", "VST3 호스트 초기화 오류: {0}");
		Add("setupProcessing 失败（0x{0}）", "setupProcessing 失敗（0x{0}）", "setupProcessing failed (0x{0})", "Échec de setupProcessing (0x{0})", "Сбой setupProcessing (0x{0})", "Error en setupProcessing (0x{0})", "setupProcessing に失敗しました（0x{0}）", "setupProcessing 실패 (0x{0})");
		Add("{0} · {1} · {2}", "{0} · {1} · {2}", "{0} · {1} · {2}", "{0} · {1} · {2}", "{0} · {1} · {2}", "{0} · {1} · {2}", "{0} · {1} · {2}", "{0} · {1} · {2}");
		Add("{0}: KGM 音频偏移量非法", "{0}: KGM 音訊偏移量無效", "{0}: Invalid KGM audio offset", "{0} : Décalage audio KGM invalide", "{0}: Недопустимое смещение аудио KGM", "{0}: Desplazamiento de audio KGM no válido", "{0}: 無効な KGM オーディオオフセット", "{0}: 잘못된 KGM 오디오 오프셋");
		Add("{0}: KGM/KGG v{1} 需客户端密钥库，暂不支持离线解密", "{0}: KGM/KGG v{1} 需用戶端金鑰庫，暫不支援離線解密", "{0}: KGM/KGG v{1} requires client keystore; offline decryption is not supported yet", "{0} : KGM/KGG v{1} nécessite le trousseau client, le déchiffrement hors ligne n'est pas encore pris en charge", "{0}: Для KGM/KGG v{1} требуется хранилище ключей клиента; офлайн-дешифрование пока не поддерживается", "{0}: KGM/KGG v{1} requiere el almacén de claves del cliente; aún no se admite el descifrado sin conexión", "{0}: KGM/KGG v{1} にはクライアントキーストアが必要であり、オフライン復号には未対応です", "{0}: KGM/KGG v{1}은(는) 클라이언트 키 저장소가 필요하여 오프라인 복호화를 아직 지원하지 않습니다");
		Add("{0}: KGM/VPR 密钥校验失败", "{0}: KGM/VPR 金鑰校驗失敗", "{0}: KGM/VPR key verification failed", "{0} : Échec de vérification de la clé KGM/VPR", "{0}: Ошибка проверки ключа KGM/VPR", "{0}: Error de verificación de clave KGM/VPR", "{0}: KGM/VPR キーの検証に失敗しました", "{0}: KGM/VPR 키 검증 실패");
		Add("{0}: KWM 文件过短", "{0}: KWM 檔案過短", "{0}: KWM file is too short", "{0} : Fichier KWM trop court", "{0}: Файл KWM слишком короткий", "{0}: Archivo KWM demasiado corto", "{0}: KWM ファイルが短すぎます", "{0}: KWM 파일이 너무 짧습니다");
		Add("{0}: NCM RC4 密钥无效", "{0}: NCM RC4 金鑰無效", "{0}: Invalid NCM RC4 key", "{0} : Clé RC4 NCM invalide", "{0}: Недействительный ключ RC4 NCM", "{0}: Clave RC4 NCM no válida", "{0}: 無効な NCM RC4 キー", "{0}: 잘못된 NCM RC4 키");
		Add("{0}: NCM 元数据区长度非法", "{0}: NCM 中繼資料區長度無效", "{0}: Invalid NCM metadata section length", "{0} : Longueur de section de métadonnées NCM invalide", "{0}: Недопустимая длина секции метаданных NCM", "{0}: Longitud de sección de metadatos NCM no válida", "{0}: 無効な NCM メタデータ領域長", "{0}: 잘못된 NCM 메타데이터 영역 길이");
		Add("{0}: NCM 密钥区长度非法", "{0}: NCM 金鑰區長度無效", "{0}: Invalid NCM key section length", "{0} : Longueur de section de clé NCM invalide", "{0}: Недопустимая длина секции ключа NCM", "{0}: Longitud de sección de clave NCM no válida", "{0}: 無効な NCM キー領域長", "{0}: 잘못된 NCM 키 영역 길이");
		Add("{0}: QMC 音频载荷长度无效", "{0}: QMC 音訊載荷長度無效", "{0}: Invalid QMC audio payload length", "{0} : Longueur de charge utile audio QMC invalide", "{0}: Недопустимая длина аудиоданных QMC", "{0}: Longitud de carga de audio QMC no válida", "{0}: 無効な QMC オーディオペイロード長", "{0}: 잘못된 QMC 오디오 페이로드 길이");
		Add("{0}: {1} 类型未内嵌 EKey（新版 QQ 音乐客户端已将密钥剥离至本地密钥库），请在设置中指定 player_process_db 或提供 EKey。", "{0}: {1} 類型未內嵌 EKey（新版 QQ 音樂用戶端已將金鑰剝離至本機金鑰庫），請在設定中指定 player_process_db 或提供 EKey。", "{0}: {1} type has no embedded EKey (newer QQ Music clients store keys in a local keystore). Please specify player_process_db in Settings or provide an EKey.", "{0} : Le type {1} n'intègre pas d'EKey (les nouveaux clients QQ Music stockent les clés localement). Spécifiez player_process_db dans les paramètres ou fournissez une EKey.", "{0}: Тип {1} не содержит встроенного EKey (новые клиенты QQ Music хранят ключи в локальной базе). Укажите player_process_db в настройках или введите EKey.", "{0}: El tipo {1} no incluye EKey incrustada (los clientes recientes de QQ Music guardan las claves localmente). Especifica player_process_db en Ajustes o proporciona una EKey.", "{0}: {1} 形式には EKey が埋め込まれていません（新しい QQ Music クライアントはキーをローカルキーストアに分離しています）。設定で player_process_db を指定するか EKey を入力してください。", "{0}: {1} 형식에 EKey가 내장되어 있지 않습니다(최신 QQ Music 클라이언트는 키를 로컬 키 저장소에 분리함). 설정에서 player_process_db를 지정하거나 EKey를 입력하세요.");
		Add("{0}: 不支持的 KGM 密钥槽位 ({1})", "{0}: 不支援的 KGM 金鑰插槽 ({1})", "{0}: Unsupported KGM key slot ({1})", "{0} : Emplacement de clé KGM non pris en charge ({1})", "{0}: Неподдерживаемый слот ключа KGM ({1})", "{0}: Ranura de clave KGM no compatible ({1})", "{0}: サポートされていない KGM キースロット ({1})", "{0}: 지원되지 않는 KGM 키 슬롯 ({1})");
		Add("{0}: 不是合法的 KGM/VPR 文件", "{0}: 不是有效的 KGM/VPR 檔案", "{0}: Not a valid KGM/VPR file", "{0} : Fichier KGM/VPR non valide", "{0}: Недопустимый файл KGM/VPR", "{0}: No es un archivo KGM/VPR válido", "{0}: 有効な KGM/VPR ファイルではありません", "{0}: 올바른 KGM/VPR 파일이 아닙니다");
		Add("{0}: 不是合法的 NCM 文件", "{0}: 不是有效的 NCM 檔案", "{0}: Not a valid NCM file", "{0} : Fichier NCM non valide", "{0}: Недопустимый файл NCM", "{0}: No es un archivo NCM válido", "{0}: 有効な NCM ファイルではありません", "{0}: 올바른 NCM 파일이 아닙니다");
		Add("{0}: 文件过短", "{0}: 檔案過短", "{0}: File is too short", "{0} : Fichier trop court", "{0}: Файл слишком короткий", "{0}: Archivo demasiado corto", "{0}: ファイルが短すぎます", "{0}: 파일이 너무 짧습니다");
		Add("{0}: 未找到 QMC v2 尾包或 QMC v1 静态密钥特征", "{0}: 未找到 QMC v2 尾包或 QMC v1 靜態金鑰特徵", "{0}: QMC v2 footer or QMC v1 static key signature not found", "{0} : Pied de page QMC v2 ou signature de clé statique QMC v1 introuvable", "{0}: Не найден хвост QMC v2 или сигнатура статического ключа QMC v1", "{0}: No se encontró el pie QMC v2 ni la firma de clave estática QMC v1", "{0}: QMC v2 フッターまたは QMC v1 静的キー署名が見つかりません", "{0}: QMC v2 푸터 또는 QMC v1 정적 키 시그니처를 찾을 수 없습니다");
		Add("{0}: 未能识别出有效的 KWM 解密密钥", "{0}: 未能識別出有效的 KWM 解密金鑰", "{0}: Failed to identify a valid KWM decryption key", "{0} : Impossible d'identifier une clé de déchiffrement KWM valide", "{0}: Не удалось определить действительный ключ дешифрования KWM", "{0}: No se pudo identificar una clave de descifrado KWM válida", "{0}: 有効な KWM 復号キーを識別できませんでした", "{0}: 유효한 KWM 복호화 키를 식별하지 못했습니다");
		Add("三频段动态压缩器 (FurinaPlayer Multiband)", "三頻段動態壓縮器 (FurinaPlayer Multiband)", "3-Band Dynamic Compressor (FurinaPlayer Multiband)", "Compresseur dynamique 3 bandes (FurinaPlayer Multiband)", "3-полосный динамический компрессор (FurinaPlayer Multiband)", "Compresor dinámico de 3 bandas (FurinaPlayer Multiband)", "3バンド・ダイナミックコンプレッサー (FurinaPlayer Multiband)", "3밴드 다이내믹 컴프레서 (FurinaPlayer Multiband)");
		Add("不支持的私有音频格式: {0}", "不支援的私有音訊格式: {0}", "Unsupported proprietary audio format: {0}", "Format audio propriétaire non pris en charge : {0}", "Неподдерживаемый проприетарный аудиоформат: {0}", "Formato de audio propietario no compatible: {0}", "サポートされていない独自オーディオ形式: {0}", "지원되지 않는 독점 오디오 형식: {0}");
		Add("中央声道相位抵消削弱主唱，保留两侧伴奏。", "中央聲道相位抵消削弱主唱，保留兩側伴奏。", "Center-channel phase cancellation reduces vocals while preserving side accompaniment.", "L'annulation de phase du canal central atténue la voix tout en conservant l'accompagnement stéréo.", "Фазовое подавление центрального канала ослабляет вокал, сохраняя стерео-аккомпанемент.", "La cancelación de fase del canal central atenúa la voz y conserva el acompañamiento lateral.", "センターチャンネルの位相反転でボーカルを抑え、左右の伴奏を残します。", "센터 채널 위상 상쇄로 보컬을 줄이고 양측 반주를 유지합니다.");
		Add("为瘦弱音频注入浑厚饱满的低频支撑。", "為單薄音訊注入渾厚飽滿的低頻支撐。", "Infuses thin audio with rich, full-bodied low-end weight.", "Apporte une assise grave riche et ample aux pistes audio trop fines.", "Наполняет тонкое звучание плотной и глубокой низкочастотной основой.", "Aporta un cuerpo grave rico y profundo a pistas con sonido delgado.", "線の細い音に厚みのある豊かな低域の支えを加えます。", "얇은 사운드에 묵직하고 풍성한 저음 기반을 더해줍니다.");
		Add("二进制文件不存在", "二進位檔案不存在", "Binary file does not exist", "Le fichier binaire n'existe pas", "Бинарный файл не существует", "El archivo binario no existe", "バイナリファイルが存在しません", "바이너리 파일이 존재하지 않습니다");
		Add("亚低音谐波合成 (Audition)", "亞低音諧波合成 (Audition)", "Sub-Bass Harmonic Synthesizer (Audition)", "Synthétiseur d'harmoniques sub-basses (Audition)", "Синтезатор суббасовых гармоник (Audition)", "Sintetizador de armónicos subgraves (Audition)", "サブベース倍音シンセサイザー (Audition)", "서브베이스 하모닉 신시사이저 (Audition)");
		Add("伴奏消人声 (Audition)", "伴奏消人聲 (Audition)", "Vocal Remover / Accompaniment (Audition)", "Suppression vocale / Accompagnement (Audition)", "Подавление вокала / Минус (Audition)", "Eliminador de voz / Acompañamiento (Audition)", "ボーカルリムーバー / 伴奏 (Audition)", "보컬 제거 / 반주 (Audition)");
		Add("偶次谐波软饱和，赋予声音胆机光泽。", "偶次諧波軟飽和，賦予聲音真空管光澤。", "Even-order harmonic soft saturation imparting a warm vacuum-tube sheen.", "Saturation douce d'harmoniques paires offrant une brillance chaleureuse de lampe.", "Мягкое насыщение чётными гармониками придаёт ламповый блеск.", "Saturación suave de armónicos pares que aporta un brillo cálido de válvulas.", "偶数次倍音のソフトサチュレーションで真空管のような艶を付与。", "짝수차 하모닉 소프트 새추레이션으로 진공관 특유의 윤기를 더합니다.");
		Add("全通移相器 LFO 扫频，带来太空流动感。", "全通移相器 LFO 掃頻，帶來太空流動感。", "All-pass phaser LFO sweep for a spacious, floating motion.", "Balayage LFO de phaser passe-tout pour une fluidité spatiale.", "Свип LFO всепропускающего фейзера для космического эффекта движения.", "Barrido LFO de phaser paso-todo para una sensación espacial fluida.", "オールパス・フェイザーの LFO スイープで宇宙的な浮遊感を演出。", "올패스 페이저 LFO 스윕으로 몽환적이고 흐르는 듯한 공간감을 만듭니다.");
		Add("关闭 (直通)", "關閉 (直通)", "Off (Bypass)", "Désactivé (Bypass)", "Выкл. (Байпас)", "Apagado (Bypass)", "オフ (バイパス)", "끄기 (바이패스)");
		Add("创建宿主实例失败：{0}", "建立宿主執行個體失敗：{0}", "Failed to create host instance: {0}", "Échec de la création de l'instance hôte : {0}", "Не удалось создать экземпляр хоста: {0}", "Error al crear la instancia del host: {0}", "ホストインスタンスの作成に失敗しました: {0}", "호스트 인스턴스 생성 실패: {0}");
		Add("动态压缩器 (Soft-Knee)", "動態壓縮器 (Soft-Knee)", "Dynamic Compressor (Soft-Knee)", "Compresseur dynamique (Soft-Knee)", "Динамический компрессор (Soft-Knee)", "Compresor dinámico (Soft-Knee)", "ダイナミックコンプレッサー (Soft-Knee)", "다이내믹 컴프레서 (Soft-Knee)");
		Add("动态去齿音 (FurinaPlayer De-Esser)", "動態去齒音 (FurinaPlayer De-Esser)", "Dynamic De-Esser (FurinaPlayer De-Esser)", "Dé-esseur dynamique (FurinaPlayer De-Esser)", "Динамический де-эссер (FurinaPlayer De-Esser)", "De-Esser dinámico (FurinaPlayer De-Esser)", "ダイナミック・ディエッサー (FurinaPlayer De-Esser)", "다이내믹 디에서 (FurinaPlayer De-Esser)");
		Add("包络跟随带通谐振扫频，随律动自动开合。", "包絡跟隨帶通諧振掃頻，隨律動自動開合。", "Envelope-following resonant bandpass sweep that opens and closes with the groove.", "Balayage passe-bande résonant à suivi d'enveloppe s'ouvrant et se fermant au rythme.", "Резонансный полосовой фильтр с огибающей, раскрывающийся в такт ритму.", "Barrido pasabanda resonante seguidor de envolvente que se abre y cierra con el ritmo.", "エンベロープ追従のレゾナントバンドパス・スイープがグルーヴに合わせて開閉。", "엔벨로프 팔로잉 레조넌트 밴드패스 스윕이 리듬에 맞춰 자동으로 여닫힙니다.");
		Add("升频采样转换 (最高 384kHz)", "升頻取樣轉換 (最高 384kHz)", "Upsampling Converter (Up to 384kHz)", "Convertisseur de suréchantillonnage (jusqu'à 384 kHz)", "Апсемплинг-конвертер (до 384 кГц)", "Conversor de sobremuestreo (hasta 384 kHz)", "アップサンプリングコンバーター (最大 384kHz)", "업샘플링 컨버터 (최대 384kHz)");
		Add("双耳 3D 环绕 (Audition)", "雙耳 3D 環繞 (Audition)", "Binaural 3D Surround (Audition)", "Surround 3D binaural (Audition)", "Бинауральный 3D-звук (Audition)", "Surround 3D binaural (Audition)", "バイノーラル 3D サラウンド (Audition)", "바이노럴 3D 서라운드 (Audition)");
		Add("周期性幅度调制，呈现复古吉他音箱颤音。", "週期性幅度調變，呈現復古吉他音箱顫音。", "Periodic amplitude modulation delivering vintage guitar amp tremolo.", "Modulation d'amplitude périodique offrant un trémolo d'ampli guitare vintage.", "Периодическая амплитудная модуляция с эффектом винтажного гитарного тремоло.", "Modulación de amplitud periódica con trémolo clásico de amplificador de guitarra.", "周期的な振幅変調により、ビンテージギターアンプ風のトレモロを再現。", "주기적인 진폭 변조로 빈티지 기타 앰프 트레몰로 사운드를 구현합니다.");
		Add("增强 65–110 Hz 下潜与打击感。", "增強 65–110 Hz 下潛與打擊感。", "Enhances 65–110 Hz sub-extension and punch.", "Renforce la profondeur et l'impact entre 65 et 110 Hz.", "Усиливает глубину и ударность в диапазоне 65–110 Гц.", "Refuerza la profundidad y pegada entre 65 y 110 Hz.", "65–110 Hz の沈み込みとアタック感を強化。", "65–110 Hz 대역의 깊이감과 타격감을 강화합니다.");
		Add("声场扩展 / M/S 平衡", "音場擴展 / M/S 平衡", "Soundstage Widener / M/S Balance", "Élargissement sonore / Équilibre M/S", "Расширение сцены / Баланс M/S", "Expansión de escena / Balance M/S", "音場拡張 / M/S バランス", "음장 확장 / M/S 밸런스");
		Add("声道矩阵 (2x2 路由)", "聲道矩陣 (2x2 路由)", "Channel Matrix (2x2 Routing)", "Matrice de canaux (Routage 2x2)", "Матрица каналов (маршрутизация 2x2)", "Matriz de canales (Enrutamiento 2x2)", "チャンネルマトリックス (2x2 ルーティング)", "채널 매트릭스 (2x2 라우팅)");
		Add("复古数字", "復古數位", "Retro Digital", "Numérique rétro", "Ретро-цифра", "Digital retro", "レトロデジタル", "레트로 디지털");
		Add("多层立体声微失谐合唱，加厚弦乐与合声层次。", "多層立體聲微失諧合唱，加厚弦樂與合聲層次。", "Multi-voice detuned stereo chorus thickening strings and harmonies.", "Chorus stéréo multicouche légèrement désaccordé pour épaissir cordes et harmonies.", "Многослойный стереохорус с лёгкой расстройкой для плотности струнных и вокала.", "Chorus estéreo multicapa ligeramente desafinado para dar cuerpo a cuerdas y armonías.", "多層ステレオ・デチューンコーラスでストリングスやハーモニーに厚みを付与。", "다층 스테레오 디튠 코러스로 스트링과 하모니의 두께감을 더합니다.");
		Add("夜间舒适", "夜間舒適", "Night Comfort", "Confort nocturne", "Ночной комфорт", "Confort nocturno", "ナイトコンフォート", "야간 컴포트");
		Add("安全真峰值限幅 (FurinaPlayer Limiter)", "安全真峰值限幅 (FurinaPlayer Limiter)", "Safe True-Peak Limiter (FurinaPlayer Limiter)", "Limiteur True-Peak sûr (FurinaPlayer Limiter)", "Безопасный True-Peak лимитер (FurinaPlayer Limiter)", "Limitador True-Peak seguro (FurinaPlayer Limiter)", "セーフ True-Peak リミッター (FurinaPlayer Limiter)", "세이프 트루피크 리미터 (FurinaPlayer Limiter)");
		Add("宿主窗口句柄无效", "宿主視窗控制代碼無效", "Invalid host window handle", "Handle de fenêtre hôte invalide", "Недопустимый дескриптор окна хоста", "Identificador de ventana del host no válido", "ホストウィンドウハンドルが無効です", "호스트 창 핸들이 유효하지 않습니다");
		Add("工作不正常", "運作異常", "Not working properly", "Dysfonctionnement", "Работает некорректно", "No funciona correctamente", "正常に動作していません", "정상 작동하지 않음");
		Add("工作室合唱 (Audition)", "錄音室合唱 (Audition)", "Studio Chorus (Audition)", "Chorus Studio (Audition)", "Студийный хорус (Audition)", "Chorus de estudio (Audition)", "スタジオコーラス (Audition)", "스튜디오 코러스 (Audition)");
		Add("工作正常", "運作正常", "Working properly", "Fonctionne normalement", "Работает нормально", "Funciona correctamente", "正常に動作中", "정상 작동 중");
		Add("左右流动", "左右流動", "Auto-Pan Flow", "Balayage panoramique", "Автопанорама", "Flujo panorámico", "オートパン・フロー", "오토팬 플로우");
		Add("巨蛋体育场 (Audition)", "巨蛋體育場 (Audition)", "Arena Stadium (Audition)", "Stade couvert (Audition)", "Стадион-арена (Audition)", "Estadio Arena (Audition)", "アリーナスタジアム (Audition)", "아레나 스타디움 (Audition)");
		Add("带高频阻尼的乒乓模拟延迟回响。", "帶高頻阻尼的乒乓類比延遲回響。", "Analog ping-pong delay echo with high-frequency damping.", "Écho ping-pong analogique avec amortissement des hautes fréquences.", "Аналоговая пинг-понг задержка с демпфированием высоких частот.", "Eco ping-pong analógico con amortiguación de altas frecuencias.", "高域ダンピング付きのアナログ・ピンポンディレイ。", "고역 댐핑이 적용된 아날로그 핑퐁 딜레이 에코입니다.");
		Add("广播电台母带 (Audition)", "廣播電台母帶 (Audition)", "Broadcast Radio Mastering (Audition)", "Mastering Radio Broadcast (Audition)", "Радиовещательный мастеринг (Audition)", "Masterización de radio (Audition)", "ブロードキャスト・マスタリング (Audition)", "라디오 방송 마스터링 (Audition)");
		Add("强化瞬态冲击力与打击乐边界。", "強化瞬態衝擊力與打擊樂邊界。", "Enhances transient punch and percussive definition.", "Renforce l'attaque des transitoires et la définition des percussions.", "Усиливает атаку транзиентов и чёткость ударных.", "Refuerza el impacto de transitorios y la definición de la percusión.", "トランジェントのアタック感とパーカッションの輪郭を強調。", "트랜지언트 타격감과 타악기의 윤곽을 강화합니다.");
		Add("房间校正 / 耳机 FIR 卷积", "房間校正 / 耳機 FIR 卷積", "Room Correction / Headphone FIR Convolution", "Correction acoustique / Convolution FIR casque", "Коррекция комнаты / FIR-свёртка для наушников", "Corrección de sala / Convolución FIR para auriculares", "ルーム補正 / ヘッドホン FIR コンボリューション", "룸 보정 / 헤드폰 FIR 컨볼루션");
		Add("找不到待转换的音频文件", "找不到待轉換的音訊檔案", "Audio file to convert not found", "Fichier audio à convertir introuvable", "Файл для конвертации не найден", "No se encontró el archivo de audio para convertir", "変換対象のオーディオファイルが見つかりません", "변환할 오디오 파일을 찾을 수 없습니다");
		Add("提升 2.5 kHz 人声存在感并适度收紧低频浑浊。", "提升 2.5 kHz 人聲臨場感並適度收緊低頻混濁。", "Boosts 2.5 kHz vocal presence while gently tightening muddy lows.", "Rehausse la présence vocale à 2,5 kHz tout en resserrant les graves boueux.", "Подчёркивает разборчивость вокала на 2,5 кГц и подбирает гулкий низ.", "Realza la presencia vocal en 2.5 kHz y limpia ligeramente los graves.", "2.5 kHz のボーカル存在感を高め、低域の濁りを適度に引き締めます。", "2.5 kHz 보컬 존재감을 높이고 저역대의 탁함을 적당히 정리합니다.");
		Add("插件不支持编辑器视图（createView 返回空）", "外掛不支援編輯器檢視（createView 傳回空值）", "Plugin does not support editor view (createView returned null)", "Le plugin ne prend pas en charge la vue éditeur (createView a renvoyé null)", "Плагин не поддерживает окно редактора (createView вернул null)", "El plugin no admite vista de editor (createView devolvió nulo)", "プラグインがエディタービューに非対応です（createView が空を返しました）", "플러그인이 편집기 뷰를 지원하지 않습니다 (createView가 null 반환)");
		Add("插件中未找到音频效果类（Audio Module Effect / Fx）", "外掛中未找到音訊效果類（Audio Module Effect / Fx）", "No Audio Module Effect / Fx class found in plugin", "Aucune classe Audio Module Effect / Fx trouvée dans le plugin", "В плагине не найден класс эффектов (Audio Module Effect / Fx)", "No se encontró ninguna clase Audio Module Effect / Fx en el plugin", "プラグイン内にオーディオエフェクトクラス（Audio Module Effect / Fx）が見つかりません", "플러그인에서 오디오 이펙트 클래스(Audio Module Effect / Fx)를 찾을 수 없습니다");
		Add("插件已释放，无法打开界面", "外掛已釋放，無法開啟介面", "Plugin has been disposed; cannot open UI", "Le plugin a été libéré, impossible d'ouvrir l'interface", "Плагин выгружен, невозможно открыть интерфейс", "El plugin ha sido liberado; no se puede abrir la interfaz", "プラグインは解放済みのため画面を開けません", "플러그인이 해제되어 창을 열 수 없습니다");
		Add("插件未返回有效 IPlugView 接口对象", "外掛未傳回有效的 IPlugView 介面物件", "Plugin did not return a valid IPlugView interface", "Le plugin n'a pas renvoyé d'interface IPlugView valide", "Плагин не вернул действительный интерфейс IPlugView", "El plugin no devolvió una interfaz IPlugView válida", "プラグインが有効な IPlugView インターフェースを返しませんでした", "플러그인이 유효한 IPlugView 인터페이스를 반환하지 않았습니다");
		Add("插件界面不支持当前平台（HWND）", "外掛介面不支援目前平台（HWND）", "Plugin UI does not support current platform (HWND)", "L'interface du plugin ne prend pas en charge cette plateforme (HWND)", "Интерфейс плагина не поддерживает текущую платформу (HWND)", "La interfaz del plugin no es compatible con la plataforma actual (HWND)", "プラグイン画面が現在のプラットフォーム（HWND）に非対応です", "플러그인 UI가 현재 플랫폼(HWND)을 지원하지 않습니다");
		Add("插件界面挂载失败（attached 返回 0x{0}）", "外掛介面掛載失敗（attached 傳回 0x{0}）", "Failed to attach plugin UI (attached returned 0x{0})", "Échec de l'attachement de l'interface du plugin (attached a renvoyé 0x{0})", "Не удалось прикрепить интерфейс плагина (attached вернул 0x{0})", "Error al acoplar la interfaz del plugin (attached devolvió 0x{0})", "プラグイン画面のアタッチに失敗しました（attached 戻り値 0x{0}）", "플러그인 UI 연결 실패 (attached 반환값 0x{0})");
		Add("插件路径为空", "外掛路徑為空", "Plugin path is empty", "Le chemin du plugin est vide", "Путь к плагину пуст", "La ruta del plugin está vacía", "プラグインパスが空です", "플러그인 경로가 비어 있습니다");
		Add("播放中途出错：音频输出可能被系统中断，请检查设备后重试。", "播放中途發生錯誤：音訊輸出可能被系統中斷，請檢查裝置後重試。", "Playback error: audio output may have been interrupted by the system. Please check your device and retry.", "Erreur en cours de lecture : la sortie audio a peut-être été interrompue par le système. Vérifiez votre périphérique et réessayez.", "Ошибка во время воспроизведения: аудиовыход мог быть прерван системой. Проверьте устройство и повторите.", "Error durante la reproducción: el sistema pudo interrumpir la salida de audio. Comprueba tu dispositivo e inténtalo de nuevo.", "再生中にエラーが発生しました：システムにより音声出力が中断された可能性があります。デバイスを確認して再試行してください。", "재생 중 오류 발생: 시스템에 의해 오디오 출력이 중단되었을 수 있습니다. 장치를 확인한 후 다시 시도하세요.");
		Add("播放停滞且自动恢复失败，请重新播放或检查音频输出设备。", "播放停滯且自動恢復失敗，請重新播放或檢查音訊輸出裝置。", "Playback stalled and auto-recovery failed. Please restart playback or check your audio output device.", "Lecture bloquée et échec de la récupération automatique. Relancez la lecture ou vérifiez le périphérique audio.", "Воспроизведение зависло, автовосстановление не удалось. Перезапустите трек или проверьте аудиоустройство.", "La reproducción se detuvo y falló la recuperación automática. Reinicia la reproducción o revisa el dispositivo de audio.", "再生が停止し、自動復旧に失敗しました。再生をやり直すか、音声出力デバイスを確認してください。", "재생이 멈추고 자동 복구에 실패했습니다. 다시 재생하거나 오디오 출력 장치를 확인하세요.");
		Add("播放停滞且自动恢复失败：无法重新打开音频文件。", "播放停滯且自動恢復失敗：無法重新開啟音訊檔案。", "Playback stalled and auto-recovery failed: unable to reopen audio file.", "Lecture bloquée et échec de la récupération automatique : impossible de rouvrir le fichier audio.", "Воспроизведение зависло, автовосстановление не удалось: не удалось заново открыть аудиофайл.", "La reproducción se detuvo y falló la recuperación automática: no se pudo reabrir el archivo de audio.", "再生が停止し、自動復旧に失敗しました：オーディオファイルを再度開けません。", "재생이 멈추고 자동 복구에 실패했습니다: 오디오 파일을 다시 열 수 없습니다.");
		Add("播放器输出声音失败：请检查音频输出设备，或到设置中切换输出模式后重试。", "播放器輸出聲音失敗：請檢查音訊輸出裝置，或到設定中切換輸出模式後重試。", "Audio output failed: please check your output device or switch the output mode in Settings and retry.", "Échec de la sortie audio : vérifiez le périphérique ou changez le mode de sortie dans les paramètres.", "Сбой вывода звука: проверьте аудиоустройство или переключите режим вывода в настройках.", "Error de salida de audio: comprueba el dispositivo o cambia el modo de salida en Ajustes y reintenta.", "音声出力に失敗しました：出力デバイスを確認するか、設定で出力モードを切り替えて再試行してください。", "오디오 출력 실패: 출력 장치를 확인하거나 설정에서 출력 모드를 변경한 후 다시 시도하세요.");
		Add("效果渲染失败：{0}", "效果渲染失敗：{0}", "Effect rendering failed: {0}", "Échec du rendu de l'effet : {0}", "Ошибка рендеринга эффекта: {0}", "Error al renderizar el efecto: {0}", "エフェクトのレンダリングに失敗しました: {0}", "이펙트 렌더링 실패: {0}");
		Add("文件不存在或已被移动：{0}", "檔案不存在或已被移動：{0}", "File does not exist or has been moved: {0}", "Le fichier n'existe pas ou a été déplacé : {0}", "Файл не существует или был перемещён: {0}", "El archivo no existe o ha sido movido: {0}", "ファイルが存在しないか、移動されました: {0}", "파일이 없거나 이동되었습니다: {0}");
		Add("旁路音效染色，保持原始信号直通。", "旁路音效染色，保持原始訊號直通。", "Bypasses coloration and passes the raw signal through untouched.", "Contourne la coloration et laisse passer le signal brut intact.", "Отключает окраску звука, пропуская исходный сигнал напрямую.", "Omite la coloración y deja pasar la señal original sin alteraciones.", "エフェクトの着色をバイパスし、原音をそのままスルーします。", "음향 착색을 바이패스하고 원본 신호를 그대로 통과시킵니다.");
		Add("无法作为单曲播放网页地址: {0}", "無法作為單曲播放網頁網址: {0}", "Cannot play web URL as a track: {0}", "Impossible de lire l'URL web comme une piste : {0}", "Невозможно воспроизвести веб-URL как трек: {0}", "No se puede reproducir la URL web como pista: {0}", "Web URL を単曲として再生できません: {0}", "웹 URL을 단일 트랙으로 재생할 수 없습니다: {0}");
		Add("无法加载 DLL (错误代码: {0})", "無法載入 DLL (錯誤碼: {0})", "Failed to load DLL (error code: {0})", "Impossible de charger la DLL (code d'erreur : {0})", "Не удалось загрузить DLL (код ошибки: {0})", "No se pudo cargar la DLL (código de error: {0})", "DLL を読み込めません (エラーコード: {0})", "DLL을 로드할 수 없습니다 (오류 코드: {0})");
		Add("无法定位 .vst3 模块文件（bundle 目录中未找到可加载 DLL）", "無法定位 .vst3 模組檔案（bundle 目錄中未找到可載入 DLL）", "Unable to locate .vst3 module file (no loadable DLL found in bundle)", "Impossible de localiser le module .vst3 (aucune DLL chargeable dans le bundle)", "Не удалось найти файл модуля .vst3 (в пакете нет загружаемой DLL)", "No se pudo localizar el módulo .vst3 (no hay DLL cargable en el paquete)", ".vst3 モジュールファイルが見つかりません（バンドル内に読み込み可能な DLL がありません）", ".vst3 모듈 파일을 찾을 수 없습니다 (번들 폴더에 로드 가능한 DLL 없음)");
		Add("无法播放该音频文件：{0}。解码器不支持此格式或文件已损坏，请更换文件。", "無法播放該音訊檔案：{0}。解碼器不支援此格式或檔案已損壞，請更換檔案。", "Unable to play audio file: {0}. Unsupported format or corrupted file; please try another file.", "Impossible de lire le fichier audio : {0}. Format non pris en charge ou fichier corrompu.", "Не удалось воспроизвести файл: {0}. Формат не поддерживается или файл повреждён.", "No se puede reproducir el archivo: {0}. Formato no compatible o archivo dañado.", "オーディオファイルを再生できません：{0}。非対応形式または破損しているため、別のファイルをお試しください。", "오디오 파일을 재생할 수 없습니다: {0}. 지원되지 않는 형식이거나 손상된 파일입니다.");
		Add("未加载任何插件", "未載入任何外掛", "No plugin loaded", "Aucun plugin chargé", "Плагин не загружен", "Ningún plugin cargado", "プラグインが読み込まれていません", "로드된 플러그인이 없습니다");
		Add("未检测到可用的音频输出设备：播放无法出声。请检查系统声音设置、连接音箱/耳机后重试。", "未偵測到可用的音訊輸出裝置：播放無法出聲。請檢查系統音效設定、連接喇叭/耳機後重試。", "No available audio output device detected. Please check system sound settings or connect speakers/headphones and retry.", "Aucun périphérique de sortie audio détecté. Vérifiez les paramètres audio ou branchez un casque/des haut-parleurs.", "Доступные устройства вывода звука не найдены. Проверьте настройки звука или подключите динамики/наушники.", "No se detectó ningún dispositivo de salida de audio. Revisa los ajustes de sonido o conecta altavoces/auriculares.", "利用可能な音声出力デバイスが検出されません。システムのサウンド設定やスピーカー・ヘッドホンの接続を確認してください。", "사용 가능한 오디오 출력 장치가 감지되지 않았습니다. 시스템 사운드 설정이나 스피커/헤드폰 연결을 확인하세요.");
		Add("柔化响度动态起伏，适合夜深低音量聆听。", "柔化響度動態起伏，適合深夜低音量聆聽。", "Smooths dynamic loudness swings for comfortable late-night low-volume listening.", "Lisse les écarts de dynamique pour une écoute nocturne confortable à faible volume.", "Сглаживает перепады громкости для комфортного ночного прослушивания на малой громкости.", "Suaviza los saltos dinámicos de volumen para escuchar cómodamente de noche.", "音量ダイナミクスの起伏を抑え、深夜の小音量リスニングに適した音にします。", "음량 다이내믹 기복을 부드럽게 다듬어 심야 저음량 감상에 적합합니다.");
		Add("模块不是有效 VST3 插件（缺少 GetPluginFactory 导出）", "模組不是有效的 VST3 外掛（缺少 GetPluginFactory 匯出）", "Module is not a valid VST3 plugin (missing GetPluginFactory export)", "Le module n'est pas un plugin VST3 valide (export GetPluginFactory manquant)", "Модуль не является корректным плагином VST3 (отсутствует экспорт GetPluginFactory)", "El módulo no es un plugin VST3 válido (falta la exportación GetPluginFactory)", "有効な VST3 プラグインではありません（GetPluginFactory エクスポートがありません）", "유효한 VST3 플러그인 모듈이 아닙니다 (GetPluginFactory 내보내기 누락)");
		Add("模块加载失败：{0}（错误码 {1}，请确认插件为 64 位且已安装运行库）", "模組載入失敗：{0}（錯誤碼 {1}，請確認外掛為 64 位元且已安裝執行階段）", "Module load failed: {0} (error {1}; ensure the plugin is 64-bit and required runtimes are installed)", "Échec du chargement du module : {0} (code {1}, vérifiez qu'il est en 64 bits et que les runtimes sont installés)", "Ошибка загрузки модуля: {0} (код {1}; убедитесь, что плагин 64-битный и установлены нужные библиотеки)", "Error al cargar el módulo: {0} (código {1}; verifica que sea de 64 bits y tenga las bibliotecas necesarias)", "モジュールの読み込みに失敗：{0}（エラーコード {1}。64ビット版かつランタイム導入済みか確認してください）", "모듈 로드 실패: {0} (오류 코드 {1}, 64비트 플러그인 및 런타임 설치 여부를 확인하세요)");
		Add("模拟磁带延迟 (Audition)", "類比磁帶延遲 (Audition)", "Analog Tape Delay (Audition)", "Délai à bande analogique (Audition)", "Аналоговая ленточная задержка (Audition)", "Delay de cinta analógica (Audition)", "アナログテープディレイ (Audition)", "아날로그 테이프 딜레이 (Audition)");
		Add("模拟黑胶唱片的温润频响与微弱岁月感。", "模擬黑膠唱片的溫潤頻響與微弱歲月感。", "Emulates the warm frequency response and subtle vintage patina of vinyl records.", "Simule la réponse chaleureuse et la patine subtile des disques vinyles.", "Имитирует тёплую АЧХ и лёгкий винтажный оттенок виниловой пластинки.", "Emula la cálida respuesta en frecuencia y el sutil carácter vintage del vinilo.", "アナログレコードの温かみのある周波数特性とほのかな経年感を再現。", "바이닐 레코드의 따뜻한 주파수 특성과 은은한 세월감을 구현합니다.");
		Add("母带总线粘合 (Audition)", "母帶匯流排黏合 (Audition)", "Master Bus Glue (Audition)", "Cohésion Bus Master (Audition)", "Склейка мастер-шины (Audition)", "Cohesión de bus máster (Audition)", "マスターバス・グルー (Audition)", "마스터 버스 글루 (Audition)");
		Add("深沉低音", "深沉低音", "Deep Bass", "Graves profonds", "Глубокий бас", "Graves profundos", "ディープベース", "딥 베이스");
		Add("清晰人声", "清晰人聲", "Clear Vocals", "Voix claires", "Чистый вокал", "Voces claras", "クリアボーカル", "선명한 보컬");
		Add("温和压缩感与轻微模拟饱滿，使全频段更紧致。", "溫和壓縮感與輕微類比飽滿，使全頻段更緊緻。", "Gentle compression and subtle analog fullness that tightens the entire spectrum.", "Compression douce et légère chaleur analogique resserrant tout le spectre.", "Мягкая компрессия и лёгкая аналоговая плотность собирают весь спектр.", "Compresión suave y ligera calidez analógica para cohesionar todo el espectro.", "穏やかなコンプレッションと微かなアナログの厚みで全帯域を引き締めます。", "부드러운 컴프레션과 은은한 아날로그 질감으로 전 대역을 단단하게 묶어줍니다.");
		Add("温和柔化刺耳高频并润泽中低频。", "溫和柔化刺耳高頻並潤澤中低頻。", "Gently tames harsh highs while enriching low-mids.", "Adoucit les aigus agressifs tout en enrichissant le bas-médium.", "Мягко сглаживает резкие верха и обогащает нижнюю середину.", "Suaviza los agudos estridentes y enriquece los medios-graves.", "耳障りな高域を穏やかに抑え、中低域に潤いを与えます。", "거친 고음을 부드럽게 다듬고 중저음을 윤택하게 합니다.");
		Add("温和衰减 6–8 kHz 齿音尖峰。", "溫和衰減 6–8 kHz 齒音尖峰。", "Gently attenuates harsh 6–8 kHz sibilance peaks.", "Atténue en douceur les pics de sibilance entre 6 et 8 kHz.", "Мягко подавляет пики сибилянтов в диапазоне 6–8 кГц.", "Atenúa suavemente los picos de sibilancia entre 6 y 8 kHz.", "6–8 kHz の歯擦音ピークを穏やかに抑えます。", "6–8 kHz 치찰음 피크를 부드럽게 감쇠합니다.");
		Add("温暖柔和", "溫暖柔和", "Warm & Smooth", "Chaleureux et doux", "Тёплый и мягкий", "Cálido y suave", "ウォーム＆スムーズ", "따뜻하고 부드럽게");
		Add("电子管质感", "真空管質感", "Tube Warmth", "Chaleur lampe", "Ламповый окрас", "Calidez de válvula", "真空管テイスト", "진공관 질감");
		Add("电话音色", "電話音色", "Telephone Tone", "Son téléphone", "Телефонный звук", "Tono telefónico", "テレホンサウンド", "전화기 음색");
		Add("相位扫频", "相位掃頻", "Phaser Sweep", "Balayage Phaser", "Фейзер-свип", "Barrido Phaser", "フェイザースイープ", "페이저 스윕");
		Add("短回声", "短回聲", "Slapback Echo", "Écho court", "Короткое эхо", "Eco corto", "ショートエコー", "짧은 에코");
		Add("短调制延时产生经典喷气式镶边扫频。", "短調變延遲產生經典噴射機鑲邊掃頻。", "Short modulated delay producing classic jet-plane flanger sweeps.", "Délai court modulé produisant un balayage flanger classique.", "Короткая модулированная задержка с классическим эффектом реактивного флэнжера.", "Retardo corto modulado que produce el clásico barrido flanger.", "短い変調ディレイでクラシックなジェット風フランジャーを生み出します。", "짧은 변조 딜레이로 클래식한 제트 플랜저 스윕을 만들어냅니다.");
		Add("磁带抖晃 (Wow/Flutter) 配合暖窄频响。", "磁帶抖晃 (Wow/Flutter) 配合暖窄頻響。", "Tape wow & flutter paired with a warm, narrow frequency response.", "Pleurage et scintillement de bande (Wow/Flutter) avec réponse chaude et étroite.", "Детонация плёнки (Wow/Flutter) в сочетании с тёплой узкой АЧХ.", "Fluctuación de cinta (Wow/Flutter) con respuesta cálida y estrecha.", "テープのワウ・フラッターと温かく狭帯域な特性を再現。", "테이프 와우/플러터와 따뜻하고 좁은 주파수 응답을 결합했습니다.");
		Add("磁带质感", "磁帶質感", "Tape Saturation", "Texture bande", "Магнитная лента", "Textura de cinta", "テープ質感", "테이프 질감");
		Add("空气感激励器 (Audition)", "空氣感激勵器 (Audition)", "Air Exciter (Audition)", "Exciteur d'air (Audition)", "Эксайтер воздуха (Audition)", "Excitador de aire (Audition)", "エアーエキサイター (Audition)", "에어 익사이터 (Audition)");
		Add("立体声声像缓慢周期性左右摆动。", "立體聲聲像緩慢週期性左右擺動。", "Slow, periodic left-to-right stereo panning motion.", "Oscillation panoramique stéréo lente et périodique de gauche à droite.", "Плавное периодическое перемещение стереопанорамы слева направо.", "Movimiento panorámico estéreo lento y periódico de izquierda a derecha.", "ステレオ定位が左右にゆっくりと周期的に揺れ動きます。", "스테레오 패닝이 좌우로 천천히 주기적으로 이동합니다.");
		Add("组件不支持 IAudioProcessor", "元件不支援 IAudioProcessor", "Component does not support IAudioProcessor", "Le composant ne prend pas en charge IAudioProcessor", "Компонент не поддерживает IAudioProcessor", "El componente no admite IAudioProcessor", "コンポーネントが IAudioProcessor に非対応です", "컴포넌트가 IAudioProcessor를 지원하지 않습니다");
		Add("组件初始化失败（initialize 返回 0x{0}）", "元件初始化失敗（initialize 傳回 0x{0}）", "Component initialization failed (initialize returned 0x{0})", "Échec de l'initialisation du composant (initialize a renvoyé 0x{0})", "Ошибка инициализации компонента (initialize вернул 0x{0})", "Error de inicialización del componente (initialize devolvió 0x{0})", "コンポーネントの初期化に失敗しました（initialize 戻り値 0x{0}）", "컴포넌트 초기화 실패 (initialize 반환값 0x{0})");
		Add("经典广播级多段响度提升与磁性中频。", "經典廣播級多段響度提升與磁性中頻。", "Classic broadcast-grade multiband loudness boost with rich, magnetic mids.", "Rehaussement de volume multibande broadcast classique avec médiums chaleureux.", "Классическое вещательное многополосное усиление громкости с бархатной серединой.", "Realce de sonoridad multibanda de radiodifusión clásica con medios magnéticos.", "クラシックな放送局グレードのマルチバンド音圧と艶のある中域を再現。", "클래식 방송국 스타일의 멀티밴드 음압 부스트와 매력적인 중음역을 제공합니다.");
		Add("缺少 GetPluginFactory 导出入口", "缺少 GetPluginFactory 匯出進入點", "Missing GetPluginFactory export entry point", "Point d'entrée exporté GetPluginFactory manquant", "Отсутствует точка входа экспорта GetPluginFactory", "Falta el punto de entrada exportado GetPluginFactory", "GetPluginFactory エクスポートエントリがありません", "GetPluginFactory 내보내기 진입점이 없습니다");
		Add("耳廓空间反射与延迟差营造 3D 环绕感。", "耳廓空間反射與延遲差營造 3D 環繞感。", "Pinna spatial reflections and interaural delays create 3D surround immersion.", "Les réflexions spatiales et écarts de délai créent une immersion surround 3D.", "Пространственные отражения и задержки создают объёмное 3D-звучание.", "Las reflexiones espaciales y retardos interaurales crean una inmersión 3D.", "耳介反射と時間差により立体的な 3D サラウンド感を演出します。", "귓바퀴 공간 반사와 시간차로 입체적인 3D 서라운드감을 형성합니다.");
		Add("耳机自然声場", "耳機自然音場", "Natural Headphone Stage", "Scène casque naturelle", "Естественная сцена наушников", "Escena natural para auriculares", "ナチュラルヘッドホン音場", "자연스러운 헤드폰 음장");
		Add("自动哇音", "自動哇音", "Auto-Wah", "Auto-Wah", "Авто-вау", "Auto-Wah", "オートワウ", "오토 와우");
		Add("自然大空间反射与绵长堂音。", "自然大空間反射與綿長堂音。", "Natural large-hall reflections with lush, lingering decay.", "Réflexions naturelles de grande salle avec réverbération ample et prolongée.", "Естественные отражения большого зала с протяжным послезвучием.", "Reflexiones naturales de gran sala con una cola reverberante prolongada.", "自然な大ホールの反射音と豊かで伸びやかな残響。", "자연스러운 대형 홀의 반사음과 길고 풍성한 잔향을 구현합니다.");
		Add("节奏感立体声短拍回声与反馈衰减。", "節奏感立體聲短拍回聲與回饋衰減。", "Rhythmic stereo slapback echo with feedback decay.", "Écho stéréo rythmique court avec atténuation de rétroaction.", "Ритмичное короткое стерео-эхо с затуханием обратной связи.", "Eco estéreo rítmico corto con decaimiento de retroalimentación.", "リズミカルなステレオ・スラップバックエコーとフィードバック減衰。", "리드미컬한 스테레오 슬랩백 에코와 피드백 감쇠 효과입니다.");
		Add("获取插件 IPlugView 失败: {0}", "取得外掛 IPlugView 失敗: {0}", "Failed to obtain plugin IPlugView: {0}", "Échec de l'obtention de IPlugView du plugin : {0}", "Не удалось получить IPlugView плагина: {0}", "Error al obtener IPlugView del plugin: {0}", "プラグインの IPlugView 取得に失敗しました: {0}", "플러그인 IPlugView 가져오기 실패: {0}");
		Add("虚拟声场与模拟音箱 (FurinaPlayer Virtual Stage)", "虛擬音場與類比喇叭 (FurinaPlayer Virtual Stage)", "Virtual Stage & Speaker Sim (FurinaPlayer Virtual Stage)", "Scène virtuelle et simulation d'enceintes (FurinaPlayer Virtual Stage)", "Виртуальная сцена и эмуляция АС (FurinaPlayer Virtual Stage)", "Escenario virtual y simulación de altavoces (FurinaPlayer Virtual Stage)", "バーチャルステージ & スピーカー再現 (FurinaPlayer Virtual Stage)", "가상 스테이지 및 스피커 시뮬레이션 (FurinaPlayer Virtual Stage)");
		Add("该插件未提供编辑控制器（无法打开自带界面）", "該外掛未提供編輯控制器（無法開啟內建介面）", "Plugin does not provide an edit controller (cannot open native UI)", "Le plugin ne fournit pas de contrôleur d'édition (impossible d'ouvrir l'interface native)", "Плагин не предоставляет контроллер редактирования (невозможно открыть окно)", "El plugin no proporciona un controlador de edición (no se puede abrir su interfaz)", "このプラグインはエディットコントローラーを提供していません（ネイティブ画面を開けません）", "이 플러그인은 편집 컨트롤러를 제공하지 않습니다 (내장 UI를 열 수 없음)");
		Add("超大空间脉冲延时与强氛围包络。", "超大空間脈衝延遲與強氛圍包絡。", "Massive-space impulse delay with rich ambient envelope.", "Délai impulsionnel de très grand espace avec enveloppe atmosphérique prononcée.", "Импульсная задержка огромного пространства с густой атмосферной огибающей.", "Retardo de impulso de espacio masivo con intensa envolvente ambiental.", "超巨大空間のインパルスディレイと濃厚なアンビエント残響。", "초대형 공간 임펄스 딜레이와 짙은 앰비언트 잔향을 구현합니다.");
		Add("轻度自然互馈，缓解耳机头中效应。", "輕度自然互饋，緩解耳機頭中效應。", "Subtle, natural crossfeed to relieve in-head localization on headphones.", "Crossfeed léger et naturel réduisant l'effet de localisation intra-crânienne au casque.", "Лёгкий естественный кроссфид, уменьшающий эффект звука «внутри головы» в наушниках.", "Crossfeed sutil y natural que alivia la sensación de sonido dentro de la cabeza.", "軽度で自然なクロスフィードにより、ヘッドホン特有の頭内定位を和らげます。", "부드럽고 자연스러운 크로스피드로 헤드폰 특유의 두내 정위감을 완화합니다.");
		Add("轻度降采样与位深颗粒感，Lo-Fi 像素韵味。", "輕度降取樣與位元深度顆粒感，Lo-Fi 像素韻味。", "Mild downsampling and bit-depth grit for a Lo-Fi pixel vibe.", "Léger sous-échantillonnage et grain de quantification pour une touche Lo-Fi rétro.", "Лёгкий даунсемплинг и битовая зернистость в духе Lo-Fi.", "Ligero submuestreo y grano de bits para un toque Lo-Fi retro.", "軽度のダウンサンプリングとビットクラッシュによる Lo-Fi ピクセル質感。", "가벼운 다운샘플링과 비트 뎁스 거칠기로 Lo-Fi 레트로 감성을 더합니다.");
		Add("轻度饱和暖度配合细腻高频滚降。", "輕度飽和暖度配合細膩高頻滾降。", "Light saturation warmth paired with a delicate high-frequency roll-off.", "Légère chaleur de saturation associée à une atténuation douce des aigus.", "Лёгкая теплота сатурации с деликатным спадом высоких частот.", "Ligera calidez de saturación con una caída suave de altas frecuencias.", "軽いサチュレーションの温かみと滑らかな高域ロールオフ。", "가벼운 새추레이션의 따뜻함과 섬세한 고역 롤오프를 결합했습니다.");
		Add("载波环形调制，产生赛博金属音色纹理。", "載波環形調變，產生賽博金屬音色紋理。", "Carrier ring modulation creating cybernetic metallic textures.", "Modulation en anneau générant des textures métalliques cybernétiques.", "Кольцевая модуляция несущей для создания кибер-металлических текстур.", "Modulación en anillo de portadora para texturas metálicas futuristas.", "キャリアのリング変調によりサイバーなメタリック質感を生み出します。", "캐리어 링 모듈레이션으로 사이버네틱한 메탈릭 질감을 생성합니다.");
		Add("近场舞台反射配合现场人声高光。", "近場舞台反射配合現場人聲高光。", "Near-field stage reflections paired with live vocal shimmer.", "Réflexions de scène en champ proche et mise en valeur des voix live.", "Ближние отражения сцены с подчёркнутым живым вокалом.", "Reflexiones de escenario cercano con brillo vocal en directo.", "ニアフィールドのステージ反射とライブボーカルの輝きを再現。", "근거리 스테이지 반사와 라이브 보컬의 생동감을 더해줍니다.");
		Add("金属调制", "金屬調變", "Metallic Ring Mod", "Modulation métallique", "Металлическая модуляция", "Modulación metálica", "メタリック変調", "메탈릭 모듈레이션");
		Add("镶边扫频", "鑲邊掃頻", "Flanger Sweep", "Balayage Flanger", "Флэнжер-свип", "Barrido Flanger", "フランジャースイープ", "플랜저 스윕");
		Add("音乐厅", "音樂廳", "Concert Hall", "Salle de concert", "Концертный зал", "Sala de conciertos", "コンサートホール", "콘서트홀");
		Add("颤音律动", "顫音律動", "Tremolo Pulse", "Trémolo rythmique", "Пульсация тремоло", "Pulso de trémolo", "トレモロパルス", "트레몰로 펄스");
		Add("高次谐波激发，赋予高频通透“空气感”。", "高次諧波激發，賦予高頻通透「空氣感」。", "High-order harmonic excitation imparting airy, transparent highs.", "Excitatrice d'harmoniques supérieures offrant des aigus aériens et transparents.", "Возбуждение высших гармоник придаёт верхам прозрачность и «воздух».", "Excitación de armónicos altos para unos agudos transparentes y con aire.", "高次倍音の励起により、澄み切った「エア感」のある高域を付与。", "고차 하모닉 여기로 고역대에 투명하고 탁 트인 '공기감'을 더합니다.");
		Add("黑膠質感", "黑膠質感", "Vinyl Warmth", "Grain vinyle", "Виниловый окрас", "Textura de vinilo", "レコード質感", "바이닐 질감");
		Add("鼓点塑形", "鼓點塑形", "Drum Shaper", "Sculpteur de batterie", "Формирование ударных", "Moldeador de batería", "ドラムシェイパー", "드럼 셰이퍼");
		Add("齿音柔化", "齒音柔化", "De-Ess Smooth", "Adoucisseur de sibilance", "Смягчение сибилянтов", "Suavizado de sibilancia", "歯擦音スムース", "치찰음 완화");
	}
}
