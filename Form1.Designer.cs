namespace Assignment_4._1._2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Label lblResultLabel;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblA = new Label();
            lblB = new Label();
            txtA = new TextBox();
            txtB = new TextBox();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();
            lblResultLabel = new Label();
            txtResult = new TextBox();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Location = new Point(31, 37);
            lblA.Margin = new Padding(4, 0, 4, 0);
            lblA.Name = "lblA";
            lblA.Size = new Size(98, 25);
            lblA.TabIndex = 0;
            lblA.Text = "Number A:";
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Location = new Point(31, 102);
            lblB.Margin = new Padding(4, 0, 4, 0);
            lblB.Name = "lblB";
            lblB.Size = new Size(96, 25);
            lblB.TabIndex = 1;
            lblB.Text = "Number B:";
            // 
            // txtA
            // 
            txtA.Location = new Point(143, 32);
            txtA.Margin = new Padding(4, 5, 4, 5);
            txtA.Name = "txtA";
            txtA.Size = new Size(90, 31);
            txtA.TabIndex = 2;
            // 
            // txtB
            // 
            txtB.Location = new Point(143, 97);
            txtB.Margin = new Padding(4, 5, 4, 5);
            txtB.Name = "txtB";
            txtB.Size = new Size(90, 31);
            txtB.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(31, 170);
            btnAdd.Margin = new Padding(4, 5, 4, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(86, 50);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.Location = new Point(126, 170);
            btnSubtract.Margin = new Padding(4, 5, 4, 5);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(107, 50);
            btnSubtract.TabIndex = 5;
            btnSubtract.Text = "Subtract";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(241, 170);
            btnMultiply.Margin = new Padding(4, 5, 4, 5);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(107, 50);
            btnMultiply.TabIndex = 6;
            btnMultiply.Text = "Multiply";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(357, 170);
            btnDivide.Margin = new Padding(4, 5, 4, 5);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(107, 50);
            btnDivide.TabIndex = 7;
            btnDivide.Text = "Divide";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += btnDivide_Click;
            // 
            // lblResultLabel
            // 
            lblResultLabel.AutoSize = true;
            lblResultLabel.Location = new Point(31, 262);
            lblResultLabel.Margin = new Padding(4, 0, 4, 0);
            lblResultLabel.Name = "lblResultLabel";
            lblResultLabel.Size = new Size(63, 25);
            lblResultLabel.TabIndex = 8;
            lblResultLabel.Text = "Result:";
            // 
            // txtResult
            // 
            txtResult.Location = new Point(143, 257);
            txtResult.Margin = new Padding(4, 5, 4, 5);
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(320, 31);
            txtResult.TabIndex = 9;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(31, 327);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(107, 50);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear (Esc)";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AcceptButton = btnAdd;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClear;
            ClientSize = new Size(526, 448);
            Controls.Add(btnClear);
            Controls.Add(txtResult);
            Controls.Add(lblResultLabel);
            Controls.Add(btnDivide);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(lblB);
            Controls.Add(lblA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bradley's Calculator";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
