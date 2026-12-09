namespace GTA6Spelers
{
    partial class Form1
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
            this.lblSpelers = new System.Windows.Forms.Label();
            this.lstSpelers = new System.Windows.Forms.ListBox();
            this.lblSpelerDetails = new System.Windows.Forms.Label();
            this.lblMissies = new System.Windows.Forms.Label();
            this.lstMissies = new System.Windows.Forms.ListBox();
            this.lblMissieDetails = new System.Windows.Forms.Label();
            this.lblBeste = new System.Windows.Forms.Label();
            this.btnBesteSpeler = new System.Windows.Forms.Button();
            this.lblBesteSpeler = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSpelers
            // 
            this.lblSpelers.AutoSize = true;
            this.lblSpelers.Location = new System.Drawing.Point(27, 20);
            this.lblSpelers.Name = "lblSpelers";
            this.lblSpelers.Size = new System.Drawing.Size(50, 15);
            this.lblSpelers.TabIndex = 0;
            this.lblSpelers.Text = "Spelers:";
            // 
            // lstSpelers
            // 
            this.lstSpelers.FormattingEnabled = true;
            this.lstSpelers.ItemHeight = 15;
            this.lstSpelers.Location = new System.Drawing.Point(30, 40);
            this.lstSpelers.Name = "lstSpelers";
            this.lstSpelers.Size = new System.Drawing.Size(180, 184);
            this.lstSpelers.TabIndex = 1;
            // 
            // lblSpelerDetails
            // 
            this.lblSpelerDetails.Location = new System.Drawing.Point(27, 240);
            this.lblSpelerDetails.Name = "lblSpelerDetails";
            this.lblSpelerDetails.Size = new System.Drawing.Size(200, 130);
            this.lblSpelerDetails.TabIndex = 2;
            this.lblSpelerDetails.Text = "";
            // 
            // lblMissies
            // 
            this.lblMissies.AutoSize = true;
            this.lblMissies.Location = new System.Drawing.Point(237, 20);
            this.lblMissies.Name = "lblMissies";
            this.lblMissies.Size = new System.Drawing.Size(110, 15);
            this.lblMissies.TabIndex = 3;
            this.lblMissies.Text = "Volbrachte missies:";
            // 
            // lstMissies
            // 
            this.lstMissies.FormattingEnabled = true;
            this.lstMissies.ItemHeight = 15;
            this.lstMissies.Location = new System.Drawing.Point(240, 40);
            this.lstMissies.Name = "lstMissies";
            this.lstMissies.Size = new System.Drawing.Size(230, 184);
            this.lstMissies.TabIndex = 4;
            // 
            // lblMissieDetails
            // 
            this.lblMissieDetails.Location = new System.Drawing.Point(237, 240);
            this.lblMissieDetails.Name = "lblMissieDetails";
            this.lblMissieDetails.Size = new System.Drawing.Size(230, 75);
            this.lblMissieDetails.TabIndex = 5;
            this.lblMissieDetails.Text = "";
            // 
            // lblBeste
            // 
            this.lblBeste.AutoSize = true;
            this.lblBeste.Location = new System.Drawing.Point(497, 20);
            this.lblBeste.Name = "lblBeste";
            this.lblBeste.Size = new System.Drawing.Size(80, 15);
            this.lblBeste.TabIndex = 6;
            this.lblBeste.Text = "Beste speler:";
            // 
            // btnBesteSpeler
            // 
            this.btnBesteSpeler.Location = new System.Drawing.Point(500, 40);
            this.btnBesteSpeler.Name = "btnBesteSpeler";
            this.btnBesteSpeler.Size = new System.Drawing.Size(230, 30);
            this.btnBesteSpeler.TabIndex = 7;
            this.btnBesteSpeler.Text = "Toon de beste speler";
            this.btnBesteSpeler.UseVisualStyleBackColor = true;
            // 
            // lblBesteSpeler
            // 
            this.lblBesteSpeler.Location = new System.Drawing.Point(497, 85);
            this.lblBesteSpeler.Name = "lblBesteSpeler";
            this.lblBesteSpeler.Size = new System.Drawing.Size(280, 40);
            this.lblBesteSpeler.TabIndex = 8;
            this.lblBesteSpeler.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 385);
            this.Controls.Add(this.lblBesteSpeler);
            this.Controls.Add(this.btnBesteSpeler);
            this.Controls.Add(this.lblBeste);
            this.Controls.Add(this.lblMissieDetails);
            this.Controls.Add(this.lstMissies);
            this.Controls.Add(this.lblMissies);
            this.Controls.Add(this.lblSpelerDetails);
            this.Controls.Add(this.lstSpelers);
            this.Controls.Add(this.lblSpelers);
            this.Name = "Form1";
            this.Text = "GTA VI - Spelersoverzicht";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSpelers;
        private System.Windows.Forms.ListBox lstSpelers;
        private System.Windows.Forms.Label lblSpelerDetails;
        private System.Windows.Forms.Label lblMissies;
        private System.Windows.Forms.ListBox lstMissies;
        private System.Windows.Forms.Label lblMissieDetails;
        private System.Windows.Forms.Label lblBeste;
        private System.Windows.Forms.Button btnBesteSpeler;
        private System.Windows.Forms.Label lblBesteSpeler;
    }
}
