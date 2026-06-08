namespace Application.DTOs.DecoPlacement
{
    public class BatchMoveDecoRequest
    {
        public List<BatchMoveEntry> Moves { get; set; } = new();
    }
}
