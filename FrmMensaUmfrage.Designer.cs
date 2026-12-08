namespace MensaUmfrage
{
    partial class FrmMensaUmfrage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblStufenAuswahl = new System.Windows.Forms.Label();
            this.lbxStufen = new System.Windows.Forms.ListBox();
            this.ucAuswahl = new MensaUmfrage.UcKuchendiagramm();
            this.ucGesamt = new MensaUmfrage.UcKuchendiagramm();
            this.lblStufe = new System.Windows.Forms.Label();
            this.cbxStufe = new System.Windows.Forms.ComboBox();
            this.lblGericht = new System.Windows.Forms.Label();
            this.cbxGericht = new System.Windows.Forms.ComboBox();
            this.btnAbstimmen = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblStufenAuswahl
            //
            this.lblStufenAuswahl.Location = new System.Drawing.Point(15, 20);
            this.lblStufenAuswahl.Name = "lblStufenAuswahl";
            this.lblStufenAuswahl.Size = new System.Drawing.Size(150, 30);
            this.lblStufenAuswahl.TabIndex = 0;
            this.lblStufenAuswahl.Text = "Stufen auswählen\r\n(mehrere mit Strg + Klick):";
            //
            // lbxStufen
            //
            this.lbxStufen.FormattingEnabled = true;
            this.lbxStufen.Location = new System.Drawing.Point(15, 55);
            this.lbxStufen.Name = "lbxStufen";
            this.lbxStufen.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lbxStufen.Size = new System.Drawing.Size(150, 56);
            this.lbxStufen.TabIndex = 1;
            this.lbxStufen.SelectedIndexChanged += new System.EventHandler(this.lbxStufen_SelectedIndexChanged);
            //
            // ucAuswahl
            //
            this.ucAuswahl.BackColor = System.Drawing.Color.White;
            this.ucAuswahl.Location = new System.Drawing.Point(180, 20);
            this.ucAuswahl.Name = "ucAuswahl";
            this.ucAuswahl.Size = new System.Drawing.Size(440, 245);
            this.ucAuswahl.TabIndex = 2;
            //
            // ucGesamt
            //
            this.ucGesamt.BackColor = System.Drawing.Color.White;
            this.ucGesamt.Location = new System.Drawing.Point(630, 20);
            this.ucGesamt.Name = "ucGesamt";
            this.ucGesamt.Size = new System.Drawing.Size(440, 245);
            this.ucGesamt.TabIndex = 3;
            //
            // lblStufe
            //
            this.lblStufe.AutoSize = true;
            this.lblStufe.Location = new System.Drawing.Point(180, 298);
            this.lblStufe.Name = "lblStufe";
            this.lblStufe.Size = new System.Drawing.Size(35, 13);
            this.lblStufe.TabIndex = 4;
            this.lblStufe.Text = "Stufe:";
            //
            // cbxStufe
            //
            this.cbxStufe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxStufe.FormattingEnabled = true;
            this.cbxStufe.Location = new System.Drawing.Point(225, 295);
            this.cbxStufe.Name = "cbxStufe";
            this.cbxStufe.Size = new System.Drawing.Size(150, 21);
            this.cbxStufe.TabIndex = 5;
            //
            // lblGericht
            //
            this.lblGericht.AutoSize = true;
            this.lblGericht.Location = new System.Drawing.Point(400, 298);
            this.lblGericht.Name = "lblGericht";
            this.lblGericht.Size = new System.Drawing.Size(45, 13);
            this.lblGericht.TabIndex = 6;
            this.lblGericht.Text = "Gericht:";
            //
            // cbxGericht
            //
            this.cbxGericht.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGericht.FormattingEnabled = true;
            this.cbxGericht.Location = new System.Drawing.Point(455, 295);
            this.cbxGericht.Name = "cbxGericht";
            this.cbxGericht.Size = new System.Drawing.Size(180, 21);
            this.cbxGericht.TabIndex = 7;
            //
            // btnAbstimmen
            //
            this.btnAbstimmen.Location = new System.Drawing.Point(660, 293);
            this.btnAbstimmen.Name = "btnAbstimmen";
            this.btnAbstimmen.Size = new System.Drawing.Size(120, 25);
            this.btnAbstimmen.TabIndex = 8;
            this.btnAbstimmen.Text = "Stimme abgeben";
            this.btnAbstimmen.UseVisualStyleBackColor = true;
            this.btnAbstimmen.Click += new System.EventHandler(this.btnAbstimmen_Click);
            //
            // FrmMensaUmfrage
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1085, 340);
            this.Controls.Add(this.btnAbstimmen);
            this.Controls.Add(this.cbxGericht);
            this.Controls.Add(this.lblGericht);
            this.Controls.Add(this.cbxStufe);
            this.Controls.Add(this.lblStufe);
            this.Controls.Add(this.ucGesamt);
            this.Controls.Add(this.ucAuswahl);
            this.Controls.Add(this.lbxStufen);
            this.Controls.Add(this.lblStufenAuswahl);
            this.Name = "FrmMensaUmfrage";
            this.Text = "Mensa-Umfrage der SV";
            this.Load += new System.EventHandler(this.FrmMensaUmfrage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblStufenAuswahl;
        private System.Windows.Forms.ListBox lbxStufen;
        private UcKuchendiagramm ucAuswahl;
        private UcKuchendiagramm ucGesamt;
        private System.Windows.Forms.Label lblStufe;
        private System.Windows.Forms.ComboBox cbxStufe;
        private System.Windows.Forms.Label lblGericht;
        private System.Windows.Forms.ComboBox cbxGericht;
        private System.Windows.Forms.Button btnAbstimmen;
    }
}
