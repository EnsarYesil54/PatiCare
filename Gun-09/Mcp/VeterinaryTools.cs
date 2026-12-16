using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VetTakip.Services;
namespace VetTakip.Mcp;
[McpServerToolType]
public class VeterinaryTools(AppointmentService bookings,ClinicQueryService queries,IHttpContextAccessor http){
 string Owner=>http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new McpException("Kimlik doğrulaması gerekli.");
 [McpServerTool(Name="uygun_saatler"),Description("Klinik yerel saatine göre hizmetin boş hekim ve saatleri. Tarih: YYYY-MM-DD.")]
 public async Task<object> Slots(int hizmetId,DateOnly tarih)=>await bookings.Slots(hizmetId,tarih);
 [McpServerTool(Name="asi_takvimi"),Description("Kendi hayvanınızın geçmiş aşıları ve sonraki doz tarihleri.")]
 public async Task<object> Vaccines(int hayvanId)=>await queries.Vaccines(hayvanId,Owner) ?? throw new McpException("Hayvan bulunamadı.");
 [McpServerTool(Name="randevu_olustur"),Description("Kendi hayvanınız için seçili boş saate onay bekleyen randevu oluşturur.")]
 public async Task<object> Create(int hayvanId,int hizmetId,int veterinerId,DateTime baslangic)=>await bookings.Save(Owner,hayvanId,hizmetId,veterinerId,baslangic);
}
