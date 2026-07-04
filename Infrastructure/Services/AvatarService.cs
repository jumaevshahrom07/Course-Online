using Application.Common;
using Application.DTOs.Avatar;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace Infrastructure.Services;

public class AvatarService(
    IWebHostEnvironment env,
    UserManager<User> userManager) : IAvatarService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSize = 5 * 1024 * 1024;

    // Standard output size for every avatar, regardless of what was uploaded.
    // A phone photo (e.g. 4000x3000) rendered at 72px in the UI doesn't need
    // to ship 8MB down the wire, and — more importantly for the "looks bad"
    // complaint — resizing a huge image down in the browser via a plain
    // object-fit CSS rule (which is all the raw-copy version relied on)
    // often looks soft/blocky depending on the browser's scaling algorithm.
    // Doing one clean resize+crop server-side, once, fixes that for every
    // page that shows the avatar, not just Settings.
    private const int OutputSize = 512;
    private const int JpegQuality = 90;

    public async Task<Result<AvatarResponseDto>> UploadAvatarAsync(string userId, IFormFile file, string baseUrl)
    {
        if (file == null || file.Length == 0)
        {
            return Result<AvatarResponseDto>.Fail("Файл не выбран", ErrorType.Validation);
        }

        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!AllowedExtensions.Contains(ext))
        {
            return Result<AvatarResponseDto>.Fail("Допустимые форматы: jpg, png, webp", ErrorType.Validation);
        }

        if (file.Length > MaxFileSize)
        {
            return Result<AvatarResponseDto>.Fail("Файл не должен превышать 5 МБ", ErrorType.Validation);
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<AvatarResponseDto>.Fail("Пользователь не найден", ErrorType.NotFound);
        }

        string path;
        try
        {
            path = await ProcessAndSaveFileAsync(file, userId);
        }
        catch (UnknownImageFormatException)
        {
            return Result<AvatarResponseDto>.Fail("Файл повреждён или не является изображением", ErrorType.Validation);
        }

        await DeleteFileAsync(user.AvatarPath);
        user.AvatarPath = path;
        await userManager.UpdateAsync(user);

        return Result<AvatarResponseDto>.Ok(new AvatarResponseDto
        {
            AvatarUrl = baseUrl + path
        });
    }

    public async Task<Result<string>> DeleteAvatarAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<string>.Fail("Пользователь не найден", ErrorType.NotFound);
        }

        await DeleteFileAsync(user.AvatarPath);
        user.AvatarPath = null;
        await userManager.UpdateAsync(user);

        return Result<string>.Ok("Аватар удалён");
    }

    private async Task<string> ProcessAndSaveFileAsync(IFormFile file, string userId)
    {
        var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "avatars");
        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        // Always write out as .jpg regardless of the input format — one
        // predictable output format/size is easier to reason about than
        // trying to preserve PNG transparency for something that's always
        // rendered inside a solid-background circle anyway.
        var fileName = $"avatar_{userId}_{Guid.NewGuid()}.jpg";
        var fullPath = Path.Combine(uploadFolder, fileName);

        await using var input = file.OpenReadStream();
        using var image = await Image.LoadAsync(input);

        image.Mutate(ctx => ctx
            // AutoOrient reads the EXIF orientation tag and physically
            // rotates pixels to match it — without this, photos taken on a
            // phone held sideways/upside-down can render rotated in
            // browsers that don't honor EXIF orientation themselves.
            .AutoOrient()
            // Crop mode centers a square crop on the image before resizing,
            // so a rectangular photo becomes a proper centered square
            // instead of getting squished into one by the <img> tag's
            // object-fit CSS (which was the only thing "cropping" it before).
            .Resize(new ResizeOptions
            {
                Size = new Size(OutputSize, OutputSize),
                Mode = ResizeMode.Crop,
                Sampler = KnownResamplers.Lanczos3
            }));

        var encoder = new JpegEncoder { Quality = JpegQuality };
        await image.SaveAsJpegAsync(fullPath, encoder);

        return $"/uploads/avatars/{fileName}";
    }

    private Task DeleteFileAsync(string? avatarPath)
    {
        if (string.IsNullOrEmpty(avatarPath))
        {
            return Task.CompletedTask;
        }

        var fullPath = Path.Combine(env.WebRootPath, avatarPath.TrimStart('/'));

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}