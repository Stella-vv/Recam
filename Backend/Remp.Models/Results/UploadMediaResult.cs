using Remp.Models.Enums;
using Remp.Models.Responses;

namespace Remp.Models.Results;

public class UploadMediaResult
{
    public UploadMediaStatus Status { get; set; }
    public int? MediaId { get; set; }
}