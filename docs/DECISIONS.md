# Texnik qarorlar jurnali

Har bir yozuv: sana, qaror, sabab, spec havolasi. Yangi yozuv oxiriga qo‘shiladi. Eski yozuv o‘chirilmaydi, faqat "o‘rniga: L-xx" deb belgilanadi.

Bu repo [KoreanAiTeacher](https://github.com/JohnnySenior/KoreanAiTeacher) (keyinda **KAT**) asosida qurilgan. Uning qarorlari `D-xx` raqami bilan KAT’ning [docs/DECISIONS.md](https://github.com/JohnnySenior/KoreanAiTeacher/blob/main/docs/DECISIONS.md) faylida to‘liq yozilgan. Bu yerda faqat qisqa havola qoldiriladi. Lug‘at’ning o‘z qarorlari `L-01` dan boshlanadi.

## KAT’dan olingan qarorlar

Quyidagilar kodda saqlangan va amal qiladi. Matni KAT’da; bu yerda faqat Lug‘at uchun farqi yoziladi.

| KAT | Mavzu | Lug‘at’dagi holati |
|---|---|---|
| D-01 | Bitta deploy: Api Blazor klientni ham tarqatadi | KAT D-01 dan olingan |
| D-02 | index.html da fingerprint placeholder yo‘q | KAT D-02 dan olingan |
| D-03 | Sessiya: bearer access 1 soat + refresh | KAT D-03 dan olingan. Telegram initData o‘rniga Login Widget va Google; refresh 30 kun; sessiya versiyasi (L-13, L-15) |
| D-05 | Takrorlash algoritmi `ladder-v1` | KAT D-05 dan olingan, o‘zgarishsiz |
| D-06 | Paket lock fayllari ishlatilmaydi | KAT D-06 dan olingan |
| D-07 | Qatlamlar: Contracts, Application, Infrastructure | KAT D-07 dan olingan |
| D-08 | Migratsiyalar ilova ishga tushganda | KAT D-08 dan olingan. Migratsiyalar yangidan: L-12 |
| D-11 | Testlar: xunit v3, real PostgreSQL | KAT D-11 dan olingan (`LUGAT_TEST_POSTGRES`) |
| D-13 | O‘rganish birligi va ikki yo‘nalishli kartochkalar | KAT D-13 dan olingan. O‘rganish birligi — umumiy `LearningItem` (L-22) |
| D-14 | Sessiya rejasi, idempotent javob, undo | KAT D-14 dan olingan. Dars ustuvorligi o‘rniga "fokus" — joriy bo‘lim (L-05, L-24) |
| D-16 | Telegram eslatmalari, outbox | KAT D-16 dan olingan. Shanba dars sloti yo‘q (L-06), tugma oddiy havola (L-07) |
| D-17 | Tashqi tekshiruvdan keyingi tuzatishlar (undo, oflayn javob REL03) | KAT D-17 dan olingan. Import tahriri bandi olib tashlandi |
| D-19 | CI/CD: deploy faqat `main` dan | KAT D-19 dan olingan. Railway loyihasi hali yo‘q (8-bosqich) |
| D-21 | AI: Claude va ChatGPT, almashtirsa bo‘ladigan | KAT D-21 dan olingan |
| D-22 | Zaxira nusxa: har kecha, tiklab tekshiriladi | KAT D-22 dan olingan. Paketda PDF yo‘q: L-08 |
| D-23 | Yozma mashq kartochkadan alohida | KAT D-23 dan olingan. Dars o‘rniga bo‘lim bo‘yicha tanlash |
| D-25 | "Modernist" dizayn | KAT D-25 dan olingan. Telegram mavzusi o‘rniga qurilma sozlamasi: L-11 |
| D-29 | Talaffuz: OpenAI ovozi, serverda kesh | KAT D-29 dan olingan (Azure’dan keyin zaxira) |
| D-30 | Sinov tizimi (TEST01–TEST04) | KAT D-30 dan olingan. Faqat so‘z savollari: L-10. Bo‘lim testi shu dvigatelda: L-28 |
| D-31 | Azure Speech TTS | KAT D-31 dan olingan |
| D-32 | Talaffuz mashqi va Azure baholash | KAT D-32 dan olingan |
| D-36 | Jadvalni yodlash, ustunni yopish | KAT D-36 dan olingan. Kitob o‘rniga jadval raqami bo‘yicha |
| D-37 | Railway’dan tashqari zaxira: haftalik Telegram fayli | KAT D-37 dan olingan. Qabul qiluvchi: L-08 |
| D-38 | Og‘zaki tayyorlik sinovi (TEST02) | KAT D-38 dan olingan. Darsga emas, tanlangan jadvallarga |
| D-39, D-40 | Sinov menyusi, tarix va grafiklar | KAT D-39/D-40 dan olingan. Grammatika, aralash va kitob bandlari olib tashlandi |
| D-41 | Xatolar daftari | KAT D-41 dan olingan. Grammatika bo‘limi olib tashlandi |
| D-42 | Bugun sahifasi faqat hozirgi ish | KAT D-42 dan olingan. Imtihon, dars va grammatika kartalari olib tashlandi |
| D-44 | Eslatma vaqti ro‘yxatdan tanlanadi | KAT D-44 dan olingan (vaqt tanlash qismi). Darslarni qayta taqsimlash olib tashlandi |
| D-45 | Teskari savol kechroq va aralash | KAT D-45 dan olingan |
| D-46 | So‘z qo‘llanishi, o‘zbekcha tuzoqlar, "Qaysi so‘z to‘g‘ri?" | KAT D-46 dan olingan. Hozircha har foydalanuvchiga; katalog darajasiga 2-bosqichda o‘tadi (spec §5.1 `CatalogUsage`) |
| D-47 | Gap zinapoyasi va Tuzoqlar daftari | KAT D-47 dan olingan. Grammatika bandlari promptdan olib tashlandi |
| D-48 | Testlarda soxta soat qat’iy sanadan | KAT D-48 dan olingan |
| D-50 | Ishonchlilik va sarf nazorati | KAT D-50 dan olingan |
| D-51 | Telegram’ga zaxira: katta paket bo‘lsa faqat baza | KAT D-51 dan olingan |
| D-52 | Gap tekshiruvi: hamma xato birdan, izchil baho | KAT D-52 dan olingan. Grammatika maqsadi olib tashlandi |
| D-53 | Tinglash | KAT D-53 dan olingan, lekin v1 da yashirin: L-09 |
| D-54 | Zaif joylar | KAT D-54 dan olingan. Grammatika bandlari olib tashlandi |

**Olib tashlangan va ko‘chirilmagan** (spec §3.1 "Yo‘q"): D-04 (Mini App initData), D-09, D-10 (lug‘at PDF parseri), D-12, D-20, D-24, D-26, D-27, D-28 (grammatika), D-15, D-18, D-43 (dars topshiriqlari va reja), D-33, D-35 (kitob testlari), D-34 (imtihon sanasi), D-49 (TOPIK yozish).

## L-01 · 2026-10-22 · Bosqich 0: KAT’dan nusxa, `Lugat.*` nomlari

KAT `main` (commit `679c5b855853e3823791d2cc96db88a027c4fc65`) git tarixisiz ko‘chirildi (spec §13.1). Loyihalar va namespace’lar `KoreanAiTeacher.*` → `Lugat.*`. `KAT_*` muhit o‘zgaruvchilari `LUGAT_*`, baza foydalanuvchisi `kat` → `lugat`. Ishchi nom "Lug‘at" (spec boshi, Q1); yakuniy brend Johnny tanlaydi.
KAT’ning `docs/` papkasi ko‘chirilmadi: bu repoda o‘z spetsifikatsiyasi va qarorlar jurnali bor.

## L-02 · 2026-10-22 · v1 ga kirmaydigan modullar olib tashlandi

Spec §3.1 dagi "Yo‘q" qismlari kodi, endpoint’lari, sahifalari, testlari va jadvallari bilan olib tashlandi: PDF import va lug‘at parseri (PdfPig paketi ham), grammatika (kitob, bandlar, to‘plamlar, savol-javob), kitobdagi TOPIK testlari va imtihon rejimi, imtihon sanasi va sanog‘i, TOPIK yozish (insho), dars topshiriqlari va dars kalendari, Telegram Mini App kirishi va allow-list. To‘liq ro‘yxat: [CHECKLIST.md](CHECKLIST.md).

## L-03 · 2026-10-22 · Kirish: 1-bosqichgacha oraliq holat (o‘rniga: L-13, L-14)

Mini App initData kirishi (`POST /api/auth/telegram`) va `Telegram:AllowedUserIds` olib tashlandi: Lug‘at Mini App emas va ro‘yxatdan o‘tish ochiq (spec §3.1, §6.3).
- Telegram Login Widget va Google 1-bosqichda qo‘shiladi. Ungacha **production’da kirish yo‘q**; faqat Development’dagi `POST /api/auth/dev` ishlaydi. Klient 404 olsa "Kirish hozircha yopiq" deydi.
- `POST /api/auth/refresh` endi allow-list’ni tekshirmaydi, faqat token muddati va imzosini. O‘chirilgan hisob (`DeletedAt`) tekshiruvi 1-bosqichda qo‘shiladi.
- API testlari faqat `ApiFactory` ichida ro‘yxatdan o‘tadigan `/__test/sign-in` orqali kiradi. U production kodida yo‘q.
- **Ochiq xavf (1-bosqichda yopiladi):** zaxira (`/api/backups/*`) va AI sozlamalari (`/api/ai/provider`, `/api/ai/ping`) KAT’da ikki kishilik ilova uchun edi va har qanday kirgan foydalanuvchiga ochiq. Rollar (spec §5.1, §6.4) kelganda ular `Admin` policy ostiga o‘tadi.

## L-04 · 2026-10-22 · Oraliq so‘z modeli: `WordSense` manbasiz (o‘rniga: L-22)

Import olib tashlangani uchun `WordSense` endi `SourceEntry`/`SourceDocument` ga bog‘lanmaydi: `OwnerId`, `TableNumber`, `Order` (ro‘yxatdagi o‘rni), matn, `IsActive`, `ContentVersion`. `(OwnerId, TableNumber, Order)` unikal.
- So‘zlar `VocabularyService` orqali qo‘shiladi (`AddAsync` — idempotent, har so‘zga ikki karta; `SetActiveAsync`; `UpdateTextAsync` — matn o‘zgarsa `ContentVersion++`, statistika saqlanadi).
- API’da "kitob + jadval" o‘rniga faqat jadval raqami: `/api/vocabulary/tables/{table}`, `StartSessionRequest.TableNumber`, `/api/writing/queue?table=`.
- Production’da hozircha so‘z qo‘shadigan yo‘l yo‘q (katalog 2-bosqichda). Bu model 2–3-bosqichda `CatalogWord` + `LearningItem` bilan almashtiriladi (spec §5.2); "jadval" o‘rnini "bo‘lim" egallaydi.

## L-05 · 2026-10-22 · Sessiya rejasi: dars o‘rniga "fokus"

KAT’da sessiya yaqin darsning so‘zlarini birinchi qo‘yardi (D-14, D-18). Darslar yo‘q, shuning uchun `SessionPlanner` umumiy "fokus" tushunchasini oldi: `PlanCandidate.InFocus`, `PlanRequest.NewOnlyFromFocus` va `Drill`, `SessionItemKind.FocusReview`.
- Hozir fokus — mashq qilinayotgan jadval yoki xatolar daftaridagi so‘zlar (drill: hamma kartasi, muddati kelmaganlari ham, oldinroq javob zinapoyada surmaydi).
- Oddiy sessiyada yangi so‘zlar ro‘yxat tartibida, takrorlash barcha so‘zlardan.
- 3-bosqichda fokus = joriy ochiq bo‘lim: yangi so‘zlar faqat undan, takrorlash barcha ochilgan bo‘limlardan (spec §4.6).

## L-06 · 2026-10-22 · Eslatmalar: shanba dars sloti olib tashlandi

KAT D-16 da shanba 22:00 eslatmasi faqat shu kuni dars bo‘lsa yuborilardi. Darslar yo‘q, shuning uchun slot olib tashlandi: hozircha dushanba–juma 09:30 (foydalanuvchi o‘zgartiradi), dam olish kunlari yo‘q. Xabarda dars va imtihon qatorlari yo‘q.
Spec §8 (har kuni 20:00, kunlarni tanlash, "~M daqiqa") 8-bosqichda qilinadi.

## L-07 · 2026-10-22 · Eslatma tugmasi oddiy havola

Mini App bo‘lmagani uchun bot xabaridagi tugma `web_app` emas, `url` (`Telegram:AppUrl`, bo‘sh bo‘lsa `https://$RAILWAY_PUBLIC_DOMAIN`). U ilovani brauzerda yoki o‘rnatilgan PWA’da ochadi. Test tugmada `web_app` yo‘qligini tekshiradi.

## L-08 · 2026-10-22 · Zaxira: aniq qabul qiluvchi, PDF’siz paket

- Haftalik Telegram nusxasi (D-37) faqat `Backup:TelegramChatId` ga boradi. Allow-list yo‘q, shuning uchun "birinchi foydalanuvchi" zaxira yo‘li ham yo‘q: ochiq ro‘yxatdan o‘tishda bu boshqa odamga butun bazani yuborishi mumkin edi.
- `.dump.zip` paketi endi `database.dump` va `manifest.json` (jadval countlari) dan iborat; asl PDF fayllar yo‘q.

## L-09 · 2026-10-22 · Tinglash yashirin (`Features:Listening=false`)

Spec §3.1: tinglash v1.1 da. Kod saqlandi, lekin `Features:Listening` yoqilmaguncha `/api/listening/*` umuman ro‘yxatdan o‘tmaydi (404) va Mashq menyusida yo‘q. Testlar bayroqni yoqib ishlaydi; o‘chiq holat uchun alohida test bor.

## L-10 · 2026-10-22 · Sinov: faqat so‘z savollari

`TestQuestionKind` dan `GrammarChoice`, `GrammarMeaning`, `BookChoice` olib tashlandi; `TestCategory` = `Vocabulary` | `Oral`. Aralash sinov, kitob testlari, imtihon taymeri va javoblar varaqasi yo‘q. Og‘zaki tayyorlik (D-38) tanlangan jadvallar bilan saqlandi.
Bo‘lim yakuniy testi (spec §4.4, `WordListening` turi bilan) 4-bosqichda shu dvigatelda quriladi.

## L-11 · 2026-10-22 · Klient: Telegram SDK yo‘q

`telegram-web-app.js` yuklanmaydi (spec §6.2). `TelegramInterop` → `BrowserInterop`, `telegram.js` → `app.js` (qurilma ma’lumoti, tebranish, localStorage, nusxalash). Mavzu `prefers-color-scheme` bo‘yicha; `data-theme` ni Sozlamalardagi tanlov keyinroq qo‘yadi. Qurilma tekshiruvi sahifasi Telegram o‘rniga "o‘rnatilgan ilova" va mavzuni ko‘rsatadi. Sarlavha "Lug‘at".

## L-12 · 2026-10-22 · Yangi `Initial` migratsiya

KAT’ning 20 ta migratsiyasi ko‘chirilmadi (spec §5: yangi baza, eski ma’lumot ko‘chirilmaydi). Bitta `Initial` migratsiya: 15 jadval. CI `has-pending-model-changes` bilan tekshiradi.

## L-13 · 2026-10-22 · Kirish: Telegram Login Widget, Google, `UserLogin`, sessiya versiyasi

Spec §5.1, §6.3, §13.2.
- **Model.** `User` endi provayder ID’sini saqlamaydi: `DisplayName`, `Roles` (flags), `ShowRomanization`, `Theme`, `SessionVersion`, `DeletedAt`. Kirish usullari `user_logins` jadvalida: `(Provider, ProviderUserId)` unikal, bitta foydalanuvchida Telegram va Google bo‘lishi mumkin. Telegram ID — `ProviderUserId` (shaxsiy chat ID’si ham shu), Google — `sub` (email emas: u o‘zgarishi mumkin).
- **Telegram Login Widget** (`POST /api/auth/telegram-login`): widget qaytargan barcha maydonlar satr ko‘rinishida (`Dictionary<string,string>`), shuning uchun Telegram yangi maydon qo‘shsa ham hash tekshiruvi buzilmaydi. `secret = SHA256(bot_token)`, `hash = hex(HMAC_SHA256(secret, data_check_string))`, constant-time taqqoslash, `auth_date` ≤ 24 soat va 1 daqiqadan ortiq kelajakda emas. Widget `data-request-access="write"` bilan: bot eslatma yubora olishi uchun alohida /start shart emas (NOT02).
- **Google** (`POST /api/auth/google`): GIS ID token serverda `Microsoft.IdentityModel.JsonWebTokens` bilan tekshiriladi: RS256, Google kalitlari (JWKS, Cache-Control bo‘yicha keshlanadi, noma’lum `kid` bo‘lsa bir marta qayta olinadi), `aud` = `Google:ClientId`, `iss` = accounts.google.com, muddat ilova soati (`TimeProvider`) bo‘yicha. Email faqat `email_verified` bo‘lsa ko‘rsatiladi.
- **Bitta hisob — bitta foydalanuvchi.** Kirish va bog‘lash `login:{provider}:{id}` advisory lock ostida; unikal indeks ham bor. Parallel 5 ta kirish bitta foydalanuvchi yaratadi (test).
- **Hisob bog‘lash** (`POST /api/me/logins`): xuddi kirishdagidek isbot. Boshqa foydalanuvchining logini birlashtirilmaydi (409); shu provayderdan ikkinchi login ham 409.
- **Sessiya versiyasi.** Token faqat `uid` va `sv` (sessiya versiyasi) ni olib yuradi. `SessionGuard` middleware har so‘rovda foydalanuvchini bazadan oladi: o‘chirilgan bo‘lsa yoki `sv` mos kelmasa, token yo‘qdek (401). Chiqish (`POST /api/auth/logout`) va hisobni o‘chirish `SessionVersion++` qiladi — barcha qurilmadagi access va refresh tokenlar darhol to‘xtaydi. Narxi: har so‘rovda bitta PK so‘rovi.
- **Rollar** ham shu yerda bazadan qo‘shiladi, shuning uchun berilgan yoki olingan rol keyingi so‘rovdayoq amal qiladi.
- **Hisobni o‘chirish** (`DELETE /api/me`, spec §5.3): loginlar, so‘zlar, kartalar, javoblar, sessiyalar, sinovlar, mashqlar va eslatma yozuvlari bitta tranzaksiyada o‘chiriladi. `users` qatori anonim holda qoladi (`DisplayName` va rollar tozalanadi, `DeletedAt`), chunki `ai_usage` (keyinchalik to‘lovlar) unga bog‘langan. Xuddi shu Telegram bilan qayta kirilsa — yangi, bo‘sh foydalanuvchi.
- **Eslatmalar** faqat Telegram logini bor foydalanuvchilarga, chat ID loginidan olinadi. Faqat Google bilan kirganlarga Sozlamalarda Telegram’ni bog‘lash taklif qilinadi.

## L-14 · 2026-10-22 · Rollar va birinchi admin

`UserRoles` flags: `Learner`, `Teacher`, `Editor`, `Admin` (spec §5.1). Siyosatlar: `Admin` va `Editor` (admin ham kiradi). Hozir `Admin` ostida: `/api/backups/*`, `/api/ai/budget`, `/api/ai/ping/*` (L-03 dagi ochiq xavf yopildi). `/api/ai/status` va `/api/ai/provider` o‘quvchining o‘ziniki, ochiq qoladi.
Admin paneli (7-bosqich) bo‘lmaguncha birinchi admin konfiguratsiyadan: `Auth:Admins:TelegramUserIds` yoki `Auth:Admins:GoogleSubjects`. Ro‘yxatdagi login kirganda yoki bog‘langanda `Admin` rolini oladi; bu yerda rol hech qachon olib tashlanmaydi.

## L-15 · 2026-10-22 · Klientda refresh token qurilmada saqlanadi

Mini App’da har ochilishda initData bor edi, shuning uchun KAT tokenlarni faqat xotirada saqlardi (D-03). PWA’da bunday manba yo‘q: har ochilishda qayta kirish noqulay. Access token (1 soat) faqat xotirada; refresh token (30 kun, spec §6.3) `localStorage` da (`lugat.refresh`). Xavf: shu qurilmadagi XSS tokenni o‘qishi mumkin. Yumshatish: refresh token chiqishda va hisob o‘chirilganda serverda darhol bekor bo‘ladi (L-13), ilova tashqi skript sifatida faqat Telegram widget va Google GIS’ni yuklaydi. Kerak bo‘lsa keyinroq HttpOnly cookie’ga o‘tish mumkin (bir origin, D-01).

## L-16 · 2026-10-22 · Rate limit

ASP.NET Core RateLimiter (spec §6.4): kirish endpoint’lari (`telegram-login`, `google`, `refresh`, `dev`, `me/logins`) IP bo‘yicha daqiqasiga 10 (`Auth:SignInPerMinute`), sinov boshlash (`POST /api/tests`) foydalanuvchi bo‘yicha soatiga 20 (`Auth:TestStartsPerHour`). Rad etilganda 429 va o‘zbekcha ProblemDetails. AI chegaralari tarif bo‘yicha — 5-bosqich (spec §7.4). Bir nechta instansga o‘tilsa limiter umumiy omborga ko‘chishi kerak (hozir bitta instans, D-08).
Railway proksi ortida `RemoteIpAddress` proksi manzili bo‘lishi mumkin: deployda `ForwardedHeaders` sozlanishi kerak (8-bosqich, CHECKLIST’da).

## L-17 · 2026-10-22 · Katalog modeli va rasmiy ro‘yxat importi

Spec §2, §5.1, §13.3.
- **Modellar:** `CatalogWord` (rasmiy maydonlar + kontent + `Status`, `ContentVersion`, `ReviewedBy/At`, `AiProvider/Model`, `SourceKey`), `CatalogUsage` ("Qaysi so‘z to‘g‘ri?" savollari, so‘z bilan birga tekshiriladi), `Unit` (`Level`, `Number` unikal, `Status`, `WordCount`). Katalog umumiy: egasi yo‘q.
- **Kalit:** `SourceKey = "{daraja}:{so‘z}{omonim}:{품사}"` (spec §2.4: so‘z + omonim + turkum + daraja), unikal indeks. Qayta import faqat chastota o‘rni (`순위`) va izohni (`풀이`) yangilaydi; kontent, tekshiruv holati va bo‘lim o‘zgarmaydi. Faylda yo‘q so‘z o‘chirilmaydi.
- **Fayl:** ustunlar sarlavha bo‘yicha topiladi (`순위`, `단어`/`어휘`, `품사`, `풀이`, `등급`), shuning uchun tartib va qo‘shimcha ustunlar muhim emas; `가다01` dan omonim raqami ajratiladi. `.xls` (2003) va `.xlsx` — ExcelDataReader 3.9.0 (MIT), matnli versiya — tab yoki vergul bilan, UTF-8 yoki CP949. Yaroqsiz qatorlar sabab bilan o‘tkazib yuboriladi (javobda birinchi 20 tasi).
- **Haqiqiy fayl:** avval korean.go.kr ochilmagani uchun tavsif bo‘yicha yozilgan; keyin Johnny asl faylni berdi va u bilan sinaldi (L-27).
- **Kartaga mos emas:** `보`, `의`, `관` (spec §2.2). Bir nechta turkumli yozuv (`명/의`) — hech bo‘lmasa bittasi mos bo‘lsa, o‘rganiladi.
- **Turkum** bazada rasmiy kod bilan (`동`, `명`…); o‘zbekcha nomi (`fe’l`, `ot`…) DTO’da `PosUz`. Namuna fayldagi o‘zbekcha turkumlar kodga o‘giriladi (`fe'l` → `동`), shuning uchun keyingi rasmiy import o‘sha so‘zlarni takrorlamaydi.
- **Apostrof** (spec §2.3): saqlashda `o‘`, `g‘` uchun U+2018, tutuq belgisi uchun U+2019 (`TextNormalizer.Uzbek`); KAT interfeysidagi shakl. Solishtirish avvalgidek `TextNormalizer.Key`.

## L-18 · 2026-10-22 · Bo‘limlarga bo‘lish

Spec §2.2. Admin "Bo‘limlarga bo‘lish" ni bosadi (import avtomatik bo‘lmaydi: admin avval import natijasini ko‘radi).
- Nashr qilingan bo‘limlar va ularning so‘zlari **hech qachon** o‘zgarmaydi. Qolgan barcha kartaga mos so‘zlar chastota bo‘yicha (teng bo‘lsa `SourceKey` bo‘yicha) oxirgi nashr qilingan bo‘limdan keyin 25 tadan qayta joylanadi; qoralama bo‘limlar raqami bo‘yicha qayta ishlatiladi, ortiqchasi o‘chiriladi. Shuning uchun bo‘lishni importdan keyin takrorlash xavfsiz.
- Oxirgi bo‘limda 10 tadan kam so‘z qolsa, oldingi **yangi** bo‘limga qo‘shiladi (u 34 tagacha bo‘lishi mumkin). Oldingi bo‘lim nashr qilingan bo‘lsa, bu so‘zlar bo‘limsiz kutadi ("bo‘limga kirmagan" soni ko‘rsatiladi). To‘liq rasmiy ro‘yxat bir martada import qilinganda bu holat bo‘lmaydi.
- **Nashr tartib bilan:** n-bo‘lim faqat 1…n−1 nashr qilingan bo‘lsa (darajada bo‘shliq qolmasin, ochish ketma-ket — spec §4.2).

## L-19 · 2026-10-22 · AI qoralama, tahrir va tekshirish

Spec §2.3, §2.4.
- **Qoidalar bir joyda** (`CatalogContent`): tarjima — lotin, 1–3 ma’no `; ` bilan; o‘qilishi — faqat lotin harflari; misol — Hangul, ≤ 8 어절, tarjimasi bilan birga; tuzoq va mavzu ixtiyoriy. Muharrir ham, AI ham shu qoidadan o‘tadi (muharrirga 422 va sabab).
- **AI qoralama** (`POST /api/admin/units/{id}/draft`): bir chaqiruvda 10 so‘z (D-46). Prompt’ga so‘zning omonim raqami, turkumi va izohi (ma’noni aniq tanlash uchun) hamda shu va oldingi bo‘limlarning so‘zlari (≤ 400, misollar shulardan bo‘lishi uchun) beriladi. Tarjima, o‘qilish yoki misoli yaroqsiz so‘z **umuman saqlanmaydi** va keyingi chaqiruvda qayta so‘raladi; yaroqsiz tuzoq, mavzu yoki savol alohida tashlanadi. Hech narsa o‘tmasa — 503, bazada o‘zgarish yo‘q. Sahifa endpoint’ni so‘z qolmaguncha qayta chaqiradi (bitta so‘rov daqiqalab ishlamaydi). Bir bo‘lim uchun bir vaqtda bitta qoralama (advisory lock).
- AI sarfi qoralamani boshlagan muharrirning hisobiga yoziladi (`ai_usage`, kunlik limit `Ai:MaxCallsPerUserPerDay`, standart 150). A daraja ≈ 100 chaqiruv. "Iboralar" (`Phrases`) katalogda yozdirilmaydi: spec §2.4 ularni so‘ramaydi.
- **Tekshirish:** qoralama `Draft` bo‘lib qoladi; "Tekshirildi" faqat tarjima, o‘qilish va misol bor bo‘lsa. Tekshirilgan so‘z tahrirlansa ham `Reviewed` qoladi, tekshiruvchi — tahrirlagan muharrir. Nashr qilingan bo‘limdagi so‘zdan majburiy maydonni o‘chirib bo‘lmaydi.
- **`ContentVersion`** har kontent o‘zgarishida oshadi (spec §5.3). Savollar (`CatalogUsage`) so‘zning rasmiy shakli haqida, u esa o‘zgarmaydi; shuning uchun tahrirda savollar eskirgan deb tashlanmaydi — muharrir ularni so‘z bilan birga ko‘radi va keragini olib tashlaydi. `CatalogUsage.ContentVersion` qaysi versiya bilan tekshirilganini saqlaydi.
- Bir vaqtda tahrir: `xmin` versiyasi, eski versiya bilan saqlash — 409.

## L-20 · 2026-10-22 · O‘quvchi API’si 2-bosqichda

`GET /api/levels`, `GET /api/levels/{level}/units`, `GET /api/units/{id}` — faqat nashr qilingan bo‘limlar. Nashr qilinmaganlari faqat son sifatida ("Tez orada", spec §2.4), ularning id’si va so‘zlari serverdan chiqmaydi; `GET /api/units/{draftId}` — 404 (spec §13.3). Bo‘lim qulfi, ochish va progress — 3-bosqich; hozircha nashr qilingan bo‘lim so‘zlari har bir kirgan foydalanuvchiga ko‘rinadi.
Takrorlash hali oraliq `WordSense` modelida (L-04); `CatalogWord` → `LearningItem` → `Card` bog‘lanishi 3-bosqichda.

## L-21 · 2026-10-22 · Namuna seed

`Catalog:SeedSample` (Development’da `true`, production’da yo‘q): ishga tushganda namuna fayl (`content/samples/lugat_A_namuna_50.json`) yuklanadi. Uning kontentini Johnny yozgan va tekshirgan, shuning uchun so‘zlar `Reviewed` ("Namuna fayl"), bo‘lingach to‘liq bo‘limlar tartib bilan nashr qilinadi. Qayta ishga tushirish hech narsani o‘zgartirmaydi; muharrir tegingan so‘zga seed tegmaydi. Development’da dev foydalanuvchi (Telegram ID 1) admin (`Auth:Admins`), kontent sahifasini sinash uchun.

## L-22 · 2026-10-22 · `LearningItem`: umumiy o‘rganish birligi

Spec §5.2, §13.4. Oraliq `WordSense` (L-04) `LearningItem` ga aylantirildi (`learning_items`).
- **Shakl:** `Kind` (`Catalog`/`Personal`), `CatalogWordId?` (unikal), `OwnerId?`, `UnitId?`, `Order`, `Korean`, `KoreanNote`, `Uzbek`, `IsActive`, `ContentVersion`. Check constraint: katalog elementida so‘z bor va egasi yo‘q, shaxsiyda aksincha (spec §5.2 dagi "ikki nullable FK + check" varianti). V1 da faqat `Catalog` yaratiladi.
- **Katalog elementi umumiy:** bitta katalog so‘zi — bitta element, hamma foydalanuvchi uchun. Kartalar, javoblar, sessiyalar, yozma mashq, gap tekshiruvi `LearningItemId` ga bog‘lanadi. "Foydalanuvchining so‘zlari" — unda kartasi bor faol elementlar (`LearnerItems.Of`). Karta noyobligi spec’dagidek: `(OwnerId, LearningItemId, Direction)`; shaxsiy "qo‘llanish" (`WordUsage`) — `(OwnerId, LearningItemId)`.
- **Sinxronlash** (`LearningItemSync`): bo‘lim nashr qilinganda elementlar yaratiladi; nashrdan keyin so‘z tahrirlansa elementning matni yangilanadi va `ContentVersion` oshadi (kartalar va statistika saqlanadi, spec §5.3). Bitta bo‘limda bir xil yozilgan so‘zlarga `KoreanNote` (izoh yoki turkum) qo‘yiladi (spec §2.2). Ishga tushishda elementlari to‘liq bo‘lmagan nashr qilingan bo‘limlar to‘ldiriladi (2-bosqichda nashr qilinganlar uchun).
- **Tartib:** `Order = daraja × 1 000 000 + bo‘lim × 1 000 + o‘rni` — kurs tartibi, yangi so‘zlar shu tartibda.
- **"Jadval" → "bo‘lim":** API va sahifalarda jadval raqami o‘rniga `UnitId` va "A-3" yorlig‘i (`/api/vocabulary/units/{unitId}/usage`, `/api/writing/queue?unit=`, `CreateTestRequest.UnitIds`, `StartSessionRequest.UnitId`). `/api/vocabulary/tables*` va `VocabularyService` olib tashlandi.
- **Migratsiya `LearningItems`:** `word_senses` o‘chiriladi; unga bog‘langan oraliq mashq ma’lumoti (kartalar, javoblar, sessiyalar, yozma, gap tekshiruvlari, shaxsiy qo‘llanish) ham tozalanadi — u production’ga hech qachon chiqmagan, umumiy elementlarga ko‘chirib bo‘lmaydi.
- Kartochkadagi tuzoq: avval katalogning tekshirilgan `TrapUz`, bo‘lmasa foydalanuvchining AI qo‘llanishi (D-46).

## L-23 · 2026-10-22 · Bo‘lim progressi va qulf

Spec §4.2, §5.1, §5.3. `UserUnitProgress` (`user_unit_progress`, `(UserId, UnitId)` unikal): `Open`/`Passed`, yozuv yo‘q — qulflangan.
- **Faqat server ochadi** (`UnitProgressService.SyncAsync`, har o‘qishda): yangi foydalanuvchiga A-1; o‘tilgan bo‘limdan keyingisi — nashr qilinishi bilan (keyinroq nashr qilinsa ham, keyingi kirishda ochiladi). Darajaning oxirgi bo‘limidan keyin — keyingi darajaning 1-bo‘limi, agar o‘sha darajaning barcha bo‘limlari nashr qilingan bo‘lsa. Parallel so‘rovlar unikal indeks bilan himoyalangan.
- **Qulflangan bo‘lim:** `GET /api/units/{id}`, `POST /api/units/{id}/open` va bo‘lim drill’i — **403** ("Avval A-1-bo‘limni tugating."); nashr qilinmagan — 404 (L-20). Ro‘yxatda qulflangan bo‘lim ko‘rinadi (raqami, so‘zlar soni, mavzulari), so‘zlari emas.
- **Bo‘limni ochish** (`POST /api/units/{id}/open`, idempotent, foydalanuvchi bo‘yicha lock): yo‘q kartalar yaratiladi, `StartedAt` qo‘yiladi. Sahifa birinchi ochilganda klient shuni chaqiradi; bo‘lim drill’i ham shu orqali o‘tadi.
- `PassAsync(user, unit, by, score)` — 4-bosqichdagi test uchun: `Passed`, eng yaxshi ball, keyingi bo‘lim ochiladi. Hozir faqat testlarda chaqiriladi; klient bo‘limni "o‘tdi" deb yubora olmaydi.

## L-24 · 2026-10-22 · Kunlik takrorlash va bo‘lim drill’i

Spec §4.3, §4.6.
- **Kunlik takrorlash** (`POST /api/sessions` bo‘limsiz): barcha ochilgan bo‘limlarning muddati kelgan kartalari teng huquqli (bo‘lim ustuvorligi yo‘q); yangi so‘zlar faqat joriy (`Open`) bo‘limlardan. Planner’da faqat yangi kartalar "fokus"da, shuning uchun takrorlash bo‘limga bog‘lanmaydi.
- **Bo‘lim drill’i** (`StartSessionRequest.UnitId`): shu bo‘limning barcha kartalari, muddati kelmaganlari ham (D-36 dagidek); erta javob zinapoyada surmaydi.
- `GET /api/today`: muddati kelganlar (barcha bo‘limlar), joriy bo‘limdagi yangi kartalar va davom ettiriladigan bo‘lim (`CurrentUnit` — eng uzoqdagi ochiq bo‘lim).

## L-25 · 2026-10-22 · Navigatsiya va sahifalar

Spec §4.2, §4.3, §4.7. Pastki panel: **Bosh sahifa · Bo‘limlar · Takrorlash · Mashq · Profil**.
- Bo‘limlar (`/bolimlar`): daraja tablari, qulf/ochiq ("12/25 boshlangan")/tugallangan (eng yaxshi ball), 3 ta mavzu tegi. Qulflangan bo‘lim bosilsa: "Avval N-1-bo‘limni tugating"; navbatdagi qulflangan bo‘limda "Bilaman" tugmasi o‘chiq holda (4-bosqich).
- Bo‘lim sahifasi (`/bolimlar/{id}`): 4 qadam. Jadval — KAT D-36 jadvali (ustunni yopish, taymer), so‘z bosilsa talaffuz, misol, tuzoq, turkum; lotincha o‘qilishi profil sozlamasiga qarab. Kartochka — bo‘lim drill’i. Mashqlar — yozma (shu bo‘lim tanlangan holda), "Qaysi so‘z to‘g‘ri?". Test — 4-bosqichda (tugma o‘chiq).
- Takrorlash tabi `/takrorlash` (kartochka sahifasi): faol mashg‘ulot bo‘lmasa "Takrorlashni boshlash".
- "Sinov" tabdan chiqdi: Mashq sahifasidan ("Sinovlar"). Profil — Sozlamalar sahifasi.
- "Qaysi so‘z to‘g‘ri?" mashqi hali foydalanuvchining AI qo‘llanishidan (D-46); katalogning tekshirilgan savollariga (`CatalogUsage`) o‘tkazish — keyingi bosqichlarda (CHECKLIST).

## L-26 · 2026-10-22 · Rasmiy ro‘yxat — matnli fayl

Johnny: rasmiy hujjat `.txt` ko‘rinishida. Matnli o‘qish kengaytirildi (L-17 ga qo‘shimcha):
- Kodlash: BOM bo‘yicha UTF-16 (Excel "Unicode text") yoki UTF-8, aks holda UTF-8, bo‘lmasa CP949.
- Ajratuvchi: tab, vergul yoki (ikkalasi bo‘lmasa) bo‘shliqlar. Bo‘shliq bilan ajratilganda izohdagi bo‘shliqlar qayta birlashtiriladi, izohi yo‘q qator ham to‘g‘ri o‘qiladi (izoh ustuni turkum va daraja orasida bo‘lsa).
- Sarlavha bo‘lmasa: qatorlarning ≥ 80% raqam bilan boshlanib A/B/C bilan tugasa, rasmiy tartib (순위 단어 품사 풀이 등급) deb o‘qiladi; aks holda 422.
- Asl fayl (CP949, tab, sarlavhali) bilan sinaldi: L-27.

## L-27 · 2026-10-22 · Asl rasmiy fayl: 순위siz so‘zlar

Johnny asl faylni berdi; repoda `content/official/eohwi-mokrok-2003.txt` (KOGL 1, manbasi `content/official/README.md` da). Format: CP949, tab, sarlavha `순위 단어 품사 풀이 등급`, 5,965 qator (A 982 · B 2,111 · C 2,872). Test (`Catalog/OfficialListTests`) aynan shu fayl bilan.
- **68 so‘zda 순위 bo‘sh** (63 tasi atoqli ot `고`: 서울, 경주, 경복궁…; qolgani 구십, 깍두기, 그렇게…). Ular ro‘yxatning qismi, tashlanmaydi: `FreqRank` endi ixtiyoriy (migratsiya `OptionalRank`), bo‘lishda daraja ichida chastotali so‘zlardan keyin turadi. Bo‘sh emas, lekin son bo‘lmagan 순위 — avvalgidek xato.
- **Yangi turkumlar:** `고` (atoqli ot) va `불` (tasniflanmagan: 걔, 그래서, 이렇게 — so‘zlashuv shakllari). Ikkalasi kartaga mos (spec §2.2 faqat `보/의/관` ni chiqaradi); o‘zbekcha nomlari qo‘shildi.
- Bir xil yozilgan omonimlar haqiqatda bor (A: `가다01 동` va `가다01 보`) — alohida yozuv, yordamchisi kartaga kirmaydi (spec §2.2).
- **Natija:** kartaga mos so‘zlar A 904 → **36 bo‘lim** (oxirgisi 29 so‘z; spec’dagi "≈ 33" taxmin edi), B 2,043 → 82, C 2,786 → 112.

## L-28 · 2026-10-23 · Bo‘lim testi va "Bilaman"

Spec §4.4, §4.5, §13.5.
- **Model:** alohida `UnitTestAttempt` jadvali o‘rniga mavjud `TestRun` (D-30): `Purpose` (`Practice`/`UnitFinal`/`UnitSkip`), `UnitId`, `PassMark` (test tuzilganda `ceil(savollar × Units:PassPercent)`), `Passed`, `OpenedUnitId`. Javob berish, yakunlash, natijani yashirish (TEST03), xatolar daftari — umumiy. Eski sinovlar migratsiyada `Practice`.
- **API:** `POST /api/units/{id}/tests` (`kind: Final|Skip`, klient tanlagan `Id` — idempotent), `POST /api/unit-tests/{id}/answers`, `POST /api/unit-tests/{id}/finish` (spec §11); `/api/tests/{id}/…` ham ishlaydi.
- **Savollar** (`UnitTestGenerator`): har so‘zdan bittadan, aralash tartibda; 25 so‘zda 10 `WordMeaning`, 10 `WordKorean`, 5 `WordListening`, boshqa hajmlarda shu nisbatda (5 dan 1 tasi tinglash). Har urinish tasodifiy (yangi tartib, tur taqsimoti va distraktorlar); D-45 dagi "vaqtdan seed" qayta topshirishni bir xil qilib qo‘yardi, shuning uchun tasodifiy seed.
- **Distraktorlar:** shu va oldingi nashr qilingan bo‘limlardan, avval bir xil turkumdan. Hech qachon: bir xil yozilgan so‘z (omonim) va ma’nolaridan biri mos keladigan so‘z (sinonim) — ma’nolar `;` va `,` bo‘yicha bo‘linadi, qavs ichi hisobga olinmaydi ("men (do‘stona)" = "men"). Variantlar serverda aralashtiriladi.
- **Tinglash:** savolda so‘z matni yo‘q; yozuv `GET /api/tests/{id}/questions/{index}/audio` dan (server `BaseForm` dagi matnni o‘qiydi, u klientga chiqmaydi). Ovoz xizmati bo‘lmasa tinglash savollari ma’no savollariga almashtiriladi va testda ogohlantirish yoziladi.
- **Yakunlash** (`TestService.FinishAsync`): test bo‘yicha advisory lock + bitta tranzaksiya — `Finished` va natija birga. Qayta yuborilsa yoki parallel kelsa natija bir marta qo‘llanadi (`Passed` allaqachon bor). Yakuniy test: urinish soni va eng yaxshi ball; o‘tsa bo‘lim `Passed`, keyingisi ochiladi. Test kartochka jadvalini o‘zgartirmaydi (TEST04); xatolar daftarida manba "bo‘lim testi".
- **"Bilaman":** faqat foydalanuvchining ochiq bo‘limidan keyingi qulflangan, nashr qilingan bo‘lim (`UnitSummaryDto.CanSkip`); boshqasiga 403. Bir bo‘lim uchun kuniga `Units:SkipAttemptsPerDay` (3) — foydalanuvchining vaqt zonasidagi kun, 4-chisi 429. O‘tmasa bo‘lim qulflangan qoladi.
- **"Bilaman" o‘tilganda kartalar:** bo‘lim ochiladi, kartalar yaratiladi. To‘g‘ri javob berilgan so‘zning ikkala kartasi `Review`, 1-bosqich (1 kun), `DueAt = hozir + 1 kun` — yangi kartaga "Oson" bergandagi holat; `IndependentSuccessDays` 0, chunki variant tanlash mustaqil eslash emas (TEST04). Xato javob berilganlari `New`. Bo‘lim `Passed` (`SkipTest`), keyingisi ochiladi.
- UI: bo‘lim sahifasining 4-qadami, Bo‘limlar sahifasidagi "Bilaman", test natijasida o‘tdi/o‘tmadi, "Keyingi bo‘limga o‘tish", "Xato qilgan N ta so‘zni takrorlash" (shu so‘zlar bilan drill), "Testni qayta topshirish". Tabriklash sokin, konfettisiz.

## L-29 · 2026-10-23 · "Qaysi so‘z to‘g‘ri?" — katalog savollari

Spec §3.1 ("kontent katalog darajasida, umumiy, bepul"). Mashq va qo‘llanish testi endi avval katalogning tekshirilgan savollarini (`CatalogUsage`) ishlatadi; foydalanuvchining AI qo‘llanishi (D-46) faqat katalogda savoli yo‘q so‘zlar uchun qoladi ("Tayyorlash" ularni so‘raydi). Katalog savoli bor so‘z uchun AI chaqirilmaydi (BUD04).

## L-30 · 2026-10-23 · Premium, qo‘lda to‘lov, promo-kodlar

Spec §7, §13.6.
- **Model:** `Subscription` (`Plan`, `StartsAt`, `EndsAt`, `Source`, `PaymentId`), `Payment` (klient tanlagan `Id`, summa, kutilgan narx, chegirma, komissiya, `Confirmed`/`Refunded`), `PromoCode` (katta harfda saqlanadi — katta-kichik harf farqsiz unikal), `User.PaymentCode` ("L-7K3Q": 0/O, 1/I/L siz 4 belgi, unikal, Premium sahifasi birinchi ochilganda yaratiladi). Hisob o‘chirilsa to‘lov va obunalar buxgalteriya uchun qoladi (foydalanuvchi qatori anonim), to‘lov kodi tozalanadi.
- **Premium = hozir amal qilayotgan obuna** (`StartsAt ≤ now < EndsAt`), faqat serverda (`PremiumService`). Admin avtomatik premium emas.
- **Premium funksiyalar** (spec §7.1) endpoint filtri `RequirePremium()` bilan 403, `type: "premium-required"`, `detail: "Bu funksiya Premium’da."`: talaffuz baholash (`SpeakingService` ichida ham — og‘zaki sinov javoblari shu orqali), og‘zaki sinov yaratish, xatolar daftari, zaif joylar, gap zinapoyasi, tuzoqlar daftari, AI gap tekshiruvi (`/api/practice`), tinglash (v1.1). Bepul: bo‘limlar, jadval, kartochka, takrorlash, bo‘lim testlari, "Bilaman", yozma mashq, "Qaysi so‘z to‘g‘ri?" (katalog savollari), TTS, statistika; katalogdagi tuzoq izohi bepul (`Premium:TrapNotesFree`).
- **AI faqat Premium’da** (spec §7.4): `AiGateway` har chaqiruvdan oldin tekshiradi — Premium o‘quvchi, muharrir yoki admin (katalog qoralamasi va ulanishni tekshirish uchun). Bepul o‘quvchida AI xarajati 0: yozma mashq AI’siz tekshiradi ("Premium’da" izohi bilan), mashq sinovi gapli savollar o‘rniga variantli savollar tuzadi, shaxsiy "Tayyorlash" 403. Kunlik limit: Premium 60 (`Ai:MaxCallsPerUserPerDay`), muharrir/admin 300 (`Ai:MaxCallsPerEditorPerDay`), talaffuz 60 (`Ai:Tts:MaxAssessPerUserPerDay`).
- **Narxlar** konfiguratsiyada (`Premium:Plans`, standart oylik ₩5,000, 3 oylik ₩12,000), sinov muddati `Premium:TrialDays` (standart 0) — yangi foydalanuvchiga `Trial` obuna.
- **To‘lovni qayd etish** (`POST /api/admin/payments`, faqat admin): foydalanuvchi kod/ism/username/email bo‘yicha topiladi (`GET /api/admin/users?q=`); yangi muddat hozirgi Premium tugagan joydan boshlanadi (ikki to‘lov qo‘shiladi). Kutilgan narx = tarif × (1 − chegirma), komissiya = to‘langan summa × komissiya % (faqat o‘qituvchi promo-kodida), butun vonga yaxlitlanadi. Bir xil `Id` qayta yuborilsa — o‘sha to‘lov. Telegram logini bo‘lsa bot "Premium faollashdi" deb yozadi (xato bo‘lsa jim).
- **Qaytarish** (`POST /api/admin/payments/{id}/refund`): shu to‘lovning muddati bugun tugaydi (boshlanmagan bo‘lsa — umuman yo‘q), undan keyin navbatda turgan muddatlar olib tashlangan vaqtga oldinga suriladi — o‘quvchi qolgan to‘lovlari uchun to‘liq muddat oladi. Qayta qaytarish o‘zgarish qilmaydi.
- `IPaymentGateway` — faqat interfeys (v1 da implementatsiya yo‘q; Toss/PortOne keyin shu `Payment`/`Subscription` ni yaratadi).
- **UI:** Premium sahifasi (`/premium`: holat, tariflar, promo-kod tekshiruvi, rekvizitlar yoki "Tez orada", to‘lov kodi, chek uchun Telegram havolasi), Mashq menyusida premium funksiyalar "Premium" belgisi bilan va Premium sahifasiga olib boradi, istalgan `premium-required` javobida klient Premium sahifasini ochadi. Admin: `/admin/tolovlar` (qidirish, qayd etish, ro‘yxat, qaytarish, promo-kodlar). To‘liq admin panel — 7-bosqich.


## L-31 · 2026-10-23 · PWA: manifest, service worker, yangilanish, o‘rnatish, onboarding

Spec §4.1, §6.2, §13.7.
- **Ikonkalar:** vaqtinchalik brend belgisi — qizil (`#ec3013`) fon, oq geometrik "L" va apostrof (shriftsiz, 0 radius): 192, 512, maskable 512 (belgi markaziy 60% ichida), apple-touch-icon 180, favicon 32. Blazor’ning standart ikonkasi olib tashlandi. Yakuniy dizayn — Johnny’dan.
- **Manifest** (`manifest.webmanifest`): `name`, `short_name` "Lug‘at", `id`/`start_url`/`scope` "/", `display: standalone`, `lang: uz`, `theme_color`/`background_color` `#f3f2f2` (ilova foni). `index.html`: manifest, apple-touch-icon, iOS meta, qorong‘i mavzu uchun alohida `theme-color`.
- **Service worker** Blazor PWA shabloni asosida (`ServiceWorkerAssetsManifest`; publish’da `service-worker.published.js`, dev’da kesh yo‘q). Kesh nomi `lugat-shell-{versiya}` — versiya har publish’da asset xeshlaridan. O‘rnatishda ilova qobig‘i va `_framework` xesh (`integrity`) bilan keshlanadi; uch ICU faylidan qaysi biri kerakligi brauzer tiliga bog‘liq, shuning uchun ular oldindan emas, birinchi so‘ralganda keshlanadi (~400 KB tejaladi). Navigatsiya (`/bolimlar` va h.k.) keshdagi `index.html`. **`/api/*` va `/health` ga service worker umuman tegmaydi** (shaxsiy ma’lumot keshlanmaydi), boshqa domenlar (Google Fonts, Telegram, Google) ham. Aktivlashganda eski `lugat-shell-*` keshlar o‘chiriladi.
- **Ro‘yxatdan o‘tkazish** `Blazor.start()` tugagandan keyin (`autostart="false"`): birinchi kirishda service worker yuklab olishi ilovaning o‘z yuklanishi bilan tarmoq uchun raqobatlashmaydi, fayllarni HTTP keshidan qayta tekshiradi. `updateViaCache: 'none'`; server `service-worker.js` ni `no-cache` bilan beradi.
- **Yangilanish:** yangi versiya o‘rnatilib kutib turadi (o‘zi `skipWaiting` qilmaydi — ochiq sahifa eski fayllar bilan buzilmasligi uchun). Ilova buni sezsa pastda "Yangilanish tayyor · Qayta yuklash" chiqadi; bosilganda `SKIP_WAITING` → yangi versiya boshqaruvni oladi → sahifa bir marta qayta yuklanadi. O‘rnatilgan ilova kunlab ochiq qolishi mumkin, shuning uchun ekranga qaytganda yangilanish tekshiriladi (ko‘pi bilan 30 daqiqada bir).
- **O‘rnatish** (`InstallGuide`, `/ornatish`, Profil → "Ilovani o‘rnatish"): `beforeinstallprompt` `index.html` da Blazor’dan oldin ushlanadi; bo‘lsa "O‘rnatish" tugmasi (Chrome oynasi, bir marta). iPhone/iPad (iPadOS o‘zini Mac deb ko‘rsatadi — sensor bo‘yicha aniqlanadi): Safari → Ulashish → "Bosh ekranga qo‘shish" → "Qo‘shish", belgilar bilan 3 qadam. Boshqa holatda brauzer menyusi ko‘rsatmasi. Telegram ichidagi brauzerdan o‘rnatib bo‘lmaydi — avval Safari/Chrome’da ochish so‘raladi. O‘rnatilgan ilovada "Ilova o‘rnatilgan".
- **Onboarding** (spec §4.1): kirishdan keyin 3 qisqa ekran (25 talik bo‘limlar, test keyingi bo‘limni ochadi va "Bilaman", har kungi takrorlash) + o‘rnatish ekrani; "O‘tkazib yuborish" har ekranda. Belgi qurilmada (`localStorage` `lugat.onboarded`), serverda emas: o‘rnatish ham qurilmaga bog‘liq, yangi telefonda qayta ko‘rsatilishi to‘g‘ri. Mavjud foydalanuvchilar ham bir marta ko‘radi.
- **Offline:** to‘liq oflayn ishlash va’da qilinmaydi. Internet yo‘qligida ilova qobig‘i keshdan ochiladi va "Server bilan aloqa yo‘q" deydi; mashqda yuborilmagan javob mavjud REL03 navbatida (`lugat.pending-answer`) saqlanib, o‘sha `eventId` bilan qayta yuboriladi — service worker POST so‘rovlarga tegmaydi.
- **Hajm:** `InvariantGlobalization` o‘chirilmadi (ICU ~150–250 KB) — o‘zbek/koreys matnlari bilan madaniyatga bog‘liq ishlar xavfi foydadan katta; AOT yo‘q (spec §6.2). Trimming va Brotli publish’da yoqilgan.

## L-32 · 2026-10-23 · O‘qituvchilar, guruhlar va admin panel

Spec §9, §10, §13.8.
- **Model** (migratsiya `Teachers`): `Group` (`InviteCode` — 8 belgi, 0/O, 1/I/L siz, unikal; `ClosedAt`), `GroupMember` (guruh+o‘quvchi juftligi unikal; chiqish `LeftAt`, qayta qo‘shilish o‘sha qatorni tiklaydi), `CommissionPayout` (o‘qituvchi + oy unikal), `AdminAuditEntry`, `UserActivityDay` (foydalanuvchi + Koreya kuni), `User.PromoCodeId`.
- **Rozilik:** havolani ochish rozilik emas — `/join/{code}` sahifasi o‘qituvchi nimani ko‘rishini aytadi (bo‘lim natijalari, faollik, xato so‘zlar; javoblar tarixi, to‘lov va login emas) va "Roziman, qo‘shilish" bosilgandagina a’zo bo‘ladi. O‘quvchi Profil → "Guruhlarim" dan chiqadi; o‘qituvchi uni darhol ko‘rmaydi.
- **Ko‘rinish chegarasi** (`TeacherService`): o‘qituvchi faqat o‘zining yopilmagan guruhidagi, chiqmagan va o‘chirilmagan a’zoni ko‘radi; boshqa har qanday o‘quvchi, boshqa o‘qituvchining guruhi — 404 (mavjud emasdek). Endpoint’lar `Teacher` roli bilan (`Policies.Teacher`).
- **Guruh jadvali:** ism, joriy bo‘lim (eng oxirgi ochiq bo‘lim, hammasi o‘tilgan bo‘lsa oxirgi o‘tilgani), tugallangan bo‘limlar, oxirgi bo‘lim testi foizi, so‘nggi 7 kunda faol kunlar, oxirgi kirish. **"Eng qiyin 10 so‘z"** va o‘quvchining "eng ko‘p xato qilgan 10 so‘zi" — mavjud xatolar daftari (D-41, 60 kun) dan: guruhda xatolar yig‘indisi, keyin nechta o‘quvchi xato qilgani bo‘yicha.
- **Faollik:** "faol" = shu Koreya kuni ilovani ochgan (`UserActivityDay`). Har so‘rovda yozilmaydi: `SessionGuard` `LastSeenAt` bir soatdan eski yoki boshqa kunniki bo‘lsa yangilaydi va kunni yozadi (kirishda ham). Shu bilan "oxirgi kirish" ham to‘g‘ri bo‘ldi (avval faqat kirishda yangilanardi).
- **Promo-kod biriktirish:** guruhga qo‘shilganda o‘qituvchining amaldagi oxirgi promo-kodi, `/?ref=KOD` da o‘qituvchiga tegishli faol kod `User.PromoCodeId` ga yoziladi — **faqat birinchisi** (o‘quvchini birinchi olib kelgan o‘qituvchi komissiyani oladi). Premium sahifasi uni o‘zi to‘ldiradi va chegirmani ko‘rsatadi; admin to‘lov formasi ham uni oldindan qo‘yadi. O‘qituvchiga tegishli bo‘lmagan yoki noma’lum kod jim e’tiborsiz qoldiriladi.
- **Komissiya hisoboti** (`/api/teacher/commission`): o‘qituvchining kodlari, tasdiqlangan to‘lovlar soni va summasi, Koreya oyi bo‘yicha komissiya, "To‘landi" holati — to‘lovchilarning ismi yoki id’si yo‘q. Qaytarilgan to‘lov hisobga olinmaydi. Admin oyni "To‘landi" deb belgilaydi (`CommissionPayout`, o‘sha paytdagi summa bilan; qayta bosish o‘zgartirmaydi).
- **Admin panel** (`/admin`, faqat `Admin`): foydalanuvchi kartasi (loginlar, rollar, obunalar, progress, guruhlar, o‘zgarishlar tarixi); rol berish/olish (o‘zidan Admin’ni olib bo‘lmaydi); **Premium’ni qo‘lda o‘zgartirish faqat sabab bilan** — `+N` kun hozirgi muddatdan keyin `Gift` obuna, `−N` kun oxiridan boshlab olib tashlanadi (bugundan oldinga emas; to‘liq ishlatilgan davr nol uzunlikka tushadi, keyingi to‘lov to‘g‘ri joydan boshlansin); promo-kod o‘chiriladi/yoqiladi (o‘chirilmaydi — to‘lovlar unga bog‘langan); komissiya; sarf (`ai_usage` kun va funksiya bo‘yicha, shu oy byudjeti); ko‘rsatkichlar. Barcha qo‘lda o‘zgarishlar `admin_audit` ga yoziladi. `Editor` faqat kontent qismiga kiradi.
- **Ko‘rsatkichlar** (Koreya kunlari): foydalanuvchilar, 7/30 kunda yangilar, 14 kunlik kunlik faol, D1/D7 retention (oxirgi 30 kunda ro‘yxatdan o‘tganlardan aynan 1/7 kundan keyin ochganlar), hozir Premium, 6 oylik tushum, bo‘lim yakuniy testidan o‘tish foizi, **pilot ko‘rsatkichi** — guruh bo‘yicha: 14+ kun oldin qo‘shilganlardan 8–14-kunlarida faol bo‘lganlar.
- **Limitlar:** taklif kodi va referral so‘rovlari IP emas, **foydalanuvchi** bo‘yicha (30/soat) — bitta Wi-Fi’dagi butun sinf bir vaqtda qo‘shila oladi, kod taxmin qilish sekin qoladi. Shu sababdan token yangilash (`/api/auth/refresh`) ham kirish limitidan ajratildi: 60/daq/IP (`Auth:RefreshPerMinute`); kirish 10/daq/IP (spec §6.4) o‘zgarmadi.
- Hisob o‘chirilsa: a’zoliklar va faollik kunlari o‘chadi, promo biriktiruvi tozalanadi; o‘qituvchi hisobini o‘chirsa uning guruhlari yopiladi (o‘quvchilarning o‘z ma’lumoti o‘zida qoladi).

## L-33 · 2026-10-23 · Eslatmalar (spec §8), maxfiylik, xarajat chegarasi, proksi

Spec §8, §6.4, §13.9.
- **Eslatma:** standart **har kuni 20:00** foydalanuvchi vaqtida (D-16 dagi "dushanba–juma 09:30" o‘rniga). Sozlamalarda vaqt, **kunlar** (`User.ReminderDays` — flags, standart hammasi) va o‘chirish; bo‘sh kunlar ro‘yxati — 422 ("eslatmani o‘chiring"). Migratsiya `DailyReminders`: ustun `ReminderTime` deb qayta nomlandi, mavjud 09:30 lar 20:00 ga, kunlar "har kuni". Outbox kaliti `…:Daily` (eski `Weekday` qatorlari o‘qilaveradi).
- **Faqat muddati kelgan karta bo‘lsa:** yangi so‘zlarning o‘zi xabar yozishga sabab emas. Matn: "Bugun N ta so‘zni takrorlash vaqti. ~M daqiqa." — N muddati kelgan **so‘zlar** (kartalar emas), M kartalar × o‘rtacha vaqt. Tugma "Takrorlashni ochish" ilovani `/takrorlash` da ochadi (`ITelegramMessenger.SendAsync(..., path)`); "Premium faollashdi" xabari `/premium` ni. 30 daqiqadan kech qolgan eslatma yuborilmaydi (NOT03, o‘zgarmagan).
- **Maxfiylik siyosati** `/maxfiylik` — kirishsiz ochiladi (kirish ekranidan havola), Profil → "Haqida" dan ham. Matn **qoralama**: nima saqlanadi, tashqi xizmatlarga nima ketadi (AI — gap matni, ism/login emas; Azure — talaffuz uchun matn va yozuv, yozuv saqlanmaydi; Telegram; Google), kim ko‘radi (o‘qituvchi faqat rozilik bilan), saqlash va o‘chirish, zaxira ~1 oy. Johnny tasdiqlaydi (Q7).
- **Qattiq xarajat chegarasi:** `Ai:Budget:MonthlyLimitUsd` allaqachon har AI, TTS va talaffuz chaqiruvini provayderga borishdan oldin to‘xtatardi, lekin tarifi kiritilmagan model narxi noma’lum bo‘lib chegaraga qo‘shilmasdi. Endi bunday chaqiruvlar oyiga `Ai:Budget:MonthlyUnpricedCalls` (standart 2000) ta bilan to‘xtaydi. Railway workspace’dagi spend limit — ikkinchi qavat (HOSTING).
- **Proksi:** Railway’da (`RAILWAY_ENVIRONMENT_NAME` bor) yoki `ForwardedHeaders:Enabled=true` da `X-Forwarded-For` ning faqat **oxirgi** qiymati (proksi qo‘shgani, `ForwardLimit = 1`) mijoz IP’si hisoblanadi: rate limit har mijozga alohida, mijoz o‘zi yozgan manzil bilan limitdan qochib keta olmaydi. Boshqa joyda o‘chiq.
- **Volume:** image root bo‘lmagan foydalanuvchida ishlaydi, Railway volume’i root’niki — `RAILWAY_RUN_UID=0` (HOSTING, deploy qadamlari).

## L-34 · 2026-10-23 · AI holati haqiqiy natijadan, kalitlar tozalanadi

Production’dagi birinchi sinovda topilgan (Bosqich 8, deploy). `Ai__Anthropic__ApiKey` ortiqcha belgi bilan kiritilgan edi: so‘rov serverdan chiqmay yiqilardi (94 ms, logda faqat "kutilmagan javob"), Sozlamalar esa baribir "ulangan" deb ko‘rsatardi — u faqat kalit borligini bildirardi.
- **Holat:** `AiProviderStatusDto` ga `LastOk`, `LastError`, `LastAt` qo‘shildi — shu xizmatga oxirgi **tugagan** matnli chaqiruv natijasi (istalgan funksiya va foydalanuvchi; ovoz `tts`/`stt` hisobga olinmaydi, davom etayotgan rezerv ham). Sozlamalarda: "ishlayapti (model, oxirgi so‘rov …)", "**ishlamayapti:** sabab" yoki "kalit qo‘shilgan, hali tekshirilmagan". "Ulangan" so‘zi endi ishlatilmaydi. Xato holati rang bilan emas, qalin matn bilan (D-25).
- **Tozalash:** `Ai:Anthropic`, `Ai:OpenAi` kaliti va modeli, `Ai:Tts:Azure` kaliti va regioni chetidagi bo‘sh joy, qator oxiri va `"`/`'` dan tozalanadi (`AiProviderOptions.Clean`, `PostConfigure`); faqat bo‘sh joydan iborat qiymat — kiritilmagan.
- **Log:** muvaffaqiyatsiz AI chaqiruvi logida xato **turi** ham yoziladi (`FormatException` va h.k.). Xabarning o‘zi yozilmaydi: noto‘g‘ri header xabari kalitni o‘z ichiga oladi (SEC05).

## L-35 · 2026-10-23 · Ovoz: birinchi bosishda ham haqiqiy yozuv

Johnny iPhone’da topdi: so‘zning ovoz tugmasini birinchi bosganda telefonning sun’iy ovozi, ikkinchisida Azure ovozi chiqardi. Sabab — yozuv so‘z ochilganda yuklana boshlaydi, birinchi Azure chaqiruvi esa 0.4–1.5 s (production loglari); shu vaqt ichida bosilsa `Speak` telefon ovoziga (`speechSynthesis`) o‘tardi. KoreanAiTeacher’da ham shunday.
- Yozuv hali yuklanayotganda bosilsa, telefon ovozi ishlatilmaydi: bosish ichida `primeSpeech` bitta audio elementni qisqa jimlik bilan boshlaydi (iOS ovozni faqat bosish boshlagan elementga ruxsat beradi), "Ovoz yuklanmoqda…" chiqadi, yozuv kelgach `playSpeech` aynan shu elementda uni o‘ynatadi.
- Telefon ovozi faqat server ovoz bera olmaganda (kalit yo‘q, xato) zaxira bo‘lib qoladi.

## L-36 · 2026-10-24 · Ilova nomi "Koreyscha"

Johnny tanladi: brend "Koreyscha" (domen koreyscha.com, ikonka va manifest). Ishchi nom "Lug‘at" ilova ichidan ham olib tashlandi: header, sahifa sarlavhalari (`… — Koreyscha`), yuklanish ekrani, o‘rnatish yo‘riqnomasi, "Haqida", maxfiylik sahifasidagi qaytish havolasi, zaxira xabari.
- "Lug‘at" so‘zi faqat **ma’nosi** bilan qoladi: "Lug‘at sinovi", sinov turi "Lug‘at", "Lug‘atda:".
- Kod nomlari (`Lugat.*`, `LUGAT_*`, DataProtection `SetApplicationName("Lugat")`) o‘zgarmaydi: DataProtection nomi o‘zgarsa barcha kirish cookie’lari bekor bo‘ladi.
- Google OAuth consent screen’dagi ilova nomini Johnny Google Cloud Console’da "Koreyscha" ga o‘zgartiradi.

## L-37 · 2026-10-24 · Bitta savolga bitta to‘g‘ri javob

Johnny topdi: (1) bo‘sh joyli savolda 있다 ham, 없다 ham gapga to‘g‘ri tushardi; (2) yozma mashqda "emas" so‘raldi, u 아니다 yozdi, kutilgani 안 edi — ikkalasi ham "emas".
- **Tarjima oldindan.** Variantli bo‘sh joy savolida (`WordCloze`) o‘zbekcha tarjima javobdan oldin ko‘rinadi: gapning ma’nosi aniq bo‘lsa, zid ma’noli variant to‘g‘ri bo‘lolmaydi. Javob baribir koreyscha so‘zni bilishni talab qiladi.
- **AI qoidasi.** Test savollari, "Qaysi so‘z to‘g‘ri?" (o‘quvchi va katalog) promptlarida: noto‘g‘ri variant tarjimasiz o‘qilganda ham noto‘g‘ri bo‘lsin, zid ma’noli yoki boshqa to‘g‘ri gap beradigan so‘z bo‘lmasin. Test bo‘sh joyi uchun AI har bir noto‘g‘ri variantga sabab (`wrongReasonsUz`, 3 ta) yozadi; sababsiz savol tashlanadi va variantli savol bilan almashtiriladi.
- **"Bu savolda xato bor".** Test natijasidagi xatolar ro‘yxatida tugma (`POST /api/tests/{id}/questions/{index}/report`, o‘quvchi va savol bo‘yicha bir marta). Admin panel: "Diqqat talab qiladi" qatori va `/admin/savollar` ("Hal qilindi"). Ochiq xabar bor ekan, shu gapli saqlangan "Qaysi so‘z to‘g‘ri?" savoli testga qo‘shilmaydi. Jadval `question_reports`; hisob o‘chirilsa xabarlar ham o‘chadi.
- **Bir xil ma’noli so‘zlar** (`MeaningTwins`, ma’nolar `;`/`,` bo‘yicha, qavs ichidagisi hisobga olinmaydi):
  - o‘zbekchadan so‘ralganda (kartochka, yozma mashq) o‘quvchining so‘zlarida shu ma’noli boshqa so‘z bo‘lsa, ostida farq yoziladi: so‘z turkumi farq qilsa "ravish · shu ma’noli boshqa so‘z ham bor", aks holda "아니다 emas";
  - yozma mashqda shu ma’noli boshqa so‘z yozilsa — "Ma’nosi to‘g‘ri, boshqa so‘z" (xato emas), AI chaqirilmaydi; so‘z tez orada yana so‘raladi;
  - test variantlarida (lokal savollar ham) shu ma’noli so‘z noto‘g‘ri variant bo‘lmaydi (bo‘lim testida bu avvaldan bor edi);
  - Kontent sahifasida so‘z ostida ogohlantirish: "Bu ma’no boshqa so‘zda ham bor: …".

## L-38 · 2026-10-24 · Bo‘lim testida yozish

Johnny: bo‘lim testida faqat variant tanlash va eshitib tanlash bor edi, shuning uchun uni tanib olishning o‘zi bilan tez o‘tib ketish mumkin edi. Endi 25 savolning 11 tasi yozma:
- `WordKoreanTyped`: o‘zbekcha ma’no ko‘rsatiladi → koreyscha so‘z yoziladi ("uy" → 집).
- `WordListeningTyped`: so‘z faqat eshitiladi (matn javobgacha serverda) → yoziladi.
- Taqsimot: eshitish savollari ~1/5 (yarmidan ko‘pi yozma), qolganining 40% yozma, qolgani teng ikkiga — so‘z → ma’no va ma’no → so‘z tanlash. 25 so‘zda 6 / 6 / 8 / 2 / 3; ovoz bo‘lmasa 8 / 7 / 10.
- Baholash `WordClozeTyped` bilan bir xil: so‘zning o‘zi (bo‘sh joy, qavsdagi izoh hisobga olinmaydi) — to‘g‘ri; bitta jamo xatosi — "Imlo xatosi" va **noto‘g‘ri** (bo‘lim testi qat’iy bo‘lsin).
- O‘zbekchasi bir xil so‘z bo‘lsa (안 / 아니다 "emas"), yozma savolda farq izohi bilan so‘raladi (L-37).
- O‘tish sharti o‘zgarmadi: 25 dan 20.

## L-39 · 2026-10-24 · koreyscha.com Cloudflare proksi orqali

Railway’da `koreyscha.com` uchun Let’s Encrypt sertifikati 24 soatdan ko‘p "rate limit" bilan chiqmadi va qayta urinish yopiq (Railway hujjatiga ko‘ra blok 7 kungacha bo‘lishi mumkin). Railway’ning o‘z SSL qo‘llanmasi Cloudflare bilan **proksi yoqiq + SSL "Full"** ni tavsiya qiladi: foydalanuvchiga sertifikatni Cloudflare beradi, Railway sertifikatini kutish shart emas.
- L-33 da proksi yoqilmagan edi: Railway hamma so‘rovni Cloudflare manzilidan ko‘radi va IP bo‘yicha limit (kirish, refresh) ko‘p o‘quvchini bitta deb hisoblaydi. Endi `CloudflareClientIp`: so‘rov Cloudflare diapazonidan kelgan bo‘lsa, mijoz `CF-Connecting-IP` dan olinadi; boshqa manbadan (Railway domeniga to‘g‘ridan-to‘g‘ri) kelgan bu sarlavha e’tiborga olinmaydi — limitdan qochib bo‘lmaydi (test).
- Diapazonlar Cloudflare’ning e’lon qilingan ro‘yxati (2021 dan beri o‘zgarmagan), `Cloudflare:Ranges` bilan almashtiriladi; eskirsa faqat limit yana edge manzili bo‘yicha hisoblanadi.
- Railway sertifikati keyinroq chiqsa ham proksi qolaveradi (Cloudflare kesh/himoya); "Full" rejim ikkala holatda ishlaydi.
- **Vaqt chegarasi:** Cloudflare bepul tarifda javobni 100 soniya kutadi, keyin 524 sahifasini ko‘rsatadi. Barcha AI chaqiruvlari jami `Ai:TotalTimeout` = **85 s** (100 edi), shunda server o‘z "AI javob bermadi" xabarini Cloudflare’dan oldin qaytaradi.

## L-40 · 2026-10-24 · Reklama kanallari: qaysi kanal ishlaydi

Johnny Telegram, Instagram, Facebook, YouTube orqali reklama sinamoqchi. Qaysi kanal **qoladigan** o‘quvchi olib kelishini bilish uchun:
- Har kanalga o‘z havolasi: `koreyscha.com/?src=tg` (yoki `utm_source`). Kod: kichik lotin harflari, raqam, `-`, `_`, ≤ 32 belgi; boshqasi e’tiborga olinmaydi.
- **Tashrif:** havola birinchi ochilganda qurilma uni eslab qoladi (`localStorage`) va `POST /api/visits` kanal va Koreya kuni bo‘yicha sanaydi (`source_visits`) — tashrif buyuruvchi haqida hech narsa saqlanmaydi; IP bo‘yicha daqiqasiga 5 ta.
- **Ro‘yxatdan o‘tish:** kirgandan keyin kanal `POST /api/me/source` bilan hisobga yoziladi (`User.SignupSource`) — faqat birinchisi va faqat hisob 2 kundan yangi bo‘lsa (eski foydalanuvchi reklama havolasini ochsa, "olib kelingan" hisoblanmaydi). Hisob o‘chirilsa tozalanadi.
- **Hisobot:** Admin → Ko‘rsatkichlar → "Reklama kanallari (30 kun)": tashrif, ro‘yxatdan o‘tgan, D7 (metrikadagidek: 7 kun oldin yoki avval o‘tganlardan 7-kuni ochganlar), to‘lagan (tasdiqlangan to‘lov). `GET /api/admin/sources?days=`.
- Cheklov: iPhone’da bosh ekranga qo‘shilgan ilova Safari xotirasini ko‘rmaydi — havolani ochib, avval ilovani o‘rnatib, keyin unda ro‘yxatdan o‘tgan odamning kanali yozilmaydi (tashrifi sanaladi).

## L-41 · 2026-10-24 · Kirishdan oldin ilova haqida

Reklamadan kelgan odam darhol faqat kirish tugmalarini ko‘rardi. Endi kirish ekranida, tugmalar ostida (`Landing`): bir bo‘limning to‘rt qadami, haqiqiy so‘z kartasi (우리 va uning tuzog‘i, A-darajadan), nima bepul va Premium narxi, telefonga o‘rnatish (`InstallGuide`), pastda "Bepul boshlash" — kirish tugmalariga qaytaradi. Kirish tugmalari tepada qoladi: tushunib kelgan odam darhol kiradi. Matnlar reklama to‘plamidagi da’volar bilan bir xil.

## L-42 · 2026-10-26 · Bo‘lim qadamlaridagi belgi haqiqiy ishni ko‘rsatadi

Johnny ko‘rdi: Bugun sahifasida "Mashq" ✓ bilan chiqardi, garchi mashq qilinmagan bo‘lsa ham — belgi faqat "joriy qadamdan oldin" degani edi. Endi har qadam o‘z sharti bilan:
- **Jadval** ✓ — bo‘lim ochilgan (`StartedAt`).
- **Karta** ✓ — bo‘limning hamma so‘zi boshlangan.
- **Mashq** ✓ — bo‘lim so‘zlari bilan kamida bitta tugagan mashq turi (`UserUnitProgress.PracticedAt`): yozma mashqda bo‘limning min(10, so‘zlar soni) xil so‘ziga javob (noto‘g‘ri javob ham — mashq qilingan), yoki tugatilgan "Qaysi so‘z to‘g‘ri?" mashqida bo‘lim so‘zi bo‘lsa.
- **Test** ✓ — bo‘lim testi o‘tilgan.
- "Davom etish" mashq qilinmagan bo‘limda Mashqni taklif qiladi; test baribir ochiq (majburiy emas). Oldin mashq qilganlar uchun belgi keyingi mashqdan keyin chiqadi.

## L-43 · 2026-10-26 · AI javobidagi texnik qoldiqlar

Gap zinapoyasida izoh oxirida `</explanationUz> <parameter name="trap">null` chiqdi: model ba’zan javobining tuzilishini matn ichiga yozib yuboradi. Bizning matnlarda belgilash (markup) bo‘lmaydi, shuning uchun `AiText`: yopiluvchi teg (`</...>`) yoki tool-call boshlanishidan (`<parameter`, `<invoke`, …) keyingi qism kesiladi, qolgani ishlatiladi.
- Hamma AI javobi uchun: `AiGateway` JSON’dagi har bir matnni tozalaydi (qochirilgan `<` ham).
- Saqlangan eski yozuvlar: Gap zinapoyasi izohlari ko‘rsatishda tozalanadi.
- Ochiluvchi teg yolg‘iz (`<b>`) qoldiq hisoblanmaydi.

## L-44 · 2026-10-26 · Sessiya: vaqtinchalik xato login’ni o‘chirmaydi, chiqish natijasi aytiladi

Codex auditi (commit `64e1f0b`) topdi:
- **Tiklash.** Ilova ochilganda refresh so‘rovi muvaffaqiyatsiz bo‘lsa (har qanday holat), qurilmadagi refresh token o‘chirilardi. Shuning uchun 429 yoki 503 dan keyin ham qayta kirish kerak bo‘lardi.
  - Endi token faqat **401** da (server sessiyani rad etdi: muddati tugagan, hamma joydan chiqilgan, hisob o‘chirilgan) o‘chiriladi.
  - 429, 5xx va aloqa yo‘qligida token saqlanadi. Holat `Unavailable` bo‘ladi, ekranda o‘zbekcha xabar va "Qayta urinish" tugmasi chiqadi.
  - `EnsureSignedInAsync` bunday natijani keshda ushlab qolmaydi: keyingi chaqiruv yoki "Qayta urinish" yana tiklashga urinadi. Server tiklangach qayta kirish shart emas.
- **Chiqish.** "Chiqish" bosilganda bu qurilma serverning javobidan qat’i nazar sessiyani unutadi (tokenlar tozalanadi).
  - Server tasdiqlamasa (5xx, aloqa yo‘q), kirish ekranida ogohlantirish chiqadi: boshqa qurilmalardagi kirishlar bekor qilinmagan, ularni yopish uchun qayta kirib yana "Chiqish" ni bosish kerak.
  - Server 401 qaytarsa, sessiya serverda allaqachon tugagan bo‘ladi, ogohlantirish chiqmaydi.

## L-45 · 2026-10-26 · O‘quvchi vaqt zonasini tanlaydi: Seul yoki Toshkent

Hisob `Asia/Seoul` bilan yaratiladi (spec §5.1) va uni o‘zgartirib bo‘lmasdi. Shuning uchun O‘zbekistondagi o‘quvchiga "20:00" eslatmasi soat 16:00 da kelardi, "Bilaman" kuni esa Seul yarim tunida almashardi.
- Profil → Eslatma sahifasida "Vaqt zonasi" tanlovi bor: Koreya (`Asia/Seoul`, standart) yoki O‘zbekiston (`Asia/Tashkent`). Bu tanlov Telegram’i bog‘lanmagan o‘quvchida ham ko‘rinadi.
- Server `UpdatePreferencesRequest.TimeZone` ni `User.TimeZones` ro‘yxati bo‘yicha tekshiradi; boshqa qiymat 422 qaytaradi.
- Standart qiymat va mavjud hisoblar o‘zgarmaydi.
- Tanlangan zona eslatmalar, "Bilaman" kunlik chegarasi va o‘quv kuni uchun ishlatiladi.
- Admin statistikasi kelishilganidek Koreya kuni (`KoreaTime`) bo‘yicha qoladi.

## L-46 · 2026-10-26 · Zaxira nusxa muddati maxfiylik siyosatiga mos

Maxfiylik siyosatida (Johnny tasdiqlagan) shunday yozilgan: "zaxira nusxalar taxminan bir oy saqlanadi; o‘chirilgan ma’lumot ulardan bir oy ichida yo‘qoladi".

**Diskda (texnik kafolat):**
- Avval saqlanardi: 7 kunlik va 4 haftalik nusxa. Odatda eng eskisi ~22 kunlik bo‘lardi.
- Kafolat yo‘q edi, chunki tozalash faqat muvaffaqiyatli kechada ishlardi. Nusxalar to‘xtasa yoki haftalar orasida bo‘shliq bo‘lsa, eski fayllar qolib ketardi.
- Endi `Backup:MaxAgeDays` (30) dan eski fayl o‘chiriladi, muvaffaqiyatsiz kechada ham.
- Faqat bitta istisno: eng yangi nusxa doim qoladi, shunda nusxalar to‘xtagan serverda ham tiklash uchun fayl bo‘ladi. Nusxalar bir oydan ko‘p to‘xtab qolsa, bu nusxa bir oydan eski bo‘lishi mumkin — bu holat Admin → Tizim’da ko‘rinadi.

**Telegram’da (qo‘lda bajariladigan jarayon):**
- Bot API botga o‘z xabarini faqat 48 soat ichida o‘chirishga ruxsat beradi, shuning uchun ilova Telegram’dagi nusxani o‘chira olmaydi.
- Shu sababli:
  - Har bir nusxa izohida "bu faylni <sana> dan keyin chatdan o‘chiring" yozuvi bor (oldin "o‘chirmang" deyilardi).
  - Muddati o‘tgan nusxalar keyingi haftalik izohda va Admin → Tizim’da ro‘yxat qilinadi.
  - Egasi ularni o‘chirib, «O‘chirdim» ni bosadi (`BackupRun.TelegramRemovedAt`).
- Mavjud fayllar avtomatik o‘chirilmadi.
- **Qaror (Johnny, 2026-10-26): A.** Bir oydan eski Telegram nusxalarini Johnny qo‘lda o‘chiradi, ilova eslatadi; maxfiylik siyosati matni o‘zgarmaydi. Ko‘rib chiqilgan, lekin tanlanmagan variantlar:
  - (B) siyosat matnida Telegram nusxasini alohida aytish;
  - (C) shifrlangan nusxa va kalitni oyma-oy almashtirish. Bu variantda Railway yo‘qolsa kalit ham yo‘qoladi, shuning uchun u tashqi nusxaning maqsadiga zid.

## L-47 · 2026-10-26 · Bitta "Mashq" sahifasi, takrorlar olib tashlandi

Johnny ko‘rdi: Mashq va Sinov sahifalarida bir xil sahifalar ikki nom bilan chiqardi.
- Takrorlar:
  - "Talaffuz" va "Og‘zaki tayyorlik" — bitta sahifa;
  - "Xatolar daftari" ikki marta chiqardi;
  - "Tez kartochka" — pastki menyudagi "Takror" bilan bir xil sessiya.
- Mashq ichidagi "Sinovlar" bandi alohida menyuga olib borardi.

Endi bitta "Mashq" sahifasi, 3 guruh:
- **So‘zlar:** Yozma mashq, "Qaysi so‘z to‘g‘ri?", Talaffuz, Aralash sinov (avvalgi "Lug‘at sinovi").
- **Gaplar:** Gap zinapoyasi (AI bergan gap), "O‘z gapingiz" (avvalgi "Gap tuzish").
- **Xatolarim:** bitta joy, uchta tab — So‘zlar (xatolar daftari), Xato turlari (zaif joylar), Tuzoqlar.

Boshqa o‘zgarishlar:
- Yarim qolgan sinovni "Davom etish" tugmasi Mashq sahifasi tepasida.
- "Oldingi sinovlar" va "Statistika" Profil → O‘qish ostida.
- `/sinov` manzili Mashq’ga yo‘naltiradi, eski havolalar ishlayveradi.
- Sahifalar va API o‘zgarmadi, faqat menyu va nomlar o‘zgardi.
- Bo‘lim testi Bo‘lim sahifasida qoladi.

## L-48 · 2026-10-27 · O‘zbekistondan so‘mda to‘lov

O‘zbekistondagi o‘quvchilar vonda (₩) to‘lay olmaydi. Johnny boshlanishiga ular uchun arzonroq narx belgiladi.

**Narxlar va to‘lov rekvizitlari:**
- Premium sahifasida "Koreyadan (₩)" va "O‘zbekistondan (so‘m)" tanlovi bor.
- So‘mdagi narx alohida sozlanadi: `Premium:Plans:n:PriceUzs`. Standart qiymatlar: 1 oy — 29 000 so‘m, 3 oy — 69 000 so‘m.
- So‘m uchun karta: `Payments:Uz:BankName`, `AccountNumber`, `AccountHolder`, `Kind` (Humo). Hozir — TBC Bank Humo.
- Karta sozlanmagan bo‘lsa yoki biror tarifning so‘mdagi narxi bo‘lmasa, tanlov ko‘rinmaydi.
- Tanlov qurilmada eslab qolinadi. Birinchi marta ochilganda, vaqt zonasi Toshkent bo‘lgan o‘quvchiga so‘m ko‘rsatiladi.

**Bazada:**
- `Payment.Currency` (`Krw` | `Uzs`). Ustunlar qayta nomlandi: `AmountKrw` → `Amount`, `ExpectedKrw` → `ExpectedAmount`, `CommissionKrw` → `Commission`.
- `CommissionPayout` ga `Currency` qo‘shildi. Yagona indeks endi: o‘qituvchi + oy + valyuta.
- Avvalgi barcha yozuvlar `Krw` deb belgilandi (migratsiya `PaymentCurrency`).

**Hisob-kitob:**
- Promo-kod chegirmasi va o‘qituvchi komissiyasi (%) to‘lov qilingan valyutada hisoblanadi.
- Von va so‘m hech qachon qo‘shilmaydi. Admin komissiya ro‘yxati, o‘qituvchi hisoboti va tushum jadvalida har bir valyuta alohida qatorda chiqadi.
- "To‘landi" belgisi har bir valyuta uchun alohida qo‘yiladi.

## L-49 · 2026-10-28 · Talaffuz — faqat gapirish; Enter bilan ishlash

**Talaffuz sinovi:**
- Avval savollar ikki turda navbatma-navbat kelardi:
  - o‘zbekcha ma’no ko‘rsatiladi, o‘quvchi koreyschasini aytadi va Azure baholaydi;
  - koreyscha so‘z ko‘rsatiladi, o‘quvchi ma’nosini aytib, o‘zi "Bildim / Bilmadim" ni belgilaydi.
- Johnny ta’kidladi: ikkinchi tur talaffuzni tekshirmaydi, shuning uchun "Talaffuz" nomiga mos emas.
- Endi barcha savollar `OralKorean` turida: o‘zbekcha ma’no chiqadi, koreyschasini aytasiz, Azure tekshiradi.
- `OralMeaning` turi kodda qoladi. U eski sinovlarni ko‘rsatish va natija hisobi uchun kerak.

**Enter:**
- Noutbukda har bir savoldan keyin sichqoncha kerak bo‘lardi.
- Endi har sahifadagi asosiy tugma `data-enter` bilan belgilanadi va Enter uni bosadi. Bunga quyidagilar kiradi:
  - sinovda: "Keyingi", "Keyingisi", "Yakunlash";
  - yozma mashqda: "Tekshirish", "Keyingi";
  - tinglash va zinapoyada: "Keyingi";
  - kartochkada: "Javobni ko‘rsatish".
  - Umumiy qoida `app.js` dagi `enterTarget` funksiyasida.
- Istisnolar:
  - kursor turgan matn maydoni Enter’ni o‘zi ishlatadi (javob shu maydondan yuboriladi);
  - Tab bilan tanlangan tugma o‘zi bosiladi;
  - sichqoncha bilan bosilgan tugma (mikrofon, variant) Enter’ni asosiy tugmadan olib qo‘ymaydi.
- Sinovda Enter "Keyingisi" ni faqat javob berilgan savolda bosadi, shuning uchun javobsiz savol tasodifan tashlab ketilmaydi.
- Yozma mashqda va sinovning yoziladigan savollarida kursor o‘zi javob maydoniga o‘tadi.

## L-50 · 2026-10-28 · O‘rnatish: ilova ichidagi brauzer

Reklamadan kelgan odam havolani Instagram, Facebook yoki Telegram ichida ochadi. Bu ilovalarning ichki brauzerida saytni bosh ekranga qo‘shib bo‘lmaydi. Ilgari bu holat uchun sahifaning pastida faqat kichik kulrang izoh bor edi.

**Ichki brauzer aniqlanadi (`installState` → `inapp-ios:Instagram` / `inapp-android:` va hokazo):**
- ilovalar nomi bo‘yicha: Instagram, Facebook, Telegram, TikTok, Threads, KakaoTalk, LINE;
- yoki umumiy belgi bo‘yicha: Android’da WebView, iPhone’da "Safari/" belgisi yo‘q sahifa.

**Bunday holatda:**
- katta ogohlantirish chiqadi: "Sahifa … ichida ochilgan";
- "Safari/Chrome’da ochish" ning 3 qadami ko‘rsatiladi;
- "Havolani nusxalash" tugmasi bor (manzildagi `?src=` reklama belgisi saqlanadi);
- Android’da "Chrome’da ochish" tugmasi ham bor (`intent://`).

**Alohida qadamlar:**
- iPhone’dagi Chrome, Firefox va Edge — Ulashish → "Bosh ekranga qo‘shish";
- Samsung Internet — ☰ → "Sahifani qo‘shish" → "Bosh ekran".

**Cheklov:** iPhone’da Telegram havolani Safari ko‘rinishidagi oynada ochadi va uni oddiy Safari’dan ajratib bo‘lmaydi. Shuning uchun Safari qadamlari ostida "kompas belgisini bosib Safari’da oching" degan izoh qoldi.

## L-51 · 2026-10-28 · Mening so‘zlarim

O‘quvchi ishda, do‘konda yoki ko‘chada kursda hali yo‘q so‘zga duch keladi. Endi uni o‘zi qo‘shib, odatdagi kartochka tartibida o‘rganadi (`/sozlarim`, Bo‘limlar sahifasining tepasida).

**Qidiruv: avval lug‘at, keyin AI.**
- Koreyscha yozilsa: lug‘atda aynan shu so‘z (tekshirilgan, `Reviewed`).
- O‘zbekcha yozilsa: ma’nolaridan biri to‘liq mos kelgan so‘zlar, 3 tagacha ("shifoxona" → 병원; "shifo" emas). Apostrof turi farq qilmaydi.
- Lug‘atda bo‘lmasa AI yozadi: ma’no, romanizatsiya, misol gap, tuzoq (bo‘lsa). O‘zbekcha so‘zga 2–3 koreyscha variant. AI javobi lug‘at qoidalari (`CatalogContent`) bilan tekshiriladi, o‘tmagani tashlanadi.
- O‘quvchi kartani ko‘radi, AI ma’nosini tuzatishi mumkin, so‘ng qo‘shadi. Kartada "AI izohi" belgisi bor.

**Cheklov:**
- Lug‘atdagi so‘z cheksiz.
- AI: Premium cheksiz; bepul — kuniga 3 ta muvaffaqiyatli so‘rov (o‘quvchining mahalliy kuni, `AiUsages` dagi `personal-word`). Muvaffaqiyatsiz chaqiruv hisoblanmaydi. Hisob va chaqiruv bitta qulf ostida, ikki marta bosish oxirgi imkoniyatni ikki marta ishlatmaydi.
- `AiGateway.CompleteJsonAsync(freeQuota: true)` faqat shu yerda: bepul o‘quvchiga AI ochiladigan yagona yo‘l.

**Takror:**
- Har so‘zga ikki kartochka (ko→uz, uz→ko). Lug‘atdagi so‘zning umumiy `LearningItem` i bo‘lsa o‘sha ishlatiladi; bo‘lmasa shaxsiy nusxa.
- Kunlik takrorga kuniga ko‘pi bilan 10 ta yangi o‘z so‘zi qo‘shiladi (`PersonalWord.IntroduceOn`); ortig‘i keyingi kunlarga taqsimlanadi. Ro‘yxatdagi "Kartochkada takrorlash" esa tanlangan so‘zlarning hammasini darhol beradi.
- Tuzoq kartaning javob tomonida ko‘rinadi.

**To‘plamlar:** "Umumiy" (to‘plamsiz) va o‘quvchi nomlagan to‘plamlar, soni cheklanmagan. Qo‘shishda to‘plam tanlanadi (oxirgisi eslab qolinadi), so‘z ko‘chiriladi, to‘plam nomi o‘zgartiriladi; o‘chirilgan to‘plamning so‘zlari "Umumiy"ga o‘tadi. Ro‘yxatda qidiruv, holat (yangi / o‘rganilmoqda / o‘rganilgan) bo‘yicha filtr, sana bo‘yicha tartib.

**O‘chirish:** AI so‘zi faol emas bo‘ladi (tarix saqlanadi), lug‘atdagi so‘z kurs so‘zi bo‘lib qoladi.

**Mashqlarda (2026-10-28, ikkinchi PR):**
- Aralash sinov va Talaffuz: "Mening so‘zlarim" ostida to‘plam chiplari ("Umumiy" va nomli to‘plamlar; to‘plam bo‘lmasa bitta "Mening so‘zlarim"). Bo‘limlar bilan birga tanlash mumkin; ikkalasida bor so‘z bir marta so‘raladi. Sinov nomi: "Mening so‘zlarim" yoki "A-1-bo‘lim + Mening so‘zlarim".
- Yozma mashq: "Qaysi so‘zlar?" qatorida to‘plamlar ham bor (`/api/writing/queue?deck=`).
- Gap zinapoyasi va Xatolarim o‘quvchining barcha boshlangan so‘zlaridan foydalanadi, o‘z so‘zlari ham shunga kiradi.
- Bo‘lim testiga ("Bilaman" va bo‘limni yakunlash) o‘z so‘zlari kirmaydi.
- "So‘z qo‘llanishi" ("Qaysi so‘z to‘g‘ri?"): to‘plamlar bo‘limlar tagida chiqadi. Lug‘at so‘zi tekshirilgan savollari bilan darhol tayyor; AI so‘zlari uchun "Tayyorlash" (10 ta so‘zga bitta AI chaqiruvi, `/api/vocabulary/decks/{key}/usage`). Mashqni bo‘lim va to‘plamlardan birga tuzish mumkin.

**Ma’lum chegara:** hali nashr qilinmagan bo‘limdagi tekshirilgan so‘z shaxsiy nusxa sifatida qo‘shiladi; bo‘lim keyin nashr qilinib ochilsa, u so‘z kursda ham chiqadi.

## L-52 · 2026-10-28 · Tuzoq sahnasi

Kartochkadagi o‘zbekcha tuzoq endi oddiy matn emas, kichik sahna bo‘lib chiqadi:
1. vaziyat ("«Ishga boraman» deyishda:");
2. o‘zbek odatda aytadigan koreyscha (회사에서 가요) — ustidan qizil chiziq va ✗;
3. to‘g‘risi (회사에 가요) ✓ bilan va tinglash tugmasi bilan;
4. oxirida mavjud tuzoq izohi.

"Qayta ko‘rsatish" bor. Animatsiyani faqat CSS qiladi; `prefers-reduced-motion` bo‘lsa hammasi birdan chiqadi. Quizpilot darsidan olingan g‘oya (Johnny bilan boshqa chatda kelishilgan, A bosqich). Spec §1.4 ga mos: o‘yin elementi yo‘q, faqat ko‘rsatish usuli.

**Kontent:**
- `CatalogWord` va `PersonalWord` ga uchta ixtiyoriy maydon qo‘shildi: `TrapCue`, `TrapWrong`, `TrapRight`. `TrapUz` o‘zgarmaydi va izoh bo‘lib qoladi.
- Qoidalar (`CatalogContent.CheckScene`):
  - ikkala koreyscha qator birga bo‘ladi, Hangul’da, 60 belgigacha, bir-biridan farqli;
  - vaziyat ixtiyoriy, o‘zbekcha lotinda, 120 belgigacha;
  - sahna faqat tuzoq izohi bor so‘zda bo‘ladi.
- Ikkalasi bo‘sh bo‘lsa, kartochka hozirgidek matn ko‘rsatadi.

**Jarayon (spec §2.4):**
- /kontent dagi "Tuzoq sahnalari" tugmasi 10 tadan so‘z uchun bitta AI chaqiruvi qiladi (`trap-scene`).
- AI faqat izohda yozilgan haqiqiy xato–to‘g‘ri juftligini ajratadi. Juftlik bo‘lmasa (masalan, 하다 dagi "yaxshi xabar"), sahna bo‘sh qoladi va bu so‘z qayta so‘ralmaydi (`TrapSceneAskedAt`).
- AI qoralamasi `TrapScenePending` holatida bo‘ladi va muharrir tasdiqlamaguncha o‘quvchiga ko‘rinmaydi. Tasdiqlashning ikki yo‘li bor: "Sahnani shundayicha tasdiqlash" yoki so‘zni saqlash.
- Izoh o‘zgarsa, AI yana so‘ralishi mumkin.

**Mening so‘zlarim:** AI so‘ziga ham sahnani AI yozadi. U so‘z kartasida "AI izohi" belgisi bilan ko‘rinadi, muharrir tekshiruvi yo‘q (L-51 dagidek). Lug‘atdan qo‘shilgan so‘z esa lug‘atning tasdiqlangan sahnasini oladi.

**Ovoz:** to‘g‘ri variantni Azure (ko-KR) o‘qiydi, avtomatik emas, tugma bosilganda: telefon brauzerlari ovozni faqat bosishdan keyin chalishga ruxsat beradi. Bo‘lim kirishi (B bosqich) uchun o‘zbekcha diktor ovozi keyin Azure va ElevenLabs namunalarini solishtirib tanlanadi.


## L-53 · 2026-10-29 · Qayta auditdagi oltita holat

Johnny qayta auditdagi xatolarni tuzatish, PR ochish, CI yashil bo‘lsa merge qilish va deploy’ni kuzatishni topshirdi.
- **Premium:** promo javobi so‘rov tartib raqami, tarif, valyuta va kod bilan mos kelgandagina qo‘llanadi. Tanlov almashtirilganda eski chegirma bekor bo‘ladi. Hisob ketayotganda summa va chek yuborish havolasi tayyor deb ko‘rsatilmaydi.
- **Shaxsiy so‘z AI kvotasi:** gateway natijasi endi foydalanish yozuvi ID’sini ham olib yuradi. Karta validatsiyadan o‘tmasa yozuv muvaffaqiyatsiz deb belgilanadi; tokenlar, narx va umumiy xarajat/abuse limitlari saqlanadi. Bepul uchta muvaffaqiyatli karta kvotasi bunday javobdan kamaymaydi.
- **Katalog sahnasi:** umumiy katalog LearningItem’i sahnani faqat joriy katalogdan oladi. Katalogda sahna yo‘q yoki tasdiqlanmagan bo‘lsa, oldingi shaxsiy snapshot qaytmaydi. AI/shaxsiy LearningItem sahnasi saqlanadi.
- **Sahna javobi:** aniq ID va to‘liq null maydonlari «bu so‘zda sahna yo‘q» degani; yo‘qolgan/yaroqsiz yozuvlar bunga teng emas. Faqat yaroqli sahna yoki aniq null javobga AskedAt yoziladi, qolganlari qayta so‘raladi. Butun javob yaroqsiz bo‘lsa 503 va qayta urinish.
- **Koreyscha IME:** Mening so‘zlarim sahifasidagi Enter composition, repeat va modifier vaqtida qidiruv yubormaydi.
- **Kuniga 10 yangi o‘z so‘zi:** IntroduceOn eng erta sanani saqlaydi, ammo tanaffusdan keyingi barcha eski sanalarni birdan ochmaydi. Birinchi review event’lari mahalliy kun bo‘yicha sanaladi; qolgan o‘rinlarga eng eski boshlanmagan so‘zlar tanlanadi. Boshlangan so‘zning ikkinchi yo‘nalishi va muddati kelgan takrorlar cheklanmaydi. Undo ko‘rilgan so‘zni yana «ko‘rilmagan» qilmaydi; texnik xato boshlanish hisoblanmaydi. Qo‘lda drill cheklovsiz qoladi. Yangi ustun yoki migratsiya kerak emas.

## L-54 · 2026-10-29 · Admin nashr qiladigan bo‘lim tanishtiruvi

Johnny tasdiqlagan oqim: bo‘limning tekshirilgan so‘zlari → admin AI ssenariy so‘raydi → har bir so‘zni tekshiradi/tahrirlaydi → ssenariyni tasdiqlaydi → ovozlar tayyorlanadi → admin tayyor darsni eshitib nashr qiladi. O‘quvchiga faqat nashr qilingan dars ochiladi. Namunaning sokin binafsha, qog‘oz katakli doska va Bomi dizayni tanishtirish sahifalarida saqlanadi; lug‘at va test mantig‘i o‘zgarmaydi.

- `UnitIntroduction` — alohida versiya, tekshirilgan katalogning nusxasi va SHA-256 barmoq izi. So‘z ma’nosi, tartibi yoki kontent versiyasi o‘zgarsa eski qoralama tasdiqlanmaydi/nashr bo‘lmaydi; admin uni arxivlab yangisini yaratadi. Qayta bo‘lishda bo‘sh draft bo‘lim o‘chirilsa, unga tegishli nashr qilinmagan tanishtirish ham cascade bilan o‘chadi; nashrdagi bo‘limlar mavjud qoidaga ko‘ra o‘chirilmaydi. Nashrdagi nusxa o‘zgarmaydi, yangi nusxa nashr bo‘lganda oldingisi bitta tranzaksiyada arxivlanadi. Avval nashr qilingan audio o‘sha darsni ochib turgan o‘quvchi uchun saqlanadi.
- Barcha yangi kontent endpoint’lari **Admin** policy ostida (mavjud so‘z muharriri huquqidan kengaytirilmaydi). Ssenariy, ovoz va nashr amallari auditda yoziladi. Xmin va bo‘lim bo‘yicha operation lock eski oynaning pulli generatsiyasini to‘xtatadi. AI bir so‘rovda 3 ta so‘z, ovoz bir so‘rovda bitta yozuv tayyorlaydi; sahifa davom ettiradi, to‘xtatish/qayta ochish mumkin.
- Har so‘zda 2–5 doska qadami: ma’no → misol → mavjud tuzoq bo‘lsa chuqurroq izoh. Haqiqiy tuzoq bo‘lmasa uydirilmaydi. Diktor matni o‘zbekcha lotin, koreyscha alohida maydonda. Har bir qadamning o‘z to‘liq MP3 yozuvi bor: ElevenLabs o‘zbekcha diktor, mavjud Azure/OpenAI TTS koreyscha talaffuz. Yozuvlar persistent `IFileStore`da profil+matn xeshi bilan umumiy keshlanadi; xarajat mavjud `AiUsageService`ga characters/tts sifatida yoziladi.
- Klient faqat ko‘rsatish/ijro qiladi. Keyingi qadamga **audio `ended` hodisasi** orqali o‘tiladi; taxminiy sekund yoki umumiy yozuvni kesish yo‘q. Tarmoq/audio/autoplay xatosi darsni to‘xtatadi; avtomatik tashlab ketmaydi. Bir audio element (iOS), oldindan keyingi yozuvni yuklash, pauza/tezlik/qayta eshitish, reduced-motion. Ko‘rish va o‘tkazib yuborish o‘quv natijasi hisoblanmaydi, test yoki takrorlash progressini o‘zgartirmaydi.
- Ochiq bo‘limning nashr qilingan tanishtiruvi birinchi kirishda taklif qilinadi; `qadam=1` jadvalni to‘g‘ridan ochadi. Dars nashr qilinmagan bo‘lsa eski jadval oqimi ishlaydi. Qolgan joy va o‘tkazib yuborish belgisi foydalanuvchi+dars versiyasi bo‘yicha qurilmada saqlanadi.
- Railway `app` sozlamalari Studio’dagi `ELEVENLABS_API_KEY`, `ELEVENLABS_VOICE_ID`, `ELEVENLABS_MODEL`ga reference bilan ulanadi. Kalit qiymati brauzerga yoki repoga chiqmaydi; Studio kodi va sozlamalari o‘zgartirilmaydi. Real birinchi darsni yaratish, ovoz sifatini eshitish va nashr qilish adminning amali bo‘lib qoladi.

**L-52 qo‘shimcha (2026-10-29): sahnalarni tekshirish.** Johnny 2-bo‘limdan boshlab "AI qoralamasi" belgisini ko‘rmadi. Sababi: u bo‘limlardagi izohlarni AI yozgan, ularda aniq xato iqtibos qilinmagan; AI bu so‘zlarga sahna yozmagan, sahifa esa buni ko‘rsatmagan.
- Bo‘lim sahifasida "Tuzoq sahnalari" paneli bor. Unda to‘rtta son: tekshirish kutmoqda, tasdiqlangan, AI xato topmadi, hali so‘ralmagan.
- "Tekshirish" ro‘yxati faqat qoralamalarni ko‘rsatadi: izoh va o‘quvchi ko‘radigan ko‘rinish. Har birida Tasdiqlash, Tahrirlash va Olib tashlash tugmalari bor, oxirida "Hammasini tasdiqlash".
- Har so‘z kartasida sahna holati ko‘rinadi.
- "Topilmaganlarni qayta so‘rash": AI ko‘rsatmasi yumshatildi. Izohda iqtibos bo‘lmasa ham, aniq chalkashlik aytilgan bo‘lsa (ikki o‘xshash so‘z yoki shakl, noto‘g‘ri qo‘shimcha, so‘zma-so‘z tarjima), AI juftlik yozadi. Har juftlikni muharrir tekshiradi.
- Sahna nashrni to‘xtatmaydi. Oldingi bo‘limlarga (1–20) ham shu panel orqali qaytiladi.

**L-54 qo‘shimcha (2026-10-29): koreyscha so‘zni koreys ovozi aytadi.** Johnny A-1 darsini eshitdi. O‘zbek diktor diktor matnidagi koreyscha so‘zni ("hada fe’li") o‘zbekcha talaffuz qilgan.
- Diktor matnida koreyscha so‘z Hangulda, «» ichida yoziladi: `«하다» fe’li …`. AI shunday yozadi. Qo‘shtirnoqsiz yozilgan Hangulni tekshiruv o‘zi «» ichiga oladi. «Ishga boraman» kabi o‘zbekcha iqtiboslar o‘zgarmaydi.
- Ovoz tayyorlashda qadam bo‘laklarga bo‘linadi: o‘zbekcha qismni ElevenLabs diktori, «koreyscha» qismni koreyscha so‘zlar uchun ishlatiladigan Azure ovozi o‘qiydi. Bitta so‘rov bitta bo‘lak tayyorlaydi. Bo‘laklar `IntroductionBeat.Parts`da tartib bilan saqlanadi. Eski darslarda bitta `AudioKey` qoladi va ular avvalgidek ishlaydi.
- Pleyer bo‘laklarni qurilmada bitta yozuvga ulaydi: bir xil tezlikda dekodlaydi, bosh-oxiridagi jimlikni kesadi, balandlikni diktor darajasiga tenglaydi, 50 ms nafas va 8 ms fade qo‘shib WAV qiladi. Serverda MP3’larni qo‘shib bo‘lmaydi, chunki ElevenLabs 44.1 kHz/128k, Azure esa 24 kHz/48k formatda keladi.
- Bitta qadamda ko‘pi bilan 6 ta qisqa (60 belgigacha) koreyscha qism bo‘ladi.

## L-55 · 2026-10-31 · Krossvord

Johnny gazetadagi krossvordni taklif qildi. Avval artifact namunasida sinab ko‘rildi, so‘ng ilovaga qo‘shildi (Mashq → 05 Krossvord).
- **Katak = bitta Hangul bo‘g‘in.** Yozish katakma-katak emas: so‘z tanlanadi, pastdagi maydonga butun so‘z yoziladi (koreys klaviaturasi bo‘g‘in tugaguncha qaysi katak ekanini bilmaydi). Ishora — o‘zbekcha ma’no (birinchi ma’no, `;` gacha).
- **So‘zlar** ochilgan (Open yoki Passed) bo‘limlarning istalgan so‘zidan olinadi, ko‘rilmaganlari ham (Johnny: "userni juda avaylamaymiz"). Bir bo‘g‘inli va Hangul bo‘lmagan so‘zlar kirmaydi.
- **Bo‘lim tanlash va turli-tumanlik (2026-11-01):** Johnny 5 bo‘lim bilan sinadi — ketma-ket krossvordlarda deyarli bir xil so‘zlar chiqdi. Sabab: joriy bo‘lim va unutilgan so‘zlar har doim birinchi sinalardi (8–12 so‘zga ~25 ta), eng ixcham panjara esa oson kesishadigan so‘zlarni qayta-qayta tanlardi. Endi: (1) bu ustunlik olib tashlandi — tanlangan bo‘limlarning barcha so‘zlari teng; (2) o‘quvchi ochilgan bo‘limlar ichidan tanlaydi (Mashqdagidek chiplar), kamida 2 ta (Katta uchun 3); hech biri tanlanmasa — barcha ochilganlar; (3) oxirgi 2 krossvord so‘zlari navbat oxiriga suriladi va panjara bahosida har biri jarima oladi (ixchamlikdan ustun), shuning uchun ular faqat yangi so‘z yetmaganda qaytadi.
- **Generator** (`CrosswordGenerator`): har bir keyingi so‘z umumiy bo‘g‘inda kesishadi, yonma-yon tegmaydi, 120 urinish, eng ko‘p so‘zli va eng ixcham panjara olinadi, kenglik ≤ 10 katak (telefon). So‘z oxiridagi 다 ustida ko‘pi bilan 2 kesishuv: 하다/있다/같다 kesishuvi hech narsa o‘rgatmaydi, lekin to‘liq taqiqlansa panjara 4–5 so‘zga tushib qoldi.
- **Ochilishi:** 2 bo‘lim ochilganda. Faqat 1-bo‘lim bilan 20 urinishda har safar 4 so‘z chiqdi. Kichik (~8) va O‘rta (~12) — 2 bo‘lim, Katta (~16) — 3 bo‘lim. Yopiq o‘lcham qulf bilan ko‘rinadi; yechilgandan keyin "Katta krossvord 3-bo‘limda ochiladi" va joriy bo‘limga havola (ma’lumot, bosim emas).
- **Saqlanadi:** krossvord serverda (`crosswords`, so‘zlar jsonb), bitta faol; qayta kirganda "Davom ettirish / Yangisini boshlash". Javob va ishoralar serverda tekshiriladi; ochiq so‘zning koreyschasi klientga kelmaydi.
- **Yordam zinapoyasi:** talaffuz (bepul, kartochkadagidek), misol gap (so‘z yoki o‘zagi `＿＿` bilan yashirilgan; yashirib bo‘lmasa taklif qilinmaydi), bo‘g‘in ochish (istalgan yopiq bo‘g‘in, oxirgisi ham — o‘quvchi tiqilib qolmaydi), so‘zni ochish (tasdiq bilan). Kesishuvlardan to‘liq ochilib qolgan so‘z o‘zi topilgan hisoblanadi.
- **O‘yin, jadval emas:** kartochka takrorlash vaqti o‘zgarmaydi. Yozib topilgan so‘z Xatolar daftarida to‘g‘ri natija, ochib berilgani xato ("krossvord" manbasi) — so‘z kartochkada qaytadan chiqadi. Reyting/streak yo‘q (§1.4). Bepul, AI ishlatilmaydi.

## L-56 · 2026-11-01 · Ochiq so‘z sahifalari (SEO)

Sayt Blazor WebAssembly: bot `index.html` dan faqat "Koreyscha · Yuklanmoqda…" ni ko‘radi, `MapFallbackToFile` har URL’ga shu qobiqni qaytaradi, sitemap/robots yo‘q edi — Google’da sayt indekslanmagan. Qaror: `Lugat.Api` serverda tayyor HTML qaytaradigan ochiq "kirish eshigi" sahifalari; Blazor ilovaga tegmaydi.
- **Marshrutlar (auth’siz, fallback’dan oldin):** `GET /soz/{slug}` — bitta so‘z (so‘z, o‘qilishi, tarjima, so‘z turi, daraja, misol, "Ilovada yodlashni boshlash" → `/bolimlar/{UnitId}?from=soz`, shu bo‘limdan 8 ta qo‘shni so‘z); `GET /soz` — daraja bo‘yicha ro‘yxat, 500 tadan `?sahifa=n`; `GET /sitemap.xml` (bosh sahifa, `/soz`, sahifalar, har so‘z, `lastmod = CatalogWord.UpdatedAt`); `GET /robots.txt` (`/admin`, `/api` yopiq, `Sitemap:` qatori). Kesh `public, max-age=21600`; topilmasa HTML 404 + `noindex`.
- **Faqat ochiq so‘z:** `CatalogWord.Status = Reviewed`, `Unit.Status = Published`, tarjima bor. O‘quvchi ma’lumoti o‘qilmaydi. Mantiq `Application/Seo/SeoService`da, HTML `Api/Seo/SeoEndpoints`da; barcha matn `HtmlEncode`, JSON-LD (`DefinedTerm`, `inDefinedTermSet` "Koreyscha lug‘ati") `<`, `>`, `&` ni ekranlaydigan enkoder bilan. `<head>`: title "사랑 (sarang) — o‘zbekcha tarjimasi va misol | Koreyscha", description, canonical, og:*, twitter:card. Tashqi JS va shrift yo‘q; ranglar ilovaniki (qizil `#ec3013`, kulrang qog‘oz), qorong‘i rejim. Pastda manba: 국립국어원 「한국어 학습용 어휘 목록」 (KOGL 1-tur) — litsenziya shu atributsiyani talab qiladi.
- **Slug — bazada saqlanadi (`word_slugs`, migratsiya `WordSlugs`).** Har safar hisoblanadigan slug barqaror emas: keyin xuddi shu romanizatsiyali so‘z nashr qilinsa, birinchisining URL’i o‘zgarib ketardi. Shuning uchun so‘z birinchi marta ochiq bo‘lganda slug bir marta beriladi va hech qachon o‘zgarmaydi (romanizatsiya keyin tahrirlansa ham). Qoida: romanizatsiya → kichik lotin, tire; band bo‘lsa `-{homonym}`, keyin `-{so‘z turi}` (masalan `gada-ot`), keyin `-2`, `-3`; romanizatsiya bo‘sh bo‘lsa `soz-…`. Chastotasi yuqori so‘z oddiy slugni oladi. Alohida jadval: slug berish `catalog_words` qatorining xmin’iga tegmaydi (muharrir 409 olmaydi); unique indeks + operatsiya qulfi bir vaqtdagi berishni himoya qiladi.
- **Nega Blazor prerender emas:** standalone WASM’ni prerender qilish uchun Blazor Web App’ga o‘tish (server render + interaktiv WASM) kerak — butun ilova, service worker, auth va PWA keshi qayta ko‘riladi; har sahifa prerenderi API chaqiruvlarini serverda ham ishlatadi. Bizga faqat ochiq lug‘at sahifalari kerak, ularga Blazor kerak emas: oddiy HTML eng tez ochiladi va eng arzon.
- **Service worker:** `/soz…`, `/sitemap.xml`, `/robots.txt` ga tegmaydi — aks holda o‘rnatilgan PWA ularni keshdagi `index.html` bilan almashtirardi (JS testi). `index.html` boot blokida qisqa tushuntirish va `/soz` havolasi.
- **Asos domen:** `Seo:BaseUrl` (standart `https://koreyscha.com`) — canonical va sitemap Railway domeniga emas, shu domenga ishora qiladi.
- Cloudflare: zonada "managed robots.txt"/content signals yoqilgan bo‘lsa, u bizning `/robots.txt` ni almashtirishi yoki o‘ziga qo‘shishi mumkin — Johnny tekshiradi.

## L-57 · 2026-11-02 · Yangi ko‘rinish: kunduzi "Sokin", kechasi "Tungi"

Johnny: dizayn quruq va "bachkana"ga yaqin, boshqa saytlarda har detal chiroyli ishlangan. Uch uslub namunasi (artifact: Sokin, Studio, Tungi) ko‘rsatildi; Johnny Sokin va Tungi’ni tanladi.
- **Yorug‘ rejim = Sokin:** iliq qog‘oz fon (`#f6f2ed`), oq kartochkalar (`--color-card`), yumshoq soya, marjon-qizil (`#e5533d`).
- **Qorong‘i rejim = Tungi:** chuqur siyoh fon (`#0f1117`) yuqorida iliq nur (`--page-glow`), shishasimon kartochkalar (ingichka ichki chiziq), asosiy tugma gradient va nurli soya.
- Almashish mavjud mexanizm bilan: Profil → Sozlamalar → Mavzu (Yorug‘ / Qorong‘i / Qurilma). "Qurilma" — telefon kechqurun qorong‘i rejimga o‘tsa, ilova ham Tungi’ga o‘tadi.
- **Shrift ikkala rejimda bitta** — Plus Jakarta Sans (+ Noto Sans KR): rejim almashganda boshqa ilovaga o‘tgandek tuyulmasin, ikkinchi shrift yuklanmasin. Archivo olib tashlandi.
- D-25’dagi "0 radius, 2px chiziqlar" bekor: kartochkalar `--radius-lg` 22px, tugma/maydon 12px, chip va tablar "pill". Qizil hamon faqat harakat uchun, "xato" ma’nosida emas.
- 2-bosqich: sozlamalar qatorlari kartochka guruhida (`.list-row` ketma-ketligi `:has()` bilan bitta yumaloq guruh), Profil/Admin plitkalari, Premium tariflari va to‘lov kodi, Xatolar va boshqa so‘z ro‘yxatlari, kirish sahifasi, bo‘lim jadvali, test natijasi, krossvord kataklari va ishora paneli.
- Bosqichlar: (1) tokenlar va umumiy elementlar — tugmalar (bosish/ustiga kelish holatlari), kartochkalar, ro‘yxat guruhlari, chip, segment, maydon, pastki menyu, bo‘lim qadamlari, kartochka baholash tugmalari; (2–3) ekranma-ekran sayqal.
- **/soz sahifalari ham yangi ko‘rinishda (2026-11-02):** so‘z kartochkasi, misol bloki, CTA va ro‘yxatlar Sokin/Tungi ranglari bilan (o‘sha tokenlar, `prefers-color-scheme`). Shrift — tizim shrifti: sahifa qidiruvdan darhol ochilsin, tashqi so‘rov yo‘q.
- **Manba tuzatildi:** /soz havolalari `?from=soz` edi, ilova esa faqat `src`/`utm_source` ni o‘qiydi (`MainLayout.CaptureSourceAsync`) — Google’dan kelganlar Admin → Manbalar’ga tushmasdi. Endi `?src=soz` (CTA va logotip havolasi); test `from=soz` yo‘qligini tekshiradi.

## L-58 · 2026-11-02 · Kirishsiz sinov sahifasi `/sinab`

Instagram Reels va `/soz` dan kelgan odam hech narsani ko‘rmasdan Telegram/Google bilan kirishi kerak edi. `/sinab` kirishsiz bir daqiqada ilovaning raqobatchilarda yo‘q ikki narsasini ko‘rsatadi: A-1 ovozli tanishuvidan parcha (L-54) va interaktiv tuzoq savollari (L-52). Kartochka ataylab yo‘q.
- **Server HTML, Blazor emas (TEXNIK ASOS):** Reels’dan kelgan odam telefonda WASM yuklanishini kutmasin. `/soz` bilan bir layout va CSS (L-57 ranglari), barcha matn `E()` bilan; ma’lumot `<script type="application/json">` da (`<` ekranlanadi). JS — `wwwroot/js/sinab.js` (modul): pleer, doska, tuzoqlar, manba. Ikki qismli qadamlar uchun `introduction.js` dagi `joinParts` eksport qilindi va dinamik import qilinadi (ilova pleeri o‘zgarmadi).
- **Faqat A-1 va 2 so‘z:** `IntroductionService.TasterAsync` faqat A darajaning 1-bo‘limidagi Published tanishuvdan `TasterWords = 2` so‘zni qaytaradi; ovoz havolalari `/api/sinab/audio/{word}/{beat}[/{part}]`. `TasterAudioAsync` faqat saqlangan kalitni o‘qiydi: yo‘q bo‘lsa 404, ElevenLabs/Azure hech qachon chaqirilmaydi. Learner/admin endpoint’lari va `AccessAsync` tekshiruvi o‘zgarmadi.
- **Tuzoq savollari:** `SeoService.TrapQuestionsAsync` — A-1, Reviewed + Published, `TrapWrong`, `TrapRight`, `TrapUz` bor, `TrapScenePending == false`, ko‘pi bilan 3 ta. **To‘g‘ri javob klientga boradi — ataylab:** o‘quv holati ham, baho ham yo‘q, faqat namoyish; takrorlash jadvaliga hech narsa yozilmaydi.
- **Manba:** `/sinab?src=X` → `sinab-X` (`SourceService.Normalize`, bo‘lmasa `sinab`). Sahifa ilova bilan bir xil `koreyscha.src` kalitini ishlatadi: bo‘sh bo‘lsa yozadi va bitta `/api/visits` yuboradi; ilova tashrifni qayta sanamaydi, kirishda `AttachSourceAsync` manbani akkauntga bog‘laydi. CTA `/?src=<qiymat>`. Instagram ichki brauzeri o‘z xotirasini alohida saqlaydi — keyin Safari’da kirgan odamning manbasi yo‘qolishi mumkin.
- Rate limit `sinab` (IP bo‘yicha 120/daq; bitta tashrif ~10 ta yozuv yuklaydi), sahifa va ovoz `public, max-age=3600`. Service worker `/sinab` ga tegmaydi, sitemap’da bor.
- O‘lchov: Admin → Manbalar (30 kun), `sinab-ig`, `sinab-soz`, `soz` — «Tashrif → Ro‘yxatdan o‘tish» va D7. Maqsad: Instagram’dan kelganlarning ro‘yxatdan o‘tishi to‘g‘ridan-to‘g‘ri `/?src=ig` dan kamida 1,5 barobar yuqori.


## L-59 · 2026-11-03 · «Bo‘lim tugadi» ulashish kartasi

O‘tgan o‘quvchi do‘stiga natijasini ko‘rsatsin va do‘sti kirishsiz `/sinab` ga kelsin. Bo‘lim testi o‘tilgan natija ekranida ikkinchi darajali «Do‘stga ulashish» tugmasi: 1080×1350 PNG karta + `https://koreyscha.com/sinab?src=ulash` (Manbalar’da `sinab-ulash`).
- **Faqat haqiqat:** karta faqat o‘tilgan `UnitFinal` testida chiqadi; matn «A-3 bo‘limini tugatdim (25 ta so‘z)», ball esa haqiqiy (S / T · P%). «Bilaman» testi (`Skip`), o‘tilmagan test yoki to‘g‘ri javob bo‘lmasa `UnitTestInfoDto.Share = null` — tugma yo‘q.
- **So‘zlar serverdan:** `TestService.DtoAsync` — shu testda to‘g‘ri javob berilgan so‘zlardan ko‘pi bilan `ShareWords = 3` ta, eng ko‘p ishlatiladigani birinchi (`FreqRank`, keyin `OrderInUnit`); tarjimaning birinchi ma’nosi (`;` gacha). Xato javob berilgan so‘z kartaga chiqmaydi.
- **Ko‘rinish mavzuga qarab:** Sokin — yorug‘ fon, oq kartada 3 qator; Tungi — qorong‘i fon, bitta katta so‘z #ff5a3c, qolganlari chip va «+N so‘z». Logotip ilovaning ㅋ belgisi. Shriftlar `document.fonts.load` bilan kutiladi (3 s dan keyin baribir chiziladi).
- **iOS:** `navigator.share` foydalanuvchi bosishidan darhol boshlanishi kerak, shuning uchun karta natija ekrani ochilganda oldindan chiziladi (`share.js` `prepare`), bosishda faqat ulashiladi.
- **Zaxira yo‘llar:** fayl bilan `navigator.share` → faqat matn va havola bilan `navigator.share` → `t.me/share` havolasi. Fayl bilan ulashganda havola alohida `url` emas, matn ichida: `url` berilsa iPhone’dagi Telegram faqat havolani yuborib, rasmni tashlab yuboradi (Johnny sinovi, 2026-11-03). Instagram story/xabar faqat rasmni oladi — storyda bosiladigan havola faqat qo‘lda qo‘yiladigan «Link» stikeri bilan bo‘ladi, shuning uchun kartada manzil yirik yozilgan. `AbortError` — bekor qilindi (xabar yo‘q); boshqa xato — «Ulashib bo‘lmadi».
- **Yangi hodisa kuzatuvi yo‘q** (ilovada bunday tizim yo‘q): natija Manbalar’dagi `sinab-ulash` qatori bilan o‘lchanadi. Spec §1.4 ga mos: majburlash, reyting yoki konfetti yo‘q, tugma ixtiyoriy.

## L-60 · 2026-11-03 · Bosh sahifaning statik boot landingi

Yangi tashrif buyuruvchi va Googlebot `/` da .NET WASM yuklanguncha faqat «Koreyscha / Yuklanmoqda…» ko‘rardi; sekin tarmoqda ekran bir necha soniya bo‘sh turardi. `/soz` va `/sinab` allaqachon server HTML (L-56, L-58), qolgan muhim sahifa `/` edi.
- **Statik landing `index.html` da (JS’siz):** brend, kichik «Yuklanmoqda…» (`role="status"`, `aria-live="polite"`, nuqta animatsiyasi `prefers-reduced-motion` da to‘xtaydi), 하다/있다, `h1` va pitch, asosiy tugma «Kirmasdan 1 daqiqada sinab ko‘rish» → `/sinab?src=bosh` (Manbalar’da `sinab-bosh`), «Koreyscha so‘zlar ro‘yxati» → `/soz`, «Bir bo‘lim — to‘rt qadam», 우리 va tuzog‘i, «Nima bepul», footer. O‘rnatish yo‘riqnomasi (InstallGuide) Blazor ichida qoldi. Mavjud `signin-page`, `landing-*`, `section-label` klasslari va Sokin/Tungi tokenlari; yangi rang yo‘q. `data-theme` Blazor’gacha yo‘q, shuning uchun qorong‘i rejim `prefers-color-scheme` bo‘yicha.
- **Miltillamasin:** Blazor sessiyani tekshirayotganda (`SessionStatus.Unknown`) `BootScreen.razor` aynan shu landingni chizadi; keyin kirish sahifasi chiqadi. Kirish sahifasida ham ikkinchi darajali «Kirmasdan 1 daqiqada sinab ko‘rish» (kirish tugmalari ostida) — tugma ko‘z oldida yo‘qolmasin. Havolalarda `target="_top"`: Blazor router `/sinab` va `/soz` ni o‘zi ochmasin (ular server sahifalari).
- **Kirgan foydalanuvchi:** `<head>` dagi skript `localStorage` da `lugat.refresh` (`SessionService.RefreshKey`) bo‘lsa `<html>` ga `returning` qo‘shadi; `.returning .boot-landing { display: none }` — faqat brend va «Yuklanmoqda…». Storage bloklangan bo‘lsa landing chiqadi, bu xato emas.
- **SEO:** `canonical`, `og:title/description/url`, `meta description` pitch bilan. `index.html` statik fayl, shuning uchun manzil `https://koreyscha.com/` to‘g‘ridan-to‘g‘ri yozildi (`Seo:BaseUrl` ishlatilmaydi): domen bitta, boshqa muhitlarda canonical ahamiyatsiz. Kirish sahifasidagi sarlavha ham `h1` bo‘ldi.
- **Ikki nusxa qoidasi:** matn `index.html` va `SigninIntro.razor` + `Landing.razor` da. Biri o‘zgarsa ikkinchisi ham (AGENTS.md); `tests/web/boot-landing.test.mjs` razor’dagi har bir jumla `index.html` da borligini tekshiradi.
- **Qilinmadi:** Noto Sans KR 900 olib tashlanmadi — kartochka, test va kirish sahifasidagi katta koreyscha so‘zlarda ishlatiladi. Server tomonda render (prerender) yo‘q: Blazor WASM standalone, statik nusxa yetarli.
- O‘lchov (dev build, Chromium 360px, ~Slow 4G + CPU ×4): FCP 1,6 s → 1,8 s (o‘zgarmadi), LCP 134,7 s → 1,8 s — asosiy matn endi birinchi bo‘yashda chiqadi. Lighthouse bu muhitda yo‘q; production’da Lighthouse mobile bilan qayta o‘lchanadi.

## L-61 · 2026-11-04 · O‘qituvchi o‘quvchining takrorlash va mashqlarini ko‘radi

Johnny: «7 kunda faol» faqat ilova ochilganini bildiradi; o‘qituvchi o‘quvchi har kuni ishlayaptimi yoki faqat test topshiryaptimi, bilmasdi. Uchta qo‘shimcha, hammasi faqat son (spec §9.2 yangilandi):
- **Takrorlash:** guruh jadvalida va o‘quvchi sahifasida «Takrorladi (7 kun)» — oxirgi 7 kunda javob berilgan kartochkalar, har biri bir marta («Eslay olmadim» ham sanaladi, texnik xato va bekor qilingan javob yo‘q) va «Takror kutyapti» — vaqti kelgan, hali takrorlanmagan kartochkalar (o‘quvchining Bugun sahifasi bilan bir xil hisob). Guruh uchun ikki so‘rov, o‘quvchilar soniga bog‘liq emas (so‘rovlar soni testi o‘tadi).
- **Mashqlar (o‘quvchi sahifasi, 7 kun):** Yozma mashq (necha so‘z), Sinov (mashq: aralash, «Qaysi so‘z to‘g‘ri?», talaffuz), Krossvord, Gap zinapoyasi, O‘z gapingiz, Tinglash — necha marta. Qilinmaganlari ko‘rsatilmaydi.
- **Xato manbasi:** xato so‘zlar jadvallarida «Qayerda» ustuni — xatolar daftaridagi mavjud manbalar (kartochka, bo‘lim testi, sinov, og‘zaki, qo‘llanish, zinapoya, yozma, krossvord). Yangi ma’lumot saqlanmaydi.
- **Ko‘rsatilmaydi:** javoblarning o‘zi, daqiqalar (ishonchsiz), o‘quvchilar reytingi (§1.4). Premium mashqlar (zinapoya, o‘z gapingiz, tinglash, talaffuz) soni bilvosita Premium borligini bildiradi — xatolar ro‘yxatidagi «zinapoya»/«og‘zaki» manbasi ham oldindan shunday edi; o‘quvchi guruhga qo‘shilishdan oldin buni rozilik matnida o‘qiydi (Join va Maxfiylik sahifalari yangilandi).

## L-62 · 2026-11-04 · Tanishtirishda koreyscha harf (jamo) nomi bilan aytiladi

A-2 ovozi yarmida to‘xtadi: Azure 2 belgili bitta koreyscha qismga har safar bo‘sh ovoz qaytardi (Railway: «Speech for 2 characters failed: Azure ovoz: bo‘sh javob»). Ssenariydagi «-ㄹ» kabi yolg‘iz harf (살다 o‘zagidagi ㄹ) ovoz o‘qiy oladigan matn emas.
- `IntroductionAudioService.Speakable`: koreys ovoziga berishdan oldin har bir jamo o‘qituvchi aytgandek nomi bilan (ㄹ → 리을, ㅂ → 비읍, ㅏ → 아), boshidagi/oxiridagi «-», «~» olib tashlanadi. Oddiy matn o‘zgarmaydi. Doskadagi va ssenariydagi matn o‘zgarmaydi, faqat aytilishi.
- Koreyscha qism baribir tayyorlanmasa, xato qaysi qism ekanini aytadi: ««…» uchun koreyscha ovoz tayyorlanmadi…».

## L-63 · 2026-11-04 · Web Push orqali takrorlash eslatmasi

Eslatma faqat Telegram bot orqali kelardi: Google bilan kirganlar umuman olmasdi. Spec §8 dagi «v1.1» Web Push endi v1 da (Johnny).
- **Paket:** `Lib.Net.Http.WebPush` 3.3.1 (MIT, qo‘llab-quvvatlanadi, .NET 6+ da platforma kriptografiyasi, BouncyCastle’siz). `WebPush` (web-push-csharp) yillardan beri yangilanmagan — olinmadi.
- **Sozlama:** `Push__PublicKey`, `Push__PrivateKey`, `Push__Subject` (standart `https://koreyscha.com`). Kalitsiz push o‘chiq: `GET /api/me/push/key` va `POST /api/me/push` 503, `PreferencesDto.PushAvailable = false`, Profil’da bo‘lim chiqmaydi.
- **Ma’lumot:** `push_subscriptions` (Id, UserId, Endpoint unique, P256dh, Auth, UserAgent, CreatedAt, LastSuccessAt, FailedAt). O‘quvchida bir nechta qurilma (ko‘pi bilan 10; 11-chisi eng eskisining o‘rnini oladi). Endpoint — qurilma: boshqa o‘quvchi shu telefonda yoqsa, obuna unga o‘tadi. Obuna yoqilganda `RemindersEnabled = true`. Hisob o‘chirilsa obunalar o‘chadi (FK cascade va `DeleteAsync`).
- **Bitta eslatma bir marta (Johnny bilan kelishildi):** occurrence outbox’da bir marta claim qilinadi (AC10), keyin: obuna qurilma bo‘lsa — hammasiga push; hech biriga yetmasa (yoki qurilma yo‘q) — Telegram. Ikkala kanal bir vaqtda ishlatilmaydi. Bir nechta qurilma — har biriga bitta bildirishnoma, bir xil `tag` (`lugat-reminder`) bilan, eskisi yangisiga almashadi.
- Push xizmati 404/410 qaytarsa obuna o‘chiriladi (`BotBlockedAt` mantig‘iga o‘xshash); boshqa xato — `FailedAt`, obuna qoladi. Logga endpoint emas, faqat push xizmatining hosti yoziladi. TTL 30 daqiqa (NOT03).
- Matn va qoidalar o‘zgarmadi: faqat muddati kelgan karta bo‘lsa, «Bugun N ta so‘zni takrorlash vaqti. ~M daqiqa.» Bildirishnoma bosilsa ochiq oyna fokuslanib `/takrorlash` ga o‘tadi yoki yangi oyna ochiladi (ikkala service worker’da bir xil kod). «Sinov xabari» ham shu qoida bilan.
- **Klient:** `js/push.js` — `state()` (install/unsupported/denied/ready/subscribed), `subscribe(key)` faqat tugma bosilganda ruxsat so‘raydi, `unsubscribe()`. iPhone’da brauzer ichida «avval ilovani bosh ekranga o‘rnating» va /ornatish havolasi; rad etilgan ruxsat uchun sokin tushuntirish. Vaqt va kunlar — Telegram bilan bitta jadval («Eslatib turish»).
- Rate limit `push` (foydalanuvchi bo‘yicha 30/soat). DELETE faqat o‘z obunasini o‘chiradi.
- **Taklif (PR 2):** o‘tilgan bo‘lim testi natijasida (`TestRun.razor`, «Ertaga takrorlash vaqti kelganda eslataymi?» · «Ha» / «Keyinroq»). Faqat serverda push bor, qurilma obuna bo‘la oladi (`state() == "ready"`) va shu qurilmada taklifga javob berilmagan bo‘lsa (`localStorage` `lugat.push.offer`). Birinchi bo‘limdan keyin chiqadi; oldin bo‘lim o‘tganlar ham keyingi o‘tishda ko‘radi. «Ha» yoki «Keyinroq» — bir marta, qayta chiqmaydi. Obuna kodi Profil bilan bitta (`Services/PushDevice.cs`).
- **Ko‘rsatkichlar (PR 2, Admin → Ko‘rsatkichlar):** (a) oxirgi 30 kunda faol o‘quvchilar kanal bo‘yicha: push / faqat Telegram (bot bloklanmagan) / yo‘q (eslatma o‘chiq ham «yo‘q»); ikkalasi bo‘lsa push. (b) birinchi o‘tilgan bo‘lim (`UnitProgress.PassedAt` eng kichigi, oxirgi 60 kun) kunidan aynan 1 va 7 kun keyin kartochka javobi bor-yo‘q, push obunasi bor va yo‘q guruhlarda. Obuna — hozirgi holat (obuna sanasi alohida saqlanmaydi), shuning uchun bu sabab emas, faqat yo‘nalish ko‘rsatkichi.

## L-64 · 2026-11-06 · «Nega Premium?»: kontekstli Premium oynasi (1-qism) va ishlab topilgan sinov (2-qism)

Bepul o‘quvchi Premium funksiyani ochganda izohsiz umumiy Premium sahifasiga, to‘g‘ridan-to‘g‘ri bank rekvizitlariga tushardi.

**1-qism — kontekst:**
- `PremiumFeatures.KeyOf(path)` (Contracts): rad etilgan yo‘ldan funksiya kaliti — `/api/mistakes` → `xatolar`, `/api/weak-points` → `zaif`, `/api/ladders` → `zinapoya`, `/api/traps` → `tuzoqlar`, `/api/listening` → `tinglash`, `/api/practice` → `gap`, boshqasi → null. Bu ko‘rinish kaliti, qoida emas: Premium tekshiruvi serverda qoladi (§0.6).
- `SessionService.PremiumRequired` kalitni beradi, `MainLayout` → `premium?f=<kalit>`. Mashqlar ro‘yxatidagi qulfli qatorlar ham `premium?f=…`; «Talaffuz» uchun `talaffuz` (u alohida yo‘lda emas, test ichida qulflanadi — kalit qatorning o‘zida).
- `GET /api/mistakes/count` (kirish kerak, Premium shart emas): faqat `{ count, days }` — xatolar daftaridagi so‘zlar soni, oxirgi 60 kun; so‘zlarning o‘zi qaytmaydi.
- Premium sahifasi: bepul o‘quvchida `?f=` ma’lum bo‘lsa, tariflardan oldin «Siz «…»ni ochmoqchi edingiz», funksiya nima berishi (bir jumla), `xatolar`/`zaif` uchun «So‘nggi N kunda K ta so‘zda adashgansiz…» (K > 0). Noma’lum kalitda blok yo‘q.
- Kelishildi (2-qism uchun): natija ekranida eslatma taklifi (L-63) ko‘rinsa, sinov qatori o‘sha ekranda chiqmaydi (bir ekranda ko‘pi bilan ikki taklif: ulashish + bittasi); ro‘yxatdan o‘tishda sinov olgan o‘quvchiga ishlab topilgan sinov berilmaydi («hech qachon Trial bo‘lmagan»).

**2-qism — ishlab topilgan sinov:**
- `Premium:EarnedTrialDays` (standart 3, 0 = o‘chiq). Shartlar serverda: hozir Premium yo‘q, hech qachon `Plan = Trial` obuna bo‘lmagan (ro‘yxatdan o‘tish sinovi ham), kamida bitta bo‘lim `Passed`.
- `GET /api/premium/trial` → `{ eligible, days }`; `POST /api/premium/trial` (kirish rate limiti) → `Trial`, `Source = Promo`, `premium:<user>` qulfi ostida. Sinov ishlab turganda qayta bosish o‘sha holatni qaytaradi; aks holda 409 va sabab o‘zbekcha («Sinov muddatidan avval foydalangansiz.», «Sinov birinchi bo‘lim testidan keyin ochiladi.», «Sinov muddati hozir yo‘q.»).
- Premium sahifasi: tariflardan oldin sinov kartasi; boshlangach holat yangilanadi («Premium faol … (sinov muddati)»), `?f=` bo‘lsa ««…»ni ochish» tugmasi.
- Bo‘lim testi natijasi: eslatma taklifi (L-63) ko‘rsatilmagan holdagina «Premium’ni 3 kun bepul sinab ko‘ring» havolasi.
- Tugash xabari: sinov tugashiga 24 soatdan kam (lekin 1 soatdan ko‘p) qolganda, keyin to‘langan obuna bo‘lmasa, bir marta (`ReminderDelivery`, kalit `trial-end:<obuna>`, `Slot = TrialEnd`), eslatma qoidasi bilan (avval push, bo‘lmasa bot); eslatmalar o‘chiq bo‘lsa yuborilmaydi; qayta urinilmaydi. Havola — `/premium`.
- Ko‘rsatkichlar (Admin → Ko‘rsatkichlar → «Premium sinovi»): 7/30 kunda boshlangan sinovlar; oxirgi 60 kunda tugaganlardan sinov boshidan tugaganidan 14 kun keyingacha to‘lov tasdiqlanganlar; `premium?f=` ko‘rishlari kalit bo‘yicha (30 kun) — yangi `premium_views` jadvali (kalit, Koreya kuni, son; o‘quvchi haqida hech narsa saqlanmaydi; faqat ma’lum kalitlar).

## L-65 · 2026-11-06 · /soz sahifasida tuzoq bloki va manba

**Nega:** bosh sahifa Koreyscha’ni «Har so‘zda — o‘zbeklar adashadigan joy» bilan taklif qiladi, Google’dan kelgan odam esa `/soz/{slug}` da faqat tarjima, o‘qilish va misolni ko‘rardi. Instagram (ChatPlace DM) dan so‘z sahifasiga berilgan havola Admin → Manbalar’da Google’dan kelganlar (`soz`) bilan aralashib ketardi.

**Nima o‘zgardi:**
- `SeoWord.Trap` (`SeoTrap`: izoh, vaziyat, xato va to‘g‘ri gap). **Izoh (`TrapUz`)** so‘z Reviewed bo‘lsa doim beriladi — u so‘z bilan birga tekshirilgan va ilova kartasida ham doim ko‘rinadi. **Sahna** (vaziyat va ikki gap) faqat `TrapScenePending == false` va ikkala gap bo‘lsa — kartadagi qoida bilan bir xil (`CatalogAdminService`), `/sinab` dagi shart ham shu. Brifda izoh ham `TrapScenePending` ga bog‘langan edi; Johnny bilan kelishildi: tekshirilmagan bu AI sahnasi, izoh emas.
- Sahifada misoldan keyin, CTA dan oldin «O‘zbeklar shu yerda adashadi»: sahna bo‘lsa avval «Qaysi biri to‘g‘ri?» (ikki variant tasodifiy tartibda), keyin izoh ochiq matn sifatida. Izoh savoldan oldin tursa, javobni aytib qo‘yardi; shuning uchun javobdagi `.why` bu sahifada faqat «✓ to‘g‘ri gap» ni ko‘rsatadi va izoh takrorlanmaydi. Izoh `hidden` emas — qidiruv tizimi ham o‘qiydi. Savol markup’i `/sinab` bilan bitta yordamchida (`TrapQuestion`).
- Sahna bo‘lsa `/js/sinab.js` ulanadi (yangi JS yo‘q). Sahnasiz so‘zda skript yo‘q.
- `?src=X` → `soz-X` (`SourceService.Normalize`, noto‘g‘ri yoki uzun bo‘lsa `soz`) — `/sinab` dagi usul. CTA, `/sinab?src=…` va logotip havolasi shu manbani oladi; canonical va og:url’da `src` yo‘q. Katta harfli manzil kichigiga 301 bilan o‘tganda `?src` saqlanadi.
- Meta description: tuzoq bo‘lsa «so‘z (o‘qilishi) — tarjima. {izohning 1-jumlasi} Koreyscha ilovasida bepul yodlang.» (160 belgiga sig‘ishi uchun umumiy «tarjimasi va misol» qismi tushadi); tuzoqsiz so‘zda o‘zgarmadi. JSON-LD o‘zgarmadi.

**Nega sahifa tashrif yozmaydi:** `sinab.js` `/api/visits` ni faqat `#start` havolasi bor sahifada yuboradi; so‘z sahifasida u yo‘q. Tashrifni ilova o‘zi bir marta sanaydi — odam `?src=soz…` havolasi bilan kirganda (`MainLayout`). Sahifa ham yozsa, Google’dan kelib hech narsa bosmagan har ko‘rish `soz` qatorini to‘ldirib, «Tashrif → Ro‘yxatdan o‘tish» ulushini buzardi. Shu sabab qurilmada manba ham saqlanmaydi (JS testi).

Ochiq: «shu bo‘limdagi boshqa so‘zlar» havolalari `src` ni o‘tkazmaydi — Instagram’dan kelib boshqa so‘zga o‘tgan odam `soz` bo‘lib sanaladi.

## L-66 · 2026-11-07 · Schema markup: WebSite va BreadcrumbList

Johnny brifida bosh sahifaga `SoftwareApplication` + `WebSite`, so‘z sahifasiga `DefinedTerm` + `BreadcrumbList`, tuzoq savoli uchun `FAQPage` so‘ralgan edi. Ko‘rib chiqib, faqat haqiqiy foyda beradiganlari qilindi (Johnny bilan kelishildi):
- **`/` — `WebSite`** (`index.html` `<head>`, birinchi HTML’da): `name` «Koreyscha», `alternateName` «koreyscha.com», `url`, `inLanguage` uz. Google qidiruvda sayt nomini shundan oladi; «Koreyscha» umumiy so‘z bo‘lgani uchun busiz domen ko‘rsatilishi mumkin. `SearchAction` yo‘q — saytda qidiruv yo‘q, Google sitelinks qidiruv qutisini o‘chirgan.
- **`/soz/{slug}` — bitta JSON-LD blokida `@graph`:** mavjud `DefinedTerm` (L-56, o‘zgarmadi; `inDefinedTermSet.url` — `/soz`) va yangi `BreadcrumbList`: Koreyscha (`/`) › So‘zlar (`/soz`) › so‘z. Bitta funksiya (`SeoEndpoints.WordJsonLd`) mavjud `SeoWord` dan yasaydi; URL’lar `Seo:BaseUrl` bilan to‘liq; so‘zda yo‘q maydon (romanizatsiya) `null` emas, umuman yozilmaydi; `?src` JSON-LD’ga tushmaydi.
- **Qilinmadi:** `FAQPage` — Google 2023-yildan FAQ natijasini faqat davlat va sog‘liqni saqlash saytlariga ko‘rsatadi, «Qaysi biri to‘g‘ri?» esa FAQ emas, viktorina va har sahifada bir xil savol. `SoftwareApplication` — rich result uchun reyting yoki sharh majburiy (bizda yo‘q, o‘ylab topilmaydi), «Android, iOS» PWA uchun noto‘g‘ri, `index.html` esa ilovaning barcha sahifalariga beriladi (`MapFallbackToFile`).
- Kutilgan natija kichik: sayt nomi va kompyuterdagi qidiruvda «Koreyscha › So‘zlar › …» zanjiri (telefonda Google uni ko‘rsatmaydi). `DefinedTerm` uchun Google’da rich result yo‘q.

## L-67 · 2026-11-10 · O‘qituvchining o‘z lug‘ati: fayldan guruhga vazifa

O‘qituvchilar (bir nechtasi bilan gaplashildi) bitta narsani so‘rashdi: o‘z kitobidagi darsning so‘zlarini yuklab, guruhga vazifa qilib berish. Bitta o‘qituvchida 3–4 ta guruh, har biri boshqa kitobda; bizning osondan qiyinga tartiblangan kurs so‘zlari o‘sha darsning mavzusiga mos kelmaydi. **Spec §0.3 va §3 dagi «PDF import yo‘q» qoidasi o‘zgartirildi (Johnny, 2026-11-08):** u kursning o‘z kontenti haqida edi; o‘qituvchi lug‘ati kurs kontenti emas.

**Nima bu:** `GroupDeck` (guruhga bog‘langan lug‘at: nom, holat Draft / Published / Archived) va `GroupDeckWord` (koreyscha, o‘qituvchining o‘zbekchasi, manba, lug‘atdagi so‘zga havola, o‘qilishi, misol, tuzoq, sahna). O‘qituvchi ikki ustunli faylni yuklaydi (xlsx/xls/txt/tsv/csv, `GroupDeckImport`: ustunlar tartibi ixtiyoriy, «학교 - maktab» bitta katakda ham bo‘ladi, raqam va sarlavha tashlab ketiladi, kirillcha tarjima rad etiladi), jadvalni tekshiradi, so‘z qo‘shadi/tahrirlaydi/o‘chiradi, «AI to‘ldirish»ni bosadi, «Guruhga berish»ni bosadi. 1-bosqich — fayl va qo‘lda kiritish; rasm va PDF keyingi bosqich.

**Tarjima doim o‘qituvchiniki.** AI uni o‘zgartirmaydi, baholamaydi; promptda tarjima ma’lumot sifatida beriladi va AI karta shu ma’noda yozadi (o‘qilishi, misol, tuzoq, sahna — `CatalogContent` qoidalari bilan tekshiriladi, o‘tmagani tashlanadi, so‘z ikki ustun bilan qoladi). Bir chaqiruvda 10 ta so‘z (`group-deck`), faqat lug‘atda yo‘q so‘zlar uchun.

**Lug‘atimiz bilan aralashmaydi, lekin bir so‘z bir xotira bo‘lib qoladi (Johnny, 2026-11-08):**
- O‘qituvchi so‘zi `CatalogWord`ga, bo‘limlarga, `/soz` sahifalariga tushmaydi. Faqat guruh a’zolariga ko‘rinadi.
- Lug‘atda bor so‘z (Reviewed) — mazmuni (o‘qilishi, misol, tekshirilgan tuzoq va sahna) undan olinadi, AI chaqirilmaydi. O‘qituvchining tarjimasi lug‘atdagi ma’nolardan biriga to‘g‘ri kelsa (`UnitTestGenerator.Meanings`), o‘quvchida kursning `LearningItem`i ishlatiladi (`SharedItemId`): keyin shu bo‘limga yetganda so‘z qayta «yangi» bo‘lmaydi. To‘g‘ri kelmasa — **alohida nusxa** (`Personal` item, o‘qituvchi matni bilan): karta darsga zid bo‘lmasin.
- O‘quvchi tomonida bu «Mening so‘zlarim» mexanizmi (L-51): `PersonalWord` qatorlari `GroupDeckId`/`GroupDeckWordId` bilan, `FromGroupDeck = true`. Kunlik takrorga kuniga 10 tadan qo‘shiladi (`IntroduceOn`), takrorlash navbati bitta. O‘quvchi avvaldan o‘zi qo‘shgan so‘z guruhga ham kirsa, qator ikkilanmaydi — faqat bog‘lanadi (`FromGroupDeck = false`) va lug‘at qaytarib olinganda o‘zida qoladi.
- Mashqlarda alohida tanlanadi: `WordDeckOptionDto.Key = "guruh:{id}"`, nomi «3-dars (Ansan)» — Aralash sinov, Talaffuz, Yozma mashq, «Qaysi so‘z to‘g‘ri?» (`PersonalWordService.DeckItems`). Bo‘lim testiga va bo‘limni yakunlashga kirmaydi. «Mening so‘zlarim»da o‘qituvchi lug‘atlari alohida chiplar; «Umumiy»ga kirmaydi; o‘quvchi bu so‘zni o‘chira yoki ko‘chira olmaydi (409).
- Qo‘shilganda (`GroupService.JoinAsync`) nashr qilingan lug‘atlar beriladi; chiqqanda, lug‘at qaytarib olinganda yoki guruh yopilganda olinadi: lug‘at yaratgan qatorlar o‘chadi, nusxa item’lar `IsActive = false` (tarix qoladi, DATA02), kurs item’i va o‘quvchining o‘z so‘zi tegilmaydi.

**Kim to‘laydi (Johnny, 2026-11-10):** o‘qituvchi — vaqtini tejagani va statistikani ko‘rgani uchun; 1-bosqichda bu oddiy Premium (`PremiumService.CanUseAiAsync`: AI to‘ldirish va «Guruhga berish» shuni talab qiladi; qoralama yaratish va tahrirlash bepul). **O‘quvchi to‘lamaydi:** guruh so‘zlari, kartochka, takrorlash, bepul mashqlar va sinov unga tekin; Premium ixtiyoriy — o‘qituvchi promo-kodi bilan (L-32), o‘qituvchi ulush oladi. Alohida «O‘qituvchi» tarifi keyin, narx konfiguratsiyada. 5 000 ₩ Koreya uchun arzon ekani ma’lum, avval ishlatib ko‘rishsin.

**Chegaralar:** lug‘atda 200 ta so‘z, fayl 2 MB, nashr qilingan lug‘at o‘zgartirilmaydi (faqat qaytarib olinadi — o‘quvchilarda bir xil bo‘lsin); «AI izohi» va «O‘qituvchidan» belgilari kartada; AI tuzog‘i o‘qituvchi ko‘rib tasdiqlagani (jadvalda ko‘rinadi, tahrirlanadi). Kitobdan matn saqlanmaydi: faqat so‘z va tarjima; misolni AI yangidan yozadi.

**Keyingi bosqichlar:** (2) rasm va PDF — AI ikki ustunli jadvalni o‘qiydi, o‘qituvchi tekshiradi; (3) o‘qituvchiga natija: har o‘quvchi lug‘atdan qanchasini o‘rgangani, sinov natijasi; (4) alohida tarif.

## L-68 · 2026-11-11 · O‘quvchi tomonida o‘qituvchi lug‘ati: alohida papka, jadval, sinov, krossvord

Johnny sinovidan (2026-11-11): o‘qituvchi lug‘ati «Mening so‘zlarim» ichida aralash chiqardi, tepadagi «Kartochkada takrorlash» hammasini olardi, jadval yo‘q edi, krossvordda bu so‘zlar yo‘q edi, o‘quvchi lug‘at sinovini qanday topshirishi aniq emas edi.

- **«Mening so‘zlarim»:** tepada «O‘qituvchi vazifalari» — har lug‘at alohida papka («1-dars · Ansan · Ustoz · 12 / 20 o‘rganilgan»). Pastdagi ro‘yxat, «Kartochkada takrorlash», to‘plam chiplari faqat o‘quvchining **o‘z** so‘zlari (`FromGroupDeck` so‘zlari chiqmaydi). O‘quvchi avvaldan o‘zi qo‘shgan va lug‘atga bog‘langan so‘z o‘z ro‘yxatida qoladi.
- **Lug‘at sahifasi** `/sozlarim/guruh/{id}` (`GET /api/my-words/group-decks/{id}`, berilmagan lug‘at — 404): holat (o‘rganilgan / o‘rganilmoqda / yangi), oxirgi sinov natijasi, so‘zlar jadvali o‘qituvchi tartibida (koreyscha, o‘qilishi, o‘zbekcha, holat); tugmalar: «Kartochkada yodlash» (60 tagacha), «Sinov topshirish», «Yozma mashq» (`?deck=` bilan tanlangan holda), «Krossvord» (6+ so‘z).
- **Lug‘at sinovi:** odatdagi Aralash sinov, faqat shu lug‘at tanlansa (`Decks = ["guruh:{id}"]`, bo‘lim yo‘q) `TestRun.GroupDeckId` yoziladi va nomi lug‘at nomi bo‘ladi (migratsiya `TestRunGroupDeck`). **O‘tish chegarasi yo‘q** (Johnny, 2026-11-11): bo‘lim testidagi 80% keyingi bo‘limni ochish uchun; bu yerda faqat ball, keyin o‘qituvchi hisobotida. Savollar soni so‘zlarga qarab: ≤ 12 → 10, ≤ 24 → 20, aks holda 30. Bo‘lim bilan aralashtirilgan sinov lug‘atniki hisoblanmaydi.
- **Krossvord:** `CrosswordHomeDto.Decks` (6+ so‘zli o‘qituvchi lug‘atlari), `StartCrosswordRequest.Deck`. Lug‘atdan krossvord uchun ochiq bo‘lim shart emas (bo‘limlar qoidasi L-55 o‘zgarmadi). So‘zlari bir-biri bilan kesishmasa (qisqa ro‘yxatda bo‘ladi) — bitta so‘zli krossvord emas, tushunarli xabar.

**O‘qituvchi tomoni (PR B, 2026-11-11):** `GroupDeckReport` — faqat o‘qituvchining o‘z ochiq guruhi va hozirgi a’zolari; sonlar va ballar, javoblarning o‘zi emas (spec §9.2).
- **Lug‘at hisoboti** (`GET /api/teacher/decks/{id}/report`, nashr qilingan lug‘at sahifasida): har o‘quvchi — o‘rgandi / jarayonda / boshlamagan (holat «Mening so‘zlarim»dagi qoida bilan: ikkala kartochka mustahkam = o‘rgangan), shu lug‘at kartochkalaridan oxirgi 7 kunda javob bergani (har kartochka bir marta), lug‘at sinovlari soni, oxirgisi va eng yaxshisi (%, texnik xatolar hisobga olinmaydi). Har so‘z — nechta o‘quvchi o‘rgangan, oxirgi 60 kundagi xatolar va nechta kishi; eng ko‘p xato qilingani tepada.
- **Xatolarda lug‘at nomi:** o‘qituvchi lug‘ati orqali kelgan so‘z guruh sahifasidagi «Eng qiyin 10 so‘z»da va o‘quvchi sahifasida lug‘at nomi bilan chiqadi («1-dars»), kursdagi bo‘lim nomi («A-9») bilan emas — so‘zni o‘qituvchi bergan (Johnny, 2026-11-11). Boshqa o‘qituvchining lug‘ati hisobga olinmaydi.
- **O‘quvchi sahifasi:** «Sizning lug‘atlaringiz» — har lug‘atdan nechtasi o‘rganilgani va oxirgi sinov.

## L-69 · 2026-11-11 · O‘qituvchi lug‘ati rasmdan va PDF’dan

L-67 ning 2-bosqichi. O‘qituvchi kitobni emas, o‘zi tayyorlagan ikki ustunli lug‘atni (koreyscha | o‘zbekcha) rasm yoki PDF qilib yuklaydi (Johnny, 2026-11-08).
- **Bitta yo‘l:** `POST /api/teacher/decks/{id}/import` fayl turiga qarab ishlaydi — `.xlsx/.xls/.txt/.tsv/.csv` avvalgidek o‘qiladi (AI’siz, bepul); `.jpg/.jpeg/.png/.webp` va `.pdf` AI’ga beriladi (`group-deck-read`). AI faqat ko‘rgan juftlarni ko‘chiradi: tarjima qilmaydi, tuzatmaydi, qo‘shmaydi, raqam va sarlavhani tashlab ketadi. Natija keyin xlsx bilan **bir xil** tekshiruvdan o‘tadi (`GroupDeckImport.Parse`: Hangul, lotin yozuvi, takror, 200 ta so‘z) va o‘qituvchi jadvalni ko‘rib, «Guruhga berish»ni o‘zi bosadi.
- **Provayderlar:** rasm Claude’ga `image` blok, ChatGPT’ga `image_url` qism sifatida; PDF avvalgidek (`document` / `file`).
- **Hajm:** rasm brauzerning o‘zida JPEG 2000 px ga kichraytiriladi (`RequestImageFileAsync`) — telefon surati tez yuklanadi va AI chegarasiga sig‘adi; rasm va PDF 5 MB gacha, Excel/matn 2 MB. Fayl saqlanmaydi.
- **To‘lov:** AI chaqiruvi bo‘lgani uchun rasm/PDF o‘qish Premium talab qiladi (AI to‘ldirish va nashr kabi); Excel va matn bepul.
- HEIC qabul qilinmaydi: iPhone’da rasm galereyadan tanlanganda brauzer o‘zi JPEG qiladi.

Keyingi (L-67 4-bosqich): alohida «O‘qituvchi» tarifi — o‘qituvchilar sinab ko‘rgach.

## L-70 · 2026-11-11 · Lug‘at sinovi bo‘lim testi kabi

Johnny sinovidan: o‘qituvchi lug‘atining sinovi faqat variantli edi — bepul o‘quvchida gapli (AI) savollar yo‘q, variantdan to‘g‘risini topish oson; bo‘lim testi esa qiyinroq va to‘g‘riroq. Endi faqat bitta o‘qituvchi lug‘ati tanlangan sinov (`Decks = ["guruh:{id}"]`, bo‘lim yo‘q) **bo‘lim testi generatori** bilan tuziladi (`UnitTestGenerator`, L-38): har so‘zga bitta savol — ma’nosini tanlash, koreyschasini tanlash, ma’nosidan koreyschasini **yozish** (40%), eshitib tanlash va eshitib yozish (ovoz xizmati bo‘lmasa ma’no savoliga almashadi). AI ishlatilmaydi, bepul va Premium o‘quvchiga bir xil. Uzun lug‘atdan har safar 30 tagacha so‘z yangidan tanlanadi; savollar soni so‘zlar soni (4–30). Noto‘g‘ri variantlar lug‘atdan va o‘quvchining boshqa so‘zlaridan. O‘tish chegarasi hamon yo‘q (L-68), ball o‘qituvchi hisobotiga tushadi. Boshqa sinovlar (Aralash sinov, bo‘lim bilan aralash) o‘zgarmadi.

## L-71 · 2026-11-11 · O‘qituvchi lug‘atiga muddat

Johnny: «deyarli 99 foiz o‘zbek o‘qituvchilari muddat beradi». O‘qituvchi lug‘atga bir kun tanlaydi (`PUT /api/teacher/decks/{id}/due`, `null` — olib tashlash); muddat o‘sha kunning oxiri, o‘qituvchi vaqt zonasida (`GroupDeck.DueOn`, `DueAt`). Bugundan oldin yoki 120 kundan uzoq bo‘lmaydi; e’londan keyin ham surish mumkin.

**Bajardi** (Johnny: «har so‘zni ko‘rishi kerak va sinovdan ham o‘tishi kerak»): lug‘atdagi har so‘z kamida bir marta kartochkada ko‘rilgan va lug‘at sinovi kamida bir marta yakunlangan — ikkalasi `DueAt` gacha. Muddatdan keyingi ish hisoblanmaydi (o‘qituvchi muddatni sursa, yangi muddatgacha hisoblanadi). O‘tish foizi yo‘q: oxirgi sinov bali ko‘rsatiladi, qancha ball yetarli ekanini o‘qituvchi o‘quvchilarga o‘zi aytadi. Bajarilgan vaqt — oxirgi kerakli qadam (so‘z yoki sinov) vaqti.

Jazo, reyting yoki uyaltirish yo‘q (§1.4): o‘quvchi faqat «Muddat: … · Qoldi: …» va «✓ Vazifa bajarildi» ko‘radi. Muddatdan taxminan bir kun oldin bajarmagan o‘quvchiga bitta eslatma (Push, bo‘lmasa Telegram; eslatmasi o‘chiq bo‘lsa yo‘q; `ReminderDelivery` orqali bir marta). Ma’lumotlar bazasiga faqat ikki ustun qo‘shildi (`GroupDeckDue` migratsiyasi).

## L-72 · 2026-11-13 · Birinchi ochilish tezroq, kirish tugmasi darhol

Johnny: Android’da Instagram yoki Google’dan kelgan foydalanuvchi «sinab ko‘rish»dan keyin ro‘yxatdan o‘tish joyini topolmagan — uzoq «Yuklanmoqda…», tugma faqat ilova yuklangach chiqqan. O‘lchov (360px, CPU 4× sekin): ilova birinchi marta ~2,9 MB yuklaydi; kirish tugmasi 4G’da ~10 s, sekin tarmoqda ~19 s dan keyin chiqardi, shu payt sahifada faqat yana «sinab ko‘rish» bor edi. Keyingi ochilish ~2,5 s.

1. **Kirish tugmasi ilovasiz** (`wwwroot/js/boot-signin.js`): bosh sahifaning statik qismida «Telegram orqali kirish» birinchi, Google tugmasi uning ostida, «Kirmasdan sinab ko‘rish» endi ikkinchi darajali. Ular `SignIn.razor` bilan bir xil endpoint’larga (`api/auth/telegram-login`, `api/auth/google`) yuboradi va refresh tokenni ilovaning o‘z kalitida (`lugat.refresh`) saqlaydi; ilova ishga tushganda sessiyani davom ettiradi. Agar ilova shu orada o‘z kirish ekranini ko‘rsatib bo‘lgan bo‘lsa, sahifa bir marta qayta yuklanadi. Tugma ~2 s da ishlaydi.
2. **Ilovani oldindan yuklash**: `/sinab` (1 s dan keyin), `/soz` va so‘z sahifalari (8 s dan keyin) sahifa yuklangach ilova fayllarini (`_framework/*.wasm`, `*.js`, ilova CSS/JS) past ustuvorlik bilan `prefetch` qiladi. Darhol chiqib ketgan mehmon hech narsa yuklamaydi. Sinab ko‘rishdan keyin ilova 4G’da ~3,7 s, sekin tarmoqda ~5,3 s da ochiladi (avval 10 va 19 s).
3. **Yuklanish foizi**: «Yuklanmoqda… 40%» va ingichka chiziq (Blazor’ning `--blazor-load-percentage` qiymatlari).

## L-73 · 2026-11-14 · O‘qituvchi paneli: guruh xulosasi, 8 haftalik trend va «E’tibor bering»

Johnny: o‘qituvchi jadvalda faqat «oxirgi 7 kun»ni ko‘radi — o‘quvchi o‘syaptimi yoki tushyaptimi, kim yordamga muhtoj, 30 kishilik guruhda bir qarashda bilinmaydi. Spec §9.2 kengaytirildi (Johnny tasdiqladi).

- **Hisob serverda** (`Application/Teaching/TeacherInsightsService`), ikki endpoint: `GET /api/teacher/groups/{id}/insights`, `GET /api/teacher/students/{id}/insights`. Mavjud `GroupDetailDto`/`StudentDetailDto` o‘zgarmadi; yangi DTO’lar `GroupInsightsDto`, `WeekPointDto`, `StudentScoreDto`, `HomeworkSummaryDto`, `StudentRiskDto`, `RiskFlagDto(Kind, Detail)`, `StudentInsightsDto`, `TestPointDto`.
- **Haftalik hisob:** hafta Koreya vaqtida dushanba 00:00 dan. Takror — L-61 qoidasi: javob berilgan kartochka haftasiga bir marta («Eslay olmadim» sanaladi, texnik xato va bekor qilingan javob yo‘q). Bitta guruhlangan SQL: hafta raqami 8 chegara bo‘yicha `CASE`, so‘ng (o‘quvchi, karta, hafta) `DISTINCT` va guruhlash. Faollik — `user_activity_days`. Guruh sahifasi o‘quvchilar soniga bog‘liq bo‘lmagan sondagi so‘rov bilan yuklanadi (2 va 6 o‘quvchida so‘rovlar soni bir xil — test).
- **Xavf belgilari** (chegarada chiqadi, bir kun/bir ball oldin chiqmaydi), jiddiylik tartibida: `Inactive` (oxirgi faol kundan, hech faol bo‘lmagan bo‘lsa qo‘shilgan kundan, `Teaching:Risk:InactiveDays` = 3), `ScoreDrop` (oxirgi ikki bo‘lim testi — yakuniy yoki «Bilaman» — farqi ≥ `ScoreDropPoints` = 15), `HomeworkLate` (muddatli lug‘atning muddati o‘tgan va L-71 bo‘yicha o‘sha paytgacha bajarilmagan; muddatdan keyin `HomeworkLateDays` = 14 kun ro‘yxatda turadi, eski vazifa abadiy qizil bo‘lmasin), `DueBacklog` (kutayotgan karta ≥ `DueBacklog` = 100, o‘quvchining Bugun sahifasidagi hisob). Ro‘yxat eng jiddiy belgi, so‘ng belgilar soni bo‘yicha saralanadi.
- **Kartochkalar:** «Vazifani bajardi» — guruhning e’lon qilingan, muddati bor lug‘atlaridan eng kech muddatlisi; muddat o‘tgan bo‘lsa o‘sha paytgacha, aks holda hozirgacha bajarganlar (L-71 qoidasi). Lug‘at bo‘lmasa `null` — kartochka ko‘rinmaydi. «O‘rtacha test» — a’zolarning oxirgi bo‘lim testi o‘rtachasi; farq — 7 kun oldingi holatdagi xuddi shu o‘rtachaga nisbatan (u paytda test bo‘lmasa `null`).
- **Chegaralar** `IOptions<TeachingOptions>` (`Teaching:LowScorePercent`, `Teaching:Risk:*`), nomlari `.env.example` da. Vaqt `TimeProvider` orqali.
- **Grafik kutubxonasi qo‘shilmadi:** birinchi yuklanish og‘irlashmasin (L-72: ilova ~2,9 MB). Grafiklar Blazor ichida oddiy SVG (`TrendChart`, `WeekBars`, `ScoreBars`, `ScoreChart` uslubida): bitta seriya bitta grafikda, ikkinchi o‘q yo‘q, `aria-label`, har nuqta/ustunda `<title>`, ranglar mavzu tokenlaridan (qorong‘ida ham o‘qiladi).
- **Maxfiylik (§9.2) o‘zgarmadi:** faqat son va ball; javoblar, to‘lovlar, login yo‘q (test tekshiradi). Test ballari saralangan ro‘yxat faqat o‘qituvchiga; o‘quvchiga reyting ko‘rsatilmaydi (§1.4). Boshqa o‘qituvchining guruhi yoki o‘quvchisi — avvalgidek 404 (bor-yo‘qligi ham bilinmasin), o‘qituvchi bo‘lmagan foydalanuvchi — 403.
- Migratsiya yo‘q: kerakli indekslar bor (`review_events (OwnerId, OccurredAt)`, `user_activity_days (UserId, Day)`).

## L-74 · 2026-11-15 · Bir xil ma’noli so‘zlarga AI ishora yozadi

Johnny (admin sifatida): AI qoralamasi deyarli xatosiz, lekin shakli boshqa, ma’nosi bir xil so‘zlarni (아주 / 너무 "juda") ajratmaydi; o‘zbekchadan koreyschani yozganda o‘quvchi qaysi biri kutilayotganini bilmaydi, shuning uchun u tekshiruvda qavsga ishorani qo‘lda yozib chiqadi. L-37 dagi avtomatik «… emas» va admin ogohlantirishi bor edi, lekin AI ma’nolarni ko‘rmasdi va ishora yozilgandan keyin ham ogohlantirish qolardi.

- **Qoralama:** `<known>` endi oldingi so‘zlarni o‘zbekcha ma’nosi bilan beradi ("너무 — juda; haddan tashqari", qatorma-qator). Qoida: ma’no `<known>` yoki shu partiyadagi boshqa so‘z bilan bir xil bo‘lsa, shu ma’nodan keyin qavsda 2–6 so‘zli o‘zbekcha ishora — nozik farqi, qachon ishlatilishi yoki odatiy misol ("juda (ijobiy: juda yaxshi)", "juda (ortiqcha: juda qimmat)"). Ishorada koreys harfi va so‘zning o‘zi bo‘lmaydi (javobni aytib qo‘ymasin; tarjima tekshiruvi ham Hangulni qabul qilmaydi), qavs ichida «;» va «,» yo‘q. Shu partiyadagi juftlarga har xil ishora. Ma’no boshqa so‘zda bo‘lmasa — ishora yo‘q.
- **Ma’nolarni bo‘lish:** «;» va «,» endi faqat qavsdan tashqarida bo‘ladi ("juda (ijobiy, me’yorda); ko‘p" — ikki ma’no). Qavs ichi avvalgidek ma’noga kirmaydi.
- **Ishorali ma’no ajratilgan hisoblanadi** (`MeaningTwins.Unhinted`): umumiy ma’no qavsli ishora bilan yozilgan bo‘lsa — ilova o‘zining «… emas» ishorasini qo‘shmaydi (kartochka, yozma mashq, bo‘lim testidagi yozma savol) va kontent sahifasida ogohlantirish chiqmaydi. Juftlik o‘zi saqlanadi: test variantida bir-biriga distraktor bo‘lmaydi, yozma mashqda boshqasini yozish «Ma’nosi to‘g‘ri, boshqa so‘z» (L-37).
- **Admin:** bo‘lim sahifasi tepasida «Ishora kerak: N so‘z» va so‘zlar ro‘yxati (havola bilan), so‘z kartasida «Ishora kerak» belgisi va qisqa yo‘riqnoma. `UnitAdminDto.HintsNeeded`.
- Javob baholash (bo‘lim testida sinonimni xato demaslik) bu safar o‘zgarmadi — Johnny keyinroq hal qiladi.

## L-75 · 2026-11-16 · Audit: push himoyasi, adolatli test va qabul tekshiruvlari

Johnny auditda topilgan kamchiliklarni tuzatishni so‘radi. Ish `fix/audit-reliability` branch’da.

- Push endpoint: faqat FCM/Mozilla/Apple/Windows push hostlari, HTTPS/443, userinfo va fragmentsiz. Qabul qilishda
  ham, yuborishda ham tekshiriladi. Transport redirect/proxy’ni o‘chiradi, DNS manzillarini tekshiradi va aynan
  tekshirilgan public IP’ga ulanadi. Bu foydalanuvchi bergan URL orqali server ichki tarmog‘iga chiqishni to‘sadi.
- Obuna o‘zgarishi endpoint, so‘ng foydalanuvchi lock’i ostida o‘qiladi/yoziladi. Parallel transfer kalit/egani birga
  saqlaydi. Barcha `DbUpdateException`larni yutish olib tashlandi: saqlash xatosi muvaffaqiyat emas.
- Uchta yaroqli noto‘g‘ri variant yetishmasa savol yozmaga o‘tadi; tinglash savoli tinglab yozishga o‘tadi.
  Bir xil so‘z turkumi, to‘liq teng ma’no to‘plami va qavssiz sinonimlar `AcceptedAnswers` snapshot’ida saqlanadi.
  Kontekstli yoki qisman umumiy ma’noli so‘zlar avtomatik qabul qilinmaydi; tinglashda eshitilgan so‘z talab qilinadi.
  Snapshot test JSON’ida, klient DTO’sida yo‘q; davom etayotgan eski testlar qayta yozilmaydi. Migratsiya kerak emas.
- Production’da narxsiz yangi AI/ovoz chaqiruvi bloklanadi (`RequireKnownPrices=true`). Deploydan oldin amaldagi
  sanali tariflar kiritilishi kerak. Eski count fallback faqat explicit `false` bilan; test feyklari alohida opt-out.
- CI’da real Chromium/API/PostgreSQL smoke (390px, yorug‘/qorong‘i). Development login va sample kontent ishlatiladi;
  bu haqiqiy OAuth, pulli ovoz yoki fizik telefon sinovi deb ko‘rsatilmaydi.
- Root Railway volume tayyorlangach entrypoint `gosu app` bilan root huquqini tashlaydi. Restore rehearsal skripti
  faqat yangi `lugat_rehearsal_*` bazaga tiklaydi. Production restore va haqiqiy telefon sinovlari alohida qoladi.


## L-76 · Tekshirilgan Hangul talaffuzi (2026-11-16)

Johnny tasdiqlagan: yozilishi va aytilishi farqli so‘zlar yonida quloq belgisi; bo‘lim va ustoz lug‘ati tepasida
ularning soni va ochiladigan ro‘yxat. Talaffuz, izoh va mavjud TTS bepul. Premium havolasi mavjud
`sinov/ogzaki` mashqiga ulanadi; shu bo‘lim so‘zlari bilan yangi maxsus ovozli mashq bu relizga kirmaydi.
Alohida asosiy menyu yo‘q. Lotincha romanizatsiya sozlamasidan mustaqil; yozma javob hali asl imlo bilan.

`CatalogWord`, `GroupDeckWord`, `PersonalWord`: `PronunciationKo` (100), `PronunciationNoteUz` (500),
`PronunciationReviewed`. Bo‘sh qiymat «hali tekshirilmagan»; tekshirilgan o‘zgarmas o‘qilishda `PronunciationKo`
so‘zning o‘zi bo‘ladi. Faqat tasdiqlangan va imlodan farqli o‘qilish o‘quvchi DTO’siga kiradi. Son serverda hisoblanadi.
Eski yozuvlar avtomatik tasdiqlanmaydi; ommaviy kontentni ko‘rib chiqish alohida muharrir ishi.

Katalogda muharrir/admin, guruhda faqat egasi AI taklifini oladi, tahrirlaydi va aniq tasdiqlaydi. AI bitta so‘zning
lug‘aviy standart o‘qilishini taklif qiladi; xato/noaniq javob saqlanmaydi. AI mavjud gateway, narx va kunlik limitlardan
foydalanadi (`catalog-draft` / `group-deck`); bepul qo‘lda tahrir mavjud. AI tasdiqlangan qiymatni bosib yozmaydi.
Katalogdan guruhga talaffuz faqat tasdiqlangan, ma’nosi bo‘yicha yagona moslikda yoki yagona nomzodda olinadi.
Noaniq omonimda talaffuz tanlanmaydi. Guruhdagi tasdiq umumiy katalogni o‘zgartirmaydi.

L-67’dagi «berilgach tahrirlanmaydi» qoidasiga faqat talaffuz tuzatishi uchun istisno: berilgan lug‘atda ham ustoz
izoh/talaffuzni tuzatishi yoki tasdig‘ini olib tashlashi mumkin; so‘z, tarjima, jadval va progress o‘zgarmaydi.
Shaxsiy nusxalar yangilanadi; bog‘langan eski so‘zlar va kartalar guruh manbasini o‘qiydi. Guruhdagi imlo yoki ma’no
tahriri eski talaffuz tasdig‘ini bekor qiladi. Katalog tuzatishi avval guruhga ko‘chirilgan nusxani ustozsiz almashtirmaydi.

Talaffuz uchun alohida PUT `.../pronunciation` va POST `.../pronunciation/suggest`:
`/api/admin/catalog/words/{id}` hamda `/api/teacher/decks/{id}/words/{wordId}`. Ikkalasi `Version` tekshiradi;
`GroupDeckWord` ham xmin oladi. Kechikkan AI yoki parallel tahrir 409; qoralama o‘quvchiga tarqatilmaydi.
Kartochkada UZ→KO talaffuz javob ochilgach ko‘rinadi. UI 44px nishon, nomlangan tugma va `aria-expanded` bilan.

## L-77 · Bo‘limni bir tugma bilan tayyorlash, talaffuzni bir ro‘yxatda tekshirish (2026-11-16)

Johnny L-76 dagi har so‘zga alohida kirib AI so‘rash ortiqcha ish bo‘layotganini bildirdi. Yangi asosiy oqim:
«Bo‘limni tayyorlash» → yetishmayotgan so‘z qoralamasi, tuzoq sahnalari va talaffuzlar navbat bilan tayyorlanadi →
muharrir natijalarni ko‘rib chiqadi. Har bir AI qadami chegaralangan, klient tayyor bo‘lguncha davom ettiradi;
server keyingi bosqichni tanlaydi. To‘xtatish, xatodan keyin davom ettirish va qayta ochish saqlangan ishni takrorlamaydi.
Nashr va inson tasdig‘i avtomatik bajarilmaydi. Eski nashr qilingan bo‘lim ham tayyorlanadi; progress va nashr holati saqlanadi.

Talaffuz AI’si 10 so‘zgacha bitta so‘rov oladi (25 so‘z — odatda 3 so‘rov). Tayyor qoralama yoki tasdiqlangan talaffuz
qayta yozilmaydi. `PronunciationAskedAt` katalog va guruh so‘zida: null o‘qilish bilan birga to‘ldirilsa, AI aniqlay olmadi;
bu so‘z avtomatik navbatda qayta-qayta pulli so‘ralmaydi. Noaniq javob oddiy talaffuz deb hisoblanmaydi.
Noto‘g‘ri, begona id’li yoki eskirgan javob qabul qilinmaydi; javobdagi id va koreyscha imlo aynan mos kelishi kerak.

Kontent va ustoz lug‘ati tepasida ochiq «Talaffuzlar» paneli: farqli o‘qilishlar avval, yozilganidek o‘qiladiganlar keyin;
noaniqlar alohida ko‘rsatiladi. Taklif shu yerda tahrirlanadi, keraksizi belgidan chiqariladi, tanlanganlari bir so‘rovda
tasdiqlanadi. Barcha tanlangan yozuvlarning versiyasi va maydonlari tekshirilgach, bitta atomik Save bajariladi:
bitta eskirgan yoki noto‘g‘ri yozuv bo‘lsa hech biri tasdiqlanmaydi. Guruh tasdig‘i shaxsiy nusxalarga ham o‘tadi.
Har so‘zdagi eski muharrir alohida tuzatish uchun qoladi; bo‘lim bo‘yicha ishda uni ochish shart emas.

Yangi API: POST `/api/admin/units/{id}/prepare`; POST `.../pronunciations/draft` va PUT `.../pronunciations/review`
bo‘lim hamda `/api/teacher/decks/{id}` uchun. AI mavjud `catalog-draft` / `group-deck` budjeti orqali, tasdiqlash bepul.
Talaffuzni guruhlab tasdiqlash ham muharrir/egasi tomonidan aniq «Ko‘rib chiqdim» amali; AI o‘zini tasdiqlamaydi.

## L-78 · AI fallback uchun qolgan vaqt va kredit xatosi (2026-11-16)

Production’da L-77 talaffuz tayyorlashning keyingi qismi to‘xtadi: Claude `invalid_request_error` bilan darhol rad etdi,
OpenAI esa taxminan 40 soniyadan keyin `TaskCanceledException` qaytardi. Eski gateway har urinishga umumiy vaqtni
boshlang‘ich provayderlar soniga bo‘lib berardi; birinchi xizmat ishlatmagan vaqt fallback’ga o‘tmas edi.

Endi har urinish qolgan haqiqiy vaqtni hali qolgan provayderlar soniga bo‘ladi. Darhol rad etilgan birinchi xizmatning
bo‘sh vaqti keyingi xizmatga o‘tadi. Talaffuz ro‘yxati 75 soniyagacha kutishi mumkin, lekin gateway’ning umumiy
`TotalTimeout` chegarasi va chaqiruvchining cancellation’i saqlanadi; Cloudflare va klient chegaralari oshirilmaydi.
Model tanlovi, fallback tartibi, token rezervi, tarif va kunlik/oylik limitlar o‘zgarmaydi.

Anthropic API past balansni HTTP 400 + `invalid_request_error` qilib ham qaytaradi. Faqat aniq «credit balance is too low»
yoki «insufficient credits» belgisi bo‘lsa, xato «hisobda API mablag‘i yetarli emas» deb ajratiladi. Javob matni, so‘rov va
kalit log/UI’ga ko‘chirilmaydi. Ikkala provayder ham ishlamasa, avvalgi sabab so‘nggi timeout bilan yo‘qolmaydi.
Bu tasnif avvalgi logning o‘zidan Claude balansi tugaganini isbotlamaydi; billing egasi tomonidan tekshiriladi.

## L-79 · Noaniq talaffuz qolganlarini tasdiqlashni to‘xtatmaydi (2026-11-16)

Johnny A-3’da `곳` talaffuzini bilmasligi va bo‘sh qator belgilanganida umumiy tasdiqlash rad etilishini bildirdi.
UI bo‘sh/whitespace talaffuzni tasdiqlash tanlovidan chiqaradi, uning checkbox’i bo‘shligida o‘chiq bo‘ladi va so‘rovga
kiritilmaydi. Qolgan tanlanganlar saqlanadi, nechta bo‘sh talaffuz ochiq qolgani aytiladi. Bo‘shni oddiy o‘qilish deb
taxmin qilish yoki tasdiqlash yo‘q. Backend’ning qat’iy validatsiyasi va tanlanganlar uchun atomik tasdiq saqlanadi.

Bo‘sh qatorning o‘zida «AI qayta tekshirsin» mavjud single-word suggestion endpoint’iga ulanadi (mavjud rol, sarf,
versiya va AI limitlari bilan); qaytgan taklif yana muharrir tasdig‘ini kutadi. Shuningdek KRdict rasmiy lug‘atining
qidiruv havolasi yangi tabda, `noopener noreferrer` bilan ochiladi. Bu avtomatik lug‘at API integratsiyasi emas.
Stop tugmasi faqat batch tayyorlash paytida ko‘rsatiladi; saqlash yoki bitta so‘zni tekshirishda noto‘g‘ri stop yo‘q.

## L-80 · Talaffuz izohi boshlovchi uchun o‘zbekcha (2026-11-16)

AI talaffuz ko‘rsatmasi butun izohni sodda o‘zbekcha lotinda yozishni va koreyscha ilmiy atamani qavsda ham
qo‘shmaslikni aniq talab qiladi. Hangul tovush harflari va qisqa so‘z misollari qoladi; qo‘shimcha ko‘p bo‘g‘inli
misollar «...» ichida yoziladi. Single-word va batch bitta ko‘rsatma/AI tekshiruvidan foydalanadi. Faqat koreyscha
yoki o‘zbekcha prefiks ortidagi koreyscha nasr yaroqli AI qoralamasi bo‘lib saqlanmaydi. Bu evristik yozuv
tekshiruvi, tilni semantik aniqlash emas. Qo‘lda tahrirlashga yangi majburiy AI talabi qo‘shilmaydi.

Eski izohlardagi ma’lum, alohida qavs ichidagi qoida nomlari (`거센소리되기`, `경음화`, `비음화` va boshqalar)
aniq o‘zbekcha iboralarga almashtirib ko‘rsatiladi. Bu umumiy tarjimon emas: boshqa koreyscha matn yoki harf/so‘z
misoli taxminan tarjima qilinmaydi. Katalog/ustoz tahrir DTO va o‘quvchi talaffuz DTO bir xil o‘qish funksiyasidan
foydalanadi. Read paytida baza, tasdiq, talaffuz, versiya yoki progress o‘zgarmaydi; muharrir keyingi saqlashida
izohning o‘qiladigan shakli yoziladi. Pulli AI qayta chaqirilmaydi, eski kartalar uchun qo‘shimcha click yo‘q.

## L-81 · Eski nashrdagi koreyscha talaffuz izohi (2026-11-16)

L-80 faqat ma’lum qavsdagi atamalarni almashtirgan; Johnny ko‘rsatgan `들어가다 → 드러가다` izohi butunlay koreyscha
bo‘lgani uchun qolgan. Eski izohda koreyscha nasr ustun bo‘lsa, katalog/ustoz muharriri va o‘quvchi DTO’lari shu
yozuvning mavjud o‘qilishidan sodda o‘zbekcha eslatma ko‘rsatadi. Bu asl izohning umumiy tarjimasi emas.

Oddiy ulanish faqat Hangul bo‘g‘inlaridagi bitta oxirgi undosh keyingi unli boshidagi ㅇ o‘rniga ko‘chirilganda hosil
bo‘lgan to‘liq so‘z mavjud reading bilan aynan teng bo‘lsa izohlanadi. Qo‘sh undosh, ㅎ/ㅇ oxiri yoki boshqa tovush
o‘zgarishiga ulanish qoidasini taxmin qilmaydi: faqat mavjud yozilishi → o‘qilishi juftligini o‘zbekcha aytadi.
O‘zbekcha izoh va koreyscha misollar saqlanadi; nasrni aniqlash konservativ yozuv evristikasi. Reading bo‘lmasa
yangi talaffuz yoki tasdiq yaratilmaydi. O‘quvchi faqat avval inson tasdiqlagan farqni ko‘rishda davom etadi.

Read hech qanday baza yozuvi, xmin, tasdiq, nashr yoki progressni o‘zgartirmaydi. Eski bo‘limni qayta tayyorlash,
alohida kartalarni ochish yoki pulli AI chaqirish shart emas. Yangi AI qoralamasining L-80 validatsiyasiga bu fallback
qo‘llanmaydi: yaroqsiz AI izohi avvalgidek rad etiladi.

## L-82 · 2026-11-17 · Codex o‘zgarishlarini ko‘rib chiqishdan keyingi tuzatishlar

Johnny #104–#110 (L-75…L-81) ni ko‘rib chiqishni, keyin topilganlarni tuzatishni so‘radi. Xavfli xato topilmadi; uchta kamchilik tuzatildi.
- **Narx bloki ko‘rinadi.** `RequireKnownPrices=true` da narxi yo‘q yoki noto‘g‘ri chaqiruv rad etilganda usage yozuvi yaratilmaydi, shuning uchun AI nega to‘xtagani hech qayerda ko‘rinmasdi. Endi `AiPriceAlerts` (singleton, jarayon xotirasida, qayta ishga tushganda tozalanadi) provider/model/unit, son va oxirgi vaqtni saqlaydi; `AiBudgetDto.BlockedPrices` orqali admin «Tizim» sahifasida qizil ogohlantirish, logda `Warning`. Kunlik limitga ta’sir qilmaydi (usage yozuvi emas).
- **Entrypoint:** har ishga tushishda `chown -R` butun `/data/files` (o‘sib boruvchi audio kesh) o‘rniga faqat `app:app` bo‘lmagan fayllar (`find ... -exec chown -h`). Symlink tekshiruvi va root huquqini tashlash o‘zgarmadi.
- **Eski talaffuz izohlari bazaga yozilmaydi** (dastlab rejalashtirilgan edi, olib tashlandi): koreyscha eski izohdagi qoida nomi (masalan 연음화) qoidasiz «X → Y» eslatma bilan almashtirilib yo‘qolardi. Qoidalarni aniq yozish alohida ish (Johnny, 2026-11-17).
- **Uslub:** Codex fayllaridagi qavssiz `if` lar `dotnet format` (IDE0011) bilan qavsli qilindi; mantiq o‘zgarmadi.
- Ochiq: Anthropic balansini Johnny tekshiradi (L-78).

## L-83 · 2026-11-17 · Talaffuz qoidasi nomi bilan; tuzoq sahnasi aniq juft va qisqa izoh

Johnny: (1) ba’zi so‘zlarda talaffuz qoidasi yozilgan, ba’zilarida faqat «X so‘zi Y deb o‘qiladi» — qoida bo‘lsa, qoidani yozish kerak; qoida nomi o‘zbekcha, qavsda koreyscha. (2) Tuzoq sahnasidagi gaplar aniq emas, g‘alati; ikki gapning farqi darhol tushunilsin, izoh aniq va qisqa bo‘lsin.

**Talaffuz qoidalari (`HangulRules`).** O‘qilish inson tomonidan tasdiqlangan, shuning uchun server bashorat qilmaydi: yozilishi va o‘qilishini bo‘g‘in chegarasida (oxirgi undosh + keyingi bosh tovush) solishtiradi va har o‘zgarishni standart qoidaga moslaydi: Ulanish (연음), Bo‘g‘in oxiridagi undosh (음절의 끝소리 규칙), Ikki undoshdan biri (자음군 단순화), Burunlashish (비음화), ㄹ ning ㄴ ga aylanishi (ㄹ의 비음화), ㄹ ga aylanish (유음화), Taranglashish (경음화), Kuchli nafas (격음화), ㅎ ning tushib qolishi (ㅎ 탈락), ㅈ/ㅊ ga aylanish (구개음화), ㄴ qo‘shilishi (ㄴ 첨가), ㅢ/ㅖ unlilari. Har qoida: o‘zbekcha nom, koreyscha nom va qayerda nima o‘zgargani («국물: ㄱ ㅁ oldidan ㅇ bo‘ladi»). AI chaqirilmaydi, baza o‘zgarmaydi, eski va yangi so‘zlarning hammasida darhol ishlaydi.
- O‘quvchi: `PronunciationDto.Rules` — talaffuz oynasida qoidalar ro‘yxati, keyin muharrir/AI izohi. Eski koreyscha nasr o‘rniga L-81 dagi qoidasiz «X → Y» eslatma endi qoida topilganda ko‘rsatilmaydi.
- Muharrir/ustoz: `PronunciationReviewDto.Rules` va `RulesComplete` — o‘qilish birorta standart qoidaga to‘g‘ri kelmasa «⚠ Qoida aniqlanmadi — talaffuzni tekshiring» (noto‘g‘ri kiritilgan o‘qilishni ham ushlaydi).
- L-80 dagi «koreyscha atama yo‘q» qoidasi AI izohi matni uchun qoladi; koreyscha nom endi ilovaning o‘z qoidalar ro‘yxatida, Johnny so‘raganidek qavsda. AI izohi ko‘pi bilan ikki qisqa gap.

**Tuzoq sahnasi.** Uchala AI ko‘rsatmasi (katalog sahnasi, shaxsiy so‘z, ustoz lug‘ati) bitta umumiy qoidadan (`CatalogContent.SceneRules`) foydalanadi: xato va to‘g‘ri — bir xil qisqa kundalik gap (2–6 so‘z), faqat tuzoq qismi farq qiladi; to‘g‘risi tabiiy, xatosi o‘zbek aynan aytadigani; ikkalasi to‘g‘ri bo‘ladigan, g‘alati yoki kam ishlatiladigan so‘zli juft yo‘q; vaziyat aniq.
- Yangi `TrapWhy` maydoni (katalog, shaxsiy, ustoz so‘zida; 160 belgigacha, o‘zbekcha lotin): bitta qisqa gap, farqni to‘g‘ridan-to‘g‘ri aytadi. Kartada sahnadan keyin shu izoh; bo‘lmasa avvalgidek uzun tuzoq izohi. Muharrir uni sahna maydonlarida tahrirlaydi. Migratsiya `TrapWhy`.
- Kartada ikki gapdagi farqli so‘z(lar) belgilanadi (umumiy boshi va oxiri oddiy qoladi).
- Tuzoq izohi (`trapUz`) ko‘rsatmasi ham: bir-ikki qisqa gap (≤30 so‘z): nima xato aytiladi, nima deyiladi va nega.
- Bo‘lim sahifasida «Barcha sahnalarni qayta yozdirish»: bo‘limning hamma sahnalari tozalanadi va yangi qoidalar bilan qayta so‘raladi; yangi qoralamalar muharrir tasdig‘ini kutadi, shu orada o‘quvchi oddiy tuzoq izohini ko‘radi. `POST /api/admin/units/{id}/trap-scenes/redo`.


## L-84 · 2026-11-17 · UI/UX auditi (1-qism): bosh sahifa, /sinab, tor ekranlar

Johnny do‘stining UI/UX auditini yubordi (20 band). Kelishuv: tez va ko‘rinadigan tuzatishlar shu PR’da; bir xil header va shrift (7, 17), iPhone’da o‘rnatish (5, 16) va haqiqiy 404 sahifa (12) keyingi PR’da.
- Tariflar (1, 9): sarlavha «Bepul va Premium»; kartalar bitta ustunda; narx alohida qatorlarda, qalin, raqam bo‘linmaydi. Statik `index.html` va `Landing.razor` birga o‘zgardi.
- Pastdagi ikki qizil tugma (2): «O‘rnatish» ikkinchi darajali (`btn-secondary`), asosiy qizil tugma — «Bepul boshlash». O‘rnatish matni bosh sahifada bir marta (`InstallGuide Intro="false"`).
- Google tugmasi (3): Google o‘z tugmasini chizadi (eni ≤400px, balandligi 40px — o‘zgartirib bo‘lmaydi); keng ekranda chapda osilib qolmasligi uchun markazda. O‘z tugmamiz + Google OAuth redirect — katta ish, kerak bo‘lsa alohida.
- Header’dagi «A · B · C» (6): hech narsa qilmasdi — olib tashlandi.
- /sinab tuzoq testi (4): to‘g‘ri javob yashil ramka/fon + ✓, xato tanlov qizil + ✗ (chizilgan), xulosa matni holat rangida, izoh bloki neytral.
- /sinab oxiridagi tugma (10): «1-bo‘limni bepul boshlash», kirish tugmalariga (`/?src=…#kirish`) olib boradi; statik sahifada ham `#kirish` bor, shuning uchun to‘g‘ri havola ham pastga tushadi.
- Audio karta (8): «Tinglash» bosilmaguncha bo‘sh joy yo‘q (`.board` 180px balandligi faqat boshlangandan keyin).
- Bosish maydonlari va mayda matn (11, 18): «Maxfiylik siyosati», /sinab header havolasi, «Ko‘rish», «Tuzoqlar daftari →» — 44px; gap zinapoyasida matn ichidagi havola matnga aylandi (pastda tugmasi bor); pastki menyu yozuvi 12px, bo‘lim sarlavhalari 12px.
- Segment tugmalar (13, 14): «Mavzu» va «Yopish:» o‘z enida qoladi, tugmalar matniga qarab bo‘linadi; 400px dan tor ekranda «Mavzu» tugmalari yozuv ostiga tushadi, «Yopish» tugmalari kerak bo‘lsa keyingi qatorga.
- Takror soni (15): bosh sahifada qolgan kartalar `Total − Position + 1` deb hisoblanardi (`Position` — javob berilganlar soni), bitta ortiq chiqardi — tuzatildi; «Boshlangan mashg‘ulot: 46 tadan 0 tasi bajarildi». Natijalardagi raqam boshqa narsa (hozir muddati kelganlar) — nomi «Hozir muddati kelgan», izohda farqi yozildi.
- «Azure baholaydi» (19) → «AI talaffuzingizni baholaydi».
- Daraja tugmalari (20): «A 초급» ostida «Boshlang‘ich» / «O‘rta» / «Yuqori»; tugma matni sahifa shriftida.

## L-85 · 2026-11-17 · Havola preview rasmi (og:image)

Audit 12-band: ulashilgan havolada 512px ilova ikonkasi chiqardi, bosh sahifada esa og:image umuman yo‘q edi. Johnny ChatGPT’da 1200×630 rasm yasadi (logo, «Koreys tili so‘zlari — o‘zbek tilida», 하다/있다 kartalari, koreyscha.com); matni tekshirildi, 1200×630 JPG (53 KB) qilib `wwwroot/og-image.jpg` ga qo‘yildi. Bosh sahifa va barcha ochiq sahifalar (/soz, /soz/{slug}, /sinab) shu rasmni `og:image` (o‘lchami bilan) va `twitter:card=summary_large_image` bilan beradi.

## L-86 · 2026-11-18 · UI/UX auditi (2-qism): bitta brend, bir xil ichki sahifalar, o‘rnatish faqat telefonda, haqiqiy 404

- Brend va shrift (7): ochiq sahifalar (/sinab, /soz, /soz/{slug}) ham ilovaning shriftida (Plus Jakarta Sans, Google Fonts, `display=swap`); ilovaning bosh header’ida ham ochiq sahifalardagi ㅋ belgisi («Koreyscha» yonida), statik `index.html` da ham.
- Ichki sahifalar (17): hammasi bir xil — «← Ota sahifa» havolasi va katta sarlavha. AppHeader orqaga strelkasi bilan qolganlari (Hisob, Haqida, Eslatma, Premium, Admin panel, Tizim, Savollardagi xatolar) shu ko‘rinishga o‘tdi; «← Mashqlar» → «← Mashq» (sahifa nomi «Mashq»). Bo‘lim sahifasi (taymer bilan) va sinov (✕ bilan) o‘z header’ida qoladi — ular to‘liq ekranli mashg‘ulot.
- O‘rnatish (5, 16): iPhone’da Safari, Android’da Chrome qadamlari avvaldan qurilmaga qarab chiqadi (`installState`); bosh sahifada «Telefonga o‘rnatish» bo‘limi endi faqat telefon/planshetda (`isPhone`), kompyuterda ko‘rsatilmaydi. Profil → «Ilovani o‘rnatish» sahifasi hamma qurilmada qoladi.
- 404 (12): ilova sahifalarining birinchi segmentlari serverda ro‘yxat (`AppRoutes`); ular va «/» ilovani oladi, boshqa noma’lum manzil — 404 status, `noindex`, «Bosh sahifaga qaytish» tugmali sahifa. Test ro‘yxatni `@page` direktivalari bilan solishtiradi, yangi sahifa qo‘shilsa unutilmaydi.

## L-87 · 2026-11-19 · AI darajani o‘zi tayyorlab nashr qiladi

Johnny: so‘zlarni nashr qilishga vaqti yetmayapti; kuchli model qoralama, talaffuz va tuzoq sahnalarini yozsin va o‘zi nashr qilsin. A darajani Johnny o‘zi yakunlagan; B dan boshlanadi. Tanishuv darsi (ovozli) kirmaydi — keyin Johnny o‘zi qiladi.

Bu spec §2.4 4-qadamini («so‘zni odam tasdiqlaydi») o‘zgartiradi: endi tasdiqni server qoidalari beradi, odam keyin istalgan so‘zni tuzatishi mumkin.
- Kuchli model: `Ai:Anthropic:ContentModel` (va `Ai:OpenAi:ContentModel`) — faqat katalog kontenti (so‘z kartasi, tuzoq sahnasi, katalog talaffuzi; `AiJsonRequest.Content`). Bo‘sh bo‘lsa odatdagi model. O‘quvchilarning AI so‘rovlari o‘zgarmaydi. Narx `Ai__Budget__Prices__*` da shu model nomi bilan bo‘lishi kerak (production `RequireKnownPrices`).
- Kontent sahifasi → «X darajani AI bilan tayyorlab nashr qilish» (admin). Fon ishi (`ContentAutopilot`) bo‘limlarni tartib bilan oladi: bo‘lim yo‘q bo‘lsa bo‘ladi; har bo‘limda kartalar → sahnalar → talaffuzlar (mavjud «Tayyorlash» qadamlari, birma-bir AI so‘rovi); keyin tasdiqlaydi va nashr qiladi.
- Tasdiq qoidasi (`ContentAutopilotService.ApproveAsync`): kartaning majburiy maydonlari to‘liq (qoralamada `CatalogContent` tekshiruvidan o‘tgan) → «Tekshirildi», tekshiruvchi «AI (model)» (`ReviewedByAi`, migratsiya). AI yozgan sahnalar tasdiqlanadi. Talaffuz faqat standart qoidalar uni to‘liq tushuntirsa (`HangulRules`) tasdiqlanadi; aks holda yoki AI ishonchsiz/yaroqsiz javob bersa — muharrirga qoladi, o‘quvchi uni ko‘rmaydi, bo‘lim baribir nashr qilinadi. Kartasi to‘liq bo‘lmagan so‘z bo‘lsa, ish o‘sha bo‘limda to‘xtaydi va sababini aytadi.
- Odam keyin so‘zni tahrirlasa yoki tasdiqlasa, `ReviewedByAi` o‘chadi.
- Xato: AI vaqtincha javob bermasa 3 marta qayta uriniladi; kunlik limit, oylik byudjet yoki narx sozlanmagani — ish to‘xtaydi va sahifada sababi yoziladi. Holat xotirada: deploy/restartdan keyin qayta bosish kifoya, saqlangan joydan davom etadi. Fon ishida bitta AI so‘rovi 4 daqiqagacha kutadi (brauzer kutmaydi).

## L-88 · 2026-11-19 · Kontent modeli: Claude Opus 5.5

Johnny o‘zgaruvchilarni sozlashni so‘radi. Kontent modeli `claude-opus-5-5` (eng kuchli Opus, $4 / $20 — 1 mln kirish/chiqish token, Anthropic narxi 2026-11-03 holatida). Bu model majburiy tool chaqiruvini rad etadi (400) va har doim o‘ylaydi, shuning uchun `AnthropicProvider` Opus 5.5, Sonnet 5.5, Fable 5.1/5.2 va Mythos 5 oilasi uchun javobni JSON chiqish (`output_config.format`, json_schema) orqali so‘raydi: sxemadan son/uzunlik/element soni cheklovlari olib tashlanadi (ilova ularni o‘zi tekshiradi), `max_tokens` o‘ylash uchun kamida 16 000, `refusal` — qayta urinilmaydigan xato, `max_tokens` — qayta urinish mumkin. Odatdagi model (o‘quvchilar) avvalgidek majburiy tool bilan ishlaydi.
Railway: `Ai__Anthropic__ContentModel=claude-opus-5-5` va shu model narxi `Ai__Budget__Prices__*` da.

## L-89 · 2026-11-19 · Fon ishi yaroqsiz tuzoq sahnasida to‘xtab qolmaydi

B darajaning 5-bo‘limida ish to‘xtadi: 집안 uchun AI ikki gapni faqat bo‘sh joy bilan farqlab yozdi («집안에» / «집 안에»), tekshiruv uni har safar rad etdi va so‘z qayta-qayta so‘raldi. Fon ishida (L-87) sahna ham talaffuz kabi: tekshiruvdan o‘tmagan yoki javobda tushib qolgan so‘z «so‘raldi, sahnasiz» deb belgilanadi, kartada oddiy tuzoq izohi qoladi, ish davom etadi (`TrapSceneService.DraftNextAsync(leaveRejected: true)`). Qo‘lda tayyorlashda avvalgidek qayta so‘rash mumkin.

## L-90 · 2026-11-22 · Darajani ochish imtihoni

Johnny: o‘rta darajadan boshlamoqchi bo‘lgan odam oldingi darajaning oson so‘zlaridan imtihon topshirib, o‘tsa keyingi darajani ochsin (bo‘limlar orasidagi «Bilaman» testi kabi). Taklif to‘liq qabul qilindi.
- Qayerda: Bo‘limlar sahifasida B (keyinchalik C) darajada, uning hech bir bo‘limi ochiq bo‘lmaganda — «A darajani bilasizmi?» va «Imtihonni boshlash». Bepul. `PlacementOfferDto` (`LevelUnitsDto.Placement`).
- Savollar (`LevelPlacementService.Build`): pastki darajaning nashr qilingan bo‘limlaridan 40 ta so‘z, har bo‘limdan 1–2 tadan (bo‘lim 40 tadan ko‘p bo‘lsa oralab), bo‘lim tartibida — osondan qiyinga. Turlar: koreyscha → o‘zbekcha, o‘zbekcha → koreyscha, chorak qismi tinglash (ovoz xizmati bo‘lmasa ma’no savoli); hammasi tanlash, noto‘g‘ri variantlar bo‘lim testidagi qoida bilan. `TestRun.Purpose = LevelPlacement`, `UnitId` — ochiladigan darajaning 1-bo‘limi, `Level` (migratsiya).
- O‘tish: 85% (40 dan 34). O‘tsa pastki darajaning barcha bo‘limlari «o‘tilgan» (`UnitPassedBy.Placement`) — kartasiz, takrorlash to‘lib ketmasin; daraja 1-bo‘limi ochiladi; xato javob berilgan so‘zlar yangi karta bo‘lib qo‘shiladi.
- O‘tmasa: boshidan nechta bo‘limni yaxshi bilgani hisoblanadi (`KnownUnits`: boshidan eng uzun ketma-ketlik, kamida 4 savol, ≥85% to‘g‘ri; migratsiya). Natijada «A darajaning 1–N-bo‘limlarini yaxshi bilasiz, N+1-bo‘limdan boshlang» va «1–N-bo‘limlarni ochish» tugmasi (`POST /api/placement/{id}/open-known`, bir marta; shu bo‘limlardagi xato so‘zlar yangi karta).
- Urinish: bir daraja uchun kuniga 2 marta (foydalanuvchi vaqt zonasi), 3-chisi 429.
- `POST /api/levels/{level}/placement` (klient tanlagan `Id`), javob va yakunlash — oddiy test kabi. C daraja uchun ham shu kod ishlaydi (B ning bo‘limlari nashr qilinganda).

## L-91 · 2026-11-22 · Bosh ekran yorliqlari va o‘rnatish skrinshotlari

Johnny topshirig‘i (PWA yorliqlari, skrinshotlar, yorliq orqali ochilishni sanash), muhokamadan keyin kelishilgan o‘zgarishlar bilan.
- Yorliqlar (`manifest.webmanifest` → `shortcuts`; ilova belgisini bosib turganda chiqadi): Takrorlash `/takrorlash`, Yozma mashq `/mashq/yozish`, Tinglash `/tinglash`, Bo‘limlar `/bolimlar`; har biri `?yorliq=<nom>` bilan. Topshiriqdagi «Xatolarim» va «Talaffuz» Premium bo‘lgani uchun bepul sahifalarga almashtirildi (Johnny rozi). Ikonlar 96x96, fon `#0047A0`, oq belgi; `scripts/make-shortcut-icons.py` chizadi, manzilda `?v=1`.
- Skrinshotlar (Chrome’ning o‘rnatish oynasi): Bugun, Bo‘limlar, bo‘lim testi natijasi — 1080x1920 WebP, `form_factor: narrow`, o‘zbekcha `label`. `scripts/make-screenshots.mjs` lokal namuna baza va dev akkaunt bilan oladi (360x640, masshtab 3; Chromium o‘zi WebP qiladi). `screens/` service worker keshiga tushmaydi (`neverCached`).
- Sanash: `app.js` `takeShortcut` — `yorliq` faqat ro‘yxatdagi to‘rt nomdan bo‘lsa nom qaytaradi; parametr har holda manzildan olinadi (`NavigateTo(..., replace: true)`), qayta yuklash sanalmaydi. `MainLayout.CaptureShortcutAsync` har ochilishda `api/visits` ga `yorliq-<nom>` yuboradi (kutmasdan). Reklama kanali (`koreyscha.src`, `src.sent`) ga tegmaydi. Backend o‘zgarmadi: admin «Manbalar» jadvalida `yorliq-*` qatorlari chiqadi; ularda ro‘yxatdan o‘tish va D7 doim 0 (bu ustunlar reklama kanallari uchun).
- Kirmagan foydalanuvchi: kirish oynasi shu sahifaning o‘zida chiqadi, kirgach o‘sha sahifada qoladi.
- Tekshiruv: Lighthouse 12+ da PWA bo‘limi yo‘q, shuning uchun CDP bilan: `Page.getAppManifest` xatolari va `Page.getInstallabilityErrors` — ikkalasi bo‘sh.

## L-92 · 2026-11-23 · Nashr qilingan darajada faqat talaffuzlar

Johnny A darajani qo‘lda nashr qilgan, talaffuzlari oxirigacha yetmagan. Endi «AI bilan tayyorlash» tugmasi darajaning hamma bo‘limi nashrda bo‘lsa to‘xtab qolmaydi:
- Har qadamda bitta bo‘limning (tartib bilan) talaffuzi yo‘q va hali so‘ralmagan so‘zlariga AI talaffuz yozadi (10 tadan; AI rad etgani qayta so‘ralmaydi).
- Oxirida standart qoidalar tushuntiradigan talaffuzlar tasdiqlanadi, qolgani muharrir tekshiruvini kutadi (L-87 qoidasi).
- Kartalar, tuzoq sahnalari va bo‘lim holati o‘zgarmaydi; hammasi to‘liq bo‘lsa ish AI’ni chaqirmay darhol tugaydi.

## L-93 · 2026-11-24 · Ochiq «Koreys alifbosi» sahifasi — /alifbo

Johnny: ilovada Hangulni o‘rgatadigan joy yo‘q, yangi boshlovchi 1-bo‘limda qotib qoladi; Google’da o‘zbekcha interaktiv alifbo sahifasi ham yo‘q. Kelishilgan o‘zgarishlar bilan:
- `/alifbo` serverda tayyorlanadi (`SeoEndpoints.Alphabet.cs`, /soz va /sinab uslubi, L-86 header): 14 undosh, 10 unli, 5 qo‘sh undosh, 11 murakkab unli, bo‘g‘in yig‘ilishi (가, 노, 밥) va 받침. JS’siz to‘liq o‘qiladi; `alifbo.js` faqat ovozni chaladi va mini-testni tekshiradi. Service worker uni ilova qobig‘i bilan javob bermaydi (`neverCached`).
- Ma’lumot bitta joyda: `Lugat.Application/Seo/HangulAlphabet.cs` (harf, nomi, lotincha o‘qilishi — kartalardagi Revised Romanization uslubida, ikki xil o‘qiladiganida «g / k» — namuna bo‘g‘in va o‘zbekcha izoh). L-62 dagi harf nomlari jadvali ham shu yerga ko‘chdi; tanishtiruv ovozi (`Speakable`) undan oladi. O‘zbekcha izohlarni kontent modeli (Claude Opus 5.5) yozdi; Johnny tekshiradi.
- Ovoz: yolg‘iz jamo Azure’da bo‘sh qaytadi (L-62), shuning uchun har harf namuna bo‘g‘in va nomi bilan aytiladi (unli nomi bo‘g‘inning o‘zi). `wwwroot` har deployda yangidan quriladi, shuning uchun fayllar u yerga emas, fayl omboriga (Railway volume, /sinab ovozlari kabi) yoziladi: Kontent sahifasi → «Alifbo ovozlarini yaratish» (admin, `POST /api/admin/alifbo/audio`, har chaqiruvda 15 tadan, borlari qayta yozilmaydi). Sahifa `/alifbo/ovoz/{key}.mp3` dan 30 kunlik cache bilan beradi; tashrif hech qachon ovoz yozdirmaydi. Fayl yo‘q harfda tugma chiqmaydi.
- «O‘qib ko‘ring»: nashr qilingan A-1 dan lotincha o‘qilishi bor dastlabki 5 so‘z, har biriga shu bo‘limdan 2 ta boshqa o‘qilish (`SeoService.ReadingQuestionsAsync`). 5 tadan kam bo‘lsa test chiqmaydi. Kirish, AI va reyting yo‘q (§1.4).
- CTA `/sinab?src=alifbo` → manba «sinab-alifbo» (mavjud qoida: qurilmada birinchi manba saqlanadi).
- SEO: title, description, canonical, og:image (L-85), JSON-LD `LearningResource`, sitemap’da `/alifbo`.
- Havolalar: «Hangulni o‘qiy olmayman → Koreys alifbosi» — statik landing (`index.html`), `BootScreen`, kirish ekrani (`MainLayout`) va `/sinab`.
- Ilova ichida (Johnny, 2026-11-24): Mashq sahifasida birinchi bo‘lim «Harflar» → «Koreys alifbosi» (`target="_top"`, Blazor o‘zi yo‘naltirmasin). PWA’da sahifa ilova oynasida ochiladi, ilovaga brend yozuvi yoki «orqaga» bilan qaytiladi.

## L-94 · 2026-11-25 · Katta qoldiqda «Bugungi ulush»

Muammo: tanaffusdan keyin bosh sahifa va Takrorlash sahifasi muddati kelgan barcha kartalarni ko‘rsatardi («212 ta karta, ~42 daqiqa»), «Boshlash» esa doim 20 daqiqalik mashg‘ulot ochadi (~100 karta). Mashg‘ulotdan keyin katta qoldiq turar va qaytgan o‘quvchida «tugatolmadim» hissi qolardi; Telegram eslatmasi ham ~40 daqiqa derdi. Bu spec §1.4 (sokin ohang, jazo yo‘q) ruhiga zid.
- `StudyDefaults` (Contracts): mashg‘ulot 20 daqiqa (`SessionMinutes`), «Yana 10 daqiqa» (`ExtraMinutes`), sig‘im `Capacity(soniya)` = daqiqa × 60 / karta soniyasi. Server rejasi, bosh sahifa va eslatma shuni ishlatadi.
- `TodayDto.TodayShare` = min(DueNow, sig‘im): «Boshlash» oladigan kartalar (`SessionPlanner` avval muddati kelganlarni oladi).
- Bosh sahifa va Takrorlash sahifasi: DueNow ≤ ulush bo‘lsa avvalgidek. Ko‘p bo‘lsa — «Bugungi ulush», «{ulush} ta karta / ~N daqiqa» va «Yana X tasi navbatda — keyingi kunlarga o‘tadi, hech narsa yo‘qolmaydi.» Bu spec §4.6 dagi «Bugun takrorlash: N ta karta» ni aniqlashtiradi (Johnny rozi): to‘liq son yo‘qolmaydi, navbat qatorida turadi. Faol mashg‘ulot bloki o‘zgarmadi.
- Kunlik mashg‘ulot tugaganda yana muddati kelgan karta bo‘lsa: «Bugungi ulush bajarildi», qolgani navbatda ekani va ixtiyoriy «Yana 10 daqiqa» (asosiy tugma — bosh sahifa). Bo‘lim mashqidan keyin chiqmaydi. Ma’lumot tugash ekranida `api/today` dan bir marta olinadi.
- Eslatma: daqiqa min(kartalar, sig‘im) bo‘yicha; matn o‘zgarmadi.
- Tegilmadi: `SessionPlanner` (navbat, OverdueShare), FSRS/jadval, DueAt. Kartalar kunlarga qayta taqsimlanmaydi.

## L-95 · 2026-11-29 · O‘quvchining o‘z 8 haftalik o‘sishi — /natijalar

O‘qituvchi o‘quvchining 8 haftalik takrorini va bo‘lim testlari grafigini ko‘rardi (L-73), o‘quvchining o‘zi esa /natijalar da faqat raqamlar ro‘yxatini. Endi o‘quvchi ham o‘zining shu raqamlarini ko‘radi.
- `TeacherInsightsService.SelfAsync` → `MyInsightsDto(Weeks, Tests, PassPercent)`, `GET /api/progress/insights` (kirgan foydalanuvchi, bepul — statistika §7.1). Hisob o‘qituvchining `StudentAsync` bilan bitta umumiy yordamchida (`LearnerAsync`): haftalar Koreya vaqti, dushanbadan; karta haftasiga bir marta (L-61). Guruh a’zoligi, o‘qituvchi tekshiruvi va xavf belgilari yo‘q; xavf belgilari o‘quvchiga hech qachon bormaydi.
- /natijalar: «So‘nggi 8 hafta» — `WeekBars` (o‘qituvchining o‘quvchi sahifasidagi grafik), tooltip «{hafta} haftasi: N ta karta» va sokin izoh; «Bo‘lim testlari» — `ScoreChart` (2+ test), 1 testda matn, 0 da blok yo‘q; o‘tish foizi sozlamadan (`Units:PassPercent`). Faol kunlar o‘quvchiga ko‘rsatilmaydi. Yuklanishda skeleton, xatoda faqat shu bloklar o‘rnida xabar. Bugun sahifasi oxirida «Natijalarim →».
- Grafik nuqtalari `Shared/InsightPoints` da, o‘qituvchi sahifasi ham undan oladi (ko‘rinishi o‘zgarmadi).
- Tuzatish (L-90 dan beri): darajani ochish imtihoni keyingi darajaning 1-bo‘limini saqlagani uchun testlar ro‘yxatida o‘sha bo‘lim testi bo‘lib chiqardi; endi «B darajani ochish imtihoni» deb nomlanadi (o‘qituvchi sahifasida ham).
- §1.4: streak, ketma-ket kunlar, taqqoslash, reyting va maqtov/ayblov yo‘q; kam hafta ham «hechqisi yo‘q». Tegilmadi: takrorlash algoritmi, `ProgressDto` va /api/progress, «O‘rganilgan» ta’rifi, o‘qituvchi endpointlari. Grafik kutubxonasi va migratsiya yo‘q.

## L-96 · 2026-12-01 · «Vazifalar» uchun menyu (kelishilgan, hali qurilmagan)

Johnny o‘qituvchi beradigan barcha uy vazifalarini (lug‘at, grammatika bo‘yicha gap yozish, kitob mashqi, ovoz) ilovaga ko‘chirishga qaror qildi — «Vazifa» (bir nechta qism, kimga, muddat; topshirish → tekshirish → qabul yoki qayta ishlash). Prototip: Design artifakti «Koreyscha — Vazifalar prototipi». Bu spec §3 dagi «v1 — faqat lug‘at» chegarasidan chiqadi: v2 maqsadi sifatida alohida spetsifikatsiya bo‘limi yoziladi, keyin qadamma-qadam quriladi. Shu yozuv faqat menyu qarorini qayd etadi:
- **Guruhga a’zo o‘quvchi:** pastki panel **Bosh · Bo‘limlar · Vazifalar · Mashq · Profil** — «Takrorlash» o‘rnida «Vazifalar». Sabab: telefonda 5 tadan ortiq bo‘lim sig‘maydi; kunlik takrorlash Bosh sahifadagi «Bugun takrorlash» kartasi va «Boshlash» tugmasida qoladi (/takrorlash manzili ham ishlayveradi); guruhdagi o‘quvchi uchun ustoz vazifasi kundalik asosiy ish. Bosh sahifaga «Ustoz vazifasi» kartasi qo‘shiladi. Belgida yangi vazifa yoki izoh uchun sokin nuqta — qizil raqam va «kechikdi» yo‘q (§1.4).
- **Guruhsiz o‘quvchi:** panel o‘zgarmaydi (bo‘sh «Vazifalar» chalg‘itadi).
- **O‘qituvchi:** alohida rejim — **Vazifalar · Guruh jadvali · Tekshirish · Guruhlar · Profil** (kompyuterda tepada yorliqlar, telefonda pastki panel), tepada guruh tanlagich. O‘zi ham o‘rganayotgan o‘qituvchi uchun Profil’da «O‘qituvchi rejimi ⇄ O‘quvchi rejimi».
- Bu spec §4.7 (navigatsiya) ni o‘zgartiradi; kuchga «Vazifalar» qurilganda kiradi.

## L-97 · 2026-12-06 · To‘lov xabari ilova ichida (PaymentNotice)

Muammo: Premium sahifasining yagona asosiy tugmasi «Chekni Telegramda yuborish» edi — o‘quvchi pulni o‘tkazgach ilovadan chiqib ketardi, admin esa kim to‘laganini qo‘lda qidirardi. Endi o‘quvchi ilovaning o‘zida xabar beradi.
- **§7.3 ga munosabat (Johnny rozi):** oqim o‘zgarmaydi — admin baribir bankdan topib qo‘lda tasdiqlaydi (`RecordPaymentAsync`). Faqat asosiy tugma almashdi: rekvizitlar va to‘lov kodidan keyin **«To‘lovni yubordim»**; Telegram endi ikkinchi darajali «Savol bo‘lsa — Telegramda yozing» havolasi.
- **O‘quvchi:** forma — kartadagi ism (2–60 belgi), «Bugun / Kecha». Tarif, valyuta (L-48) va promo sahifada tanlanganidan; summa **serverda** hisoblanadi (`Plans` + promo), klientdan olinmaydi. Kun **o‘quvchining o‘z vaqt zonasida** (so‘mda to‘laydiganlar Toshkentda, Koreyadan 4 soat farq). Yuborilgach «To‘lovingiz tekshirilmoqda…» kartasi va «Xabarni bekor qilish»; rad etilsa «To‘lov topilmadi: {sabab}…» — sahifada va botda.
- **Qoidalar:** bitta o‘quvchida ko‘pi bilan bitta `Pending` (qisman unique indeks); qayta yuborish uni yangilaydi; kuniga ko‘pi bilan 5 ta yuborish (429).
- **Admin:** /admin/tolovlar tepasida «Kutilayotgan to‘lovlar» (ism, kod, tarif, summa, promo, bugun/kecha, yuborilgan vaqt — Koreya vaqti); «Tasdiqlash» (summani o‘zgartirsa bo‘ladi) va «Topilmadi» (sabab majburiy). To‘lov notice’ning `Id` si bilan yoziladi — ikki marta bosish bitta to‘lov. /admin da «N ta to‘lov xabari kutilmoqda» qatori.
- **Egasiga xabar:** `Payments:NotifyTelegramChatId` (egasining Telegram ID raqami; bo‘sh — yuborilmaydi). Bot tugmasi «Ko‘rish» → admin/tolovlar. Xabar yuborilmasa ham notice saqlanadi.
- **Maxfiylik:** kartadagi ism shaxsiy ma’lumot — hisob o‘chirilganda notice’lar ham o‘chadi (to‘lovlar esa hisob-kitob uchun qoladi, avvalgidek).
- **Qilinmadi:** chek rasmini yuklash (maxfiylik; keyin alohida qaror), avtomatik bank tekshiruvi. Ishlab topilgan sinov (L-64), narxlar konfiguratsiyasi, `RecordPaymentAsync`/`RefundAsync` va obuna muddati qoidasi o‘zgarmadi.

## L-98 · 2026-12-22 · «Qaysi so‘z to‘g‘ri?» savolida ma’nodosh «xato» variant

Johnny mashqda: «[아빠]가 지금 집에 없어요» — «Dadam hozir uyda yo‘q». U 아버지 ni tanladi va xato deb sanaldi, izoh esa «아빠 to‘g‘ri, 엄마 noto‘g‘ri» — tanlangan variant haqida emas. 아버지 ham «ota/dada» (rasmiyroq), gap u bilan ham to‘g‘ri: savolda ikki to‘g‘ri javob bor edi. Sabab: AI promptida noto‘g‘ri variant «o‘xshash so‘z» bo‘lishi mumkin edi, ma’nodosh yoki rasmiy/og‘zaki juftlik taqiqlanmagan; server buni tekshirmasdi.
- **Promptlar** (katalog qoralamasi `CatalogDraftService` va o‘quvchining o‘z so‘zlari `UsageService`): ma’nodosh yoki gapga to‘g‘ri tushadigan rasmiy/og‘zaki juftlik hech qachon noto‘g‘ri variant bo‘lmaydi (아빠 / 아버지, 엄마 / 어머니, 집 / 댁, 밥 / 식사); izoh har bir noto‘g‘ri variantni Hangulda nomlab, nega noto‘g‘riligini aytadi.
- **Server tekshiruvi** (`UsageService.CheckQuestion` → `Unexplained`): izohda har bir noto‘g‘ri variant tilga olinmagan savol qabul qilinmaydi (tuslangan variant birinchi ikki bo‘g‘ini bilan sanaladi: 가져왔어요 ← «가져오다»). AI qoralamasida bunday savol tashlab yuboriladi; muharrir saqlaganda «… izohda yo‘q» degan aniq xato.
- **Mavjud savollar:** `GET /api/admin/doubtful-questions` — nashr qilingan katalog savollaridan shu qoidadan o‘tmaganlari (AI chaqiruvisiz, har safar yangidan hisoblanadi). Admin «Savollardagi xatolar» sahifasida «Shubhali savollar» bo‘limi (bo‘limga havola bilan) va /admin da diqqat qatori. Admin bo‘lim sahifasida savolni tuzatadi yoki olib tashlaydi.
- **Qilinmadi:** eski testlardagi bunday javoblar «Xatolarim»dan avtomatik olib tashlanmaydi (test natijasi o‘sha paytdagi savolni saqlaydi); kuchli model bilan qayta tekshiruv — pullik, kerak bo‘lsa alohida.
