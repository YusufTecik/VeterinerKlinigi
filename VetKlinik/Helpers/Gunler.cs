namespace VetKlinik.Helpers
{
    // DayOfWeek değerlerini Türkçe gün adlarına çevirir.
    public static class Gunler
    {
        // Pazartesi'den Pazar'a sıralı liste (açılır menülerde kullanılır)
        public static readonly DayOfWeek[] HaftaSirasi =
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
            DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };

        public static string Ad(DayOfWeek gun) => gun switch
        {
            DayOfWeek.Monday => "Pazartesi",
            DayOfWeek.Tuesday => "Salı",
            DayOfWeek.Wednesday => "Çarşamba",
            DayOfWeek.Thursday => "Perşembe",
            DayOfWeek.Friday => "Cuma",
            DayOfWeek.Saturday => "Cumartesi",
            _ => "Pazar"
        };

        // Pazartesi = 0 ... Pazar = 6 (listeleri haftaya göre sıralamak için)
        public static int Sira(DayOfWeek gun) => gun == DayOfWeek.Sunday ? 6 : (int)gun - 1;
    }
}
