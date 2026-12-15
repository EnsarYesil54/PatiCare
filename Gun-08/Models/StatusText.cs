namespace VetTakip.Models;
public static class StatusText{public static string Label(this AppointmentStatus s)=>s switch{AppointmentStatus.Pending=>"Bekliyor",AppointmentStatus.Approved=>"Onaylandı",AppointmentStatus.Rejected=>"Reddedildi",AppointmentStatus.Completed=>"Tamamlandı",_=>"İptal edildi"};}
