using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace bd_lab9
{
    public partial class Form1 : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        // ============================================
        // МЕТОДЫ РАБОТЫ С БАЗОЙ ДАННЫХ
        // ============================================

        // Создание базы данных
        private void CreateDatabase(string databaseName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("CREATE DATABASE " + databaseName, connection);
                command.ExecuteNonQuery();
                MessageBox.Show($"База данных '{databaseName}' успешно создана!");
            }
        }

        // Создание таблицы в текущей базе
        private void CreateTable(string tableName, string columnsDefinition)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Проверяем, существует ли таблица
                string checkSql = $"IF OBJECT_ID('{tableName}', 'U') IS NOT NULL SELECT 1 ELSE SELECT 0";
                SqlCommand checkCommand = new SqlCommand(checkSql, connection);
                int exists = (int)checkCommand.ExecuteScalar();

                if (exists == 1)
                {
                    MessageBox.Show($"Таблица '{tableName}' уже существует в текущей базе!");
                    return;
                }

                string sql = $"CREATE TABLE {tableName} ({columnsDefinition})";
                SqlCommand command = new SqlCommand(sql, connection);
                command.ExecuteNonQuery();
                MessageBox.Show($"Таблица '{tableName}' успешно создана!");
            }
        }

        // Создание таблицы в указанной базе данных
        private void CreateTableInDatabase(string databaseName, string tableName, string columnsDefinition)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Проверяем, существует ли база данных
                string checkDbSql = $"SELECT COUNT(*) FROM sys.databases WHERE name = '{databaseName}'";
                SqlCommand checkDbCmd = new SqlCommand(checkDbSql, connection);
                int dbExists = (int)checkDbCmd.ExecuteScalar();

                if (dbExists == 0)
                {
                    MessageBox.Show($"База данных '{databaseName}' не существует! Сначала создайте её.");
                    return;
                }

                // Полное имя таблицы: база.dbo.таблица
                string fullTableName = $"{databaseName}.dbo.{tableName}";

                // Проверяем, существует ли таблица
                string checkTableSql = $"IF OBJECT_ID('{fullTableName}', 'U') IS NOT NULL SELECT 1 ELSE SELECT 0";
                SqlCommand checkTableCmd = new SqlCommand(checkTableSql, connection);
                int tableExists = (int)checkTableCmd.ExecuteScalar();

                if (tableExists == 1)
                {
                    MessageBox.Show($"Таблица '{tableName}' уже существует в базе '{databaseName}'!");
                    return;
                }

                // Создаём таблицу
                string createSql = $"CREATE TABLE {fullTableName} ({columnsDefinition})";
                SqlCommand createCommand = new SqlCommand(createSql, connection);
                createCommand.ExecuteNonQuery();

                MessageBox.Show($"Таблица '{tableName}' успешно создана в базе '{databaseName}'!");
            }
        }

        // Добавление колонки в текущей базе
        private void AddColumn(string tableName, string columnName, string columnType)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = $"ALTER TABLE {tableName} ADD {columnName} {columnType}";
                SqlCommand command = new SqlCommand(sql, connection);
                command.ExecuteNonQuery();
                MessageBox.Show($"Колонка '{columnName}' успешно добавлена в таблицу '{tableName}'!");
            }
        }

        // Добавление колонки в указанной базе данных
        private void AddColumnToDatabase(string databaseName, string tableName, string columnName, string columnType)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Проверяем, существует ли база данных
                string checkDbSql = $"SELECT COUNT(*) FROM sys.databases WHERE name = '{databaseName}'";
                SqlCommand checkDbCmd = new SqlCommand(checkDbSql, connection);
                int dbExists = (int)checkDbCmd.ExecuteScalar();

                if (dbExists == 0)
                {
                    MessageBox.Show($"База данных '{databaseName}' не существует!");
                    return;
                }

                // Полное имя таблицы: база.dbo.таблица
                string fullTableName = $"{databaseName}.dbo.{tableName}";
                string sql = $"ALTER TABLE {fullTableName} ADD {columnName} {columnType}";
                SqlCommand command = new SqlCommand(sql, connection);
                command.ExecuteNonQuery();

                MessageBox.Show($"Колонка '{columnName}' успешно добавлена в '{databaseName}.dbo.{tableName}'!");
            }
        }

        // Удаление колонки в текущей базе
        private void DeleteColumn(string tableName, string columnName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand($"ALTER TABLE {tableName} DROP COLUMN {columnName}", connection);
                command.ExecuteNonQuery();
                MessageBox.Show($"Колонка '{columnName}' успешно удалена из таблицы '{tableName}'!");
            }
        }

        // Удаление колонки из указанной базы данных
        private void DeleteColumnFromDatabase(string databaseName, string tableName, string columnName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Проверяем, существует ли база данных
                string checkDbSql = $"SELECT COUNT(*) FROM sys.databases WHERE name = '{databaseName}'";
                SqlCommand checkDbCmd = new SqlCommand(checkDbSql, connection);
                int dbExists = (int)checkDbCmd.ExecuteScalar();

                if (dbExists == 0)
                {
                    MessageBox.Show($"База данных '{databaseName}' не существует!");
                    return;
                }

                // Полное имя таблицы: база.dbo.таблица
                string fullTableName = $"{databaseName}.dbo.{tableName}";
                string sql = $"ALTER TABLE {fullTableName} DROP COLUMN {columnName}";
                SqlCommand command = new SqlCommand(sql, connection);
                command.ExecuteNonQuery();

                MessageBox.Show($"Колонка '{columnName}' успешно удалена из '{databaseName}.dbo.{tableName}'!");
            }
        }

        // ============================================
        // ОБРАБОТЧИКИ КНОПОК
        // ============================================

        // Создание базы данных
        private void CreateButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(databaseNameField.Text))
            {
                MessageBox.Show("Введите название базы данных!");
                return;
            }
            CreateDatabase(databaseNameField.Text);
        }

        // Создание таблицы
        private void CreateTableButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tableNameField.Text))
            {
                MessageBox.Show("Введите название таблицы!");
                return;
            }
            if (string.IsNullOrWhiteSpace(columnsDefinitionField.Text))
            {
                MessageBox.Show("Введите определение колонок!\nПример: id INT PRIMARY KEY, фамилия VARCHAR(30), возраст INT");
                return;
            }

            string targetDb = targetDatabaseField.Text;

            if (string.IsNullOrWhiteSpace(targetDb))
            {
                // Создаём в текущей базе (из строки подключения)
                CreateTable(tableNameField.Text, columnsDefinitionField.Text);
            }
            else
            {
                // Создаём в указанной базе
                CreateTableInDatabase(targetDb, tableNameField.Text, columnsDefinitionField.Text);
            }
        }

        // Добавление колонки
        private void AddColumnButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tableNameField.Text))
            {
                MessageBox.Show("Введите название таблицы!");
                return;
            }
            if (string.IsNullOrWhiteSpace(columnNameField.Text))
            {
                MessageBox.Show("Введите название колонки!");
                return;
            }
            if (string.IsNullOrWhiteSpace(columnTypeField.Text))
            {
                MessageBox.Show("Введите тип данных!\nПример: INT, VARCHAR(50), MONEY");
                return;
            }

            string targetDb = targetDatabaseField.Text;

            if (string.IsNullOrWhiteSpace(targetDb))
            {
                // Добавляем в текущей базе
                AddColumn(tableNameField.Text, columnNameField.Text, columnTypeField.Text);
            }
            else
            {
                // Добавляем в указанной базе
                AddColumnToDatabase(targetDb, tableNameField.Text, columnNameField.Text, columnTypeField.Text);
            }
        }

        // Удаление колонки
        private void DeleteColumnButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tableNameField.Text))
            {
                MessageBox.Show("Введите название таблицы!");
                return;
            }
            if (string.IsNullOrWhiteSpace(columnNameField.Text))
            {
                MessageBox.Show("Введите название колонки!");
                return;
            }

            string targetDb = targetDatabaseField.Text;

            if (string.IsNullOrWhiteSpace(targetDb))
            {
                // Удаляем в текущей базе
                DeleteColumn(tableNameField.Text, columnNameField.Text);
            }
            else
            {
                // Удаляем в указанной базе
                DeleteColumnFromDatabase(targetDb, tableNameField.Text, columnNameField.Text);
            }
        }
    }
}