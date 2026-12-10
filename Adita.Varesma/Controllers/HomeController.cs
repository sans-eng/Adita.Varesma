using Adita.Varesma.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Adita.Varesma.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(BuildSampleDashboard());
        }

        // Sample data until the dashboard is wired to the Application layer.
        private static DashboardViewModel BuildSampleDashboard()
        {
            decimal[] income = [14_200_000, 15_100_000, 13_800_000, 16_400_000, 15_900_000, 17_200_000, 16_100_000, 18_300_000, 17_600_000, 19_100_000, 18_400_000, 20_300_000];
            decimal[] expense = [9_500_000, 12_300_000, 8_700_000, 14_900_000, 10_200_000, 11_800_000, 15_600_000, 9_900_000, 13_100_000, 12_400_000, 10_800_000, 14_200_000];

            var culture = System.Globalization.CultureInfo.GetCultureInfo("id-ID");
            var firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(income.Length - 1));

            var labels = new List<string>();
            var balances = new List<decimal>();
            var running = 42_000_000m;
            for (var i = 0; i < income.Length; i++)
            {
                running += income[i] - expense[i];
                balances.Add(running);
                labels.Add(firstMonth.AddMonths(i).ToString("MMM yy", culture));
            }

            var today = DateTime.Today;

            UpcomingEventItem[] events =
            [
                new("Kerja bakti lingkungan", "Taman blok A", today.AddDays(2).AddHours(7)),
                new("Rapat bulanan warga", "Balai warga", today.AddDays(6).AddHours(19.5)),
                new("Posyandu balita dan lansia", "Pos RW", today.AddDays(12).AddHours(9)),
                new("Senam sehat bersama", "Lapangan serbaguna", today.AddDays(20).AddHours(6))
            ];

            AnnouncementItem[] announcements =
            [
                new("Jadwal pengangkutan sampah berubah", "Pengangkutan sampah dimajukan menjadi pukul 06.00 mulai pekan ini.", "Kebersihan", today.AddDays(-1)),
                new("Pembayaran iuran bulan ini", "Iuran dapat dibayarkan paling lambat tanggal 10 kepada bendahara atau melalui transfer.", "Keuangan", today.AddDays(-3)),
                new("Perbaikan lampu jalan blok C", "Perbaikan dilakukan oleh petugas pada akhir pekan, mohon maaf atas ketidaknyamanannya.", "Fasilitas", today.AddDays(-6)),
                new("Pendaftaran lomba kemerdekaan", "Pendaftaran peserta dibuka di pos RW hingga akhir bulan.", "Kegiatan", today.AddDays(-9))
            ];

            var patrolGroups = new[] { "Regu 1", "Regu 2", "Regu 3", "Regu 4", "Regu 5", "Regu 6", "Regu 7" };
            var patrolAreas = new[] { "Blok A dan B", "Blok C dan D", "Blok E", "Blok F dan G", "Blok A dan C", "Blok B dan D", "Blok E dan F" };
            var patrol = Enumerable.Range(0, 7)
                .Select(i => new PatrolShiftItem(today.AddDays(i), patrolGroups[i], patrolAreas[i]))
                .ToList();

            return new DashboardViewModel
            {
                TotalResidents = 642,
                TotalFamilies = 187,
                TotalHouses = 168,
                HousesPaidDues = 141,
                DuesAmountThisMonth = income[^1],
                CashBalance = running,
                EventsThisMonth = events.Count(e => e.Start.Year == today.Year && e.Start.Month == today.Month),
                MonthLabels = labels,
                CashBalanceByMonth = balances,
                IncomeByMonth = income,
                AgeGroupLabels = ["0-5", "6-12", "13-17", "18-30", "31-45", "46-60", "60+"],
                MaleByAgeGroup = [20, 32, 24, 58, 72, 56, 32],
                FemaleByAgeGroup = [18, 30, 27, 64, 80, 78, 51],
                ExpenseCategoryLabels = ["Keamanan", "Kebersihan", "Kegiatan sosial", "Listrik dan air fasum", "Perawatan fasilitas"],
                ExpenseByCategory = [5_000_000, 3_500_000, 2_400_000, 1_800_000, 1_500_000],
                ComplaintStatusLabels = ["Selesai", "Diproses", "Baru"],
                ComplaintsByStatus = [38, 6, 3],
                Announcements = announcements,
                UpcomingEvents = events,
                ActivePoll = new PollSummary(
                    "Fasilitas mana yang sebaiknya diprioritaskan tahun ini?",
                    today.AddDays(9),
                    [new("Perbaikan jalan lingkungan", 74), new("Penambahan lampu jalan", 51), new("Renovasi balai warga", 38), new("Taman bermain anak", 29)]),
                PatrolSchedule = patrol
            };
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
