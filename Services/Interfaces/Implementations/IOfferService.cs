using System;

public interface IOfferService
{
    Task MakeOfferAsync(Offer offer);
    Task AcceptOfferAsync(int offerId);
    Task RejectOfferAsync(int offerId);
}
