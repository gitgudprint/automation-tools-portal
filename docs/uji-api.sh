#!/usr/bin/env bash
B=http://localhost:5139/api
ADMIN_PASSWORD=${ADMIN_PASSWORD:?Isi dulu ADMIN_PASSWORD sama dengan SeedAdmin:Password}
pass=0; fail=0
cek() {
  if [ "$2" = "$3" ]; then pass=$((pass+1)); echo "OK   $3  $1"; else fail=$((fail+1)); echo "GAGAL $3 (harusnya $2)  $1"; fi
}
req() {
  local m=$1 u=$2 t=$3 d=$4
  local args=(-s -o "$OUT" -w "%{http_code}" -X "$m" "$B$u" -H "Content-Type: application/json")
  [ -n "$t" ] && args+=(-H "Authorization: Bearer $t")
  [ -n "$d" ] && args+=(--data "$d")
  curl "${args[@]}"
}
OUT=$(mktemp)
tok() { req POST /auth/login "" "{\"username\":\"$1\",\"password\":\"$2\"}" >/dev/null; node -e "console.log(JSON.parse(require('fs').readFileSync(process.argv[1],'utf8')).accessToken)" "$OUT"; }

cek "GET /tools tanpa token" 401 "$(req GET /tools)"
cek "register usertest1" 201 "$(req POST /auth/register "" '{"username":"usertest1","password":"pwtest123"}')"
cek "register usertest1 lagi" 409 "$(req POST /auth/register "" '{"username":"usertest1","password":"pwtest123"}')"
cek "login admin password salah" 401 "$(req POST /auth/login "" '{"username":"admin","password":"salah123"}')"
ADMIN=$(tok admin "$ADMIN_PASSWORD"); USER=$(tok usertest1 pwtest123)
cek "GET /tools admin" 200 "$(req GET /tools "$ADMIN")"; echo "     jumlah tool admin: $(node -e "console.log(JSON.parse(require('fs').readFileSync(process.argv[1],'utf8')).length)" "$OUT")"
cek "GET /tools user (belum ada akses)" 200 "$(req GET /tools "$USER")"; echo "     isi: $(cat "$OUT")"
cek "GET /tools/1 user tanpa akses" 403 "$(req GET /tools/1 "$USER")"
cek "POST /tools user biasa" 403 "$(req POST /tools "$USER" '{"name":"Tool X","category":"Lain","url":"https://example.com"}')"
cek "POST /tools data tidak valid" 400 "$(req POST /tools "$ADMIN" '{"name":"  ","category":"","url":"bukan-url","sortOrder":-1}')"; echo "     $(cat "$OUT")"
cek "POST /tools admin" 201 "$(req POST /tools "$ADMIN" '{"name":"Generate Sertifikat","description":"Membuat sertifikat PDF dari daftar peserta.","category":"Training","url":"https://example.com/tools/sertifikat","sortOrder":3,"isActive":true}')"
NEW=$(node -e "console.log(JSON.parse(require('fs').readFileSync(process.argv[1],'utf8')).id)" "$OUT")
cek "PUT /tools/$NEW admin" 200 "$(req PUT /tools/$NEW "$ADMIN" '{"name":"Generate Sertifikat PDF","description":"Membuat sertifikat PDF dari daftar peserta.","category":"Training","url":"https://example.com/tools/sertifikat","sortOrder":3,"isActive":true}')"
cek "PUT /tools/9999" 404 "$(req PUT /tools/9999 "$ADMIN" '{"name":"Apa saja","category":"Lain","url":"https://example.com"}')"
cek "beri akses ke user yang tidak ada" 404 "$(req POST /tools/$NEW/access "$ADMIN" '{"username":"tidakada"}')"
cek "beri akses usertest1" 201 "$(req POST /tools/$NEW/access "$ADMIN" '{"username":"usertest1"}')"
UID_=$(node -e "console.log(JSON.parse(require('fs').readFileSync(process.argv[1],'utf8')).userId)" "$OUT")
cek "beri akses usertest1 lagi" 409 "$(req POST /tools/$NEW/access "$ADMIN" '{"username":"usertest1"}')"
cek "GET akses tool" 200 "$(req GET /tools/$NEW/access "$ADMIN")"
cek "GET /tools user (sudah diberi akses)" 200 "$(req GET /tools "$USER")"; echo "     isi: $(cat "$OUT")"
cek "GET /tools/$NEW user" 200 "$(req GET /tools/$NEW "$USER")"
cek "GET akses tool oleh user biasa" 403 "$(req GET /tools/$NEW/access "$USER")"
cek "DELETE /tools/$NEW user biasa" 403 "$(req DELETE /tools/$NEW "$USER")"
cek "cabut akses" 204 "$(req DELETE /tools/$NEW/access/$UID_ "$ADMIN")"
cek "GET /tools/$NEW user setelah dicabut" 403 "$(req GET /tools/$NEW "$USER")"
cek "DELETE /tools/$NEW admin" 204 "$(req DELETE /tools/$NEW "$ADMIN")"
cek "GET /tools/$NEW setelah dihapus" 404 "$(req GET /tools/$NEW "$ADMIN")"
cek "token rusak" 401 "$(req GET /tools token-rusak)"
echo "Lulus $pass, gagal $fail"
rm -f "$OUT"
