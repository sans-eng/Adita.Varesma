namespace Adita.Varesma.Domain.Inventory.Loans
{
    public enum LoanStatus
    {
        Requested, // Menunggu persetujuan pengurus
        Approved,  // Disetujui, belum diambil
        Borrowed,  // Barang sedang dipinjam warga
        Returned,  // Barang sudah dikembalikan
        Rejected,
        Cancelled
    }
}
