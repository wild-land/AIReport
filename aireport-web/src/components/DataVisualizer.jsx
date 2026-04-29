import { useState, useEffect, useRef } from 'react';
import ReactECharts from 'echarts-for-react';
import './DataVisualizer.css';

export default function DataVisualizer({ dataJson, recommendedChart }) {
  const [data, setData] = useState([]);
  const [currentView, setCurrentView] = useState('table');
  const [config, setConfig] = useState(null);
  const [isFullscreen, setIsFullscreen] = useState(false);

  // ESC 键关闭全屏
  useEffect(() => {
    const handleKeyDown = (e) => {
      if (e.key === 'Escape' && isFullscreen) {
        setIsFullscreen(false);
      }
    };
    document.addEventListener('keydown', handleKeyDown);
    return () => document.removeEventListener('keydown', handleKeyDown);
  }, [isFullscreen]);

  useEffect(() => {
    if (dataJson) {
      try {
        const parsed = typeof dataJson === 'string' ? JSON.parse(dataJson) : dataJson;
        setData(parsed);
        const cfg = analyzeDataStructure(parsed);
        setConfig(cfg);

        // 使用 AI 推荐的图表类型（如果有效）
        if (recommendedChart && cfg.supportedTypes.includes(recommendedChart)) {
          setCurrentView(recommendedChart);
        }
      } catch (err) {
        console.error('Failed to parse data', err);
      }
    }
  }, [dataJson, recommendedChart]);

  // 分析数据结构
  function analyzeDataStructure(data) {
    if (!data || data.length === 0) return null;
    const firstRow = data[0];
    const keys = Object.keys(firstRow);

    let categoryKey = null;
    let valueKeys = [];

    for (const key of keys) {
      const val = firstRow[key];
      if (typeof val === 'number') {
        valueKeys.push(key);
      } else if (!categoryKey) {
        categoryKey = key;
      }
    }

    const supportedTypes = ['table'];
    if (valueKeys.length > 0) {
      supportedTypes.push('bar', 'bar-horizontal', 'line');
      if (valueKeys.length === 1 && categoryKey) {
        supportedTypes.push('pie');
      }
    }
    return { categoryKey, valueKeys, supportedTypes };
  }

  // 生成图表配置
  function getChartOption(type) {
    if (!config) return {};

    const categoryData = config.categoryKey
      ? data.map((item) => item[config.categoryKey])
      : data.map((_, index) => `Row ${index + 1}`);

    const baseOption = {
      tooltip: { trigger: 'axis', axisPointer: { type: 'shadow' } },
      grid: { left: '3%', right: '4%', bottom: '10%', containLabel: true },
      legend: { data: config.valueKeys, bottom: 0 },
    };

    if (type === 'pie') {
      return {
        tooltip: { trigger: 'item', formatter: '{a} <br/>{b} : {c} ({d}%)' },
        legend: { bottom: 0 },
        series: config.valueKeys.map((key) => ({
          name: key,
          type: 'pie',
          radius: '50%',
          data: data.map((item, idx) => ({ value: item[key], name: categoryData[idx] })),
          emphasis: {
            itemStyle: { shadowBlur: 10, shadowOffsetX: 0, shadowColor: 'rgba(0, 0, 0, 0.5)' },
          },
        })),
      };
    } else if (type === 'bar-horizontal') {
      return {
        ...baseOption,
        xAxis: { type: 'value' },
        yAxis: { type: 'category', data: categoryData, axisLabel: { interval: 0, rotate: 0 } },
        series: config.valueKeys.map((key) => ({
          name: key,
          type: 'bar',
          data: data.map((item) => item[key]),
          label: { show: true, position: 'right' },
        })),
      };
    } else if (type === 'line') {
      return {
        ...baseOption,
        xAxis: { type: 'category', data: categoryData, axisLabel: { interval: 0, rotate: 30 } },
        yAxis: { type: 'value' },
        series: config.valueKeys.map((key) => ({
          name: key,
          type: 'line',
          data: data.map((item) => item[key]),
          label: { show: true, position: 'top' },
          smooth: true,
        })),
      };
    } else {
      // bar
      return {
        ...baseOption,
        xAxis: { type: 'category', data: categoryData, axisLabel: { interval: 0, rotate: 30 } },
        yAxis: { type: 'value' },
        series: config.valueKeys.map((key) => ({
          name: key,
          type: 'bar',
          data: data.map((item) => item[key]),
          label: { show: true, position: 'top' },
        })),
      };
    }
  }

  if (!data || data.length === 0) return null;

  // 现代扁平化 SVG 图标
  const icons = {
    table: (
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
        <rect x="3" y="3" width="18" height="18" rx="2" ry="2" />
        <line x1="3" y1="9" x2="21" y2="9" />
        <line x1="3" y1="15" x2="21" y2="15" />
        <line x1="9" y1="3" x2="9" y2="21" />
      </svg>
    ),
    bar: (
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
        <rect x="3" y="10" width="4" height="11" rx="1" />
        <rect x="10" y="3" width="4" height="18" rx="1" />
        <rect x="17" y="7" width="4" height="14" rx="1" />
      </svg>
    ),
    'bar-horizontal': (
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
        <rect x="3" y="3" width="14" height="4" rx="1" />
        <rect x="3" y="10" width="18" height="4" rx="1" />
        <rect x="3" y="17" width="10" height="4" rx="1" />
      </svg>
    ),
    line: (
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
        <polyline points="3 17 9 11 13 15 21 7" />
        <polyline points="17 7 21 7 21 11" />
      </svg>
    ),
    pie: (
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
        <circle cx="12" cy="12" r="9" />
        <path d="M12 3v9l6.36 3.68" />
      </svg>
    ),
    zoom: (
      <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#4b5563" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
        <polyline points="15 3 21 3 21 9" />
        <polyline points="9 21 3 21 3 15" />
        <line x1="21" y1="3" x2="14" y2="10" />
        <line x1="3" y1="21" x2="10" y2="14" />
      </svg>
    ),
  };

  const typeLabels = {
    table: <><span className="icon-wrapper">{icons.table}</span> 表格</>,
    bar: <><span className="icon-wrapper">{icons.bar}</span> 柱状图</>,
    'bar-horizontal': <><span className="icon-wrapper">{icons['bar-horizontal']}</span> 条形图</>,
    line: <><span className="icon-wrapper">{icons.line}</span> 折线图</>,
    pie: <><span className="icon-wrapper">{icons.pie}</span> 饼图</>,
  };

  // 模态框标题 - 纯文字
  const typeTitles = {
    table: '表格',
    bar: '柱状图',
    'bar-horizontal': '条形图',
    line: '折线图',
    pie: '饼图',
  };

  return (
    <div className="data-visualizer">
      {config && config.supportedTypes.length > 1 && (
        <div className="view-controls">
          {config.supportedTypes.map((type) => (
            <button
              key={type}
              className={`view-btn ${currentView === type ? 'active' : ''}`}
              onClick={() => setCurrentView(type)}
            >
              {typeLabels[type] || type}
            </button>
          ))}
        </div>
      )}

      {currentView === 'table' ? (
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                {Object.keys(data[0]).map((key) => (
                  <th key={key}>{key}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {data.map((row, idx) => (
                <tr key={idx}>
                  {Object.entries(row).map(([key, val]) => (
                    <td
                      key={key}
                      style={{
                        textAlign: typeof val === 'number' ? 'right' : 'left',
                      }}
                    >
                      {typeof val === 'number'
                        ? val.toLocaleString(undefined, { minimumFractionDigits: 2 })
                        : val}
                    </td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : (
        <div className="chart-wrapper">
          <button className="chart-zoom-float" title="放大查看" onClick={() => setIsFullscreen(true)}>
            {icons.zoom}
          </button>
          <ReactECharts option={getChartOption(currentView)} style={{ height: '100%', width: '100%' }} />
        </div>
      )}

      {/* 全屏模态框 */}
      {isFullscreen && (
        <div className="chart-modal-overlay" onClick={() => setIsFullscreen(false)}>
          <div className="chart-modal-content" onClick={(e) => e.stopPropagation()}>
            <div className="chart-modal-header">
              <h3>{typeTitles[currentView] || currentView}</h3>
              <button className="modal-close-btn" onClick={() => setIsFullscreen(false)}>
                <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                  <line x1="18" y1="6" x2="6" y2="18" />
                  <line x1="6" y1="6" x2="18" y2="18" />
                </svg>
              </button>
            </div>
            <div className="chart-modal-body">
              <ReactECharts option={getChartOption(currentView)} style={{ height: '100%', width: '100%' }} />
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
