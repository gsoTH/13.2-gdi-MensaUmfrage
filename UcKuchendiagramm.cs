using System.Drawing;
using System.Windows.Forms;

namespace MensaUmfrage
{
    /// <summary>
    /// Benutzerdefiniertes Steuerelement: stellt Werte als Kuchendiagramm mit Legende dar.
    /// </summary>
    public partial class UcKuchendiagramm : UserControl
    {
        private int[] werte = new int[0];
        private string[] beschriftungen = new string[0];
        private string titel = "";
        private Color[] farben = { Color.SteelBlue, Color.Orange, Color.SeaGreen, Color.Orchid, Color.Goldenrod, Color.IndianRed };

        public UcKuchendiagramm()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        /// <summary>
        /// Die Werte, die als Kuchenstücke dargestellt werden.
        /// </summary>
        public int[] Werte
        {
            get { return werte; }
            set { werte = value; }
        }

        /// <summary>
        /// Die Beschriftungen der Kuchenstücke für die Legende.
        /// </summary>
        public string[] Beschriftungen
        {
            get { return beschriftungen; }
            set
            {
                beschriftungen = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Die Überschrift über dem Diagramm.
        /// </summary>
        public string Titel
        {
            get { return titel; }
            set
            {
                titel = value;
                Invalidate();
            }
        }

        private void UcKuchendiagramm_Paint(object sender, PaintEventArgs e)
        {
            SolidBrush brText = new SolidBrush(Color.Black);
            Font fntTitel = new Font(this.Font, FontStyle.Bold);
            e.Graphics.DrawString(titel, fntTitel, brText, 10, 5);

            int summe = 0;
            for (int i = 0; i < werte.Length; i++)
            {
                summe = summe + werte[i];
            }

            if (summe == 0)
            {
                e.Graphics.DrawString("Keine Stimmen vorhanden", this.Font, brText, 10, 30);
                return;
            }

            // Kuchen: das erste Stück beginnt oben (12 Uhr), die weiteren folgen im Uhrzeigersinn
            Rectangle kuchen = new Rectangle(10, 30, 200, 200);
            int startWinkel = -90;
            for (int i = 0; i < werte.Length; i++)
            {
                int winkel = werte[i] * 360 / summe;
                SolidBrush brStueck = new SolidBrush(farben[i % farben.Length]);
                e.Graphics.FillPie(brStueck, kuchen, startWinkel, winkel);
                startWinkel = startWinkel + winkel;
            }

            // Legende: Farbe, Beschriftung, Stimmen und Anteil in Prozent
            int y = 40;
            for (int i = 0; i < werte.Length && i < beschriftungen.Length; i++)
            {
                SolidBrush brFarbe = new SolidBrush(farben[i % farben.Length]);
                e.Graphics.FillRectangle(brFarbe, 225, y, 12, 12);

                int prozent = werte[i] / summe * 100;
                string zeile = beschriftungen[i] + ": " + werte[i] + " (" + prozent + " %)";
                e.Graphics.DrawString(zeile, this.Font, brText, 242, y - 1);
                y = y + 22;
            }
        }
    }
}
