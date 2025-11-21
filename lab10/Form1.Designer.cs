namespace lab10
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.nud_N = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.X0_dgv = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxEps = new System.Windows.Forms.TextBox();
            this.textBoxKmax = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Xres_dgv = new System.Windows.Forms.DataGridView();
            this.textBoxIter = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonSolve = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nud_N)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.X0_dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Xres_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Оберіть розмірність СНР";
            // 
            // nud_N
            // 
            this.nud_N.Location = new System.Drawing.Point(213, 41);
            this.nud_N.Name = "nud_N";
            this.nud_N.Size = new System.Drawing.Size(51, 22);
            this.nud_N.TabIndex = 1;
            this.nud_N.ValueChanged += new System.EventHandler(this.nud_N_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(39, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(357, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Введіть елементи вектора початкових умов Х0";
            // 
            // X0_dgv
            // 
            this.X0_dgv.AllowUserToAddRows = false;
            this.X0_dgv.AllowUserToDeleteRows = false;
            this.X0_dgv.AllowUserToResizeColumns = false;
            this.X0_dgv.AllowUserToResizeRows = false;
            this.X0_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.X0_dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.X0_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.X0_dgv.ColumnHeadersVisible = false;
            this.X0_dgv.Location = new System.Drawing.Point(46, 167);
            this.X0_dgv.Name = "X0_dgv";
            this.X0_dgv.RowHeadersVisible = false;
            this.X0_dgv.RowHeadersWidth = 51;
            this.X0_dgv.RowTemplate.Height = 24;
            this.X0_dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.X0_dgv.Size = new System.Drawing.Size(337, 181);
            this.X0_dgv.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(436, 167);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(212, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Введіть необхідні занчення";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(419, 217);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Точність Eps=";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(470, 270);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 16);
            this.label5.TabIndex = 6;
            this.label5.Text = "Kmax=";
            // 
            // textBoxEps
            // 
            this.textBoxEps.Location = new System.Drawing.Point(541, 215);
            this.textBoxEps.Name = "textBoxEps";
            this.textBoxEps.Size = new System.Drawing.Size(100, 22);
            this.textBoxEps.TabIndex = 7;
            // 
            // textBoxKmax
            // 
            this.textBoxKmax.Location = new System.Drawing.Point(542, 278);
            this.textBoxKmax.Name = "textBoxKmax";
            this.textBoxKmax.Size = new System.Drawing.Size(100, 22);
            this.textBoxKmax.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(785, 121);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(196, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = " Вектор розв\'язку СНР Х*";
            // 
            // Xres_dgv
            // 
            this.Xres_dgv.AllowUserToAddRows = false;
            this.Xres_dgv.AllowUserToDeleteRows = false;
            this.Xres_dgv.AllowUserToResizeColumns = false;
            this.Xres_dgv.AllowUserToResizeRows = false;
            this.Xres_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Xres_dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Xres_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Xres_dgv.ColumnHeadersVisible = false;
            this.Xres_dgv.Location = new System.Drawing.Point(774, 167);
            this.Xres_dgv.Name = "Xres_dgv";
            this.Xres_dgv.ReadOnly = true;
            this.Xres_dgv.RowHeadersVisible = false;
            this.Xres_dgv.RowHeadersWidth = 51;
            this.Xres_dgv.RowTemplate.Height = 24;
            this.Xres_dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.Xres_dgv.Size = new System.Drawing.Size(266, 180);
            this.Xres_dgv.TabIndex = 10;
            // 
            // textBoxIter
            // 
            this.textBoxIter.Location = new System.Drawing.Point(909, 364);
            this.textBoxIter.Name = "textBoxIter";
            this.textBoxIter.Size = new System.Drawing.Size(100, 22);
            this.textBoxIter.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(833, 370);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "N_Iter=";
            // 
            // buttonSolve
            // 
            this.buttonSolve.Location = new System.Drawing.Point(161, 386);
            this.buttonSolve.Name = "buttonSolve";
            this.buttonSolve.Size = new System.Drawing.Size(121, 31);
            this.buttonSolve.TabIndex = 13;
            this.buttonSolve.Text = "Розв\'язати";
            this.buttonSolve.UseVisualStyleBackColor = true;
            this.buttonSolve.Click += new System.EventHandler(this.buttonSolve_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(301, 386);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(121, 31);
            this.buttonClear.TabIndex = 14;
            this.buttonClear.Text = "Очистити";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(439, 386);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(121, 31);
            this.buttonExit.TabIndex = 15;
            this.buttonExit.Text = "Завершити";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 450);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonSolve);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBoxIter);
            this.Controls.Add(this.Xres_dgv);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBoxKmax);
            this.Controls.Add(this.textBoxEps);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.X0_dgv);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nud_N);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "KVY_Метод Ньютона для розв’язування СНР";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Click += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nud_N)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.X0_dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Xres_dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_N;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView X0_dgv;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxEps;
        private System.Windows.Forms.TextBox textBoxKmax;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView Xres_dgv;
        private System.Windows.Forms.TextBox textBoxIter;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonSolve;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonExit;
    }
}

