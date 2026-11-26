using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.PropertyMgt
{
    public class PropertyTenant
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool Active { get; set; } = false;
        public string PassportPhoto { get; set; } = string.Empty;
        public string IdFront { get; set; } = string.Empty;
        public string IdBack { get; set; } = string.Empty;
        public string NationalIdNumber { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public double BalanceDue { get; set; } = 0.0;
        public double Arrears { get; set; } = 0.0;
        public DateTime NextPaymentDate { get; set; } = DateTime.UtcNow;
        public DateTime? DateMovedIn { get; set; }
        [ForeignKey("Property")]
        public int PropertyId { get; set; }

        [ForeignKey("Unit")]
        public int? PropertyUnitId { get; set; }

        [ForeignKey("User")]
        public int? UserId { get; set; }
        public User? User { get; set; }

        public string WaterMeterNo { get; set; } = string.Empty;
        public string ElectricityMeterNo { get; set; } = string.Empty;
        public string Occupation { get; set; } = string.Empty;
        public string NextOfKinName { get; set; } = string.Empty;
        public string NextOfKinPhone { get; set; } = string.Empty;
        public string NextOfKinRelationship { get; set; } = string.Empty;
        public string NextOfKinIdNumber { get; set; } = string.Empty;
        public string NextOfKinWorkplace { get; set; } = string.Empty;

        public int? InvoiceGenerationDay { get; set; }

        /// <summary>
        /// Set when a tenant has paid rent in advance. The invoice scheduler skips this tenant
        /// until this date, raises the next rent invoice on it, then clears it so the normal
        /// monthly cycle resumes.
        /// </summary>
        public DateTime? NextInvoiceDate { get; set; }

        public LandLordProperty? Property { get; set; } = new LandLordProperty();

        public PropertyUnit? Unit { get; set; }
    }
}
