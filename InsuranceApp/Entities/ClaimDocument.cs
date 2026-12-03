using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class ClaimDocument : BaseEntity
{
    [Required]
    public int ClaimId { get; set; }

    [Required]
    [StringLength(100)]
    public string DocumentName { get; set; }

    [Required]
    [StringLength(200)]
    public string FilePath { get; set; }

    [Required]
    [StringLength(50)]
    public string DocumentType { get; set; }

    [Required]
    public DateTime UploadedDate { get; set; }

    [ForeignKey(nameof(ClaimId))]
    public Claim Claim { get; set; }

    public ClaimDocument()
    {
    }

    public ClaimDocument(int claimId, string documentName,
        string filePath, string documentType)
    {
        ClaimId = claimId;
        DocumentName = documentName;
        FilePath = filePath;
        DocumentType = documentType;
        UploadedDate = DateTime.UtcNow;
    }
}