namespace MenuHub.Api.Domain;

public enum OrderStatus { Opened = 0, Paid = 1, Canceled = 2 }
public enum PaymentStatus { Pending = 0, Approved = 1, Declined = 2 }
public enum PaymentMethod { Pix = 0, CreditCard = 1, DebitCard = 2 }
