# دليل استخدام أدوات فحص الأسرار (Gitleaks و TruffleHog) — v1.0

تم تثبيت الأداتين على مستوى المستخدم خارج مجلدات المشروع في:
`C:\Users\Geny\AppData\Local\Programs\security-tools`

- **Gitleaks:** الإصدار `8.30.1`
- **TruffleHog:** الإصدار `3.100.1`

---

## ١. فحص مجلد (بدون تاريخ Git)

### Gitleaks
```powershell
gitleaks dir --redact=100 --exit-code 1 "D:\ITI\MVC\final project\Masarak\masarak-pub-candidate"
```
- **`exit 0`:** لا توجد تسريبات.
- **`exit 1`:** تم العثور على تسريب محتمل (يُطبع مخفياً بـ `--redact=100`).

### TruffleHog (وضع عدم التحقق الخارجي الآمن)
```powershell
trufflehog filesystem "D:\ITI\MVC\final project\Masarak\masarak-pub-candidate" --no-verification --fail
```
- **`exit 0`:** لا توجد تسريبات.
- **`exit 183`:** تم العثور على نتيجة مطابقة (استخدم `--no-verification` دائماً لتجنب إرسال أي مفاتيح لمزودين خارجيين).

---

## ٢. فحص تاريخ Git الكامل

```powershell
gitleaks git --redact=100 --exit-code 1 --log-opts=--all .
trufflehog git file://. --no-verification --fail
```

---

## ٣. الفحص المحلي السريع لـ Masarak
```powershell
node scripts/security/scan-secrets.mjs --diff
```
