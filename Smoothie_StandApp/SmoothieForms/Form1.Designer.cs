namespace SmoothieForms
{
    partial class SmoothieStand
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblSmoothie = new System.Windows.Forms.Label();
            this.cmbBoxFlavours = new System.Windows.Forms.ComboBox();
            this.listView1 = new System.Windows.Forms.ListView();
            this.Ingredient = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Grams = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnAddBanana = new System.Windows.Forms.Button();
            this.btnResetMenuRecipe = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSmoothie
            // 
            this.lblSmoothie.AutoSize = true;
            this.lblSmoothie.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSmoothie.Location = new System.Drawing.Point(12, 9);
            this.lblSmoothie.Name = "lblSmoothie";
            this.lblSmoothie.Size = new System.Drawing.Size(163, 20);
            this.lblSmoothie.TabIndex = 0;
            this.lblSmoothie.Text = "Choose a smoothie";
            // 
            // cmbBoxFlavours
            // 
            this.cmbBoxFlavours.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F);
            this.cmbBoxFlavours.FormattingEnabled = true;
            this.cmbBoxFlavours.Items.AddRange(new object[] {
            "Green Power",
            "Berry Blast"});
            this.cmbBoxFlavours.Location = new System.Drawing.Point(16, 55);
            this.cmbBoxFlavours.Name = "cmbBoxFlavours";
            this.cmbBoxFlavours.Size = new System.Drawing.Size(700, 23);
            this.cmbBoxFlavours.TabIndex = 1;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Ingredient,
            this.Grams});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(32, 109);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(684, 182);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // btnAddBanana
            // 
            this.btnAddBanana.Location = new System.Drawing.Point(83, 377);
            this.btnAddBanana.Name = "btnAddBanana";
            this.btnAddBanana.Size = new System.Drawing.Size(126, 37);
            this.btnAddBanana.TabIndex = 3;
            this.btnAddBanana.Text = "Add Banana +30g";
            this.btnAddBanana.UseVisualStyleBackColor = true;
            // 
            // btnResetMenuRecipe
            // 
            this.btnResetMenuRecipe.Location = new System.Drawing.Point(314, 377);
            this.btnResetMenuRecipe.Name = "btnResetMenuRecipe";
            this.btnResetMenuRecipe.Size = new System.Drawing.Size(162, 36);
            this.btnResetMenuRecipe.TabIndex = 4;
            this.btnResetMenuRecipe.Text = "Reset to Menu Recipe";
            this.btnResetMenuRecipe.UseVisualStyleBackColor = true;
            // 
            // SmoothieStand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnResetMenuRecipe);
            this.Controls.Add(this.btnAddBanana);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.cmbBoxFlavours);
            this.Controls.Add(this.lblSmoothie);
            this.Name = "SmoothieStand";
            this.Text = "Smoothie Stand";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSmoothie;
        private System.Windows.Forms.ComboBox cmbBoxFlavours;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader Ingredient;
        private System.Windows.Forms.ColumnHeader Grams;
        private System.Windows.Forms.Button btnAddBanana;
        private System.Windows.Forms.Button btnResetMenuRecipe;
    }
}

