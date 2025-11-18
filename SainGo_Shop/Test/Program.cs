using Application.Services.Security;
using System.Text;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; // Để hiển thị tiếng Việt nếu cần

            Console.WriteLine("--- Testing PasswordHasher ---");

            // 1. Tạo một instance của PasswordHasher
            IPasswordHashingService passwordHasher = new PasswordHasher();

            // 2. Định nghĩa một mật khẩu mẫu
            string rawPassword = "12345678";
            Console.WriteLine($"Mật khẩu gốc: \"{rawPassword}\"");

            // 3. Hash mật khẩu
            var (hashedPassword, salt) = passwordHasher.Hash(rawPassword);
            Console.WriteLine($"\nHash được tạo: {hashedPassword}");
            Console.WriteLine($"Salt được tạo: {salt}");

            // 4. Xác minh mật khẩu
            Console.WriteLine("\n--- Xác minh mật khẩu ---");

            // Case 1: Mật khẩu đúng
            bool isVerifiedCorrect = passwordHasher.Verify("BBE97C4B6AE9755839DEF6212E54F8179716285940E58F77222C0E9192F7FDA7",rawPassword, "54BA60B5898A2E99439F8BF519ED7F83");
            Console.WriteLine($"Xác minh với mật khẩu ĐÚNG: {isVerifiedCorrect}"); // Nên là True

            // Case 2: Mật khẩu sai
            string wrongPassword = "WrongPassword!";
            bool isVerifiedWrong = passwordHasher.Verify(hashedPassword, wrongPassword, salt);
            Console.WriteLine($"Xác minh với mật khẩu SAI: {isVerifiedWrong}"); // Nên là False

            Console.WriteLine("\n--- Kết thúc kiểm tra ---");
            Console.ReadKey(); // Giữ cửa sổ console mở
        }
    }
}
