using Microsoft.AspNetCore.Identity;

namespace KhungHinh.Services;

public static class AdminAccess
{
    public const string Role = "Admin";

    public static async Task<int> GrantAsync(IServiceProvider services, string email)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            Console.Error.WriteLine("Hãy đăng ký tài khoản từ website trước khi cấp quyền.");
            return 1;
        }

        if (!await roles.RoleExistsAsync(Role))
        {
            var create = await roles.CreateAsync(new(Role));
            if (!create.Succeeded)
            {
                foreach (var error in create.Errors) Console.Error.WriteLine(error.Description);
                return 1;
            }
        }

        if (!await users.IsInRoleAsync(user, Role))
        {
            var result = await users.AddToRoleAsync(user, Role);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors) Console.Error.WriteLine(error.Description);
                return 1;
            }
        }

        Console.WriteLine("Đã cấp quyền quản trị. Đăng xuất và đăng nhập lại để nhận quyền.");
        return 0;
    }
}
