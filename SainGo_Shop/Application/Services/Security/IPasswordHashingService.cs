using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Security
{
    public interface IPasswordHashingService
    {
        // Hàm băm mật khẩu và trả về hash cùng salt
        (string hash, string salt) Hash(string password);

        // Hàm xác minh mật khẩu với hash đã lưu trữ
        bool Verify(string hashedPassword, string password, string salt);
    }

}
