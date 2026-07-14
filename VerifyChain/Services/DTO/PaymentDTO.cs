namespace VerifyChain.Services.DTO;

public class KhaltiInitiateResponse
{
    public string Pidx { get; set; }
    public string payment_url { get; set; }
    public string PurchaseOrderId { get; set; }
    public string PurchaseOrderName { get; set; }
}

public class KhaltiVerifyResponse
{
    public string Pidx { get; set; }
    public string status { get; set; }
    public string transaction_id { get; set; }
    public int total_amount { get; set; } // in paisa
    public string Mobile { get; set; }
    public string PurchaseOrderId { get; set; }
    public string PurchaseOrderName { get; set; }
}