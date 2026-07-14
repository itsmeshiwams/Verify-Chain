using System.ComponentModel.DataAnnotations.Schema;

namespace VerifyChain.Models.Certificates
{
    public class Marks
    {
        public int Id { get; set; }

        [ForeignKey(nameof(Course))] public int CourseId { get; set; }
        public Course Course { get; set; }

        [ForeignKey(nameof(Certificate))] public int CertificateId { get; set; }
        public Certificate Certificate { get; set; }

        public int ObtainedMarks { get; set; }
    }

}