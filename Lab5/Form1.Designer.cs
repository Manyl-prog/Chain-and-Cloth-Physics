namespace Lab5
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
            ChainBtn = new Button();
            ClothBtn = new Button();
            ColliderBtn = new Button();
            ColliderOffBtn = new Button();
            SuspendLayout();
            // 
            // ChainBtn
            // 
            ChainBtn.Location = new Point(12, 850);
            ChainBtn.Name = "ChainBtn";
            ChainBtn.Size = new Size(147, 38);
            ChainBtn.TabIndex = 0;
            ChainBtn.Text = "Создать цепь";
            ChainBtn.UseVisualStyleBackColor = true;
            ChainBtn.Click += ChainBtn_Click;
            // 
            // ClothBtn
            // 
            ClothBtn.Location = new Point(165, 850);
            ClothBtn.Name = "ClothBtn";
            ClothBtn.Size = new Size(147, 38);
            ClothBtn.TabIndex = 1;
            ClothBtn.Text = "Создать ткань";
            ClothBtn.UseVisualStyleBackColor = true;
            ClothBtn.Click += ClothBtn_Click;
            // 
            // ColliderBtn
            // 
            ColliderBtn.Location = new Point(318, 850);
            ColliderBtn.Name = "ColliderBtn";
            ColliderBtn.Size = new Size(147, 38);
            ColliderBtn.TabIndex = 2;
            ColliderBtn.Text = "Создать коллайдер";
            ColliderBtn.UseVisualStyleBackColor = true;
            ColliderBtn.Click += ColliderBtn_Click;
            // 
            // ColliderOffBtn
            // 
            ColliderOffBtn.Location = new Point(471, 850);
            ColliderOffBtn.Name = "ColliderOffBtn";
            ColliderOffBtn.Size = new Size(147, 38);
            ColliderOffBtn.TabIndex = 3;
            ColliderOffBtn.Text = "Убрать коллайдер";
            ColliderOffBtn.UseVisualStyleBackColor = true;
            ColliderOffBtn.Click += ColliderOffBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1500, 900);
            Controls.Add(ColliderOffBtn);
            Controls.Add(ColliderBtn);
            Controls.Add(ClothBtn);
            Controls.Add(ChainBtn);
            Name = "Form1";
            Text = "Chain Physics";
            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;


            KeyPreview = true;
            KeyDown += Form1_KeyDown;
            ResumeLayout(false);
        }

        #endregion

        private Button ChainBtn;
        private Button ClothBtn;
        private Button ColliderBtn;
        private Button ColliderOffBtn;
    }
}
