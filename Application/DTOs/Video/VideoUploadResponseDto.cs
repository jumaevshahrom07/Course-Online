namespace Application.DTOs.Video;

public class VideoUploadResponseDto
{
    public string VideoUrl { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
}
