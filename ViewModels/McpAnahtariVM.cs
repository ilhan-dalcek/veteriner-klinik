namespace VeterinerKlinik.ViewModels;

// "MCP anahtarım" sayfasında gösterilenler
public class McpAnahtariVM
{
    public bool AnahtarVar { get; set; }

    // Yalnızca anahtar oluşturulduktan hemen sonraki açılışta dolu gelir
    public string? YeniAnahtar { get; set; }

    // Asistanın bağlanacağı adres, ör. https://localhost:7081/mcp
    public string McpAdresi { get; set; } = string.Empty;
}
