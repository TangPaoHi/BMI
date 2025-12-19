using Microsoft.AspNetCore.Mvc;
using BMI.Models;
using BMI.Data; // 引入数据层命名空间

namespace BMI.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    
    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CalculateAndSave(string playerName, double height, double weight)
    {

        double heightInMeters = height / 100;
        double bmi = weight / (heightInMeters * heightInMeters);
        
        
        bmi = Math.Round(bmi, 2);

        
        string resultStatus = "";
        bool isHealthy = false;

        if (bmi < 18.5)
        {
            resultStatus = "Underweight (过轻)";
            isHealthy = false;
        }
        else if (bmi >= 18.5 && bmi <= 24.9)
        {
            resultStatus = "Normal (正常)";
            isHealthy = true;
        }
        else
        {
            resultStatus = "Overweight (超重)";
            isHealthy = false;
        }

        
        var record = new BmiRecord
        {
            PlayerName = playerName,
            Height = height,
            Weight = weight,
            BmiScore = bmi,
            Result = resultStatus,
            CreatedDate = DateTime.Now
        };

        _context.BmiRecords.Add(record);
        _context.SaveChanges();

        
        return Json(new { 
            success = true, 
            bmi = bmi, 
            message = resultStatus, 
            isHealthy = isHealthy 
        });
    }
}