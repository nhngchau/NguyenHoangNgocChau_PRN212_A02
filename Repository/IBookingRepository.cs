using BusinessObject;
using System.Collections.Generic;

namespace Repository
{
    public interface IBookingRepository
    {
        List<BookingReservation> GetBookingReservations();
        // --- ADD THESE TWO LINES ---
        void AddBooking(BookingReservation booking);
        void UpdateBooking(BookingReservation booking);
        // --- END ADD ---
        void DeleteBooking(int bookingId);
        List<BookingReservation> GetBookingsByCustomerId(int customerId);
    }
}