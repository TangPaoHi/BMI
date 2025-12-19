using System;
using System.ComponentModel.DataAnnotations;

namespace BMI.Models;

public class BmiRecord
{
    [Key]
    public int Id { get; set; }
    public string PlayerName { get; set; }
    public double Height { get; set; } // CM
    public double Weight { get; set; } // KG
    public double BmiScore { get; set; }
    public string Result { get; set; } // e.g., Normal
    public DateTime CreatedDate { get; set; }
}