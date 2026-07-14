using System.Numerics;
using Nethereum.ABI.FunctionEncoding.Attributes;

namespace VerifyChain.Services.Models
{
    [FunctionOutput]
    public class VerifyCertificateResult
    {
        [Parameter("bool", "exists", 1)]
        public bool Exists { get; set; }

        [Parameter("string", "studentId", 2)]
        public string StudentId { get; set; }

        [Parameter("string", "studentName", 3)]
        public string StudentName { get; set; }

        [Parameter("string", "title", 4)]
        public string Title { get; set; }

        [Parameter("string", "course", 5)]
        public string Course { get; set; }

        [Parameter("uint256", "issuedAt", 6)]
        public BigInteger IssuedAt { get; set; }

        [Parameter("string", "photoCid", 7)]
        public string PhotoCid { get; set; }
    }
    
    public class CertificateResultDTO
    {
        public bool Exists { get; set; }
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string Title { get; set; }
        public string Course { get; set; }
        public string IssuedAt { get; set; }
        public string PhotoCid { get; set; }
    }
}