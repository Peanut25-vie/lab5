using System;
using System.Collections.Generic;
using System.Linq; // Thư viện cực kỳ quan trọng để dùng OrderBy, Where...

namespace lab5
{
    // 1. Tạo lớp Book
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public int Year { get; set; }
        public double Price { get; set; }

        // Override hàm ToString để dễ dàng in thông tin sách ra màn hình
        public override string ToString()
        {
            return $"ID: {Id,-2} | Tựa đề: {Title,-20} | Tác giả: {Author,-15} | NXB: {Publisher,-10} | Năm: {Year} | Giá: {Price:N0} VNĐ";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // 2. Tạo 1 collection gồm 10 quyển sách
            List<Book> books = new List<Book>
            {
                new Book { Id = 1, Title = "Dế Mèn Phiêu Lưu Ký", Author = "Tô Hoài", Publisher = "Kim Đồng", Year = 2010, Price = 55000 },
                new Book { Id = 2, Title = "Đất Rừng Phương Nam", Author = "Đoàn Giỏi", Publisher = "Kim Đồng", Year = 2014, Price = 65000 },
                new Book { Id = 3, Title = "Kính Vạn Hoa", Author = "Nguyễn Nhật Ánh", Publisher = "Trẻ", Year = 2018, Price = 120000 },
                new Book { Id = 4, Title = "Truyện Kiều", Author = "Nguyễn Du", Publisher = "Văn Học", Year = 2014, Price = 45000 },
                new Book { Id = 5, Title = "Harry Potter", Author = "J.K. Rowling", Publisher = "Trẻ", Year = 2005, Price = 250000 },
                new Book { Id = 6, Title = "Sổ Tay Toán Học", Author = "Nhiều Tác Giả", Publisher = "Giáo Dục", Year = 2020, Price = 30000 },
                new Book { Id = 7, Title = "Truyện Cổ Tích", Author = "Nhiều Tác Giả", Publisher = "Nhi Dong", Year = 2015, Price = 40000 },
                new Book { Id = 8, Title = "Thơ Trần Đăng Khoa", Author = "Trần Đăng Khoa", Publisher = "Nhi Dong", Year = 2014, Price = 35000 },
                new Book { Id = 9, Title = "Đắc Nhân Tâm", Author = "Dale Carnegie", Publisher = "Tổng Hợp", Year = 2019, Price = 80000 },
                new Book { Id = 10, Title = "Nhà Giả Kim", Author = "Paulo Coelho", Publisher = "Nhã Nam", Year = 2014, Price = 75000 }
            };

            Console.WriteLine("=== DANH SÁCH SÁCH BAN ĐẦU ===");
            PrintBooks(books);

            // 3. In danh sách các quyển sách tăng dần theo giá
            Console.WriteLine("\n=== 3. SÁCH SẮP XẾP TĂNG DẦN THEO GIÁ ===");
            var sortedBooks = books.OrderBy(b => b.Price).ToList();
            PrintBooks(sortedBooks);

            // 4. Tìm quyển sách có title trùng với giá trị nhập từ bàn phím
            Console.WriteLine("\n=== 4. TÌM SÁCH THEO TỰA ĐỀ ===");
            Console.Write("Nhập tựa đề sách cần tìm: ");
            string searchTitle = Console.ReadLine();

            // Tìm kiếm không phân biệt chữ hoa/thường
            var foundBooks = books.Where(b => b.Title.Equals(searchTitle, StringComparison.OrdinalIgnoreCase)).ToList();

            if (foundBooks.Count > 0)
            {
                PrintBooks(foundBooks);
            }
            else
            {
                Console.WriteLine($"Không tìm thấy sách nào có tựa đề '{searchTitle}'.");
            }

            // 5. Đưa ra những quyển sách xuất bản năm 2014
            Console.WriteLine("\n=== 5. SÁCH XUẤT BẢN NĂM 2014 ===");
            var books2014 = books.Where(b => b.Year == 2014).ToList();
            PrintBooks(books2014);

            // 6. Xóa những quyển sách của nhà xuất bản “Nhi Dong”
            Console.WriteLine("\n=== 6. XÓA SÁCH CỦA NXB 'Nhi Dong' ===");
            // Hàm RemoveAll sẽ trả về số lượng phần tử đã bị xóa
            int removedCount = books.RemoveAll(b => b.Publisher.Equals("Nhi Dong", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"Đã xóa {removedCount} quyển sách của NXB 'Nhi Dong'.");

            Console.WriteLine("\nDanh sách sách còn lại sau khi xóa:");
            PrintBooks(books);

            Console.ReadLine();
        }

        // Hàm hỗ trợ để in danh sách sách cho gọn code
        static void PrintBooks(List<Book> bookList)
        {
            foreach (var book in bookList)
            {
                Console.WriteLine(book.ToString());
            }
        }
    }
}