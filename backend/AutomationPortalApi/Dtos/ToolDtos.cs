using System.ComponentModel.DataAnnotations;

namespace AutomationPortalApi.Dtos;

public class ToolRequest
{
    private string name = string.Empty;
    private string category = string.Empty;

    [Required(ErrorMessage = "Nama tool wajib diisi.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Nama tool harus 3 sampai 100 karakter.")]
    public string Name { get => name; set => name = value?.Trim() ?? string.Empty; }

    [StringLength(500, ErrorMessage = "Deskripsi maksimal 500 karakter.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Kategori wajib diisi.")]
    [StringLength(50, ErrorMessage = "Kategori maksimal 50 karakter.")]
    public string Category { get => category; set => category = value?.Trim() ?? string.Empty; }

    [Required(ErrorMessage = "URL wajib diisi.")]
    [RegularExpression(@"^https?://\S+$", ErrorMessage = "URL harus diawali http:// atau https:// dan tidak boleh ada spasi.")]
    [StringLength(255, ErrorMessage = "URL maksimal 255 karakter.")]
    public string Url { get; set; } = string.Empty;

    [Range(0, 999, ErrorMessage = "Urutan harus antara 0 dan 999.")]
    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}

public class ToolResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

public class ToolAccessRequest
{
    [Required(ErrorMessage = "Username wajib diisi.")]
    public string Username { get; set; } = string.Empty;
}

public class ToolAccessResponse
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime GrantedAt { get; set; }
}
