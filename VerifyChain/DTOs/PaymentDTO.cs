namespace VerifyChain.DTOs;

public class InitiatePaymentRequest
{
    public int UserId { get; set; }
    public decimal Amount { get; set; }
}

public class VerifyPaymentRequest
{
    public string Pidx { get; set; }
}

public class ConsumeTicketRequest
{
    public int UserId { get; set; }
}