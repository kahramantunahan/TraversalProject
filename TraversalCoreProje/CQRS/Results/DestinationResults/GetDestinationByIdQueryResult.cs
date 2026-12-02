namespace TraversalCoreProje.CQRS.Results.DestinationResult
{
    public class GetDestinationByIdQueryResult
    {
        public int destinationId { get; set; }
        public string city { get; set; }
        public string dayNight { get; set; }
        public double price { get; set; }
    }
}
