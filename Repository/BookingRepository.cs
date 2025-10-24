using BusinessObject;
using DataAccess;
using System.Collections.Generic;

namespace Repository
{
    public class BookingRepository : IBookingRepository
    {
        public List<BookingReservation> GetBookingReservations()
            => BookingDAO.Instance.GetBookingReservations();

        // Triển khai AddBooking
        public void AddBooking(BookingReservation booking)
            => BookingDAO.Instance.AddBooking(booking);

        // Triển khai UpdateBooking
        public void UpdateBooking(BookingReservation booking)
            => BookingDAO.Instance.UpdateBooking(booking);

        // Triển khai DeleteBooking
        public void DeleteBooking(int bookingId)
            => BookingDAO.Instance.DeleteBooking(bookingId);
        public List<BookingReservation> GetBookingsByCustomerId(int customerId)
            => BookingDAO.Instance.GetBookingsByCustomerId(customerId);
    }
}