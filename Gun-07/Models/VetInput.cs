using System.ComponentModel.DataAnnotations;
namespace VetTakip.Models;
public class VetInput{
 public int Id{get;set;}
 [Required,EmailAddress]public string Email{get;set;}="";
 [DataType(DataType.Password)]public string? Password{get;set;}
 [Required,StringLength(100)]public string FullName{get;set;}="";
 [Required,StringLength(200)]public string Specialties{get;set;}="";
 public int[] ServiceIds{get;set;}=[];
}
