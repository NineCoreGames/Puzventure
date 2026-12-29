# Puzventure

Puzventure, dokuz bölümden oluşan 3B bir bulmaca-macera oyunudur. Her bölümü ekipten bir kişi tasarladı ve geliştirdi. Oyuncu tuzakları ve düşmanları aşar, anahtarı bulur ve kapıyı açarak bir sonraki bölüme geçer.

## Nasıl oynanır?

- Sonraki bölümün kapısı kilitlidir. **Anahtarı alıp kapıya gidin.**
- Bölümlerin çoğunda süre sınırı vardır ve taşınan rün veya kargolar teslim noktasına bırakıldıkça puan kazandırır.
- Taşıdığınız yük sizi ağırlaştırır.
- Tuzaklara, kaygan zeminlere ve dalgalar halinde gelen düşmanlara dikkat edin.

### Kontroller

| Eylem | Klavye ve fare | Gamepad |
|---|---|---|
| Hareket | `W` `A` `S` `D` veya ok tuşları | Sol çubuk |
| Zıplama | `Space` | Alt tuş (A / ✕) |
| Yükü bırakma | `E` | Üst tuş (Y / △) |
| Taş fırlatma (Şevval'in bölümü) | `F` | - |
| Etrafa bakma (bazı bölümler) | Fare | - |

## Bölümler

| # | Sahne | Geliştiren | Öne çıkanlar |
|---|---|---|---|
| 1 | `Sevval` | Şevval | Can sistemi, dalış yapan kuş düşman, taş fırlatma, can yenileyen iksirler |
| 2 | `Level_1 (gokturk)` | Göktürk | Lav, hareketli platformlar, kargo teslimi, 3 dakikalık süre |
| 3 | `temple` | Ömer | Düşen ve hareketli platformlar, anahtar alınınca başlayan düşman pususu |
| 4 | `Nur_Level_Arctic` | Nur | Buz mağarası, hareketli platformlar, iki kargo teslim edilince açılan kapı |
| 5 | `Azra` | Azra | 7 puanda açılan kapı, aynı anda 3 yük taşıma, kalan süreye göre bonus puan |
| 6 | `Level_Berfin` | Berfin | Rün kasası, teslim edilecek 3 rün, toplanabilir altınlar |
| 7 | `Elif` | Elif | 3 rün teslim edilince açılan geçit, üst üste 4 rün taşıma |
| 8 | `Level_Rana` | Rana | Rün sunağı, oyuncu yük taşırken kovalayan düşmanlar |
| 9 | `hakan` | Hakan | Toplu kargo teslimi, üç düşman dalgası, final bölümü |

## Projeyi açma

**Gereken Unity sürümü:** `6000.6.3f1`

```bash
git clone https://github.com/NineCoreGames/Puzventure.git
```

1. Unity Hub'da **Add > Add project from disk** ile klasörü seçin.
2. İlk açılışta paketler ve modeller içe aktarılır, bu birkaç dakika sürebilir.
3. `Assets/Sevval/_project/Scenes/Sevval` sahnesini açıp **Play**'e basın.

Proje yaklaşık 730 MB'tır.

## Proje yapısı

```text
Assets/
├── Azra, Berfin, Elif, Gokturk, Hakan,
│   Nur, Omer, Rana, Sevval/     Her üyenin kendi bölümü
│   └── _project/
│       ├── Art/                 Materyaller ve görseller
│       ├── Audio/               Sesler
│       ├── Prefabs/
│       ├── Scenes/              Bölüm sahnesi
│       └── Scripts/
├── UniversalPrefabs/            Ortak arayüz prefab'ları
├── MyDreamGameStudio/           Asset Store modelleri
└── Settings/                    URP ayarları
```

Alt klasörler bölümden bölüme küçük farklar gösterir. Kilitli kapı ve anahtar sistemi `Assets/Gokturk/_Project/Prefabs` altındadır ve bölümler tarafından ortak kullanılır. Bölüm geçişini `SceneTransition` bileşeni yapar.

## Kullanılan teknolojiler

- Unity 6 ve Universal Render Pipeline (URP)
- Input System: klavye, fare ve gamepad girişi
- AI Navigation (NavMesh): devriye gezen ve kovalayan düşmanlar
- Cinemachine: takip kameraları
- ProBuilder: bölüm geometrisi
- TextMesh Pro: arayüz yazıları

## Ekip

**Nine Core Games**

Azra · Berfin · Elif · Göktürk · Hakan · Nur · Ömer · Rana· Şevval

## Üçüncü taraf varlıklar

<details>

**Oyun eylemleri:** Move (Ground, Ramp, Hazard) · Jump (Gap, Obstacle, Ground) · Pick up (Rune_01-03) · Drop (Ground, Platform, GateAltar) · Deliver (GateAltar)

</details>
