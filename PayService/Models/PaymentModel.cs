namespace PayService.Models;

public record PaymentModel(int OrderId, decimal Amount, string Method);
