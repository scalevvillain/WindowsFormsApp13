namespace bd_lab9
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.databaseNameField = new System.Windows.Forms.TextBox();
            this.CreateButton = new System.Windows.Forms.Button();
            this.tableNameField = new System.Windows.Forms.TextBox();
            this.columnNameField = new System.Windows.Forms.TextBox();
            this.columnTypeField = new System.Windows.Forms.TextBox();
            this.columnsDefinitionField = new System.Windows.Forms.TextBox();
            this.targetDatabaseField = new System.Windows.Forms.TextBox();
            this.AddColumnButton = new System.Windows.Forms.Button();
            this.DeleteColumnButton = new System.Windows.Forms.Button();
            this.CreateTableButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // databaseNameField
            // 
            this.databaseNameField.Location = new System.Drawing.Point(30, 55);
            this.databaseNameField.Name = "databaseNameField";
            this.databaseNameField.Size = new System.Drawing.Size(250, 26);
            // 
            // CreateButton
            // 
            this.CreateButton.Location = new System.Drawing.Point(300, 50);
            this.CreateButton.Name = "CreateButton";
            this.CreateButton.Size = new System.Drawing.Size(200, 35);
            this.CreateButton.Text = "Создать базу данных";
            this.CreateButton.UseVisualStyleBackColor = true;
            this.CreateButton.Click += new System.EventHandler(this.CreateButton_Click);
            // 
            // tableNameField
            // 
            this.tableNameField.Location = new System.Drawing.Point(30, 130);
            this.tableNameField.Name = "tableNameField";
            this.tableNameField.Size = new System.Drawing.Size(250, 26);
            // 
            // columnNameField
            // 
            this.columnNameField.Location = new System.Drawing.Point(30, 260);
            this.columnNameField.Name = "columnNameField";
            this.columnNameField.Size = new System.Drawing.Size(250, 26);
            // 
            // columnTypeField
            // 
            this.columnTypeField.Location = new System.Drawing.Point(30, 350);
            this.columnTypeField.Name = "columnTypeField";
            this.columnTypeField.Size = new System.Drawing.Size(250, 26);
            // 
            // columnsDefinitionField
            // 
            this.columnsDefinitionField.Location = new System.Drawing.Point(30, 210);
            this.columnsDefinitionField.Name = "columnsDefinitionField";
            this.columnsDefinitionField.Size = new System.Drawing.Size(470, 26);
            // 
            // targetDatabaseField
            // 
            this.targetDatabaseField.Location = new System.Drawing.Point(30, 440);
            this.targetDatabaseField.Name = "targetDatabaseField";
            this.targetDatabaseField.Size = new System.Drawing.Size(250, 26);
            // 
            // CreateTableButton
            // 
            this.CreateTableButton.Location = new System.Drawing.Point(300, 125);
            this.CreateTableButton.Name = "CreateTableButton";
            this.CreateTableButton.Size = new System.Drawing.Size(200, 35);
            this.CreateTableButton.Text = "Создать таблицу";
            this.CreateTableButton.UseVisualStyleBackColor = true;
            this.CreateTableButton.Click += new System.EventHandler(this.CreateTableButton_Click);
            // 
            // AddColumnButton
            // 
            this.AddColumnButton.Location = new System.Drawing.Point(300, 255);
            this.AddColumnButton.Name = "AddColumnButton";
            this.AddColumnButton.Size = new System.Drawing.Size(200, 35);
            this.AddColumnButton.Text = "Добавить колонку";
            this.AddColumnButton.UseVisualStyleBackColor = true;
            this.AddColumnButton.Click += new System.EventHandler(this.AddColumnButton_Click);
            // 
            // DeleteColumnButton
            // 
            this.DeleteColumnButton.Location = new System.Drawing.Point(300, 345);
            this.DeleteColumnButton.Name = "DeleteColumnButton";
            this.DeleteColumnButton.Size = new System.Drawing.Size(200, 35);
            this.DeleteColumnButton.Text = "Удалить колонку";
            this.DeleteColumnButton.UseVisualStyleBackColor = true;
            this.DeleteColumnButton.Click += new System.EventHandler(this.DeleteColumnButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 30);
            this.label1.Text = "База данных";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 105);
            this.label2.Text = "Название таблицы";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 235);
            this.label3.Text = "Название колонки";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 325);
            this.label4.Text = "Тип данных";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 185);
            this.label5.Text = "Определение колонок (SQL)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic);
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(30, 385);
            this.label6.Text = "Пример: INT, VARCHAR(50), MONEY, DECIMAL(10,2)";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(30, 415);
            this.label7.Text = "Целевая база (оставь пустым для текущей)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 510);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DeleteColumnButton);
            this.Controls.Add(this.AddColumnButton);
            this.Controls.Add(this.CreateTableButton);
            this.Controls.Add(this.targetDatabaseField);
            this.Controls.Add(this.columnsDefinitionField);
            this.Controls.Add(this.columnTypeField);
            this.Controls.Add(this.columnNameField);
            this.Controls.Add(this.tableNameField);
            this.Controls.Add(this.CreateButton);
            this.Controls.Add(this.databaseNameField);
            this.Name = "Form1";
            this.Text = "Управление базами данных";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox databaseNameField;
        private System.Windows.Forms.Button CreateButton;
        private System.Windows.Forms.TextBox tableNameField;
        private System.Windows.Forms.TextBox columnNameField;
        private System.Windows.Forms.TextBox columnTypeField;
        private System.Windows.Forms.TextBox columnsDefinitionField;
        private System.Windows.Forms.TextBox targetDatabaseField;
        private System.Windows.Forms.Button AddColumnButton;
        private System.Windows.Forms.Button DeleteColumnButton;
        private System.Windows.Forms.Button CreateTableButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}