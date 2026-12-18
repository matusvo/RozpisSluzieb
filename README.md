# Spravodlivý rozpis služieb

Aplikácia v C# (Windows Forms), ktorá vytvorí **spravodlivý rozpis služieb** pre skupinu ľudí:
doma (umývanie riadu, smeti, upratovanie), na internáte aj v práci (služby na recepcii, upratovanie
kuchynky, víkendové pohotovosti…) – všade, kde ľudia na rovnakej pozícii vedia robiť tie isté úlohy.

## Aký problém rieši

Či doma, alebo v práci, často sa riešia otázky, kto má čo urobiť a kto robí viac. Ručný rozpis je nespravodlivý:
niekto dostane stále tú najhoršiu službu, iný len tie ľahké, a keď je niekto na dovolenke,
rozpis sa rozpadne. Aplikácia:

- každej úlohe dá **náročnosť v bodoch** (1 = ľahká, 5 = ťažká), takže sa nedelí počet úloh, ale množstvo práce,
- rešpektuje **neprítomnosť** (dovolenka, choroba, služobná cesta) – kto chýba, nič nedostane a nemusí to potom dobiehať,
- **strieda** úlohy, aby jeden človek nerobil stále to isté,
- pri každom človeku ukáže, **či je to naozaj spravodlivé** (body každého a rozdiel oproti tomu, koľko by mal mať),
- rozpis sa dá **vytlačiť** (každý týždeň na jednu stranu) a zavesiť na chladničku alebo nástenku,
- všetko sa ukladá automaticky.

## Ako to používať

Appka je sprievodca v 3 krokoch. V tmavom bočnom paneli vľavo sú kroky **Ľudia**, **Práce** a **Rozpis** (s počtom ľudí a prác), na krok sa dá kliknúť. Dole v paneli je hlavné tlačidlo **Ďalej** (v kroku 3 **Tlačiť**).

1. **Ľudia** – napíš meno a stlač Enter (každý dostane farbu). Ak bude niekto chýbať,
   klikni na jeho meno, označ dni v kalendári (alebo vyplň Od a Do) a klikni na „Označené dni bude … preč“.
2. **Práce** – napíš prácu, posuvníkom nastav, aká je ťažká, zaškrtni dni a pridaj ju.
3. **Rozpis** – rozpis sa vytvorí sám ako týždenný kalendár (šípkami ◀ ▶ sa prepínajú týždne).
   Dole sú body každého (krúžok s iniciálou, pruh a počet bodov). Kliknutím na prácu v rozpise ju odfajkneš ako hotovú (vybledne a dostane zelenú fajku), ďalším kliknutím fajku zrušíš. Tlačidlo **Začať ďalší rozpis** rozpis uzavrie a body prenesie: kto urobil menej, ako mal, alebo neodfajkol svoje práce, dostane v ďalšom rozpise viac práce; kto urobil navyše, dostane menej. Ak nie je odfajknuté nič, berie sa, že sa všetko spravilo. Tlačidlo **Tlačiť** otvorí náhľad tlače, tlačidlo **Uložiť…** uloží rozpis ako obrázok (PNG, všetky týždne pod sebou) alebo tabuľku pre Excel (CSV).

Kto už má ľudí aj práce, po spustení appky ide rovno na krok 3.

**Pamäť:** appka si zapamätá posledných 10 napísaných prác a 10 mien.
- Práce: pole Práca sa dá rozbaliť šípkou – výber doplní aj body a dni, potom stačí Pridať.
- Mená: pole Meno sa dá rozbaliť šípkou – kliknutím na meno sa osoba hneď pridá. V zozname sú len mená, ktoré ešte nie sú medzi ľuďmi.

**Obmedzenie:** appka predpokladá, že každý vie robiť každú úlohu (rovnaké schopnosti / rovnaká pozícia).

## Ako funguje algoritmus (súbor `Rozpisovac.cs`)

Ideme deň po dni. Každý deň sa práca (súčet bodov dnešných úloh) rozdelí rovným dielom
medzi tých, čo sú k dispozícii – to je ich **férový podiel**. Úlohy rozdeľujeme od najťažšej.
Každú dostane ten, kto je k dispozícii a:

1. má v ten deň najmenej služieb,
2. je najviac „dlžný“ (body mínus férový podiel); kto robil túto úlohu naposledy, má prirážku 3 body,
3. robil túto úlohu najmenejkrát,
4. pri úplnej zhode podľa mena (rovnaké údaje = vždy rovnaký rozpis).

Výsledok: rozdiel medzi skutočnými bodmi a férovým podielom býva pod 1 bod.

## Ako spustiť

1. Otvoriť `RozpisSluzieb.sln` vo Visual Studiu 2022 (workload „.NET desktop development“).
2. Stlačiť **F5**.

Projekt je **Windows Forms App (.NET Framework 4.8)**, C# 7.3, bez ďalších balíčkov.
Údaje sa ukladajú do `%AppData%\RozpisSluzieb\udaje.xml` (cez `XmlSerializer`).

## Použité komponenty

| Komponent | Kde a načo |
|---|---|
| `Panel` | Tmavý bočný panel s krokmi a tri panely krokov (vždy je viditeľný len jeden); kalendár týždňa reaguje na kliknutie myšou (`MouseClick`) – odfajknutie hotovej práce |
| `Label` | Kroky v bočnom paneli (aktuálny modrý, hotový s fajkou, počet dokreslený v udalosti `Paint`) a nadpisy |
| `Button` | Pridať, Odstrániť, Ďalej / Tlačiť, Každý deň / Po – Pi / Víkend, ◀ ▶ |
| `ListBox` (vlastné kreslenie) | Zoznam ľudí s farebným krúžkom a počtom dní mimo domu (`DrawMode.OwnerDrawFixed`) |
| `ListBox` | Zoznam neprítomností vybranej osoby |
| `MonthCalendar` | Označenie obdobia, keď osoba chýba (viac dní naraz); väčšie písmo, už zapísané dni tučne (`BoldedDates`), pod ním slovom „Označené: …“ |
| `ComboBox` | Polia Meno a Práca: dá sa písať aj rozbaliť zoznam posledných 10 mien / prác |
| `TrackBar` | Posuvník náročnosti práce 1–5 bodov, vedľa slovom („ľahká“, „ťažká“…) |
| `CheckedListBox` | Dni v týždni v jednom riadku (`MultiColumn`), kedy sa práca robí |
| `DataGridView` | Zoznam pridaných prác (body ako ●●○○○ a dni) |
| `DateTimePicker` | Prvý deň rozpisu a polia Od – Do pri neprítomnosti (prepojené s kalendárom) |
| `NumericUpDown` | Na koľko týždňov je rozpis (1–12) |
| `Panel` + `Graphics` | Týždenný kalendár s farebnými rámčekmi a body každého (kreslené v udalosti `Paint`) |
| `ColorDialog` | Výber farby osoby |
| `PrintDocument` | Kreslenie rozpisu na papier – každý týždeň na jednu stranu |
| `SaveFileDialog` | Výber, kam a ako uložiť rozpis (PNG alebo CSV) |
| `PrintPreviewDialog` | Náhľad pred tlačou s tlačidlom na tlačiareň |
| `ErrorProvider` | Červený výkričník pri zle vyplnenom poli s vysvetlením |
| `ToolTip` | Nápoveda po podržaní myši |
| `MessageBox` | Potvrdenia („Naozaj odstrániť?“) a upozornenia |

Komponenty, ktoré sme na hodinách nepreberali: *(doplniť, napr. `MonthCalendar`, `TrackBar`, `ComboBox`, `CheckedListBox`, `PrintDocument`, `PrintPreviewDialog`, `ColorDialog`, `ErrorProvider`)*

## Ošetrenie vstupov

- Prázdne meno alebo názov práce, rovnaké meno dvakrát (aj s inými veľkými písmenami) → `ErrorProvider` s vysvetlením.
- Práca bez zaškrtnutého dňa sa nepridá.
- Najviac 12 ľudí, 15 prác; meno najviac 30 znakov, práca 40.
- Náročnosť (posuvník) a počet týždňov sa nedajú zadať mimo rozsahu.
- Na ďalší krok sa nedá ísť bez aspoň 2 ľudí, resp. bez aspoň 1 práce – appka povie prečo.
- Kto napíše meno alebo prácu a zabudne kliknúť Pridať, Ďalej ju pridá za neho (alebo ukáže, čo chýba).
- Pri neprítomnosti nesmie byť Do skôr ako Od a obdobie môže mať najviac rok.
- Neprítomnosť sa nedá pridať bez vybranej osoby ani tak, aby sa prekrývala s už zapísanou.
- Ak v niektorý deň nie je k dispozícii nikto, práca je v rozpise červená („nikto nie je“) a appka na to upozorní.
- Po zmene ľudí, prác alebo neprítomností sa rozpis vytvorí nanovo, aby neplatil starý.
- Odstraňovanie sa pýta „Naozaj?“, predvolené je „Nie“.
- Poškodený súbor s údajmi sa neprepíše: odloží sa bokom a appka začne nanovo.
## Štruktúra kódu

| Súbor | Čo obsahuje |
|---|---|
| `Program.cs` | Štart aplikácie, slovenské formáty dátumov |
| `Modely.cs` | Triedy `Osoba`, `Nepritomnost`, `Uloha`, `Pridelenie`, `Udaje` (aj pamäť mien a prác) a pomocné `Dni` |
| `Rozpisovac.cs` | Algoritmus spravodlivého rozdelenia |
| `Ulozisko.cs` | Ukladanie a načítanie do súboru XML |
| `Properties\AssemblyInfo.cs`, `App.config` | Údaje o programe a verzia .NET Frameworku |
| `HlavneOkno.cs` | Správanie okna: kroky sprievodcu, kontrola vstupov, kreslenie kalendára, tlač |
| `HlavneOkno.Designer.cs` | Vzhľad okna, dá sa upravovať v návrhári Visual Studia |
