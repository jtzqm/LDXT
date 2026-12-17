// 轻量静态服务器：托管 dist，SPA fallback，/api 与 /uploadFiles 代理到后端 9091，支持 gzip
const http = require('http');
const fs = require('fs');
const path = require('path');
const zlib = require('zlib');

const DIST = path.join(__dirname, 'src/WorkspaceManagement/WorkspaceManagement/WorkspaceManagement.Web/WebClient/dist');
const BACKEND = 'http://127.0.0.1:9091';
const PORT = 8080;

const MIME = {
  '.html': 'text/html; charset=UTF-8',
  '.js': 'application/javascript; charset=UTF-8',
  '.css': 'text/css; charset=UTF-8',
  '.json': 'application/json; charset=UTF-8',
  '.ico': 'image/x-icon',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.svg': 'image/svg+xml',
  '.woff': 'font/woff',
  '.woff2': 'font/woff2',
  '.ttf': 'font/ttf',
};

function proxy(req, res) {
  const options = {
    hostname: '127.0.0.1', port: 9091,
    path: req.url, method: req.method,
    headers: { ...req.headers, host: '127.0.0.1:9091' }
  };
  const p = http.request(options, pr => {
    res.writeHead(pr.statusCode, pr.headers);
    pr.pipe(res);
  });
  p.on('error', e => { res.writeHead(502); res.end('proxy error: ' + e.message); });
  req.pipe(p);
}

function serveFile(filePath, req, res) {
  // 目录或无扩展名 → 回退到 index.html（SPA 路由）
  try {
    if (fs.existsSync(filePath) && fs.statSync(filePath).isDirectory()) {
      filePath = path.join(filePath, 'index.html');
    }
  } catch (e) { return false; }
  if (!fs.existsSync(filePath)) return false;
  const ext = path.extname(filePath).toLowerCase();
  const gzipPath = filePath + '.gz';
  const acceptGzip = (req.headers['accept-encoding'] || '').includes('gzip');
  const useGzip = acceptGzip && fs.existsSync(gzipPath);
  const stream = fs.createReadStream(useGzip ? gzipPath : filePath);
  const headers = { 'Content-Type': MIME[ext] || 'application/octet-stream' };
  if (useGzip) headers['Content-Encoding'] = 'gzip';
  res.writeHead(200, headers);
  stream.pipe(res);
  return true;
}

const server = http.createServer((req, res) => {
  const urlPath = decodeURIComponent(req.url.split('?')[0]);
  // 代理 API 与上传
  if (urlPath.startsWith('/api/') || urlPath.startsWith('/uploadFiles')) {
    return proxy(req, res);
  }
  let filePath = path.join(DIST, urlPath);
  // 安全：防止路径穿越
  if (!filePath.startsWith(DIST)) { res.writeHead(403); return res.end('forbidden'); }
  if (serveFile(filePath, req, res)) return;
  // SPA fallback
  serveFile(path.join(DIST, 'index.html'), req, res);
});

server.listen(PORT, '0.0.0.0', () => {
  console.log(`Static server (dist + proxy) running on http://localhost:${PORT}`);
  console.log(`Serving: ${DIST}`);
  console.log(`Proxy -> ${BACKEND}`);
});
