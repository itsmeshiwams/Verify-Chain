// SPDX-License-Identifier: MIT
pragma solidity ^0.8.0;

/// @title Simple Certificate Registry - Beginner-friendly version

contract SimpleCertificateRegistry {
    // Certificate data structure
    struct Certificate {
        string studentId;
        string studentName;
        string title;
        string course;
        uint256 issuedAt;
        string photoCid;
    }

    // Mapping from certificate hash to Certificate data
    mapping(bytes32 => Certificate) public certificates;

    // Event for when a certificate is registered
    event CertificateRegistered(
        bytes32 certHash,
        string studentId,
        string studentName,
        string title,
        string course,
        uint256 issuedAt,
        string photoCid
    );

    /// @notice Register a new certificate (anyone can call)
    function registerCertificate(
        bytes32 certHash,
        string memory studentId,
        string memory studentName,
        string memory title,
        string memory course,
        uint256 issuedAt,
        string memory photoCid
    ) public {
        require(certHash != bytes32(0), "Certificate hash required");
        require(certificates[certHash].issuedAt == 0, "Certificate already exists");

        certificates[certHash] = Certificate({
            studentId: studentId,
            studentName: studentName,
            title: title,
            course: course,
            issuedAt: issuedAt,
            photoCid: photoCid
        });

        emit CertificateRegistered(
            certHash,
            studentId,
            studentName,
            title,
            course,
            issuedAt,
            photoCid
        );
    }

    /// @notice Verify a certificate by its hash
    /// @param certHash Hash of the certificate
    /// @return exists Does certificate exist
    /// @return studentId Student's ID
    /// @return studentName Student's name
    /// @return title Certificate title
    /// @return course Course name
    /// @return issuedAt Issue timestamp
    /// @return photoCid IPFS CID of photo
    function verifyCertificate(bytes32 certHash)
    public
    view
    returns (
        bool exists,
        string memory studentId,
        string memory studentName,
        string memory title,
        string memory course,
        uint256 issuedAt,
        string memory photoCid
    )
    {
        Certificate storage c = certificates[certHash];
        exists = (c.issuedAt != 0);

        if (!exists) {
            return (false, "", "", "", "", 0, "");
        }

        return (
            true,
            c.studentId,
            c.studentName,
            c.title,
            c.course,
            c.issuedAt,
            c.photoCid
        );
    }
}