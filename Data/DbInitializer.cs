using GeziRotam.Models;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Data;

public static class DbInitializer
{
    public static void Initialize(GeziRotamDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Cities.Any())
        {
            var cities = new List<City>
            {
                new City
                {
                    CityName = "İstanbul",
                    Description = "İki kıtayı birleştiren tarihi yarımadası, Boğaz manzarası ve canlı sokak kültürüyle keşfedilmeyi bekleyen eşsiz metropol.",
                    ImageUrl = "/görseller/istanbul.jpg"
                },
                new City
                {
                    CityName = "Ankara",
                    Description = "Cumhuriyet tarihinin kalbi, köklü Anadolu medeniyetleri müzeleri ve sakin göl kıyılarıyla başkent deneyimi.",
                    ImageUrl = "/görseller/ankara.jpg"
                },
                new City
                {
                    CityName = "İzmir",
                    Description = "Ege'nin ferah sahil şeridi, antik kentleri, güler yüzlü sokakları ve özgün mutfağıyla dingin bir kıyı şehri.",
                    ImageUrl = "/görseller/izmir.jpg"
                },
                new City
                {
                    CityName = "Adana",
                    Description = "Seyhan Nehri üzerindeki kadim köprüsü, Torosların kanyonları ve ünü sınırları aşan zengin mutfağıyla Çukurova'nın merkezi.",
                    ImageUrl = "/görseller/adana.jpg"
                },
                new City
                {
                    CityName = "Şanlıurfa",
                    Description = "İnsanlık tarihinin en eski inanç merkezleri, taş konakları, Balıklıgöl'ü ve sıcak misafirperverliğiyle Mezopotamya'nın kalbi.",
                    ImageUrl = "/görseller/sanliurfa.jpg"
                },
                new City
                {
                    CityName = "Elazığ",
                    Description = "Binlerce yıllık Harput mirası, berrak Hazar Gölü kıyıları ve köklü Harput mutfağıyla Doğu Anadolu'nun incisi.",
                    ImageUrl = "/görseller/elazig.jpg"
                }
            };

            context.Cities.AddRange(cities);
            context.SaveChanges();
        }

        var cityMap = context.Cities.ToDictionary(c => c.CityName, c => c.CityID);

        EnsurePlaces(context, cityMap);
        EnsureFoods(context, cityMap);
        EnsureUsers(context);
        EnsureDatabaseObjects(context);
        EnsureSampleUserRoutes(context);
    }

    private static void EnsurePlaces(GeziRotamDbContext context, Dictionary<string, int> cityMap)
    {
        // Mevcut veritabanı güncelleniyorsa önceki isimlendirmeleri yeni standartla hizala
        var oldKazancilar = context.Places.FirstOrDefault(p => p.PlaceName == "Kazancılar Çarşısı Kebapçısı");
        if (oldKazancilar != null)
        {
            oldKazancilar.PlaceName = "Kazancılar Kebapçısı";
        }

        var oldCircir = context.Places.FirstOrDefault(p => p.PlaceName == "Keban Baraj Gölü ve Çırçır Şelalesi");
        if (oldCircir != null)
        {
            oldCircir.PlaceName = "Çırçır Şelalesi";
        }

        var adanaMuseum = context.Places.FirstOrDefault(p => p.PlaceName == "Adana Müze Kompleksi" && p.ImageUrl == "/görseller/adana-muze-kompleksi.jpg");
        if (adanaMuseum != null)
        {
            adanaMuseum.ImageUrl = "/görseller/adana-muze-kompleksi.png";
        }

        var kizKulesiTr = context.Places.FirstOrDefault(p => p.PlaceName == "Kız Kulesi" && p.ImageUrl == "/görseller/kız-kulesi.jpg");
        if (kizKulesiTr != null)
        {
            kizKulesiTr.ImageUrl = "/görseller/kiz-kulesi.jpg";
        }

        if (oldKazancilar != null || oldCircir != null || adanaMuseum != null || kizKulesiTr != null)
        {
            context.SaveChanges();
        }

        var seedPlaces = new List<(string CityName, Place Place)>
        {
            // ==================== İSTANBUL (5 Turistik Mekan + 3 Restoran) ====================
            ("İstanbul", new Place
            {
                PlaceName = "Galata Kulesi",
                Category = "Tarihi",
                Description = "14. yüzyılda Cenevizliler tarafından inşa edilen kule, Haliç ve Boğaz'ı kapsayan 360 derecelik İstanbul manzarası sunar.",
                Address = "Bereketzade, Galata Kulesi, 34421 Beyoğlu/İstanbul",
                EntranceFee = 650m,
                ImageUrl = "/görseller/galata-kulesi.jpg",
                IsActive = true
            }),
            ("İstanbul", new Place
            {
                PlaceName = "Topkapı Sarayı Müzesi",
                Category = "Müze",
                Description = "Osmanlı İmparatorluğu'na dört yüz yıl boyunca yönetim merkezi ve padişah ikametgahı olan tarihi saray kompleksi.",
                Address = "Cankurtaran, 34122 Fatih/İstanbul",
                EntranceFee = 750m,
                ImageUrl = "/görseller/topkapi-sarayi.jpg",
                IsActive = true
            }),
            ("İstanbul", new Place
            {
                PlaceName = "Yerebatan Sarnıcı",
                Category = "Tarihi",
                Description = "Bizans döneminden günümüze ulaşan yüzlerce mermer sütunlu görkemli yeraltı su sarnıcı ve Medusa başları.",
                Address = "Alemdar, Yerebatan Cd. 1/3, 34110 Fatih/İstanbul",
                EntranceFee = 450m,
                ImageUrl = "/görseller/yerebatan-sarnici.jpg",
                IsActive = true
            }),
            ("İstanbul", new Place
            {
                PlaceName = "Emirgan Korusu",
                Category = "Doğa",
                Description = "Boğaz sırtlarında tarihi köşkleri, göletleri ve bahar aylarında açan laleleriyle nefes aldıran geniş şehir korusu.",
                Address = "Reşitpaşa, Emirgan Sk., 34467 Sarıyer/İstanbul",
                EntranceFee = 0m,
                ImageUrl = "/görseller/emirgan-korusu.jpg",
                IsActive = true
            }),
            ("İstanbul", new Place
            {
                PlaceName = "Kız Kulesi",
                Category = "Tarihi",
                Description = "İstanbul Boğazı'nın güney girişinde küçük bir adacık üzerinde yükselen, efsaneleri ve gün batımı manzarasıyla ünlü tarihi kule.",
                Address = "Salacak, Üsküdar Salacak Mevkii, 34668 Üsküdar/İstanbul",
                EntranceFee = 350m,
                ImageUrl = "/görseller/kiz-kulesi.jpg",
                IsActive = true
            }),
            ("İstanbul", new Place
            {
                PlaceName = "Tarihi Sultanahmet Köftecisi",
                Category = "Restoran",
                Description = "1920 yılından bu yana değişmeyen tarifiyle Sultanahmet gezilerinin klasik ızgara köfte ve piyaz durağı.",
                Address = "Alemdar, Divan Yolu Cd. No:12, 34110 Fatih/İstanbul",
                EntranceFee = 0m,
                ImageUrl = "/görseller/sultanahmet-koftecisi.jpg",
                IsActive = true
            }),
            ("İstanbul", new Place
            {
                PlaceName = "Çiya Sofrası",
                Category = "Restoran",
                Description = "Anadolu ve Mezopotamya mutfağının unutulmaya yüz tutmuş yöresel tariflerini günlük menüsüyle sunan Kadıköy klasiği.",
                Address = "Caferağa, Güneşli Bahçe Sk. No:43, 34710 Kadıköy/İstanbul",
                EntranceFee = 0m,
                ImageUrl = "/görseller/ciya-sofrasi.jpg",
                IsActive = true
            }),
            ("İstanbul", new Place
            {
                PlaceName = "Pandeli Restoran",
                Category = "Restoran",
                Description = "Mısır Çarşısı girişinde turkuaz çinili tarihi salonunda 1901'den beri geleneksel Osmanlı ve Türk mutfağı sunan restoran.",
                Address = "Rüstem Paşa, Balık Pazarı Kapısı Sokağı 1/2, 34116 Fatih/İstanbul",
                EntranceFee = 0m,
                ImageUrl = "/görseller/pandeli-restoran.jpg",
                IsActive = true
            }),

            // ==================== ANKARA (5 Turistik Mekan + 3 Restoran) ====================
            ("Ankara", new Place
            {
                PlaceName = "Anıtkabir",
                Category = "Tarihi",
                Description = "Gazi Mustafa Kemal Atatürk'ün anıt mezarı, Aslanlı Yol ve Kurtuluş Savaşı Müzesi ile şehrin en anlamlı ziyaret noktası.",
                Address = "Yücetepe, Akdeniz Cd. No:31, 06570 Çankaya/Ankara",
                EntranceFee = 0m,
                ImageUrl = "/görseller/anitkabir.jpg",
                IsActive = true
            }),
            ("Ankara", new Place
            {
                PlaceName = "Anadolu Medeniyetleri Müzesi",
                Category = "Müze",
                Description = "Paleolitik çağdan Hitit, Frig ve Urartu uygarlıklarına kadar paha biçilmez eserlerin sergilendiği ödüllü müze.",
                Address = "Kale, Gözcü Sk. No:2, 06240 Altındağ/Ankara",
                EntranceFee = 250m,
                ImageUrl = "/görseller/anadolu-medeniyetleri-muzesi.jpg",
                IsActive = true
            }),
            ("Ankara", new Place
            {
                PlaceName = "Ankara Kalesi",
                Category = "Tarihi",
                Description = "Geleneksel Ankara evleri, antikacı sokakları ve şehri tepeden izleyen burçlarıyla tarihi sur kompleksi.",
                Address = "Kale, 06240 Altındağ/Ankara",
                EntranceFee = 0m,
                ImageUrl = "/görseller/ankara-kalesi.jpg",
                IsActive = true
            }),
            ("Ankara", new Place
            {
                PlaceName = "Eymir Gölü",
                Category = "Doğa",
                Description = "Çam ağaçlarıyla çevrili bisiklet ve yürüyüş parkurlarıyla başkentte doğayla baş başa kalınabilecek dingin göl.",
                Address = "Oran, Eymir Gölü Yolu, 06450 Çankaya/Ankara",
                EntranceFee = 0m,
                ImageUrl = "/görseller/eymir-golu.jpg",
                IsActive = true
            }),
            ("Ankara", new Place
            {
                PlaceName = "Atakule",
                Category = "Tarihi",
                Description = "Çankaya sırtlarında yükselen, seyir terasıyla başkentin panoramik manzarasını sunan Ankara'nın simge kulesi.",
                Address = "Çankaya, Çankaya Cd. No:1, 06690 Çankaya/Ankara",
                EntranceFee = 200m,
                ImageUrl = "/görseller/atakule.jpg",
                IsActive = true
            }),
            ("Ankara", new Place
            {
                PlaceName = "Boğaziçi Lokantası",
                Category = "Restoran",
                Description = "1956'dan beri Ulus'ta geleneksel Türk tencere yemekleri ve Ankara tavası sunan köklü esnaf lokantası.",
                Address = "Anafartalar, Denizciler Cd. No:1/C, 06050 Altındağ/Ankara",
                EntranceFee = 0m,
                ImageUrl = "/görseller/bogazici-lokantasi.jpg",
                IsActive = true
            }),
            ("Ankara", new Place
            {
                PlaceName = "Trilye Restoran",
                Category = "Restoran",
                Description = "Başkentte taze deniz ürünleri, özenli mezeleri ve zarif servisiyle ün kazanmış seçkin balık restoranı.",
                Address = "Kazım Özalp, Kuleli Sk. No:32, 06700 Çankaya/Ankara",
                EntranceFee = 0m,
                ImageUrl = "/görseller/trilye-restoran.jpg",
                IsActive = true
            }),
            ("Ankara", new Place
            {
                PlaceName = "Uludağ Kebapçısı",
                Category = "Restoran",
                Description = "1956 yılından bu yana tereyağlı İskender kebabı ve geleneksel lezzetiyle Ankara'nın en köklü kebap duraklarından biri.",
                Address = "Anafartalar, Denizciler Cd. No:54, 06240 Altındağ/Ankara",
                EntranceFee = 0m,
                ImageUrl = "/görseller/uludag-kebapcisi.jpg",
                IsActive = true
            }),

            // ==================== İZMİR (5 Turistik Mekan + 3 Restoran) ====================
            ("İzmir", new Place
            {
                PlaceName = "İzmir Saat Kulesi",
                Category = "Tarihi",
                Description = "Konak Meydanı'nın simgesi olan ve 1901 yılında inşa edilen zarif taş işçilikli tarihi kule.",
                Address = "Konak, Konak Meydanı, 35250 Konak/İzmir",
                EntranceFee = 0m,
                ImageUrl = "/görseller/izmir-saat-kulesi.jpg",
                IsActive = true
            }),
            ("İzmir", new Place
            {
                PlaceName = "Efes Antik Kenti",
                Category = "Tarihi",
                Description = "Celsus Kütüphanesi, Büyük Tiyatro ve mermer caddeleriyle antik dünyanın en iyi korunmuş şehirlerinden biri.",
                Address = "Atatürk, Uğur Mumcu Sevgi Yolu, 35920 Selçuk/İzmir",
                EntranceFee = 700m,
                ImageUrl = "/görseller/efes-antik-kenti.jpg",
                IsActive = true
            }),
            ("İzmir", new Place
            {
                PlaceName = "İzmir Arkeoloji Müzesi",
                Category = "Müze",
                Description = "Batı Anadolu kazılarından çıkarılan Roma ve Helenistik dönem heykelleri ile seramiklerin sergilendiği müze.",
                Address = "Konak, Halil Rıfat Paşa Cd. No:4, 35260 Konak/İzmir",
                EntranceFee = 150m,
                ImageUrl = "/görseller/izmir-arkeoloji-muzesi.jpg",
                IsActive = true
            }),
            ("İzmir", new Place
            {
                PlaceName = "Kordon Boyu",
                Category = "Doğa",
                Description = "İzmir Körfezi boyunca uzanan çim alanları, gün batımı manzarası ve sahil yürüyüş yoluyla şehrin buluşma noktası.",
                Address = "Alsancak, Atatürk Cd., 35220 Konak/İzmir",
                EntranceFee = 0m,
                ImageUrl = "/görseller/kordon-boyu.jpg",
                IsActive = true
            }),
            ("İzmir", new Place
            {
                PlaceName = "Kemeraltı Çarşısı",
                Category = "Tarihi",
                Description = "17. yüzyıldan bu yana yaşayan hanları, Kızlarağası Hanı, kahvecileri ve canlı sokaklarıyla tarihi açık hava çarşısı.",
                Address = "Konak, Anafartalar Cd., 35250 Konak/İzmir",
                EntranceFee = 0m,
                ImageUrl = "/görseller/kemeralti-carsisi.jpg",
                IsActive = true
            }),
            ("İzmir", new Place
            {
                PlaceName = "Tarihi Asansör Restoran",
                Category = "Restoran",
                Description = "1907 yapımı tarihi asansör kulesinin terasında, tüm İzmir Körfezi'ne hakim manzara eşliğinde Ege lezzetleri.",
                Address = "Turgut Reis, Şehit Nihatbey Cd. No:76, 35280 Konak/İzmir",
                EntranceFee = 0m,
                ImageUrl = "/görseller/tarihi-asansor-restoran.jpg",
                IsActive = true
            }),
            ("İzmir", new Place
            {
                PlaceName = "Deniz Restoran",
                Category = "Restoran",
                Description = "Kordon kıyısında 1981'den beri mevsim balıkları, Ege otları ve gün batımı manzarasıyla bilinen klasik restoran.",
                Address = "Alsancak, Atatürk Cd. No:188, 35220 Konak/İzmir",
                EntranceFee = 0m,
                ImageUrl = "/görseller/deniz-restoran.jpg",
                IsActive = true
            }),
            ("İzmir", new Place
            {
                PlaceName = "Dostlar Fırını",
                Category = "Restoran",
                Description = "Alsancak'ta 1983'ten beri taş fırından sıcak çıkan sade ve çeşitli boyozlarıyla İzmir sabahlarının simge durağı.",
                Address = "Alsancak, Kıbrıs Şehitleri Cd. No:120, 35220 Konak/İzmir",
                EntranceFee = 0m,
                ImageUrl = "/görseller/dostlar-firini.jpg",
                IsActive = true
            }),

            // ==================== ADANA (5 Turistik Mekan + 3 Restoran) ====================
            ("Adana", new Place
            {
                PlaceName = "Taş Köprü",
                Category = "Tarihi",
                Description = "Roma döneminde Seyhan Nehri üzerine kurulan ve dünyanın halen kullanılan en eski köprülerinden biri.",
                Address = "Sinanpaşa, Taşköprü, 01220 Yüreğir/Adana",
                EntranceFee = 0m,
                ImageUrl = "/görseller/tas-kopru.jpg",
                IsActive = true
            }),
            ("Adana", new Place
            {
                PlaceName = "Sabancı Merkez Camii",
                Category = "Tarihi",
                Description = "Seyhan Nehri kıyısında altı minaresi ve geniş avlusuyla şehrin silüetine damga vuran anıtsal cami.",
                Address = "Reşatbey, Fuzuli Cd., 01120 Seyhan/Adana",
                EntranceFee = 0m,
                ImageUrl = "/görseller/sabanci-merkez-camii.jpg",
                IsActive = true
            }),
            ("Adana", new Place
            {
                PlaceName = "Adana Müze Kompleksi",
                Category = "Müze",
                Description = "Tarihi Milli Mensucat Fabrikası'nda kurulu, Çukurova'nın arkeoloji ve mozaik mirasını barındıran kapsamlı müze.",
                Address = "Döşeme, Turhan Cemal Beriker Blv. No:21, 01130 Seyhan/Adana",
                EntranceFee = 150m,
                ImageUrl = "/görseller/adana-muze-kompleksi.png",
                IsActive = true
            }),
            ("Adana", new Place
            {
                PlaceName = "Kapıkaya Kanyonu",
                Category = "Doğa",
                Description = "Çakıt Suyu'nun oyduğu yüksek kayalıklar boyunca uzanan yürüyüş parkuru ve serin doğa manzarası.",
                Address = "Kapıkaya Köyü, 01770 Karaisalı/Adana",
                EntranceFee = 0m,
                ImageUrl = "/görseller/kapikaya-kanyonu.jpg",
                IsActive = true
            }),
            ("Adana", new Place
            {
                PlaceName = "Varda Köprüsü",
                Category = "Tarihi",
                Description = "Halk arasında Alman Köprüsü olarak bilinen, 1912 yılında derin bir vadi üzerine taş kemerlerle inşa edilen görkemli demiryolu viyadüğü.",
                Address = "Hacıkırı Mahallesi, 01770 Karaisalı/Adana",
                EntranceFee = 0m,
                ImageUrl = "/görseller/varda-koprusu.jpg",
                IsActive = true
            }),
            ("Adana", new Place
            {
                PlaceName = "Kazancılar Kebapçısı",
                Category = "Restoran",
                Description = "Tarihi Büyük Saat çevresinde zırh kıymasıyla hazırlanan otantik Adana kebabının tadılabileceği geleneksel mekan.",
                Address = "Ali Münif Yeğenağa Cd., Kazancılar Çarşısı, 01010 Seyhan/Adana",
                EntranceFee = 0m,
                ImageUrl = "/görseller/kazancilar-kebapcisi.jpg",
                IsActive = true
            }),
            ("Adana", new Place
            {
                PlaceName = "Yüzevler Kebap",
                Category = "Restoran",
                Description = "Zengin sıcak ve soğuk meze ikramları, özenle hazırlanmış zırh kıyması Adana kebabı ve ferah salonuyla şehrin favori mekanı.",
                Address = "Cemalpaşa, Toros Cd. No:18, 01120 Seyhan/Adana",
                EntranceFee = 0m,
                ImageUrl = "/görseller/yuzevler-kebap.jpg",
                IsActive = true
            }),
            ("Adana", new Place
            {
                PlaceName = "Tarihi Büyüksaat Ciğercisi",
                Category = "Restoran",
                Description = "Büyük Saat'in hemen yanı başında sabahın erken saatlerinden itibaren közde şiş ciğer sunan geleneksel lezzet durağı.",
                Address = "Ulucami, Ali Münif Yeğenağa Cd., 01010 Seyhan/Adana",
                EntranceFee = 0m,
                ImageUrl = "/görseller/buyuksaat-cigercisi.jpg",
                IsActive = true
            }),

            // ==================== ŞANLIURFA (5 Turistik Mekan + 3 Restoran) ====================
            ("Şanlıurfa", new Place
            {
                PlaceName = "Balıklıgöl",
                Category = "Tarihi",
                Description = "Halil-ür Rahman ve Aynzeliha gölleri, tarihi medreseleri ve dingin bahçeleriyle şehrin simge alanı.",
                Address = "Göl, Balıklıgöl Cd., 63210 Eyyübiye/Şanlıurfa",
                EntranceFee = 0m,
                ImageUrl = "/görseller/balikligol.jpg",
                IsActive = true
            }),
            ("Şanlıurfa", new Place
            {
                PlaceName = "Göbeklitepe",
                Category = "Tarihi",
                Description = "Yaklaşık 12 bin yıllık geçmişiyle bilinen en eski anıtsal tapınak kompleksi ve UNESCO Dünya Mirası alanı.",
                Address = "Örencik Mahallesi, 63290 Haliliye/Şanlıurfa",
                EntranceFee = 550m,
                ImageUrl = "/görseller/gobeklitepe.jpg",
                IsActive = true
            }),
            ("Şanlıurfa", new Place
            {
                PlaceName = "Şanlıurfa Arkeoloji Müzesi",
                Category = "Müze",
                Description = "Göbeklitepe canlandırmaları, Balıklıgöl heykeli ve Mezopotamya dönemine ait benzersiz koleksiyonlarıyla modern müze.",
                Address = "Haleplibahçe, 2372. Sk. No:74, 63200 Eyyübiye/Şanlıurfa",
                EntranceFee = 200m,
                ImageUrl = "/görseller/sanliurfa-arkeoloji-muzesi.jpg",
                IsActive = true
            }),
            ("Şanlıurfa", new Place
            {
                PlaceName = "Halfeti Tekne ve Fırat Kıyısı",
                Category = "Doğa",
                Description = "Sular altında kalan eski yerleşim, Rumkale manzarası ve karagül yetişen sakin Fırat kıyıları.",
                Address = "Fırat Mahallesi, Sahil Yolu, 63950 Halfeti/Şanlıurfa",
                EntranceFee = 150m,
                ImageUrl = "/görseller/halfeti-firat-kiyisi.jpg",
                IsActive = true
            }),
            ("Şanlıurfa", new Place
            {
                PlaceName = "Harran Evleri",
                Category = "Tarihi",
                Description = "Yazın serin kışın sıcak tutan konik kubbeli kerpiç mimarisiyle Mezopotamya'nın binlerce yıllık yerleşim mirası.",
                Address = "Süleyman Demirel, Harran Kültür Evi Yolu, 63510 Harran/Şanlıurfa",
                EntranceFee = 0m,
                ImageUrl = "/görseller/harran-evleri.jpg",
                IsActive = true
            }),
            ("Şanlıurfa", new Place
            {
                PlaceName = "Cevahir Han Restoran",
                Category = "Restoran",
                Description = "Tarihi taş konak avlusunda yöresel Urfa mutfağı, kebap çeşitleri ve geleneksel konukseverlik.",
                Address = "Bıçakçı, 1300. Sk. No:1, 63210 Eyyübiye/Şanlıurfa",
                EntranceFee = 0m,
                ImageUrl = "/görseller/cevahir-han-restoran.jpg",
                IsActive = true
            }),
            ("Şanlıurfa", new Place
            {
                PlaceName = "Gülbaba Kebap",
                Category = "Restoran",
                Description = "Haşhaş kebabı, patlıcanlı kebap ve taş fırın lahmacunuyla Şanlıurfa'nın en sevilen ocakbaşı duraklarından biri.",
                Address = "Atatürk Mahallesi, Atatürk Blv. No:42, 63100 Haliliye/Şanlıurfa",
                EntranceFee = 0m,
                ImageUrl = "/görseller/gulbaba-kebap.jpg",
                IsActive = true
            }),
            ("Şanlıurfa", new Place
            {
                PlaceName = "Dedecan Ocakbaşı",
                Category = "Restoran",
                Description = "Közlenmiş isot, zırh kıyması Urfa kebabı, ciğer şiş ve yöresel mezeleriyle ünlü modern ocakbaşı restoranı.",
                Address = "Karaköprü, Diyarbakır Yolu Blv., 63320 Karaköprü/Şanlıurfa",
                EntranceFee = 0m,
                ImageUrl = "/görseller/dedecan-ocakbasi.jpg",
                IsActive = true
            }),

            // ==================== ELAZIĞ (5 Turistik Mekan + 3 Restoran) ====================
            ("Elazığ", new Place
            {
                PlaceName = "Harput Kalesi",
                Category = "Tarihi",
                Description = "Urartular tarafından sarp kayalıklar üzerine kurulan, halk arasında Süt Kalesi olarak bilinen kadim kale.",
                Address = "Harput Mahallesi, Kale Yolu, 23350 Merkez/Elazığ",
                EntranceFee = 0m,
                ImageUrl = "/görseller/harput-kalesi.jpg",
                IsActive = true
            }),
            ("Elazığ", new Place
            {
                PlaceName = "Elazığ Arkeoloji ve Etnografya Müzesi",
                Category = "Müze",
                Description = "Keban ve Karakaya baraj kurtarma kazılarından elde edilen eserler ile Harput kültür mirasını tanıtan müze.",
                Address = "Üniversite, Zübeyde Hanım Cd., 23119 Merkez/Elazığ",
                EntranceFee = 100m,
                ImageUrl = "/görseller/elazig-arkeoloji-muzesi.jpg",
                IsActive = true
            }),
            ("Elazığ", new Place
            {
                PlaceName = "Hazar Gölü",
                Category = "Doğa",
                Description = "Hazarbaba Dağı eteklerinde temiz suyu, plajları ve batık şehir kalıntılarıyla ünlü tektonik göl.",
                Address = "Gölbaşı, Hazar Gölü Sahil Yolu, 23900 Sivrice/Elazığ",
                EntranceFee = 0m,
                ImageUrl = "/görseller/hazar-golu.jpg",
                IsActive = true
            }),
            ("Elazığ", new Place
            {
                PlaceName = "Çırçır Şelalesi",
                Category = "Doğa",
                Description = "Doğal şelale sesi eşliğinde dinlenilebilen, alabalık tesisleriyle meşhur serin doğa rotası.",
                Address = "Kallı Mahallesi, Çırçır Şelalesi, 23700 Keban/Elazığ",
                EntranceFee = 0m,
                ImageUrl = "/görseller/circir-selalesi.jpg",
                IsActive = true
            }),
            ("Elazığ", new Place
            {
                PlaceName = "Keban Barajı",
                Category = "Doğa",
                Description = "Fırat Nehri üzerinde kurulu Türkiye'nin en büyük yapay göllerinden biri; seyir tepeleri ve su manzarasıyla büyüleyici bir durak.",
                Address = "Baraj Yolu, 23700 Keban/Elazığ",
                EntranceFee = 0m,
                ImageUrl = "/görseller/keban-baraji.jpg",
                IsActive = true
            }),
            ("Elazığ", new Place
            {
                PlaceName = "Harput Dibek Konağı",
                Category = "Restoran",
                Description = "Harput'un tarihi dokusu içinde geleneksel Elazığ yemekleri ve dibek kahvesi sunan konak restoran.",
                Address = "Harput, Sarahatun Meydanı No:8, 23350 Merkez/Elazığ",
                EntranceFee = 0m,
                ImageUrl = "/görseller/harput-dibek-konagi.jpg",
                IsActive = true
            }),
            ("Elazığ", new Place
            {
                PlaceName = "Çırağan Et Lokantası",
                Category = "Restoran",
                Description = "Taş fırında pişen güveçleri, kuzu tandırı ve yerel Elazığ mutfağı lezzetleriyle şehrin önde gelen et lokantası.",
                Address = "Cumhuriyet Mahallesi, Malatya Cd. No:45, 23100 Merkez/Elazığ",
                EntranceFee = 0m,
                ImageUrl = "/görseller/ciragan-et-lokantasi.jpg",
                IsActive = true
            }),
            ("Elazığ", new Place
            {
                PlaceName = "Tarihi Harput Köftecisi",
                Category = "Restoran",
                Description = "Reyhanlı Harput köftesi, içli köfte ve ev yapımı yöresel tatlarıyla Elazığ merkezde sıcak bir lezzet durağı.",
                Address = "İzzetpaşa Mahallesi, Gazi Cd. No:24, 23100 Merkez/Elazığ",
                EntranceFee = 0m,
                ImageUrl = "/görseller/tarihi-harput-koftecisi.jpg",
                IsActive = true
            })
        };

        var existingPlaces = context.Places.ToList();
        var addedAny = false;

        foreach (var (cityName, place) in seedPlaces)
        {
            if (!cityMap.TryGetValue(cityName, out var cityId))
            {
                continue;
            }

            var alreadyExists = existingPlaces.Any(p =>
                p.CityID == cityId &&
                (p.PlaceName == place.PlaceName || p.ImageUrl == place.ImageUrl));

            if (!alreadyExists)
            {
                place.CityID = cityId;
                context.Places.Add(place);
                existingPlaces.Add(place);
                addedAny = true;
            }
        }

        if (addedAny)
        {
            context.SaveChanges();
        }
    }

    private static void EnsureFoods(GeziRotamDbContext context, Dictionary<string, int> cityMap)
    {
        if (context.Foods.Any())
        {
            var changed = false;

            var kanlica = context.Foods.FirstOrDefault(f => f.FoodName == "Kanlıca Yoğurdu");
            if (kanlica != null)
            {
                kanlica.FoodName = "Sarıyer Böreği";
                kanlica.Description = "İncecik açılmış çıtır yufkası, kuş üzümlü ve dolmalık fıstıklı kıymalı harcıyla Boğaz'ın kuzeyinden İstanbul'a yayılan meşhur börek.";
                kanlica.ImageUrl = "/görseller/sariyer-boregi.jpg";
                changed = true;
            }

            var incegiz = context.Foods.FirstOrDefault(f => f.FoodName == "İnceğiz Çorbası");
            if (incegiz != null)
            {
                incegiz.FoodName = "Havuç Lokumu";
                incegiz.Description = "Beypazarı'nın taze havuçlarıyla hazırlanan, ceviz ve hindistan ceviziyle kaplanan yumuşak ve aromatik yöresel tatlı.";
                incegiz.ImageUrl = "/görseller/havuc-lokumu.jpg";
                changed = true;
            }

            var orcik = context.Foods.FirstOrDefault(f => f.FoodName == "Orcik (Cevizli Sucuk)" && f.ImageUrl == "/görseller/orcik.jpg");
            if (orcik != null)
            {
                orcik.ImageUrl = "/görseller/orcik.webp";
                changed = true;
            }

            if (changed)
            {
                context.SaveChanges();
            }

            return;
        }

        var seedFoods = new List<(string CityName, Food Food)>
        {
            // İstanbul (5)
            ("İstanbul", new Food
            {
                FoodName = "Sultanahmet Köftesi",
                Description = "Özel harmanlanmış dana kıymasının ızgarada pişirilip piyaz ve acı biber sosuyla servis edildiği klasik İstanbul lezzeti.",
                ImageUrl = "/görseller/sultanahmet-koftesi.jpg"
            }),
            ("İstanbul", new Food
            {
                FoodName = "Balık Ekmek",
                Description = "Eminönü ve Karaköy sahilinde taze ızgara uskumru, soğan ve yeşillikle hazırlanan vazgeçilmez sokak lezzeti.",
                ImageUrl = "/görseller/balik-ekmek.jpg"
            }),
            ("İstanbul", new Food
            {
                FoodName = "Islak Hamburger",
                Description = "Sarımsaklı domates sosuna batırılıp buhar dolabında bekletilen yumuşacık Taksim klasiği.",
                ImageUrl = "/görseller/islak-hamburger.jpg"
            }),
            ("İstanbul", new Food
            {
                FoodName = "Ortaköy Kumpiri",
                Description = "Tereyağı ve kaşar peyniriyle harmanlanmış iri fırın patatesin onlarca meze ile buluştuğu Boğaz geleneği.",
                ImageUrl = "/görseller/ortakoy-kumpiri.jpg"
            }),
            ("İstanbul", new Food
            {
                FoodName = "Sarıyer Böreği",
                Description = "İncecik açılmış çıtır yufkası, kuş üzümlü ve dolmalık fıstıklı kıymalı harcıyla Boğaz'ın kuzeyinden İstanbul'a yayılan meşhur börek.",
                ImageUrl = "/görseller/sariyer-boregi.jpg"
            }),

            // Ankara (5)
            ("Ankara", new Food
            {
                FoodName = "Ankara Tavası",
                Description = "Arpa şehriye pilavı üzerinde ağır ağır pişirilmiş lokum gibi kuzu etiyle hazırlanan meşhur başkent yemeği.",
                ImageUrl = "/görseller/ankara-tavasi.jpg"
            }),
            ("Ankara", new Food
            {
                FoodName = "Beypazarı Kurusu",
                Description = "Tereyağı, süt ve tarçınla yoğrulup taş fırında kıtırlaştırılan, çay saatlerinin sevilen yöresel kurabiyesi.",
                ImageUrl = "/görseller/beypazari-kurusu.jpg"
            }),
            ("Ankara", new Food
            {
                FoodName = "Aspava Soslu Döner",
                Description = "İnce lavaş içinde kaşarlı ve özel soslu yaprak dönerin bol ikramlarla sunulduğu Ankara geleneği.",
                ImageUrl = "/görseller/aspava-doner.jpg"
            }),
            ("Ankara", new Food
            {
                FoodName = "Öllüğün Körü",
                Description = "El açması eriştenin kavrulmuş kıyma, tereyağı ve cevizle harmanlanmasıyla hazırlanan geleneksel lezzet.",
                ImageUrl = "/görseller/ollugun-koru.jpg"
            }),
            ("Ankara", new Food
            {
                FoodName = "Havuç Lokumu",
                Description = "Beypazarı'nın taze havuçlarıyla hazırlanan, ceviz ve hindistan ceviziyle kaplanan yumuşak ve aromatik yöresel tatlı.",
                ImageUrl = "/görseller/havuc-lokumu.jpg"
            }),

            // İzmir (5)
            ("İzmir", new Food
            {
                FoodName = "Boyoz",
                Description = "Kat kat çıtır hamuruyla İzmir sabahlarının vazgeçilmezi; genellikle fırınlanmış yumurta ve çayla yenir.",
                ImageUrl = "/görseller/boyoz.jpg"
            }),
            ("İzmir", new Food
            {
                FoodName = "İzmir Kumrusu",
                Description = "Susamlı özel kumru ekmeği arasında ızgara sucuk, salam, erimiş tulum veya kaşar peyniriyle yapılan sıcak sandviç.",
                ImageUrl = "/görseller/izmir-kumrusu.jpg"
            }),
            ("İzmir", new Food
            {
                FoodName = "İzmir Köftesi",
                Description = "Fırında patates dilimleri, yeşil biber ve kekikli domates sosuyla pişirilen nefis ev yemeği.",
                ImageUrl = "/görseller/izmir-koftesi.jpg"
            }),
            ("İzmir", new Food
            {
                FoodName = "İzmir Bombası",
                Description = "İncecik hamur içinde sıcak ve akışkan kakaolu fındık kreması barındıran şehrin modern tatlı simgesi.",
                ImageUrl = "/görseller/izmir-bombasi.jpg"
            }),
            ("İzmir", new Food
            {
                FoodName = "Şevketi Bostan",
                Description = "Ege doğasında yetişen şevketi bostan otunun kuzu eti ve limonlu terbiye ile pişirildiği şifalı yemek.",
                ImageUrl = "/görseller/sevketi-bostan.jpg"
            }),

            // Adana (5)
            ("Adana", new Food
            {
                FoodName = "Adana Kebabı",
                Description = "Zırhla çekilmiş kuzu eti, kuyruk yağı ve acı kırmızı biberin meşe közünde pişirilmesiyle yapılan coğrafi işaretli lezzet.",
                ImageUrl = "/görseller/adana-kebabi.jpg"
            }),
            ("Adana", new Food
            {
                FoodName = "Şırdan Dolması",
                Description = "Baharatlı pirinç harcıyla doldurulup ağır ateşte pişirilen, kimyon ve pul biberle servis edilen gece lezzeti.",
                ImageUrl = "/görseller/sirdan-dolmasi.jpg"
            }),
            ("Adana", new Food
            {
                FoodName = "Bici Bici",
                Description = "Nişasta muhallebisi, rendelenmiş buz, gül suyu ve pudra şekeriyle hazırlanan serinletici yaz tatlısı.",
                ImageUrl = "/görseller/bici-bici.jpg"
            }),
            ("Adana", new Food
            {
                FoodName = "Analı Kızlı Çorba",
                Description = "İçli büyük bulgur köfteleri ile minik köftelerin nohutlu ve salçalı et suyunda buluştuğu emek dolu yemek.",
                ImageUrl = "/görseller/anali-kizli.jpg"
            }),
            ("Adana", new Food
            {
                FoodName = "Fellah Köftesi",
                Description = "Haşlanmış ince bulgur köftelerinin sarımsaklı domates sosu ve bol maydanozla harmanlandığı yöresel tabak.",
                ImageUrl = "/görseller/fellah-koftesi.jpg"
            }),

            // Şanlıurfa (5)
            ("Şanlıurfa", new Food
            {
                FoodName = "Urfa Kebabı",
                Description = "Acısız ama aroması yüksek kuzu etinin zırhta kıyılıp közlenmiş biber ve domatesle sunulduğu klasik kebap.",
                ImageUrl = "/görseller/urfa-kebabi.jpg"
            }),
            ("Şanlıurfa", new Food
            {
                FoodName = "Çiğ Köfte",
                Description = "İsot, ince bulgur ve taze baharatların uzun süre yoğrulmasıyla hazırlanan Şanlıurfa sofralarının baş tacı.",
                ImageUrl = "/görseller/cig-kofte.jpg"
            }),
            ("Şanlıurfa", new Food
            {
                FoodName = "Urfa Lahmacunu",
                Description = "Taş fırında incecik hamur üzerine bol soğanlı, isotlu ve kıymalı harçla pişirilen çıtır lezzet.",
                ImageUrl = "/görseller/urfa-lahmacun.jpg"
            }),
            ("Şanlıurfa", new Food
            {
                FoodName = "Şıllık Tatlısı",
                Description = "İnce akıtma katmanlarının arasına bol ceviz yerleştirilip sıcak şerbetle tatlandırılan geleneksel tatlı.",
                ImageUrl = "/görseller/sillik-tatlisi.jpg"
            }),
            ("Şanlıurfa", new Food
            {
                FoodName = "Tepsi Kebabı",
                Description = "Baharatlı kıyma, patlıcan ve biberlerin yuvarlak tepside odun fırınında ağır ağır pişirildiği aile yemeği.",
                ImageUrl = "/görseller/tepsi-kebabi.jpg"
            }),

            // Elazığ (5)
            ("Elazığ", new Food
            {
                FoodName = "Harput Köftesi",
                Description = "İnce bulgur, reyhan ve kıymanın elde yuvarlanıp salçalı suda pişirilmesiyle yapılan Elazığ'ın simge yemeği.",
                ImageUrl = "/görseller/harput-koftesi.jpg"
            }),
            ("Elazığ", new Food
            {
                FoodName = "Elazığ İçli Köfte",
                Description = "İnce açılmış bulgur kabuğu içinde cevizli, reyhanlı kavrulmuş kıyma harcıyla haşlanarak sunulan özel tat.",
                ImageUrl = "/görseller/elazig-icli-kofte.jpg"
            }),
            ("Elazığ", new Food
            {
                FoodName = "Sırın",
                Description = "Rulo yapılıp fırınlanan yufkaların üzerine sarımsaklı yoğurt ve kızdırılmış tereyağı gezdirilen yöresel yemek.",
                ImageUrl = "/görseller/sirin.jpg"
            }),
            ("Elazığ", new Food
            {
                FoodName = "Ağın Leblebisi",
                Description = "Ağın ilçesinde meşe külü ve kumda kavrularak hazırlanan, kendine has aromalı coğrafi işaretli atıştırmalık.",
                ImageUrl = "/görseller/agin-leblebisi.jpg"
            }),
            ("Elazığ", new Food
            {
                FoodName = "Orcik (Cevizli Sucuk)",
                Description = "İpe dizilmiş Elazığ cevizlerinin üzüm şırası ve unla hazırlanan bulamaca batırılıp kurutulduğu doğal tatlı.",
                ImageUrl = "/görseller/orcik.webp"
            })
        };

        foreach (var (cityName, food) in seedFoods)
        {
            if (cityMap.TryGetValue(cityName, out var cityId))
            {
                food.CityID = cityId;
                context.Foods.Add(food);
            }
        }

        context.SaveChanges();
    }

    private static void EnsureUsers(GeziRotamDbContext context)
    {
        if (context.Users.Any())
        {
            return;
        }

        context.Users.AddRange(
            new User
            {
                FullName = "Sistem Yöneticisi",
                Email = "admin@gezirotam.com",
                Password = "123456",
                Role = "Admin"
            },
            new User
            {
                FullName = "Örnek Gezgin",
                Email = "gezgin@gezirotam.com",
                Password = "123456",
                Role = "User"
            });

        context.SaveChanges();
    }

    private static void EnsureDatabaseObjects(GeziRotamDbContext context)
    {
        context.Database.ExecuteSqlRaw("""
            IF OBJECT_ID(N'dbo.CK_Places_EntranceFee', N'C') IS NULL
                ALTER TABLE dbo.Places ADD CONSTRAINT CK_Places_EntranceFee CHECK (EntranceFee >= 0);
            IF OBJECT_ID(N'dbo.CK_Places_Category', N'C') IS NULL
                ALTER TABLE dbo.Places ADD CONSTRAINT CK_Places_Category CHECK (Category IN (N'Tarihi', N'Müze', N'Doğa', N'Restoran'));
            IF OBJECT_ID(N'dbo.CK_Users_Role', N'C') IS NULL
                ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN (N'User', N'Admin'));
            IF OBJECT_ID(N'dbo.CK_UserRoutes_StopOrder', N'C') IS NULL
                ALTER TABLE dbo.UserRoutes ADD CONSTRAINT CK_UserRoutes_StopOrder CHECK (StopOrder >= 1);
            """);

        context.Database.ExecuteSqlRaw("""
            CREATE OR ALTER PROCEDURE dbo.sp_AddPlaceToUserRoute
                @UserID  INT,
                @PlaceID INT
            AS
            BEGIN
                SET NOCOUNT ON;
                SET XACT_ABORT ON;

                BEGIN TRY
                    BEGIN TRANSACTION;

                    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @UserID)
                        THROW 50001, N'Belirtilen kullanıcı bulunamadı.', 1;

                    IF NOT EXISTS (SELECT 1 FROM dbo.Places WHERE PlaceID = @PlaceID AND IsActive = 1)
                        THROW 50002, N'Seçilen mekan bulunamadı veya şu anda aktif değil.', 1;

                    IF EXISTS (SELECT 1 FROM dbo.UserRoutes WHERE UserID = @UserID AND PlaceID = @PlaceID)
                        THROW 50003, N'Bu mekan zaten gezi rotanızda bulunuyor.', 1;

                    DECLARE @NextOrder INT;
                    SELECT @NextOrder = ISNULL(MAX(StopOrder), 0) + 1
                    FROM dbo.UserRoutes WITH (UPDLOCK, HOLDLOCK)
                    WHERE UserID = @UserID;

                    INSERT INTO dbo.UserRoutes (UserID, PlaceID, StopOrder)
                    VALUES (@UserID, @PlaceID, @NextOrder);

                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;
                    THROW;
                END CATCH
            END
            """);

        context.Database.ExecuteSqlRaw("""
            CREATE OR ALTER PROCEDURE dbo.sp_MoveUserRouteStop
                @UserID    INT,
                @RouteID   INT,
                @Direction NVARCHAR(10)
            AS
            BEGIN
                SET NOCOUNT ON;
                SET XACT_ABORT ON;

                BEGIN TRY
                    BEGIN TRANSACTION;

                    DECLARE @CurrentOrder INT;
                    SELECT @CurrentOrder = ur.StopOrder
                    FROM dbo.UserRoutes ur
                    INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
                    WHERE ur.RouteID = @RouteID
                      AND ur.UserID  = @UserID
                      AND p.IsActive = 1;

                    IF @CurrentOrder IS NULL
                        THROW 50004, N'Taşınacak rota durağı bulunamadı.', 1;

                    DECLARE @NeighborRouteID INT = NULL;
                    DECLARE @NeighborOrder   INT = NULL;

                    IF UPPER(@Direction) = N'UP'
                    BEGIN
                        SELECT TOP 1
                            @NeighborRouteID = ur.RouteID,
                            @NeighborOrder   = ur.StopOrder
                        FROM dbo.UserRoutes ur
                        INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
                        WHERE ur.UserID = @UserID
                          AND p.IsActive = 1
                          AND ur.StopOrder < @CurrentOrder
                        ORDER BY ur.StopOrder DESC, ur.RouteID DESC;
                    END
                    ELSE IF UPPER(@Direction) = N'DOWN'
                    BEGIN
                        SELECT TOP 1
                            @NeighborRouteID = ur.RouteID,
                            @NeighborOrder   = ur.StopOrder
                        FROM dbo.UserRoutes ur
                        INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
                        WHERE ur.UserID = @UserID
                          AND p.IsActive = 1
                          AND ur.StopOrder > @CurrentOrder
                        ORDER BY ur.StopOrder ASC, ur.RouteID ASC;
                    END
                    ELSE
                    BEGIN
                        THROW 50005, N'Geçersiz yön parametresi. UP veya DOWN gönderiniz.', 1;
                    END

                    IF @NeighborRouteID IS NOT NULL
                    BEGIN
                        UPDATE dbo.UserRoutes SET StopOrder = @NeighborOrder WHERE RouteID = @RouteID;
                        UPDATE dbo.UserRoutes SET StopOrder = @CurrentOrder  WHERE RouteID = @NeighborRouteID;
                    END

                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;
                    THROW;
                END CATCH
            END
            """);

        context.Database.ExecuteSqlRaw("""
            CREATE OR ALTER TRIGGER dbo.trg_UserRoutes_AfterDelete_Reorder
            ON dbo.UserRoutes
            AFTER DELETE
            AS
            BEGIN
                SET NOCOUNT ON;

                ;WITH AffectedUsers AS (
                    SELECT DISTINCT UserID FROM deleted
                ),
                Renumbered AS (
                    SELECT
                        ur.RouteID,
                        ROW_NUMBER() OVER (PARTITION BY ur.UserID ORDER BY ur.StopOrder ASC, ur.RouteID ASC) AS NewOrder
                    FROM dbo.UserRoutes ur
                    INNER JOIN AffectedUsers au ON au.UserID = ur.UserID
                )
                UPDATE ur
                SET ur.StopOrder = r.NewOrder
                FROM dbo.UserRoutes ur
                INNER JOIN Renumbered r ON r.RouteID = ur.RouteID
                WHERE ur.StopOrder <> r.NewOrder;
            END
            """);

        context.Database.ExecuteSqlRaw("""
            CREATE OR ALTER TRIGGER dbo.trg_Places_AfterUpdate_Deactivate
            ON dbo.Places
            AFTER UPDATE
            AS
            BEGIN
                SET NOCOUNT ON;

                IF NOT UPDATE(IsActive)
                    RETURN;

                DELETE ur
                FROM dbo.UserRoutes ur
                INNER JOIN inserted i ON i.PlaceID = ur.PlaceID
                INNER JOIN deleted  d ON d.PlaceID = i.PlaceID
                WHERE d.IsActive = 1
                  AND i.IsActive = 0;
            END
            """);
    }

    private static void EnsureSampleUserRoutes(GeziRotamDbContext context)
    {
        if (context.UserRoutes.Any())
        {
            return;
        }

        var gezgin = context.Users.FirstOrDefault(u => u.Email == "gezgin@gezirotam.com");
        if (gezgin == null)
        {
            return;
        }

        string[] samplePlaceNames = ["Galata Kulesi", "Topkapı Sarayı Müzesi", "Kız Kulesi"];
        var order = 1;

        foreach (var placeName in samplePlaceNames)
        {
            var place = context.Places.FirstOrDefault(p => p.PlaceName == placeName && p.IsActive);
            if (place != null)
            {
                context.UserRoutes.Add(new UserRoute
                {
                    UserID = gezgin.UserID,
                    PlaceID = place.PlaceID,
                    StopOrder = order++
                });
            }
        }

        context.SaveChanges();
    }
}
