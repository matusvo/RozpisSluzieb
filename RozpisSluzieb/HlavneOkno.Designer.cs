namespace RozpisSluzieb
{
    // Tento súbor opisuje vzhľad okna: aké komponenty v ňom sú, kde ležia a ako sú nastavené.
    // Dá sa upravovať aj myšou vo Visual Studiu (dvojklik na HlavneOkno.cs otvorí návrhár).
    //
    // Okno má 2 časti:
    //   pnlBocny – tmavý pás vľavo: názov appky, tri kroky (Ľudia, Práce, Rozpis) a hlavné tlačidlo dole
    //   pnlObsah – obsah aktuálneho kroku (vždy je viditeľný len jeden z pnlKrok1/2/3)
    partial class HlavneOkno
    {
        private System.ComponentModel.IContainer components = null;

        // Uvoľní komponenty z pamäte, keď sa okno zatvorí.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód vytvorený návrhárom

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle stylHlavicky = new System.Windows.Forms.DataGridViewCellStyle();
            pnlBocny = new System.Windows.Forms.Panel();
            lblNazovAppky = new System.Windows.Forms.Label();
            lblKrok1 = new System.Windows.Forms.Label();
            lblKrok2 = new System.Windows.Forms.Label();
            lblKrok3 = new System.Windows.Forms.Label();
            btnDalej = new System.Windows.Forms.Button();
            btnUlozit = new System.Windows.Forms.Button();
            btnDalsiRozpis = new System.Windows.Forms.Button();
            dlgUlozit = new System.Windows.Forms.SaveFileDialog();
            pnlObsah = new System.Windows.Forms.Panel();
            pnlKrok1 = new System.Windows.Forms.Panel();
            lblKrok1Nadpis = new System.Windows.Forms.Label();
            lblMeno = new System.Windows.Forms.Label();
            cmbMeno = new System.Windows.Forms.ComboBox();
            btnPridatOsobu = new System.Windows.Forms.Button();
            lstOsoby = new System.Windows.Forms.ListBox();
            btnFarba = new System.Windows.Forms.Button();
            btnOdstranitOsobu = new System.Windows.Forms.Button();
            lblPrecNadpis = new System.Windows.Forms.Label();
            lblPrecText = new System.Windows.Forms.Label();
            calNepritomnost = new System.Windows.Forms.MonthCalendar();
            lblNepOd = new System.Windows.Forms.Label();
            dtpNepOd = new System.Windows.Forms.DateTimePicker();
            lblNepDo = new System.Windows.Forms.Label();
            dtpNepDo = new System.Windows.Forms.DateTimePicker();
            lblZapisane = new System.Windows.Forms.Label();
            btnPridatNepritomnost = new System.Windows.Forms.Button();
            lstNepritomnosti = new System.Windows.Forms.ListBox();
            btnOdstranitNepritomnost = new System.Windows.Forms.Button();
            pnlKrok2 = new System.Windows.Forms.Panel();
            lblKrok2Nadpis = new System.Windows.Forms.Label();
            lblNazovUlohy = new System.Windows.Forms.Label();
            cmbUloha = new System.Windows.Forms.ComboBox();
            lblNarocnost = new System.Windows.Forms.Label();
            trkNarocnost = new System.Windows.Forms.TrackBar();
            lblNarocnostSlovom = new System.Windows.Forms.Label();
            lblDni = new System.Windows.Forms.Label();
            clbDni = new System.Windows.Forms.CheckedListBox();
            btnKazdyDen = new System.Windows.Forms.Button();
            btnPracovneDni = new System.Windows.Forms.Button();
            btnVikend = new System.Windows.Forms.Button();
            btnPridatUlohu = new System.Windows.Forms.Button();
            lblZoznamUloh = new System.Windows.Forms.Label();
            dgvUlohy = new System.Windows.Forms.DataGridView();
            colNazov = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNarocnost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnOdstranitUlohu = new System.Windows.Forms.Button();
            pnlKrok3 = new System.Windows.Forms.Panel();
            lblOd = new System.Windows.Forms.Label();
            dtpOd = new System.Windows.Forms.DateTimePicker();
            lblTyzdne = new System.Windows.Forms.Label();
            numTyzdne = new System.Windows.Forms.NumericUpDown();
            btnPredTyzden = new System.Windows.Forms.Button();
            lblTyzden = new System.Windows.Forms.Label();
            btnDalTyzden = new System.Windows.Forms.Button();
            pnlTyzden = new System.Windows.Forms.Panel();
            lblFerovostNadpis = new System.Windows.Forms.Label();
            pnlFerovost = new System.Windows.Forms.Panel();
            errChyba = new System.Windows.Forms.ErrorProvider(components);
            tipNapoveda = new System.Windows.Forms.ToolTip(components);
            dlgFarba = new System.Windows.Forms.ColorDialog();
            tlacDokument = new System.Drawing.Printing.PrintDocument();
            dlgNahlad = new System.Windows.Forms.PrintPreviewDialog();
            pnlBocny.SuspendLayout();

            pnlObsah.SuspendLayout();
            pnlKrok1.SuspendLayout();
            pnlKrok2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkNarocnost).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUlohy).BeginInit();
            pnlKrok3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTyzdne).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errChyba).BeginInit();
            SuspendLayout();
            //
            // pnlBocny – tmavý bočný pás s krokmi
            //
            pnlBocny.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            pnlBocny.Controls.Add(lblNazovAppky);
            pnlBocny.Controls.Add(lblKrok1);
            pnlBocny.Controls.Add(lblKrok2);
            pnlBocny.Controls.Add(lblKrok3);
            pnlBocny.Controls.Add(btnUlozit);
            pnlBocny.Controls.Add(btnDalej);
            pnlBocny.Dock = System.Windows.Forms.DockStyle.Left;
            pnlBocny.Name = "pnlBocny";
            pnlBocny.Size = new System.Drawing.Size(220, 600);
            pnlBocny.TabIndex = 0;
            //
            // lblNazovAppky
            //
            lblNazovAppky.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblNazovAppky.ForeColor = System.Drawing.Color.White;
            lblNazovAppky.Location = new System.Drawing.Point(20, 22);
            lblNazovAppky.Name = "lblNazovAppky";
            lblNazovAppky.Size = new System.Drawing.Size(190, 60);
            lblNazovAppky.Text = "Rozpis služieb";
            //
            // lblKrok1 – kroky; aktuálny je modrý, počet (ľudí, prác) dokreslí lblKrok_Paint
            //
            lblKrok1.Cursor = System.Windows.Forms.Cursors.Hand;
            lblKrok1.Location = new System.Drawing.Point(12, 96);
            lblKrok1.Name = "lblKrok1";
            lblKrok1.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            lblKrok1.Size = new System.Drawing.Size(196, 42);
            lblKrok1.Text = "1   Ľudia";
            lblKrok1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblKrok1.Click += lblKrok_Click;
            lblKrok1.Paint += lblKrok_Paint;
            //
            // lblKrok2
            //
            lblKrok2.Cursor = System.Windows.Forms.Cursors.Hand;
            lblKrok2.Location = new System.Drawing.Point(12, 144);
            lblKrok2.Name = "lblKrok2";
            lblKrok2.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            lblKrok2.Size = new System.Drawing.Size(196, 42);
            lblKrok2.Text = "2   Práce";
            lblKrok2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblKrok2.Click += lblKrok_Click;
            lblKrok2.Paint += lblKrok_Paint;
            //
            // lblKrok3
            //
            lblKrok3.Cursor = System.Windows.Forms.Cursors.Hand;
            lblKrok3.Location = new System.Drawing.Point(12, 192);
            lblKrok3.Name = "lblKrok3";
            lblKrok3.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            lblKrok3.Size = new System.Drawing.Size(196, 42);
            lblKrok3.Text = "3   Rozpis";
            lblKrok3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblKrok3.Click += lblKrok_Click;
            lblKrok3.Paint += lblKrok_Paint;
            //
            // btnDalej – hlavné tlačidlo dole: Ďalej, v kroku 3 Tlačiť
            //
            btnDalej.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnDalej.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnDalej.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDalej.FlatAppearance.BorderSize = 0;
            btnDalej.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDalej.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnDalej.ForeColor = System.Drawing.Color.White;
            btnDalej.Location = new System.Drawing.Point(16, 536);
            btnDalej.Name = "btnDalej";
            btnDalej.Size = new System.Drawing.Size(188, 46);
            btnDalej.TabIndex = 1;
            btnDalej.Text = "Ďalej →";
            btnDalej.UseVisualStyleBackColor = false;
            btnDalej.Click += btnDalej_Click;
            //
            // btnUlozit – uloží hotový rozpis do súboru (len v kroku 3)
            //
            btnUlozit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnUlozit.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            btnUlozit.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUlozit.FlatAppearance.BorderSize = 0;
            btnUlozit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUlozit.Font = new System.Drawing.Font("Segoe UI", 11F);
            btnUlozit.ForeColor = System.Drawing.Color.White;
            btnUlozit.Location = new System.Drawing.Point(16, 482);
            btnUlozit.Name = "btnUlozit";
            btnUlozit.Size = new System.Drawing.Size(188, 44);
            btnUlozit.TabIndex = 2;
            btnUlozit.Text = "Uložiť…";
            tipNapoveda.SetToolTip(btnUlozit, "Uloží rozpis ako obrázok (PNG) alebo tabuľku pre Excel (CSV).");
            btnUlozit.UseVisualStyleBackColor = false;
            btnUlozit.Visible = false;
            btnUlozit.Click += btnUlozit_Click;
            //
            // dlgUlozit – okno Windows na výber, kam a ako sa rozpis uloží
            //
            dlgUlozit.DefaultExt = "png";
            dlgUlozit.FileName = "rozpis-sluzieb";
            dlgUlozit.Filter = "Obrázok (*.png)|*.png|Tabuľka pre Excel (*.csv)|*.csv";
            dlgUlozit.Title = "Uložiť rozpis";
            //
            // pnlObsah – sem sa vkladajú kroky
            //
            pnlObsah.Controls.Add(pnlKrok1);
            pnlObsah.Controls.Add(pnlKrok2);
            pnlObsah.Controls.Add(pnlKrok3);
            pnlObsah.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlObsah.Name = "pnlObsah";
            pnlObsah.BackColor = System.Drawing.Color.White;
            pnlObsah.Padding = new System.Windows.Forms.Padding(28, 24, 28, 20);
            pnlObsah.Size = new System.Drawing.Size(1016, 600);
            pnlObsah.TabIndex = 2;
            //
            // ===================== KROK 1: Kto robí služby =====================
            //
            pnlKrok1.Controls.Add(lblKrok1Nadpis);
            pnlKrok1.Controls.Add(lblMeno);
            pnlKrok1.Controls.Add(cmbMeno);
            pnlKrok1.Controls.Add(btnPridatOsobu);
            pnlKrok1.Controls.Add(lstOsoby);
            pnlKrok1.Controls.Add(btnFarba);
            pnlKrok1.Controls.Add(btnOdstranitOsobu);
            pnlKrok1.Controls.Add(lblPrecNadpis);
            pnlKrok1.Controls.Add(lblPrecText);
            pnlKrok1.Controls.Add(calNepritomnost);
            pnlKrok1.Controls.Add(lblNepOd);
            pnlKrok1.Controls.Add(dtpNepOd);
            pnlKrok1.Controls.Add(lblNepDo);
            pnlKrok1.Controls.Add(dtpNepDo);
            pnlKrok1.Controls.Add(lblZapisane);
            pnlKrok1.Controls.Add(btnPridatNepritomnost);
            pnlKrok1.Controls.Add(lstNepritomnosti);
            pnlKrok1.Controls.Add(btnOdstranitNepritomnost);
            pnlKrok1.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlKrok1.Name = "pnlKrok1";
            pnlKrok1.Size = new System.Drawing.Size(960, 488);
            pnlKrok1.TabIndex = 0;
            //
            // lblKrok1Nadpis
            //
            lblKrok1Nadpis.AutoSize = true;
            lblKrok1Nadpis.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblKrok1Nadpis.Location = new System.Drawing.Point(0, 0);
            lblKrok1Nadpis.Name = "lblKrok1Nadpis";
            lblKrok1Nadpis.Text = "Kto bude robiť služby?";
            //
            // lblMeno
            //
            lblMeno.AutoSize = true;
            lblMeno.Location = new System.Drawing.Point(0, 76);
            lblMeno.Name = "lblMeno";
            lblMeno.Text = "Meno:";
            //
            // cmbMeno – napíš meno alebo ho rozbaľ šípkou a vyber zo zapamätaných
            //
            cmbMeno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cmbMeno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cmbMeno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbMeno.Location = new System.Drawing.Point(56, 72);
            cmbMeno.MaxLength = 30;
            cmbMeno.Name = "cmbMeno";
            cmbMeno.Size = new System.Drawing.Size(190, 25);
            cmbMeno.TabIndex = 0;
            tipNapoveda.SetToolTip(cmbMeno, "Napíš meno a stlač Enter, alebo klikni na šípku a vyber z mien, ktoré už boli.");
            cmbMeno.TextChanged += vstup_Zmeneny;
            cmbMeno.KeyDown += cmbMeno_KeyDown;
            cmbMeno.DropDownClosed += cmbMeno_DropDownClosed;
            //
            // btnPridatOsobu
            //
            btnPridatOsobu.Location = new System.Drawing.Point(254, 70);
            btnPridatOsobu.Name = "btnPridatOsobu";
            btnPridatOsobu.Size = new System.Drawing.Size(106, 30);
            btnPridatOsobu.TabIndex = 1;
            btnPridatOsobu.Text = "Pridať";
            btnPridatOsobu.UseVisualStyleBackColor = true;
            btnPridatOsobu.Click += btnPridatOsobu_Click;
            //
            // lstOsoby – zoznam ľudí; kreslíme ho sami, aby bola pri mene jeho farba
            //
            lstOsoby.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lstOsoby.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            lstOsoby.IntegralHeight = false;
            lstOsoby.ItemHeight = 32;
            lstOsoby.Location = new System.Drawing.Point(0, 112);
            lstOsoby.Name = "lstOsoby";
            lstOsoby.Size = new System.Drawing.Size(360, 268);
            lstOsoby.TabIndex = 2;
            lstOsoby.DrawItem += lstOsoby_DrawItem;
            lstOsoby.SelectedIndexChanged += lstOsoby_SelectedIndexChanged;
            //
            // btnFarba
            //
            btnFarba.Location = new System.Drawing.Point(0, 390);
            btnFarba.Name = "btnFarba";
            btnFarba.Size = new System.Drawing.Size(174, 34);
            btnFarba.TabIndex = 3;
            btnFarba.Text = "Zmeniť farbu…";
            tipNapoveda.SetToolTip(btnFarba, "Touto farbou bude osoba vyznačená v rozpise.");
            btnFarba.UseVisualStyleBackColor = true;
            btnFarba.Click += btnFarba_Click;
            //
            // btnOdstranitOsobu
            //
            btnOdstranitOsobu.Location = new System.Drawing.Point(186, 390);
            btnOdstranitOsobu.Name = "btnOdstranitOsobu";
            btnOdstranitOsobu.Size = new System.Drawing.Size(174, 34);
            btnOdstranitOsobu.TabIndex = 4;
            btnOdstranitOsobu.Text = "Odstrániť";
            btnOdstranitOsobu.UseVisualStyleBackColor = true;
            btnOdstranitOsobu.Click += btnOdstranitOsobu_Click;
            //
            // lblPrecNadpis
            //
            lblPrecNadpis.AutoSize = true;
            lblPrecNadpis.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblPrecNadpis.Location = new System.Drawing.Point(410, 72);
            lblPrecNadpis.Name = "lblPrecNadpis";
            lblPrecNadpis.Text = "Bude niekto preč? (nepovinné)";
            //
            // lblPrecText
            //
            lblPrecText.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            lblPrecText.Location = new System.Drawing.Point(410, 98);
            lblPrecText.Name = "lblPrecText";
            lblPrecText.Size = new System.Drawing.Size(540, 44);
            lblPrecText.Text = "Dovolenka, choroba… V tie dni nič nedostane. Označ dni v kalendári alebo vyplň Od a Do.";
            //
            // calNepritomnost – kalendár, v ktorom sa označí obdobie
            //
            calNepritomnost.Font = new System.Drawing.Font("Segoe UI", 12F);
            calNepritomnost.Location = new System.Drawing.Point(410, 146);
            calNepritomnost.MaxSelectionCount = 366;
            calNepritomnost.ShowToday = false;
            calNepritomnost.ShowTodayCircle = false;
            calNepritomnost.TitleBackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            calNepritomnost.TitleForeColor = System.Drawing.Color.White;
            calNepritomnost.TrailingForeColor = System.Drawing.Color.FromArgb(209, 213, 219);
            calNepritomnost.DateChanged += calNepritomnost_DateChanged;
            //
            // lblNepOd, dtpNepOd, lblNepDo, dtpNepDo – obdobie sa dá aj napísať (Od – Do), je prepojené s kalendárom
            //
            lblNepOd.AutoSize = true;
            lblNepOd.Location = new System.Drawing.Point(410, 378);
            lblNepOd.Name = "lblNepOd";
            lblNepOd.Text = "Od:";
            dtpNepOd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpNepOd.Location = new System.Drawing.Point(442, 374);
            dtpNepOd.Name = "dtpNepOd";
            dtpNepOd.Size = new System.Drawing.Size(120, 25);
            dtpNepOd.TabIndex = 6;
            dtpNepOd.ValueChanged += dtpNepritomnost_ValueChanged;
            lblNepDo.AutoSize = true;
            lblNepDo.Location = new System.Drawing.Point(576, 378);
            lblNepDo.Name = "lblNepDo";
            lblNepDo.Text = "Do:";
            dtpNepDo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpNepDo.Location = new System.Drawing.Point(608, 374);
            dtpNepDo.Name = "dtpNepDo";
            dtpNepDo.Size = new System.Drawing.Size(120, 25);
            dtpNepDo.TabIndex = 7;
            dtpNepDo.ValueChanged += dtpNepritomnost_ValueChanged;
            //
            // lblZapisane
            //
            lblZapisane.AutoSize = true;
            lblZapisane.Location = new System.Drawing.Point(740, 146);
            lblZapisane.Name = "lblZapisane";
            lblZapisane.Text = "Už zapísané (v kalendári tučne):";
            calNepritomnost.Name = "calNepritomnost";
            calNepritomnost.TabIndex = 5;
            //
            // btnPridatNepritomnost
            //
            btnPridatNepritomnost.Location = new System.Drawing.Point(410, 406);
            btnPridatNepritomnost.Name = "btnPridatNepritomnost";
            btnPridatNepritomnost.Size = new System.Drawing.Size(310, 38);
            btnPridatNepritomnost.TabIndex = 6;
            btnPridatNepritomnost.Text = "Označené dni bude preč";
            btnPridatNepritomnost.UseVisualStyleBackColor = true;
            btnPridatNepritomnost.Click += btnPridatNepritomnost_Click;
            //
            // lstNepritomnosti
            //
            lstNepritomnosti.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lstNepritomnosti.IntegralHeight = false;
            lstNepritomnosti.ItemHeight = 17;
            lstNepritomnosti.Location = new System.Drawing.Point(740, 170);
            lstNepritomnosti.Name = "lstNepritomnosti";
            lstNepritomnosti.Size = new System.Drawing.Size(210, 226);
            lstNepritomnosti.TabIndex = 7;
            //
            // btnOdstranitNepritomnost
            //
            btnOdstranitNepritomnost.Location = new System.Drawing.Point(740, 406);
            btnOdstranitNepritomnost.Name = "btnOdstranitNepritomnost";
            btnOdstranitNepritomnost.Size = new System.Drawing.Size(210, 38);
            btnOdstranitNepritomnost.TabIndex = 8;
            btnOdstranitNepritomnost.Text = "Zrušiť vybrané";
            btnOdstranitNepritomnost.UseVisualStyleBackColor = true;
            btnOdstranitNepritomnost.Click += btnOdstranitNepritomnost_Click;
            //
            // ===================== KROK 2: Aké práce treba robiť =====================
            //
            pnlKrok2.Controls.Add(lblKrok2Nadpis);
            pnlKrok2.Controls.Add(lblNazovUlohy);
            pnlKrok2.Controls.Add(cmbUloha);
            pnlKrok2.Controls.Add(lblNarocnost);
            pnlKrok2.Controls.Add(trkNarocnost);
            pnlKrok2.Controls.Add(lblNarocnostSlovom);
            pnlKrok2.Controls.Add(lblDni);
            pnlKrok2.Controls.Add(clbDni);
            pnlKrok2.Controls.Add(btnKazdyDen);
            pnlKrok2.Controls.Add(btnPracovneDni);
            pnlKrok2.Controls.Add(btnVikend);
            pnlKrok2.Controls.Add(btnPridatUlohu);
            pnlKrok2.Controls.Add(lblZoznamUloh);
            pnlKrok2.Controls.Add(dgvUlohy);
            pnlKrok2.Controls.Add(btnOdstranitUlohu);
            pnlKrok2.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlKrok2.Name = "pnlKrok2";
            pnlKrok2.Size = new System.Drawing.Size(960, 488);
            pnlKrok2.TabIndex = 1;
            pnlKrok2.Visible = false;
            //
            // lblKrok2Nadpis
            //
            lblKrok2Nadpis.AutoSize = true;
            lblKrok2Nadpis.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblKrok2Nadpis.Location = new System.Drawing.Point(0, 0);
            lblKrok2Nadpis.Name = "lblKrok2Nadpis";
            lblKrok2Nadpis.Text = "Aké práce treba robiť?";
            //
            // lblNazovUlohy
            //
            lblNazovUlohy.AutoSize = true;
            lblNazovUlohy.Location = new System.Drawing.Point(0, 76);
            lblNazovUlohy.Name = "lblNazovUlohy";
            lblNazovUlohy.Text = "Práca:";
            //
            // cmbUloha – napíš prácu alebo ju rozbaľ šípkou a vyber zo zapamätaných
            //
            cmbUloha.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cmbUloha.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cmbUloha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbUloha.MaxDropDownItems = 12;
            cmbUloha.Location = new System.Drawing.Point(110, 72);
            cmbUloha.MaxLength = 40;
            cmbUloha.Name = "cmbUloha";
            cmbUloha.Size = new System.Drawing.Size(330, 25);
            cmbUloha.TabIndex = 0;
            tipNapoveda.SetToolTip(cmbUloha, "Napíš prácu alebo klikni na šípku a vyber z prác, ktoré ste už mali.");
            cmbUloha.TextChanged += vstup_Zmeneny;
            cmbUloha.SelectionChangeCommitted += cmbUloha_SelectionChangeCommitted;
            //
            // lblNarocnost
            //
            lblNarocnost.AutoSize = true;
            lblNarocnost.Location = new System.Drawing.Point(0, 120);
            lblNarocnost.Name = "lblNarocnost";
            lblNarocnost.Text = "Ako je ťažká:";
            //
            // trkNarocnost – posuvník 1 až 5 bodov
            //
            trkNarocnost.LargeChange = 1;
            trkNarocnost.Location = new System.Drawing.Point(104, 112);
            trkNarocnost.Maximum = 5;
            trkNarocnost.Minimum = 1;
            trkNarocnost.Name = "trkNarocnost";
            trkNarocnost.Size = new System.Drawing.Size(180, 45);
            trkNarocnost.TabIndex = 1;
            trkNarocnost.Value = 2;
            trkNarocnost.ValueChanged += trkNarocnost_ValueChanged;
            //
            // lblNarocnostSlovom
            //
            lblNarocnostSlovom.AutoSize = true;
            lblNarocnostSlovom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblNarocnostSlovom.Location = new System.Drawing.Point(292, 120);
            lblNarocnostSlovom.Name = "lblNarocnostSlovom";
            lblNarocnostSlovom.Text = "ľahká (2 body)";
            //
            // lblDni
            //
            lblDni.AutoSize = true;
            lblDni.Location = new System.Drawing.Point(0, 172);
            lblDni.Name = "lblDni";
            lblDni.Text = "Ktoré dni:";
            //
            // clbDni – dni v týždni v jednom riadku, zaškrtávajú sa kliknutím
            //
            clbDni.CheckOnClick = true;
            clbDni.ColumnWidth = 47;
            clbDni.IntegralHeight = false;
            clbDni.Location = new System.Drawing.Point(110, 168);
            clbDni.MultiColumn = true;
            clbDni.Name = "clbDni";
            clbDni.Size = new System.Drawing.Size(334, 26);
            clbDni.TabIndex = 2;
            clbDni.ItemCheck += clbDni_ItemCheck;
            //
            // btnKazdyDen
            //
            btnKazdyDen.Location = new System.Drawing.Point(110, 204);
            btnKazdyDen.Name = "btnKazdyDen";
            btnKazdyDen.Size = new System.Drawing.Size(106, 30);
            btnKazdyDen.TabIndex = 3;
            btnKazdyDen.Text = "Každý deň";
            btnKazdyDen.UseVisualStyleBackColor = true;
            btnKazdyDen.Click += btnKazdyDen_Click;
            //
            // btnPracovneDni
            //
            btnPracovneDni.Location = new System.Drawing.Point(222, 204);
            btnPracovneDni.Name = "btnPracovneDni";
            btnPracovneDni.Size = new System.Drawing.Size(106, 30);
            btnPracovneDni.TabIndex = 4;
            btnPracovneDni.Text = "Po – Pi";
            btnPracovneDni.UseVisualStyleBackColor = true;
            btnPracovneDni.Click += btnPracovneDni_Click;
            //
            // btnVikend
            //
            btnVikend.Location = new System.Drawing.Point(334, 204);
            btnVikend.Name = "btnVikend";
            btnVikend.Size = new System.Drawing.Size(106, 30);
            btnVikend.TabIndex = 5;
            btnVikend.Text = "Víkend";
            btnVikend.UseVisualStyleBackColor = true;
            btnVikend.Click += btnVikend_Click;
            //
            // btnPridatUlohu
            //
            btnPridatUlohu.Location = new System.Drawing.Point(110, 256);
            btnPridatUlohu.Name = "btnPridatUlohu";
            btnPridatUlohu.Size = new System.Drawing.Size(330, 38);
            btnPridatUlohu.TabIndex = 6;
            btnPridatUlohu.Text = "Pridať prácu do zoznamu";
            btnPridatUlohu.UseVisualStyleBackColor = true;
            btnPridatUlohu.Click += btnPridatUlohu_Click;
            //
            // lblZoznamUloh
            //
            lblZoznamUloh.AutoSize = true;
            lblZoznamUloh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblZoznamUloh.Location = new System.Drawing.Point(486, 72);
            lblZoznamUloh.Name = "lblZoznamUloh";
            lblZoznamUloh.Text = "Zoznam prác";
            //
            // dgvUlohy – prehľad pridaných prác
            //
            dgvUlohy.AllowUserToAddRows = false;
            dgvUlohy.AllowUserToDeleteRows = false;
            dgvUlohy.AllowUserToResizeRows = false;
            dgvUlohy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvUlohy.BackgroundColor = System.Drawing.Color.White;
            dgvUlohy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvUlohy.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            stylHlavicky.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            stylHlavicky.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvUlohy.ColumnHeadersDefaultCellStyle = stylHlavicky;
            dgvUlohy.ColumnHeadersHeight = 32;
            dgvUlohy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colNazov, colNarocnost, colDni });
            dgvUlohy.EnableHeadersVisualStyles = false;
            dgvUlohy.Location = new System.Drawing.Point(486, 100);
            dgvUlohy.MultiSelect = false;
            dgvUlohy.Name = "dgvUlohy";
            dgvUlohy.ReadOnly = true;
            dgvUlohy.RowHeadersVisible = false;
            dgvUlohy.RowTemplate.Height = 30;
            dgvUlohy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvUlohy.Size = new System.Drawing.Size(464, 280);
            dgvUlohy.TabIndex = 7;
            //
            // colNazov
            //
            colNazov.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colNazov.HeaderText = "Práca";
            colNazov.Name = "colNazov";
            colNazov.ReadOnly = true;
            //
            // colNarocnost
            //
            colNarocnost.HeaderText = "Body";
            colNarocnost.Name = "colNarocnost";
            colNarocnost.ReadOnly = true;
            colNarocnost.Width = 80;
            //
            // colDni
            //
            colDni.HeaderText = "Kedy";
            colDni.Name = "colDni";
            colDni.ReadOnly = true;
            colDni.Width = 140;
            //
            // btnOdstranitUlohu
            //
            btnOdstranitUlohu.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnOdstranitUlohu.Location = new System.Drawing.Point(486, 390);
            btnOdstranitUlohu.Name = "btnOdstranitUlohu";
            btnOdstranitUlohu.Size = new System.Drawing.Size(220, 34);
            btnOdstranitUlohu.TabIndex = 8;
            btnOdstranitUlohu.Text = "Odstrániť označenú prácu";
            btnOdstranitUlohu.UseVisualStyleBackColor = true;
            btnOdstranitUlohu.Click += btnOdstranitUlohu_Click;
            //
            // ===================== KROK 3: Hotový rozpis =====================
            //
            pnlKrok3.Controls.Add(lblOd);
            pnlKrok3.Controls.Add(dtpOd);
            pnlKrok3.Controls.Add(lblTyzdne);
            pnlKrok3.Controls.Add(numTyzdne);
            pnlKrok3.Controls.Add(btnPredTyzden);
            pnlKrok3.Controls.Add(lblTyzden);
            pnlKrok3.Controls.Add(btnDalTyzden);
            pnlKrok3.Controls.Add(pnlTyzden);
            pnlKrok3.Controls.Add(lblFerovostNadpis);
            pnlKrok3.Controls.Add(pnlFerovost);
            pnlKrok3.Controls.Add(btnDalsiRozpis);
            pnlKrok3.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlKrok3.Name = "pnlKrok3";
            pnlKrok3.Size = new System.Drawing.Size(960, 488);
            pnlKrok3.TabIndex = 2;
            pnlKrok3.Visible = false;
            //
            // lblOd
            //
            lblOd.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblOd.AutoSize = true;
            lblOd.Location = new System.Drawing.Point(600, 6);
            lblOd.Name = "lblOd";
            lblOd.Text = "Začiatok:";
            //
            // dtpOd – prvý deň rozpisu
            //
            dtpOd.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            dtpOd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpOd.Location = new System.Drawing.Point(668, 2);
            dtpOd.Name = "dtpOd";
            dtpOd.Size = new System.Drawing.Size(124, 25);
            dtpOd.TabIndex = 0;
            dtpOd.ValueChanged += nastavenieRozpisu_Zmenene;
            //
            // lblTyzdne
            //
            lblTyzdne.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblTyzdne.AutoSize = true;
            lblTyzdne.Location = new System.Drawing.Point(808, 6);
            lblTyzdne.Name = "lblTyzdne";
            lblTyzdne.Text = "Týždňov:";
            //
            // numTyzdne – na koľko týždňov dopredu (1 až 12)
            //
            numTyzdne.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            numTyzdne.Location = new System.Drawing.Point(876, 2);
            numTyzdne.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numTyzdne.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTyzdne.Name = "numTyzdne";
            numTyzdne.Size = new System.Drawing.Size(74, 25);
            numTyzdne.TabIndex = 1;
            numTyzdne.Value = new decimal(new int[] { 4, 0, 0, 0 });
            numTyzdne.ValueChanged += nastavenieRozpisu_Zmenene;
            //
            // btnPredTyzden
            //
            btnPredTyzden.Location = new System.Drawing.Point(330, 2);
            btnPredTyzden.Name = "btnPredTyzden";
            btnPredTyzden.Size = new System.Drawing.Size(36, 30);
            btnPredTyzden.TabIndex = 2;
            btnPredTyzden.Text = "◀";
            tipNapoveda.SetToolTip(btnPredTyzden, "Predchádzajúci týždeň");
            btnPredTyzden.UseVisualStyleBackColor = true;
            btnPredTyzden.Click += btnPredTyzden_Click;
            //
            // lblTyzden
            //
            lblTyzden.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblTyzden.Location = new System.Drawing.Point(0, 0);
            lblTyzden.Name = "lblTyzden";
            lblTyzden.Size = new System.Drawing.Size(324, 34);
            lblTyzden.Text = "1. týždeň";
            lblTyzden.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnDalTyzden
            //
            btnDalTyzden.Location = new System.Drawing.Point(370, 2);
            btnDalTyzden.Name = "btnDalTyzden";
            btnDalTyzden.Size = new System.Drawing.Size(36, 30);
            btnDalTyzden.TabIndex = 3;
            btnDalTyzden.Text = "▶";
            tipNapoveda.SetToolTip(btnDalTyzden, "Ďalší týždeň");
            btnDalTyzden.UseVisualStyleBackColor = true;
            btnDalTyzden.Click += btnDalTyzden_Click;
            //
            // pnlTyzden – kalendár jedného týždňa, kreslíme ho sami
            //
            pnlTyzden.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlTyzden.BackColor = System.Drawing.Color.White;
            pnlTyzden.Location = new System.Drawing.Point(0, 48);
            pnlTyzden.Name = "pnlTyzden";
            pnlTyzden.Size = new System.Drawing.Size(950, 316);
            pnlTyzden.TabIndex = 4;
            pnlTyzden.Paint += pnlTyzden_Paint;
            pnlTyzden.MouseClick += pnlTyzden_MouseClick;
            pnlTyzden.MouseMove += pnlTyzden_MouseMove;
            //
            // btnDalsiRozpis – uzavrie rozpis a body prenesie do ďalšieho
            //
            btnDalsiRozpis.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnDalsiRozpis.Location = new System.Drawing.Point(770, 366);
            btnDalsiRozpis.Name = "btnDalsiRozpis";
            btnDalsiRozpis.Size = new System.Drawing.Size(180, 32);
            btnDalsiRozpis.TabIndex = 9;
            btnDalsiRozpis.Text = "Začať ďalší rozpis →";
            btnDalsiRozpis.UseVisualStyleBackColor = true;
            btnDalsiRozpis.Click += btnDalsiRozpis_Click;
            pnlTyzden.Resize += panel_Resize;
            //
            // lblFerovostNadpis
            //
            lblFerovostNadpis.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblFerovostNadpis.AutoSize = true;
            lblFerovostNadpis.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblFerovostNadpis.Location = new System.Drawing.Point(0, 374);
            lblFerovostNadpis.Name = "lblFerovostNadpis";
            lblFerovostNadpis.Text = "Body za celý rozpis";
            //
            // pnlFerovost – body každého človeka, kreslíme ich sami
            //
            pnlFerovost.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlFerovost.BackColor = System.Drawing.Color.White;
            pnlFerovost.Location = new System.Drawing.Point(0, 400);
            pnlFerovost.Name = "pnlFerovost";
            pnlFerovost.Size = new System.Drawing.Size(950, 80);
            pnlFerovost.TabIndex = 5;
            pnlFerovost.Paint += pnlFerovost_Paint;
            pnlFerovost.Resize += panel_Resize;
            //
            // errChyba – červený výkričník pri zle vyplnenom poli
            //
            errChyba.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            errChyba.ContainerControl = this;
            //
            // dlgFarba – výber farby osoby
            //
            dlgFarba.FullOpen = true;
            //
            // tlacDokument – čo sa vytlačí: každý týždeň na jednu stranu
            //
            tlacDokument.DocumentName = "Rozpis služieb";
            tlacDokument.BeginPrint += tlacDokument_BeginPrint;
            tlacDokument.PrintPage += tlacDokument_PrintPage;
            //
            // dlgNahlad – náhľad pred tlačou
            //
            dlgNahlad.ClientSize = new System.Drawing.Size(900, 650);
            dlgNahlad.Document = tlacDokument;
            dlgNahlad.Name = "dlgNahlad";
            dlgNahlad.Text = "Náhľad rozpisu";
            dlgNahlad.UseAntiAlias = true;
            //
            // HlavneOkno
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1236, 600);
            // Poradie je dôležité: výplň (Fill) musí byť prvá, aby ostatné panely zabrali miesto skôr.
            Controls.Add(pnlObsah);
            Controls.Add(pnlBocny);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            MinimumSize = new System.Drawing.Size(1252, 639);
            Name = "HlavneOkno";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Spravodlivý rozpis služieb";
            pnlBocny.ResumeLayout(false);

            pnlObsah.ResumeLayout(false);
            pnlKrok1.ResumeLayout(false);
            pnlKrok1.PerformLayout();
            pnlKrok2.ResumeLayout(false);
            pnlKrok2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkNarocnost).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUlohy).EndInit();
            pnlKrok3.ResumeLayout(false);
            pnlKrok3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTyzdne).EndInit();
            ((System.ComponentModel.ISupportInitialize)errChyba).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlBocny;
        private System.Windows.Forms.Label lblNazovAppky;
        private System.Windows.Forms.Label lblKrok1;
        private System.Windows.Forms.Label lblKrok2;
        private System.Windows.Forms.Label lblKrok3;

        private System.Windows.Forms.Button btnDalej;
        private System.Windows.Forms.Button btnUlozit;
        private System.Windows.Forms.Button btnDalsiRozpis;
        private System.Windows.Forms.SaveFileDialog dlgUlozit;
        private System.Windows.Forms.Panel pnlObsah;
        private System.Windows.Forms.Panel pnlKrok1;
        private System.Windows.Forms.Label lblKrok1Nadpis;
        private System.Windows.Forms.Label lblMeno;
        private System.Windows.Forms.ComboBox cmbMeno;
        private System.Windows.Forms.Button btnPridatOsobu;
        private System.Windows.Forms.ListBox lstOsoby;
        private System.Windows.Forms.Button btnFarba;
        private System.Windows.Forms.Button btnOdstranitOsobu;
        private System.Windows.Forms.Label lblPrecNadpis;
        private System.Windows.Forms.Label lblPrecText;
        private System.Windows.Forms.MonthCalendar calNepritomnost;
        private System.Windows.Forms.Label lblNepOd;
        private System.Windows.Forms.DateTimePicker dtpNepOd;
        private System.Windows.Forms.Label lblNepDo;
        private System.Windows.Forms.DateTimePicker dtpNepDo;
        private System.Windows.Forms.Label lblZapisane;
        private System.Windows.Forms.Button btnPridatNepritomnost;
        private System.Windows.Forms.ListBox lstNepritomnosti;
        private System.Windows.Forms.Button btnOdstranitNepritomnost;
        private System.Windows.Forms.Panel pnlKrok2;
        private System.Windows.Forms.Label lblKrok2Nadpis;
        private System.Windows.Forms.Label lblNazovUlohy;
        private System.Windows.Forms.ComboBox cmbUloha;
        private System.Windows.Forms.Label lblNarocnost;
        private System.Windows.Forms.TrackBar trkNarocnost;
        private System.Windows.Forms.Label lblNarocnostSlovom;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.CheckedListBox clbDni;
        private System.Windows.Forms.Button btnKazdyDen;
        private System.Windows.Forms.Button btnPracovneDni;
        private System.Windows.Forms.Button btnVikend;
        private System.Windows.Forms.Button btnPridatUlohu;
        private System.Windows.Forms.Label lblZoznamUloh;
        private System.Windows.Forms.DataGridView dgvUlohy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNazov;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNarocnost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;
        private System.Windows.Forms.Button btnOdstranitUlohu;
        private System.Windows.Forms.Panel pnlKrok3;
        private System.Windows.Forms.Label lblOd;
        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.Label lblTyzdne;
        private System.Windows.Forms.NumericUpDown numTyzdne;
        private System.Windows.Forms.Button btnPredTyzden;
        private System.Windows.Forms.Label lblTyzden;
        private System.Windows.Forms.Button btnDalTyzden;
        private System.Windows.Forms.Panel pnlTyzden;
        private System.Windows.Forms.Label lblFerovostNadpis;
        private System.Windows.Forms.Panel pnlFerovost;
        private System.Windows.Forms.ErrorProvider errChyba;
        private System.Windows.Forms.ToolTip tipNapoveda;
        private System.Windows.Forms.ColorDialog dlgFarba;
        private System.Drawing.Printing.PrintDocument tlacDokument;
        private System.Windows.Forms.PrintPreviewDialog dlgNahlad;
    }
}
