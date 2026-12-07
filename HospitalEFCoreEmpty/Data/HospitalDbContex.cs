using HospitalEFCoreEmpty.Models;
using Microsoft.EntityFrameworkCore;
namespace HospitalEFCoreEmpty.Data
{
	public class HospitalDbContex: DbContext
	{
		//ASP.net core passes in the settings (which database , connection string )

		public HospitalDbContex(DbContextOptions <HospitalDbContex> options): base(options)
		{

		}
		//this property will be used to create the table in the database
		public DbSet<Patient> Patients { get; set; }

	}
}
