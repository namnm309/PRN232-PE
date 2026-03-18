namespace q1_namnmse182871.Dtos;

public class CreateCopyRequestDto
{
    public int BookId { get; set; }
}

public class CopyResponseDto
{
    public int CopyId { get; set; }
    public int BookId { get; set; }
}
