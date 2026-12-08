namespace ExInvDataConvertTool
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
            button1 = new Button();
            label1 = new Label();
            chkShippingLine = new CheckBox();
            chkVessel = new CheckBox();
            chkImpExpInfo = new CheckBox();
            chkWorkResult = new CheckBox();
            chkYardStock = new CheckBox();
            button2 = new Button();
            groupBox1 = new GroupBox();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            radioButton4 = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(56, 38);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(86, 31);
            button1.TabIndex = 0;
            button1.Text = "実行";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 174);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 1;
            label1.Text = "停止中";
            // 
            // chkShippingLine
            // 
            chkShippingLine.AutoSize = true;
            chkShippingLine.Location = new Point(195, 12);
            chkShippingLine.Name = "chkShippingLine";
            chkShippingLine.Size = new Size(91, 24);
            chkShippingLine.TabIndex = 2;
            chkShippingLine.Text = "船社マスタ";
            chkShippingLine.UseVisualStyleBackColor = true;
            // 
            // chkVessel
            // 
            chkVessel.AutoSize = true;
            chkVessel.Location = new Point(195, 42);
            chkVessel.Name = "chkVessel";
            chkVessel.Size = new Size(91, 24);
            chkVessel.TabIndex = 3;
            chkVessel.Text = "本船マスタ";
            chkVessel.UseVisualStyleBackColor = true;
            // 
            // chkImpExpInfo
            // 
            chkImpExpInfo.AutoSize = true;
            chkImpExpInfo.Checked = true;
            chkImpExpInfo.CheckState = CheckState.Checked;
            chkImpExpInfo.Location = new Point(195, 72);
            chkImpExpInfo.Name = "chkImpExpInfo";
            chkImpExpInfo.Size = new Size(126, 24);
            chkImpExpInfo.TabIndex = 4;
            chkImpExpInfo.Text = "輸入・輸出情報";
            chkImpExpInfo.UseVisualStyleBackColor = true;
            // 
            // chkWorkResult
            // 
            chkWorkResult.AutoSize = true;
            chkWorkResult.Checked = true;
            chkWorkResult.CheckState = CheckState.Checked;
            chkWorkResult.Location = new Point(195, 102);
            chkWorkResult.Name = "chkWorkResult";
            chkWorkResult.Size = new Size(88, 24);
            chkWorkResult.TabIndex = 5;
            chkWorkResult.Text = "作業実績";
            chkWorkResult.UseVisualStyleBackColor = true;
            // 
            // chkYardStock
            // 
            chkYardStock.AutoSize = true;
            chkYardStock.Checked = true;
            chkYardStock.CheckState = CheckState.Checked;
            chkYardStock.Location = new Point(195, 132);
            chkYardStock.Name = "chkYardStock";
            chkYardStock.Size = new Size(88, 24);
            chkYardStock.TabIndex = 6;
            chkYardStock.Text = "在庫情報";
            chkYardStock.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(56, 102);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(86, 31);
            button2.TabIndex = 7;
            button2.Text = "削除だけ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton4);
            groupBox1.Controls.Add(radioButton3);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Location = new Point(372, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(205, 174);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "接続先";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(23, 126);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(57, 24);
            radioButton3.TabIndex = 2;
            radioButton3.Text = "本番";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(23, 96);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(59, 24);
            radioButton2.TabIndex = 1;
            radioButton2.Text = "テスト";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(23, 36);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(71, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "ローカル";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(23, 66);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(87, 24);
            radioButton4.TabIndex = 3;
            radioButton4.Text = "社内検証";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 259);
            Controls.Add(groupBox1);
            Controls.Add(button2);
            Controls.Add(chkYardStock);
            Controls.Add(chkWorkResult);
            Controls.Add(chkImpExpInfo);
            Controls.Add(chkVessel);
            Controls.Add(chkShippingLine);
            Controls.Add(label1);
            Controls.Add(button1);
            Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "データ移行ツール";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private CheckBox chkShippingLine;
        private CheckBox chkVessel;
        private CheckBox chkImpExpInfo;
        private CheckBox chkWorkResult;
        private CheckBox chkYardStock;
        private Button button2;
        private GroupBox groupBox1;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private RadioButton radioButton4;
    }
}