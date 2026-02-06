HMAC Authentication Server (.NET)

Bu server, client’lardan gelen HTTP request’lerini HMAC Authentication kullanarak doğrular.

Amaç:

Request’in yetkili bir client’tan geldiğini doğrulamak
Request içeriğinin değiştirilmediğini tespit etmek
Replay attack’leri engellemek

🎯 Server Ne Yapar?

Server gelen request için:
Client’ı tanımlar (X-Api-Key)
Client’a ait secret key’i bulur
Request’ten aynı imzayı tekrar hesaplar
Client’tan gelen imza ile karşılaştırır
Doğruysa request’i kabul eder

🔐 Doğrulama Akışı

X-Api-Key ile client bulunur
Timestamp kontrol edilir
Request body hash yeniden hesaplanır
Server-side HMAC imzası üretilir
İmzalar karşılaştırılır
Uyuşmazlık varsa request reddedilir

📦 Beklenen Header’lar
X-Api-Key
X-Timestamp
X-Body-Hash
X-Signature

Eksik veya hatalı header varsa:

401 Unauthorized

⏱️ Replay Attack Koruması

Timestamp belirli bir tolerans içinde olmalıdır (örn. ±5 dakika)
Eski request’ler reddedilir
Gerekirse nonce veya request-id eklenebilir

🧠 Body Hash Kontrolü

Server request body’yi okur
SHA-256 + Base64 ile hash’ler
Client’tan gelen hash ile karşılaştırır

Body değişmişse:

401 Unauthorized

🛡️ Güvenlik Notları

Secret key’ler:

Database (encrypted)
Environment Variable
Key Vault
ile saklanmalıdır
Secret’lar plaintext tutulmamalıdır
Production ortamda key rotation önerilir

❌ HMAC Ne Değildir?

Encryption değildir
Authorization (rol/yetki) değildir
Password authentication değildir

📌 Özet

Bu server:

HMAC imzalı request’leri doğrular
Yetkisiz veya değiştirilmiş request’leri reddeder
Güvenli server-to-server iletişim sağlar