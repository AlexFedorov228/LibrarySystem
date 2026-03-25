using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient; 

namespace LibrarySystem
{
    public partial class Form1 : Form
    {
        
        string connectionString = "Server=localhost;Database=library_db;Uid=root;Pwd=root;CharacterSet=utf8mb4;";

        public Form1()
        {
            InitializeComponent();
        }

        // Універсальний метод,бере SQL-запит і виводить результат у таблицю
        private void LoadData(string sqlQuery)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка бази даних: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка 1 Показує всі книги
        private void button1_Click(object sender, EventArgs e)
        {
            string query = @"
    SELECT 
        b.title AS 'Назва книги',
        IFNULL(CONCAT(a.first_name, ' ', a.last_name), 'Не вказано') AS 'Автор',
        IFNULL(g.name, 'Не вказано') AS 'Жанр',
        IFNULL(p.name, 'Не вказано') AS 'Видавництво',
        b.publish_year AS 'Рік видання'
    FROM books b
    LEFT JOIN book_authors ba ON b.book_id = ba.book_id
    LEFT JOIN authors a ON ba.author_id = a.author_id
    LEFT JOIN book_genres bg ON b.book_id = bg.book_id
    LEFT JOIN genres g ON bg.genre_id = g.genre_id
    LEFT JOIN publishers p ON b.publisher_id = p.publisher_id;";

            LoadData(query);
        }

        // Кнопка 2 Показує Журнал видач
        private void button2_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    CONCAT(r.last_name, ' ', r.first_name) AS 'Читач',
                    b.title AS 'Книга',
                    l.loan_date AS 'Дата видачі',
                    s.name AS 'Статус'
                FROM loans l
                JOIN readers r ON l.reader_id = r.reader_id
                JOIN books b ON l.book_id = b.book_id
                JOIN loan_statuses s ON l.status_id = s.status_id;";

            LoadData(query);
        }

        // Кнопка 3: Показує Боржників 
        private void button3_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    r.last_name AS 'Прізвище',
                    r.phone AS 'Телефон',
                    b.title AS 'Книга',
                    l.loan_date AS 'Коли взяв'
                FROM loans l
                JOIN readers r ON l.reader_id = r.reader_id
                JOIN books b ON l.book_id = b.book_id
                JOIN loan_statuses s ON l.status_id = s.status_id
                WHERE s.name = 'Прострочено';";

            LoadData(query);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string query = @"
    SELECT 
        CONCAT(r.last_name, ' ', r.first_name) AS 'Читач',
        b.title AS 'Книга',
        l.loan_date AS 'Дата видачі',
        s.name AS 'Статус'
    FROM loans l
    JOIN readers r ON l.reader_id = r.reader_id
    JOIN books b ON l.book_id = b.book_id
    JOIN loan_statuses s ON l.status_id = s.status_id;";
            LoadData(query);
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            string query = @"
    SELECT 
        r.last_name AS 'Прізвище',
        r.phone AS 'Телефон',
        b.title AS 'Книга',
        l.loan_date AS 'Коли взяв'
    FROM loans l
    JOIN readers r ON l.reader_id = r.reader_id
    JOIN books b ON l.book_id = b.book_id
    JOIN loan_statuses s ON l.status_id = s.status_id
    WHERE s.name = 'Прострочено';";
            LoadData(query);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Шукаємо книгу за назвою
            string keyword = textBox1.Text;
            string query = $@"
    SELECT 
        b.title AS 'Назва книги',
        CONCAT(a.first_name, ' ', a.last_name) AS 'Автор',
        g.name AS 'Жанр',
        b.publish_year AS 'Рік'
    FROM books b
    JOIN book_authors ba ON b.book_id = ba.book_id
    JOIN authors a ON ba.author_id = a.author_id
    JOIN book_genres bg ON b.book_id = bg.book_id
    JOIN genres g ON bg.genre_id = g.genre_id
    WHERE b.title LIKE '%{keyword}%';";

            LoadData(query);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Вставляється дані з текстових полів у базу
                    string sql = "INSERT INTO readers (last_name, first_name, phone, city_id) VALUES (@ln, @fn, @ph, 1)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ln", textBox2.Text);
                    cmd.Parameters.AddWithValue("@fn", textBox3.Text);
                    cmd.Parameters.AddWithValue("@ph", textBox4.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Читача успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Очищння полів після додавання
                    textBox2.Text = ""; textBox3.Text = ""; textBox4.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                // Запитуємо підтвердження
                DialogResult dialogResult = MessageBox.Show("Ви впевнені, що хочете видалити цього читача?", "Видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        // Видаляється читача за прізвищем
                        string sql = "DELETE FROM readers WHERE last_name = @ln";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@ln", textBox2.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Читача видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Читача з таким прізвищем не знайдено.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося видалити. Можливо, у читача є неповернуті книги: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Створюємо книгу і отримуємо ID 
                    string sqlBook = "INSERT INTO books (title, publish_year, pages, publisher_id) VALUES (@title, @year, @pages, 1); SELECT LAST_INSERT_ID();";
                    MySqlCommand cmdBook = new MySqlCommand(sqlBook, conn);
                    cmdBook.Parameters.AddWithValue("@title", textBox2.Text.Trim());
                    cmdBook.Parameters.AddWithValue("@year", Convert.ToInt32(textBox3.Text.Trim()));
                    cmdBook.Parameters.AddWithValue("@pages", Convert.ToInt32(textBox4.Text.Trim()));

                    int newBookId = Convert.ToInt32(cmdBook.ExecuteScalar()); // ID нової книги

                    
                    string authorName = textBox5.Text.Trim();
                    if (!string.IsNullOrEmpty(authorName))
                    {
                        // INSERT IGNORE додає автора якщо його немає в базі
                        string sqlAuth = "INSERT IGNORE INTO authors (last_name, first_name) VALUES (@aln, 'І.'); SELECT author_id FROM authors WHERE last_name = @aln LIMIT 1;";
                        MySqlCommand cmdAuth = new MySqlCommand(sqlAuth, conn);
                        cmdAuth.Parameters.AddWithValue("@aln", authorName);
                        int authId = Convert.ToInt32(cmdAuth.ExecuteScalar());

                        // Зв'язуємо книгу і автора
                        MySqlCommand cmdLinkAuth = new MySqlCommand("INSERT IGNORE INTO book_authors (book_id, author_id) VALUES (@bid, @aid)", conn);
                        cmdLinkAuth.Parameters.AddWithValue("@bid", newBookId);
                        cmdLinkAuth.Parameters.AddWithValue("@aid", authId);
                        cmdLinkAuth.ExecuteNonQuery();
                    }

                    // Додається Жанр і зв'язується з книгою
                    string genreName = textBox6.Text.Trim();
                    if (!string.IsNullOrEmpty(genreName))
                    {
                        string sqlGenre = "INSERT IGNORE INTO genres (name) VALUES (@gname); SELECT genre_id FROM genres WHERE name = @gname LIMIT 1;";
                        MySqlCommand cmdGenre = new MySqlCommand(sqlGenre, conn);
                        cmdGenre.Parameters.AddWithValue("@gname", genreName);
                        int genreId = Convert.ToInt32(cmdGenre.ExecuteScalar());

                        MySqlCommand cmdLinkGenre = new MySqlCommand("INSERT IGNORE INTO book_genres (book_id, genre_id) VALUES (@bid, @gid)", conn);
                        cmdLinkGenre.Parameters.AddWithValue("@bid", newBookId);
                        cmdLinkGenre.Parameters.AddWithValue("@gid", genreId);
                        cmdLinkGenre.ExecuteNonQuery();
                    }

                    MessageBox.Show("Повноцінну книгу з автором і жанром успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Очищення поля
                    textBox2.Text = ""; textBox3.Text = ""; textBox4.Text = ""; textBox5.Text = ""; textBox6.Text = "";

                    button1_Click(sender, e); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка! Перевір, чи ввів ти цифри у рік та сторінки.\nДеталі: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Оновлюємо статус на (Повернуто) для читача з таким прізвищем
                    string sql = @"
            UPDATE loans l 
            JOIN readers r ON l.reader_id = r.reader_id 
            SET l.status_id = 2, l.return_date = CURDATE() 
            WHERE r.last_name = @ln AND l.status_id IN (1, 3)";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ln", textBox2.Text); // прізвище з першого поля

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show($"Успішно! Читач {textBox2.Text} повернув книги ({rows} шт).", "Журнал оновлено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        button2_Click(sender, e); // Оновлюємо журнал
                    }
                    else
                    {
                        MessageBox.Show("У цього читача немає неповернутих книг або прізвище введено невірно.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string readerLName = textBox2.Text.Trim(); // Прізвище п1
                    string bookTitle = textBox3.Text.Trim();   // Назва книги п2

                    if (string.IsNullOrEmpty(readerLName) || string.IsNullOrEmpty(bookTitle))
                    {
                        MessageBox.Show("Введи Прізвище в перше поле, а Назву книги в друге!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Шукаємо книгу та читача і записуємо в журнал видач (статус 1 = Видано)
                    string sql = @"
            INSERT INTO loans (book_id, reader_id, status_id, loan_date)
            SELECT b.book_id, r.reader_id, 1, CURDATE()
            FROM books b
            JOIN readers r ON r.last_name = @lname
            WHERE b.title = @title LIMIT 1;";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@lname", readerLName);
                    cmd.Parameters.AddWithValue("@title", bookTitle);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show($"Книгу «{bookTitle}» успішно видано читачу {readerLName}! Він тепер у журналі.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox2.Text = ""; textBox3.Text = "";
                        button2_Click(sender, e); // Оновленя таблиці
                    }
                    else
                    {
                        MessageBox.Show("Не вдалося видати! Перевір:\n1. Чи є читач з таким прізвищем у базі?\n2. Чи є книга з такою назвою?", "Помилка пошуку", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка видачі: " + ex.Message);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Шукаємо видану книгу цього читача (статус 1) і міняємо статус на 3 (Прострочено)
                    string sql = @"
            UPDATE loans l 
            JOIN readers r ON l.reader_id = r.reader_id 
            SET l.status_id = 3 
            WHERE r.last_name = @ln AND l.status_id = 1";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ln", textBox2.Text.Trim()); // Беремо прізвище з п1

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show($"Готово! Читач {textBox2.Text} тепер офіційно боржник.", "Статус оновлено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        button3_Click(sender, e); //  натискаємо кнопку "Боржники", щоб оновити таблицю
                    }
                    else
                    {
                        MessageBox.Show("У цього читача немає активних виданих книг (або прізвище з помилкою).", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }
    }
}