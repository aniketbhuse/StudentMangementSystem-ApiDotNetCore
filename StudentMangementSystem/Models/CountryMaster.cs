using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMangementSystem.Models
{
    [Table("CountryMaster")]
    public class CountryMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int countryId { get; set; }
        public string countryName { get; set; } = string.Empty;
        
    }

    [Table("StateMaster")]
    public class StateMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int stateId { get; set; }
        public string stateName { get; set; } = string.Empty;

        public int countryId { get; set; }

    }
    [Table("DistrictMaster")]
    public class DistrictMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int districtId { get; set; }
        public string districtName { get; set; } = string.Empty;
        public int stateId { get; set; }

    }
}
