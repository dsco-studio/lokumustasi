# -*- coding: utf-8 -*-
"""Lokum Ustasi 1.1 magaza metinleri (7 dil) -> magaza/metinler_11.md + yayin/metin/lokum.json + yayin/play/sayfa/lokum_not.json
python3 Araclar/magaza/metin11.py [yayin_klasoru]   (1.0.0 onaylanip 1.1 derlenince kullanilacak)"""
import json, os, sys
K = os.path.dirname(os.path.abspath(__file__)) + '/../../'; Y = sys.argv[1] if len(sys.argv) > 1 else '/home/claude/yayin'
D = {}
D['tr'] = dict(app=['tr'], play=['tr-TR'], ad='Lokum Ustası: Tatlı Patlat', alt='Üçlü eşleştirme ve dekor oyunu',
 ank='patlatma,şeker,bulmaca,zeka,match 3,puzzle,dekorasyon,baklava,internetsiz,çarşı,lokumcu,şekerleme',
 kisa='Tatlıları eşleştir, tepsiyi çevir, dedenden kalan lokumcu dükkânını yeniden kur',
 tan='Yeni: Günün Tepsisi, haftalık Çevirme Şenliği ve 12 Ustalık Nişanı! Tepsiyi çevir, bütün tatlılar yön değiştirsin.',
 nt='• Günün Tepsisi: her gün tek özel tepsi, büyüyen seri ve ödül\n• Çevirme Şenliği: tepsiyi çevirdikçe haftalık ödüller\n• 12 Ustalık Nişanı\n• 5 yeni dil ve dil seçici\n• Büyük yazı ve sakin hareket seçenekleri\n• Küçük düzeltmeler ve iyileştirmeler',
 uzun='''Çarşının en eski lokumcusu kapılarını kapatalı yıllar olmuş. Tezgâh boş, tabela sökülmüş, bakır kazanlar sönmüş. Şimdi anahtar sende usta. Yanında da fesli, önlüklü, bir dakika yerinde durmayan lokum çırağın var.

Tatlıları eşleştir, yıldız kazan ve dükkânı parça parça yeniden kur.

TEPSİYİ ÇEVİR
Bu oyunda tahta sabit durmaz. Göstergeyi doldur, bakır tepsiyi sağa ya da sola çevir. Bütün tatlılar yeni yöne dökülür, sıkıştığın yer bir anda açılır.

GÜÇLÜ TATLILAR YAP
Dördünü birleştir, Oklava bütün sırayı süpürsün. Kare yap, Kaşık hedefe uçsun. L yap, Bomba patlasın. Beşini yan yana getir, Şerbet Sürahisi bir rengin hepsini toplasın.

HER GÜN, HER HAFTA YENİ BİR ŞEY
• Günün Tepsisi: her gün tek özel tepsi, büyüyen seri ve ödül
• Çevirme Şenliği: tepsiyi çevirdikçe haftalık ödüller
• 12 Ustalık Nişanı ve 30 günlük hediye takvimi

YÜZLERCE BÖLÜM
Ocakta baklava pişir, yayılan balı durdur, semaveri söndür, güvercinleri uçur. Yol boyunca önüne hep yeni bir şey çıkar.

CAN YOK, BEKLEME YOK
Kaybedince beklemezsin, istediğin kadar denersin. Her bölümde bir kez bedava geri al.

DÜKKÂNINI YENİDEN KUR
Tezgâhtan vitrine, mutfaktan avluya, sahil şubesinden saray mutfağına sekiz bölge.

• İznik çinileri, bakır tepsiler ve gerçek Türk tatlıları
• İnternet olmadan da oynanır
• Büyük yazı ve sakin hareket seçenekleri
• 7 dil

İsteğe bağlı ödüllü reklamlar ve uygulama içi satın almalar içerir.

Ocak yandı, tepsiler dizildi. Kolay gelsin usta!''')
D['en'] = dict(app=['en-US', 'en-GB'], play=['en-US'], ad='Delight Master: Sweet Match', alt='Match 3 puzzle, restore a shop',
 ank='sweets,blast,swap,turkish,bazaar,renovate,decorate,dessert,offline,baklava,istanbul,tile,lokum,spin',
 kisa='Match sweets, spin the tray and bring an old Istanbul sweet shop back to life',
 tan='New: Tray of the Day, the weekly Spin Festival and 12 Master Badges! Spin the tray and watch every sweet tumble a new way.',
 nt='• Tray of the Day: one special tray a day, with a growing streak and reward\n• Spin Festival: weekly rewards for spinning the tray\n• 12 Master Badges\n• 5 new languages and a language picker\n• Larger text and reduced motion options\n• Small fixes and improvements',
 uzun='''The oldest sweet shop in the bazaar has been closed for years. The counter is empty, the sign is gone and the copper pots are cold. Now the key is in your hand, and so is a cheerful little apprentice made of rose Turkish delight.

Match sweets, earn stars and rebuild the shop piece by piece.

SPIN THE TRAY
The board doesn't sit still in this game. Fill the gauge, then turn the copper tray left or right. Every sweet tumbles in the new direction and a stuck corner suddenly opens up.

MAKE POWERFUL SWEETS
Match four and a Rolling Pin sweeps the whole line. Make a square and a Spoon flies straight to your goal. Make an L and a Bomb goes off. Line up five and the Sherbet Jug collects a whole color.

SOMETHING NEW EVERY DAY, EVERY WEEK
• Tray of the Day: one special tray a day, with a growing streak and reward
• Spin Festival: weekly rewards for spinning the tray
• 12 Master Badges and a 30-day gift calendar

HUNDREDS OF LEVELS
Bake baklava on the stove, stop the spreading honey, cool the samovar, set the pigeons free. There is always something new down the road.

NO LIVES, NO WAITING
Lose a level and try again right away, as often as you like. Take one move back for free in every level.

RESTORE YOUR SHOP
Eight areas, from the counter to the window, from the kitchen to the courtyard, from a branch by the sea to the palace kitchen.

• Iznik tiles, copper trays and real Turkish sweets
• Playable offline
• Larger text and reduced motion options
• 7 languages

Contains optional rewarded ads and in-app purchases.

The stove is lit and the trays are ready. Time to get to work, master!''')
D['de'] = dict(app=['de-DE'], play=['de-DE'], ad='Delight Master: 3er-Puzzle', alt='Match-3 mit drehbarem Tablett',
 ank='süßigkeiten,kombinieren,tauschen,basar,laden,dekorieren,renovieren,offline,baklava,istanbul,konditor',
 kisa='Kombiniere Süßes, dreh das Tablett und baue einen alten Laden wieder auf',
 tan='Neu: Tablett des Tages, wöchentliches Dreh-Festival und 12 Meisterabzeichen! Dreh das Tablett, und alles fällt in eine neue Richtung.',
 nt='• Tablett des Tages: jeden Tag ein besonderes Tablett mit wachsender Serie\n• Dreh-Festival: wöchentliche Belohnungen fürs Drehen\n• 12 Meisterabzeichen\n• 5 neue Sprachen und Sprachauswahl\n• Größere Schrift und weniger Bewegung\n• Kleine Korrekturen und Verbesserungen',
 uzun='''Der älteste Süßwarenladen des Basars ist seit Jahren geschlossen. Die Theke ist leer, das Schild ist weg, die Kupferkessel sind kalt. Jetzt hast du den Schlüssel, und dazu einen fröhlichen kleinen Lehrling aus Rosen-Lokum.

Kombiniere Süßigkeiten, sammle Sterne und baue den Laden Stück für Stück wieder auf.

DREH DAS TABLETT
Hier steht das Spielfeld nicht still. Fülle die Anzeige und dreh das Kupfertablett nach links oder rechts. Alles fällt in die neue Richtung, und eine festgefahrene Ecke ist plötzlich frei.

MÄCHTIGE SÜSSIGKEITEN
Vier in einer Reihe: Das Nudelholz räumt die ganze Linie ab. Ein Quadrat: Der Löffel fliegt direkt zum Ziel. Ein L: Die Bombe geht hoch. Fünf in einer Reihe: Der Krug sammelt eine ganze Farbe ein.

JEDEN TAG UND JEDE WOCHE ETWAS NEUES
• Tablett des Tages mit wachsender Serie und Belohnung
• Dreh-Festival: wöchentliche Belohnungen fürs Drehen
• 12 Meisterabzeichen und ein 30-Tage-Geschenkkalender

HUNDERTE LEVEL
Backe Baklava, stoppe den Honig, kühle den Samowar, lass die Tauben frei. Unterwegs wartet immer etwas Neues.

KEINE LEBEN, KEIN WARTEN
Verloren? Versuch es sofort noch einmal, so oft du willst. In jedem Level kannst du einen Zug kostenlos zurücknehmen.

BAU DEINEN LADEN AUF
Acht Bereiche, von der Theke bis zur Palastküche.

• Iznik-Fliesen, Kupfertabletts und echte türkische Süßigkeiten
• Offline spielbar
• Größere Schrift und weniger Bewegung
• 7 Sprachen

Enthält optionale Videos mit Belohnung und In-App-Käufe.

Der Ofen brennt, die Tabletts stehen bereit. An die Arbeit, Meister!''')
D['es'] = dict(app=['es-ES', 'es-MX'], play=['es-ES', 'es-419'], ad='Delight Master: Match 3 Dulce', alt='Puzle de 3 en línea y decorar',
 ank='dulces,combinar,intercambiar,bazar,tienda,renovar,sin conexión,baklava,estambul,pastelería,postres',
 kisa='Combina dulces, gira la bandeja y devuelve la vida a una vieja tienda',
 tan='Nuevo: Bandeja del día, Fiesta del giro semanal y 12 insignias de maestro. ¡Gira la bandeja y todos los dulces caen hacia otro lado!',
 nt='• Bandeja del día: una bandeja especial diaria, con racha y premio crecientes\n• Fiesta del giro: premios semanales por girar la bandeja\n• 12 insignias de maestro\n• 5 idiomas nuevos y selector de idioma\n• Opciones de texto más grande y menos movimiento\n• Pequeñas correcciones y mejoras',
 uzun='''La tienda de dulces más antigua del bazar lleva años cerrada. El mostrador está vacío, falta el letrero y las ollas de cobre están frías. Ahora la llave es tuya, y contigo viene un alegre aprendiz hecho de delicia turca de rosa.

Combina dulces, gana estrellas y reconstruye la tienda pieza a pieza.

GIRA LA BANDEJA
Aquí el tablero no se queda quieto. Llena el indicador y gira la bandeja de cobre a la izquierda o a la derecha. Todos los dulces caen hacia el nuevo lado y se abre el rincón bloqueado.

CREA DULCES PODEROSOS
Une cuatro y el rodillo barre toda la línea. Haz un cuadrado y la cuchara vuela al objetivo. Haz una L y estalla la bomba. Une cinco y la jarra recoge un color entero.

ALGO NUEVO CADA DÍA Y CADA SEMANA
• Bandeja del día, con racha y premio crecientes
• Fiesta del giro: premios semanales por girar la bandeja
• 12 insignias de maestro y un calendario de regalos de 30 días

CIENTOS DE NIVELES
Hornea baklava, detén la miel, enfría el samovar y suelta las palomas. Siempre hay algo nuevo en el camino.

SIN VIDAS, SIN ESPERAS
¿Has perdido? Vuelve a intentarlo al momento, cuantas veces quieras. En cada nivel puedes deshacer un movimiento gratis.

RECONSTRUYE TU TIENDA
Ocho zonas, del mostrador a la cocina del palacio.

• Azulejos de Iznik, bandejas de cobre y dulces turcos de verdad
• Se juega sin conexión
• Opciones de texto más grande y menos movimiento
• 7 idiomas

Incluye anuncios opcionales con premio y compras dentro de la app.

El horno está encendido y las bandejas listas. ¡Manos a la obra!''')
D['fr'] = dict(app=['fr-FR'], play=['fr-FR'], ad='Delight Master : Match 3', alt='Alignez 3 douceurs, décorez',
 ank='sucré,bonbon,puzzle,associer,échanger,bazar,boutique,rénover,hors ligne,baklava,istanbul,pâtisserie',
 kisa='Associe des douceurs, tourne le plateau et redonne vie à une vieille boutique',
 tan='Nouveau : Plateau du jour, Fête du plateau chaque semaine et 12 insignes de maître ! Tourne le plateau et tout tombe dans un autre sens.',
 nt='• Plateau du jour : un plateau spécial par jour, une série et une récompense qui grandissent\n• Fête du plateau : des récompenses chaque semaine\n• 12 insignes de maître\n• 5 nouvelles langues et un choix de langue\n• Options texte plus grand et moins de mouvement\n• Petites corrections et améliorations',
 uzun='''La plus ancienne confiserie du bazar est fermée depuis des années. Le comptoir est vide, l'enseigne a disparu, les chaudrons de cuivre sont froids. Maintenant, la clé est à toi, avec un joyeux petit apprenti en loukoum à la rose.

Associe les douceurs, gagne des étoiles et reconstruis la boutique morceau par morceau.

TOURNE LE PLATEAU
Ici, le jeu ne reste pas immobile. Remplis la jauge, puis tourne le plateau de cuivre à gauche ou à droite. Toutes les douceurs tombent dans le nouveau sens et le coin bloqué s'ouvre d'un coup.

CRÉE DES DOUCEURS PUISSANTES
Quatre à la suite : le rouleau balaie toute la ligne. Un carré : la cuillère file vers l'objectif. Un L : la bombe explose. Cinq à la suite : la carafe ramasse toute une couleur.

DU NOUVEAU CHAQUE JOUR ET CHAQUE SEMAINE
• Plateau du jour, avec une série et une récompense qui grandissent
• Fête du plateau : des récompenses chaque semaine
• 12 insignes de maître et un calendrier de cadeaux de 30 jours

DES CENTAINES DE NIVEAUX
Cuis des baklavas, arrête le miel, refroidis le samovar, libère les pigeons. Il y a toujours du nouveau en chemin.

PAS DE VIES, PAS D'ATTENTE
Perdu ? Réessaie tout de suite, autant que tu veux. Dans chaque niveau, tu peux annuler un coup gratuitement.

RECONSTRUIS TA BOUTIQUE
Huit zones, du comptoir à la cuisine du palais.

• Céramiques d'Iznik, plateaux de cuivre et vraies douceurs turques
• Jouable hors ligne
• Options texte plus grand et moins de mouvement
• 7 langues

Contient des publicités facultatives avec récompense et des achats intégrés.

Le four est chaud, les plateaux sont prêts. Au travail, maître !''')
D['it'] = dict(app=['it'], play=['it-IT'], ad='Delight Master: Match 3 Dolce', alt='Puzzle di dolci da abbinare',
 ank='combinare,scambiare,bazar,negozio,arredare,ristrutturare,offline,baklava,istanbul,pasticceria,lokum',
 kisa='Abbina dolci, gira il vassoio e ridai vita a una vecchia bottega',
 tan='Novità: Vassoio del giorno, Festa del giro ogni settimana e 12 distintivi da maestro! Gira il vassoio e tutti i dolci cadono dall\'altra parte.',
 nt='• Vassoio del giorno: uno speciale al giorno, con serie e premio crescenti\n• Festa del giro: premi settimanali per chi gira il vassoio\n• 12 distintivi da maestro\n• 5 nuove lingue e scelta della lingua\n• Opzioni testo più grande e meno movimento\n• Piccole correzioni e miglioramenti',
 uzun='''La più antica bottega di dolci del bazar è chiusa da anni. Il bancone è vuoto, l'insegna è sparita, le pentole di rame sono fredde. Ora la chiave è tua, insieme a un allegro apprendista fatto di lokum alla rosa.

Abbina i dolci, guadagna stelle e ricostruisci la bottega pezzo dopo pezzo.

GIRA IL VASSOIO
Qui il tabellone non sta fermo. Riempi l'indicatore e gira il vassoio di rame a sinistra o a destra. Tutti i dolci cadono nella nuova direzione e l'angolo bloccato si apre di colpo.

CREA DOLCI POTENTI
Quattro in fila: il mattarello spazza tutta la linea. Un quadrato: il cucchiaio vola verso l'obiettivo. Una L: esplode la bomba. Cinque in fila: la brocca raccoglie un colore intero.

QUALCOSA DI NUOVO OGNI GIORNO E OGNI SETTIMANA
• Vassoio del giorno, con serie e premio crescenti
• Festa del giro: premi settimanali
• 12 distintivi da maestro e un calendario regali di 30 giorni

CENTINAIA DI LIVELLI
Inforna baklava, ferma il miele, raffredda il samovar, libera i piccioni. Lungo la strada c'è sempre qualcosa di nuovo.

NIENTE VITE, NIENTE ATTESE
Hai perso? Riprova subito, quante volte vuoi. In ogni livello puoi annullare una mossa gratis.

RICOSTRUISCI LA BOTTEGA
Otto zone, dal bancone alla cucina del palazzo.

• Piastrelle di Iznik, vassoi di rame e veri dolci turchi
• Si gioca offline
• Opzioni testo più grande e meno movimento
• 7 lingue

Contiene pubblicità facoltative con premio e acquisti in-app.

Il forno è acceso, i vassoi sono pronti. Al lavoro, maestro!''')
D['pt'] = dict(app=['pt-BR'], play=['pt-BR'], ad='Delight Master: Combine 3', alt='Puzzle de doces e decoração',
 ank='trocar,juntar,bazar,loja,decorar,reformar,offline,baklava,istambul,confeitaria,sobremesa,lokum,match',
 kisa='Combine doces, gire a bandeja e devolva a vida a uma antiga loja de doces',
 tan='Novidade: Bandeja do dia, Festa do giro semanal e 12 insígnias de mestre! Gire a bandeja e todos os doces caem para outro lado.',
 nt='• Bandeja do dia: uma bandeja especial por dia, com sequência e prêmio crescentes\n• Festa do giro: prêmios semanais por girar a bandeja\n• 12 insígnias de mestre\n• 5 novos idiomas e seletor de idioma\n• Opções de texto maior e menos movimento\n• Pequenas correções e melhorias',
 uzun='''A loja de doces mais antiga do bazar está fechada há anos. O balcão está vazio, a placa sumiu e os tachos de cobre estão frios. Agora a chave é sua, e com ela vem um alegre aprendiz feito de lokum de rosas.

Combine doces, ganhe estrelas e reconstrua a loja peça por peça.

GIRE A BANDEJA
Aqui o tabuleiro não fica parado. Encha o medidor e gire a bandeja de cobre para a esquerda ou para a direita. Todos os doces caem na nova direção e o canto travado se abre de repente.

CRIE DOCES PODEROSOS
Junte quatro e o rolo varre a linha inteira. Faça um quadrado e a colher voa até o objetivo. Faça um L e a bomba explode. Junte cinco e a jarra recolhe uma cor inteira.

ALGO NOVO TODO DIA E TODA SEMANA
• Bandeja do dia, com sequência e prêmio crescentes
• Festa do giro: prêmios semanais por girar a bandeja
• 12 insígnias de mestre e um calendário de presentes de 30 dias

CENTENAS DE NÍVEIS
Asse baklava, pare o mel, esfrie o samovar e solte os pombos. Sempre há algo novo pelo caminho.

SEM VIDAS, SEM ESPERA
Perdeu? Tente de novo na hora, quantas vezes quiser. Em cada nível você pode desfazer uma jogada de graça.

RECONSTRUA SUA LOJA
Oito áreas, do balcão à cozinha do palácio.

• Azulejos de Iznik, bandejas de cobre e doces turcos de verdade
• Funciona offline
• Opções de texto maior e menos movimento
• 7 idiomas

Contém anúncios opcionais com prêmio e compras no app.

O forno está aceso e as bandejas estão prontas. Mãos à obra, mestre!''')
SINIR = dict(ad=30, alt=30, ank=100, kisa=80, tan=170, uzun=4000, nt=500); kotu = False
for l, m in D.items():
    for k, n in SINIR.items():
        if len(m[k]) > n: print('UZUN', l, k, len(m[k]), n); kotu = True
    bas = (m['ad'] + ' ' + m['alt']).lower().replace(':', ' ').replace(',', ' ').split(); kel = m['ank'].split(',')
    for w in kel:
        if w in bas or kel.count(w) > 1: print('TEKRAR', l, w)
    t = ' '.join(str(v) for v in m.values()).lower(); assert not any(w in t for w in ('candy', 'crush', 'saga ')), l
    print(l, {k: len(m[k]) for k in SINIR})
if kotu: sys.exit(1)
json.dump({p: dict(ad=m['ad'], alt=m['alt'], ank=m['ank'], tan=m['tan'], ack=m['uzun'], yeni=m['nt']) for m in D.values() for p in m['app']}, open(Y + '/metin/lokum.json', 'w'), ensure_ascii=False, indent=1)
json.dump({p: m['nt'] for m in D.values() for p in m['play']}, open(Y + '/play/sayfa/lokum_not.json', 'w'), ensure_ascii=False, indent=1)
with open(K + 'magaza/metinler_11.md', 'w', encoding='utf-8') as f:
    f.write('# Lokum Ustası 1.1 — mağaza metinleri (ÜRETİLMİŞ: Araclar/magaza/metin11.py)\n')
    for l, m in D.items(): f.write(f"\n## {l}\n**Ad:** {m['ad']}\n**Alt başlık:** {m['alt']}\n**Anahtar kelimeler:** {m['ank']}\n**Kısa açıklama:** {m['kisa']}\n**Tanıtım:** {m['tan']}\n\n{m['uzun']}\n\n**Yenilikler:**\n{m['nt']}\n")
