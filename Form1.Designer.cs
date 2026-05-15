namespace calc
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
            vivod = new Label();
            vvod = new Label();
            memory = new ListBox();
            button1 = new Button();
            proc = new Button();
            slash = new Button();
            seven = new Button();
            four = new Button();
            one = new Button();
            otricanie = new Button();
            CE = new Button();
            kvadrat = new Button();
            eight = new Button();
            five = new Button();
            two = new Button();
            zero = new Button();
            ravno = new Button();
            plus = new Button();
            minus = new Button();
            umnojenie = new Button();
            delenie = new Button();
            delete = new Button();
            zapytaya = new Button();
            three = new Button();
            six = new Button();
            nine = new Button();
            koren = new Button();
            C = new Button();
            SuspendLayout();
            // 
            // vivod
            // 
            vivod.AllowDrop = true;
            vivod.BackColor = SystemColors.ButtonHighlight;
            vivod.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            vivod.Location = new Point(12, 113);
            vivod.Name = "vivod";
            vivod.Size = new Size(394, 40);
            vivod.TabIndex = 0;
            vivod.TextAlign = ContentAlignment.MiddleRight;
            vivod.DragDrop += vivod_DragDrop;
            // 
            // vvod
            // 
            vvod.AllowDrop = true;
            vvod.BackColor = SystemColors.ButtonHighlight;
            vvod.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            vvod.Location = new Point(12, 64);
            vvod.Name = "vvod";
            vvod.Size = new Size(394, 40);
            vvod.TabIndex = 1;
            vvod.Text = "0";
            vvod.TextAlign = ContentAlignment.MiddleRight;
            vvod.DragDrop += vvod_DragDrop;
            vvod.DragEnter += vvod_DragEnter;
            // 
            // memory
            // 
            memory.AllowDrop = true;
            memory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            memory.FormattingEnabled = true;
            memory.ItemHeight = 21;
            memory.Location = new Point(412, 28);
            memory.Name = "memory";
            memory.Size = new Size(362, 634);
            memory.TabIndex = 2;
            memory.SelectedIndexChanged += memory_SelectedIndexChanged;
            memory.DoubleClick += memory_DoubleClick;
            memory.KeyDown += memory_KeyDown;
            memory.MouseDown += memory_MouseDown;
            // 
            // button1
            // 
            button1.Location = new Point(678, 693);
            button1.Name = "button1";
            button1.Size = new Size(96, 40);
            button1.TabIndex = 3;
            button1.Text = "очистка";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // proc
            // 
            proc.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            proc.Location = new Point(12, 174);
            proc.Name = "proc";
            proc.Size = new Size(81, 62);
            proc.TabIndex = 4;
            proc.Text = "%";
            proc.UseVisualStyleBackColor = true;
            proc.Click += proc_Click;
            // 
            // slash
            // 
            slash.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            slash.Location = new Point(12, 254);
            slash.Name = "slash";
            slash.Size = new Size(81, 62);
            slash.TabIndex = 5;
            slash.Text = "1/x";
            slash.UseVisualStyleBackColor = true;
            slash.Click += slash_Click;
            // 
            // seven
            // 
            seven.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            seven.Location = new Point(12, 338);
            seven.Name = "seven";
            seven.Size = new Size(81, 62);
            seven.TabIndex = 6;
            seven.Text = "7";
            seven.UseVisualStyleBackColor = true;
            seven.Click += zero_Click;
            // 
            // four
            // 
            four.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            four.Location = new Point(12, 422);
            four.Name = "four";
            four.Size = new Size(81, 62);
            four.TabIndex = 7;
            four.Text = "4";
            four.UseVisualStyleBackColor = true;
            four.Click += zero_Click;
            // 
            // one
            // 
            one.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            one.Location = new Point(12, 502);
            one.Name = "one";
            one.Size = new Size(81, 62);
            one.TabIndex = 8;
            one.Text = "1";
            one.UseVisualStyleBackColor = true;
            one.Click += zero_Click;
            // 
            // otricanie
            // 
            otricanie.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            otricanie.Location = new Point(12, 582);
            otricanie.Name = "otricanie";
            otricanie.Size = new Size(81, 62);
            otricanie.TabIndex = 9;
            otricanie.Text = "+/-";
            otricanie.UseVisualStyleBackColor = true;
            otricanie.Click += otricanie_Click;
            // 
            // CE
            // 
            CE.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            CE.Location = new Point(118, 174);
            CE.Name = "CE";
            CE.Size = new Size(81, 62);
            CE.TabIndex = 10;
            CE.Text = "CE";
            CE.UseVisualStyleBackColor = true;
            CE.Click += CE_Click;
            // 
            // kvadrat
            // 
            kvadrat.FlatStyle = FlatStyle.System;
            kvadrat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            kvadrat.Location = new Point(118, 254);
            kvadrat.Name = "kvadrat";
            kvadrat.Size = new Size(81, 62);
            kvadrat.TabIndex = 11;
            kvadrat.Text = "x^2";
            kvadrat.UseVisualStyleBackColor = true;
            kvadrat.Click += kvadrat_Click;
            // 
            // eight
            // 
            eight.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            eight.Location = new Point(118, 338);
            eight.Name = "eight";
            eight.Size = new Size(81, 62);
            eight.TabIndex = 12;
            eight.Text = "8";
            eight.UseVisualStyleBackColor = true;
            eight.Click += zero_Click;
            // 
            // five
            // 
            five.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            five.Location = new Point(118, 422);
            five.Name = "five";
            five.Size = new Size(81, 62);
            five.TabIndex = 13;
            five.Text = "5";
            five.UseVisualStyleBackColor = true;
            five.Click += zero_Click;
            // 
            // two
            // 
            two.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            two.Location = new Point(118, 502);
            two.Name = "two";
            two.Size = new Size(81, 62);
            two.TabIndex = 14;
            two.Text = "2";
            two.UseVisualStyleBackColor = true;
            two.Click += zero_Click;
            // 
            // zero
            // 
            zero.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            zero.Location = new Point(118, 582);
            zero.Name = "zero";
            zero.Size = new Size(81, 62);
            zero.TabIndex = 15;
            zero.Text = "0";
            zero.UseVisualStyleBackColor = true;
            zero.Click += zero_Click;
            // 
            // ravno
            // 
            ravno.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ravno.Location = new Point(325, 582);
            ravno.Name = "ravno";
            ravno.Size = new Size(81, 62);
            ravno.TabIndex = 27;
            ravno.Text = "=";
            ravno.UseVisualStyleBackColor = true;
            ravno.Click += ravno_Click;
            // 
            // plus
            // 
            plus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            plus.Location = new Point(325, 502);
            plus.Name = "plus";
            plus.Size = new Size(81, 62);
            plus.TabIndex = 26;
            plus.Text = "+";
            plus.UseVisualStyleBackColor = true;
            plus.Click += delenie_Click;
            // 
            // minus
            // 
            minus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            minus.Location = new Point(325, 422);
            minus.Name = "minus";
            minus.Size = new Size(81, 62);
            minus.TabIndex = 25;
            minus.Text = "-";
            minus.UseVisualStyleBackColor = true;
            minus.Click += delenie_Click;
            // 
            // umnojenie
            // 
            umnojenie.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            umnojenie.Location = new Point(325, 338);
            umnojenie.Name = "umnojenie";
            umnojenie.Size = new Size(81, 62);
            umnojenie.TabIndex = 24;
            umnojenie.Text = "*";
            umnojenie.UseVisualStyleBackColor = true;
            umnojenie.Click += delenie_Click;
            // 
            // delenie
            // 
            delenie.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            delenie.Location = new Point(325, 254);
            delenie.Name = "delenie";
            delenie.Size = new Size(81, 62);
            delenie.TabIndex = 23;
            delenie.Text = "/";
            delenie.UseVisualStyleBackColor = true;
            delenie.Click += delenie_Click;
            // 
            // delete
            // 
            delete.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            delete.Location = new Point(325, 174);
            delete.Name = "delete";
            delete.Size = new Size(81, 62);
            delete.TabIndex = 22;
            delete.Text = "delete";
            delete.UseVisualStyleBackColor = true;
            delete.Click += delete_Click;
            // 
            // zapytaya
            // 
            zapytaya.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            zapytaya.Location = new Point(219, 582);
            zapytaya.Name = "zapytaya";
            zapytaya.Size = new Size(81, 62);
            zapytaya.TabIndex = 21;
            zapytaya.Text = ",";
            zapytaya.UseVisualStyleBackColor = true;
            zapytaya.Click += zapytaya_Click;
            // 
            // three
            // 
            three.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            three.Location = new Point(219, 502);
            three.Name = "three";
            three.Size = new Size(81, 62);
            three.TabIndex = 20;
            three.Text = "3";
            three.UseVisualStyleBackColor = true;
            three.Click += zero_Click;
            // 
            // six
            // 
            six.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            six.Location = new Point(219, 422);
            six.Name = "six";
            six.Size = new Size(81, 62);
            six.TabIndex = 19;
            six.Text = "6";
            six.UseVisualStyleBackColor = true;
            six.Click += zero_Click;
            // 
            // nine
            // 
            nine.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            nine.Location = new Point(219, 338);
            nine.Name = "nine";
            nine.Size = new Size(81, 62);
            nine.TabIndex = 18;
            nine.Text = "9";
            nine.UseVisualStyleBackColor = true;
            nine.Click += zero_Click;
            // 
            // koren
            // 
            koren.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            koren.Location = new Point(219, 254);
            koren.Name = "koren";
            koren.Size = new Size(81, 62);
            koren.TabIndex = 17;
            koren.Text = "√";
            koren.UseVisualStyleBackColor = true;
            koren.Click += koren_Click;
            // 
            // C
            // 
            C.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            C.Location = new Point(219, 174);
            C.Name = "C";
            C.Size = new Size(81, 62);
            C.TabIndex = 16;
            C.Text = "C";
            C.UseVisualStyleBackColor = true;
            C.Click += C_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 745);
            Controls.Add(ravno);
            Controls.Add(plus);
            Controls.Add(minus);
            Controls.Add(umnojenie);
            Controls.Add(delenie);
            Controls.Add(delete);
            Controls.Add(zapytaya);
            Controls.Add(three);
            Controls.Add(six);
            Controls.Add(nine);
            Controls.Add(koren);
            Controls.Add(C);
            Controls.Add(zero);
            Controls.Add(two);
            Controls.Add(five);
            Controls.Add(eight);
            Controls.Add(kvadrat);
            Controls.Add(CE);
            Controls.Add(otricanie);
            Controls.Add(one);
            Controls.Add(four);
            Controls.Add(seven);
            Controls.Add(slash);
            Controls.Add(proc);
            Controls.Add(button1);
            Controls.Add(memory);
            Controls.Add(vvod);
            Controls.Add(vivod);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Label vivod;
        private Label vvod;
        private ListBox memory;
        private Button button1;
        private Button proc;
        private Button slash;
        private Button seven;
        private Button four;
        private Button one;
        private Button otricanie;
        private Button CE;
        private Button kvadrat;
        private Button eight;
        private Button five;
        private Button two;
        private Button zero;
        private Button ravno;
        private Button plus;
        private Button minus;
        private Button umnojenie;
        private Button delenie;
        private Button delete;
        private Button zapytaya;
        private Button three;
        private Button six;
        private Button nine;
        private Button koren;
        private Button C;
    }
}
