using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMangementSystem.Models
{
    [Table("Employees")]
    public class Employees
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int employee_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public DateTime hire_date { get; set; }

    }
    [Table("BankDeatails")]
    public class BankDeatails
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Bank_id { get; set; }
        public string AccountNumber { get; set; }
        public string BankName { get; set; }
        public string IFSCCode { get; set; }
        public int employee_id { get; set; }

    }

    public class EmpBankViewModel
    {
        public string first_name { get; set; }
        public string last_name { get; set; }
        public DateTime hire_date { get; set; }
        public int Bank_id { get; set; }
        public string AccountNumber { get; set; }
        public string BankName { get; set; }
        public string IFSCCode { get; set; }
        public int employee_id { get; set; }
    }
}

