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
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblAverageAge = new System.Windows.Forms.Label();
            this.lblOldest = new System.Windows.Forms.Label();
            this.lblYoungest = new System.Windows.Forms.Label();
            this.btnAddPerson = new System.Windows.Forms.Button();
            this.btnRemoveSelected = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnFindByAge = new System.Windows.Forms.Button();
            this.btnFindByLastName = new System.Windows.Forms.Button();
            this.btnFindByAgeRange = new System.Windows.Forms.Button();
            this.btnSortLastName = new System.Windows.Forms.Button();
            this.btnSortAge = new System.Windows.Forms.Button();
            this.btnSortFirstName = new System.Windows.Forms.Button();
            this.btnUpdateEmail = new System.Windows.Forms.Button();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSearchLastName = new System.Windows.Forms.TextBox();
            this.txtMinAge = new System.Windows.Forms.TextBox();
            this.txtMaxAge = new System.Windows.Forms.TextBox();
            this.txtNewEmail = new System.Windows.Forms.TextBox();
            this.txtSearchAge = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // listBoxPeople
            // 
            this.listBoxPeople.FormattingEnabled = true;
            this.listBoxPeople.ItemHeight = 16;
            this.listBoxPeople.Location = new System.Drawing.Point(185, 100);
            this.listBoxPeople.Name = "listBoxPeople";
            this.listBoxPeople.Size = new System.Drawing.Size(120, 84);
            this.listBoxPeople.TabIndex = 0;
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Location = new System.Drawing.Point(32, 27);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(44, 16);
            this.lblTotalCount.TabIndex = 1;
            this.lblTotalCount.Text = "label1";
            // 
            // lblAverageAge
            // 
            this.lblAverageAge.AutoSize = true;
            this.lblAverageAge.Location = new System.Drawing.Point(35, 68);
            this.lblAverageAge.Name = "lblAverageAge";
            this.lblAverageAge.Size = new System.Drawing.Size(44, 16);
            this.lblAverageAge.TabIndex = 2;
            this.lblAverageAge.Text = "label1";
            // 
            // lblOldest
            // 
            this.lblOldest.AutoSize = true;
            this.lblOldest.Location = new System.Drawing.Point(35, 113);
            this.lblOldest.Name = "lblOldest";
            this.lblOldest.Size = new System.Drawing.Size(44, 16);
            this.lblOldest.TabIndex = 3;
            this.lblOldest.Text = "label2";
            // 
            // lblYoungest
            // 
            this.lblYoungest.AutoSize = true;
            this.lblYoungest.Location = new System.Drawing.Point(35, 151);
            this.lblYoungest.Name = "lblYoungest";
            this.lblYoungest.Size = new System.Drawing.Size(44, 16);
            this.lblYoungest.TabIndex = 4;
            this.lblYoungest.Text = "label3";
            // 
            // btnAddPerson
            // 
            this.btnAddPerson.Location = new System.Drawing.Point(470, 100);
            this.btnAddPerson.Name = "btnAddPerson";
            this.btnAddPerson.Size = new System.Drawing.Size(84, 28);
            this.btnAddPerson.TabIndex = 5;
            this.btnAddPerson.Text = "Добавить";
            this.btnAddPerson.UseVisualStyleBackColor = true;
            this.btnAddPerson.Click += new System.EventHandler(this.btnAddPerson_Click);
            // 
            // btnRemoveSelected
            // 
            this.btnRemoveSelected.Location = new System.Drawing.Point(470, 134);
            this.btnRemoveSelected.Name = "btnRemoveSelected";
            this.btnRemoveSelected.Size = new System.Drawing.Size(84, 28);
            this.btnRemoveSelected.TabIndex = 6;
            this.btnRemoveSelected.Text = "Убрать";
            this.btnRemoveSelected.UseVisualStyleBackColor = true;
            this.btnRemoveSelected.Click += new System.EventHandler(this.btnRemoveSelected_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.Location = new System.Drawing.Point(470, 168);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(84, 28);
            this.btnClearAll.TabIndex = 7;
            this.btnClearAll.Text = "Очистить";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // btnFindByAge
            // 
            this.btnFindByAge.Location = new System.Drawing.Point(470, 202);
            this.btnFindByAge.Name = "btnFindByAge";
            this.btnFindByAge.Size = new System.Drawing.Size(160, 28);
            this.btnFindByAge.TabIndex = 8;
            this.btnFindByAge.Text = "Поиск по возрасту";
            this.btnFindByAge.UseVisualStyleBackColor = true;
            this.btnFindByAge.Click += new System.EventHandler(this.btnFindByAge_Click);
            // 
            // btnFindByLastName
            // 
            this.btnFindByLastName.Location = new System.Drawing.Point(470, 236);
            this.btnFindByLastName.Name = "btnFindByLastName";
            this.btnFindByLastName.Size = new System.Drawing.Size(160, 28);
            this.btnFindByLastName.TabIndex = 9;
            this.btnFindByLastName.Text = "Поиск по фамилии";
            this.btnFindByLastName.UseVisualStyleBackColor = true;
            this.btnFindByLastName.Click += new System.EventHandler(this.btnFindByLastName_Click);
            // 
            // btnFindByAgeRange
            // 
            this.btnFindByAgeRange.Location = new System.Drawing.Point(470, 270);
            this.btnFindByAgeRange.Name = "btnFindByAgeRange";
            this.btnFindByAgeRange.Size = new System.Drawing.Size(292, 28);
            this.btnFindByAgeRange.TabIndex = 10;
            this.btnFindByAgeRange.Text = "Поиск по возрастному диапазону";
            this.btnFindByAgeRange.UseVisualStyleBackColor = true;
            this.btnFindByAgeRange.Click += new System.EventHandler(this.btnFindByAgeRange_Click);
            // 
            // btnSortLastName
            // 
            this.btnSortLastName.Location = new System.Drawing.Point(470, 304);
            this.btnSortLastName.Name = "btnSortLastName";
            this.btnSortLastName.Size = new System.Drawing.Size(292, 28);
            this.btnSortLastName.TabIndex = 11;
            this.btnSortLastName.Text = "Сортировка по фамилии";
            this.btnSortLastName.UseVisualStyleBackColor = true;
            this.btnSortLastName.Click += new System.EventHandler(this.btnSortLastName_Click);
            // 
            // btnSortAge
            // 
            this.btnSortAge.Location = new System.Drawing.Point(470, 338);
            this.btnSortAge.Name = "btnSortAge";
            this.btnSortAge.Size = new System.Drawing.Size(292, 28);
            this.btnSortAge.TabIndex = 12;
            this.btnSortAge.Text = "Сортировка по возрасту";
            this.btnSortAge.UseVisualStyleBackColor = true;
            this.btnSortAge.Click += new System.EventHandler(this.btnSortAge_Click);
            // 
            // btnSortFirstName
            // 
            this.btnSortFirstName.Location = new System.Drawing.Point(470, 372);
            this.btnSortFirstName.Name = "btnSortFirstName";
            this.btnSortFirstName.Size = new System.Drawing.Size(292, 28);
            this.btnSortFirstName.TabIndex = 13;
            this.btnSortFirstName.Text = "Сортировка по имени";
            this.btnSortFirstName.UseVisualStyleBackColor = true;
            this.btnSortFirstName.Click += new System.EventHandler(this.btnSortFirstName_Click);
            // 
            // btnUpdateEmail
            // 
            this.btnUpdateEmail.Location = new System.Drawing.Point(470, 406);
            this.btnUpdateEmail.Name = "btnUpdateEmail";
            this.btnUpdateEmail.Size = new System.Drawing.Size(292, 28);
            this.btnUpdateEmail.TabIndex = 14;
            this.btnUpdateEmail.Text = "Обновить почту";
            this.btnUpdateEmail.UseVisualStyleBackColor = true;
            this.btnUpdateEmail.Click += new System.EventHandler(this.btnUpdateEmail_Click);
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(35, 174);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(100, 22);
            this.txtFirstName.TabIndex = 15;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(35, 202);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(100, 22);
            this.txtLastName.TabIndex = 16;
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(35, 230);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(100, 22);
            this.txtAge.TabIndex = 17;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(35, 258);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(100, 22);
            this.txtEmail.TabIndex = 18;
            // 
            // txtSearchLastName
            // 
            this.txtSearchLastName.Location = new System.Drawing.Point(350, 214);
            this.txtSearchLastName.Name = "txtSearchLastName";
            this.txtSearchLastName.Size = new System.Drawing.Size(100, 22);
            this.txtSearchLastName.TabIndex = 19;
            // 
            // txtMinAge
            // 
            this.txtMinAge.Location = new System.Drawing.Point(350, 242);
            this.txtMinAge.Name = "txtMinAge";
            this.txtMinAge.Size = new System.Drawing.Size(100, 22);
            this.txtMinAge.TabIndex = 20;
            // 
            // txtMaxAge
            // 
            this.txtMaxAge.Location = new System.Drawing.Point(350, 270);
            this.txtMaxAge.Name = "txtMaxAge";
            this.txtMaxAge.Size = new System.Drawing.Size(100, 22);
            this.txtMaxAge.TabIndex = 21;
            // 
            // txtNewEmail
            // 
            this.txtNewEmail.Location = new System.Drawing.Point(350, 298);
            this.txtNewEmail.Name = "txtNewEmail";
            this.txtNewEmail.Size = new System.Drawing.Size(100, 22);
            this.txtNewEmail.TabIndex = 22;
            // 
            // txtSearchAge
            // 
            this.txtSearchAge.Location = new System.Drawing.Point(350, 326);
            this.txtSearchAge.Name = "txtSearchAge";
            this.txtSearchAge.Size = new System.Drawing.Size(100, 22);
            this.txtSearchAge.TabIndex = 23;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtSearchAge);
            this.Controls.Add(this.txtNewEmail);
            this.Controls.Add(this.txtMaxAge);
            this.Controls.Add(this.txtMinAge);
            this.Controls.Add(this.txtSearchLastName);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.btnUpdateEmail);
            this.Controls.Add(this.btnSortFirstName);
            this.Controls.Add(this.btnSortAge);
            this.Controls.Add(this.btnSortLastName);
            this.Controls.Add(this.btnFindByAgeRange);
            this.Controls.Add(this.btnFindByLastName);
            this.Controls.Add(this.btnFindByAge);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnRemoveSelected);
            this.Controls.Add(this.btnAddPerson);
            this.Controls.Add(this.lblYoungest);
            this.Controls.Add(this.lblOldest);
            this.Controls.Add(this.lblAverageAge);
            this.Controls.Add(this.lblTotalCount);
            this.Controls.Add(this.listBoxPeople);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxPeople;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblAverageAge;
        private System.Windows.Forms.Label lblOldest;
        private System.Windows.Forms.Label lblYoungest;
        private System.Windows.Forms.Button btnAddPerson;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Button btnFindByAge;
        private System.Windows.Forms.Button btnFindByLastName;
        private System.Windows.Forms.Button btnFindByAgeRange;
        private System.Windows.Forms.Button btnSortLastName;
        private System.Windows.Forms.Button btnSortAge;
        private System.Windows.Forms.Button btnSortFirstName;
        private System.Windows.Forms.Button btnUpdateEmail;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSearchLastName;
        private System.Windows.Forms.TextBox txtMinAge;
        private System.Windows.Forms.TextBox txtMaxAge;
        private System.Windows.Forms.TextBox txtNewEmail;
        private System.Windows.Forms.TextBox txtSearchAge;
    }
}

