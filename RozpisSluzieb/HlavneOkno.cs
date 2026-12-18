using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace RozpisSluzieb
{
    // Hlavné okno. Appka funguje ako sprievodca v 3 krokoch:
    //   1. Kto robí služby – ľudia a kedy chýbajú
    //   2. Aké práce       – úlohy, ich náročnosť a dni
    //   3. Hotový rozpis   – týždenný kalendár, spravodlivosť a tlač
    public partial class HlavneOkno : Form
    {
        // Farby appky na jednom mieste, aby boli všade rovnaké.
        private static readonly Color Modra = Color.FromArgb(37, 99, 235);
        private static readonly Color Zelena = Color.FromArgb(22, 128, 61);
        private static readonly Color Cervena = Color.FromArgb(185, 28, 28);
        private static readonly Color TmavyText = Color.FromArgb(17, 24, 39);
        private static readonly Color SivyText = Color.FromArgb(107, 114, 128);
        private static readonly Color Ciara = Color.FromArgb(229, 231, 235);

        // Svetlé farby, ktoré dostanú noví ľudia (aby bol tmavý text na nich dobre čitateľný).
        private static readonly Color[] PredvoleneFarby =
        {
            Color.FromArgb(253, 186, 116), Color.FromArgb(134, 239, 172), Color.FromArgb(147, 197, 253),
            Color.FromArgb(249, 168, 212), Color.FromArgb(253, 224, 71), Color.FromArgb(196, 181, 253),
            Color.FromArgb(94, 234, 212), Color.FromArgb(252, 165, 165)
        };

        // Náročnosť slovom pre posuvník (index = počet bodov).
        private static readonly string[] NarocnostSlovom = { "", "veľmi ľahká", "ľahká", "stredná", "ťažká", "veľmi ťažká" };

        private const int NajviacOsob = 12;
        private const int NajviacUloh = 15;
        private const int NajviacVPamati = 10; // koľko mien a prác si appka zapamätá

        // Všetky uložené údaje (ľudia, úlohy, nastavenie rozpisu).
        private Udaje data;

        // Vytvorený rozpis. null = treba ho vytvoriť (napr. lebo sa zmenili ľudia alebo práce).
        private VysledokRozpisu rozpis;

        // Na ktorom kroku sprievodcu sme (1, 2 alebo 3) a ktorý týždeň rozpisu je zobrazený (0 = prvý).
        private int krok = 1;
        private int tyzden = 0;

        // Pri tlači: ktorý týždeň sa tlačí na aktuálnu stranu.
        private int tlacTyzden;

        // Kým sa okno nastavuje, nechceme, aby zmena dátumu hneď prepočítavala rozpis.
        private bool nacitavam = true;

        public HlavneOkno()
        {
            InitializeComponent();

            clbDni.Items.AddRange(Dni.Skratky);
            tlacDokument.DefaultPageSettings.Landscape = true; // týždeň má 7 stĺpcov, na šírku je viac miesta

            NacitajData();

            // Kto už má ľudí a práce z predošlej verzie, tých si zapamätáme hneď.
            foreach (Osoba o in data.Osoby) ZapamatajMeno(o.Meno);
            foreach (Uloha u in data.Ulohy) ZapamatajUlohu(u);

            // Kalendár s novým vzhľadom Windows nevie zväčšiť písmo. Keď vznikne,
            // vypneme mu tento vzhľad (pozri VypniVzhladKalendara) – potom je veľký a čitateľný.
            calNepritomnost.HandleCreated += (s, e) => VypniVzhladKalendara();
            tipNapoveda.SetToolTip(pnlTyzden, "Klikni na prácu, keď je hotová.");

            // Rozpis predvolene začína najbližším pondelkom (alebo dnes, ak je pondelok).
            int doPondelka = (7 - Dni.Index(DateTime.Today)) % 7;
            dtpOd.Value = data.RozpisOd ?? DateTime.Today.AddDays(doPondelka);
            numTyzdne.Value = Math.Max(1, Math.Min(12, data.RozpisTyzdne));

            ObnovZoznamOsob();
            ObnovTabulkuUloh();
            nacitavam = false;

            // Kto už má ľudí aj práce, ide rovno na hotový rozpis.
            ChodNaKrok(data.Osoby.Count >= 2 && data.Ulohy.Count > 0 ? 3 : 1);
        }

        // ===============================================================
        // Sprievodca – prepínanie krokov
        // ===============================================================

        // Písmo krokov v bočnom paneli (vytvorí sa raz, aby sa nevytváralo pri každom prepnutí).
        private readonly Font pismoKroku = new Font("Segoe UI", 11F);
        private readonly Font pismoKrokuTucne = new Font("Segoe UI", 11F, FontStyle.Bold);

        // Ukáže zvolený krok: jeho panel, zvýrazní ho v bočnom paneli a nastaví hlavné tlačidlo.
        private void ChodNaKrok(int novyKrok)
        {
            krok = novyKrok;
            pnlKrok1.Visible = krok == 1;
            pnlKrok2.Visible = krok == 2;
            pnlKrok3.Visible = krok == 3;

            NastavVzhladKroku(lblKrok1, 1, "Ľudia");
            NastavVzhladKroku(lblKrok2, 2, "Práce");
            NastavVzhladKroku(lblKrok3, 3, "Rozpis");

            btnDalej.Text = krok == 3 ? "Tlačiť" : "Ďalej →";
            btnUlozit.Visible = krok == 3; // uložiť sa dá len hotový rozpis

            if (krok == 1) cmbMeno.Focus();
            if (krok == 2) cmbUloha.Focus();
            if (krok == 3)
            {
                if (rozpis == null) VytvorRozpis();
                ZobrazTyzden();
            }
        }

        // Aktuálny krok je modrý, hotové kroky majú fajku, ďalšie sú tmavšie sivé.
        private void NastavVzhladKroku(Label stitok, int cislo, string text)
        {
            bool aktualny = cislo == krok;
            stitok.BackColor = aktualny ? Modra : Color.Transparent;
            stitok.ForeColor = aktualny ? Color.White : cislo < krok ? Color.FromArgb(209, 213, 219) : Color.FromArgb(107, 114, 128);
            stitok.Font = aktualny ? pismoKrokuTucne : pismoKroku;
            stitok.Text = (cislo < krok ? "✓" : cislo.ToString()) + "   " + text;
        }

        // Vpravo v kroku Ľudia a Práce dokreslíme počet (koľko ľudí / prác už je).
        private void lblKrok_Paint(object sender, PaintEventArgs e)
        {
            if (data == null) return;
            int pocet = sender == lblKrok1 ? data.Osoby.Count : sender == lblKrok2 ? data.Ulohy.Count : -1;
            if (pocet < 0) return;

            var stitok = (Label)sender;
            string text = pocet.ToString();
            Size velkost = TextRenderer.MeasureText(text, Font);
            var bublina = new Rectangle(stitok.Width - velkost.Width - 22, (stitok.Height - 22) / 2, velkost.Width + 12, 22);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color pozadie = stitok.BackColor == Modra ? Color.FromArgb(59, 130, 246) : Color.FromArgb(55, 65, 81);
            using (var cesta = ZaoblenyObdlznik(bublina, 11))
            using (var stetec = new SolidBrush(pozadie))
            {
                e.Graphics.FillPath(stetec, cesta);
            }
            TextRenderer.DrawText(e.Graphics, text, Font, bublina, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        // Skontroluje, či sa dá ísť na daný krok. Ak nie, povie prečo a vráti false.
        private bool MozemIstNaKrok(int cielovyKrok)
        {
            if (cielovyKrok >= 2 && data.Osoby.Count < 2)
            {
                MessageBox.Show("Pridaj aspoň 2 ľudí – rozpis pre jedného človeka nemá zmysel.",
                    "Chýbajú ľudia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChodNaKrok(1);
                return false;
            }
            if (cielovyKrok >= 3 && data.Ulohy.Count == 0)
            {
                MessageBox.Show("Pridaj aspoň jednu prácu.", "Chýbajú práce",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChodNaKrok(2);
                return false;
            }
            return true;
        }

        private void btnDalej_Click(object sender, EventArgs e)
        {
            if (krok == 3)
            {
                Tlacit();
                return;
            }

            // Ak niekto napísal meno alebo prácu, ale zabudol kliknúť Pridať, pridáme to za neho.
            if (krok == 1 && cmbMeno.Text.Trim() != "" && !PridajOsobu()) return;
            if (krok == 2 && cmbUloha.Text.Trim() != "" && !PridajUlohu()) return;

            if (MozemIstNaKrok(krok + 1)) ChodNaKrok(krok + 1);
        }

        // Kliknutie na krok v bočnom paneli.

        private void lblKrok_Click(object sender, EventArgs e)
        {
            int cielovyKrok = sender == lblKrok1 ? 1 : sender == lblKrok2 ? 2 : 3;
            if (MozemIstNaKrok(cielovyKrok)) ChodNaKrok(cielovyKrok);
        }

        // ===============================================================
        // Načítanie a uloženie
        // ===============================================================

        // Načíta údaje zo súboru. Pri poškodenom súbore ho odloží a začne nanovo (program nespadne).
        private void NacitajData()
        {
            try
            {
                data = Ulozisko.Nacitaj();
            }
            // InvalidOperationException = XmlSerializer nevedel súbor prečítať (je poškodený).
            catch (Exception ex) when (ex is InvalidOperationException || ex is IOException || ex is UnauthorizedAccessException)
            {
                string kde = "(súbor sa nepodarilo odložiť)";
                try
                {
                    kde = Ulozisko.OdlozPoskodeny();
                }
                catch (Exception)
                {
                    // Ak sa nedá ani presunúť, necháme ho tak – hlavné je, že program beží ďalej.
                }
                MessageBox.Show(
                    $"Uložené údaje sa nepodarilo načítať, súbor je asi poškodený.\n\nOdložil som ho sem:\n{kde}\n\nZačínaš odznova.",
                    "Chyba pri načítaní", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                data = new Udaje();
            }
        }

        // Uloží údaje. Pri chybe (napr. plný disk) ukáže správu namiesto pádu programu.
        private void UlozData()
        {
            try
            {
                Ulozisko.Uloz(data);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Údaje sa nepodarilo uložiť:\n{ex.Message}",
                    "Chyba pri ukladaní", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Po každej zmene ľudí alebo prác: uložiť a starý rozpis zahodiť (v kroku 3 sa vytvorí nový).
        private void ZmenaUdajov()
        {
            UlozData();
            rozpis = null;
        }

        // ===============================================================
        // KROK 1: Kto robí služby
        // ===============================================================

        // Prepíše zoznam ľudí. Ak bola niektorá osoba vybraná, ostane vybraná.
        private void ObnovZoznamOsob(Osoba vybrat = null)
        {
            if (vybrat == null) vybrat = lstOsoby.SelectedItem as Osoba;
            lstOsoby.Items.Clear();
            foreach (Osoba o in data.Osoby)
            {
                lstOsoby.Items.Add(o);
            }
            if (vybrat != null && data.Osoby.Contains(vybrat))
            {
                lstOsoby.SelectedItem = vybrat;
            }
            ObnovNepritomnosti();
            ObnovPouziteMena();
            lblKrok1.Invalidate(); // prekreslí počet ľudí v bočnom paneli
        }

        // Enter v poli s menom = to isté ako tlačidlo Pridať.
        private void cmbMeno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PridajOsobu();
                e.SuppressKeyPress = true; // aby Windows nepípol
            }
        }

        private void btnPridatOsobu_Click(object sender, EventArgs e)
        {
            PridajOsobu();
        }

        // Pridá osobu z poľa Meno. Vráti false, ak je meno zlé (vtedy pri poli ukáže výkričník).
        private bool PridajOsobu()
        {
            string meno = cmbMeno.Text.Trim();
            errChyba.SetError(cmbMeno, "");

            if (meno == "")
            {
                errChyba.SetError(cmbMeno, "Napíš meno.");
                return false;
            }
            if (data.Osoby.Any(o => o.Meno.Equals(meno, StringComparison.CurrentCultureIgnoreCase)))
            {
                errChyba.SetError(cmbMeno, $"{meno} už v zozname je. Ak sú dvaja s rovnakým menom, pridaj začiatočné písmeno priezviska.");
                return false;
            }
            if (data.Osoby.Count >= NajviacOsob)
            {
                errChyba.SetError(cmbMeno, $"Najviac {NajviacOsob} ľudí.");
                return false;
            }

            // Nová osoba dostane prvú farbu, ktorú ešte nikto nemá.
            Color farba = PredvoleneFarby[data.Osoby.Count % PredvoleneFarby.Length];
            foreach (Color f in PredvoleneFarby)
            {
                if (data.Osoby.All(o => o.Farba != f.ToArgb()))
                {
                    farba = f;
                    break;
                }
            }

            var osoba = new Osoba { Meno = meno, Farba = farba.ToArgb() };
            data.Osoby.Add(osoba);
            ZapamatajMeno(meno);
            ZmenaUdajov();
            ObnovZoznamOsob(osoba);
            cmbMeno.Text = "";
            cmbMeno.Focus();
            return true;
        }

        // Vlastné kreslenie riadku zoznamu ľudí: farebný krúžok, meno a koľko dní bude preč.
        private void lstOsoby_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            bool vybrany = (e.State & DrawItemState.Selected) != 0;
            using (var pozadie = new SolidBrush(vybrany ? Color.FromArgb(219, 234, 254) : Color.White))
            {
                e.Graphics.FillRectangle(pozadie, e.Bounds);
            }

            var osoba = (Osoba)lstOsoby.Items[e.Index];
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var kruzok = new Rectangle(e.Bounds.X + 10, e.Bounds.Y + 7, e.Bounds.Height - 14, e.Bounds.Height - 14);
            using (var stetec = new SolidBrush(Color.FromArgb(osoba.Farba)))
            {
                e.Graphics.FillEllipse(stetec, kruzok);
            }

            var miestoMena = new Rectangle(kruzok.Right + 10, e.Bounds.Y, 200, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, osoba.Meno, Font, miestoMena, TmavyText,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            int dniPrec = osoba.Nepritomnosti.Sum(n => (n.Do.Date - n.Od.Date).Days + 1);
            if (dniPrec > 0)
            {
                var miestoPrec = new Rectangle(e.Bounds.Right - 130, e.Bounds.Y, 120, e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, $"preč {dniPrec} dní", Font, miestoPrec, SivyText,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
            }
        }

        private void lstOsoby_SelectedIndexChanged(object sender, EventArgs e)
        {
            errChyba.SetError(lstOsoby, "");
            ObnovNepritomnosti();
        }

        // Zoznam neprítomností vybranej osoby (vpravo).
        private void ObnovNepritomnosti()
        {
            lstNepritomnosti.Items.Clear();
            calNepritomnost.RemoveAllBoldedDates();
            if (lstOsoby.SelectedItem is Osoba osoba)
            {
                // Dni, keď už je osoba zapísaná ako preč, sú v kalendári tučné.
                foreach (Nepritomnost n in osoba.Nepritomnosti)
                {
                    for (DateTime d = n.Od.Date; d <= n.Do.Date; d = d.AddDays(1))
                    {
                        calNepritomnost.AddBoldedDate(d);
                    }
                }
                lblPrecNadpis.Text = $"Kedy {osoba.Meno} nebude k dispozícii? (nepovinné)";
                btnPridatNepritomnost.Text = $"Označené dni bude {osoba.Meno} preč";
                foreach (Nepritomnost n in osoba.Nepritomnosti.OrderBy(n => n.Od))
                {
                    lstNepritomnosti.Items.Add(n);
                }
            }
            else
            {
                lblPrecNadpis.Text = "Bude niekto preč? (nepovinné)";
                btnPridatNepritomnost.Text = "Označené dni bude preč";
            }
            calNepritomnost.UpdateBoldedDates(); // prekreslí tučné dni
            calNepritomnost_DateChanged(null, null);
        }

        // Kalendár a polia Od – Do sú prepojené. Táto premenná zabráni tomu, aby sa
        // pri zmene jedného a následnej zmene druhého volali navzájom donekonečna.
        private bool synchronizujem;

        // Označenie v kalendári -> prepíšeme polia Od a Do.
        private void calNepritomnost_DateChanged(object sender, DateRangeEventArgs e)
        {
            if (synchronizujem) return;
            synchronizujem = true;
            dtpNepOd.Value = calNepritomnost.SelectionStart.Date;
            dtpNepDo.Value = calNepritomnost.SelectionEnd.Date;
            errChyba.SetError(dtpNepDo, "");
            synchronizujem = false;
        }

        // Zmena v poli Od alebo Do -> označíme tie dni v kalendári.
        private void dtpNepritomnost_ValueChanged(object sender, EventArgs e)
        {
            if (synchronizujem) return;
            DateTime od = dtpNepOd.Value.Date;
            DateTime @do = dtpNepDo.Value.Date;
            if (@do < od)
            {
                errChyba.SetError(dtpNepDo, "Koniec nemôže byť skôr ako začiatok.");
                return;
            }
            errChyba.SetError(dtpNepDo, "");
            synchronizujem = true;
            calNepritomnost.SetSelectionRange(od, @do);
            calNepritomnost.SetDate(od); // kalendár ukáže mesiac, kde obdobie začína
            calNepritomnost.SetSelectionRange(od, @do);
            synchronizujem = false;
        }

        private void btnFarba_Click(object sender, EventArgs e)
        {
            if (!(lstOsoby.SelectedItem is Osoba osoba))
            {
                errChyba.SetError(lstOsoby, "Najprv klikni na meno v zozname.");
                return;
            }

            dlgFarba.Color = Color.FromArgb(osoba.Farba);
            if (dlgFarba.ShowDialog(this) != DialogResult.OK) return;

            osoba.Farba = dlgFarba.Color.ToArgb();
            UlozData();              // farba rozpis nemení, preto ho nezahadzujeme
            lstOsoby.Invalidate();
        }

        private void btnOdstranitOsobu_Click(object sender, EventArgs e)
        {
            if (!(lstOsoby.SelectedItem is Osoba osoba))
            {
                errChyba.SetError(lstOsoby, "Najprv klikni na meno, ktoré chceš odstrániť.");
                return;
            }

            DialogResult odpoved = MessageBox.Show($"Naozaj odstrániť osobu {osoba.Meno}?", "Odstrániť",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (odpoved != DialogResult.Yes) return;

            data.Osoby.Remove(osoba);
            ZmenaUdajov();
            ObnovZoznamOsob();
        }

        private void btnPridatNepritomnost_Click(object sender, EventArgs e)
        {
            if (!(lstOsoby.SelectedItem is Osoba osoba))
            {
                errChyba.SetError(lstOsoby, "Najprv klikni na meno toho, kto bude chýbať.");
                return;
            }

            // Berieme polia Od a Do (kalendár ich vypĺňa sám, takže platí oboje).
            DateTime od = dtpNepOd.Value.Date;
            DateTime @do = dtpNepDo.Value.Date;
            if (@do < od)
            {
                errChyba.SetError(dtpNepDo, "Koniec nemôže byť skôr ako začiatok.");
                return;
            }
            if ((@do - od).Days >= 366)
            {
                errChyba.SetError(dtpNepDo, "Najviac jeden rok naraz.");
                return;
            }

            // Nové obdobie sa nesmie prekrývať s už zapísaným (inak by sa dni rátali dvakrát).
            Nepritomnost prekryv = osoba.Nepritomnosti.FirstOrDefault(n => od <= n.Do.Date && @do >= n.Od.Date);
            if (prekryv != null)
            {
                MessageBox.Show($"Tieto dni sa prekrývajú s už zapísanými: {prekryv}.\nNajprv ich zruš alebo vyber iné dni.",
                    "Prekrývajúce sa dni", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            osoba.Nepritomnosti.Add(new Nepritomnost { Od = od, Do = @do });
            ZmenaUdajov();
            ObnovNepritomnosti();
            lstOsoby.Invalidate(); // aktualizuje "preč X dní"
        }

        private void btnOdstranitNepritomnost_Click(object sender, EventArgs e)
        {
            if (!(lstOsoby.SelectedItem is Osoba osoba) || !(lstNepritomnosti.SelectedItem is Nepritomnost n))
            {
                MessageBox.Show("Klikni na dni v zozname, ktoré chceš zrušiť.",
                    "Nič nie je označené", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            osoba.Nepritomnosti.Remove(n);
            ZmenaUdajov();
            ObnovNepritomnosti();
            lstOsoby.Invalidate();
        }

        // ===============================================================
        // KROK 2: Aké práce treba robiť
        // ===============================================================

        // Keď používateľ opraví pole, zmizne pri ňom červený výkričník.
        private void vstup_Zmeneny(object sender, EventArgs e)
        {
            errChyba.SetError((Control)sender, "");
        }

        private void clbDni_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            errChyba.SetError(clbDni, "");
        }

        // Posuvník náročnosti: vedľa neho ukážeme slovom, aká je práca ťažká.
        private void trkNarocnost_ValueChanged(object sender, EventArgs e)
        {
            int body = trkNarocnost.Value;
            lblNarocnostSlovom.Text = $"{NarocnostSlovom[body]} ({body} {(body == 1 ? "bod" : body < 5 ? "body" : "bodov")})";
        }

        // Rýchle tlačidlá na zaškrtnutie dní.
        private void btnKazdyDen_Click(object sender, EventArgs e) => ZaskrtniDni(0, 1, 2, 3, 4, 5, 6);
        private void btnPracovneDni_Click(object sender, EventArgs e) => ZaskrtniDni(0, 1, 2, 3, 4);
        private void btnVikend_Click(object sender, EventArgs e) => ZaskrtniDni(5, 6);

        // Zaškrtne len zadané dni (0 = pondelok ... 6 = nedeľa), ostatné odškrtne.
        private void ZaskrtniDni(params int[] dni)
        {
            for (int i = 0; i < clbDni.Items.Count; i++)
            {
                clbDni.SetItemChecked(i, dni.Contains(i));
            }
        }

        private void btnPridatUlohu_Click(object sender, EventArgs e)
        {
            PridajUlohu();
        }

        // Pridá prácu z formulára. Vráti false, ak niečo chýba (pri poli ukáže výkričník).
        private bool PridajUlohu()
        {
            errChyba.SetError(cmbUloha, "");
            errChyba.SetError(clbDni, "");
            string nazov = cmbUloha.Text.Trim();
            bool vsetkoOk = true;

            if (nazov == "")
            {
                errChyba.SetError(cmbUloha, "Napíš, aká je to práca.");
                vsetkoOk = false;
            }
            else if (data.Ulohy.Any(u => u.Nazov.Equals(nazov, StringComparison.CurrentCultureIgnoreCase)))
            {
                errChyba.SetError(cmbUloha, "Táto práca už v zozname je.");
                vsetkoOk = false;
            }
            else if (data.Ulohy.Count >= NajviacUloh)
            {
                errChyba.SetError(cmbUloha, $"Najviac {NajviacUloh} prác.");
                vsetkoOk = false;
            }

            if (clbDni.CheckedIndices.Count == 0)
            {
                errChyba.SetError(clbDni, "Zaškrtni aspoň jeden deň, kedy sa práca robí.");
                vsetkoOk = false;
            }

            if (!vsetkoOk) return false;

            var uloha = new Uloha
            {
                Nazov = nazov,
                Narocnost = trkNarocnost.Value,
                Dni = clbDni.CheckedIndices.Cast<int>().ToList()
            };
            data.Ulohy.Add(uloha);
            ZapamatajUlohu(uloha);
            ZmenaUdajov();
            ObnovTabulkuUloh();

            // Vyčistíme formulár na ďalšiu prácu.
            cmbUloha.Text = "";
            ZaskrtniDni();
            trkNarocnost.Value = 2;
            errChyba.SetError(clbDni, "");
            cmbUloha.Focus();
            return true;
        }

        // Prepíše tabuľku prác.
        private void ObnovTabulkuUloh()
        {
            dgvUlohy.Rows.Clear();
            foreach (Uloha u in data.Ulohy)
            {
                // Body ako bodky: ●●●○○ = 3 z 5.
                string bodky = new string('●', u.Narocnost) + new string('○', 5 - u.Narocnost);
                int index = dgvUlohy.Rows.Add(u.Nazov, bodky, PopisDni(u.Dni));
                dgvUlohy.Rows[index].Tag = u; // schováme si prácu, aby sme ju vedeli odstrániť
            }
            dgvUlohy.ClearSelection();
            ObnovPouziteUlohy();
            lblKrok2.Invalidate(); // prekreslí počet prác v bočnom paneli
        }

        // Z čísel dní urobí čitateľný text: "každý deň", "Po – Pi", "víkend" alebo "Po, St, Pi".
        private static string PopisDni(List<int> dni)
        {
            if (dni.Count == 7) return "každý deň";
            if (dni.Count == 5 && dni.All(d => d <= 4)) return "Po – Pi";
            if (dni.Count == 2 && dni.Contains(5) && dni.Contains(6)) return "víkend";
            return string.Join(", ", dni.OrderBy(d => d).Select(d => Dni.Skratky[d]));
        }

        private void btnOdstranitUlohu_Click(object sender, EventArgs e)
        {
            if (dgvUlohy.SelectedRows.Count == 0)
            {
                MessageBox.Show("Klikni v zozname na prácu, ktorú chceš odstrániť.",
                    "Nič nie je označené", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var uloha = (Uloha)dgvUlohy.SelectedRows[0].Tag;
            DialogResult odpoved = MessageBox.Show($"Naozaj odstrániť prácu {uloha.Nazov}?", "Odstrániť",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (odpoved != DialogResult.Yes) return;

            data.Ulohy.Remove(uloha);
            ZmenaUdajov();
            ObnovTabulkuUloh();
        }

        // ===============================================================
        // Pamäť mien a prác – čo raz niekto napísal, nabudúce sa vyberie zo zoznamu
        // ===============================================================

        // Zapíše meno do pamäte. Ak tam už je, presunie ho na koniec (= najnovšie).
        private void ZapamatajMeno(string meno)
        {
            data.PouziteMena.RemoveAll(m => m.Equals(meno, StringComparison.CurrentCultureIgnoreCase));
            data.PouziteMena.Add(meno);
            // Pamätáme si najviac 10 – najstaršie meno sa zabudne.
            while (data.PouziteMena.Count > NajviacVPamati) data.PouziteMena.RemoveAt(0);
        }

        // Zapíše prácu do pamäte. Ak tam už je, prepíše jej body a dni na posledné použité.
        private void ZapamatajUlohu(Uloha uloha)
        {
            data.PouziteUlohy.RemoveAll(u => u.Nazov.Equals(uloha.Nazov, StringComparison.CurrentCultureIgnoreCase));
            // Ukladáme kópiu, aby zmena alebo odstránenie práce v zozname nezmenila pamäť.
            data.PouziteUlohy.Add(new Uloha { Nazov = uloha.Nazov, Narocnost = uloha.Narocnost, Dni = uloha.Dni.ToList() });
            // Pamätáme si najviac 10 – najstaršia (prvá v zozname) sa zabudne.
            while (data.PouziteUlohy.Count > NajviacVPamati) data.PouziteUlohy.RemoveAt(0);
        }

        // Výber práce z rozbaľovacieho zoznamu: doplníme jej zapamätané body a dni.
        // Pridá sa až tlačidlom, takže sa dajú ešte zmeniť.
        private void cmbUloha_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string nazov = cmbUloha.SelectedItem as string;
            Uloha zapamatana = data.PouziteUlohy.FirstOrDefault(u => u.Nazov == nazov);
            if (zapamatana == null) return;
            trkNarocnost.Value = Math.Max(1, Math.Min(5, zapamatana.Narocnost));
            ZaskrtniDni(zapamatana.Dni.ToArray());
        }

        // Naplní rozbaľovací zoznam v poli Meno – zapamätané mená, ktoré ešte nie sú v zozname ľudí (najnovšie navrchu).
        private void ObnovPouziteMena()
        {
            string napisane = cmbMeno.Text;
            cmbMeno.Items.Clear();
            for (int i = data.PouziteMena.Count - 1; i >= 0; i--)
            {
                string meno = data.PouziteMena[i];
                if (!data.Osoby.Any(o => o.Meno.Equals(meno, StringComparison.CurrentCultureIgnoreCase)))
                {
                    cmbMeno.Items.Add(meno);
                }
            }
            cmbMeno.Text = napisane; // čo bolo rozpísané, ostane
        }

        // Keď sa v rozbalenom zozname klikne na meno, hneď sa pridá (netreba nič písať ani stláčať).
        // BeginInvoke = pridá sa až po úplnom zatvorení zoznamu, inak by ComboBox prepísal text.
        private void cmbMeno_DropDownClosed(object sender, EventArgs e)
        {
            if (cmbMeno.SelectedIndex >= 0)
            {
                BeginInvoke(new Action(() =>
                {
                    // Ak meno medzitým pridal už Enter, pole je prázdne a nerobíme nič.
                    if (cmbMeno.Text.Trim() != "") PridajOsobu();
                }));
            }
        }
        // Naplní rozbaľovací zoznam v poli Práca zapamätanými prácami (najnovšia navrchu).
        private void ObnovPouziteUlohy()
        {
            string napisane = cmbUloha.Text;
            cmbUloha.Items.Clear();
            for (int i = data.PouziteUlohy.Count - 1; i >= 0; i--)
            {
                cmbUloha.Items.Add(data.PouziteUlohy[i].Nazov);
            }
            cmbUloha.Text = napisane; // čo bolo rozpísané, ostane
        }

        // ===============================================================
        // Väčší kalendár
        // ===============================================================

        // Funkcia z Windows, ktorá ovládaciemu prvku nastaví vzhľad (tému).
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr okno, string aplikacia, string zoznam);

        // Prázdny vzhľad = klasický kalendár, ktorý sa riadi písmom. Potom znova nastavíme písmo,
        // aby si kalendár prepočítal svoju veľkosť.
        private void VypniVzhladKalendara()
        {
            SetWindowTheme(calNepritomnost.Handle, "", "");
            Font pismo = calNepritomnost.Font;
            calNepritomnost.Font = new Font(pismo.FontFamily, pismo.Size + 0.01f);
            calNepritomnost.Font = pismo;
        }

        // ===============================================================
        // KROK 3: Hotový rozpis
        // ===============================================================

        // Spustí algoritmus (Rozpisovac) a uloží, od kedy a na koľko týždňov rozpis je.
        private void VytvorRozpis()
        {
            data.RozpisOd = dtpOd.Value.Date;
            data.RozpisTyzdne = (int)numTyzdne.Value;
            UlozData();
            rozpis = Rozpisovac.Vytvor(data.Osoby, data.Ulohy, data.RozpisOd.Value, data.RozpisTyzdne);
            tyzden = 0;
        }

        // Zmena začiatku alebo počtu týždňov: rozpis sa hneď vytvorí nanovo.
        private void nastavenieRozpisu_Zmenene(object sender, EventArgs e)
        {
            if (nacitavam || krok != 3) return;
            VytvorRozpis();
            ZobrazTyzden();
        }

        private void btnPredTyzden_Click(object sender, EventArgs e)
        {
            if (tyzden > 0) tyzden--;
            ZobrazTyzden();
        }

        private void btnDalTyzden_Click(object sender, EventArgs e)
        {
            if (tyzden < data.RozpisTyzdne - 1) tyzden++;
            ZobrazTyzden();
        }

        // Nastaví nadpis týždňa, šípky a prekreslí kalendár aj body.
        private void ZobrazTyzden()
        {
            DateTime zaciatok = data.RozpisOd.Value.AddDays(tyzden * 7);
            lblTyzden.Text = $"{zaciatok:d. M.} – {zaciatok.AddDays(6):d. M. yyyy}";
            tipNapoveda.SetToolTip(lblTyzden, $"{tyzden + 1}. týždeň z {data.RozpisTyzdne}");
            btnPredTyzden.Enabled = tyzden > 0;
            btnDalTyzden.Enabled = tyzden < data.RozpisTyzdne - 1;
            pnlTyzden.Invalidate();
            pnlFerovost.Invalidate();

            if (rozpis.Neobsadene > 0)
            {
                lblFerovostNadpis.Text = $"Pozor: {rozpis.Neobsadene} prác nemá kto robiť (všetci chýbajú)";
                lblFerovostNadpis.ForeColor = Cervena;
            }
            else
            {
                // Ak sa prenášajú body z minula, povieme to – inak by čísla nesedeli s počtom prác.
                lblFerovostNadpis.Text = data.Osoby.Any(o => o.Zostatok != 0)
                    ? "Body za celý rozpis (započítané aj body z minulého rozpisu)"
                    : "Body za celý rozpis";
                lblFerovostNadpis.ForeColor = SivyText;
            }
        }

        // Pri zmene veľkosti okna treba panely prekresliť.
        private void panel_Resize(object sender, EventArgs e)
        {
            ((Control)sender).Invalidate();
        }

        // Kde na obrazovke je ktorý rámček práce – podľa toho zistíme, na čo používateľ klikol.
        private readonly List<(RectangleF Miesto, Pridelenie Prace)> ramcekyNaObrazovke = new List<(RectangleF, Pridelenie)>();

        private void pnlTyzden_Paint(object sender, PaintEventArgs e)
        {
            if (rozpis == null) return;
            DateTime zaciatok = data.RozpisOd.Value.AddDays(tyzden * 7);
            ramcekyNaObrazovke.Clear();
            KresliTyzden(e.Graphics, pnlTyzden.ClientRectangle, zaciatok, ramcekyNaObrazovke);
        }

        // ---------------------------------------------------------------
        // Odfajknutie hotovej práce: klik na rámček práce ju označí ako hotovú, ďalší klik značku zruší.
        // ---------------------------------------------------------------

        // Je táto služba odfajknutá ako hotová?
        private bool JeHotove(Pridelenie p)
        {
            return data.Hotove.Any(h => h.Datum == p.Datum && h.Uloha == p.Uloha.Nazov);
        }

        // Vráti službu, ktorej rámček je na danom mieste panela (alebo null, ak tam nič nie je).
        private Pridelenie PraceNaMieste(Point bod)
        {
            foreach (var r in ramcekyNaObrazovke)
            {
                if (r.Miesto.Contains(bod)) return r.Prace;
            }
            return null;
        }

        private void pnlTyzden_MouseClick(object sender, MouseEventArgs e)
        {
            Pridelenie p = PraceNaMieste(e.Location);
            if (p == null || p.Osoba == null) return; // klik vedľa alebo na prácu, ktorú nemá kto robiť

            Hotovo zaznam = data.Hotove.FirstOrDefault(h => h.Datum == p.Datum && h.Uloha == p.Uloha.Nazov);
            if (zaznam == null)
            {
                data.Hotove.Add(new Hotovo { Datum = p.Datum, Uloha = p.Uloha.Nazov });
            }
            else
            {
                data.Hotove.Remove(zaznam);
            }
            UlozData(); // rozpis sa tým nemení, len sa prekreslí
            pnlTyzden.Invalidate();
        }

        // Nad rámčekom práce sa kurzor zmení na ruku – je vidieť, že sa naň dá kliknúť.
        private void pnlTyzden_MouseMove(object sender, MouseEventArgs e)
        {
            Pridelenie p = PraceNaMieste(e.Location);
            pnlTyzden.Cursor = p != null && p.Osoba != null ? Cursors.Hand : Cursors.Default;
        }

        // ---------------------------------------------------------------
        // Ďalší rozpis: kto urobil menej (alebo neodfajkol svoje práce), dostane nabudúce viac.
        // ---------------------------------------------------------------
        private void btnDalsiRozpis_Click(object sender, EventArgs e)
        {
            if (rozpis == null) return;
            DateTime koniec = data.RozpisOd.Value.AddDays(data.RozpisTyzdne * 7 - 1);
            DateTime novyZaciatok = koniec.AddDays(1);

            // Ak nikto nič neodfajkol, berieme, že sa všetko spravilo (rodina fajky nepoužíva).
            bool pouzivajuFajky = rozpis.Pridelenia.Any(p => p.Osoba != null && JeHotove(p));

            // Nový zostatok = koľko kto urobil navyše oproti férovému podielu.
            // Neodfajknuté práce sa rátajú ako nespravené, teda ich body sa odpočítajú.
            var novyZostatok = new Dictionary<Osoba, double>();
            var text = new StringBuilder();
            foreach (Osoba o in data.Osoby)
            {
                double nespravene = pouzivajuFajky
                    ? rozpis.Pridelenia.Where(p => p.Osoba == o && !JeHotove(p)).Sum(p => p.Uloha.Narocnost)
                    : 0;
                double zostatok = Math.Round(rozpis.Body[o] - rozpis.FerovyPodiel[o] - nespravene);
                novyZostatok[o] = zostatok;

                string slovom = zostatok > 0 ? $"+{zostatok:0} b, nabudúce menej práce"
                              : zostatok < 0 ? $"{zostatok:0} b, nabudúce viac práce"
                              : "0 b, rovnako";
                text.AppendLine($"{o.Meno}: {slovom}");
            }

            string uvod = $"Rozpis sa uzavrie a začne ďalší od {novyZaciatok:d. M. yyyy}.\n";
            if (koniec >= DateTime.Today) uvod += $"Pozor: tento rozpis ešte neskončil (končí {koniec:d. M.}).\n";
            uvod += pouzivajuFajky
                ? "Neodfajknuté práce sa rátajú ako nespravené.\n"
                : "Nič nie je odfajknuté, berie sa, že sa všetko spravilo.\n";

            DialogResult odpoved = MessageBox.Show($"{uvod}\nDo ďalšieho rozpisu sa prenesie:\n{text}\nPokračovať?",
                "Ďalší rozpis", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (odpoved != DialogResult.Yes) return;

            foreach (Osoba o in data.Osoby)
            {
                o.Zostatok = novyZostatok[o];
            }
            data.Hotove.RemoveAll(h => h.Datum < novyZaciatok); // staré fajky už netreba

            // Posunutie začiatku vytvorí nový rozpis (udalosť nastavenieRozpisu_Zmenene).
            dtpOd.Value = novyZaciatok;
            VytvorRozpis();
            ZobrazTyzden();
        }

        // Nakreslí jeden týždeň ako kalendár: 7 stĺpcov (Po – Ne), v každom farebné rámčeky prác.
        // Rovnaká metóda kreslí na obrazovku aj na papier pri tlači.
        // Ak dostane zoznam ramcekyNaKlik, zapíše doň, kde je ktorý rámček (len pre obrazovku).
        private void KresliTyzden(Graphics g, Rectangle plocha, DateTime zaciatok,
                                  List<(RectangleF, Pridelenie)> ramcekyNaKlik = null)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            const int vyskaHlavicky = 44;
            float sirkaDna = plocha.Width / 7f;

            using (var tucne = new Font(Font, FontStyle.Bold))
            using (var male = new Font(Font.FontFamily, Font.Size - 1))
            using (var peroCiary = new Pen(Ciara))
            {
                // Koľko prác je najviac v jeden deň – podľa toho sa určí výška rámčekov.
                int najviacPrac = 1;
                for (int d = 0; d < 7; d++)
                {
                    najviacPrac = Math.Max(najviacPrac, rozpis.Pridelenia.Count(p => p.Datum == zaciatok.AddDays(d)));
                }
                float miestoNaPrace = plocha.Height - vyskaHlavicky - 28;
                float vyskaRamceka = Math.Min(46, miestoNaPrace / najviacPrac - 6);

                for (int d = 0; d < 7; d++)
                {
                    DateTime den = zaciatok.AddDays(d);
                    float x = plocha.X + d * sirkaDna;

                    // Hlavička dňa: sivý text; dnešok je v modrej bubline.
                    var hlavicka = new RectangleF(x, plocha.Y, sirkaDna, vyskaHlavicky);
                    bool dnes = den == DateTime.Today;
                    if (dnes)
                    {
                        var bublina = new RectangleF(x + 8, plocha.Y + 8, sirkaDna - 16, vyskaHlavicky - 16);
                        using (var cesta = ZaoblenyObdlznik(bublina, bublina.Height / 2))
                        using (var pozadie = new SolidBrush(Modra))
                        {
                            g.FillPath(pozadie, cesta);
                        }
                    }
                    Pis(g, $"{Dni.Nazvy[d]}  {den:d. M.}", tucne, hlavicka, dnes ? Color.White : SivyText,
                        StringAlignment.Center, StringAlignment.Center);

                    // Zvislá čiara medzi dňami.
                    if (d > 0) g.DrawLine(peroCiary, x, plocha.Y + vyskaHlavicky, x, plocha.Bottom);

                    // Rámčeky prác v tomto dni (v poradí, ako sú práce v zozname).
                    float y = plocha.Y + vyskaHlavicky + 6;
                    foreach (Uloha uloha in data.Ulohy)
                    {
                        Pridelenie p = rozpis.Pridelenia.FirstOrDefault(x2 => x2.Datum == den && x2.Uloha == uloha);
                        if (p == null) continue; // táto práca sa v ten deň nerobí

                        var ramcek = new RectangleF(x + 5, y, sirkaDna - 10, vyskaRamceka);
                        Color farba = p.Osoba == null ? Color.FromArgb(254, 226, 226) : Color.FromArgb(p.Osoba.Farba);
                        bool hotove = p.Osoba != null && JeHotove(p);
                        using (var cesta = ZaoblenyObdlznik(ramcek, 6))
                        using (var stetec = new SolidBrush(farba))
                        {
                            g.FillPath(stetec, cesta);
                            if (hotove)
                            {
                                // Hotová práca je vybledlá – cez farbu dáme polopriehľadnú bielu.
                                using (var biela = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
                                {
                                    g.FillPath(biela, cesta);
                                }
                            }
                        }
                        ramcekyNaKlik?.Add((ramcek, p));

                        // Hotová práca má vpravo zelený krúžok s fajkou.
                        float miestoNaFajku = 0;
                        if (hotove)
                        {
                            const float priemer = 20;
                            var kruzok = new RectangleF(ramcek.Right - priemer - 6, ramcek.Y + (ramcek.Height - priemer) / 2, priemer, priemer);
                            using (var zelena = new SolidBrush(Zelena))
                            {
                                g.FillEllipse(zelena, kruzok);
                            }
                            Pis(g, "✓", tucne, kruzok, Color.White, StringAlignment.Center, StringAlignment.Center);
                            miestoNaFajku = priemer + 6;
                        }

                        // Hore názov práce, pod ním meno (alebo "nikto nie je" načerveno).
                        var horna = new RectangleF(ramcek.X + 6, ramcek.Y + 2, ramcek.Width - 10 - miestoNaFajku, ramcek.Height / 2);
                        var dolna = new RectangleF(ramcek.X + 6, ramcek.Y + ramcek.Height / 2 - 1, ramcek.Width - 10 - miestoNaFajku, ramcek.Height / 2);
                        Pis(g, uloha.Nazov, male, horna, hotove ? SivyText : Color.FromArgb(55, 65, 81), StringAlignment.Near, StringAlignment.Far);
                        Pis(g, p.Osoba == null ? "nikto nie je" : p.Osoba.Meno, tucne, dolna,
                            p.Osoba == null ? Cervena : hotove ? SivyText : TmavyText, StringAlignment.Near, StringAlignment.Near);

                        y += vyskaRamceka + 6;
                    }

                    // Dole kto je v ten deň preč.
                    string prec = string.Join(", ", data.Osoby.Where(o => !o.JePritomna(den)).Select(o => o.Meno));
                    if (prec != "")
                    {
                        var miesto = new RectangleF(x + 4, plocha.Bottom - 24, sirkaDna - 8, 22);
                        Pis(g, "preč: " + prec, male, miesto, SivyText, StringAlignment.Center, StringAlignment.Center);
                    }
                }

                // Tenká čiara pod hlavičkami dní.
                g.DrawLine(peroCiary, plocha.X, plocha.Y + vyskaHlavicky, plocha.Right, plocha.Y + vyskaHlavicky);
            }
        }

        // Napíše text do obdĺžnika na jeden riadok; čo sa nezmestí, skončí tromi bodkami.
        // Používame DrawString, lebo funguje rovnako na obrazovke aj na tlačiarni.
        private static void Pis(Graphics g, string text, Font pismo, RectangleF miesto, Color farba,
                                StringAlignment vodorovne, StringAlignment zvislo)
        {
            using (var format = new StringFormat(StringFormatFlags.NoWrap))
            using (var stetec = new SolidBrush(farba))
            {
                format.Alignment = vodorovne;
                format.LineAlignment = zvislo;
                format.Trimming = StringTrimming.EllipsisCharacter;
                g.DrawString(text, pismo, stetec, miesto, format);
            }
        }

        // Obdĺžnik so zaoblenými rohmi (Windows Forms ho nemá, poskladáme ho zo štyroch oblúkov).
        private static GraphicsPath ZaoblenyObdlznik(RectangleF r, float polomer)
        {
            float d = polomer * 2;
            var cesta = new GraphicsPath();
            cesta.AddArc(r.X, r.Y, d, d, 180, 90);
            cesta.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            cesta.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            cesta.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            cesta.CloseFigure();
            return cesta;
        }

        // Body každého človeka: farebný krúžok, meno, pruh a slovné hodnotenie.
        private void pnlFerovost_Paint(object sender, PaintEventArgs e)
        {
            if (rozpis == null || data.Osoby.Count == 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Ľudí poukladáme do stĺpcov po 4 vedľa seba.
            int vStlpci = 4;
            float sirka = pnlFerovost.ClientSize.Width / (float)vStlpci;
            const int vyskaRiadku = 26;
            double najviac = Math.Max(1, data.Osoby.Max(o => rozpis.Body[o]));

            using (var tucne = new Font(Font, FontStyle.Bold))
            using (var male = new Font(Font.FontFamily, Font.Size - 1))
            {
                for (int i = 0; i < data.Osoby.Count; i++)
                {
                    Osoba o = data.Osoby[i];
                    float x = (i % vStlpci) * sirka;
                    float y = (i / vStlpci) * vyskaRiadku + 2;

                    using (var stetec = new SolidBrush(Color.FromArgb(o.Farba)))
                    {
                        g.FillEllipse(stetec, x, y + 1, 22, 22);
                    }
                    // Do krúžku prvé písmeno mena.
                    TextRenderer.DrawText(g, o.Meno.Substring(0, 1).ToUpper(), male, new Rectangle((int)x, (int)y + 1, 22, 22),
                        TmavyText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, o.Meno, tucne, new Rectangle((int)x + 28, (int)y, 74, 24), TmavyText,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                    // Pruh: čím dlhší, tým viac bodov práce.
                    float sirkaPruhu = 60 * (float)(rozpis.Body[o] / najviac);
                    using (var stetec = new SolidBrush(Color.FromArgb(o.Farba)))
                    {
                        g.FillRectangle(stetec, x + 102, y + 7, sirkaPruhu, 10);
                    }

                    // Rozdiel oproti spravodlivému podielu (koľko by mal mať podľa dní, keď je k dispozícii).
                    double rozdiel = rozpis.Body[o] - rozpis.FerovyPodiel[o];
                    string text = $"{rozpis.Body[o]:0} b";
                    Color farbaTextu = SivyText;
                    if (Math.Abs(rozdiel) < 2) { text += " ✓"; farbaTextu = Zelena; }
                    else if (rozdiel > 0) text += $" (+{rozdiel:0})";
                    else text += $" ({rozdiel:0})";
                    TextRenderer.DrawText(g, text, male, new Rectangle((int)x + 166, (int)y, (int)sirka - 170, 24), farbaTextu,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }

        // ===============================================================
        // Uloženie rozpisu do súboru – obrázok (PNG) alebo tabuľka pre Excel (CSV)
        // ===============================================================

        private void btnUlozit_Click(object sender, EventArgs e)
        {
            if (rozpis == null) return;
            dlgUlozit.FileName = $"rozpis-sluzieb-{data.RozpisOd.Value:yyyy-MM-dd}";
            if (dlgUlozit.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                // Podľa prípony súboru vyberieme, ako uložiť.
                if (Path.GetExtension(dlgUlozit.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    UlozTabulku(dlgUlozit.FileName);
                }
                else
                {
                    UlozObrazok(dlgUlozit.FileName);
                }
                MessageBox.Show($"Rozpis je uložený:\n{dlgUlozit.FileName}", "Uložené",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Runtime.InteropServices.ExternalException)
            {
                // Napr. súbor je otvorený v inom programe alebo do priečinka sa nedá zapisovať.
                MessageBox.Show($"Rozpis sa nepodarilo uložiť:\n{ex.Message}", "Chyba pri ukladaní",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Obrázok: všetky týždne pod sebou, každý nakreslený rovnako ako na obrazovke.
        private void UlozObrazok(string cesta)
        {
            const int sirka = 1400, vyskaNadpisu = 50, vyskaTyzdna = 420, medzera = 30;
            int vyska = data.RozpisTyzdne * (vyskaNadpisu + vyskaTyzdna + medzera) + medzera;

            using (var obrazok = new Bitmap(sirka, vyska))
            using (Graphics g = Graphics.FromImage(obrazok))
            using (var nadpis = new Font("Segoe UI", 16, FontStyle.Bold))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                int y = medzera;
                for (int t = 0; t < data.RozpisTyzdne; t++)
                {
                    DateTime zaciatok = data.RozpisOd.Value.AddDays(t * 7);
                    Pis(g, $"Rozpis služieb  {zaciatok:d. M.} – {zaciatok.AddDays(6):d. M. yyyy}", nadpis,
                        new RectangleF(30, y, sirka - 60, vyskaNadpisu), TmavyText, StringAlignment.Near, StringAlignment.Center);
                    KresliTyzden(g, new Rectangle(30, y + vyskaNadpisu, sirka - 60, vyskaTyzdna), zaciatok);
                    y += vyskaNadpisu + vyskaTyzdna + medzera;
                }
                obrazok.Save(cesta, ImageFormat.Png);
            }
        }

        // Tabuľka: jeden riadok = jedna služba (dátum, deň, práca, kto).
        // Bodkočiarka ako oddeľovač a UTF-8 so značkou BOM, aby slovenský Excel správne ukázal stĺpce aj diakritiku.
        private void UlozTabulku(string cesta)
        {
            var text = new StringBuilder();
            text.AppendLine("Dátum;Deň;Práca;Body;Kto;Hotové");
            foreach (Pridelenie p in rozpis.Pridelenia.OrderBy(x => x.Datum).ThenBy(x => data.Ulohy.IndexOf(x.Uloha)))
            {
                text.AppendLine(string.Join(";",
                    p.Datum.ToString("d. M. yyyy"),
                    Dni.Nazvy[Dni.Index(p.Datum)],
                    BunkaCsv(p.Uloha.Nazov),
                    p.Uloha.Narocnost,
                    BunkaCsv(p.Osoba == null ? "nikto nie je" : p.Osoba.Meno),
                    p.Osoba != null && JeHotove(p) ? "áno" : ""));
            }
            File.WriteAllText(cesta, text.ToString(), new UTF8Encoding(true));
        }

        // Ak text obsahuje bodkočiarku alebo úvodzovky, dáme ho do úvodzoviek (pravidlo formátu CSV).
        private static string BunkaCsv(string text)
        {
            if (text.Contains(";") || text.Contains("\""))
            {
                return "\"" + text.Replace("\"", "\"\"") + "\"";
            }
            return text;
        }

        // ===============================================================
        // Tlač – každý týždeň na jednu stranu
        // ===============================================================

        private void Tlacit()
        {
            dlgNahlad.WindowState = FormWindowState.Maximized;
            dlgNahlad.ShowDialog(this); // v náhľade je tlačidlo s tlačiarňou, ktoré pošle rozpis do tlačiarne
        }

        // Pred tlačou začíname prvým týždňom.
        private void tlacDokument_BeginPrint(object sender, PrintEventArgs e)
        {
            tlacTyzden = 0;
        }

        // Nakreslí jednu stranu = jeden týždeň. Ak ostávajú ďalšie týždne, nastaví HasMorePages.
        private void tlacDokument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Rectangle okraj = e.MarginBounds;
            DateTime zaciatok = data.RozpisOd.Value.AddDays(tlacTyzden * 7);

            using (var nadpis = new Font("Segoe UI", 18, FontStyle.Bold))
            {
                e.Graphics.DrawString($"Rozpis služieb  {zaciatok:d. M.} – {zaciatok.AddDays(6):d. M. yyyy}",
                    nadpis, Brushes.Black, okraj.Left, okraj.Top);
            }

            // Pod nadpisom ten istý kalendár ako na obrazovke.
            var plocha = new Rectangle(okraj.Left, okraj.Top + 50, okraj.Width, okraj.Height - 50);
            KresliTyzden(e.Graphics, plocha, zaciatok);

            tlacTyzden++;
            e.HasMorePages = tlacTyzden < data.RozpisTyzdne;
        }
    }
}
