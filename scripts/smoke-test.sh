#!/usr/bin/env bash
# =====================================================================
#  Wen.Workspace 冒烟测试（端到端 HTTP 检查）
#
#  用法：
#    BASE_URL=http://localhost:9091 ADMIN_USER=admin ADMIN_PASS=123456 bash scripts/smoke-test.sh
#  生产经 Nginx 验证：
#    BASE_URL=http://<服务器IP> ADMIN_USER=admin ADMIN_PASS='<密码>' bash scripts/smoke-test.sh
#
#  只做只读检查 + 一次"备份创建→列表→删除"（自动清理），不改业务数据。
#  退出码 0 = 全部通过；非 0 = 有失败项。
# =====================================================================
set -uo pipefail

BASE_URL="${BASE_URL:-http://localhost:9091}"
BASE_URL="${BASE_URL%/}"
ADMIN_USER="${ADMIN_USER:-admin}"
ADMIN_PASS="${ADMIN_PASS:-123456}"

PY="$(command -v python3 || command -v python || true)"
if [[ -z "$PY" ]]; then
    echo "[ERROR] python3/python not found; required for JSON parsing." >&2
    exit 2
fi
if ! command -v curl >/dev/null 2>&1; then
    echo "[ERROR] curl not found." >&2
    exit 2
fi

PASS=0
FAIL=0
TMP_BODY="$(mktemp)"
trap 'rm -f "$TMP_BODY"' EXIT

ok()   { PASS=$((PASS + 1)); echo "  [PASS] $1"; }
bad()  { FAIL=$((FAIL + 1)); echo "  [FAIL] $1"; }

# jget <json-file> <python-expr on d>  -> prints value (empty on error)
jget() {
    "$PY" - "$1" "$2" <<'PY'
import sys, json
try:
    with open(sys.argv[1], 'r', encoding='utf-8-sig') as f:
        d = json.load(f)
    v = eval(sys.argv[2], {"d": d})
    print("" if v is None else v)
except Exception:
    print("")
PY
}

# http_get <path> [token] -> writes body to $TMP_BODY, prints http code
http_get() {
    local path="$1" token="${2:-}"
    local args=(-s -o "$TMP_BODY" -w "%{http_code}" "$BASE_URL$path")
    if [[ -n "$token" ]]; then args+=(-H "Authorization: Bearer $token"); fi
    curl "${args[@]}"
}

# http_post <path> <json> [token] -> writes body to $TMP_BODY, prints http code
http_post() {
    local path="$1" data="$2" token="${3:-}"
    local args=(-s -o "$TMP_BODY" -w "%{http_code}" -X POST "$BASE_URL$path" -H "Content-Type: application/json" -d "$data")
    if [[ -n "$token" ]]; then args+=(-H "Authorization: Bearer $token"); fi
    curl "${args[@]}"
}

echo "== Smoke test against $BASE_URL =="

# 1. 健康检查（匿名）
code="$(http_get /api/health)"
status="$(jget "$TMP_BODY" 'd.get("status")')"
if [[ "$code" == "200" && "$status" == "ok" ]]; then
    ok "GET /api/health -> 200, status=ok"
else
    bad "GET /api/health -> http=$code status=$status"
fi

# 2. 错误密码登录：应返回业务码 500（使用不存在的账号，避免触发 admin 的登录节流）
code="$(http_post /api/Access/UserLogin "{\"userName\":\"__smoke_probe__\",\"password\":\"wrong-password\"}")"
rc="$(jget "$TMP_BODY" 'd.get("code")')"
if [[ "$code" == "200" && "$rc" == "500" ]]; then
    ok "POST /api/Access/UserLogin (bad creds) -> rejected (code=500)"
else
    bad "POST /api/Access/UserLogin (bad creds) -> http=$code code=$rc"
fi

# 3. 正确密码登录
code="$(http_post /api/Access/UserLogin "{\"userName\":\"$ADMIN_USER\",\"password\":\"$ADMIN_PASS\"}")"
TOKEN="$(jget "$TMP_BODY" 'd.get("data")')"
if [[ "$code" == "200" && -n "$TOKEN" ]]; then
    ok "POST /api/Access/UserLogin (admin) -> token received"
else
    bad "POST /api/Access/UserLogin (admin) -> http=$code (check ADMIN_USER/ADMIN_PASS)"
fi

if [[ -z "$TOKEN" ]]; then
    echo "== Abort: cannot continue without token =="
    echo "PASS=$PASS FAIL=$FAIL"
    exit 1
fi

# 4. 未带令牌访问受保护接口 -> 业务码 401
code="$(http_get /api/SysUser/GetCurrentUserInfo)"
rc="$(jget "$TMP_BODY" 'd.get("code")')"
if [[ "$rc" == "401" ]]; then
    ok "GET /api/SysUser/GetCurrentUserInfo (no token) -> 401"
else
    bad "GET /api/SysUser/GetCurrentUserInfo (no token) -> http=$code code=$rc"
fi

# 5. 带令牌访问当前用户信息 -> 200
code="$(http_get /api/SysUser/GetCurrentUserInfo "$TOKEN")"
rc="$(jget "$TMP_BODY" 'd.get("code")')"
if [[ "$rc" == "200" ]]; then
    ok "GET /api/SysUser/GetCurrentUserInfo (token) -> 200"
else
    bad "GET /api/SysUser/GetCurrentUserInfo (token) -> http=$code code=$rc"
fi

# 6. 附件访问鉴权：匿名 401；带 access_token 时不再 401（文件不存在应为 404）
code="$(http_get /uploadFiles/__smoke_nonexistent__.png)"
if [[ "$code" == "401" ]]; then
    ok "GET /uploadFiles/* (anonymous) -> 401"
else
    bad "GET /uploadFiles/* (anonymous) -> http=$code (expected 401)"
fi
code="$(http_get "/uploadFiles/__smoke_nonexistent__.png?access_token=$TOKEN")"
if [[ "$code" == "404" || "$code" == "200" ]]; then
    ok "GET /uploadFiles/*?access_token=... -> authenticated (http=$code)"
else
    bad "GET /uploadFiles/*?access_token=... -> http=$code (expected 404 for missing file)"
fi

# 7. 操作审计：写操作后应能查到记录（SysOperLog 需要权限 1904）
code="$(http_get "/api/SysOperLog/GetList?pageNum=1&pageSize=5" "$TOKEN")"
rc="$(jget "$TMP_BODY" 'd.get("code")')"
total="$(jget "$TMP_BODY" 'd.get("data",{}).get("dataTotal")')"
if [[ "$rc" == "200" && -n "$total" && "$total" -ge 1 ]]; then
    ok "GET /api/SysOperLog/GetList -> 200, audit rows=$total"
else
    bad "GET /api/SysOperLog/GetList -> http=$code code=$rc total=$total"
fi

# 8. 备份：创建 -> 列表 -> 删除（清理自身产物）
code="$(http_post /api/Backup/Create '{}' "$TOKEN")"
rc="$(jget "$TMP_BODY" 'd.get("code")')"
bname="$(jget "$TMP_BODY" 'd.get("data",{}).get("fileName")')"
if [[ "$rc" == "200" && -n "$bname" ]]; then
    ok "POST /api/Backup/Create -> $bname"
else
    bad "POST /api/Backup/Create -> http=$code code=$rc msg=$(jget "$TMP_BODY" 'd.get("messages")')"
fi

if [[ -n "$bname" ]]; then
    code="$(http_get /api/Backup/GetList "$TOKEN")"
    if grep -q "$bname" "$TMP_BODY"; then
        ok "GET /api/Backup/GetList -> contains new backup"
    else
        bad "GET /api/Backup/GetList -> new backup not listed"
    fi
    code="$(http_post /api/Backup/Delete "{\"fileName\":\"$bname\"}" "$TOKEN")"
    rc="$(jget "$TMP_BODY" 'd.get("code")')"
    if [[ "$rc" == "200" ]]; then
        ok "POST /api/Backup/Delete -> cleaned up"
    else
        bad "POST /api/Backup/Delete -> http=$code code=$rc"
    fi
fi

echo "== PASS=$PASS FAIL=$FAIL =="
[[ "$FAIL" -eq 0 ]]
