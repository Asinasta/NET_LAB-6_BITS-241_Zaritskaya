namespace NET_LAB_6_BITS_241_Zaritskaya
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBoxPeople = new System.Windows.Forms.ListBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblYoungest = new System.Windows.Forms.Label();
            this.lblOldest = new System.Windows.Forms.Label();
            this.lblAverageAge = new System.Windows.Forms.Label();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnSortAge = new System.Windows.Forms.Button();
            this.btnSortLastName = new System.Windows.Forms.Button();
            this.btnFindByAgeRange = new System.Windows.Forms.Button();
            this.btnFindByLastName = new System.Windows.Forms.Button();
            this.btnFindByAge = new System.Windows.Forms.Button();
            this.txtSearchLastName = new System.Windows.Forms.TextBox();
            this.txtMinAge = new System.Windows.Forms.TextBox();
            this.txtMaxAge = new System.Windows.Forms.TextBox();
            this.txtNewEmail = new System.Windows.Forms.TextBox();
            this.txtSearchAge = new System.Windows.Forms.TextBox();
            this.btnSortFirstName = new System.Windows.Forms.Button();
            this.btnUpdateEmail = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnRemoveSelected = new System.Windows.Forms.Button();
            this.btnAddPerson = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBoxPeople
            // 
            this.listBoxPeople.FormattingEnabled = true;
            this.listBoxPeople.Location = new System.Drawing.Point(4, 251);
            this.listBoxPeople.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxPeople.Name = "listBoxPeople";
            this.listBoxPeople.Size = new System.Drawing.Size(592, 147);
            this.listBoxPeople.TabIndex = 26;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label13);
            this.tabPage3.Controls.Add(this.label12);
            this.tabPage3.Controls.Add(this.label11);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.lblTotalCount);
            this.tabPage3.Controls.Add(this.lblAverageAge);
            this.tabPage3.Controls.Add(this.lblOldest);
            this.tabPage3.Controls.Add(this.lblYoungest);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(594, 224);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Статистика";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblYoungest
            // 
            this.lblYoungest.AutoSize = true;
            this.lblYoungest.Location = new System.Drawing.Point(170, 175);
            this.lblYoungest.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblYoungest.Name = "lblYoungest";
            this.lblYoungest.Size = new System.Drawing.Size(35, 13);
            this.lblYoungest.TabIndex = 8;
            this.lblYoungest.Text = "label3";
            // 
            // lblOldest
            // 
            this.lblOldest.AutoSize = true;
            this.lblOldest.Location = new System.Drawing.Point(170, 125);
            this.lblOldest.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOldest.Name = "lblOldest";
            this.lblOldest.Size = new System.Drawing.Size(35, 13);
            this.lblOldest.TabIndex = 7;
            this.lblOldest.Text = "label2";
            // 
            // lblAverageAge
            // 
            this.lblAverageAge.AutoSize = true;
            this.lblAverageAge.Location = new System.Drawing.Point(170, 75);
            this.lblAverageAge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAverageAge.Name = "lblAverageAge";
            this.lblAverageAge.Size = new System.Drawing.Size(35, 13);
            this.lblAverageAge.TabIndex = 6;
            this.lblAverageAge.Text = "label1";
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Location = new System.Drawing.Point(170, 25);
            this.lblTotalCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(35, 13);
            this.lblTotalCount.TabIndex = 5;
            this.lblTotalCount.Text = "label1";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(24, 25);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(109, 13);
            this.label10.TabIndex = 9;
            this.label10.Text = "Всего человек в БД";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(24, 75);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(94, 13);
            this.label11.TabIndex = 10;
            this.label11.Text = "Средний возраст";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(24, 125);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(88, 13);
            this.label12.TabIndex = 11;
            this.label12.Text = "Самый старший";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(24, 175);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(91, 13);
            this.label13.TabIndex = 12;
            this.label13.Text = "Самый младший";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.btnUpdateEmail);
            this.tabPage2.Controls.Add(this.btnSortFirstName);
            this.tabPage2.Controls.Add(this.txtSearchAge);
            this.tabPage2.Controls.Add(this.txtNewEmail);
            this.tabPage2.Controls.Add(this.txtMaxAge);
            this.tabPage2.Controls.Add(this.txtMinAge);
            this.tabPage2.Controls.Add(this.txtSearchLastName);
            this.tabPage2.Controls.Add(this.btnFindByAge);
            this.tabPage2.Controls.Add(this.btnFindByLastName);
            this.tabPage2.Controls.Add(this.btnFindByAgeRange);
            this.tabPage2.Controls.Add(this.btnSortLastName);
            this.tabPage2.Controls.Add(this.btnSortAge);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(594, 224);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Поиск и сортировка";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSortAge
            // 
            this.btnSortAge.Location = new System.Drawing.Point(404, 80);
            this.btnSortAge.Margin = new System.Windows.Forms.Padding(2);
            this.btnSortAge.Name = "btnSortAge";
            this.btnSortAge.Size = new System.Drawing.Size(150, 23);
            this.btnSortAge.TabIndex = 34;
            this.btnSortAge.Text = "Сортировка по возрасту";
            this.btnSortAge.UseVisualStyleBackColor = true;
            this.btnSortAge.Click += new System.EventHandler(this.btnSortAge_Click);
            // 
            // btnSortLastName
            // 
            this.btnSortLastName.Location = new System.Drawing.Point(404, 50);
            this.btnSortLastName.Margin = new System.Windows.Forms.Padding(2);
            this.btnSortLastName.Name = "btnSortLastName";
            this.btnSortLastName.Size = new System.Drawing.Size(150, 23);
            this.btnSortLastName.TabIndex = 33;
            this.btnSortLastName.Text = "Сортировка по фамилии";
            this.btnSortLastName.UseVisualStyleBackColor = true;
            this.btnSortLastName.Click += new System.EventHandler(this.btnSortLastName_Click);
            // 
            // btnFindByAgeRange
            // 
            this.btnFindByAgeRange.Location = new System.Drawing.Point(36, 113);
            this.btnFindByAgeRange.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindByAgeRange.Name = "btnFindByAgeRange";
            this.btnFindByAgeRange.Size = new System.Drawing.Size(308, 23);
            this.btnFindByAgeRange.TabIndex = 32;
            this.btnFindByAgeRange.Text = "Поиск по возрастному диапазону";
            this.btnFindByAgeRange.UseVisualStyleBackColor = true;
            this.btnFindByAgeRange.Click += new System.EventHandler(this.btnFindByAgeRange_Click);
            // 
            // btnFindByLastName
            // 
            this.btnFindByLastName.Location = new System.Drawing.Point(224, 20);
            this.btnFindByLastName.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindByLastName.Name = "btnFindByLastName";
            this.btnFindByLastName.Size = new System.Drawing.Size(120, 23);
            this.btnFindByLastName.TabIndex = 31;
            this.btnFindByLastName.Text = "Поиск по фамилии";
            this.btnFindByLastName.UseVisualStyleBackColor = true;
            this.btnFindByLastName.Click += new System.EventHandler(this.btnFindByLastName_Click);
            // 
            // btnFindByAge
            // 
            this.btnFindByAge.Location = new System.Drawing.Point(224, 50);
            this.btnFindByAge.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindByAge.Name = "btnFindByAge";
            this.btnFindByAge.Size = new System.Drawing.Size(120, 23);
            this.btnFindByAge.TabIndex = 30;
            this.btnFindByAge.Text = "Поиск по возрасту";
            this.btnFindByAge.UseVisualStyleBackColor = true;
            this.btnFindByAge.Click += new System.EventHandler(this.btnFindByAge_Click);
            // 
            // txtSearchLastName
            // 
            this.txtSearchLastName.Location = new System.Drawing.Point(94, 20);
            this.txtSearchLastName.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchLastName.Name = "txtSearchLastName";
            this.txtSearchLastName.Size = new System.Drawing.Size(90, 20);
            this.txtSearchLastName.TabIndex = 35;
            // 
            // txtMinAge
            // 
            this.txtMinAge.Location = new System.Drawing.Point(134, 82);
            this.txtMinAge.Margin = new System.Windows.Forms.Padding(2);
            this.txtMinAge.Name = "txtMinAge";
            this.txtMinAge.Size = new System.Drawing.Size(50, 20);
            this.txtMinAge.TabIndex = 36;
            // 
            // txtMaxAge
            // 
            this.txtMaxAge.Location = new System.Drawing.Point(294, 82);
            this.txtMaxAge.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaxAge.Name = "txtMaxAge";
            this.txtMaxAge.Size = new System.Drawing.Size(50, 20);
            this.txtMaxAge.TabIndex = 37;
            // 
            // txtNewEmail
            // 
            this.txtNewEmail.Location = new System.Drawing.Point(36, 190);
            this.txtNewEmail.Margin = new System.Windows.Forms.Padding(2);
            this.txtNewEmail.Name = "txtNewEmail";
            this.txtNewEmail.Size = new System.Drawing.Size(308, 20);
            this.txtNewEmail.TabIndex = 38;
            // 
            // txtSearchAge
            // 
            this.txtSearchAge.Location = new System.Drawing.Point(94, 53);
            this.txtSearchAge.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchAge.Name = "txtSearchAge";
            this.txtSearchAge.Size = new System.Drawing.Size(90, 20);
            this.txtSearchAge.TabIndex = 39;
            // 
            // btnSortFirstName
            // 
            this.btnSortFirstName.Location = new System.Drawing.Point(404, 20);
            this.btnSortFirstName.Margin = new System.Windows.Forms.Padding(2);
            this.btnSortFirstName.Name = "btnSortFirstName";
            this.btnSortFirstName.Size = new System.Drawing.Size(150, 23);
            this.btnSortFirstName.TabIndex = 40;
            this.btnSortFirstName.Text = "Сортировка по имени";
            this.btnSortFirstName.UseVisualStyleBackColor = true;
            this.btnSortFirstName.Click += new System.EventHandler(this.btnSortFirstName_Click);
            // 
            // btnUpdateEmail
            // 
            this.btnUpdateEmail.Location = new System.Drawing.Point(404, 190);
            this.btnUpdateEmail.Margin = new System.Windows.Forms.Padding(2);
            this.btnUpdateEmail.Name = "btnUpdateEmail";
            this.btnUpdateEmail.Size = new System.Drawing.Size(150, 23);
            this.btnUpdateEmail.TabIndex = 41;
            this.btnUpdateEmail.Text = "Обновить почту";
            this.btnUpdateEmail.UseVisualStyleBackColor = true;
            this.btnUpdateEmail.Click += new System.EventHandler(this.btnUpdateEmail_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(33, 55);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 13);
            this.label5.TabIndex = 42;
            this.label5.Text = "Возраст";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 43;
            this.label6.Text = "Фамилия";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(33, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(20, 13);
            this.label7.TabIndex = 44;
            this.label7.Text = "От";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(236, 85);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(22, 13);
            this.label8.TabIndex = 45;
            this.label8.Text = "До";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(33, 160);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(104, 13);
            this.label9.TabIndex = 46;
            this.label9.Text = "Новая почта (Email)";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.btnAddPerson);
            this.tabPage1.Controls.Add(this.btnRemoveSelected);
            this.tabPage1.Controls.Add(this.btnClearAll);
            this.tabPage1.Controls.Add(this.txtEmail);
            this.tabPage1.Controls.Add(this.txtAge);
            this.tabPage1.Controls.Add(this.txtLastName);
            this.tabPage1.Controls.Add(this.txtFirstName);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(594, 224);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Управление";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(120, 22);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(2);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(200, 20);
            this.txtFirstName.TabIndex = 19;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(120, 71);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(2);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(200, 20);
            this.txtLastName.TabIndex = 20;
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(120, 123);
            this.txtAge.Margin = new System.Windows.Forms.Padding(2);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(200, 20);
            this.txtAge.TabIndex = 21;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(120, 173);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 20);
            this.txtEmail.TabIndex = 22;
            // 
            // btnClearAll
            // 
            this.btnClearAll.Location = new System.Drawing.Point(390, 170);
            this.btnClearAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(100, 23);
            this.btnClearAll.TabIndex = 25;
            this.btnClearAll.Text = "Очистить";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // btnRemoveSelected
            // 
            this.btnRemoveSelected.Location = new System.Drawing.Point(390, 120);
            this.btnRemoveSelected.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemoveSelected.Name = "btnRemoveSelected";
            this.btnRemoveSelected.Size = new System.Drawing.Size(100, 23);
            this.btnRemoveSelected.TabIndex = 24;
            this.btnRemoveSelected.Text = "Убрать";
            this.btnRemoveSelected.UseVisualStyleBackColor = true;
            this.btnRemoveSelected.Click += new System.EventHandler(this.btnRemoveSelected_Click);
            // 
            // btnAddPerson
            // 
            this.btnAddPerson.Location = new System.Drawing.Point(390, 68);
            this.btnAddPerson.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddPerson.Name = "btnAddPerson";
            this.btnAddPerson.Size = new System.Drawing.Size(100, 23);
            this.btnAddPerson.TabIndex = 23;
            this.btnAddPerson.Text = "Добавить";
            this.btnAddPerson.UseVisualStyleBackColor = true;
            this.btnAddPerson.Click += new System.EventHandler(this.btnAddPerson_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 26;
            this.label1.Text = "Имя";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 28;
            this.label3.Text = "Возраст";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(40, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 29;
            this.label4.Text = "Почта";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 30;
            this.label2.Text = "Фамилия";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(0, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(602, 250);
            this.tabControl1.TabIndex = 24;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(599, 411);
            this.Controls.Add(this.listBoxPeople);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(615, 450);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(615, 450);
            this.Name = "Form1";
            this.Text = "Лабораторная работа №6";
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listBoxPeople;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblAverageAge;
        private System.Windows.Forms.Label lblOldest;
        private System.Windows.Forms.Label lblYoungest;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnUpdateEmail;
        private System.Windows.Forms.Button btnSortFirstName;
        private System.Windows.Forms.TextBox txtSearchAge;
        private System.Windows.Forms.TextBox txtNewEmail;
        private System.Windows.Forms.TextBox txtMaxAge;
        private System.Windows.Forms.TextBox txtMinAge;
        private System.Windows.Forms.TextBox txtSearchLastName;
        private System.Windows.Forms.Button btnFindByAge;
        private System.Windows.Forms.Button btnFindByLastName;
        private System.Windows.Forms.Button btnFindByAgeRange;
        private System.Windows.Forms.Button btnSortLastName;
        private System.Windows.Forms.Button btnSortAge;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddPerson;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TabControl tabControl1;
    }
}

