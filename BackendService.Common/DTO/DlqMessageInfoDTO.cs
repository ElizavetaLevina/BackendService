namespace BackendService.Common.DTO;

public record  DlqMessageInfoDTO(
    string? Key,
    string Value,
    string DlqTopic,
    string Topic,
    int Partition,
    long Offset,
    string ErrorType,
    string ErrorMessage,
    int Attempts
);
