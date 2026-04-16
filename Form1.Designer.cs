namespace FISH.JPG_PP4_
{
    partial class forgroundmainmenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnCast;
        private System.Windows.Forms.Button btnReel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblMoney;
        private System.Windows.Forms.PictureBox PictureWater;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer escapeTimer;
        private System.Windows.Forms.Button btnShop;
        private System.Windows.Forms.Button btnMutations;
        private System.Windows.Forms.Panel pnlShop;
        private System.Windows.Forms.ListBox lstShop;
        private System.Windows.Forms.Panel pnlMutations;
        private System.Windows.Forms.ListBox lstMutations;
        private System.Windows.Forms.Button btnCloseMutations;
        private System.Windows.Forms.Button btnCloseShop;
        private System.Windows.Forms.Button btnBuyRod;
        private System.Windows.Forms.Button btnBuyBait;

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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(forgroundmainmenu));
            btnCast = new Button();
            btnReel = new Button();
            lblStatus = new Label();
            lblScore = new Label();
            lblMoney = new Label();
            PictureWater = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            escapeTimer = new System.Windows.Forms.Timer(components);
            btnShop = new Button();
            btnMutations = new Button();
            pnlShop = new Panel();
            lstShop = new ListBox();
            btnBuyRod = new Button();
            btnBuyBait = new Button();
            btnCloseShop = new Button();
            pnlMutations = new Panel();
            lstMutations = new ListBox();
            btnCloseMutations = new Button();
            ((System.ComponentModel.ISupportInitialize)PictureWater).BeginInit();
            pnlShop.SuspendLayout();
            pnlMutations.SuspendLayout();
            SuspendLayout();
            // 
            // btnCast
            // 
            btnCast.Location = new Point(8, 78);
            btnCast.Name = "btnCast";
            btnCast.Size = new Size(454, 30);
            btnCast.TabIndex = 0;
            btnCast.Text = "Cast Line";
            btnCast.UseVisualStyleBackColor = true;
            btnCast.Click += btnCast_Click;
            // 
            // btnReel
            // 
            btnReel.Location = new Point(8, 114);
            btnReel.Name = "btnReel";
            btnReel.Size = new Size(454, 30);
            btnReel.TabIndex = 1;
            btnReel.Text = "Reel In";
            btnReel.UseVisualStyleBackColor = true;
            btnReel.Click += btnReel_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = SystemColors.Control;
            lblStatus.Location = new Point(8, 27);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(84, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Ready to fish...";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.ForeColor = SystemColors.ButtonHighlight;
            lblScore.Location = new Point(479, 36);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(48, 15);
            lblScore.TabIndex = 3;
            lblScore.Text = "Score: 0";
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.ForeColor = SystemColors.ButtonHighlight;
            lblMoney.Location = new Point(712, 36);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(49, 15);
            lblMoney.TabIndex = 5;
            lblMoney.Text = "Coins: 0";
            // 
            // PictureWater
            // 
            PictureWater.BorderStyle = BorderStyle.FixedSingle;
            PictureWater.Image = (Image)resources.GetObject("PictureWater.Image");
            PictureWater.Location = new Point(125, 222);
            PictureWater.Name = "PictureWater";
            PictureWater.Size = new Size(224, 217);
            PictureWater.TabIndex = 4;
            PictureWater.TabStop = false;
            // 
            // gameTimer
            // 
            gameTimer.Tick += gameTimer_Tick;
            // 
            // escapeTimer
            // 
            escapeTimer.Tick += escapeTimer_Tick;
            // 
            // btnShop
            // 
            btnShop.Location = new Point(8, 150);
            btnShop.Name = "btnShop";
            btnShop.Size = new Size(454, 30);
            btnShop.TabIndex = 6;
            btnShop.Text = "Shop";
            btnShop.UseVisualStyleBackColor = true;
            btnShop.Click += btnShop_Click;
            // 
            // btnMutations
            // 
            btnMutations.Location = new Point(8, 186);
            btnMutations.Name = "btnMutations";
            btnMutations.Size = new Size(454, 30);
            btnMutations.TabIndex = 7;
            btnMutations.Text = "Mutations";
            btnMutations.UseVisualStyleBackColor = true;
            btnMutations.Click += btnMutations_Click;
            // 
            // pnlShop
            // 
            pnlShop.BackColor = SystemColors.GradientActiveCaption;
            pnlShop.BorderStyle = BorderStyle.FixedSingle;
            pnlShop.Controls.Add(lstShop);
            pnlShop.Controls.Add(btnBuyRod);
            pnlShop.Controls.Add(btnBuyBait);
            pnlShop.Controls.Add(btnCloseShop);
            pnlShop.Location = new Point(468, 78);
            pnlShop.Name = "pnlShop";
            pnlShop.Size = new Size(320, 360);
            pnlShop.TabIndex = 7;
            pnlShop.Visible = false;
            // 
            // lstShop
            // 
            lstShop.Location = new Point(10, 10);
            lstShop.Name = "lstShop";
            lstShop.Size = new Size(296, 214);
            lstShop.TabIndex = 0;
            // 
            // btnBuyRod
            // 
            btnBuyRod.Location = new Point(10, 240);
            btnBuyRod.Name = "btnBuyRod";
            btnBuyRod.Size = new Size(140, 30);
            btnBuyRod.TabIndex = 1;
            btnBuyRod.Text = "Buy Better Rod (50)";
            btnBuyRod.UseVisualStyleBackColor = true;
            btnBuyRod.Click += btnBuyRod_Click;
            // 
            // btnBuyBait
            // 
            btnBuyBait.Location = new Point(166, 240);
            btnBuyBait.Name = "btnBuyBait";
            btnBuyBait.Size = new Size(140, 30);
            btnBuyBait.TabIndex = 2;
            btnBuyBait.Text = "Buy Premium Bait (20)";
            btnBuyBait.UseVisualStyleBackColor = true;
            btnBuyBait.Click += btnBuyBait_Click;
            // 
            // btnCloseShop
            // 
            btnCloseShop.Location = new Point(10, 290);
            btnCloseShop.Name = "btnCloseShop";
            btnCloseShop.Size = new Size(296, 30);
            btnCloseShop.TabIndex = 3;
            btnCloseShop.Text = "Close Shop";
            btnCloseShop.UseVisualStyleBackColor = true;
            btnCloseShop.Click += btnCloseShop_Click;
            // 
            // pnlMutations
            // 
            pnlMutations.BackColor = SystemColors.GradientActiveCaption;
            pnlMutations.BorderStyle = BorderStyle.FixedSingle;
            pnlMutations.Controls.Add(lstMutations);
            pnlMutations.Controls.Add(btnCloseMutations);
            pnlMutations.Location = new Point(468, 78);
            pnlMutations.Name = "pnlMutations";
            pnlMutations.Size = new Size(320, 360);
            pnlMutations.TabIndex = 8;
            pnlMutations.Visible = false;
            // 
            // lstMutations
            // 
            lstMutations.Location = new Point(10, 10);
            lstMutations.Name = "lstMutations";
            lstMutations.Size = new Size(296, 259);
            lstMutations.TabIndex = 0;
            // 
            // btnCloseMutations
            // 
            btnCloseMutations.Location = new Point(10, 280);
            btnCloseMutations.Name = "btnCloseMutations";
            btnCloseMutations.Size = new Size(296, 30);
            btnCloseMutations.TabIndex = 1;
            btnCloseMutations.Text = "Close Mutations";
            btnCloseMutations.UseVisualStyleBackColor = true;
            btnCloseMutations.Click += btnCloseMutations_Click;
            // 
            // forgroundmainmenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HotTrack;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlShop);
            Controls.Add(pnlMutations);
            Controls.Add(btnShop);
            Controls.Add(btnMutations);
            Controls.Add(PictureWater);
            Controls.Add(lblMoney);
            Controls.Add(lblScore);
            Controls.Add(lblStatus);
            Controls.Add(btnReel);
            Controls.Add(btnCast);
            Name = "forgroundmainmenu";
            Text = "Fishing Game";
            ((System.ComponentModel.ISupportInitialize)PictureWater).EndInit();
            pnlShop.ResumeLayout(false);
            pnlMutations.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
