# Akademik Tez / Bitirme Projesi Danışmanlık Sistemi

## 1. Entity (Varlıklar ve İlişki)
- **Ana Kayıt (1 — `ThesisProject`):** `dc8f852c-0bf1-44ed-80f8-e068633cfb07`. Başlık, özet/kapsam, danışman ataması, sahiplik (`ClaimTypes.NameIdentifier`), durum ve oluşturulma zamanı.
- **Alt Kayıtlar (N — `ProjectMilestone`):** Başlık, teslim notu/bağlantısı, danışman geri bildirimi, inceleme durumu ve zaman damgası.
- **İlişki ve Sayfalama:** `ThesisProject` -> `ProjectMilestone` 1-N (`Include`); `pageNumber` ve `pageSize` ile `PagedResult<T>`.

## 2. Role (Roller ve Veri Sahipliği)
- `Student` ve `Advisor` (`BCrypt` + JWT).
- Sahiplik: Standart kullanıcı kendi/atanmış projelerine erişir; `advisor@thesis.edu` atanan projeleri inceler.

## 3. State (Durum Akışı)
- Ana kayıt: `Draft` -> `Submitted` -> `InReview` -> `Approved` / `RevisionRequested` -> `Completed`.
- Alt kayıt: `Pending` -> `Approved` / `RevisionRequested`.
- Engellenen geçişler: `Completed` projeye yeni aşama eklenemez; yetkisiz atlamalar engellenir.

## 4. Validation ve İş Kuralları
- FluentValidation (en az 3 kural): Başlık uzunluğu/zorunluluğu, özet sınırı, geçerli durum/referans.
- İş kuralı (`400 BadRequest`): Kilitli/tamamlanmış kayıt üzerinde çakışan güncelleme reddedilir.
- Altyapı: `GlobalExceptionMiddleware`, `RequestTimingMiddleware` (`X-Elapsed-Ms`), Serilog, Scalar (`/scalar`).

## 5. Event (Canlı Olaylar — SignalR)
- Hub/Oda: `/hubs/thesis` (`JoinProjectGroup`).
- Olay: `MilestoneReviewed` tetiklendiğinde `[HH:MM:SS] MilestoneReviewed` olarak canlı güncellenir.

## Çalıştırma
```bash
docker compose up --build
```
