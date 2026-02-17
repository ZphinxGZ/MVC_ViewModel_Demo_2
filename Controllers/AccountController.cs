using Microsoft.AspNetCore.Mvc;
using ViewModelStudies.ViewModels;

namespace ViewModelStudies.Controllers;

public class AccountController : Controller
{
    // สร้างตัวแปรสำหรับเก็บข้อมูลล่าสุด(ส่งไปทีละค่า ถ้ามีค่าใหม่ส่งมาข้อมูลก็จะเปลี่ยน)
    // private static AccountViewModel latestLogin;
    // private static AccountViewModel latestRegister;

    // //สร้างตัว List เพื่อเก็บข้อมูล เป็น Array
    private static List<AccountViewModel> loginUsers = new();
    private static List<AccountViewModel> registerUsers = new();

    public IActionResult Login()
    {
        return View();
    }
    // ก่อนสร้าง ViewModel
    // [HttpPost]
    // public IActionResult Login(string userId, string password)
    // {
    //     // ยังไม่ทำอะไร — แค่รับค่า
    //     ViewBag.Message = "Login submitted!";
    //     return View();
    // }

    // หลังสร้าง ViewModel
    // [HttpPost]
    // public IActionResult Login(AccountViewModel vm)
    // {
    //     ViewBag.Message = "Login submitted!";
    //     return View(vm);
    // }

    // หลังสร้าง ViewModel และส่งข้อมูลไปหน้า Table
    // [HttpPost]
    // public IActionResult Login(AccountViewModel vm)
    // {
    //     latestLogin = vm;

    //     return RedirectToAction("Table");
    // }

    //ViewModel รับ และส่งข้อมูลไปแสดงผลเป็น list
    [HttpPost]
    public IActionResult Login(AccountViewModel vm)
    {
        loginUsers.Add(vm);

        return RedirectToAction("Table");
    }
    public IActionResult Register()
    {
        return View();
    }
    // ก่อนสร้าง ViewModel
    // [HttpPost]
    // public IActionResult Register(string userId, string email, string password)
    // {
    //     ViewBag.Message = "Register submitted!";
    //     return View();
    // }

    // หลังสร้าง ViewModel
    // [HttpPost]
    // public IActionResult Register(AccountViewModel vm)
    // {
    //     ViewBag.Message = "Register submitted!";
    //     return View(vm);
    // }

    // หลังสร้าง ViewModel และส่งข้อมูลไปหน้า Table
    // [HttpPost]
    // public IActionResult Register(AccountViewModel vm)
    // {
    //     latestRegister = vm;

    //     return RedirectToAction("Table");
    // }

    //ViewModel รับ และส่งข้อมูลไปแสดงผลเป็น list
    [HttpPost]
    public IActionResult Register(AccountViewModel vm)
    {
        registerUsers.Add(vm);

        return RedirectToAction("Table");
    }

    // public IActionResult Table()
    // {
    //     return View();
    // }

    // หลังสร้าง ViewModel และส่งข้อมูลไปหน้า Table
    // public IActionResult Table()
    // {
    //     ViewBag.Login = latestLogin;
    //     ViewBag.Register = latestRegister;

    //     return View();
    // }

    //ส่ง List ไปหน้า Table
    public IActionResult Table()
{
    ViewBag.LoginUsers = loginUsers;
    ViewBag.RegisterUsers = registerUsers;

    return View();
}

}
