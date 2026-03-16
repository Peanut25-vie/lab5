using System;
using System.Collections;
using System.Collections.Generic;

namespace lab5
{
    // 1. Tạo một lớp Product cơ bản để chứa thông tin sản phẩm
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public override string ToString()
        {
            return $"Sản phẩm: {Name,-15} | Giá: {Price:N0} VNĐ";
        }
    }

    // 2. Tạo lớp ProductEnumerable theo yêu cầu đề bài
    // Kế thừa IEnumerable<Product> là cách chuẩn mực để hỗ trợ foreach
    public class ProductEnumerable : IEnumerable<Product>
    {
        // Biến thành viên là 1 mảng danh sách các sản phẩm
        private Product[] _products;

        // Constructor để truyền mảng dữ liệu vào
        public ProductEnumerable(Product[] products)
        {
            _products = products;
        }

        // 3. Phương thức lấy dữ liệu từ mảng hỗ trợ vòng lặp foreach
        public IEnumerator<Product> GetEnumerator()
        {
            // Sử dụng yield return để trả về từng phần tử một cách tuần tự
            for (int i = 0; i < _products.Length; i++)
            {
                yield return _products[i];
            }
        }

        // Phương thức này bắt buộc phải có khi implement IEnumerable (kế thừa từ code cũ của .NET)
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    internal class lab5
    {
        static void Main(string[] args)
        {
            // Hỗ trợ tiếng Việt trên console
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Khởi tạo một mảng các sản phẩm
            Product[] arrayProducts = new Product[]
            {
                new Product { Name = "Laptop Dell", Price = 15000000 },
                new Product { Name = "Chuột không dây", Price = 250000 },
                new Product { Name = "Bàn phím cơ", Price = 1200000 },
                new Product { Name = "Màn hình LG", Price = 4500000 }
            };

            // Tạo đối tượng ProductEnumerable và truyền mảng vào
            ProductEnumerable myCatalog = new ProductEnumerable(arrayProducts);

            Console.WriteLine("=== DANH SÁCH SẢN PHẨM DUYỆT BẰNG FOREACH ===");

            // Bây giờ ta hoàn toàn có thể dùng foreach trực tiếp trên đối tượng myCatalog
            foreach (Product item in myCatalog)
            {
                Console.WriteLine(item.ToString());
            }

            Console.ReadLine();
        }
    }
}