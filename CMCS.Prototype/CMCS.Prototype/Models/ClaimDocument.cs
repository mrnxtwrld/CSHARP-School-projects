namespace CMCS.Prototype.Models
{
    public class ClaimDocument
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public Claim Claim { get; set; }

        public string FileName { get; set; }
        public string StoredFileName { get; set; }
       
        public string ContentType { get; set; }
        public long Size { get; set; }
        public DateTime UploadedAt { get; set; }

    }
}
