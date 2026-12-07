using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace HospitalEFCoreEmpty.Models
{
	public class Patient
	{
		[Key] //Primary Key Column
		public int PatientId { get; set; }      //sql server will auto-number this column
		[Required]          //Not Null Column in the database
		[MaxLength(100)]    //nvarchar(100) instead of nvarchar(max)
		public string PatientName { get; set; } = string.Empty; 
		
		public int age { get; set; }
		[MaxLength(100)]
		public  string? Disease { get; set; } //? means can be null in the database

	}
}
