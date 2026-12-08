namespace MensaUmfrage
{
    public partial class FrmMensaUmfrage : Form
    {
        // Ergebnisse der SV-Umfrage: Zeile = Stufe, Spalte = Gericht
        int[,] stimmen =
        {
            { 34, 41, 12, 9 },    // Unterstufe
            { 28, 30, 25, 14 },   // Mittelstufe
            { 19, 22, 31, 20 }    // Oberstufe
        };

        string[] stufen = { "Unterstufe", "Mittelstufe", "Oberstufe" };
        string[] gerichte = { "Pasta", "Pizza", "Bowl", "Veggie-Tagesgericht" };

        // Summe der Stimmen aller ausgewählten Stufen je Gericht
        int[] auswahlSumme = new int[4];
        public FrmMensaUmfrage()
        {
            InitializeComponent();
        }

        private void FrmMensaUmfrage_Load(object sender, EventArgs e)
        {
            // Auswahllisten füllen
            lbxStufen.Items.AddRange(stufen);
            cbxStufe.Items.AddRange(stufen);
            cbxGericht.Items.AddRange(gerichte);
            cbxStufe.SelectedIndex = 0;
            cbxGericht.SelectedIndex = 0;

            // Diagramme beschriften
            ucAuswahl.Titel = "Ausgewählte Stufen";
            ucAuswahl.Beschriftungen = gerichte;
            ucGesamt.Titel = "Gesamtergebnis";
            ucGesamt.Beschriftungen = gerichte;

            GesamtAnzeigen();
            lbxStufen.SelectedIndex = 0;
        }

        /// <summary>
        /// Berechnet das Gesamtergebnis aller Stufen und übergibt es an das Diagramm.
        /// </summary>
        private void GesamtAnzeigen()
        {
            int[] gesamt = new int[stimmen.GetLength(1)];

            for (int gericht = 0; gericht < stimmen.GetLength(1); gericht++)
            {
                for (int stufe = 1; stufe < stimmen.GetLength(0); stufe++)
                {
                    gesamt[gericht] = gesamt[gericht] + stimmen[stufe, gericht];
                }
            }

            ucGesamt.Werte = gesamt;
        }

        /// <summary>
        /// Addiert die Stimmen der in der ListBox ausgewählten Stufen und übergibt sie an das Diagramm.
        /// </summary>
        private void AuswahlAnzeigen()
        {
            int stufe = lbxStufen.SelectedIndex;
            if (stufe < 0)
            {
                return;
            }

            for (int gericht = 0; gericht < stimmen.GetLength(1); gericht++)
            {
                auswahlSumme[gericht] = auswahlSumme[gericht] + stimmen[stufe, gericht];
            }

            ucAuswahl.Werte = auswahlSumme;
        }

        private void lbxStufen_SelectedIndexChanged(object sender, EventArgs e)
        {
            AuswahlAnzeigen();
            ucAuswahl.Refresh();
        }

        private void btnAbstimmen_Click(object sender, EventArgs e)
        {
            int stufe = cbxStufe.SelectedIndex;
            int gericht = cbxGericht.SelectedIndex;

            stimmen[gericht, stufe] = stimmen[gericht, stufe] + 1;

            GesamtAnzeigen();
            AuswahlAnzeigen();
        }
    }
}
