HMAC Authentication Client (.NET)

Bu client, HMAC Authentication kullanarak bir API’ye güvenli şekilde istek göndermek için geliştirilmiştir.

Client, paylaşılan bir secret key ile request’leri imzalar ve bu imzayı HTTP header’ları üzerinden server’a iletir.


🎯 Amaç

API isteklerinin gerçekten yetkili client’tan geldiğini kanıtlamak

Request içeriğinin yolda değiştirilmediğini garanti etmek

Secret key’i network üzerinden göndermemek


🔐 HMAC Authentication Nasıl Çalışır? (Client)

Client request oluşturur

Aşağıdaki verileri birleştirir:

HTTP Method

Request Path

Timestamp

Request Body Hash (SHA-256)

Bu veriler secret key ile HMAC-SHA256 kullanılarak imzalanır

Oluşturulan imza HTTP header olarak eklenir

Request server’a gönderilir

📦 Gönderilen Header’lar
X-Api-Key: client-001
X-Timestamp: 1700000000
X-Body-Hash: qUqP5cyxm6YcTAhz05Hph5gvu9M=
X-Signature: Hm9w1zX0ZpKQ2vQ8KXlM9Z==


🧪 Request Body Hash

Request body önce SHA-256 ile hash’lenir
Sonuç Base64 formatına çevrilir
Body değişirse hash de değişir

Amaç:
Body integrity kontrolü
Büyük payload’ları direkt imzalamamak

⏱️ Timestamp & Replay Protection

X-Timestamp Unix time formatındadır
Server, belirli bir zaman aralığı dışındaki request’leri reddeder
Aynı request’in tekrar gönderilmesi engellenir

🛡️ Güvenlik Notları

Secret key asla source control’e commit edilmemelidir
Secret key:
Environment Variable
Secure Vault
üzerinden sağlanmalıdır

📌 Özet

Bu client:
Secret key’i göndermeden
Güvenli ve doğrulanabilir
HMAC imzalı API istekleri üretir