using Microsoft.EntityFrameworkCore.Metadata;
using Nethereum.JsonRpc.Client;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using System.Numerics;
using System.Threading.Tasks;
using Nethereum.Contracts;
using Nethereum.Hex.HexTypes;
using VerifyChain.Services.Models;

namespace VerifyChain.Services
{
    public class BlockchainService
    {
        private readonly Web3 _web3;
        private readonly string _contractAddress;
        private readonly string _abi;
        private readonly string _accountAddress;
        private readonly IConfiguration _configuration;

        public BlockchainService(IConfiguration configuration)
        {
            _configuration = configuration;
            var config = _configuration.GetSection("GanacheConfig").Get<GanacheConfig>();
            string abiFilePath = Path.Combine(AppContext.BaseDirectory, "Contracts", "VerifyChainAbi.json");
            var account = new Account(config.PrivateKey);
            _web3 = new Web3(account,config.RpcUrl);
            _contractAddress = config.ContractAddress;
            _abi = File.ReadAllText(abiFilePath);
            _accountAddress = account.Address;
        }

        

        public async Task<string> AddCertificate(byte[] certHash,
            string studentID,
            string studentName,
            string certificateTitle,
            BigInteger issueDate,
            string photoCID = "falkjaj"
            )
        {
            var contract = _web3.Eth.GetContract(_abi, _contractAddress);
            var addCert = contract.GetFunction("registerCertificate");
            var receipt = await addCert.SendTransactionAndWaitForReceiptAsync(
                from: _accountAddress, 
                gas: new HexBigInteger(900000),
                value: null,
                functionInput: new object[] { certHash, studentID, studentName, certificateTitle,"Hardcoded course", issueDate,photoCID }
            );

            return receipt.TransactionHash;
            
            // var uploadFunction = contract.GetFunction("uploadStudentPhoto");
            // var photoTxHash = await uploadFunction.SendTransactionAsync(
            //     _accountAddress,
            //     null,
            //     certHash,
            //     studentPhoto
            // );
            
        }
        

        public async Task<CertificateResultDTO> VerifyCertificateAsync(byte[] certHash)
        {
            var _contract = _web3.Eth.GetContract(_abi, _contractAddress);
            if (certHash == null || certHash.Length != 32)
                throw new ArgumentException("certHash must be exactly 32 bytes");

            var verifyFunction = _contract.GetFunction("verifyCertificate");

            // Call the function (view function, no gas required)
            var result = await verifyFunction
                .CallDeserializingToObjectAsync<VerifyCertificateResult>(certHash);
            long issuedAtLong = (long)result.IssuedAt;
            DateTime issuedAtDate = DateTimeOffset.FromUnixTimeSeconds(issuedAtLong).UtcDateTime;
            return new CertificateResultDTO
            {
                Exists = result.Exists,
                StudentId = result.StudentId,
                StudentName = result.StudentName,
                Title = result.Title,
                Course = result.Course,
                IssuedAt = issuedAtDate.ToString("dddd, dd MMMM yyyy"),
                PhotoCid = result.PhotoCid
            };
        }
    }
}
