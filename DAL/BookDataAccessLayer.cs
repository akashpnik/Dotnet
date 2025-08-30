// File: DAL/BookDataAccessLayer.cs
using BookstoreApp.Models;
using System.Data;
using System.Data.SqlClient;

namespace BookstoreApp.DAL
{
    public class BookDataAccessLayer
    {
        private readonly string _connectionString;

        public BookDataAccessLayer(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // User Story 1 & 5: Get all books using SqlDataReader
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT Id, Title, Author, Genre, Price FROM Books", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    Book book = new Book
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        Title = rdr["Title"].ToString(),
                        Author = rdr["Author"].ToString(),
                        Genre = rdr["Genre"].ToString(),
                        Price = Convert.ToDecimal(rdr["Price"])
                    };
                    books.Add(book);
                }
            }
            return books;
        }

        // User Story 2: Add a book using a secure, parameterized query
        public void AddBook(Book book)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Books (Title, Author, Genre, Price) VALUES (@Title, @Author, @Genre, @Price)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Genre", (object)book.Genre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", book.Price);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateBook(Book book)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Books SET Title = @Title, Author = @Author, Genre = @Genre, Price = @Price WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", book.Id);
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Genre", (object)book.Genre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", book.Price);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // User Story 3: Delete a book using a stored procedure
        public void DeleteBook(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteBook", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Book GetBookById(int id)
        {
            Book book = new Book();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Books WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    book.Id = Convert.ToInt32(rdr["Id"]);
                    book.Title = rdr["Title"].ToString();
                    book.Author = rdr["Author"].ToString();
                    book.Genre = rdr["Genre"].ToString();
                    book.Price = Convert.ToDecimal(rdr["Price"]);
                }
            }
            return book;
        }
    }
}