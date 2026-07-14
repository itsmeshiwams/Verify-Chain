# VerifyChain API Suite (Draft v1.0)

Comprehensive endpoint specification derived from the VerifyChain project overview (NFT-based academic credential issuance & verification).  
Base prefix: `/api/v1` (unless marked “public”).  
All timestamps UTC ISO8601 (`YYYY-MM-DDTHH:mm:ssZ`).  
Auth: JWT Access (short-lived) + Refresh tokens.  
Content-Type: `application/json` unless file upload (`multipart/form-data`).

---

## Legend

| Mark | Meaning |
|------|---------|
| CORE | Required for MVP |
| OPT  | Roadmap / optional |
| PUB  | Public / no auth (rate-limited) |
| ROLE | Access roles (A=Admin, IA=InstitutionAdmin, I=Instructor, S=Student, V=Verifier/Employer, P=Public) |

---

## 1. Authentication & Session

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| POST | /auth/register | Create user (admin creates institution admins; public self-register students if allowed) | CORE | A / PUB (config) |
| POST | /auth/login | Obtain access & refresh tokens | CORE | PUB |
| POST | /auth/refresh | Rotate tokens | CORE | All |
| POST | /auth/logout | Revoke current refresh token | CORE | All |
| POST | /auth/logout-all | Revoke all sessions for current user | OPT | All |
| POST | /auth/forgot-password | Issue reset token (email) | CORE | PUB |
| POST | /auth/reset-password | Consume reset token | CORE | PUB |
| POST | /auth/change-password | Authenticated password change | CORE | All |
| POST | /auth/2fa/enable | Initiate 2FA (returns secret / QR) | OPT | A, IA |
| POST | /auth/2fa/verify | Confirm setup / login challenge | OPT | A, IA |
| POST | /auth/2fa/disable | Disable 2FA | OPT | A, IA |
| GET  | /auth/sessions | Active sessions listing | OPT | User |
| POST | /auth/sessions/{id}/revoke | Revoke a session | OPT | User |

### Example: Login (Request / Response)

```jsonc
// POST /auth/login
{
  "email": "issuer@ku.edu.np",
  "password": "Issuer@123",
  "mfaCode": "123456" // optional
}
```

```jsonc
{
  "accessToken": "<jwt>",
  "expiresIn": 900,
  "refreshToken": "<rt>",
  "user": {
    "id": 12,
    "email": "issuer@ku.edu.np",
    "role": "InstitutionAdmin",
    "institutionId": 3
  }
}
```

---

## 2. Users & Roles

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /users | Paginated list (filters: role, active, institutionId, q) | CORE | A, IA (restricted scope) |
| GET | /users/{id} | Detail | CORE | A, IA (own scope), User self |
| POST | /users | Admin create (institution admin, instructor) | CORE | A |
| PUT | /users/{id} | Full update (name, status) | CORE | A, IA (own scope) |
| PATCH | /users/{id}/status | Activate / deactivate | CORE | A, IA (own scope) |
| DELETE | /users/{id} | Soft delete | CORE | A |
| GET | /roles | List roles | CORE | A, IA |
| POST | /roles | Create custom role (if extended RBAC) | OPT | A |
| PUT | /roles/{id} | Update | OPT | A |
| DELETE | /roles/{id} | Remove (if unused) | OPT | A |

---

## 3. Institutions

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /institutions | List (filters: verified, type, country) | CORE | A, IA |
| GET | /institutions/{id} | Detail | CORE | A, IA, P (limited) |
| POST | /institutions | Create institution | CORE | A |
| PUT | /institutions/{id} | Update profile | CORE | A, IA (own) |
| PATCH | /institutions/{id}/verify | Mark verified | CORE | A |
| PATCH | /institutions/{id}/blockchain | Set issuing contract / address | CORE | A |
| POST | /institutions/{id}/logo | Upload logo (multipart) | OPT | IA (own) |
| GET | /institutions/{id}/stats | Issuance stats | OPT | A, IA (own) |
| DELETE | /institutions/{id} | Archive | OPT | A |

---

## 4. Courses

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /courses | Filters: institutionId, q | CORE | A, IA, I |
| GET | /courses/{id} | Course details | CORE | A, IA, I |
| POST | /courses | Create | CORE | IA, A |
| PUT | /courses/{id} | Update | CORE | IA, A |
| DELETE | /courses/{id} | Remove (if no active certs) | CORE | IA, A |
| GET | /courses/{id}/certificates | Certificates in course | OPT | IA, A, I |

---

## 5. Media / IPFS

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| POST | /media/photo | Upload student photo → returns IPFS CID | CORE | IA, I |
| POST | /media/document | Upload PDF certificate | CORE | IA, I |
| POST | /media/metadata | Upload metadata JSON (if external builder) | OPT | IA, I |
| GET  | /media/{cid}/gateway | Redirect to gateway | OPT | All (rate-limited) |
| GET  | /media/status/{cid} | Pin & availability status | OPT | IA, A |
| POST | /media/pin/{cid} | Force re-pin | OPT | A |
| DELETE | /media/unpin/{cid} | Remove pin (non-critical assets) | OPT | A |

### Example: Photo Upload Response
```jsonc
{
  "cid": "bafybeih5...",
  "uri": "ipfs://bafybeih5...",
  "size": 48213,
  "mimeType": "image/png"
}
```

---

## 6. Certificates (Lifecycle + NFT)

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| POST | /certificates | Create local record (pre-mint) | CORE | IA, I (delegated) |
| POST | /certificates/{hash}/attach-media | Link photoCID/documentCID | CORE | IA, I |
| POST | /certificates/{hash}/mint | Mint NFT (on-chain); returns tx & tokenId | CORE | IA |
| POST | /certificates/{hash}/revoke | Revoke (on-chain + DB) | CORE | IA, A |
| POST | /certificates/{hash}/reissue | Create new cert superseding old | OPT | IA |
| GET  | /certificates | List (filters: institutionId, courseId, status, revoked, studentId, dateFrom/dateTo, wallet) | CORE | IA, A |
| GET  | /certificates/{hash} | Full internal view | CORE | IA, A, I (scope) |
| GET  | /certificates/token/{chain}/{contract}/{tokenId} | Lookup by token identity | CORE | IA, A, P (limited) |
| GET  | /certificates/{hash}/history | Lineage (reissues, revocations) | OPT | IA, A |
| GET  | /certificates/{hash}/qr | QR code (PNG or SVG) | OPT | IA, I |
| GET  | /certificates/export?format=csv | Bulk export | OPT | IA, A |
| GET  | /public/verify/{hash} | Public verification (minimal) | CORE | PUB |
| GET  | /public/nft/{chain}/{contract}/{tokenId} | Public NFT verify | CORE | PUB |

### Certificate Status Values
`Draft` | `Issued` | `PendingOnChain` | `OnChain` | `Revoked` | `Reissued`

### Example: Issue (Pre-mint)
```jsonc
// POST /certificates
{
  "studentId": "CSIT2025-1001",
  "studentName": "Ram Ghimire",
  "studentWallet": "0xAbc123...",
  "courseId": 55,
  "title": "Bachelor of CSIT",
  "issueDate": 1735420800,
  "privacyMode": "PSEUDONYM", // or FULL, HASHED
  "includeDocument": true
}
```

```jsonc
{
  "hash": "0x9d3a4c...",
  "status": "Issued",
  "metadataPreview": {
    "title": "Bachelor of CSIT",
    "course": "CSIT",
    "issueDate": 1735420800
  }
}
```

### Example: Mint
```jsonc
// POST /certificates/0x9d3a4c.../mint
{
  "chain": "polygon",
  "gasStrategy": "standard"
}
```

```jsonc
{
  "hash": "0x9d3a4c...",
  "status": "OnChain",
  "tokenId": "10245",
  "contract": "0xIssuerContract...",
  "txHash": "0x45fe9a...",
  "tokenURI": "ipfs://bafyMetaCid..."
}
```

### Public Verify Response
```jsonc
{
  "hash": "0x9d3a4c...",
  "valid": true,
  "revoked": false,
  "title": "Bachelor of CSIT",
  "institution": { "name": "Kathmandu University", "shortCode": "KU" },
  "issueDate": "2025-08-16T12:00:00Z",
  "metadataCID": "ipfs://bafyMetaCid...",
  "image": "https://ipfs.io/ipfs/bafyPhotoCid",
  "chain": { "network": "polygon", "contract": "0xIssuerContract", "tokenId": "10245" }
}
```

---

## 7. Verification Sessions (Paid Employer Queries)

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| POST | /verifications | Perform a paid verification (consumes credit) | OPT | V |
| GET  | /verifications/{id} | Result of verification | OPT | V |
| GET  | /verifications | List employer’s verifications | OPT | V |
| GET  | /verifications/credits | Remaining credits | OPT | V |
| POST | /verifications/credits/purchase | Buy credits (stablecoin / gateway) | OPT | V |

---

## 8. Blockchain Utilities

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /blockchain/network-info | Chain ID, name, contract addresses | CORE | A, IA |
| GET | /blockchain/tx/{txHash} | Tx receipt summary | CORE | A, IA |
| GET | /blockchain/certificates/{hash} | On-chain state (validity, tokenId) | CORE | IA, A |
| GET | /blockchain/events | Filter events (type, fromBlock, toBlock) | OPT | A |
| GET | /blockchain/gas-estimate?op=mint | Gas quote | OPT | IA, A |

---

## 9. Payments & Billing (Future)

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /billing/plans | Display verification credit packages | OPT | V, IA |
| POST | /billing/checkout | Start purchase (fiat gateway) | OPT | V |
| GET | /billing/invoices | List invoices | OPT | V, IA |
| GET | /billing/invoices/{id} | Invoice detail | OPT | V, IA |

---

## 10. Analytics & Reporting

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /analytics/summary?range=30d | High-level KPIs | OPT | A, IA |
| GET | /analytics/daily-issuance?from=&to= | Time series issuance | OPT | A, IA |
| GET | /analytics/revocations/trend | Revocation trend | OPT | A, IA |
| GET | /analytics/certificates/by-course | Distribution by course | OPT | A, IA |
| GET | /analytics/certificates/by-institution | (Admin) cross-institution view | OPT | A |
| GET | /analytics/top-courses?limit=10 | Ranking | OPT | A, IA |

---

## 11. Audit & Compliance

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /audit/logs?entityType=&entityId=&from=&to= | Query audit entries | OPT | A |
| GET | /audit/events/{id} | Single audit record | OPT | A |
| GET | /audit/export?format=csv | Export logs | OPT | A |

Audit Event Schema:
```jsonc
{
  "id": "a7f2d1...",
  "timestamp": "2025-08-28T10:55:22Z",
  "actorUserId": 12,
  "action": "CERTIFICATE_REVOKE",
  "entityType": "Certificate",
  "entityId": "0x9d3a4c...",
  "before": { "revoked": false },
  "after": { "revoked": true },
  "metadata": { "reason": "Name mismatch" }
}
```

---

## 12. Webhooks (Integrations)

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| POST | /webhooks/endpoints | Register endpoint (URL + secret) | OPT | IA, A |
| GET  | /webhooks/endpoints | List endpoints | OPT | IA, A |
| DELETE | /webhooks/endpoints/{id} | Remove endpoint | OPT | IA, A |
| POST | /webhooks/test/{id} | Fire test event | OPT | IA, A |
| GET  | /webhooks/deliveries?endpointId= | Delivery logs | OPT | IA, A |
| POST | /webhooks/deliveries/{deliveryId}/retry | Retry failure | OPT | IA, A |

Webhook Event Types:
- `certificate.minted`
- `certificate.revoked`
- `certificate.reissued`
- `verification.performed`
- `institution.verified`

Delivery Sample:
```jsonc
{
  "id": "delv_123",
  "endpointId": "wh_9a1",
  "eventType": "certificate.minted",
  "status": "SUCCESS",
  "attempts": 1,
  "responseStatus": 200,
  "sentAt": "2025-08-28T11:00:05Z",
  "payload": { "hash": "0x9d3a4c...", "tokenId": "10245" }
}
```

---

## 13. Templates & Branding

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /templates/certificates | List templates | OPT | IA |
| POST | /templates/certificates | Create template | OPT | IA |
| GET | /templates/certificates/{id} | Get template | OPT | IA |
| PUT | /templates/certificates/{id} | Update | OPT | IA |
| DELETE | /templates/certificates/{id} | Delete | OPT | IA |
| POST | /templates/certificates/{id}/preview | Render preview (returns image / PDF) | OPT | IA |

---

## 14. Public Endpoints (Rate-Limited)

| Method | Path | Purpose |
|--------|------|---------|
| GET | /public/verify/{hash} | Minimal certificate validity check |
| GET | /public/nft/{chain}/{contract}/{tokenId} | NFT-based lookup |
| GET | /public/institutions | Public institution directory |
| GET | /public/courses?institutionId= | Public course listing (optional) |
| GET | /public/status | Lightweight health (no secrets) |

---

## 15. Developer & Diagnostics

| Method | Path | Purpose | Status | Roles |
|--------|------|---------|--------|-------|
| GET | /meta/version | API build, contract versions | CORE | A, IA |
| GET | /meta/health | Health (DB + chain ping) | CORE | A |
| GET | /meta/health/deep | Extended diagnostics | OPT | A |
| GET | /dev/echo?value= | Debug echo | OPT | A |
| POST | /dev/simulate-event | Simulate webhook/chain event | OPT | A |

---

## 16. Common Query Parameters (Examples)

| Param | Applies To | Description |
|-------|------------|-------------|
| page / pageSize | list endpoints | Pagination (default page=1, pageSize=25) |
| sort | certs/users | e.g. `sort=-issuedAt` |
| q | users/courses/certs | Text search |
| status | certificates | Filter by status |
| revoked | certificates | true/false |
| institutionId | multiple | Narrow to institution |
| courseId | certificates | Course filter |
| dateFrom / dateTo | certificates/verifications | ISO8601 or epoch |
| network / chain | blockchain endpoints | L1/L2 selector |

---

## 17. Error Format

```jsonc
{
  "traceId": "b47e5c5a92e9",
  "error": {
    "code": "CERTIFICATE_NOT_FOUND",
    "message": "Certificate not found",
    "status": 404,
    "details": { "hash": "0x9d3a4c..." }
  }
}
```

### Representative Error Codes
| Code | Meaning |
|------|---------|
| AUTH_INVALID_CREDENTIALS | Bad email/password |
| AUTH_MFA_REQUIRED | Need 2FA code |
| FORBIDDEN | Role not permitted |
| VALIDATION_FAILED | Model validation |
| DUPLICATE_CERT_HASH | Hash already exists |
| BLOCKCHAIN_TX_FAILED | Transaction reverted |
| IPFS_UPLOAD_ERROR | Pinning failed |
| CERTIFICATE_NOT_FOUND | Hash missing |
| INSUFFICIENT_CREDITS | Employer lacks balance |
| RATE_LIMIT_EXCEEDED | Throttled |
| WEBHOOK_DELIVERY_FAILED | Unsuccessful final attempt |

---

## 18. Minimal Data Schemas

(Compact — full OpenAPI recommended later.)

### Certificate (Internal)
```jsonc
{
  "hash": "0x9d3a4c...",
  "tokenId": "10245",
  "contract": "0xIssuerContract...",
  "institutionId": 3,
  "courseId": 55,
  "studentId": "CSIT2025-1001",
  "studentName": "Ram Ghimire",
  "studentWallet": "0xAbc123...",
  "title": "Bachelor of CSIT",
  "issueDate": 1735420800,
  "status": "OnChain",
  "metadataCID": "bafyMeta...",
  "photoCID": "bafyPhoto...",
  "documentCID": "bafyDoc...",
  "replacedBy": null,
  "revoked": false,
  "revokedAt": null,
  "createdAt": "2025-08-16T12:00:00Z",
  "onChainTx": "0x45fe9a..."
}
```

### Verification Record
```jsonc
{
  "id": "vrf_12345",
  "employerUserId": 88,
  "hash": "0x9d3a4c...",
  "tokenId": "10245",
  "result": "VALID",
  "revoked": false,
  "timestamp": "2025-08-30T09:15:22Z",
  "creditsConsumed": 1
}
```

---

## 19. Security & Rate Limiting (High-Level)
| Endpoint Group | Suggested Limit |
|----------------|-----------------|
| /auth/login | 10/min/IP |
| /public/verify | 60/min/IP |
| /certificates (issue) | 30/hour/institution |
| /media/photo | 20/min/institution |
| /webhooks/test | 5/min |

JWT scopes can embed: `roles`, `institutionId`, `permissions`.  
Optional fine-grained permission claims: `cert.issue`, `cert.revoke`, `analytics.view`.

---

## 20. Implementation Priorities (Suggested Order)
1. Auth (register/login/refresh/logout)
2. Institutions & Courses CRUD
3. Certificates basic: create → mint → verify → revoke
4. Public verification endpoint
5. Media (photo/document → IPFS)
6. Blockchain tx tracking & status
7. Webhooks + audits (phase 2)
8. Employer verification credits (phase 3)
9. Analytics dashboards (phase 3+)

---

## 21. OpenAPI Generation (Next Step)
Generate `openapi.json` via ASP.NET Core attributes after core controllers implemented. Provide Postman collection + SDK stubs (TypeScript & C#).

---

## 22. Notes on Privacy Modes
`FULL`: studentName stored in metadata  
`PSEUDONYM`: pseudonymous ID (e.g., hash of studentId + salt)  
`HASHED`: name hashed (SHA-256) off-chain; resolvable only by institution for dispute checks.

---

## 23. Sample Metadata JSON (ERC-721 TokenURI)
```jsonc
{
  "name": "Bachelor of CSIT - Ram Ghimire",
  "description": "Official degree credential issued by Kathmandu University.",
  "external_url": "https://verifychain.io/verify/0x9d3a4c...",
  "image": "ipfs://bafyPhoto...",
  "attributes": [
    { "trait_type": "Institution", "value": "Kathmandu University" },
    { "trait_type": "Course", "value": "CSIT" },
    { "trait_type": "Credential Type", "value": "Bachelor's Degree" },
    { "trait_type": "Issue Date", "value": "2025-08-16" }
  ],
  "issueDate": 1735420800,
  "studentId": "CSIT2025-1001",
  "documentCID": "bafyDoc...",
  "version": 1,
  "integrity": {
    "pdfSha256": "f0a1c3...be"
  }
}
```

---

## 24. Future Extensions (Brief)
- ZK selective disclosure (prove degree without revealing name)
- Merkle batch issuance endpoint `/certificates/batch`
- DID binding endpoint `/identity/did/link`
- Off-chain signature verification for meta-transactions (`/certificates/mint-signed`)
- Encryption keys escrow for private documents (`/certificates/{hash}/grant-access`)

---

## 25. Appendix: Sample Mint Flow (Combined)
1. Upload photo → `/media/photo` → `photoCID`
2. Upload PDF (optional) → `documentCID`
3. Create cert → `/certificates` → `hash`
4. Server builds metadata JSON, pins → `metadataCID`
5. Mint → `/certificates/{hash}/mint` → returns `tokenId`, `txHash`
6. Display QR pointing to `/public/verify/{hash}`

---

## 26. Change Log (to maintain post-publication)
| Version | Date | Summary |
|---------|------|---------|
| 1.0.0-draft | 2025-08-27 | Initial comprehensive API list |

---

If you would like:
- A trimmed MVP-only subset file
- Full OpenAPI YAML skeleton
- Controller interface stubs (C#)

…just ask.

---
© 2025 VerifyChain – Draft API Specification