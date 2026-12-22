using System.Text.Json;

namespace Hma.InitializationDemo;

/// <summary>
/// Генератор автономной HTML-страницы визуализации результатов исследования в памяти (без сохранения файлов на диск).
/// Отрисовывает вкладку этапа сравнения инициализации DE (DE-RI, DE-OP, DE-CM, DE-DU, DE-MH):
/// сводную таблицу с экспортом в CSV, 5 интерактивных боксплотов с переключением бюджета поколений и экспортом в PNG.
/// </summary>
public static class DemoDashboardRenderer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Формирование полного HTML-документа с встроенными данными эксперимента.
    /// </summary>
    public static string Render(Result deResult)
    {
        ArgumentNullException.ThrowIfNull(deResult);

        var payload = new
        {
            dimensions = deResult.Dimensions,
            populationSize = deResult.PopulationSize,
            numberOfRuns = deResult.NumberOfRuns,
            functions = deResult.FunctionNames,
            methods = deResult.MethodHeaders,
            summaries = new Dictionary<string, Dictionary<string, Dictionary<string, MethodSummaryStat>>>
            {
                ["500"] = deResult.Summary500,
                ["1000"] = deResult.Summary1000,
                ["1500"] = deResult.Summary1500
            },
            rawRuns = deResult.RawRuns.Select(r => new
            {
                fn = r.FunctionName,
                method = r.Method,
                run = r.RunIndex,
                f500 = r.Fitness500,
                f1000 = r.Fitness1000,
                f1500 = r.Fitness1500
            }).ToArray()
        };

        var dataJson = JsonSerializer.Serialize(payload, JsonOptions);
        return HtmlTemplate.Replace("__EXPERIMENT_DATA__", dataJson);
    }

    private const string HtmlTemplate = """
<!DOCTYPE html>
<html lang="ru">
<head>
  <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <title>МПА — Демонстрация инициализации по Метрополису–Гастингсу</title>
  <style>
    :root {
      --bg: #f4f6fb;
      --surface: #ffffff;
      --border: #e2e8f0;
      --text: #0f172a;
      --muted: #475569;
      --accent: #0f766e;
      --accent-soft: #ccfbf1;
      --best-bg: #dcfce7;
      --best-text: #166534;
      --shadow: 0 4px 18px rgba(15, 23, 42, 0.06);
    }
    * { box-sizing: border-box; }
    body {
      margin: 0;
      font-family: "Segoe UI", -apple-system, BlinkMacSystemFont, Roboto, Arial, sans-serif;
      background: var(--bg);
      color: var(--text);
      line-height: 1.5;
    }
    header {
      background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%);
      color: #f8fafc;
      padding: 22px 28px;
      box-shadow: 0 2px 12px rgba(15, 23, 42, 0.18);
    }
    .header-top {
      max-width: 1440px;
      margin: 0 auto;
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      align-items: flex-start;
      gap: 16px;
    }
    .title-block {
      max-width: 920px;
    }
    .title-block h1 {
      margin: 0;
      font-size: 23px;
      font-weight: 700;
      letter-spacing: -0.01em;
    }
    .title-block p {
      margin: 8px 0 0 0;
      font-size: 14px;
      color: #cbd5e1;
      line-height: 1.55;
    }
    .title-block strong {
      color: #f8fafc;
      font-weight: 600;
    }
    .meta-badges {
      display: flex;
      flex-wrap: wrap;
      gap: 8px;
      align-self: center;
    }
    .badge {
      background: rgba(255, 255, 255, 0.12);
      border: 1px solid rgba(255, 255, 255, 0.2);
      border-radius: 999px;
      padding: 5px 12px;
      font-size: 12.5px;
      color: #f1f5f9;
      font-weight: 500;
    }
    main {
      max-width: 1440px;
      margin: 0 auto;
      padding: 22px 24px 48px 24px;
    }
    .toolbar {
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: 14px;
      padding: 14px 18px;
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      align-items: center;
      gap: 14px;
      box-shadow: var(--shadow);
      margin-bottom: 20px;
    }
    .control-group {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 10px;
    }
    .control-label {
      font-size: 13px;
      font-weight: 600;
      color: var(--muted);
    }
    .seg-group {
      display: inline-flex;
      background: #f1f5f9;
      padding: 3px;
      border-radius: 10px;
      border: 1px solid var(--border);
    }
    .seg-btn {
      border: none;
      background: transparent;
      color: var(--muted);
      padding: 6px 13px;
      font-size: 13px;
      font-weight: 600;
      border-radius: 7px;
      cursor: pointer;
      transition: all 0.15s;
    }
    .seg-btn.active {
      background: #ffffff;
      color: var(--text);
      box-shadow: 0 1px 4px rgba(15, 23, 42, 0.12);
    }
    .btn-primary {
      background: var(--accent);
      color: #ffffff;
      border: none;
      border-radius: 10px;
      padding: 9px 16px;
      font-size: 13.5px;
      font-weight: 600;
      cursor: pointer;
      display: inline-flex;
      align-items: center;
      gap: 7px;
      transition: filter 0.15s, transform 0.08s;
    }
    .btn-primary:hover { filter: brightness(1.08); }
    .btn-primary:active { transform: translateY(1px); }
    .btn-secondary {
      background: #f8fafc;
      color: #1e293b;
      border: 1px solid #cbd5e1;
      border-radius: 8px;
      padding: 5px 11px;
      font-size: 12.5px;
      font-weight: 600;
      cursor: pointer;
      transition: background 0.15s;
    }
    .btn-secondary:hover { background: #e2e8f0; }
    .legend {
      display: flex;
      flex-wrap: wrap;
      gap: 14px;
      align-items: center;
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: 12px;
      padding: 10px 16px;
      margin-bottom: 20px;
      font-size: 13px;
    }
    .legend-item {
      display: inline-flex;
      align-items: center;
      gap: 7px;
      font-weight: 600;
      color: #1e293b;
    }
    .swatch {
      width: 14px;
      height: 14px;
      border-radius: 4px;
      border: 1.5px solid #1e293b;
      display: inline-block;
    }
    .diamond {
      width: 11px;
      height: 11px;
      background: #facc15;
      border: 1.5px solid #0f172a;
      transform: rotate(45deg);
      display: inline-block;
    }
    .charts-grid {
      display: grid;
      grid-template-columns: repeat(4, 1fr);
      gap: 18px;
      margin-bottom: 26px;
    }
    .chart-card {
      grid-column: span 2;
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: 14px;
      padding: 14px 16px 12px 16px;
      box-shadow: var(--shadow);
      position: relative;
    }
    .chart-card.centered-last {
      grid-column: 2 / span 2;
    }
    @media (max-width: 980px) {
      .charts-grid { grid-template-columns: 1fr; }
      .chart-card, .chart-card.centered-last { grid-column: auto; }
    }
    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 10px;
      margin-bottom: 8px;
    }
    .card-title {
      font-size: 15.5px;
      font-weight: 700;
      margin: 0;
    }
    .scale-tag {
      font-size: 11.5px;
      color: var(--muted);
      background: #f1f5f9;
      padding: 2px 8px;
      border-radius: 999px;
      margin-left: 8px;
      font-weight: 600;
    }
    .canvas-wrap {
      width: 100%;
      aspect-ratio: 16 / 10;
      position: relative;
    }
    canvas.boxplot-canvas {
      width: 100%;
      height: 100%;
      display: block;
      cursor: crosshair;
    }
    .table-card {
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: 14px;
      padding: 18px 20px;
      box-shadow: var(--shadow);
      overflow-x: auto;
    }
    .table-header {
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      align-items: center;
      gap: 12px;
      margin-bottom: 12px;
    }
    .table-card h2 {
      margin: 0;
      font-size: 16.5px;
      font-weight: 700;
    }
    table {
      width: 100%;
      border-collapse: collapse;
      font-size: 13.5px;
    }
    th, td {
      padding: 10px 12px;
      border-bottom: 1px solid var(--border);
      text-align: left;
      white-space: nowrap;
    }
    th {
      background: #f8fafc;
      color: #334155;
      font-weight: 700;
      border-top: 1px solid var(--border);
    }
    td.best-cell {
      background: var(--best-bg);
      color: var(--best-text);
      font-weight: 700;
      border-radius: 6px;
    }
    .tooltip {
      position: fixed;
      pointer-events: none;
      background: rgba(15, 23, 42, 0.95);
      color: #f8fafc;
      padding: 10px 13px;
      border-radius: 10px;
      font-size: 12.5px;
      line-height: 1.5;
      box-shadow: 0 10px 24px rgba(15, 23, 42, 0.32);
      z-index: 999;
      display: none;
      min-width: 205px;
    }
    .tooltip strong { color: #38bdf8; }
  </style>
</head>
<body>
  <header>
    <div class="header-top">
      <div class="title-block">
        <h1>МПА — Демонстрация инициализации по Метрополису–Гастингсу</h1>
        <p>
          Сравнение инициализации популяции с другими популярными методами:
          <strong>DE-RI</strong> (равномерная случайная),
          <strong>DE-OP</strong> (оппозиционная),
          <strong>DE-CM</strong> (хаотическая),
          <strong>DE-DU</strong> (диагональная квазиравномерная) и
          <strong>DE-MH</strong> (Метрополиса–Гастингса).
        </p>
      </div>
      <div class="meta-badges" id="metaBadges"></div>
    </div>
  </header>

  <main>
    <section>
      <div class="toolbar">
        <div class="control-group">
          <span class="control-label">Бюджет поколений:</span>
          <div class="seg-group" id="budgetSelector">
            <button class="seg-btn active" data-budget="500">500</button>
            <button class="seg-btn" data-budget="1000">1000</button>
            <button class="seg-btn" data-budget="1500">1500</button>
          </div>

          <span class="control-label" style="margin-left: 8px;">Шкала Y:</span>
          <div class="seg-group" id="scaleSelector">
            <button class="seg-btn active" data-scale="auto">Авто</button>
            <button class="seg-btn" data-scale="linear">Линейная</button>
            <button class="seg-btn" data-scale="log">Логарифмическая</button>
          </div>
        </div>

        <button class="btn-primary" id="downloadCombinedBtn">
          ⬇ Скачать общий график (PNG)
        </button>
      </div>

      <div class="legend" id="legendBar"></div>
      <div class="charts-grid" id="chartsGrid"></div>

      <div class="table-card">
        <div class="table-header">
          <h2 id="tableTitle">Сводная статистика (av ± sd)</h2>
          <button class="btn-secondary" id="downloadCsvBtn">⬇ Скачать таблицу (CSV)</button>
        </div>
        <table id="summaryTable"></table>
      </div>
    </section>
  </main>

  <div class="tooltip" id="tooltip"></div>

  <script>
    const DATA = __EXPERIMENT_DATA__;

    const METHOD_COLORS = {
      "DE-RI": "#ef4444",
      "DE-OP": "#f97316",
      "DE-CM": "#8b5cf6",
      "DE-DU": "#06b6d4",
      "DE-MH": "#10b981"
    };

    let currentBudget = "500";
    let currentScale = "auto";
    const chartHitBoxes = new Map();

    function formatNumber(val) {
      if (!Number.isFinite(val)) return String(val);
      const abs = Math.abs(val);
      if (abs === 0) return "0.00";
      if (abs < 0.01) return val.toFixed(6);
      if (abs < 1000) return val.toFixed(2);
      return val.toLocaleString("ru-RU", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    function formatAxisTick(val) {
      if (!Number.isFinite(val)) return "";
      const abs = Math.abs(val);
      if (abs === 0) return "0";
      if (abs < 0.01) return val.toFixed(4);
      if (abs < 10) return val.toFixed(2);
      if (abs < 1000) return val.toFixed(0);
      if (abs < 1e6) return (val / 1e3).toFixed(1).replace(/\.0$/, "") + " тыс.";
      if (abs < 1e9) return (val / 1e6).toFixed(1).replace(/\.0$/, "") + " млн";
      return (val / 1e9).toFixed(1).replace(/\.0$/, "") + " млрд";
    }

    function quantile(sorted, q) {
      if (sorted.length === 0) return 0;
      const pos = (sorted.length - 1) * q;
      const base = Math.floor(pos);
      const rest = pos - base;
      if (sorted[base + 1] !== undefined)
        return sorted[base] + rest * (sorted[base + 1] - sorted[base]);
      return sorted[base];
    }

    function computeBoxStats(values) {
      const sorted = [...values].sort((a, b) => a - b);
      const n = sorted.length;
      const mean = sorted.reduce((acc, v) => acc + v, 0) / n;
      const variance = n > 1 ? sorted.reduce((acc, v) => acc + (v - mean) ** 2, 0) / (n - 1) : 0;
      const sd = Math.sqrt(variance);
      const q1 = quantile(sorted, 0.25);
      const median = quantile(sorted, 0.50);
      const q3 = quantile(sorted, 0.75);
      const iqr = q3 - q1;
      const lowFence = q1 - 1.5 * iqr;
      const highFence = q3 + 1.5 * iqr;
      const inliers = sorted.filter(v => v >= lowFence && v <= highFence);
      const whiskerLow = inliers.length > 0 ? inliers[0] : sorted[0];
      const whiskerHigh = inliers.length > 0 ? inliers[inliers.length - 1] : sorted[n - 1];
      const outliers = sorted.filter(v => v < whiskerLow || v > whiskerHigh);
      return {
        min: sorted[0], max: sorted[n - 1],
        q1, median, q3, mean, sd,
        whiskerLow, whiskerHigh, outliers
      };
    }

    function getValuesFor(funcName, method, budget) {
      const key = "f" + budget;
      return DATA.rawRuns
        .filter(r => r.fn === funcName && r.method === method)
        .map(r => r[key]);
    }

    function shouldUseLogScale(allValues) {
      if (currentScale === "linear") return false;
      const positive = allValues.filter(v => v > 0);
      if (positive.length === 0) return false;
      if (currentScale === "log") return allValues.every(v => v > 0);
      const minPos = Math.min(...positive);
      const maxVal = Math.max(...positive);
      return allValues.every(v => v > 0) && (maxVal / Math.max(1e-9, minPos) > 1000 || maxVal > 1e5);
    }

    function drawBoxplot(ctx, width, height, funcName, budget, options = {}) {
      const fontScale = options.fontScale || 1.0;
      const showTitle = options.showTitle ?? false;
      const padLeft = Math.round(78 * fontScale);
      const padRight = Math.round(24 * fontScale);
      const padTop = Math.round((showTitle ? 48 : 18) * fontScale);
      const padBottom = Math.round(42 * fontScale);

      ctx.save();
      ctx.fillStyle = "#ffffff";
      ctx.fillRect(0, 0, width, height);

      const methods = DATA.methods;
      const series = methods.map(m => {
        const vals = getValuesFor(funcName, m, budget);
        return { method: m, values: vals, stats: computeBoxStats(vals), color: METHOD_COLORS[m] || "#64748b" };
      });

      const allVals = series.flatMap(s => s.values);
      const useLog = shouldUseLogScale(allVals);

      const plotW = width - padLeft - padRight;
      const plotH = height - padTop - padBottom;

      let yMin, yMax;
      if (useLog) {
        const logVals = allVals.map(v => Math.log10(Math.max(v, 1e-9)));
        const lo = Math.min(...logVals);
        const hi = Math.max(...logVals);
        const span = Math.max(0.5, hi - lo);
        yMin = lo - span * 0.08;
        yMax = hi + span * 0.10;
      } else {
        const lo = Math.min(...allVals);
        const hi = Math.max(...allVals);
        const span = Math.max(1e-6, hi - lo);
        yMin = Math.max(0, lo - span * 0.08);
        yMax = hi + span * 0.12;
      }

      const toY = (val) => {
        const t = useLog
          ? (Math.log10(Math.max(val, 1e-9)) - yMin) / (yMax - yMin)
          : (val - yMin) / (yMax - yMin);
        return padTop + plotH * (1 - t);
      };

      if (showTitle) {
        ctx.fillStyle = "#0f172a";
        ctx.font = `700 ${Math.round(16 * fontScale)}px "Segoe UI", Arial, sans-serif`;
        ctx.textAlign = "center";
        ctx.fillText(`${funcName} (${budget} поколений${useLog ? ", лог. шкала" : ""})`, padLeft + plotW / 2, Math.round(28 * fontScale));
      }

      // Grid and Y ticks
      const tickCount = 5;
      ctx.strokeStyle = "#cbd5e1";
      ctx.lineWidth = 1 * fontScale;
      ctx.font = `${Math.round(11.5 * fontScale)}px "Segoe UI", Arial, sans-serif`;
      ctx.fillStyle = "#475569";
      ctx.textAlign = "right";
      ctx.textBaseline = "middle";

      for (let i = 0; i <= tickCount; i++) {
        const frac = i / tickCount;
        const y = padTop + plotH * (1 - frac);
        const rawTick = yMin + frac * (yMax - yMin);
        const valTick = useLog ? Math.pow(10, rawTick) : rawTick;

        ctx.save();
        ctx.setLineDash([4 * fontScale, 4 * fontScale]);
        ctx.beginPath();
        ctx.moveTo(padLeft, y);
        ctx.lineTo(padLeft + plotW, y);
        ctx.stroke();
        ctx.restore();

        ctx.fillText(formatAxisTick(valTick), padLeft - 8 * fontScale, y);
      }

      // Axes frame
      ctx.strokeStyle = "#334155";
      ctx.lineWidth = 1.4 * fontScale;
      ctx.strokeRect(padLeft, padTop, plotW, plotH);

      // Y axis title
      ctx.save();
      ctx.translate(Math.round(18 * fontScale), padTop + plotH / 2);
      ctx.rotate(-Math.PI / 2);
      ctx.fillStyle = "#0f172a";
      ctx.font = `600 ${Math.round(12 * fontScale)}px "Segoe UI", Arial, sans-serif`;
      ctx.textAlign = "center";
      ctx.fillText("Лучший фитнес f(x*)", 0, 0);
      ctx.restore();

      // Boxplots
      const step = plotW / methods.length;
      const boxW = Math.min(step * 0.52, 54 * fontScale);
      const hitBoxes = [];

      series.forEach((item, idx) => {
        const cx = padLeft + step * (idx + 0.5);
        const st = item.stats;

        const yQ1 = toY(st.q1);
        const yQ3 = toY(st.q3);
        const yMed = toY(st.median);
        const yMean = toY(st.mean);
        const yLow = toY(st.whiskerLow);
        const yHigh = toY(st.whiskerHigh);

        // Whiskers
        ctx.save();
        ctx.strokeStyle = "#475569";
        ctx.lineWidth = 1.5 * fontScale;
        ctx.setLineDash([4 * fontScale, 3 * fontScale]);
        ctx.beginPath();
        ctx.moveTo(cx, yLow);
        ctx.lineTo(cx, yQ1);
        ctx.moveTo(cx, yQ3);
        ctx.lineTo(cx, yHigh);
        ctx.stroke();
        ctx.restore();

        // Whisker caps
        ctx.strokeStyle = "#475569";
        ctx.lineWidth = 1.6 * fontScale;
        ctx.beginPath();
        ctx.moveTo(cx - boxW * 0.28, yLow);
        ctx.lineTo(cx + boxW * 0.28, yLow);
        ctx.moveTo(cx - boxW * 0.28, yHigh);
        ctx.lineTo(cx + boxW * 0.28, yHigh);
        ctx.stroke();

        // Box Q1..Q3
        const rectTop = Math.min(yQ3, yQ1);
        const rectH = Math.max(2 * fontScale, Math.abs(yQ1 - yQ3));
        ctx.save();
        ctx.fillStyle = item.color;
        ctx.globalAlpha = 0.82;
        ctx.fillRect(cx - boxW / 2, rectTop, boxW, rectH);
        ctx.restore();

        ctx.strokeStyle = "#1e293b";
        ctx.lineWidth = 1.6 * fontScale;
        ctx.strokeRect(cx - boxW / 2, rectTop, boxW, rectH);

        // Median line
        ctx.strokeStyle = "#0f172a";
        ctx.lineWidth = 2.4 * fontScale;
        ctx.beginPath();
        ctx.moveTo(cx - boxW / 2, yMed);
        ctx.lineTo(cx + boxW / 2, yMed);
        ctx.stroke();

        // Outliers
        ctx.fillStyle = "rgba(51, 65, 85, 0.55)";
        st.outliers.forEach(ov => {
          const oy = toY(ov);
          ctx.beginPath();
          ctx.arc(cx, oy, 3.2 * fontScale, 0, Math.PI * 2);
          ctx.fill();
        });

        // Mean diamond
        const dSize = 5.5 * fontScale;
        ctx.fillStyle = "#facc15";
        ctx.strokeStyle = "#0f172a";
        ctx.lineWidth = 1.4 * fontScale;
        ctx.beginPath();
        ctx.moveTo(cx, yMean - dSize);
        ctx.lineTo(cx + dSize, yMean);
        ctx.lineTo(cx, yMean + dSize);
        ctx.lineTo(cx - dSize, yMean);
        ctx.closePath();
        ctx.fill();
        ctx.stroke();

        // X label
        ctx.fillStyle = "#0f172a";
        ctx.font = `600 ${Math.round(12 * fontScale)}px "Segoe UI", Arial, sans-serif`;
        ctx.textAlign = "center";
        ctx.textBaseline = "top";
        ctx.fillText(item.method, cx, padTop + plotH + 10 * fontScale);

        hitBoxes.push({
          x1: cx - step * 0.45,
          x2: cx + step * 0.45,
          y1: padTop,
          y2: padTop + plotH,
          method: item.method,
          stats: st
        });
      });

      ctx.restore();
      return { useLog, hitBoxes };
    }

    function downloadCanvasAsPng(canvas, filename) {
      const link = document.createElement("a");
      link.download = filename;
      link.href = canvas.toDataURL("image/png");
      link.click();
    }

    function downloadSingleChart(funcName, idx) {
      const off = document.createElement("canvas");
      off.width = 1280;
      off.height = 820;
      const ctx = off.getContext("2d");
      drawBoxplot(ctx, off.width, off.height, funcName, currentBudget, { fontScale: 1.55, showTitle: true });
      const safeName = funcName.replace(/[^a-zA-Z0-9а-яА-Я_-]+/g, "_");
      downloadCanvasAsPng(off, `hma_init_${idx + 1}_${safeName}_${currentBudget}.png`);
    }

    function downloadCombinedChart() {
      const off = document.createElement("canvas");
      off.width = 2200;
      off.height = 2250;
      const ctx = off.getContext("2d");

      ctx.fillStyle = "#ffffff";
      ctx.fillRect(0, 0, off.width, off.height);

      ctx.fillStyle = "#0f172a";
      ctx.font = '700 36px "Segoe UI", Arial, sans-serif';
      ctx.textAlign = "center";
      ctx.fillText(
        `Сравнение стратегий инициализации DE (Бюджет: ${currentBudget} поколений, D = ${DATA.dimensions}, прогонов = ${DATA.numberOfRuns})`,
        off.width / 2,
        62
      );

      const cellW = 1040;
      const cellH = 660;
      const positions = [
        [40, 110],
        [1120, 110],
        [40, 810],
        [1120, 810],
        [580, 1510]
      ];

      DATA.functions.slice(0, 5).forEach((fn, idx) => {
        const sub = document.createElement("canvas");
        sub.width = cellW;
        sub.height = cellH;
        const subCtx = sub.getContext("2d");
        drawBoxplot(subCtx, cellW, cellH, fn, currentBudget, { fontScale: 1.45, showTitle: true });
        ctx.drawImage(sub, positions[idx][0], positions[idx][1]);
      });

      downloadCanvasAsPng(off, `de_initialization_all_${currentBudget}.png`);
    }

    function downloadSummaryCsv() {
      const summary = DATA.summaries[currentBudget];
      const headers = ["Функция"];
      DATA.methods.forEach(m => {
        headers.push(`${m} (av)`);
        headers.push(`${m} (sd)`);
      });

      const escapeCsv = (value) => {
        const s = String(value);
        if (s.includes(",") || s.includes('"') || s.includes("\n"))
          return `"${s.replace(/"/g, '""')}"`;
        return s;
      };

      const rows = [headers.map(escapeCsv).join(",")];
      DATA.functions.forEach(fn => {
        const rowMap = summary[fn] || {};
        const cells = [fn];
        DATA.methods.forEach(m => {
          const stat = rowMap[m];
          if (stat) {
            cells.push(stat.av.toFixed(6));
            cells.push(stat.sd.toFixed(6));
          } else {
            cells.push("");
            cells.push("");
          }
        });
        rows.push(cells.map(escapeCsv).join(","));
      });

      const csvContent = "\uFEFF" + rows.join("\r\n");
      const blob = new Blob([csvContent], { type: "text/csv;charset=utf-8;" });
      const url = URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.download = `de_initialization_summary_${currentBudget}.csv`;
      link.click();
      URL.revokeObjectURL(url);
    }

    function renderMetaAndLegend() {
      const meta = document.getElementById("metaBadges");
      meta.innerHTML = `
        <span class="badge">Размерность D = ${DATA.dimensions}</span>
        <span class="badge">Популяция N = ${DATA.populationSize}</span>
        <span class="badge">Независимых прогонов: ${DATA.numberOfRuns}</span>
        <span class="badge">Функций: ${DATA.functions.length}</span>
      `;

      const legend = document.getElementById("legendBar");
      legend.innerHTML = DATA.methods.map(m => `
        <span class="legend-item">
          <span class="swatch" style="background:${METHOD_COLORS[m] || "#64748b"}"></span>
          ${m}
        </span>
      `).join("") + `
        <span class="legend-item" style="margin-left:auto; color:#475569; font-weight:500;">
          <span class="diamond"></span> Среднее значение (Mean) &nbsp;|&nbsp; Жирная линия — медиана
        </span>
      `;
    }

    function renderCharts() {
      const grid = document.getElementById("chartsGrid");
      grid.innerHTML = "";
      chartHitBoxes.clear();

      DATA.functions.forEach((fn, idx) => {
        const card = document.createElement("div");
        card.className = "chart-card" + (idx === DATA.functions.length - 1 && DATA.functions.length % 2 === 1 ? " centered-last" : "");

        card.innerHTML = `
          <div class="card-header">
            <h3 class="card-title">${fn}<span class="scale-tag" id="scale-tag-${idx}"></span></h3>
            <button class="btn-secondary" data-dl="${idx}">⬇ PNG</button>
          </div>
          <div class="canvas-wrap">
            <canvas class="boxplot-canvas" id="canvas-${idx}"></canvas>
          </div>
        `;
        grid.appendChild(card);

        card.querySelector(`[data-dl="${idx}"]`).addEventListener("click", () => downloadSingleChart(fn, idx));
      });

      requestAnimationFrame(() => {
        const dpr = Math.min(window.devicePixelRatio || 1, 2);
        DATA.functions.forEach((fn, idx) => {
          const canvas = document.getElementById(`canvas-${idx}`);
          const rect = canvas.getBoundingClientRect();
          const cssW = Math.max(360, Math.round(rect.width));
          const cssH = Math.max(240, Math.round(rect.height));
          canvas.width = cssW * dpr;
          canvas.height = cssH * dpr;

          const ctx = canvas.getContext("2d");
          ctx.scale(dpr, dpr);
          const { useLog, hitBoxes } = drawBoxplot(ctx, cssW, cssH, fn, currentBudget, { fontScale: 1.0, showTitle: false });

          document.getElementById(`scale-tag-${idx}`).textContent = useLog ? "лог. шкала" : "линейная";
          chartHitBoxes.set(canvas.id, { funcName: fn, hitBoxes });

          canvas.onmousemove = (e) => handleTooltip(e, canvas);
          canvas.onmouseleave = () => { document.getElementById("tooltip").style.display = "none"; };
        });
      });
    }

    function handleTooltip(e, canvas) {
      const info = chartHitBoxes.get(canvas.id);
      const tooltip = document.getElementById("tooltip");
      if (!info) return;

      const rect = canvas.getBoundingClientRect();
      const x = e.clientX - rect.left;
      const y = e.clientY - rect.top;

      const hit = info.hitBoxes.find(b => x >= b.x1 && x <= b.x2 && y >= b.y1 && y <= b.y2);
      if (!hit) {
        tooltip.style.display = "none";
        return;
      }

      const st = hit.stats;
      tooltip.innerHTML = `
        <div><strong>${hit.method}</strong> — ${info.funcName}</div>
        <div>Mean ± SD: ${formatNumber(st.mean)} ± ${formatNumber(st.sd)}</div>
        <div>Медиана: ${formatNumber(st.median)}</div>
        <div>Q1 / Q3: ${formatNumber(st.q1)} / ${formatNumber(st.q3)}</div>
        <div>Min / Max: ${formatNumber(st.min)} / ${formatNumber(st.max)}</div>
      `;
      tooltip.style.display = "block";
      tooltip.style.left = Math.min(window.innerWidth - 250, e.clientX + 16) + "px";
      tooltip.style.top = Math.max(12, e.clientY - 18) + "px";
    }

    function renderSummaryTable() {
      const table = document.getElementById("summaryTable");
      const summary = DATA.summaries[currentBudget];
      document.getElementById("tableTitle").textContent =
        `Сводная статистика — бюджет ${currentBudget} поколений (среднее ± стандартное отклонение, ${DATA.numberOfRuns} прогонов)`;

      let html = "<thead><tr><th>Функция</th>";
      DATA.methods.forEach(m => { html += `<th>${m}</th>`; });
      html += "</tr></thead><tbody>";

      DATA.functions.forEach(fn => {
        const rowMap = summary[fn] || {};
        const avs = DATA.methods.map(m => rowMap[m] ? rowMap[m].av : Number.POSITIVE_INFINITY);
        const minAv = Math.min(...avs);

        html += `<tr><td><strong>${fn}</strong></td>`;
        DATA.methods.forEach(m => {
          const stat = rowMap[m];
          if (!stat) {
            html += "<td>N/A</td>";
            return;
          }
          const isBest = Math.abs(stat.av - minAv) <= Math.max(1e-9, Math.abs(minAv) * 1e-9);
          html += `<td class="${isBest ? "best-cell" : ""}">${formatNumber(stat.av)} ± ${formatNumber(stat.sd)}</td>`;
        });
        html += "</tr>";
      });

      html += "</tbody>";
      table.innerHTML = html;
    }

    function rerenderAll() {
      renderCharts();
      renderSummaryTable();
    }

    document.querySelectorAll("#budgetSelector .seg-btn").forEach(btn => {
      btn.addEventListener("click", () => {
        document.querySelectorAll("#budgetSelector .seg-btn").forEach(b => b.classList.remove("active"));
        btn.classList.add("active");
        currentBudget = btn.dataset.budget;
        rerenderAll();
      });
    });

    document.querySelectorAll("#scaleSelector .seg-btn").forEach(btn => {
      btn.addEventListener("click", () => {
        document.querySelectorAll("#scaleSelector .seg-btn").forEach(b => b.classList.remove("active"));
        btn.classList.add("active");
        currentScale = btn.dataset.scale;
        renderCharts();
      });
    });

    document.getElementById("downloadCombinedBtn").addEventListener("click", downloadCombinedChart);
    document.getElementById("downloadCsvBtn").addEventListener("click", downloadSummaryCsv);
    window.addEventListener("resize", () => renderCharts());

    renderMetaAndLegend();
    rerenderAll();
  </script>
</body>
</html>
""";
}
