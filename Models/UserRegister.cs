// tạo ra 1 đối tượng để binding dữ liệu từ form đăng ký, dự liệu này khớp với các trường input trong file register
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class UserRegisterViewModel
{
    [Required(ErrorMessage = "Username không được để trống")]
    [MinLength(3, ErrorMessage = "Username phải có ít nhất 3 ký tự")]
    [MaxLength(50, ErrorMessage = "Username chi duoc nhieu nhat 50 ky tu")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Email khong duoc de trong")]
    [EmailAddress(ErrorMessage = "Email khong dung dinh dang")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Password khong duoc de trong")]
     [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$", ErrorMessage = "Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường và số")]
    public string Password { get; set; } = "";
    public bool Gender { get; set; }= false; // true false
    
     [Required(ErrorMessage = "City không được để trống")]
    public string City { get; set; } = "";
    public List<string> Hobbies { get; set; } = new List<string>(){"Ngu"};
}